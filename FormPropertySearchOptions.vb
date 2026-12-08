Public Class FormPropertySearchOptions

    Public Property FMain As Form_Main
    Public Property PropertiesData As HCPropertiesData

    Private Property PropertiesToSearchList As List(Of String)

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


    Public Sub New(_FMain As Form_Main)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        FMain = _FMain

    End Sub

    Private Sub FormPropertySearchOptions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PropertiesData = FMain.PropertiesData
        AssemblyTemplate = FMain.AssemblyTemplate
        PartTemplate = FMain.PartTemplate
        SheetmetalTemplate = FMain.SheetmetalTemplate

        PropertiesToSearchList = FMain.PropertiesToSearchList
        Me.CacheOutOfDate = FMain.PropertyCacheOutOfDate

        DataGridView1.AutoGenerateColumns = False

        If PropertiesToSearchList IsNot Nothing AndAlso PropertiesToSearchList.Count > 0 Then
            ' System.Title, Custom.Whatever, ...
            For Each PropString As String In PropertiesToSearchList
                Dim Splitter = PropString.Split(CChar("."))
                Dim SystemOrCustom As String = Splitter(0)
                Dim PropertyName As String = Splitter(1)
                DataGridView1.Rows.Add(SystemOrCustom, PropertyName)
            Next
        Else
            PropertiesToSearchList = New List(Of String)
        End If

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

        PropertiesData.Populate({AssemblyTemplate, PartTemplate, SheetmetalTemplate}.ToList, MaterialTable:="")

        PropertiesToSearchList.Clear()

        For Each tmpRow As DataGridViewRow In DataGridView1.Rows
            If Not tmpRow.IsNewRow Then
                Dim SystemOrCustom As String = tmpRow.Cells("SystemOrCustom").Value
                If SystemOrCustom Is Nothing Then SystemOrCustom = ""
                Dim PropertyName As String = tmpRow.Cells("PropertyName").Value
                If PropertyName Is Nothing Then PropertyName = ""

                If Not PropertyName.Trim = "" Then
                    If SystemOrCustom.ToLower = "system" Or SystemOrCustom.ToLower = "custom" Then
                        PropertiesToSearchList.Add($"{SystemOrCustom}.{PropertyName}")
                    Else
                        MsgBox($"{PropertyName}: Type ('System' or 'Custom') required", vbOKOnly)
                        Exit Sub
                    End If
                End If
            End If
        Next

        FMain.PropertiesData = PropertiesData
        FMain.AssemblyTemplate = AssemblyTemplate
        FMain.PartTemplate = PartTemplate
        FMain.SheetmetalTemplate = SheetmetalTemplate

        FMain.PropertiesToSearchList = PropertiesToSearchList

        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub FormPropertySearchOptions_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        FMain.PropertyCacheOutOfDate = Me.CacheOutOfDate
    End Sub


    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim Info = New ProcessStartInfo()
        Info.FileName = "https://github.com/rmcanany/SolidEdgeStorekeeper#property-search"
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)
    End Sub

    Private Sub ButtonUpdateCache_Click(sender As Object, e As EventArgs) Handles ButtonUpdateCache.Click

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
            Me.LabelUpdateCache.Text = "Update cache.  Last update: NA"
        Else
            Me.CacheOutOfDate = False
            Dim LastUpdate As String = IO.File.GetLastWriteTime(Filename).ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
            Me.LabelUpdateCache.Text = $"Update cache.  Last update: {LastUpdate}"
        End If

    End Sub

    Private Sub ButtonSelectDirectories_Click(sender As Object, e As EventArgs) Handles ButtonSelectDirectories.Click

        Dim FPCD As New FormPropertyCacheDirectories(FMain)

        If FPCD.ShowDialog = DialogResult.OK Then
            For Each Dirname As String In FPCD.PropertyCacheDirectories
                If Not FMain.PropertyCacheDirectories.Contains(Dirname, StringComparer.OrdinalIgnoreCase) Then
                    Me.CacheOutOfDate = True
                End If
            Next
            FMain.PropertyCacheDirectories = FPCD.PropertyCacheDirectories
        End If

    End Sub

End Class