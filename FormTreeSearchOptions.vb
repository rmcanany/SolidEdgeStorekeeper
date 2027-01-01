Option Strict On

'Imports Microsoft.WindowsAPICodePack.Dialogs.

Public Class FormTreeSearchOptions

    Private FMain As Form_Main

    Private _LibraryDirectory As String
    Public Property LibraryDirectory As String
        Get
            Return _LibraryDirectory
        End Get
        Set(value As String)
            _LibraryDirectory = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                UtilsCommon.TruncateDirectoryLabel(LabelLibraryDirectory, value)
            End If
        End Set
    End Property

    Private _TemplateDirectory As String
    Public Property TemplateDirectory As String
        Get
            Return _TemplateDirectory
        End Get
        Set(value As String)
            _TemplateDirectory = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                UtilsCommon.TruncateDirectoryLabel(LabelTemplateDirectory, value)
            End If
        End Set
    End Property

    Private _DataDirectory As String
    Public Property DataDirectory As String
        Get
            Return _DataDirectory
        End Get
        Set(value As String)
            _DataDirectory = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                UtilsCommon.TruncateDirectoryLabel(LabelDataDirectory, value)
            End If
        End Set
    End Property

    Private _MaterialTable As String
    Public Property MaterialTable As String
        Get
            Return _MaterialTable
        End Get
        Set(value As String)
            _MaterialTable = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                UtilsCommon.TruncateDirectoryLabel(LabelMaterialLibrary, value)
            End If
        End Set
    End Property

    Private _AlwaysReadExcel As Boolean
    Public Property AlwaysReadExcel As Boolean
        Get
            Return _AlwaysReadExcel
        End Get
        Set(value As Boolean)
            _AlwaysReadExcel = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxAlwaysReadExcel.Checked = value
            End If
        End Set
    End Property

    'Private _AutoPattern As Boolean
    'Public Property AutoPattern As Boolean
    '    Get
    '        Return _AutoPattern
    '    End Get
    '    Set(value As Boolean)
    '        _AutoPattern = value
    '        If Me.TableLayoutPanel1 IsNot Nothing Then
    '            CheckBoxAutoPattern.Checked = value
    '        End If
    '    End Set
    'End Property

    Private _AddProp As Boolean
    Public Property AddProp As Boolean
        Get
            Return _AddProp
        End Get
        Set(value As Boolean)
            _AddProp = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxAddProp.Checked = value
            End If
        End Set
    End Property

    Private _DisableFineThreadWarning As Boolean
    Public Property DisableFineThreadWarning As Boolean
        Get
            Return _DisableFineThreadWarning
        End Get
        Set(value As Boolean)
            _DisableFineThreadWarning = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxDisableFineThreadWarning.Checked = value
            End If
        End Set
    End Property

    Private _ProcessTemplateInBackground As Boolean
    Public Property ProcessTemplateInBackground As Boolean
        Get
            Return _ProcessTemplateInBackground
        End Get
        Set(value As Boolean)
            _ProcessTemplateInBackground = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxProcessTemplateInBackground.Checked = ProcessTemplateInBackground
            End If
        End Set
    End Property

    Private _FailedConstraintSuppress As Boolean
    Public Property FailedConstraintSuppress As Boolean
        Get
            Return _FailedConstraintSuppress
        End Get
        Set(value As Boolean)
            _FailedConstraintSuppress = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxFailedConstraintSuppress.Checked = FailedConstraintSuppress
            End If
        End Set
    End Property

    Private _FailedConstraintAllow As Boolean
    Public Property FailedConstraintAllow As Boolean
        Get
            Return _FailedConstraintAllow
        End Get
        Set(value As Boolean)
            _FailedConstraintAllow = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxFailedConstraintAllow.Checked = FailedConstraintAllow
            End If
        End Set
    End Property

    Private _SuspendMRU As Boolean
    Public Property SuspendMRU As Boolean
        Get
            Return _SuspendMRU
        End Get
        Set(value As Boolean)
            _SuspendMRU = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxSuspendMRU.Checked = SuspendMRU
            End If
        End Set
    End Property

    'Private _AllowCommaDelimiters As Boolean
    'Public Property AllowCommaDelimiters As Boolean
    '    Get
    '        Return _AllowCommaDelimiters
    '    End Get
    '    Set(value As Boolean)
    '        _AllowCommaDelimiters = value
    '        If Me.TableLayoutPanel1 IsNot Nothing Then
    '            CheckBoxAllowCommaDelimiters.Checked = AllowCommaDelimiters
    '        End If
    '    End Set
    'End Property

    'Private _AlwaysOnTop As Boolean
    'Public Property AlwaysOnTop As Boolean
    '    Get
    '        Return _AlwaysOnTop
    '    End Get
    '    Set(value As Boolean)
    '        _AlwaysOnTop = value
    '        If Me.TableLayoutPanel1 IsNot Nothing Then
    '            CheckBoxAlwaysOnTop.Checked = value
    '        End If
    '    End Set
    'End Property

    Private _IncludeDrawing As Boolean
    Public Property IncludeDrawing As Boolean
        Get
            Return _IncludeDrawing
        End Get
        Set(value As Boolean)
            _IncludeDrawing = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxIncludeDrawing.Checked = value
            End If
        End Set
    End Property

    Private _AlwaysOnTopRefreshTime As String
    Public Property AlwaysOnTopRefreshTime As String
        Get
            Return _AlwaysOnTopRefreshTime
        End Get
        Set(value As String)
            _AlwaysOnTopRefreshTime = value
            If Me.TextBoxAlwaysOnTopRefreshTime IsNot Nothing Then
                If Not TextBoxAlwaysOnTopRefreshTime.Text = _AlwaysOnTopRefreshTime Then
                    TextBoxAlwaysOnTopRefreshTime.Text = _AlwaysOnTopRefreshTime
                End If
            End If
        End Set
    End Property

    Private _PartPlacementTimeout As String
    Public Property PartPlacementTimeout As String
        Get
            Return _PartPlacementTimeout
        End Get
        Set(value As String)
            _PartPlacementTimeout = value
            If Me.TextBoxPartPlacementTimeout IsNot Nothing Then
                If Not TextBoxPartPlacementTimeout.Text = _PartPlacementTimeout Then
                    TextBoxPartPlacementTimeout.Text = _PartPlacementTimeout
                End If
            End If
        End Set
    End Property

    Private _UseXmlSchema As Boolean
    Public Property UseXmlSchema As Boolean
        Get
            Return _UseXmlSchema
        End Get
        Set(value As Boolean)
            _UseXmlSchema = value
            If Me.IsHandleCreated Then
                CheckBoxUseXmlSchema.Checked = _UseXmlSchema
                ButtonEditSchema.Visible = _UseXmlSchema
                LabelEditSchema.Visible = _UseXmlSchema
                CheckBoxAlwaysReadExcel.Visible = Not _UseXmlSchema
            End If
        End Set
    End Property

    Public Property XmlEditorFilename As String

    Private _CheckNewVersion As Boolean
    Public Property CheckNewVersion As Boolean
        Get
            Return _CheckNewVersion
        End Get
        Set(value As Boolean)
            _CheckNewVersion = value
            If Me.TableLayoutPanel1 IsNot Nothing Then
                CheckBoxCheckNewVersion.Checked = value
            End If
        End Set
    End Property


    Public Sub New(_FMain As Form_Main)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.FMain = _FMain

    End Sub

    Private Sub FormOptions_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If Not FMain.LibraryDirectory = "" Then
            Me.LibraryDirectory = Me.FMain.LibraryDirectory
        Else
            Me.LibraryDirectory = "Select a directory to store your standard parts"
        End If

        If Not FMain.DataDirectory = "" Then
            Me.DataDirectory = Me.FMain.DataDirectory
        Else
            Me.DataDirectory = "Select a directory with your data files"
        End If

        If Not FMain.TemplateDirectory = "" Then
            Me.TemplateDirectory = Me.FMain.TemplateDirectory
        Else
            Me.TemplateDirectory = "Select a directory with your standard part templates"
        End If

        If Not FMain.MaterialTable = "" Then
            Me.MaterialTable = Me.FMain.MaterialTable
        Else
            Me.MaterialTable = "Select a material table"
        End If


        Me.AlwaysReadExcel = FMain.AlwaysReadExcel
        Me.AddProp = FMain.AddProp
        Me.DisableFineThreadWarning = FMain.DisableFineThreadWarning
        Me.ProcessTemplateInBackground = FMain.ProcessTemplateInBackground
        Me.FailedConstraintSuppress = FMain.FailedConstraintSuppress
        Me.FailedConstraintAllow = FMain.FailedConstraintAllow
        Me.SuspendMRU = FMain.SuspendMRU
        Me.IncludeDrawing = FMain.IncludeDrawing
        Me.AlwaysOnTopRefreshTime = FMain.AlwaysOnTopRefreshTime
        Me.PartPlacementTimeout = FMain.PartPlacementTimeout
        Me.CheckNewVersion = FMain.CheckNewVersion
        Me.UseXmlSchema = FMain.UseXmlSchema
        Me.XmlEditorFilename = FMain.XmlEditorFilename

    End Sub

    Private Sub ButtonLibraryDirectory_Click(sender As Object, e As EventArgs) Handles ButtonLibraryDirectory.Click
        Dim tmpFolderDialog As New Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
        tmpFolderDialog.IsFolderPicker = True

        Dim UP As New UtilsPreferences
        tmpFolderDialog.InitialDirectory = UP.GetPreferredDirFromDir(IO.Path.GetDirectoryName(Me.LibraryDirectory), "StorekeeperPreferences")

        If tmpFolderDialog.ShowDialog() = DialogResult.OK Then
            Me.LibraryDirectory = tmpFolderDialog.FileName
        End If

    End Sub

    Private Sub ButtonTemplateDirectory_Click(sender As Object, e As EventArgs) Handles ButtonTemplateDirectory.Click
        Dim tmpFolderDialog As New Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
        tmpFolderDialog.IsFolderPicker = True

        Dim UP As New UtilsPreferences
        tmpFolderDialog.InitialDirectory = UP.GetPreferredDirFromDir(IO.Path.GetDirectoryName(Me.TemplateDirectory), "StorekeeperPreferences")

        If tmpFolderDialog.ShowDialog() = DialogResult.OK Then
            Me.TemplateDirectory = tmpFolderDialog.FileName
        End If

    End Sub

    Private Sub ButtonDataDirectory_Click(sender As Object, e As EventArgs) Handles ButtonDataDirectory.Click
        Dim tmpFolderDialog As New Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
        tmpFolderDialog.IsFolderPicker = True

        Dim UP As New UtilsPreferences
        tmpFolderDialog.InitialDirectory = UP.GetPreferredDirFromDir(IO.Path.GetDirectoryName(Me.DataDirectory), "StorekeeperPreferences")

        If tmpFolderDialog.ShowDialog() = DialogResult.OK Then
            Me.DataDirectory = tmpFolderDialog.FileName
        End If

    End Sub

    Private Sub ButtonMaterialLibrary_Click(sender As Object, e As EventArgs) Handles ButtonMaterialLibrary.Click
        Dim tmpFileDialog As New OpenFileDialog
        tmpFileDialog.Title = "Select a material library"
        tmpFileDialog.Filter = "Material Library files|*.mtl"

        Dim UP As New UtilsPreferences
        tmpFileDialog.InitialDirectory = UP.GetPreferredDirFromFile(Me.MaterialTable, "SEMaterialTable")

        If tmpFileDialog.ShowDialog() = DialogResult.OK Then
            Me.MaterialTable = tmpFileDialog.FileName
        End If

    End Sub



    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        If Me.TemplateDirectory(Me.TemplateDirectory.Count - 1) = "\" Then
            Me.TemplateDirectory = Me.TemplateDirectory.Substring(0, Me.TemplateDirectory.Count - 1)
        End If

        Dim PreviousDataDirectory As String = FMain.DataDirectory
        Dim PreviousTemplateDirectory As String = FMain.TemplateDirectory

        Me.FMain.LibraryDirectory = Me.LibraryDirectory
        Me.FMain.DataDirectory = Me.DataDirectory
        Me.FMain.TemplateDirectory = Me.TemplateDirectory
        FMain.MaterialTable = Me.MaterialTable

        FMain.AlwaysReadExcel = Me.AlwaysReadExcel
        FMain.AddProp = Me.AddProp
        FMain.DisableFineThreadWarning = Me.DisableFineThreadWarning
        FMain.ProcessTemplateInBackground = Me.ProcessTemplateInBackground
        FMain.FailedConstraintSuppress = Me.FailedConstraintSuppress
        FMain.FailedConstraintAllow = Me.FailedConstraintAllow
        FMain.SuspendMRU = Me.SuspendMRU
        FMain.IncludeDrawing = Me.IncludeDrawing

        Dim tmpRefreshTime As Integer = 0
        Try
            tmpRefreshTime = CInt(Me.AlwaysOnTopRefreshTime)
            If tmpRefreshTime < 100 Then tmpRefreshTime = 100
            Me.AlwaysOnTopRefreshTime = CStr(tmpRefreshTime)
        Catch ex As Exception
            Me.AlwaysOnTopRefreshTime = "1000"
        End Try
        FMain.AlwaysOnTopRefreshTime = Me.AlwaysOnTopRefreshTime

        Dim tmpPartPlacementTimeoutTime As Integer = 0
        Try
            tmpPartPlacementTimeoutTime = CInt(Me.PartPlacementTimeout)
            If tmpPartPlacementTimeoutTime < 3000 Then tmpPartPlacementTimeoutTime = 3000
            Me.PartPlacementTimeout = CStr(tmpPartPlacementTimeoutTime)
        Catch ex As Exception
            Me.PartPlacementTimeout = "30000"
        End Try
        FMain.PartPlacementTimeout = Me.PartPlacementTimeout

        FMain.CheckNewVersion = Me.CheckNewVersion
        FMain.UseXmlSchema = Me.UseXmlSchema
        FMain.XmlEditorFilename = Me.XmlEditorFilename

        If Not PreviousDataDirectory = Me.DataDirectory Then
            FMain.ReloadXml()
        End If

        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub CheckBoxAddProp_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAddProp.CheckedChanged
        Me.AddProp = CheckBoxAddProp.Checked
    End Sub

    Private Sub CheckBoxDisableFineThreadWarning_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxDisableFineThreadWarning.CheckedChanged
        Me.DisableFineThreadWarning = CheckBoxDisableFineThreadWarning.Checked
    End Sub

    Private Sub CheckBoxCheckNewVersion_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxCheckNewVersion.CheckedChanged
        Me.CheckNewVersion = CheckBoxCheckNewVersion.Checked
    End Sub

    Private Sub CheckBoxAlwaysReadExcel_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAlwaysReadExcel.CheckedChanged
        Me.AlwaysReadExcel = CheckBoxAlwaysReadExcel.Checked
    End Sub

    Private Sub CheckBoxAutoPattern_CheckedChanged(sender As Object, e As EventArgs)
        'Me.AutoPattern = CheckBoxAutoPattern.Checked
    End Sub

    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim Info = New ProcessStartInfo()
        Info.FileName = "https://github.com/rmcanany/SolidEdgeStorekeeper#tree-search"
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)

    End Sub

    Private Sub CheckBoxProcessTemplateInBackground_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxProcessTemplateInBackground.CheckedChanged
        Me.ProcessTemplateInBackground = CheckBoxProcessTemplateInBackground.Checked
    End Sub

    Private Sub CheckBoxFailedConstraintSuppress_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxFailedConstraintSuppress.CheckedChanged
        Me.FailedConstraintSuppress = CheckBoxFailedConstraintSuppress.Checked
        Me.FailedConstraintAllow = Not Me.FailedConstraintSuppress
    End Sub

    Private Sub CheckBoxFailedConstraintAllow_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxFailedConstraintAllow.CheckedChanged
        Me.FailedConstraintAllow = CheckBoxFailedConstraintAllow.Checked
        Me.FailedConstraintSuppress = Not Me.FailedConstraintAllow
    End Sub

    Private Sub CheckBoxSuspendMRU_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxSuspendMRU.CheckedChanged
        Me.SuspendMRU = CheckBoxSuspendMRU.Checked
    End Sub

    'Private Sub CheckBoxAllowCommaDelimiters_CheckedChanged(sender As Object, e As EventArgs)
    '    AllowCommaDelimiters = CheckBoxAllowCommaDelimiters.Checked
    'End Sub

    Private Sub CheckBoxAlwaysOnTop_CheckedChanged(sender As Object, e As EventArgs)
        'Me.AlwaysOnTop = CheckBoxAlwaysOnTop.Checked
    End Sub

    Private Sub CheckBoxIncludeDrawing_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxIncludeDrawing.CheckedChanged
        Me.IncludeDrawing = CheckBoxIncludeDrawing.Checked
    End Sub

    Private Sub TextBoxAlwaysOnTopRefreshTime_TextChanged(sender As Object, e As EventArgs) Handles TextBoxAlwaysOnTopRefreshTime.TextChanged
        Me.AlwaysOnTopRefreshTime = TextBoxAlwaysOnTopRefreshTime.Text
    End Sub

    Private Sub TextBoxPartPlacementTimeout_TextChanged(sender As Object, e As EventArgs) Handles TextBoxPartPlacementTimeout.TextChanged
        Me.PartPlacementTimeout = TextBoxPartPlacementTimeout.Text
    End Sub

    Private Sub CheckBoxUseXmlSchema_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxUseXmlSchema.CheckedChanged
        Me.UseXmlSchema = CheckBoxUseXmlSchema.Checked
    End Sub

    Private Sub ButtonEditSchema_Click(sender As Object, e As EventArgs) Handles ButtonEditSchema.Click

        If ModifierKeys = Keys.Shift Then
            Me.XmlEditorFilename = ""
        End If

        Dim ErrorMessages As New List(Of String)

        Dim SchemaFilename As String = $"{Me.DataDirectory}\StorekeeperSchema.xml"
        Dim Path = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
        Dim XmlNotepadDirectory As String = $"{Path}\LovettSoftware\XmlNotepad"

        If Not IO.Directory.Exists(Me.DataDirectory) Then
            ErrorMessages.Add($"Data directory not found '{Me.DataDirectory}'")
        End If
        If Not IO.File.Exists(SchemaFilename) Then
            ErrorMessages.Add($"Schema file not found '{SchemaFilename}'")
        End If

        If Not IO.File.Exists(Me.XmlEditorFilename) Then
            Dim s As String = "Xml Editor not found.  Select the executable."
            MsgBox(s)

            Dim tmpFileDialog As New Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog

            If IO.Directory.Exists(XmlNotepadDirectory) Then
                tmpFileDialog.InitialDirectory = XmlNotepadDirectory
            End If

            If tmpFileDialog.ShowDialog = DialogResult.OK Then
                Me.XmlEditorFilename = tmpFileDialog.FileName
            Else
                ErrorMessages.Add("XML Editor not found")
            End If
        End If

        If ErrorMessages.Count = 0 Then
            Diagnostics.Process.Start(Me.XmlEditorFilename, SchemaFilename)
        Else
            Dim s As String = ""
            For Each s1 As String In ErrorMessages
                s = $"{s1}{vbCrLf}"
            Next
            MsgBox(s)
        End If

    End Sub

    Private Sub ButtonReloadXml_Click(sender As Object, e As EventArgs) Handles ButtonReloadXml.Click
        FMain.ReloadXml()
    End Sub

    Private Sub LabelDataDirectory_SizeChanged(sender As Object, e As EventArgs) Handles LabelDataDirectory.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelDataDirectory, Me.DataDirectory)
    End Sub

    Private Sub LabelLibraryDirectory_SizeChanged(sender As Object, e As EventArgs) Handles LabelLibraryDirectory.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelLibraryDirectory, Me.LibraryDirectory)
    End Sub

    Private Sub LabelTemplateDirectory_SizeChanged(sender As Object, e As EventArgs) Handles LabelTemplateDirectory.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelTemplateDirectory, Me.TemplateDirectory)
    End Sub

    Private Sub LabelMaterialLibrary_SizeChanged(sender As Object, e As EventArgs) Handles LabelMaterialLibrary.SizeChanged
        UtilsCommon.TruncateDirectoryLabel(LabelMaterialLibrary, Me.MaterialTable)
    End Sub

End Class