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

                For Each PropSetNamePair As String In PropertiesToSearchList
                    DataGridView1.Rows.Add(PropSetNamePair)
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
                UtilsCommon.TruncateDirectoryLabel(LabelAssemblyTemplate, value)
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
                UtilsCommon.TruncateDirectoryLabel(LabelPartTemplate, value)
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
                UtilsCommon.TruncateDirectoryLabel(LabelSheetmetalTemplate, value)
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

    Public StopProcess As Boolean = False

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

        Dim UP As New UtilsPreferences
        tmpFileDialog.InitialDirectory = UP.GetPreferredDirFromFile(Me.AssemblyTemplate, "SETemplate")

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            AssemblyTemplate = tmpFileDialog.FileName
        End If

    End Sub

    Private Sub ButtonPartTemplate_Click(sender As Object, e As EventArgs) Handles ButtonPartTemplate.Click

        Dim tmpFileDialog As New OpenFileDialog
        tmpFileDialog.Title = "Select a part template"
        tmpFileDialog.Filter = "Part Template|*.par"

        Dim UP As New UtilsPreferences
        tmpFileDialog.InitialDirectory = UP.GetPreferredDirFromFile(Me.PartTemplate, "SETemplate", IO.Path.GetDirectoryName(Me.AssemblyTemplate))

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            PartTemplate = tmpFileDialog.FileName
        End If

    End Sub

    Private Sub ButtonSheetmetalTemplate_Click(sender As Object, e As EventArgs) Handles ButtonSheetmetalTemplate.Click

        Dim tmpFileDialog As New OpenFileDialog
        tmpFileDialog.Title = "Select a sheetmetal template"
        tmpFileDialog.Filter = "Sheetmetal Template|*.psm"

        Dim UP As New UtilsPreferences
        tmpFileDialog.InitialDirectory = UP.GetPreferredDirFromFile(Me.SheetmetalTemplate, "SETemplate", IO.Path.GetDirectoryName(Me.AssemblyTemplate))

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            SheetmetalTemplate = tmpFileDialog.FileName
        End If

    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        Dim tmpPropertiesToSearchList As New List(Of String)

        For Each tmpRow As DataGridViewRow In DataGridView1.Rows
            tmpPropertiesToSearchList.Add(tmpRow.Cells("PropertyName").Value)
        Next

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
        If ButtonCancel.Text = "Stop" Then
            StopProcess = True
        Else
            Me.DialogResult = DialogResult.Cancel
        End If
    End Sub

    Private Sub FormPropertySearchOptions_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If ButtonCancel.Text = "Stop" Then
            e.Cancel = True
            StopProcess = True
            Exit Sub
        End If

        If Me.DialogResult = DialogResult.OK Then
            FMain.PropertyCacheOutOfDate = Me.CacheOutOfDate
        Else
            FMain.PropertyCacheOutOfDate = Me.CommittedCacheOutOfDate
        End If
    End Sub


    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim Info = New ProcessStartInfo()
        Info.FileName = "https://github.com/rmcanany/SolidEdgeStorekeeper#property-search-options"
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)
    End Sub

    Private Sub ButtonUpdateCache_Click(sender As Object, e As EventArgs) Handles ButtonUpdateCache.Click

        ButtonUpdateCache.Capture = False  ' Otherwise, it takes two clicks of the stop button to end early.

        If ButtonCancel.Text = "Stop" Then Exit Sub  ' Guard from second click restarting the update.

        Dim UpdateLogger As New HCErrorLogger("Storekeeper")

        Dim CacheDirectoryLogger As Logger = UpdateLogger.AddLogger("Cache directory check")
        If Me.PropertyCacheDirectories.Count = 0 Then
            CacheDirectoryLogger.AddMessage("No search directories specified.  Select one or more and try again.")
            UpdateLogger.ReportErrors(UseMessageBox:=True)
            Exit Sub
        End If

        ' FormClosing event handles title bar form closure
        ButtonOK.Enabled = False
        ButtonSelectDirectories.Enabled = False
        ButtonAddProperty.Enabled = False
        ButtonPopulateProperties.Enabled = False

        ButtonCancel.Text = "Stop"
        ButtonCancel.BackColor = Color.Red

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

        Dim FoundFiles As New List(Of String)
        Dim FoundFilesComplete As Boolean = True

        Dim FoundFilesLogger As Logger = UpdateLogger.AddLogger("File search")
        Try
            Dim Options As New IO.EnumerationOptions With {.RecurseSubdirectories = True, .IgnoreInaccessible = True}

            Dim Extensions As New HashSet(Of String)({".asm", ".par", ".psm"}, StringComparer.OrdinalIgnoreCase)

            Dim Count As Integer = 0

            For Each Dirname As String In FMain.PropertyCacheDirectories
                If IO.Directory.Exists(Dirname) Then
                    Try
                        For Each Filename As String In IO.Directory.EnumerateFiles(Dirname, "*", Options)
                            If Extensions.Contains(IO.Path.GetExtension(Filename)) Then FoundFiles.Add(Filename)

                            Count += 1
                            If Count Mod 500 = 0 Then
                                FMain.TextBoxStatus.Text = $"Searching for files: {FoundFiles.Count} found"
                                System.Windows.Forms.Application.DoEvents()
                                If StopProcess Then
                                    FoundFilesComplete = False
                                    Exit For
                                End If
                            End If
                        Next
                        If StopProcess Then
                            FoundFilesComplete = False
                            Exit For   ' The inner Exit For only leaves the inner loop
                        End If
                    Catch ex As Exception
                        FoundFilesComplete = False
                        FoundFilesLogger.AddMessage($"Error searching {Dirname}.  Exception: {ex.Message}")
                    End Try
                Else
                    FoundFilesComplete = False
                    FoundFilesLogger.AddMessage($"Cache directory not found: '{Dirname}'")
                End If
            Next
        Catch ex As Exception
            FoundFilesComplete = False
            FoundFilesLogger.AddMessage($"Error reading files.  Exception: {ex.Message}")
        End Try

        If FoundFiles.Count = 0 Then FoundFilesLogger.AddMessage("No files found")

        Dim CacheUpdateOK As Boolean = False

        Dim CacheLogger As Logger = UpdateLogger.AddLogger("Cache update")
        Try
            If FMain.PropertiesCache Is Nothing Then
                ' Load problems don't matter here.  This Update rebuilds the cache anyway.
                FMain.PropertiesCache = New HCPropertiesCache(FMain, New Logger("Load (ignored)", Nothing))
            End If

            If Not StopProcess Then
                CacheUpdateOK = FMain.PropertiesCache.Update(FoundFiles, StopProcess, FoundFilesComplete, CacheLogger)
            End If

        Catch ex As Exception
            CacheLogger.AddMessage($"Error updating cache.  Exception: '{ex.Message}'")
        End Try

        Dim ResultsLogger As Logger = UpdateLogger.AddLogger("Cache update results")
        Try
            Dim UP As New UtilsPreferences

            Dim Filename As String = UP.GetPropertiesCacheFilename(CheckExisting:=True)

            If Filename = "" Then
                Me.CacheOutOfDate = True
                Me.CommittedCacheOutOfDate = True
                Me.LabelUpdateCache.Text = "Update cache.  Last update: NA"
                ResultsLogger.AddMessage("Cache not saved")
            Else
                Dim LastUpdate As String = IO.File.GetLastWriteTime(Filename).ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
                Me.LabelUpdateCache.Text = $"Update cache.  Last update: {LastUpdate}"

                If Not StopProcess Then
                    If FoundFilesComplete AndAlso CacheUpdateOK Then
                        Me.CacheOutOfDate = False
                        Me.CommittedCacheOutOfDate = False
                        FMain.TextBoxStatus.Text = "Cache updated"
                    Else
                        Me.CacheOutOfDate = True
                        Me.CommittedCacheOutOfDate = True
                        FMain.TextBoxStatus.Text = "Error reading files or building cache"
                    End If
                Else
                    Me.CacheOutOfDate = True
                    Me.CommittedCacheOutOfDate = True
                    FMain.TextBoxStatus.Text = "Cache partially updated"
                    ResultsLogger.AddMessage("Update halted by user.  Cache partially updated.")
                End If
                System.Windows.Forms.Application.DoEvents()
            End If
        Catch ex As Exception
            ResultsLogger.AddMessage($"Error reporting results.  Exception: '{ex.Message}'")
        End Try

        Me.StopProcess = False
        Me.ButtonCancel.Text = "Cancel"
        Me.ButtonCancel.BackColor = Color.Empty
        Me.ButtonCancel.UseVisualStyleBackColor = True

        ButtonOK.Enabled = True
        ButtonSelectDirectories.Enabled = True
        ButtonAddProperty.Enabled = True
        ButtonPopulateProperties.Enabled = True

        UpdateLogger.ReportErrors(UseMessageBox:=True)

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

            Dim AlreadyPresent As Boolean = False
            For Each tmpRow As DataGridViewRow In DataGridView1.Rows
                If tmpRow.Cells("PropertyName").Value = FPP.ComboBoxPropSetNamePair.Text Then
                    AlreadyPresent = True
                    Exit For
                End If
            Next

            If Not AlreadyPresent Then
                DataGridView1.Rows.Add(FPP.ComboBoxPropSetNamePair.Text)
            Else
                MsgBox($"Property already on the list '{FPP.ComboBoxPropSetNamePair.Text}'")
            End If

            If FPP.AvailableListHasNewItems Then Me.CacheOutOfDate = True
        End If
    End Sub

    Private Sub ButtonPopulateProperties_Click(sender As Object, e As EventArgs) Handles ButtonPopulateProperties.Click
        PropertiesData.Populate({AssemblyTemplate, PartTemplate, SheetmetalTemplate}.ToList)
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

    Private Sub LabelAssemblyTemplate_SizeChanged(sender As Object, e As EventArgs) Handles LabelAssemblyTemplate.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelAssemblyTemplate, Me.AssemblyTemplate)
    End Sub

    Private Sub LabelPartTemplate_SizeChanged(sender As Object, e As EventArgs) Handles LabelPartTemplate.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelPartTemplate, Me.PartTemplate)
    End Sub

    Private Sub LabelSheetmetalTemplate_SizeChanged(sender As Object, e As EventArgs) Handles LabelSheetmetalTemplate.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelSheetmetalTemplate, Me.SheetmetalTemplate)
    End Sub


End Class