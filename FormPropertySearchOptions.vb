Public Class FormPropertySearchOptions

    Public Property FMain As Form_Main
    Public Property PropertiesData As HCPropertiesData

    Private _PropertiesToSearchList As List(Of String)
    Public Property PropertiesToSearchList As List(Of String)
        Get
            Return _PropertiesToSearchList
        End Get
        Set(value As List(Of String))
            _PropertiesToSearchList = value
            If Me.DataGridView1 IsNot Nothing Then
                Dim Rows = DataGridView1.Rows
                Rows.Clear()

                For Each PropString As String In PropertiesToSearchList
                    Dim Splitter = PropString.Split(CChar("."), count:=2)
                    Dim SystemOrCustom As String = Splitter(0)
                    Dim PropertyName As String = Splitter(1)
                    DataGridView1.Rows.Add(SystemOrCustom, PropertyName)
                Next

                DataGridView1.ClearSelection()
            End If
        End Set
    End Property

    Private _AssemblyTemplate As String
    Public Property AssemblyTemplate As String
        Get
            Return _AssemblyTemplate
        End Get
        Set(value As String)
            _AssemblyTemplate = value
            If Me.IsHandleCreated Then
                LabelAssemblyTemplate.Text = FMain.TruncateDirectoryName(value, Me.Width + 40)
            End If
        End Set
    End Property

    Private _PartTemplate As String
    Public Property PartTemplate As String
        Get
            Return _PartTemplate
        End Get
        Set(value As String)
            _PartTemplate = value
            If Me.IsHandleCreated Then
                LabelPartTemplate.Text = FMain.TruncateDirectoryName(value, Me.Width + 40)
            End If
        End Set
    End Property

    Private _SheetmetalTemplate As String
    Public Property SheetmetalTemplate As String
        Get
            Return _SheetmetalTemplate
        End Get
        Set(value As String)
            _SheetmetalTemplate = value
            If Me.IsHandleCreated Then
                LabelSheetmetalTemplate.Text = FMain.TruncateDirectoryName(value, Me.Width + 40)
            End If
        End Set
    End Property

    Private _CacheOutOfDate As Boolean
    Private Property CacheOutOfDate As Boolean
        Get
            Return _CacheOutOfDate
        End Get
        Set(value As Boolean)
            _CacheOutOfDate = value
            If Me.IsHandleCreated Then
                If _CacheOutOfDate Then
                    Me.ButtonUpdateCache.BackColor = Color.Orange
                Else
                    Me.ButtonUpdateCache.BackColor = Color.Empty
                    Me.ButtonUpdateCache.UseVisualStyleBackColor = True
                End If
            End If
        End Set
    End Property

    Private Property PropertyCacheDirectories As List(Of String)
    Private Property CommittedCacheOutOfDate As Boolean

    Public Sub New(_FMain As Form_Main)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        FMain = _FMain

    End Sub

    Private Sub FormPropertySearchOptions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'PropertiesData = FMain.PropertiesData
        Me.PropertiesData = FMain.PropertiesData.Copy

        AssemblyTemplate = FMain.AssemblyTemplate
        PartTemplate = FMain.PartTemplate
        SheetmetalTemplate = FMain.SheetmetalTemplate

        Dim tmpList As New List(Of String)
        For Each PropertyString In FMain.PropertiesToSearchList
            tmpList.Add(PropertyString)
        Next
        Me.PropertiesToSearchList = tmpList

        Me.CacheOutOfDate = FMain.PropertyCacheOutOfDate
        Me.CommittedCacheOutOfDate = FMain.PropertyCacheOutOfDate

        If FMain.PropertyCacheDirectories Is Nothing Then FMain.PropertyCacheDirectories = New List(Of String)
        Me.PropertyCacheDirectories = New List(Of String)
        For Each PropertyCacheDirectory In FMain.PropertyCacheDirectories
            Me.PropertyCacheDirectories.Add(PropertyCacheDirectory)
        Next

        DataGridView1.AutoGenerateColumns = False

        Dim UP As New UtilsPreferences

        Dim Filename As String = UP.GetPropertiesCacheFilename(CheckExisting:=True)

        If Filename = "" Then
            Me.LabelUpdateCache.Text = "Update cache.  Last update: NA"
            Me.CacheOutOfDate = True
        Else
            Dim LastUpdate As String = IO.File.GetLastWriteTime(Filename).ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
            Me.LabelUpdateCache.Text = $"Update cache.  Last update: {LastUpdate}"
        End If

    End Sub

    Private Sub ButtonAssemblyTemplate_Click(sender As Object, e As EventArgs) Handles ButtonAssemblyTemplate.Click
        Dim tmpFileDialog As New OpenFileDialog
        tmpFileDialog.Title = "Select an assembly template"
        tmpFileDialog.Filter = "Assembly Template|*.asm"

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            AssemblyTemplate = tmpFileDialog.FileName
        End If

    End Sub

    Private Sub ButtonPartTemplate_Click(sender As Object, e As EventArgs) Handles ButtonPartTemplate.Click

        Dim tmpFileDialog As New OpenFileDialog
        tmpFileDialog.Title = "Select a part template"
        tmpFileDialog.Filter = "Part Template|*.par"

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            PartTemplate = tmpFileDialog.FileName
        End If

    End Sub

    Private Sub ButtonSheetmetalTemplate_Click(sender As Object, e As EventArgs) Handles ButtonSheetmetalTemplate.Click

        Dim tmpFileDialog As New OpenFileDialog
        tmpFileDialog.Title = "Select a sheetmetal template"
        tmpFileDialog.Filter = "Sheetmetal Template|*.psm"

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            SheetmetalTemplate = tmpFileDialog.FileName
        End If

    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        Dim tmpPropertiesToSearchList As New List(Of String)

        Dim s As String = ""
        For Each tmpRow As DataGridViewRow In DataGridView1.Rows
            If Not tmpRow.IsNewRow Then
                Dim SystemOrCustom As String = tmpRow.Cells("SystemOrCustom").Value
                If SystemOrCustom Is Nothing Then SystemOrCustom = ""
                Dim PropertyName As String = tmpRow.Cells("PropertyName").Value
                If PropertyName Is Nothing Then PropertyName = ""

                If Not PropertyName.Trim = "" Then
                    If SystemOrCustom.ToLower = "system" Or SystemOrCustom.ToLower = "custom" Then
                        tmpPropertiesToSearchList.Add($"{SystemOrCustom}.{PropertyName}")
                    Else
                        s = $"{s}    {PropertyName}{vbCrLf}"
                    End If
                End If
            End If
        Next

        If Not s = "" Then
            s = $"Type ('System' or 'Custom') missing{vbCrLf}{s}"
            MsgBox(s, vbOKOnly, "Property type not specified")
            Exit Sub
        End If

        Me.PropertiesToSearchList = tmpPropertiesToSearchList

        FMain.PropertiesData = Me.PropertiesData
        FMain.AssemblyTemplate = Me.AssemblyTemplate
        FMain.PartTemplate = Me.PartTemplate
        FMain.SheetmetalTemplate = Me.SheetmetalTemplate
        FMain.PropertiesToSearchList = Me.PropertiesToSearchList
        FMain.PropertyCacheDirectories = Me.PropertyCacheDirectories

        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub FormPropertySearchOptions_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.DialogResult = DialogResult.OK Then
            FMain.PropertyCacheOutOfDate = Me.CacheOutOfDate
        Else
            FMain.PropertyCacheOutOfDate = Me.CommittedCacheOutOfDate
        End If
    End Sub


    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim Info = New ProcessStartInfo()
        Info.FileName = "https://github.com/rmcanany/SolidEdgeStorekeeper#property-search"
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)
    End Sub

    Private Sub ButtonUpdateCache_Click(sender As Object, e As EventArgs) Handles ButtonUpdateCache.Click

        FMain.PropertiesData = Me.PropertiesData
        Me.PropertiesData = Me.PropertiesData.Copy

        FMain.AssemblyTemplate = Me.AssemblyTemplate
        FMain.PartTemplate = Me.PartTemplate
        FMain.SheetmetalTemplate = Me.SheetmetalTemplate

        FMain.PropertyCacheDirectories = Me.PropertyCacheDirectories
        Me.PropertyCacheDirectories = New List(Of String)
        For Each PropertyCacheDirectory In FMain.PropertyCacheDirectories
            Me.PropertyCacheDirectories.Add(PropertyCacheDirectory)
        Next

        Dim ActiveFileExtensionsList As New List(Of String)
        ActiveFileExtensionsList.AddRange({"*.asm", "*.par", "*.psm"})

        Dim FoundFiles As New List(Of String)
        For Each Dirname As String In FMain.PropertyCacheDirectories
            If IO.Directory.Exists(Dirname) Then
                FoundFiles.AddRange(FileIO.FileSystem.GetFiles(Dirname,
                                FileIO.SearchOption.SearchAllSubDirectories,
                                ActiveFileExtensionsList.ToArray))
            Else
                ' TODO: Look at using a logger for errors.  PropertiesCache.Update already needs one.
            End If
        Next

        If FMain.PropertiesCache Is Nothing Then
            FMain.PropertiesCache = New HCPropertiesCache(FMain)
        End If

        FMain.PropertiesCache.Update(FoundFiles, New Logger("CacheLogger", Nothing))

        Dim UP As New UtilsPreferences

        Dim Filename As String = UP.GetPropertiesCacheFilename(CheckExisting:=True)

        If Filename = "" Then
            Me.CacheOutOfDate = True
            Me.CommittedCacheOutOfDate = True
            Me.LabelUpdateCache.Text = "Update cache.  Last update: NA"
        Else
            Me.CacheOutOfDate = False
            Me.CommittedCacheOutOfDate = False
            Dim LastUpdate As String = IO.File.GetLastWriteTime(Filename).ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
            Me.LabelUpdateCache.Text = $"Update cache.  Last update: {LastUpdate}"
            FMain.TextBoxStatus.Text = "Cache updated"
            System.Windows.Forms.Application.DoEvents()
        End If

    End Sub

    Private Sub ButtonSelectDirectories_Click(sender As Object, e As EventArgs) Handles ButtonSelectDirectories.Click

        Dim FPCD As New FormPropertyCacheDirectories(Me.PropertyCacheDirectories, FMain.LibraryDirectory)

        If FPCD.ShowDialog = DialogResult.OK Then
            For Each Dirname As String In FPCD.PropertyCacheDirectories
                If Not Me.PropertyCacheDirectories.Contains(Dirname, StringComparer.OrdinalIgnoreCase) Then
                    Me.CacheOutOfDate = True
                End If
            Next
            Me.PropertyCacheDirectories = FPCD.PropertyCacheDirectories
        End If

    End Sub

    Private Sub ButtonAddProperty_Click(sender As Object, e As EventArgs) Handles ButtonAddProperty.Click
        Me.BeginInvoke(Sub() ShowPropertyPicker())
    End Sub

    Private Sub ShowPropertyPicker()
        Dim FPP As New FormPropertyPicker(_Caller:="Storekeeper")
        FPP.PropertiesData = Me.PropertiesData

        If FPP.ShowDialog() = DialogResult.OK Then
            Me.PropertiesData = FPP.PropertiesData

            DataGridView1.Rows.Add(FPP.ComboBoxPropertySet.Text, FPP.ComboBoxPropertyName.Text)

            If FPP.AvailableListHasNewItems Then Me.CacheOutOfDate = True
        End If
    End Sub

    Private Sub ButtonPopulateProperties_Click(sender As Object, e As EventArgs) Handles ButtonPopulateProperties.Click
        PropertiesData.Populate({AssemblyTemplate, PartTemplate, SheetmetalTemplate}.ToList, MaterialTable:="")
        Me.CacheOutOfDate = True
    End Sub

    Private Sub ButtonCustomizeProperties_Click(sender As Object, e As EventArgs) Handles ButtonCustomizeProperties.Click
        Dim FPLC As New FormPropertyListCustomize(_Caller:="Storekeeper")
        FPLC.PropertiesData = Me.PropertiesData

        If FPLC.ShowDialog = DialogResult.OK Then
            Me.PropertiesData = FPLC.PropertiesData

            If FPLC.AvailableListHasNewItems Then Me.CacheOutOfDate = True
        End If
    End Sub

End Class