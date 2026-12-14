Option Strict On

Imports System.Text.RegularExpressions
Imports System.Xml
Imports Microsoft.WindowsAPICodePack.Dialogs


Public Class Form_Main

    Private Property Version As String = "2026.2"
    Public Property PreviewVersion As String = ""  ' Empty string if not a preview

    Private Property SearchingTVFilename As Boolean = False

    Private _SelectedNodeFullPath As String
    Public Property SelectedNodeFullPath As String
        Get
            Return _SelectedNodeFullPath
        End Get
        Set(value As String)
            _SelectedNodeFullPath = value
            If Me.XmlDoc IsNot Nothing Then
                UpdatePropertyTab()

                ' Deal with possible multiple entries in MaterialFormula

                '%{MaterialFormula}:STEEL
                '%{MaterialFormula}:STAINLESS, NYLON, TITANIUM, Wood\, Walnut

                Dim MaterialFormulas As List(Of Prop) = Props.GetPropsOfType("SEPropertyFormulaMaterial")

                If MaterialFormulas.Count > 0 Then

                    ' Use the lowest material formula in the tree
                    Dim LastIdx As Integer = MaterialFormulas.Count - 1
                    Dim MaterialName = MaterialFormulas(LastIdx).Value  ' Can be a single value or comma delimited list

                    ' Temporarily replace escaped commas for splitting
                    MaterialName = MaterialName.Replace("\,", "LITERALCOMMA")
                    Dim tmpMaterialsList As List(Of String) = MaterialName.Split(CChar(",")).ToList

                    ' Restore escaped commas and trim whitespace
                    For i = 0 To tmpMaterialsList.Count - 1
                        tmpMaterialsList(i) = tmpMaterialsList(i).Replace("LITERALCOMMA", ",").Trim
                    Next

                    Me.MaterialsList = tmpMaterialsList

                    If Me.ActiveMaterial = "" Then
                        If Me.MaterialsList.Count = 0 Then
                            ' No materials defined.  No action needed.
                        ElseIf Me.MaterialsList.Count = 1 Then
                            ' Only one material found.  Use it.
                            Me.ActiveMaterial = Me.MaterialsList(0)
                        Else
                            ' Prompt
                            'MsgBox("Select a material", vbOKOnly, "Select a Material")

                        End If
                    End If

                End If

                'MaterialFormulas(LastIdx).Value = MaterialName

            End If
        End Set
    End Property

    Public Property LibraryDirectory As String
    Public Property TemplateDirectory As String
    Public Property DataDirectory As String
    Public Property MaterialTable As String
    Public Property AlwaysReadExcel As Boolean

    Private _AutoPattern As Boolean
    Public Property AutoPattern As Boolean
        Get
            Return _AutoPattern
        End Get
        Set(value As Boolean)
            _AutoPattern = value
            If Me.TabControl1 IsNot Nothing Then
                If AutoPattern Then
                    ButtonAutoPattern.Image = My.Resources.auto_pattern_enabled
                Else
                    ButtonAutoPattern.Image = My.Resources.auto_pattern_disabled
                End If
            End If
        End Set
    End Property

    Public Property AddProp As Boolean
    Public Property DisableFineThreadWarning As Boolean
    Public Property CheckNewVersion As Boolean
    Public Property PropertiesToSearchList As List(Of String)
    Public Property PropertiesData As HCPropertiesData
    Public Property PropertiesCache As HCPropertiesCache
    Public Property AssemblyTemplate As String
    Public Property PartTemplate As String
    Public Property SheetmetalTemplate As String
    Private Property AlwaysOnTopTimer As Timer
    Public Property AlwaysOnTopRefreshTime As String

    Private _AlwaysOnTop As Boolean
    Public Property AlwaysOnTop As Boolean
        Get
            Return _AlwaysOnTop
        End Get
        Set(value As Boolean)
            _AlwaysOnTop = value
            If Me.TabControl1 IsNot Nothing Then
                If AlwaysOnTop Then
                    If AlwaysOnTopTimer IsNot Nothing Then AlwaysOnTopTimer.Start()
                    ButtonAlwaysOnTop.Image = My.Resources.always_on_top_enabled
                Else
                    If AlwaysOnTopTimer IsNot Nothing Then AlwaysOnTopTimer.Stop()
                    ButtonAlwaysOnTop.Image = My.Resources.always_on_top_disabled
                End If
            End If
        End Set
    End Property

    Private _SaveInLibrary As Boolean
    Public Property SaveInLibrary As Boolean
        Get
            Return _SaveInLibrary
        End Get
        Set(value As Boolean)
            _SaveInLibrary = value
            If Me.TabControl1 IsNot Nothing Then
                If SaveInLibrary Then ComboBoxSaveIn.Text = "Library"
            End If
        End Set
    End Property

    Private _SaveInAssemblyDirectory As Boolean
    Public Property SaveInAssemblyDirectory As Boolean
        Get
            Return _SaveInAssemblyDirectory
        End Get
        Set(value As Boolean)
            _SaveInAssemblyDirectory = value
            If Me.TabControl1 IsNot Nothing Then
                If SaveInAssemblyDirectory Then ComboBoxSaveIn.Text = "Assy Dir"
            End If
        End Set
    End Property

    Private _SaveInOther As Boolean
    Public Property SaveInOther As Boolean
        Get
            Return _SaveInOther
        End Get
        Set(value As Boolean)
            _SaveInOther = value
            If Me.TabControl1 IsNot Nothing Then
                If SaveInOther Then ComboBoxSaveIn.Text = "Other"
            End If
        End Set
    End Property

    'Public Property AssemblyDirectory As String

    'Private _PrePopulate As Boolean
    'Public Property PrePopulate As Boolean
    '    Get
    '        Return _PrePopulate
    '    End Get
    '    Set(value As Boolean)
    '        _PrePopulate = value
    '        If Me.TabControl1 IsNot Nothing Then

    '            ButtonPrepopulate.Checked = PrePopulate
    '            ButtonAddToLibrary.Visible = PrePopulate
    '            LabelAddToLibrary.Visible = PrePopulate

    '            If PrePopulate Then
    '                Me.Cursor = Cursors.WaitCursor
    '                TreeView1.CheckBoxes = True
    '                ButtonPrepopulate.Image = My.Resources.icons8_Checkbox_Checked
    '                LabelPrePopulate.BackColor = System.Drawing.Color.Orange
    '                Me.Cursor = Cursors.Default
    '            Else
    '                ButtonPrepopulate.Image = My.Resources.icons8_Checkbox_Unchecked
    '                LabelPrePopulate.BackColor = System.Drawing.Color.Transparent
    '                TreeView1.CheckBoxes = False
    '                TreeView1.CollapseAll()
    '                TreeView1.Nodes(0).Expand()
    '            End If
    '        End If
    '    End Set
    'End Property

    Public Property FileLogger As Logger
    Public Property ProcessTemplateInBackground As Boolean = True
    Public Property FailedConstraintSuppress As Boolean
    Public Property FailedConstraintAllow As Boolean = True
    Public Property SuspendMRU As Boolean = False
    Public Property XmlDoc As System.Xml.XmlDocument
    Public Property AddToLibraryOnly As Boolean
    Public Property SEApp As SolidEdgeFramework.Application
    Public Property AsmDoc As SolidEdgeAssembly.AssemblyDocument
    Public Property IncludeDrawing As Boolean

    Private _MaterialsList As List(Of String)
    Public Property MaterialsList As List(Of String)
        Get
            Return _MaterialsList
        End Get
        Set(value As List(Of String))
            _MaterialsList = value
            If Me.ComboBoxMaterials IsNot Nothing Then
                If Not Me.SearchingTVFilename Then
                    ComboBoxMaterials.Items.Clear()
                    ComboBoxMaterials.Items.Add("")
                    For Each s As String In _MaterialsList
                        ComboBoxMaterials.Items.Add(s)
                    Next
                    If _MaterialsList.Contains(Me.ActiveMaterial) Then
                        ComboBoxMaterials.Text = Me.ActiveMaterial
                    Else
                        Me.ActiveMaterial = ""  ' Should take care of the combobox automatically
                    End If

                    ' Set combobox width
                    ' https://stackoverflow.com/questions/4842160/auto-width-of-comboboxs-content
                    Dim ComboboxAbsoluteMaxWidth = 150
                    Dim PreviousWidth = ComboBoxMaterials.Width
                    Dim MaxWidth = 0
                    For Each s As String In _MaterialsList
                        Dim tmpWidth = TextRenderer.MeasureText(s, ComboBoxMaterials.Font).Width
                        If tmpWidth > MaxWidth Then MaxWidth = tmpWidth
                    Next
                    MaxWidth += 20
                    ComboBoxMaterials.DropDownWidth = MaxWidth
                    If MaxWidth > PreviousWidth Then
                        If MaxWidth <= ComboboxAbsoluteMaxWidth Then
                            ComboBoxMaterials.Size = New Drawing.Size(MaxWidth, 25)
                        End If
                    End If

                End If
            End If
        End Set
    End Property

    Private _ActiveMaterial As String
    Public Property ActiveMaterial As String
        Get
            Return _ActiveMaterial
        End Get
        Set(value As String)
            _ActiveMaterial = value
            If Me.ComboBoxMaterials IsNot Nothing Then
                If Not SearchingTVFilename Then
                    If Not ComboBoxMaterials.Text = _ActiveMaterial Then ComboBoxMaterials.Text = _ActiveMaterial
                End If
            End If
        End Set
    End Property

    Public Property PartPlacementTimeout As String

    Private _FavoritesOnly As Boolean
    Public Property FavoritesOnly As Boolean
        Get
            Return _FavoritesOnly
        End Get
        Set(value As Boolean)
            _FavoritesOnly = value
            If Me.ButtonFavoritesOnly IsNot Nothing Then
                If _FavoritesOnly Then
                    ButtonFavoritesOnly.Image = My.Resources.favorites_enabled
                Else
                    ButtonFavoritesOnly.Image = My.Resources.favorites_disabled
                End If
            End If
        End Set
    End Property



    Private Property Props As Props
    Private Property TemplateDoc As SolidEdgeFramework.SolidEdgeDocument
    Public Property AssemblyPasteComplete As Boolean
    Private Property NodeCount As Integer
    Private Property ErrorLogger As HCErrorLogger
    Private Property StringToXmlDict As Dictionary(Of String, String)
    Private Property StringFromXmlDict As Dictionary(Of String, String)

    'Private Property ThreadFaceStyleName As String
    Private _UseXmlSchema As Boolean
    Public Property UseXmlSchema As Boolean
        Get
            Return _UseXmlSchema
        End Get
        Set(value As Boolean)
            _UseXmlSchema = value
            If Me.LabelSchema IsNot Nothing Then
                Me.LabelSchema.Visible = _UseXmlSchema
            End If
        End Set
    End Property

    Public Property XmlEditorFilename As String

    Public Property PropertyCacheDirectories As List(Of String)
    Public Property PropertyCacheOutOfDate As Boolean


    ' https://community.sw.siemens.com/s/question/0D5Vb00000Krsy5KAB/handling-events-how-to-use-help-example
    ' https://github.com/SolidEdgeCommunity/Samples/blob/master/General/EventHandling/vb/EventHandling/MainForm.vb
    Public SEAppEvents As SolidEdgeFramework.DISEApplicationEvents_Event

    Private Sub Startup()

        Dim Splash As New FormSplash()
        Splash.Show()
        Splash.UpdateStatus("Initializing")

        PopulateStringToXmlDicts()

        OleMessageFilter.Register()

        TextBoxStatus.Text = ""

        'AddHandler TreeView1.AfterSelect, AddressOf TreeView1_AfterSelect
        AddHandler TreeView1.NodeMouseClick, AddressOf TreeView1_NodeMouseClick

        Me.Props = New Props

        Dim UP As New UtilsPreferences

        Dim tmpStartupDirectory As String = UP.GetStartupDirectory


        ' ###### CANNOT START WITH THESE ERRORS ######

        Try
            SEApp = CType(MarshalHelper.GetActiveObject("SolidEdge.Application", throwOnError:=True), SolidEdgeFramework.Application)
        Catch ex As Exception
            MsgBox("Solid Edge must be running for the program to start.", vbOKOnly, "Solid Edge Not Found")
            End
        End Try

        Dim ErrorMessage As String = ""
        Dim Suffix As String = "SE2025"

        Dim tmpDirList As New List(Of String) From {UP.GetDefaultDataDirectory(Suffix), UP.GetDefaultTemplatesDirectory(Suffix)}
        For Each d As String In tmpDirList
            If Not IO.Directory.Exists(d) Then ErrorMessage = $"{ErrorMessage}  {d}{vbCrLf}"
        Next

        If Not ErrorMessage = "" Then
            ErrorMessage = $"Cannot continue without the following directories{vbCrLf}{ErrorMessage}{vbCrLf}{vbCrLf}"
            ErrorMessage = $"{ErrorMessage}If you cloned the program from the repo, "
            ErrorMessage = $"{ErrorMessage}please see the Installation section of the Readme "
            ErrorMessage = $"{ErrorMessage}to learn how to get the missing files. "
            MsgBox(ErrorMessage, vbOKOnly, "Startup Not Successful")
            End
        End If


        ' ###### SETUP ######

        Dim tmpPreferencesDirectory As String = UP.GetPreferencesDirectory
        If Not IO.Directory.Exists(tmpPreferencesDirectory) Then
            ' First run.  Set defaults.
            Me.AlwaysReadExcel = True
            Me.AutoPattern = True
            Me.AddProp = False
            Me.DisableFineThreadWarning = False
            Me.CheckNewVersion = True
            Me.AlwaysOnTop = False
            Me.SaveInLibrary = True
            Me.SaveInAssemblyDirectory = False
            Me.SaveInOther = False
            Me.ProcessTemplateInBackground = False
            Me.FailedConstraintSuppress = False
            Me.FailedConstraintAllow = True
            Me.SuspendMRU = False
            Me.IncludeDrawing = False
            Me.ActiveMaterial = ""
            Me.AlwaysOnTopRefreshTime = "1000"
            Me.PartPlacementTimeout = "60000"
            Me.FavoritesOnly = False
            Me.UseXmlSchema = True
        End If

        UP.CreatePreferencesDirectory(Me)
        UP.GetFormMainSettings(Me)
        UP.CreateFilenameCharmap()
        'UP.CreateThreadFaceStyleNameFile()
        'Me.ThreadFaceStyleName = UP.GetThreadFaceStyleName

        'Me.UseXmlSchema = True

        LoadXml(Splash)

        If Me.MaterialsList Is Nothing Then
            Me.MaterialsList = New List(Of String)
        End If
        If Me.PropertiesToSearchList Is Nothing Then
            Me.PropertiesToSearchList = New List(Of String)
        End If
        If Me.PropertyCacheDirectories Is Nothing Then
            Me.PropertyCacheDirectories = New List(Of String)
        End If

        Dim ColIdx As Integer
        DataGridViewVendorParts.Columns.Clear()
        ColIdx = DataGridViewVendorParts.Columns.Add("Filename", "Filename")
        DataGridViewVendorParts.Columns(ColIdx).Width = 150
        ColIdx = DataGridViewVendorParts.Columns.Add("Path", "Path")
        DataGridViewVendorParts.Columns(ColIdx).Width = 50
        For i = 0 To PropertiesToSearchList.Count - 1
            Dim PropString As String = PropertiesToSearchList(i)
            ColIdx = DataGridViewVendorParts.Columns.Add($"Prop_{i + 1}", PropString)
            DataGridViewVendorParts.Columns(ColIdx).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Next

        Me.PropertiesData = New HCPropertiesData("Storekeeper")  ' Automatically loads saved settings if any.

        Splash.UpdateStatus("Checking version")

        UP.CheckVersionFormat(Me.Version)

        ' Form title
        Me.Text = String.Format("Solid Edge Storekeeper {0}", Me.Version)
        If Not Me.PreviewVersion = "" Then Me.Text = $"{Me.Text} Preview {Me.PreviewVersion}"

        If Me.CheckNewVersion Then
            UP.CheckForNewerVersion(Me.Version)
        End If

        TextBoxStatus.Text = $"{Me.NodeCount} items available"

        Splash.UpdateStatus("Initializing timer")

        If Me.AlwaysOnTopRefreshTime Is Nothing OrElse Me.AlwaysOnTopRefreshTime = "" Then
            Me.AlwaysOnTopRefreshTime = "1000"
        End If
        Dim tmpInterval As Integer = 1000
        Try
            tmpInterval = CInt(Me.AlwaysOnTopRefreshTime)
            If tmpInterval < 100 Then tmpInterval = 100
            Me.AlwaysOnTopRefreshTime = CStr(tmpInterval)
        Catch ex As Exception
            Me.AlwaysOnTopRefreshTime = CStr(tmpInterval)
        End Try
        AlwaysOnTopTimer = New Timer
        AlwaysOnTopTimer.Interval = tmpInterval
        AddHandler AlwaysOnTopTimer.Tick, AddressOf HandleAlwaysOnTopTimerTick
        If Me.AlwaysOnTop Then AlwaysOnTopTimer.Start()

        ' Trigger an update
        If Me.SelectedNodeFullPath Is Nothing Then Me.SelectedNodeFullPath = ""
        Me.SelectedNodeFullPath = Me.SelectedNodeFullPath

        Splash.Close()

        If Not IO.File.Exists(Me.MaterialTable) Then
            MsgBox($"Specify a material table before continuing.{vbCrLf}It is set on the Tree Search Options page.", vbOKOnly, "Specify a Material Table")
        End If

    End Sub


    ' ###### PROCESS SELECTED ITEM ######

    Private Function CheckStartConditions(
        PropertySearchFilename As String,
        ErrorLogger As Logger
        ) As Boolean

        Dim Success As Boolean = True
        Dim IsTreeSearch = PropertySearchFilename = ""

        If Not IO.Directory.Exists(Me.LibraryDirectory) Then
            Success = False
            ErrorLogger.AddMessage($"Library directory not found '{Me.LibraryDirectory}'")
        End If

        If IsTreeSearch Then
            If Not IO.Directory.Exists(Me.TemplateDirectory) Then
                Success = False
                ErrorLogger.AddMessage($"Template directory not found '{Me.TemplateDirectory}'")
            End If
            If Not IO.Directory.Exists(Me.DataDirectory) Then
                Success = False
                ErrorLogger.AddMessage($"Data directory not found '{Me.DataDirectory}'")
            End If
            If Not IO.File.Exists(Me.MaterialTable) Then
                Success = False
                ErrorLogger.AddMessage($"Material table not found '{Me.MaterialTable}'")
            End If
            If Me.ActiveMaterial = "" And Me.MaterialsList.Count > 0 Then
                Success = False
                ErrorLogger.AddMessage($"Select a material")
            End If

        Else
            If PropertiesToSearchList.Count = 0 Then
                Success = False
                ErrorLogger.AddMessage("Enter at least one property to search on the options page")
            End If
            If Not IO.File.Exists(Me.AssemblyTemplate) Then
                Success = False
                ErrorLogger.AddMessage($"Assembly template not found '{Me.AssemblyTemplate}'")
            End If
            If Not IO.File.Exists(Me.PartTemplate) Then
                Success = False
                ErrorLogger.AddMessage($"Part template not found '{Me.PartTemplate}'")
            End If
            If Not IO.File.Exists(Me.SheetmetalTemplate) Then
                Success = False
                ErrorLogger.AddMessage($"Sheetmetal template not found '{Me.SheetmetalTemplate}'")
            End If
        End If

        If SEApp Is Nothing Then
            Success = False
            ErrorLogger.AddMessage("Unable to connect to Solid Edge")
        End If

        If SEApp IsNot Nothing Then
            Try
                AsmDoc = CType(SEApp.ActiveDocument, SolidEdgeAssembly.AssemblyDocument)
            Catch ex As Exception
                Success = False
                ErrorLogger.AddMessage("No assembly file active.  This command requires a running instance of Solid Edge with an assembly file active")
            End Try
        End If

        'If Not Me.PrePopulate Then
        '    If SEApp IsNot Nothing And AsmDoc IsNot Nothing AndAlso AsmDoc.Path = "" Then
        '        Success = False
        '        ErrorLogger.AddMessage("Assembly must be saved before adding parts")
        '    End If
        'End If

        If SEApp IsNot Nothing And AsmDoc IsNot Nothing AndAlso AsmDoc.Path = "" Then
            Success = False
            ErrorLogger.AddMessage("Assembly must be saved before adding parts")
        End If

        If SEApp IsNot Nothing Then
            Dim MaterialTableFolder As String
            Dim MaterialTableFolderObject As Object = Nothing

            Dim MTFConstant As SolidEdgeFramework.ApplicationGlobalConstants
            MTFConstant = SolidEdgeFramework.ApplicationGlobalConstants.seApplicationGlobalMatTableFolder

            Try
                SEApp.GetGlobalParameter(MTFConstant, MaterialTableFolderObject)
                MaterialTableFolder = CStr(MaterialTableFolderObject)
                If Not Me.MaterialTable.Contains(MaterialTableFolder) Then
                    Success = False
                    ErrorLogger.AddMessage($"Material table not in required folder: '{MaterialTableFolder}'")
                End If
            Catch ex As Exception
                Success = False
                ErrorLogger.AddMessage("Unable to connect to Solid Edge")
            End Try
        End If

        Return Success
    End Function

    Public Function Process(
        Optional PropertySearchFilename As String = "",
        Optional Replace As Boolean = False,
        Optional ReplaceAll As Boolean = False,
        Optional ErrorLogger As Logger = Nothing
        ) As Boolean

        Dim Proceed As Boolean = True

        If ErrorLogger Is Nothing Then ErrorLogger = Me.FileLogger

        If Not CheckStartConditions(PropertySearchFilename, ErrorLogger) Then
            TextBoxStatus.Text = ""
            Return False
        End If

        SEAppEvents = CType(SEApp.ApplicationEvents, SolidEdgeFramework.DISEApplicationEvents_Event)


        ' ###### GET FILE AND TEMPLATE NAMES ######

        Dim Result = DoGetTemplateAndFilename(PropertySearchFilename, SubLogger:=ErrorLogger)
        Dim TemplateName As String = Result.TemplateName
        Dim Filename As String = Result.Filename

        If PropertySearchFilename.Trim = "" Then
            If TemplateName = "" OrElse Filename = "" Then
                Proceed = False
            End If
        End If


        ' ###### CREATE PART IF NEEDED ######

        If Proceed AndAlso Not IO.File.Exists(Filename) Then
            Proceed = DoCreatePart(TemplateName, Filename, ErrorLogger)
        End If


        ' ###### ADD PART TO ASSEMBLY ######

        If Proceed AndAlso Not AddToLibraryOnly Then
            Me.TopMost = False
            System.Windows.Forms.Application.DoEvents()
            SEApp.Activate()
            SEApp.DoIdle()

            If Not (Replace OrElse ReplaceAll) Then
                Proceed = DoAddPart(Filename, ErrorLogger)
            Else
                Proceed = DoReplacePart(Filename, Replace, ReplaceAll, ErrorLogger)
            End If

        End If

        If Me.AlwaysOnTop Then
            Me.TopMost = True
            System.Windows.Forms.Application.DoEvents()
            Me.TopMost = False
        End If

        TextBoxStatus.Text = ""

        Return Proceed

    End Function

    Private Function DoGetTemplateAndFilename(
        PropertySearchFilename As String,
        SubLogger As Logger
        ) As (TemplateName As String, Filename As String)

        Dim TemplateName As String = ""
        Dim Filename As String = ""

        If Not PropertySearchFilename = "" Then
            Filename = PropertySearchFilename.Trim
        Else
            TextBoxStatus.Text = "Getting template name"
            Dim tmpLogger As Logger = SubLogger.AddLogger("Get template and file name")
            TemplateName = GetTemplateNameFormula(ErrorLogger:=tmpLogger)
            If TemplateName = "" Then
                TextBoxStatus.Text = ""
                tmpLogger.AddMessage("Unable to get template or file name")
            Else
                TextBoxStatus.Text = "Getting filename"
                Filename = GetFilenameFromPropsFormula(IO.Path.GetExtension(TemplateName), tmpLogger)
                If Filename = "" Then
                    TextBoxStatus.Text = ""
                    tmpLogger.AddMessage("Unable to get file name")
                End If
            End If
        End If

        Return (TemplateName.Trim, Filename.Trim)
    End Function

    Private Function DoCreatePart(
        TemplateName As String,
        Filename As String,
        SubLogger As Logger
        ) As Boolean

        Dim Proceed As Boolean = True

        If Me.SuspendMRU Then
            ' API in SE2020 and earlier does not have SuspendMRU
            Try
                SEApp.SuspendMRU()
            Catch ex As Exception
            End Try
        End If

        TextBoxStatus.Text = $"Opening '{IO.Path.GetFileName(TemplateName)}'"
        Dim SEDoc As SolidEdgeFramework.SolidEdgeDocument = Nothing

        If Proceed Then
            Try
                If Me.ProcessTemplateInBackground Then
                    SEDoc = CType(SEApp.Documents.Open(TemplateName, 8), SolidEdgeFramework.SolidEdgeDocument)
                Else
                    SEDoc = CType(SEApp.Documents.Open(TemplateName), SolidEdgeFramework.SolidEdgeDocument)
                End If
                SEApp.DoIdle()
            Catch ex As Exception
                Proceed = False
                SubLogger.AddMessage($"Unable to open template '{IO.Path.GetFileName(TemplateName)}'.  Exception: {ex.Message}")
            End Try
        End If

        If Proceed Then
            TextBoxStatus.Text = "Creating directory"
            Try
                Dim Dir As String = IO.Path.GetDirectoryName(Filename)
                If Not IO.Directory.Exists(Dir) Then
                    IO.Directory.CreateDirectory(Dir)
                End If
            Catch ex As Exception
                Proceed = False
                SubLogger.AddMessage($"Unable to create directory for '{Filename}'.  Exception: {ex.Message}")
            End Try
        End If

        If Proceed Then
            TextBoxStatus.Text = $"Saving '{IO.Path.GetFileName(Filename)}'"
            Try
                SEDoc.SaveAs(Filename)
                SEApp.DoIdle()
            Catch ex As Exception
                Proceed = False
                SubLogger.AddMessage($"Unable to save as '{IO.Path.GetFileName(Filename)}'.  Exception: {ex.Message}")
            End Try
        End If

        If Proceed Then
            Try
                Proceed = DoUpdateParameters(SEDoc, TemplateName, SubLogger)
            Catch ex As Exception
                Proceed = False
                SubLogger.AddMessage($"Unable to update all parameters.  Exception: {ex.Message}")
            End Try
        End If

        If Proceed Then
            TextBoxStatus.Text = "Saving file"
            Try
                SEDoc.Save()
                SEApp.DoIdle()
            Catch ex As Exception
                Proceed = False
                SubLogger.AddMessage($"Unable to save '{IO.Path.GetFileName(Filename)}'.  Exception: {ex.Message}")
            End Try
        End If

        If SEDoc IsNot Nothing Then SEDoc.Close()
        SEApp.DoIdle()

        If Me.SuspendMRU Then
            Try
                SEApp.ResumeMRU()
            Catch ex As Exception
            End Try
        End If

        Return Proceed
    End Function

    Private Function DoUpdateParameters(
         SEDoc As SolidEdgeFramework.SolidEdgeDocument,
         TemplateName As String,
         SubLogger As Logger
         ) As Boolean

        Dim Proceed As Boolean = True

        If Proceed Then
            TextBoxStatus.Text = "Processing variables"
            Dim tmpLogger As Logger = SubLogger.AddLogger("Process variables")
            Proceed = ProcessVariables(SEApp, SEDoc, tmpLogger)
        End If

        If Proceed Then
            TextBoxStatus.Text = "Processing parameters"
            Dim tmpLogger As Logger = SubLogger.AddLogger("Process parameters")
            Proceed = ProcessParameters(SEApp, SEDoc, tmpLogger)
        End If

        If Proceed Then
            TextBoxStatus.Text = "Processing SE properties" ' Follows ProcessVariables so exposed variables are up-to-date.
            Dim tmpLogger As Logger = SubLogger.AddLogger("Process SE properties")
            Proceed = ProcessSEProperties(SEApp, SEDoc, tmpLogger)
        End If

        If Proceed AndAlso Me.IncludeDrawing Then ' Follows the others so the drawing views are up-to-date.
            TextBoxStatus.Text = "Copy template drawing if present"
            Dim tmpLogger As Logger = SubLogger.AddLogger("Copy template drawing")
            ' If CopyTemplateDrawing does not succeed, ignore it.
            CopyTemplateDrawing(SEApp, SEDoc, TemplateName, tmpLogger)
        End If

        Return Proceed
    End Function

    Private Function DoAddPart(
        Filename As String,
        SubLogger As Logger
        ) As Boolean

        Dim Proceed As Boolean = True

        TextBoxStatus.Text = $"Adding '{IO.Path.GetFileName(Filename)}'"

        Dim Occurrences As SolidEdgeAssembly.Occurrences = AsmDoc.Occurrences
        Dim PreviousOccurrencesCount As Integer = Occurrences.Count
        Dim Occurrence As SolidEdgeAssembly.Occurrence

        AddHandler SEAppEvents.AfterCommandRun, AddressOf DISEApplicationEvents_AfterCommandRun
        SEApp.DoIdle()
        AssemblyPasteComplete = False

        Try
            Clipboard.Clear()
            Clipboard.SetText(Filename)
            SEApp.StartCommand(CType(SolidEdgeConstants.AssemblyCommandConstants.AssemblyEditPaste, SolidEdgeFramework.SolidEdgeCommandConstants))

            ' Wait for Paste command to complete
            Dim ElapsedMilliseconds As Integer = 0
            Dim SleepMilliseconds As Integer = 500
            Dim SelectToolConstant = SolidEdgeConstants.AssemblyCommandConstants.AssemblyAssemblyToolsSelect
            While Not AssemblyPasteComplete
                Threading.Thread.Sleep(SleepMilliseconds)
                ElapsedMilliseconds += SleepMilliseconds
                If ElapsedMilliseconds >= CInt(Me.PartPlacementTimeout) Then
                    AssemblyPasteComplete = True
                    Proceed = False
                    SubLogger.AddMessage("Place part command timed out.")
                    SEApp.StartCommand(CType(SelectToolConstant, SolidEdgeFramework.SolidEdgeCommandConstants))
                End If
                'SEApp.DoIdle()
            End While
        Catch ex As Exception
            Proceed = False
            SubLogger.AddMessage($"Could not add part.  Please try again. Exception: {ex.Message}")
        End Try

        RemoveHandler SEAppEvents.AfterCommandRun, AddressOf DISEApplicationEvents_AfterCommandRun

        If Proceed AndAlso Me.AutoPattern AndAlso Occurrences.Count > PreviousOccurrencesCount Then
            Occurrence = CType(Occurrences(Occurrences.Count - 1), SolidEdgeAssembly.Occurrence)
            MaybePatternOccurrence(Occurrence, PiggybackOccurrences:=Nothing, SubLogger)
        End If

        Return Proceed
    End Function

    Private Function DoReplacePart(
        Filename As String,
        Replace As Boolean,
        ReplaceAll As Boolean,
        SubLogger As Logger
        ) As Boolean

        Dim Proceed As Boolean = True

        TextBoxStatus.Text = $"Replacing selected with '{IO.Path.GetFileName(Filename)}'"

        If SEApp.ActiveSelectSet.Count = 0 Then
            Proceed = False
            SubLogger.AddMessage("No parts selected")
        Else
            Dim Occurrence As SolidEdgeAssembly.Occurrence = Nothing
            Dim OccurrenceFilename As String = ""

            Try
                Occurrence = CType(SEApp.ActiveSelectSet.Item(1), SolidEdgeAssembly.Occurrence)
                OccurrenceFilename = Occurrence.OccurrenceFileName
            Catch ex As Exception
                Proceed = False
                SubLogger.AddMessage($"Selected object is not an assembly occurrence. Exception: {ex.Message}")
            End Try

            Dim SEDoc As SolidEdgeAssembly.AssemblyDocument = Nothing

            If Proceed Then
                Try
                    SEDoc = CType(SEApp.ActiveDocument, SolidEdgeAssembly.AssemblyDocument)
                Catch ex As Exception
                    Proceed = False
                    SubLogger.AddMessage($"Active SE file is not an assembly. Exception: {ex.Message}")
                End Try
            End If

            If Proceed Then
                If Not (Occurrence.Type = SolidEdgeFramework.ObjectType.igPart OrElse Occurrence.Type = SolidEdgeFramework.ObjectType.igSubAssembly) Then
                    Proceed = False
                    SubLogger.AddMessage("Selected object is not a part or subassembly")
                Else

                    Try
                        SEApp.DelayCompute = True

                        Dim Occurrences As New List(Of SolidEdgeAssembly.Occurrence)

                        If ReplaceAll Then
                            For i = 1 To SEDoc.Occurrences.Count
                                If SEDoc.Occurrences.Item(i).OccurrenceFileName = OccurrenceFilename Then
                                    Occurrences.Add(SEDoc.Occurrences.Item(i))
                                End If
                            Next
                        Else
                            Occurrences.Add(Occurrence)
                        End If

                        Try
                            If Me.FailedConstraintSuppress Then
                                Dim SuppressConstant = SolidEdgeAssembly.ConstraintReplacementConstants.seConstraintReplacementSuppress
                                SEDoc.ReplaceComponents(Occurrences.ToArray, Filename, SuppressConstant)
                            ElseIf Me.FailedConstraintAllow Then
                                Dim AllowConstant = SolidEdgeAssembly.ConstraintReplacementConstants.seConstraintReplacementNone
                                SEDoc.ReplaceComponents(Occurrences.ToArray, Filename, AllowConstant)
                            Else
                                Proceed = False
                                SubLogger.AddMessage("Option not set for treatment of failed constraints.  Set it on the Tree Search Options dialog.")
                            End If
                        Catch ex As Exception
                            Proceed = False
                            Dim tmpOccurrenceFilename = IO.Path.GetFileName(OccurrenceFilename)
                            Dim tmpFilename = IO.Path.GetFileName(Filename)
                            If ReplaceAll Then
                                SubLogger.AddMessage($"Unable to replace all '{tmpOccurrenceFilename}' with '{tmpFilename}'. Exception: {ex.Message}")
                            Else
                                SubLogger.AddMessage($"Unable to replace '{tmpOccurrenceFilename}' with '{tmpFilename}'. Exception: {ex.Message}")
                            End If
                        End Try

                        SEApp.ActiveSelectSet.RefreshDisplay()
                    Finally
                        SEApp.DelayCompute = False
                    End Try

                End If

            End If
        End If

        Return Proceed
    End Function


    Private Function CopyTemplateDrawing(
        SEApp As SolidEdgeFramework.Application,
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ModelTemplateName As String,
        ErrorLogger As Logger
        ) As Boolean

        Dim Success As Boolean = True

        Dim DraftTemplateName As String = IO.Path.ChangeExtension(ModelTemplateName, "dft")
        Dim DraftName As String = IO.Path.ChangeExtension(SEDoc.FullName, "dft")
        Dim DraftDoc As SolidEdgeDraft.DraftDocument

        If Not IO.File.Exists(DraftTemplateName) Then
            Return True
        Else
            If Me.ProcessTemplateInBackground Then
                DraftDoc = CType(SEApp.Documents.Open(DraftTemplateName, 8), SolidEdgeDraft.DraftDocument)
            Else
                DraftDoc = CType(SEApp.Documents.Open(DraftTemplateName), SolidEdgeDraft.DraftDocument)
            End If
            SEApp.DoIdle()

            DraftDoc.SaveAs(DraftName)
            SEApp.DoIdle()

            Dim ModelLinks As SolidEdgeDraft.ModelLinks = DraftDoc.ModelLinks

            If ModelLinks IsNot Nothing Then
                For Each ModelLink As SolidEdgeDraft.ModelLink In ModelLinks
                    Dim tmpFilename As String = Nothing
                    If ModelLink.IsAssemblyFamilyMember Then
                        tmpFilename = ModelLink.FileName.Split("!"c)(0)
                    Else
                        tmpFilename = ModelLink.FileName
                    End If
                    If tmpFilename = ModelTemplateName Then
                        Try
                            ModelLink.ChangeSource(SEDoc.FullName)
                            SEApp.DoIdle()
                        Catch ex As Exception
                            Success = False
                            ErrorLogger.AddMessage("Unable to change drawing link")
                        End Try
                    End If
                Next
            End If

            For Each Sheet As SolidEdgeDraft.Sheet In DraftDoc.Sheets
                If Sheet.SectionType = SolidEdgeDraft.SheetSectionTypeConstants.igWorkingSection Then
                    For Each DrawingView As SolidEdgeDraft.DrawingView In Sheet.DrawingViews
                        Try
                            DrawingView.Update()
                            SEApp.DoIdle()
                        Catch ex As Exception
                            Success = False
                            ErrorLogger.AddMessage("Unable to update drawing view")
                        End Try
                    Next
                End If
            Next

            DraftDoc.Save()
            SEApp.DoIdle()
            DraftDoc.Close()
            SEApp.DoIdle()
        End If

        Return Success
    End Function

    Private Function ProcessVariables(
        SEApp As SolidEdgeFramework.Application,
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ErrorLogger As Logger
        ) As Boolean

        Dim Success As Boolean = True

        Dim UC As New UtilsCommon

        Dim VariableProps As List(Of Prop) = Props.GetPropsOfType("Variable")
        Dim VariableDict As Dictionary(Of String, SolidEdgeFramework.variable) = UC.GetDocVariables(SEDoc)

        SEApp.DelayCompute = True

        For Each Prop As Prop In VariableProps
            If VariableDict.Keys.Contains(Prop.Name) Then
                Try
                    VariableDict(Prop.Name).Formula = Prop.Value
                Catch ex As Exception
                    ErrorLogger.AddMessage($"Cannot process value for '{Prop.Name}'.  Exception: '{ex.Message}'")
                End Try
            Else
                ErrorLogger.AddMessage($"Variable not found: '{Prop.Name}'")
            End If
        Next

        SEApp.DelayCompute = False
        SEApp.DoIdle()

        If Not Me.ProcessTemplateInBackground And Success Then
            Select Case UC.GetDocType(SEDoc)
                Case "asm"
                    SEApp.StartCommand(CType(SolidEdgeConstants.AssemblyCommandConstants.AssemblyViewFit, SolidEdgeFramework.SolidEdgeCommandConstants))
                Case "par", "psm"
                    SEApp.StartCommand(CType(SolidEdgeConstants.PartCommandConstants.PartViewFit, SolidEdgeFramework.SolidEdgeCommandConstants))
            End Select
        End If

        Return Success
    End Function

    Private Function ProcessParameters(
        SEApp As SolidEdgeFramework.Application,
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ErrorLogger As Logger
        ) As Boolean

        Dim Success As Boolean = True
        Dim UC As New UtilsCommon

        Dim ParameterStrings As List(Of Prop) = Props.GetPropsOfType("ParameterString")
        If ParameterStrings.Count = 0 Then Return True
        Dim Prop = ParameterStrings(0)
        Dim ThreadDescription = Prop.Value

        'Dim UnitsFormulas As List(Of Prop) = Props.GetPropsOfType("UnitsOfMeasure")
        'If UnitsFormulas.Count = 0 Then Return False
        'Dim UnitOfMeasure As String = UnitsFormulas(0).Value

        Dim Models As SolidEdgePart.Models = Nothing
        Dim Model As SolidEdgePart.Model
        Dim HoleData As SolidEdgePart.HoleData = Nothing

        Select Case UC.GetDocType(SEDoc)
            Case "par"
                Dim tmpSEDoc As SolidEdgePart.PartDocument = CType(SEDoc, SolidEdgePart.PartDocument)
                Models = tmpSEDoc.Models
            Case "psm"
                Dim tmpSEDoc As SolidEdgePart.SheetMetalDocument = CType(SEDoc, SolidEdgePart.SheetMetalDocument)
                Models = tmpSEDoc.Models
        End Select

        Model = CType(Models(0), SolidEdgePart.Model)

        If Model.Threads Is Nothing And Model.Holes Is Nothing Then
            Return True
        End If

        Dim ExternalThreads As SolidEdgePart.Threads = Model.Threads
        Dim ThreadedHoles As List(Of SolidEdgePart.Hole) = Nothing

        If Model.Holes.Count > 0 Then
            For Each Hole As SolidEdgePart.Hole In Model.Holes
                Dim tmpHoleData As SolidEdgePart.HoleData = CType(Hole.HoleData, SolidEdgePart.HoleData)
                Dim SubType As String = tmpHoleData.SubType
                If SubType.Contains("Thread", StringComparison.OrdinalIgnoreCase) Then
                    ThreadedHoles.Add(Hole)
                End If
            Next
        End If

        Dim HasExternalThreads As Boolean = ExternalThreads.Count > 0
        Dim HasThreadedHoles As Boolean = ThreadedHoles IsNot Nothing AndAlso ThreadedHoles.Count > 0

        If HasExternalThreads And HasThreadedHoles Then
            ErrorLogger.AddMessage("Cannot currently process models with both threaded holes AND external threads")
            Return False
        End If

        If HasExternalThreads Then
            Dim Thread As SolidEdgePart.Thread = CType(ExternalThreads(0), SolidEdgePart.Thread)
            HoleData = CType(Thread.HoleData, SolidEdgePart.HoleData)
        ElseIf HasThreadedHoles Then
            Dim Hole As SolidEdgePart.Hole = ThreadedHoles(0)
            HoleData = CType(Hole.HoleData, SolidEdgePart.HoleData)
        End If

        If HoleData IsNot Nothing Then

            'Select Case UnitOfMeasure.ToLower
            '    Case "inch"
            '        HoleData.Standard = "ANSI Inch"
            '    Case "mm"
            '        HoleData.Standard = "ISO Metric"
            'End Select

            HoleData.ThreadDescription = ThreadDescription
            HoleData.Size = ThreadDescription

            If Not Me.DisableFineThreadWarning And HasExternalThreads And ThreadDescription.ToLower.Contains("unf") Then
                ErrorLogger.AddMessage("Cannot correctly create external fine threads.  See command Help for details.")
            End If

            UpdateThreadTexture(SEDoc, ThreadDescription)
        End If


        Return Success
    End Function

    Private Function ProcessSEProperties(
        SEApp As SolidEdgeFramework.Application,
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ErrorLogger As Logger
        ) As Boolean

        ' DescriptionProperty Type="SEPropertyName"	%{Custom.Description}
        ' HardwareProperty Type="SEPropertyName"	%{System.Hardware}
        ' MaterialProperty Type="SEPropertyName"	%{System.Material}

        ' DescriptionFormula Type="SEPropertyFormulaString"	FHCS %{Description} X %{Length}
        ' HardwareFormula Type="SEPropertyFormulaBoolean"	TRUE
        ' MaterialFormula Type="SEPropertyFormulaMaterial"	STEEL, STAINLESS, BRASS, NYLON

        Dim Success As Boolean = True

        Dim SEPropertyNames As List(Of Prop) = Props.GetPropsOfType("SEPropertyName")

        Dim StringFormulas As List(Of Prop) = Props.GetPropsOfType("SEPropertyFormulaString")
        Dim BooleanFormulas As List(Of Prop) = Props.GetPropsOfType("SEPropertyFormulaBoolean")
        Dim MaterialFormulas As List(Of Prop) = Props.GetPropsOfType("SEPropertyFormulaMaterial")

        Dim UC As New UtilsCommon

        For Each StringFormula As Prop In StringFormulas
            Dim PropName As String = StringFormula.Name.Replace("Formula", "Property") ' DescriptionFormula -> DescriptionProperty
            Dim SEPropertyNameProp As Prop = Props.GetProp(PropName) ' .Value = %{Custom.Description}
            If SEPropertyNames.Contains(SEPropertyNameProp) Then
                Dim PropertySetName As String = UC.PropSetFromFormula(SEPropertyNameProp.Value) ' Custom
                Dim PropertyName As String = UC.PropNameFromFormula(SEPropertyNameProp.Value) ' Description
                Dim Value = Props.SubstitutePropFormulas(StringFormula.Value, Me.ActiveMaterial, ErrorLogger) ' shcs_%{Name}_%{Length}.par -> shcs_0.250-20_0.500.par
                If Value Is Nothing Then
                    Success = False
                    ErrorLogger.AddMessage($"Unable to process formula {StringFormula.Value}")
                Else
                    UC.SetPropValue(SEDoc, PropertySetName, PropertyName, ModelLinkIdx:=0, AddProp, Value)
                End If
            End If
        Next

        For Each BooleanFormula As Prop In BooleanFormulas
            Dim PropName As String = BooleanFormula.Name.Replace("Formula", "Property") ' HardwareFormula -> HardwareProperty
            Dim SEPropertyNameProp As Prop = Props.GetProp(PropName) ' .Value = %{System.Hardware}
            If SEPropertyNames.Contains(SEPropertyNameProp) Then
                Dim PropertySetName As String = UC.PropSetFromFormula(SEPropertyNameProp.Value) ' System
                Dim PropertyName As String = UC.PropNameFromFormula(SEPropertyNameProp.Value) ' Hardware
                Try
                    Dim Value = CBool(BooleanFormula.Value)
                    UC.SetPropValue(SEDoc, PropertySetName, PropertyName, ModelLinkIdx:=0, AddProp, Value)
                Catch ex As Exception
                    Success = False
                    ErrorLogger.AddMessage($"Unable to process formula {BooleanFormula.Value}")
                End Try
            End If
        Next

        If MaterialFormulas IsNot Nothing AndAlso MaterialFormulas.Count > 0 Then
            Dim MaterialFormula As Prop = MaterialFormulas(MaterialFormulas.Count - 1)

            Dim UM As New UtilsMaterials
            Dim SubLogger As Logger = ErrorLogger.AddLogger("Update material")

            Dim PropName As String = MaterialFormula.Name.Replace("Formula", "Property") ' MaterialFormula -> MaterialProperty
            Dim SEPropertyNameProp As Prop = Props.GetProp(PropName) ' .Value = %{System.Material}
            If SEPropertyNames.Contains(SEPropertyNameProp) Then
                Dim PropertySetName As String = UC.PropSetFromFormula(SEPropertyNameProp.Value) ' System
                Dim PropertyName As String = UC.PropNameFromFormula(SEPropertyNameProp.Value) ' Material
                'Dim Value = MaterialFormula.Value ' STEEL
                Dim Value = Me.ActiveMaterial
                If Not Value = "" Then
                    UC.SetPropValue(SEDoc, PropertySetName, PropertyName, ModelLinkIdx:=0, AddProp, Value)
                    UM.UpdateMaterialFromMaterialTable(SEApp, SEDoc, Me.MaterialTable, False, True, False, "", Nothing, False, False, SubLogger)
                Else
                    ErrorLogger.AddMessage("Active material not set")
                End If

            End If
        End If

        Return Success
    End Function


    Private Sub UpdateThreadTexture(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ThreadDescription As String)

        Dim UC As New UtilsCommon

        Dim VariableDict As Dictionary(Of String, SolidEdgeFramework.variable) = UC.GetDocVariables(SEDoc)

        If Not VariableDict.Keys.Contains("ThreadTextureLength") Then Exit Sub

        Dim ThreadFaceStyle As SolidEdgeFramework.FaceStyle = Nothing

        Dim DocType As String = UC.GetDocType(SEDoc)

        Select Case DocType
            Case = "asm"
                Dim tmpSEDoc As SolidEdgeAssembly.AssemblyDocument = CType(SEDoc, SolidEdgeAssembly.AssemblyDocument)
                tmpSEDoc.GetBaseStyle(SolidEdgeAssembly.AssemblyBaseStylesConstants.seAssemblyThreadedCylindersStyle, ThreadFaceStyle)
            Case = "par"
                Dim tmpSEDoc As SolidEdgePart.PartDocument = CType(SEDoc, SolidEdgePart.PartDocument)
                tmpSEDoc.GetBaseStyle(SolidEdgePart.PartBaseStylesConstants.seThreadedCylindersBaseStyle, ThreadFaceStyle)
            Case = "psm"
                Dim tmpSEDoc As SolidEdgePart.SheetMetalDocument = CType(SEDoc, SolidEdgePart.SheetMetalDocument)
                tmpSEDoc.GetBaseStyle(SolidEdgePart.PartBaseStylesConstants.seThreadedCylindersBaseStyle, ThreadFaceStyle)
            Case Else
                MsgBox($"{Me.Name} DocType '{DocType}' not recognized")
        End Select

        If ThreadFaceStyle Is Nothing Then Exit Sub

        Dim Length As Double ' Populated (in document file units) in GetValueEx next.
        VariableDict("ThreadTextureLength").GetValueEx(Length, SolidEdgeFramework.seUnitsTypeConstants.seUnitsType_Document)

        ' The Thread FaceStyle texture image contains 7 threads
        ' We need to compute how many threads need to be shown
        ' Then divide 7 by the number to get the correct number for TextureScaleY

        ' Thread pitch will be in document units
        ' Not likely in a library file, but should handle mm in Ansi files and vice versa.
        Dim Pitch As Double = -1

        Dim DocDistanceUnits As String = GetSEDocDistanceUnits(SEDoc) ' "inch" or "millimeter"
        If DocDistanceUnits = "" Then Exit Sub

        If IsAnsi(ThreadDescription) And IsIso(ThreadDescription) Then Exit Sub
        If Not (IsAnsi(ThreadDescription) Or IsIso(ThreadDescription)) Then Exit Sub

        If IsAnsi(ThreadDescription) Then
            Pitch = GetAnsiPitch(ThreadDescription)
            If DocDistanceUnits = "millimeter" Then
                Pitch = Pitch * 25.4
            End If
        End If
        If IsIso(ThreadDescription) Then
            Pitch = GetIsoPitch(ThreadDescription)
            If DocDistanceUnits = "inch" Then
                Pitch = Pitch / 25.4
            End If
        End If

        If Pitch <= 0 Then Exit Sub

        Dim NumThreads As Double = Length / Pitch

        ThreadFaceStyle.TextureScaleY = CSng(7 / NumThreads)

    End Sub

    Private Function GetSEDocDistanceUnits(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument
        ) As String
        Dim DistanceUnits As String = ""

        For Each UnitOfMeasure As SolidEdgeFramework.UnitOfMeasure In SEDoc.UnitsOfMeasure
            If UnitOfMeasure.Type = SolidEdgeConstants.UnitTypeConstants.igUnitDistance Then
                If UnitOfMeasure.Units = SolidEdgeConstants.UnitOfMeasureLengthReadoutConstants.seLengthInch Then
                    DistanceUnits = "inch"
                ElseIf UnitOfMeasure.Units = SolidEdgeConstants.UnitOfMeasureLengthReadoutConstants.seLengthMillimeter Then
                    DistanceUnits = "millimeter"
                End If
            End If
            If Not DistanceUnits = "" Then Exit For
        Next

        Return DistanceUnits
    End Function

    Private Function IsAnsi(ThreadDescription As String) As Boolean
        Return ThreadDescription.Contains("-")
    End Function

    Private Function IsIso(ThreadDescription As String) As Boolean
        Return ThreadDescription.Trim.StartsWith("M")
    End Function

    Private Function GetAnsiPitch(
        ThreadDescription As String
        ) As Double
        Dim Pitch As Double = -1

        '  #8-32 UNC
        ' 1/4-28 UNF
        If ThreadDescription.Contains("-") Then
            Dim s As String = ThreadDescription.Split(CChar("-"))(1) ' '#8-32 UNC' -> '32 UNC'
            s = s.Split(CChar(" "))(0) ' '32 UNC' -> '32'
            s = s.Replace(",", ".").Trim ' ' 0,35' -> '0.35'
            Try
                Dim TPI As Double = CDbl(s)
                Pitch = 1 / TPI
            Catch ex As Exception
                Pitch = -1
            End Try
        End If

        Return Pitch
    End Function

    Private Function GetIsoPitch(
        ThreadDescription As String
        ) As Double
        Dim Pitch As Double = -1

        ' M3 x 0.35
        ' M3 x 0,35
        If ThreadDescription.Trim.StartsWith("M") Then
            If ThreadDescription.ToLower.Contains("x") Then
                Dim s As String = ThreadDescription.Split(CChar("x"))(1) ' 'M3 x 0,35' -> ' 0,35'
                s = s.Replace(",", ".").Trim ' ' 0,35' -> '0.35'
                Try
                    Pitch = CDbl(s)
                Catch ex As Exception
                    Pitch = -1
                End Try
            Else
                Pitch = GetStandardIsoPitch(ThreadDescription)
            End If
        End If

        Return Pitch
    End Function

    Private Function GetStandardIsoPitch(
        ThreadDescription As String
        ) As Double

        ' Needs to be a bare Mxx string.  No trailing text.

        Dim StandardPitch As Double = -1

        Dim ThreadDict As New Dictionary(Of String, Double)

        ThreadDict("M1") = 0.25
        ThreadDict("M1.2") = 0.25
        ThreadDict("M1.4") = 0.3
        ThreadDict("M1.6") = 0.35
        ThreadDict("M1.7") = 0.35
        ThreadDict("M1.8") = 0.35
        ThreadDict("M2") = 0.4
        ThreadDict("M2.2") = 0.45
        ThreadDict("M2.3") = 0.4
        ThreadDict("M2.5") = 0.45
        ThreadDict("M2.6") = 0.45
        ThreadDict("M3") = 0.5
        ThreadDict("M3.5") = 0.6
        ThreadDict("M4") = 0.7
        ThreadDict("M5") = 0.8
        ThreadDict("M6") = 1
        ThreadDict("M7") = 1
        ThreadDict("M8") = 1.25
        ThreadDict("M9") = 1.25
        ThreadDict("M10") = 1.5
        ThreadDict("M11") = 1.5
        ThreadDict("M12") = 1.75
        ThreadDict("M14") = 2
        ThreadDict("M16") = 2
        ThreadDict("M18") = 2.5
        ThreadDict("M20") = 2.5
        ThreadDict("M22") = 2.5
        ThreadDict("M24") = 3
        ThreadDict("M27") = 3
        ThreadDict("M30") = 3.5
        ThreadDict("M33") = 3.5
        ThreadDict("M36") = 4
        ThreadDict("M39") = 4
        ThreadDict("M42") = 4.5
        ThreadDict("M45") = 4.5
        ThreadDict("M48") = 5
        ThreadDict("M52") = 5
        ThreadDict("M56") = 5.5
        ThreadDict("M60") = 5.5
        ThreadDict("M64") = 6
        ThreadDict("M68") = 6
        ThreadDict("M72") = 6
        ThreadDict("M80") = 6
        ThreadDict("M90") = 6
        ThreadDict("M100") = 6

        If ThreadDict.Keys.Contains(ThreadDescription.Trim) Then StandardPitch = ThreadDict(ThreadDescription.Trim)

        Return StandardPitch
    End Function


    Public Function GetFilenameFromPropsFormula(
         DefaultExtension As String,
         ErrorLogger As Logger
         ) As String

        ' Examples
        ' bhcs_%{Name}_%{Length}.par
        ' Fasteners\BHCS\bhcs_%{Name}_%{Length}.par

        Dim Filename As String = ""
        Dim FilenameFormula As String = ""

        Dim tmpProps As List(Of Prop) = Props.GetPropsOfType("FilenameFormula")
        If tmpProps.Count = 0 Then
            ErrorLogger.AddMessage("No FilenameFormula specified")
            TextBoxStatus.Text = ""
            Return ""
        End If
        If tmpProps.Count > 1 Then
            ErrorLogger.AddMessage("Multiple FilenameFormulas specified")
            TextBoxStatus.Text = ""
            Return ""
        End If

        FilenameFormula = tmpProps(0).Value.Trim
        Filename = Props.SubstitutePropFormulas(FilenameFormula, Me.ActiveMaterial, ErrorLogger)

        If Not Me.SaveInLibrary Then
            If Me.AddToLibraryOnly Then
                ErrorLogger.AddMessage("Part can only be saved in the library directory")
                Return ""
            Else
                Dim tmpAsmDoc As SolidEdgeAssembly.AssemblyDocument = Nothing
                Dim tmpAsmDir As String = ""

                Dim tmpFileDialog As New CommonSaveFileDialog

                tmpFileDialog.Title = "Enter the file name for the new part"
                tmpFileDialog.DefaultFileName = Filename
                tmpFileDialog.EnsureFileExists = False
                tmpFileDialog.Filters.Add(New CommonFileDialogFilter("Solid Edge Files", $"*{DefaultExtension.ToLower}"))
                If Me.SaveInAssemblyDirectory Then
                    Try
                        tmpAsmDoc = CType(SEApp.ActiveDocument, SolidEdgeAssembly.AssemblyDocument)
                        tmpAsmDir = IO.Path.GetDirectoryName(tmpAsmDoc.FullName)
                        If Not tmpAsmDir = "" Then
                            tmpFileDialog.InitialDirectory = tmpAsmDir
                        Else
                            ErrorLogger.AddMessage("Assembly file must be saved first")
                            Return ""
                        End If
                    Catch ex As Exception
                        ErrorLogger.AddMessage("Assembly file not active in Solid Edge")
                        Return ""
                    End Try
                End If

                If Me.AlwaysOnTopTimer IsNot Nothing Then Me.AlwaysOnTopTimer.Stop()
                Me.TopMost = False

                If tmpFileDialog.ShowDialog() = DialogResult.OK Then
                    If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()
                    Filename = tmpFileDialog.FileName
                Else
                    If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()
                    Return ""
                End If

            End If
        Else
            If Filename Is Nothing Then
                ErrorLogger.AddMessage($"Could not resolve filename formula: '{FilenameFormula}'")
                Return ""
            End If
            Filename = $"{Me.LibraryDirectory}\{Filename}"
        End If


        Dim UFC As New UtilsFilenameCharmap

        Dim Directory As String = IO.Path.GetDirectoryName(Filename)

        Filename = UFC.SubstituteIllegalCharacters(IO.Path.GetFileName(Filename))

        Filename = $"{Directory}\{Filename}"

        If Not Me.SaveInLibrary Then
            If IO.File.Exists(Filename) Then
                Dim Result = MsgBox($"'{IO.Path.GetFileName(Filename)}' exists.  Do you want to use that one?", vbYesNo, "Existing file")
                If Result = MsgBoxResult.No Then
                    Return ""
                End If
            End If
        Else
            ' No need to prompt.  Just use the existing file automatically.
        End If

        Return Filename
    End Function

    Public Function GetTemplateNameFormula(Optional ErrorLogger As Logger = Nothing) As String
        Dim TemplateName As String = ""

        If ErrorLogger Is Nothing Then ErrorLogger = Me.FileLogger

        Dim tmpProps As List(Of Prop) = Props.GetPropsOfType("TemplateFormula")
        If tmpProps.Count = 0 Then
            ErrorLogger.AddMessage("No TemplateFormula specified")
            TextBoxStatus.Text = ""
            Return ""
        End If
        If tmpProps.Count > 1 Then
            ErrorLogger.AddMessage("Multiple TemplateFormulas specified")
            TextBoxStatus.Text = ""
            Return ""
        End If

        TemplateName = $"{Me.TemplateDirectory}\{tmpProps(0).Value}"

        If Not IO.File.Exists(TemplateName) Then
            ErrorLogger.AddMessage($"Template not found '{TemplateName}'")
            TextBoxStatus.Text = ""
            Return ""
        End If

        Return TemplateName
    End Function


    Public Function MaybePatternOccurrence(
        Occurrence As SolidEdgeAssembly.Occurrence,
        PiggybackOccurrences As List(Of SolidEdgeAssembly.Occurrence),
        _ErrorLogger As Logger,
        Optional Name As String = ""
        ) As Boolean

        Dim Success As Boolean = True

        Dim Occurrence2 As SolidEdgeAssembly.Occurrence = Nothing
        Dim Face2 As SolidEdgeGeometry.Face = Nothing
        Dim Face2ID As Integer = -1
        Dim IsTopologyReference As Boolean
        Dim TargetPattern As SolidEdgePart.Pattern = Nothing
        Dim TargetHole As SolidEdgePart.Hole = Nothing
        Dim TargetUserDefinedPattern As SolidEdgePart.UserDefinedPattern = Nothing

        Dim Relations3d As SolidEdgeAssembly.Relations3d
        Dim Element2 As SolidEdgeAssembly.TopologyReference = Nothing

        Dim StackOccurrences As New List(Of SolidEdgeAssembly.Occurrence)
        StackOccurrences.Add(Occurrence)
        If PiggybackOccurrences IsNot Nothing Then
            For Each PiggybackOccurrence As SolidEdgeAssembly.Occurrence In PiggybackOccurrences
                StackOccurrences.Add(PiggybackOccurrence)
            Next

        End If

        For Each StackOccurrence As SolidEdgeAssembly.Occurrence In StackOccurrences
            Relations3d = CType(StackOccurrence.Relations3d, SolidEdgeAssembly.Relations3d)

            ' Start at the end of Relations3d collection.  After the stack assy dispersal, the last axial relation should be the one we want.
            For i = Relations3d.Count - 1 To 0 Step -1

                Dim AxialRelation3d As SolidEdgeAssembly.AxialRelation3d = TryCast(Relations3d(i), SolidEdgeAssembly.AxialRelation3d)
                If AxialRelation3d IsNot Nothing Then

                    Occurrence2 = AxialRelation3d.Occurrence2

                    If StackOccurrences.Contains(Occurrence2) Then Continue For

                    Element2 = TryCast(AxialRelation3d.GetElement2(IsTopologyReference), SolidEdgeAssembly.TopologyReference)

                    If Element2 IsNot Nothing Then
                        ' https://community.sw.siemens.com/s/question/0D5Vb00000lBzhzKAC/unique-identifier-for-any-occurences-within-an-assembly
                        ' https://community.sw.siemens.com/s/question/0D54O000061xps4SAA/creating-relations-between-suboccurrences

                        Try
                            Dim ComType = HCComObject.GetCOMObjectType(Element2)
                            If Not IsTopologyReference Then
                                '_ErrorLogger.AddMessage($"Element2 Type not TopologyReference: '{ComType.FullName}'")
                                'Exit For
                            End If
                        Catch ex2 As Exception
                            '_ErrorLogger.AddMessage($"Exception: {ex2.Message}")
                            'Exit For
                        End Try

                        Try
                            Face2 = TryCast(Element2.Object, SolidEdgeGeometry.Face)
                            If Face2 IsNot Nothing Then
                                Face2ID = Face2.ID
                                Exit For
                            End If
                        Catch ex2 As Exception
                            '_ErrorLogger.AddMessage($"Could not obtain pattern geometry.  Error was '{ex2.Message}'")
                            'Try
                            '    Dim ComType = HCComObject.GetCOMObjectType(Element2.Object)
                            '    _ErrorLogger.AddMessage($"HCComObject.GetCOMObjectType(Element2.Object): {ComType.FullName}")
                            'Catch ex3 As Exception
                            '    _ErrorLogger.AddMessage($"HCComObject.GetCOMObjectType(Element2.Object): {ex3.Message}")
                            'End Try
                        End Try
                    End If
                End If
            Next
            If Not Face2ID = -1 Then Exit For
        Next

        If Occurrence2 IsNot Nothing And Face2 IsNot Nothing Then
            Success = ProcessPatterns(Occurrence, Occurrence2, Face2ID, PiggybackOccurrences, Name, Element2)

            If Not Success Then Success = ProcessUserDefinedPatterns(Occurrence, Occurrence2, Face2ID, PiggybackOccurrences, Name, Element2)
        Else
            Success = False
        End If

        Return Success
    End Function

    Private Function ProcessPatterns(
        Occurrence As SolidEdgeAssembly.Occurrence,
        Occurrence2 As SolidEdgeAssembly.Occurrence,
        Face2ID As Integer,
        PiggybackOccurrences As List(Of SolidEdgeAssembly.Occurrence),
        Name As String,
        Element2 As SolidEdgeAssembly.TopologyReference
        ) As Boolean

        Dim Success As Boolean = True

        Dim TargetPattern As SolidEdgePart.Pattern = Nothing
        Dim TargetHole As SolidEdgePart.Hole = Nothing
        Dim Models As SolidEdgePart.Models = Nothing

        Dim Occurrence2IsSubassembly As Boolean = False
        Dim Occurrence2Original As SolidEdgeAssembly.SubOccurrence = Nothing

        Dim Extension = IO.Path.GetExtension(Occurrence2.OccurrenceFileName)

        If Extension = ".asm" Then
            Occurrence2IsSubassembly = True

            Occurrence2Original = CType(Element2.Parent, SolidEdgeAssembly.SubOccurrence)

            Occurrence2 = CType(Element2.Parent, SolidEdgeAssembly.SubOccurrence).ThisAsOccurrence

            Extension = IO.Path.GetExtension(Occurrence2.OccurrenceFileName)
        End If

        Select Case Extension
            'Case ".asm"
            '    Return False
            Case ".par"
                Dim tmpOccurrence2Doc As SolidEdgePart.PartDocument = CType(Occurrence2.OccurrenceDocument, SolidEdgePart.PartDocument)
                Models = tmpOccurrence2Doc.Models
            Case ".psm"
                Dim tmpOccurrence2Doc As SolidEdgePart.SheetMetalDocument = CType(Occurrence2.OccurrenceDocument, SolidEdgePart.SheetMetalDocument)
                Models = tmpOccurrence2Doc.Models
        End Select

        For Each Model As SolidEdgePart.Model In Models

            If Model.Patterns IsNot Nothing AndAlso Model.Patterns.Count > 0 Then
                For Each Pattern As SolidEdgePart.Pattern In Model.Patterns

                    ' Check pattern input features for the selected hole face
                    Dim InputFeatures = Array.CreateInstance(GetType(Object), 0)
                    Pattern.GetInputFeatures(InputFeatures)
                    For Each InputFeature As Object In InputFeatures
                        Dim Hole As SolidEdgePart.Hole = TryCast(InputFeature, SolidEdgePart.Hole)
                        If Hole IsNot Nothing Then
                            Dim HoleSideFaces As SolidEdgeGeometry.Faces = CType(Hole.SideFaces, SolidEdgeGeometry.Faces)
                            'Dim ComType = HCComObject.GetCOMObjectType(HoleSideFaces)

                            For Each SideFace As SolidEdgeGeometry.Face In HoleSideFaces
                                If SideFace.ID = Face2ID Then
                                    TargetPattern = Pattern
                                    TargetHole = Hole
                                End If
                                If TargetPattern IsNot Nothing Then Exit For
                            Next
                        End If
                        If TargetPattern IsNot Nothing Then Exit For
                    Next

                    ' Check pattern occurrence features for the selected hole face
                    Dim OccurrenceCount As Integer
                    If Pattern.PatternType = SolidEdgePart.PatternTypeConstants.seSmartPattern Then
                        OccurrenceCount = Pattern.NumberOfOccurrences
                    Else
                        OccurrenceCount = 2
                    End If

                    Dim OccurrenceFeatures = Array.CreateInstance(GetType(Object), 0)
                    For i As Integer = 1 To OccurrenceCount
                        Pattern.GetOccurrence(i, OccurrenceFeatures)
                        For Each Feature As Object In OccurrenceFeatures
                            Dim Hole As SolidEdgePart.Hole = TryCast(Feature, SolidEdgePart.Hole)
                            If Hole IsNot Nothing Then
                                Dim HoleSideFaces As SolidEdgeGeometry.Faces = CType(Hole.SideFaces, SolidEdgeGeometry.Faces)
                                For Each SideFace As SolidEdgeGeometry.Face In HoleSideFaces
                                    If SideFace.ID = Face2ID Then
                                        TargetPattern = Pattern
                                        TargetHole = Hole
                                    End If
                                    If TargetPattern IsNot Nothing Then Exit For
                                Next
                            End If
                            If TargetPattern IsNot Nothing Then Exit For
                        Next
                        If TargetPattern IsNot Nothing Then Exit For
                    Next
                    If TargetPattern IsNot Nothing Then Exit For
                Next

            End If
            If TargetPattern IsNot Nothing Then Exit For
        Next

        If TargetPattern IsNot Nothing And TargetHole IsNot Nothing Then

            ' Get a unique name
            Dim ExistingNames As New List(Of String)
            For Each AssemblyPattern As SolidEdgeAssembly.AssemblyPattern In AsmDoc.AssemblyPatterns
                ExistingNames.Add(AssemblyPattern.Name)
            Next

            Dim Prefix As String = "Pattern_"
            Dim Suffix As Integer = 1
            While ExistingNames.Contains($"{Prefix}{CStr(Suffix)}")
                Suffix += 1
            End While

            ' Create pattern
            Dim SourceOccurrences As New List(Of SolidEdgeAssembly.Occurrence)
            SourceOccurrences.Add(Occurrence)
            If PiggybackOccurrences IsNot Nothing Then SourceOccurrences.AddRange(PiggybackOccurrences)

            Dim RefPattern As Object = Nothing
            Dim RefHole As Object = Nothing

            If Not Occurrence2IsSubassembly Then
                RefPattern = AsmDoc.CreateReference(Occurrence2, TargetPattern)
                RefHole = AsmDoc.CreateReference(Occurrence2, TargetHole)
            Else
                Try
                    RefPattern = createTopASMRef(Occurrence2Original, TargetPattern)
                    RefHole = createTopASMRef(Occurrence2Original, TargetHole)
                Catch ex As Exception
                    Success = False
                End Try
            End If

            If Success Then
                Dim AsmPattern As SolidEdgeAssembly.AssemblyPattern
                If Name = "" Then
                    AsmPattern = AsmDoc.AssemblyPatterns.CreateEx($"{Prefix}{CStr(Suffix)}", SourceOccurrences.ToArray, RefPattern, RefHole)
                Else
                    AsmPattern = AsmDoc.AssemblyPatterns.CreateEx($"{Prefix}{Name}", SourceOccurrences.ToArray, RefPattern, RefHole)
                End If
            End If

            If RefPattern IsNot Nothing Then RefPattern = Nothing
            If RefHole IsNot Nothing Then RefHole = Nothing
        Else
            Success = False
        End If


        Return Success
    End Function

    Private Function ProcessUserDefinedPatterns(
        Occurrence As SolidEdgeAssembly.Occurrence,
        Occurrence2 As SolidEdgeAssembly.Occurrence,
        Face2ID As Integer,
        PiggybackOccurrences As List(Of SolidEdgeAssembly.Occurrence),
        Name As String,
        Element2 As SolidEdgeAssembly.TopologyReference
        ) As Boolean

        Dim Success As Boolean = True

        Dim TargetPattern As SolidEdgePart.UserDefinedPattern = Nothing
        Dim TargetHole As SolidEdgePart.Hole = Nothing
        Dim Models As SolidEdgePart.Models = Nothing

        Dim Occurrence2IsSubassembly As Boolean = False
        Dim Occurrence2Original As SolidEdgeAssembly.SubOccurrence = Nothing

        Dim Extension = IO.Path.GetExtension(Occurrence2.OccurrenceFileName)

        If Extension = ".asm" Then
            Occurrence2IsSubassembly = True

            Occurrence2Original = CType(Element2.Parent, SolidEdgeAssembly.SubOccurrence)

            Occurrence2 = CType(Element2.Parent, SolidEdgeAssembly.SubOccurrence).ThisAsOccurrence

            Extension = IO.Path.GetExtension(Occurrence2.OccurrenceFileName)
        End If

        Select Case Extension
            'Case ".asm"
            Case ".par"
                Dim tmpOccurrence2Doc As SolidEdgePart.PartDocument = CType(Occurrence2.OccurrenceDocument, SolidEdgePart.PartDocument)
                Models = tmpOccurrence2Doc.Models
            Case ".psm"
                Dim tmpOccurrence2Doc As SolidEdgePart.SheetMetalDocument = CType(Occurrence2.OccurrenceDocument, SolidEdgePart.SheetMetalDocument)
                Models = tmpOccurrence2Doc.Models
        End Select

        For Each Model As SolidEdgePart.Model In Models

            If Model.UserDefinedPatterns IsNot Nothing AndAlso Model.UserDefinedPatterns.Count > 0 Then
                For Each UserDefinedPattern As SolidEdgePart.UserDefinedPattern In Model.UserDefinedPatterns

                    Dim InputFeatures = Array.CreateInstance(GetType(Object), 0)
                    UserDefinedPattern.GetInputFeatures(InputFeatures)
                    For Each InputFeature As Object In InputFeatures
                        Dim Hole As SolidEdgePart.Hole = TryCast(InputFeature, SolidEdgePart.Hole)
                        If Hole IsNot Nothing Then
                            Dim HoleSideFaces As SolidEdgeGeometry.Faces = CType(Hole.SideFaces, SolidEdgeGeometry.Faces)
                            'Dim ComType = HCComObject.GetCOMObjectType(HoleSideFaces)

                            For Each SideFace As SolidEdgeGeometry.Face In HoleSideFaces
                                If SideFace.ID = Face2ID Then
                                    TargetPattern = UserDefinedPattern
                                    TargetHole = Hole
                                End If
                                If TargetPattern IsNot Nothing Then Exit For
                            Next
                        End If
                        If TargetPattern IsNot Nothing Then Exit For
                    Next

                    If TargetPattern IsNot Nothing Then Exit For
                Next

            End If
            If TargetPattern IsNot Nothing Then Exit For
        Next

        If TargetPattern IsNot Nothing And TargetHole IsNot Nothing Then

            ' Get a unique name
            Dim ExistingNames As New List(Of String)
            For Each AssemblyPattern As SolidEdgeAssembly.AssemblyPattern In AsmDoc.AssemblyPatterns
                ExistingNames.Add(AssemblyPattern.Name)
            Next

            Dim Prefix As String = "Pattern "
            Dim Suffix As Integer = 1
            While ExistingNames.Contains($"{Prefix}{CStr(Suffix)}")
                Suffix += 1
            End While

            ' Create the pattern
            Dim SourceOccurrences As New List(Of SolidEdgeAssembly.Occurrence)
            SourceOccurrences.Add(Occurrence)
            If PiggybackOccurrences IsNot Nothing Then SourceOccurrences.AddRange(PiggybackOccurrences)

            Dim RefPattern As Object = Nothing
            Dim RefHole As Object = Nothing

            If Not Occurrence2IsSubassembly Then
                RefPattern = AsmDoc.CreateReference(Occurrence2, TargetPattern)
                RefHole = AsmDoc.CreateReference(Occurrence2, TargetHole)
            Else
                Try
                    RefPattern = createTopASMRef(Occurrence2Original, TargetPattern)
                    RefHole = createTopASMRef(Occurrence2Original, TargetHole)
                Catch ex As Exception
                    Success = False
                End Try
            End If

            If Success Then
                Dim AsmPattern As SolidEdgeAssembly.AssemblyPattern
                If Name = "" Then
                    AsmPattern = AsmDoc.AssemblyPatterns.CreateEx($"{Prefix}{CStr(Suffix)}", SourceOccurrences.ToArray, RefPattern, RefHole)
                Else
                    AsmPattern = AsmDoc.AssemblyPatterns.CreateEx($"{Prefix}{Name}", SourceOccurrences.ToArray, RefPattern, RefHole)
                End If
            End If

            If RefPattern IsNot Nothing Then RefPattern = Nothing
            If RefHole IsNot Nothing Then RefHole = Nothing
        Else
            Success = False
        End If


        Return Success
    End Function

    Function createTopASMRef(
        ByVal pSubOcc As SolidEdgeAssembly.SubOccurrence,
        ByVal obj As Object
        ) As SolidEdgeFramework.Reference

        'https://community.sw.siemens.com/s/question/0D54O000061xps4SAA/creating-relations-between-suboccurrences
        'Function that creates a reference of object "obj" that is inside a suboccurrence "pSubOcc" placed at any sublevel inside the main assembly

        Dim pOcc As SolidEdgeAssembly.Occurrence
        Dim pRef As SolidEdgeFramework.Reference

        'We construct the reference of obj recursively to reach the top assembly
        'The first reference to start with is the reference of object "obj" to the immediate containing subassembly.
        'The references are always constructed referring the main top assembly, because we want the relationships are being generated there.
        pRef = CType(pSubOcc.TopLevelDocument.CreateReference(pSubOcc.ThisAsOccurrence, obj), SolidEdgeFramework.Reference)

        While True 'infinite loop
            Try
                'In each loop i get the immediate parent for the suboccurrence in the variable pSubOcc (the subassembly containing the subassembly ... etc)
                pSubOcc = CType(pSubOcc.Parent, SolidEdgeAssembly.SubOccurrence)
            Catch
                'When there is an error is because the immediate parent is not a suboccurrence anymore, but an occurrence of the main top assembly.
                'We have reached the top. pOcc is an Occurrence of the top assembly.
                'We generate the last reference and exit the loop
                pOcc = CType(pSubOcc.Parent, SolidEdgeAssembly.Occurrence)
                pRef = CType(pOcc.TopLevelDocument.CreateReference(pOcc, pRef), SolidEdgeFramework.Reference)
                Exit While
            End Try
            'If there is no error is because pSubOcc is still a suboccurrence (a subassembly inside a subassembly...)
            'I generate the reference of the last reference i generated to the object. (finally it is a reference of a reference of a reference...)
            pRef = CType(pSubOcc.TopLevelDocument.CreateReference(pSubOcc.ThisAsOccurrence, pRef), SolidEdgeFramework.Reference)
        End While

        'When i abandone the loop i have got the reference i was looking for. I return it.
        createTopASMRef = pRef

        'Clean it all.
        pSubOcc = Nothing
        pOcc = Nothing
        pRef = Nothing
        GC.Collect()
    End Function



    ' ###### DATA INSPECTOR TAB ######

    Private Sub UpdatePropertyTab()

        Me.Props.Items.Clear()

        Dim FullPathList = SelectedNodeFullPath.Split(CChar("\")).ToList
        For i = 0 To FullPathList.Count - 1
            'FullPathList(i) = SpaceToUnderscore(FullPathList(i))
            FullPathList(i) = StringToXml(FullPathList(i))
            Dim j = 0
        Next

        Dim CurrentNode = XmlDoc.ChildNodes(1) ' Root node

        Dim TemplateFound As Boolean = False

        For i = 0 To FullPathList.Count - 1
            Dim NextNodeName = ""
            If i < FullPathList.Count - 1 Then NextNodeName = FullPathList(i + 1)

            Dim ChildNodes = CurrentNode.ChildNodes
            For Each tmpNode As Xml.XmlNode In ChildNodes

                'If tmpNode.Name = NextNodeName.Replace(",", Me.XmlCommaIndicator) Then
                '    CurrentNode = tmpNode
                '    Continue For
                'End If
                If tmpNode.Name = NextNodeName Then
                    CurrentNode = tmpNode
                    Continue For
                End If

                If tmpNode.Attributes IsNot Nothing Then
                    For Each Attribute As Xml.XmlAttribute In tmpNode.Attributes
                        If Attribute.Name = "Type" Then
                            If Not (Attribute.Value = "Node" Or Attribute.Value.Contains("LeafNode")) Then
                                Dim tmpName As String = tmpNode.Name
                                Dim tmpType As String = Attribute.Value
                                Dim tmpValue As String = tmpNode.InnerText
                                Dim Prop As New Prop(tmpName, tmpType, tmpValue)
                                Props.Items.Add(Prop)
                                If tmpType = "TemplateFormula" And Not SearchingTVFilename Then
                                    UpdateThumbnail(tmpValue)
                                    TemplateFound = True
                                End If
                            End If
                        End If
                    Next

                End If

            Next
        Next

        If Not TemplateFound And Not SearchingTVFilename Then UpdateThumbnail("")

        If Not SearchingTVFilename Then
            DataGridViewDataInspector.Rows.Clear()

            For i = 0 To Props.Items.Count - 1
                Dim Prop = Props.Items(i)
                DataGridViewDataInspector.Rows.Add(New DataGridViewRow)
                DataGridViewDataInspector.Rows(i).Cells(0).Value = Prop.Name
                DataGridViewDataInspector.Rows(i).Cells(1).Value = Prop.Type
                DataGridViewDataInspector.Rows(i).Cells(2).Value = Prop.Value
            Next

        End If

    End Sub

    Private Sub UpdateThumbnail(TemplateFilename As String, Optional FullPathProvided As Boolean = False)
        '' https://community.sw.siemens.com/s/question/0D54O000061xolGSAQ/thumbnail
        Dim StartupDirectory As String = System.Windows.Forms.Application.StartupPath()
        Dim Thumbnail As Bitmap = Nothing

        If TemplateFilename = "" Then
            TemplateFilename = String.Format("{0}\thumbnail.bmp", Me.TemplateDirectory)
            If IO.File.Exists(TemplateFilename) Then
                Thumbnail = New Bitmap(TemplateFilename)
            End If
        Else
            If Not FullPathProvided Then
                TemplateFilename = $"{Me.TemplateDirectory}\{TemplateFilename}"
            Else
                TemplateFilename = TemplateFilename
            End If
            If IO.File.Exists(TemplateFilename) Then
                Dim FI As New IO.FileInfo(TemplateFilename)
                Thumbnail = Thumbnails.ExtractThumbNail(FI, New System.Drawing.Size(100, 75))
            End If
        End If

        If Thumbnail IsNot Nothing Then PictureBox1.Image = Thumbnail

    End Sub


    ' ###### TREEVIEW ######

    Private Function IsTreenode(XmlNode As Xml.XmlNode) As Boolean
        For Each Attribute As Xml.XmlAttribute In XmlNode.Attributes
            If Attribute.Name = "Type" Then
                If Attribute.Value = "Node" Or Attribute.Value.Contains("LeafNode") Then
                    Return True
                End If
            End If
        Next
        Return False
    End Function

    Private Function IsFavoriteNode(XmlNode As Xml.XmlNode) As Boolean
        Dim IsFavorite As Boolean = False

        Dim HasFavorite As Boolean = False

        If XmlNode.HasChildNodes Then
            For Each ChildNode As Xml.XmlNode In XmlNode.ChildNodes
                If ChildNode.Name = "FavoritesFormula" Then
                    HasFavorite = True
                    IsFavorite = ChildNode.InnerText.ToLower = "true"
                    Exit For
                End If
            Next
        End If

        If HasFavorite Then
            Return IsFavorite
        Else
            Return True
        End If
    End Function
    Private Sub PopulateTreeView(XmlDoc As System.Xml.XmlDocument, Splash As FormSplash)

        TreeView1.BeginUpdate()

        NodeCount = 0

        'Dim xmlnode As Xml.XmlNode = XmlDoc.ChildNodes(0) ' Not sure what this is.
        Dim xmlnode As Xml.XmlNode = XmlDoc.ChildNodes(1)  ' This is the root of the xml tree.
        TreeView1.Nodes.Clear()

        TreeView1.Nodes.Add(New TreeNode(StringFromXml(XmlDoc.DocumentElement.Name)))

        Dim tNode As TreeNode = TreeView1.Nodes(0)
        AddNode(xmlnode, tNode, Splash, 1)

        TreeView1.Nodes(0).Expand()

        TreeView1.EndUpdate()

    End Sub

    Private Sub AddNode(ByVal inXmlNode As Xml.XmlNode, ByVal inTreeNode As TreeNode, Splash As FormSplash, NodeMultiplier As Integer)

        Dim xNode As Xml.XmlNode
        Dim tNode As TreeNode
        Dim childNodes As Xml.XmlNodeList

        NodeCount += NodeMultiplier

        Dim StatusMessage As String = inTreeNode.Text
        Dim ParentNode As TreeNode = inTreeNode.Parent
        While ParentNode IsNot Nothing
            StatusMessage = $"{ParentNode.Text}/{StatusMessage}"
            ParentNode = ParentNode.Parent
        End While
        StatusMessage = StatusMessage.Replace("Solid_Edge_Storekeeper/", "")

        If inXmlNode.HasChildNodes Then
            childNodes = inXmlNode.ChildNodes

            For i As Integer = 0 To childNodes.Count - 1
                xNode = childNodes(i)
                If xNode.Name = "MaterialFormula" Then
                    NodeMultiplier = xNode.InnerText.Split(CChar(",")).Count
                End If
                If IsTreenode(xNode) Then

                    If Me.UseXmlSchema And Me.FavoritesOnly And Not IsFavoriteNode(xNode) Then
                        Continue For
                    End If

                    If NodeCount Mod 10 = 0 Then Splash.UpdateStatus(StatusMessage)
                    'Splash.UpdateStatus(StatusMessage)

                    Dim tmpName As String = StringFromXml(xNode.Name)
                    Dim tmpTreeNode As TreeNode = New TreeNode(tmpName)
                    Dim Tooltip As String = ExtractTooltip(xNode)
                    If Not Tooltip = "" Then tmpTreeNode.ToolTipText = Tooltip
                    Dim n As Integer = inTreeNode.Nodes.Add(tmpTreeNode)
                    tNode = inTreeNode.Nodes(n)
                    AddNode(xNode, tNode, Splash, NodeMultiplier)

                End If
            Next

            inTreeNode.Text = StringFromXml(inXmlNode.Name)

            ' Add the xml node type as a tag to the tree node
            For Each Attribute As Xml.XmlAttribute In inXmlNode.Attributes
                If Attribute.Name = "Type" Then
                    inTreeNode.Tag = Attribute.Value
                End If
            Next

        End If
    End Sub

    'Private Function ExtractTooltip(InnerXml As String) As String
    '    Dim Tooltip As String = ""

    '    If InnerXml.Contains("TooltipFormula") Then
    '        ' <TooltipFormula Type="TooltipFormula">Button head capscrew</TooltipFormula><blah><blah><blah>
    '        Dim delimiter As String = "TooltipFormula"
    '        Dim result As List(Of String) = InnerXml.Split(New String() {delimiter}, StringSplitOptions.None).ToList
    '        If result.Count >= 4 Then
    '            Tooltip = result(2)
    '            Tooltip = Tooltip.Split(CChar(">"))(1)
    '            Tooltip = Tooltip.Split(CChar("<"))(0)
    '        End If
    '    End If

    '    Return Tooltip
    'End Function

    Private Function ExtractTooltip(xNode As Xml.XmlNode) As String
        Dim Tooltip As String = ""

        If xNode.HasChildNodes Then
            For Each ChildNode As Xml.XmlNode In xNode.ChildNodes
                If ChildNode.Name = "TooltipFormula" Then
                    Tooltip = ChildNode.InnerText
                    Exit For
                End If
            Next
        End If

        Return Tooltip
    End Function

    Private Sub ExpandTreeview(FullPath As String)

        Dim FullPathList As List(Of String)
        Dim Nodes As TreeNodeCollection
        Dim Node As TreeNode
        Dim NextNode As TreeNode = Nothing

        If FullPath = "" Then Exit Sub

        FullPathList = FullPath.Split(CChar("\")).ToList

        If FullPath.Count < 2 Then Exit Sub ' The root node is already expanded.
        FullPath.Remove(0) ' Processing starts at the root node.  It needs to be removed from the list.

        Nodes = TreeView1.Nodes

        For Each NodeText As String In FullPathList
            For Each Node In Nodes
                If NodeText = Node.Text Then
                    Node.Expand()
                    Node.EnsureVisible()
                    NextNode = Node
                    Exit For
                End If
            Next
            Nodes = NextNode.Nodes
            If Nodes.Count = 0 Then Exit For
        Next
    End Sub

    Shared Sub TruncateDirectoryLabel(L As Label, Dirname As String)
        If String.IsNullOrEmpty(Dirname) Then Exit Sub
        L.Text = TruncateDirectoryName(Dirname, L.Font, L.Width - 4)
    End Sub

    Shared Function TruncateDirectoryName(
        Dirname As String,
        Font As Font,
        MaxWidth As Integer
        ) As String
        ' C:\data\CAD\scripts\SolidEdgeStorekeeper\bin\Debug\net8.0-windows
        ' -> C:\data\...\bin\Debug\net8.0-windows
        ' {"C:", "data", "CAD", "scripts", "SolidEdgeStorekeeper", "bin", "Debug", "net8.0-windows"}

        ' \\Server\Share\CAD\scripts\SolidEdgeStorekeeper\bin\Debug\net8.0-windows
        ' -> \\Server\Share\...\bin\Debug\net8.0-windows
        ' {"", "", "Server", "Share, "CAD", "scripts", "SolidEdgeStorekeeper", "bin", "Debug", "net8.0-windows"}

        Dim OutText As String = Dirname

        Dim Width As Integer = TextRenderer.MeasureText(OutText, Font, Size.Empty, TextFormatFlags.NoPrefix).Width

        If Width <= MaxWidth Then
            Return OutText
        End If

        Dim CandidateList As List(Of String) = OutText.Split("\"c).ToList

        Dim EllipsisIdx As Integer
        If OutText.StartsWith("\\") Then
            EllipsisIdx = 4
        Else
            EllipsisIdx = 2
        End If

        If CandidateList.Count <= EllipsisIdx + 1 Then Return OutText

        CandidateList.Insert(EllipsisIdx, "...")

        While Width > MaxWidth
            If EllipsisIdx + 1 = CandidateList.Count - 1 Then Exit While
            CandidateList.RemoveAt(EllipsisIdx + 1)
            OutText = String.Join("\", CandidateList)
            Width = TextRenderer.MeasureText(OutText, Font, Size.Empty, TextFormatFlags.NoPrefix).Width
        End While

        Return OutText
    End Function


    ' ###### EXCEL AND XML ######

    Private Function BuildXmlFromSchema(
        SchemaFilename As String,
        Splash As FormSplash
        ) As List(Of String)


        Dim XmlList As New List(Of String)

        Dim Schema As List(Of String) = IO.File.ReadAllLines(SchemaFilename).ToList

        Dim ExcelDataReaderCache As New Dictionary(Of String, List(Of List(Of String)))

        Dim Indent = "  "
        Dim Indents As New List(Of String)
        For tmpLevel As Integer = 0 To 30
            If tmpLevel = 0 Then
                Indents.Add("")
            Else
                Indents.Add(String.Format("{0}{1}", Indents(tmpLevel - 1), Indent))
            End If
        Next

        For Each Line As String In Schema

            If Not Line.Contains("Nodes Type=""Nodes""") Then
                XmlList.Add(Line)
            Else
                '        <Nodes Type="Nodes">AnsiFasteners.xls:BHCS</Nodes>
                Dim tmpList As List(Of String) = Line.Split(CChar("<")).ToList ' '         ', 'Nodes Type="Nodes">AnsiFasteners.xls:BHCS', '/Nodes>'

                Dim tmpStartLevel As Integer = CInt(tmpList(0).Count / 2) + 1
                Dim tmpS As String = tmpList(1).Split(CChar(">"))(1) ' 'Nodes Type="Nodes">AnsiFasteners.xls:BHCS' -> 'AnsiFasteners.xls:BHCS'
                Dim tmpDataSource = tmpS.Split(CChar(":"))(0) ' 'AnsiFasteners.xls:BHCS' -> 'AnsiFasteners.xls'
                Dim tmpSheetName As String = tmpS.Split(CChar(":"))(1) ' 'AnsiFasteners.xls:BHCS' -> 'BHCS'

                tmpDataSource = $"{Me.DataDirectory}\{tmpDataSource}"

                If Not ExcelDataReaderCache.Keys.Contains(tmpDataSource) Then
                    ExcelDataReaderCache(tmpDataSource) = ReadExcel(tmpDataSource)
                    If ExcelDataReaderCache(tmpDataSource) Is Nothing Then Return Nothing
                End If

                Splash.UpdateStatus($"Building XML {tmpSheetName}")

                Dim tmpXmlList As List(Of String) = ExcelDetailSheetToXml(ExcelDataReaderCache(tmpDataSource), tmpSheetName, tmpStartLevel, Indents)

                For Each tmpLine As String In tmpXmlList
                    XmlList.Add(tmpLine)
                Next
            End If

        Next

        Splash.UpdateStatus("")

        Return XmlList
    End Function

    Public Sub LoadXml(Splash As FormSplash)

        ''https://www.codemag.com/Article/2312031/Process-XML-Files-Easily-Using-.NET-6-7
        ''https://stackoverflow.com/questions/54606021/how-to-populate-winforms-treeview-from-xml-file-regardless-the-number-of-childr

        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance) ' Needed by ExcelReader and extended character sets

        TextBoxStatus.Text = "Reading Excel file"
        Splash.UpdateStatus("Reading Excel file")

        Dim ExcelFilename As String = String.Format("{0}\Storekeeper.xls", Me.DataDirectory)
        Dim XmlFilename As String = IO.Path.ChangeExtension(ExcelFilename, "xml")
        Dim XmlList As List(Of String) = Nothing

        If Me.AlwaysReadExcel Or Not IO.File.Exists(XmlFilename) Or Me.UseXmlSchema Then

            If Not Me.UseXmlSchema Then
                Dim ExcelAll As List(Of List(Of String)) = ReadExcel(ExcelFilename)
                If ExcelAll Is Nothing Then Exit Sub  ' ReadExcel provides error feedback

                Splash.UpdateStatus("Converting to XML")

                Dim ExcelTopLevel = ExcelCleanup(ExcelAll, "TopLevel")
                XmlList = ExcelToXml(ExcelTopLevel, ExcelAll, Splash)
            Else
                Dim SchemaFilename As String = $"{Me.DataDirectory}\StorekeeperSchema.xml"

                If Not IO.File.Exists(SchemaFilename) Then
                    MsgBox($"Schema file not found: '{SchemaFilename}'")
                    End
                End If

                XmlList = BuildXmlFromSchema(SchemaFilename, Splash)
            End If

            Splash.UpdateStatus("Checking XML")
            XmlList = SanitizeXMLTags(XmlList)

            Splash.UpdateStatus("Saving XML file")
            IO.File.WriteAllLines(XmlFilename, XmlList)
        End If

        System.Windows.Forms.Application.DoEvents()

        Splash.UpdateStatus("Loading XML")

        Dim XmlString As String = IO.File.ReadAllText(XmlFilename)
        XmlDoc = New System.Xml.XmlDocument
        Try
            XmlDoc.LoadXml(XmlString)
        Catch ex As Exception
            ' The ',' character, hexadecimal value 0x2C, cannot be included in a name. Line 15, position 20.
            Dim tmpXmlList As List(Of String) = XmlString.Split(vbCrLf).ToList
            Dim tmpExAsList As List(Of String) = ex.Message.Split(" ").ToList
            Dim RowIdx As Integer = 0
            For i As Integer = 0 To tmpExAsList.Count - 1
                If tmpExAsList(i).ToLower = "line" Then
                    RowIdx = CInt(tmpExAsList(i + 1))
                    Exit For
                End If
            Next
            Dim s As String = ""
            If Not RowIdx = 0 Then
                s = $"Error reading Xml file.  Line {RowIdx}{vbCrLf}"
                s = $"{s}'{tmpXmlList(RowIdx - 1).Trim}'{vbCrLf}"
                s = $"{s}{vbCrLf}{ex.Message}"
            Else
                s = "Error reading Xml file."
                s = $"{s}{vbCrLf}{ex.Message}"
            End If
            MsgBox(s, vbOKOnly, "Error reading XML")
            End
        End Try

        Splash.UpdateStatus("Populating Treeview")

        PopulateTreeView(XmlDoc, Splash)

        ExpandTreeview(Me.SelectedNodeFullPath)

        TextBoxStatus.Text = ""

    End Sub

    Public Function SanitizeXMLTags(XmlList As List(Of String)) As List(Of String)

        '<?xml version=""1.0" encoding=""utf-8""?>
        '<Solid_Edge_Storekeeper Type=""Node"">
        '<PartNumberProperty Type=""SEPropertyName"">%{System.Document Number}</PartNumberProperty>
        '<MaterialProperty Type=""SEPropertyName"">%{System.Material}</MaterialProperty>
        '<DescriptionProperty Type=""SEPropertyName"">%{System.Title}</DescriptionProperty>
        '<HardwareProperty Type=""SEPropertyName"">%{System.Hardware}</HardwareProperty>
        '    <ISO_DIN_SCREWS Type=""Node"">
        '    <PartNumberFormula Type=""SEPropertyFormulaString"">NA</PartNumberFormula>
        '    <HardwareFormula Type=""SEPropertyFormulaBoolean"">TRUE</HardwareFormula>
        '        <Hexagon_head_bolts_and_screws Type=""Node"">
        '            <ISO_4014_-_Hexagon_head_bolts_-_normal_pitch Type=""Node"">
        '            <TemplateFormula Type=""TemplateFormula"">ISO4014.par</TemplateFormula>
        '            <FilenameFormula Type=""FilenameFormula"">ISO_4014\ISO_4014_%{Name}x%{Length}_%{MaterialFormula}.par</FilenameFormula>
        '            <DescriptionFormula Type=""SEPropertyFormulaString"">ISO 4014 %{Description} x %{Length} - %{MaterialFormula}</DescriptionFormula>
        '            <MaterialFormula Type=""SEPropertyFormulaMaterial"">ST, SS, A2, A2-50, A2-70, A4, A4-50, A4-70, A4-80</MaterialFormula>
        '                <Size_M1.6 Type=""Node"">
        '                    <Include Type=""Boolean"">True</Include>
        '                    <Name Type=""String"">Screw_M1.6</Name>
        '                    <Description Type=""String"">Screw M1.6</Description>
        '                    <ThreadDescription Type=""ParameterString"">M1.6</ThreadDescription>
        '                    <NominalDiameter Type=""Variable"">1.6</NominalDiameter>
        '                    <d Type=""Variable"">1.6</d>
        '                    <p Type=""Variable"">0,35</p>
        '                    <c Type=""Variable"">0,25</c>
        ' ...

        Dim XmlOutList As New List(Of String)
        Dim InTag As Boolean = False
        Dim InQuotes As Boolean = False

        For i = 0 To XmlList.Count - 1

            Dim Line As String = XmlList(i)

            Dim OutLine As String = ""

            If i = 0 Then
                ' The first line is always added by the program: <?xml version=""1.0" encoding=""utf-8""?>
                ' Avoid complications with '?' by taking it whole.
                OutLine = Line
            Else
                ' Deal with repeated doublequotes
                Line = Line.Replace("""", Chr(182))

                For Each Character As String In Line
                    If Character = Chr(182) Then InQuotes = Not InQuotes
                    If Character = "<" And Not InQuotes Then InTag = True
                    If Character = ">" And Not InQuotes Then InTag = False

                    If InQuotes Then  ' Must be checked first to capture '<' or '>' in quoted text
                        OutLine = $"{OutLine}{Character}"
                    ElseIf InTag Then
                        'If Character = "," Then
                        '    OutLine = $"{OutLine}{Me.XmlCommaIndicator}"
                        'Else
                        '    OutLine = $"{OutLine}{Character}"
                        'End If

                        If StringToXmlDict.Keys.Contains(Character) Then
                            OutLine = $"{OutLine}{StringToXmlDict(Character)}"
                        Else
                            OutLine = $"{OutLine}{Character}"
                        End If
                    Else
                        OutLine = $"{OutLine}{Character}"
                    End If
                Next

                ' Replace repeated double quotes
                OutLine = OutLine.Replace(Chr(182), """")

                ' Fix closing forward slash in tag:  <p Type=""Variable"">0,35<.XmlForwardSlash.p> --> <p Type=""Variable"">0,35</p>
                OutLine = OutLine.Replace($"<{StringToXmlDict("/")}", "</")

                ' Fix the erroneous addition of '_' between the Name and the Type declaration in a tag.
                OutLine = OutLine.Replace("_Type=", " Type=")
            End If

            XmlOutList.Add(OutLine)

        Next

        Return XmlOutList
    End Function

    Public Function StringToXml(InString As String) As String

        ' ',' --> '.XmlComma.'
        ' '1/4-20 x 3/4' --> '1.XmlForwardSlash.4-20_x_3.XmlForwardSlash.4'

        Dim OutString As String = InString

        ' Deal with repeated doublequotes
        OutString = OutString.Replace("""", Chr(182))

        For Each Character As String In StringToXmlDict.Keys
            Dim Value As String = ""
            Value = StringToXmlDict(Character)
            'If Character = " " Then
            '    Value = "_"
            'Else
            '    Value = StringFromXmlDict(Character)
            'End If
            OutString = OutString.Replace(Character, Value)
        Next

        ' Replace repeated double quotes
        OutString = OutString.Replace(Chr(182), """")

        ' Fix closing forward slash in tag:  <p Type=""Variable"">0,35<.XmlForwardSlash.p> --> <p Type=""Variable"">0,35</p>
        OutString = OutString.Replace($"<{StringToXmlDict("/")}", "</")

        Return OutString
    End Function

    Public Function StringFromXml(InString As String) As String

        ' '.XmlComma.' --> ','
        ' '1.XmlForwardSlash.4-20' --> '1/4-20'

        Dim OutString As String = InString

        ' Deal with repeated doublequotes
        'OutString = OutString.Replace("""", Chr(182))
        OutString = OutString.Replace("""", Chr(182))

        For Each XmlReplacementString As String In StringFromXmlDict.Keys
            Dim Value = StringFromXmlDict(XmlReplacementString)
            OutString = OutString.Replace(XmlReplacementString, Value)
        Next

        ' Replace repeated double quotes
        OutString = OutString.Replace(Chr(182), """")

        Return OutString
    End Function

    Public Sub PopulateStringToXmlDicts()

        'https://stackoverflow.com/questions/65534945/allowed-symbols-in-xml-element-name

        Me.StringToXmlDict = New Dictionary(Of String, String)
        Me.StringFromXmlDict = New Dictionary(Of String, String)

        Me.StringToXmlDict(" ") = "_"

        Me.StringToXmlDict("!") = ".XmlExclamationMark."

        'Me.StringToXmlDict(""")=".XmlDouble quotes (or speech marks)."

        Me.StringToXmlDict("#") = ".XmlNumberSign."
        Me.StringToXmlDict("$") = ".XmlDollarSign."
        Me.StringToXmlDict("%") = ".XmlPercentSign."
        Me.StringToXmlDict("&") = ".XmlAmpersand."
        Me.StringToXmlDict("'") = ".XmlSingleQuote."
        Me.StringToXmlDict("(") = ".XmlOpenParenthesis."
        Me.StringToXmlDict(")") = ".XmlCloseParenthesis."
        Me.StringToXmlDict("*") = ".XmlAsterisk."
        Me.StringToXmlDict("+") = ".XmlPlus."
        Me.StringToXmlDict(",") = ".XmlComma."

        'Me.StringToXmlDict("-") = ".XmlMinus."
        'Me.StringToXmlDict(".") = ".XmlPeriod."

        Me.StringToXmlDict("/") = ".XmlForwardSlash."
        Me.StringToXmlDict(":") = ".XmlColon."
        Me.StringToXmlDict(";") = ".XmlSemicolon."

        'Me.StringToXmlDict("<")=".XmlLess than (or open angled bracket)."
        'Me.StringToXmlDict("=")=".XmlEquals."
        'Me.StringToXmlDict(">")=".XmlGreater than (or close angled bracket)."

        Me.StringToXmlDict("?") = ".XmlQuestionMark."  ' <?xml version=""1.0" encoding=""utf-8""?>

        Me.StringToXmlDict("@") = ".XmlAtSign."
        Me.StringToXmlDict("[") = ".XmlOpeningBracket."
        Me.StringToXmlDict("\") = ".XmlBackslash."
        Me.StringToXmlDict("]") = ".XmlClosingBracket."
        Me.StringToXmlDict("^") = ".XmlCaret."

        'Me.StringToXmlDict("_") = ".XmlUnderscore."

        Me.StringToXmlDict("`") = ".XmlGraveAccent."
        Me.StringToXmlDict("{") = ".XmlOpeningBrace."
        Me.StringToXmlDict("|") = ".XmlVerticalBar."
        Me.StringToXmlDict("}") = ".XmlClosingBrace."
        Me.StringToXmlDict("~") = ".XmlTilde."

        For Each Key In Me.StringToXmlDict.Keys
            Dim Value As String = Me.StringToXmlDict(Key)
            Me.StringFromXmlDict(Value) = Key
        Next

    End Sub

    Public Function ReadExcel(FileName As String) As List(Of List(Of String))
        'System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance) ' Needed by ExcelReader

        If Not IO.File.Exists(FileName) Then
            Dim s As String = $"File not found '{FileName}'{vbCrLf}{vbCrLf}"
            s = $"{s}Set it (and possibly the Library, Templates, and Data directories) in the Tree Search Options dialog "
            s = $"{s}then restart the program. "
            MsgBox(s, vbOKOnly, "File not found")
            Return Nothing
        End If

        Dim tmpList As New List(Of List(Of String))
        Dim i As Integer = 0

        Try
            Using stream = System.IO.File.Open(FileName, IO.FileMode.Open, IO.FileAccess.Read)
                ' Auto-detect format, supports:
                '  - Binary Excel files (2.0-2003 format; *.xls)
                '  - OpenXml Excel files (2007 format; *.xlsx, *.xlsb)
                Using reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream)
                    ' Choose one of either 1 or 2:

                    ' 1. Use the reader methods
                    Do ' Loops through a sheet at a time
                        While reader.Read() ' Reads a row at a time

                            Dim EmptyRow As Boolean = True
                            For ColIdx As Integer = 0 To reader.FieldCount - 1
                                Dim s As String = CStr(reader.GetValue(ColIdx))
                                If s IsNot Nothing AndAlso Not s.Trim = "" Then
                                    EmptyRow = False
                                    Exit For
                                End If
                            Next

                            If Not EmptyRow Then
                                Dim tmpInnerList As New List(Of String)
                                tmpInnerList.Add(reader.Name)
                                For ColIdx As Integer = 0 To reader.FieldCount - 1
                                    Dim s As String = CStr(reader.GetValue(ColIdx))
                                    If s IsNot Nothing Then
                                        ' Fix smart quotes
                                        s = s.Replace(ChrW(&H2018), CChar("'")).Replace(ChrW(&H2019), CChar("'"))
                                        s = s.Replace(ChrW(&H201A), CChar("""")).Replace(ChrW(&H201B), CChar(""""))
                                        s = s.Replace(ChrW(&H201C), CChar("""")).Replace(ChrW(&H201D), CChar(""""))
                                    Else
                                        s = ""
                                    End If
                                    tmpInnerList.Add(s)
                                Next
                                tmpList.Add(tmpInnerList)

                            End If

                        End While
                    Loop While reader.NextResult()

                    '' 2. Use the AsDataSet extension method
                    'Dim result = reader.AsDataSet()

                    '' The result of each spreadsheet is in result.Tables
                End Using
            End Using
        Catch ex As Exception
            MsgBox(String.Format("Could not open {0}.  It may be open elsewhere.", IO.Path.GetFileName(FileName)), vbOKOnly, "Unable to open file")
            Return Nothing
        End Try

        Return tmpList
    End Function

    Private Function ExcelCleanup(
        ExcelData As List(Of List(Of String)),
        Sheetname As String
        ) As List(Of List(Of String))

        Dim OutData As New List(Of List(Of String))

        ' Remove header row
        ExcelData.RemoveAt(0)

        For Each Row As List(Of String) In ExcelData
            ' Check tab name
            If Not Row(0) = Sheetname Then Continue For

            ' Check Comment
            If Row(1).ToLower = "comment" Then Continue For

            ' Check Favorite
            If Me.FavoritesOnly And Not Row(1).ToLower = "true" Then Continue For

            Row.RemoveAt(1)
            Row.RemoveAt(0)

            Dim OutList As New List(Of String)
            'Dim IndentCount As Integer = 0
            Dim IndentCount As Integer = 1
            For Each Col As String In Row
                'If Col IsNot Nothing AndAlso Not Col.Trim = "" AndAlso Not Col.Trim = Sheetname Then
                '    If Col = "Node" Then
                '        Col = String.Format("{0}_{1}", Col, CStr(IndentCount - 1))  ' Node -> Node_1
                '    End If
                '    OutList.Add(Col)
                'End If
                If Col IsNot Nothing AndAlso Not Col.Trim = "" Then
                    If Col = "Node" Then
                        Col = String.Format("{0}_{1}", Col, CStr(IndentCount - 1))  ' Node -> Node_1
                    End If
                    OutList.Add(Col)
                End If
                IndentCount += 1
            Next
            If OutList.Count > 0 Then
                OutData.Add(OutList)
            End If
        Next

        Return OutData
    End Function

    Private Function ExcelToXml(
        ExcelTopLevel As List(Of List(Of String)),
        ExcelAll As List(Of List(Of String)),
        Splash As FormSplash
        ) As List(Of String)

        Dim XmlList As New List(Of String)
        Dim NextRow As Integer = 0
        Dim Stack As New Stack(Of String)
        Dim Token As String
        Dim Value As String
        Dim Level As Integer = 0
        Dim OldValue As String

        Dim ExcelDataReaderCache As New Dictionary(Of String, List(Of List(Of String)))

        Dim Indent = "    "
        Dim Indents As New List(Of String)
        For tmpLevel As Integer = 0 To 30
            If tmpLevel = 0 Then
                Indents.Add("")
            Else
                Indents.Add(String.Format("{0}{1}", Indents(tmpLevel - 1), Indent))
            End If
        Next

        XmlList.Add("<?xml version=""1.0"" encoding=""utf-8""?>")

        For Each Row As List(Of String) In ExcelTopLevel
            ' Row Examples
            ' ["Node_0", "Solid_Edge_Storekeeper"]
            ' ["Node_2", "FHCS"]
            Token = Row(0) ' "Node_2"
            Value = Row(1) ' "FHCS"

            Splash.UpdateStatus($"Building XML {Token} {Value}")

            If Token.Contains("Node_") Then
                Level = CInt(Token.Split(CChar("_"))(1))

                If Stack.Count < Level + 1 Then
                    Stack.Push(Value)
                    XmlList.Add(String.Format("{0}<{1} Type=""Node"">", Indents(Level), Value))
                Else
                    Do Until Stack.Count = Level
                        Dim tmpLevel As Integer = Stack.Count - 1
                        OldValue = Stack.Pop
                        XmlList.Add(String.Format("{0}</{1}>", Indents(tmpLevel), OldValue))
                    Loop
                    Stack.Push(Value)
                    XmlList.Add(String.Format("{0}<{1} Type=""Node"">", Indents(Level), Value))
                End If

            ElseIf Token = "Nodes" Then
                Dim tmpStartLevel = Level + 1
                Dim tmpDataSource = Value.Split(":")(0)  ' Sheet:AnsiFastenersBHCS -> Sheet, AnsiFasteners.xls:BHCS -> AnsiFasteners.xls
                Dim tmpSheetname = Value.Split(":")(1)  ' Sheet:AnsiFastenersBHCS -> AnsiFastenersBHCS, , AnsiFasteners.xls:BHCS -> BHCS
                Dim SubLevelList As List(Of String)
                If tmpDataSource = "Sheet" Then ' It's a tab in the main spreadsheet
                    SubLevelList = ExcelDetailSheetToXml(ExcelAll, tmpSheetname, tmpStartLevel, Indents)
                Else  ' It's an excel filename
                    tmpDataSource = $"{Me.DataDirectory}\{tmpDataSource}"
                    If Not ExcelDataReaderCache.Keys.Contains(tmpDataSource) Then
                        ExcelDataReaderCache(tmpDataSource) = ReadExcel(tmpDataSource)
                        If ExcelDataReaderCache(tmpDataSource) Is Nothing Then Return Nothing
                    End If
                    SubLevelList = ExcelDetailSheetToXml(ExcelDataReaderCache(tmpDataSource), tmpSheetname, tmpStartLevel, Indents)
                End If
                If SubLevelList IsNot Nothing Then
                    For Each s As String In SubLevelList
                        XmlList.Add(s)
                    Next
                End If
            Else
                Dim PropertyOnly As String = Row(0).Split(" ")(0)
                XmlList.Add(String.Format("{0}<{1}>{2}</{3}>", Indents(Level), Row(0), Row(1), PropertyOnly))
            End If

        Next

        While Stack.Count > 0
            Dim tmpLevel As Integer = Stack.Count - 1
            OldValue = Stack.Pop
            XmlList.Add(String.Format("{0}</{1}>", Indents(tmpLevel), OldValue))
        End While

        '' ########## Code to find all current Types in the document when needed ##########

        'Dim KnownTypes As New List(Of String)
        'Dim Matches As MatchCollection
        ''Dim MatchString As Match
        'Dim Pattern As String

        'Pattern = "Type=""[^""]*"""  ' Any number of substrings that start with 'Type="' and end with the first encountered '"'.

        'For Each Line As String In XmlList
        '    Matches = Regex.Matches(Line, Pattern)
        '    If Matches.Count > 0 Then
        '        For Each MatchString As Match In Matches
        '            If Not KnownTypes.Contains(MatchString.Value) Then KnownTypes.Add(MatchString.Value)
        '        Next
        '    End If
        'Next

        Return XmlList
    End Function

    Private Function ExcelDetailSheetToXml(
        ExcelAll As List(Of List(Of String)),
        Sheetname As String,
        StartLevel As Integer,
        Indents As List(Of String)
        ) As List(Of String)

        Dim XmlList As New List(Of String)

        Dim tf As Boolean

        ' The first entry of each row in ExcelAll is the sheet name.
        ' Extract only those rows that match Sheetname.
        Dim ExcelSheet As New List(Of List(Of String))
        For Each RowList As List(Of String) In ExcelAll
            If RowList(0) = Sheetname Then
                Dim tmpList As New List(Of String)
                For Idx As Integer = 1 To RowList.Count - 1  ' Discard sheet name
                    tmpList.Add(RowList(Idx))
                Next
                ExcelSheet.Add(tmpList)
            End If
        Next

        If ExcelSheet.Count = 0 Then
            Return Nothing
        End If

        ' Read the headers, then remove them from ExcelSheet.
        Dim NameList As List(Of String) = ExcelSheet(0) ' Include, Size, Name,   Description, OD,       Wall
        Dim TypeList As List(Of String) = ExcelSheet(1) ' Boolean, Node, String, String,      Variable, LeafNodeVariable
        ExcelSheet.RemoveAt(1)
        ExcelSheet.RemoveAt(0)

        ' Find the Node and Favorite columns.
        Dim NodeIdx As Integer = -1
        Dim NodeCount As Integer = 0
        Dim IncludeIdx As Integer = -1
        For Idx As Integer = 0 To TypeList.Count - 1
            If TypeList(Idx) = "Node" Then
                NodeIdx = Idx
                NodeCount += 1
            End If
            If (NameList(Idx) = "Include" Or NameList(Idx) = "Favorite") And IncludeIdx = -1 Then
                IncludeIdx = Idx
            End If
        Next
        If Not NodeCount = 1 Then Return Nothing

        ' Process each row.  Headers have been removed.  Only data remains.
        For Each Row As List(Of String) In ExcelSheet

            ' Check if this row should be ignored.
            If Me.FavoritesOnly Then
                tf = Not IncludeIdx = -1
                tf = tf AndAlso Not Row(IncludeIdx).ToLower = "true"
                tf = tf AndAlso Not Row(IncludeIdx).ToLower = "t"
                If tf Then
                    Continue For
                End If
            End If
            tf = Not IncludeIdx = -1
            tf = tf AndAlso Row(IncludeIdx).ToLower = "comment"
            If tf Then
                Continue For
            End If

            ' Create the opening tag of the top node of this row
            '             <Size_0-80 Type="Node">
            XmlList.Add(String.Format("{0}<{1}_{2} Type=""Node"">", Indents(StartLevel), NameList(NodeIdx), Row(NodeIdx)))

            ' Process individual cells of the spreadsheet in this row
            For ColIdx As Integer = 0 To Row.Count - 1

                ' Skip the Node column and any blank cells.
                ' Keep the Favorite column.  It might be useful in the future.
                If ColIdx = NodeIdx Then Continue For ' Don't need the Node entry
                If Row(ColIdx).Trim = "" Then Continue For ' Don't need any blank entries

                If Not TypeList(ColIdx).Contains("LeafNode") Then
                    ' For non-LeafNodes, open and close the tag on the same line
                    ' </NominalDiameter Type="Variable">0.164</NominalDiameter>
                    Dim tmpName As String = NameList(ColIdx)
                    Dim tmpType As String = TypeList(ColIdx)
                    Dim tmpValue As String = Row(ColIdx)

                    If Me.UseXmlSchema And tmpName = "Favorite" Then
                        tmpName = "FavoritesFormula"
                    End If
                    XmlList.Add(String.Format("{0}<{1} Type=""{2}"">{3}</{1}>", Indents(StartLevel + 1), tmpName, tmpType, tmpValue))
                Else
                    ' For LeafNodes, open and close on different lines, housing the data within
                    ' <Length_0.500 Type="LeafNode">
                    '     <Length Type="Double">0.500</Length>
                    ' </Length_0.500>

                    ' Get the data in the cell
                    Dim tmpValue As String = Row(ColIdx) ' 0.500, 0,500 -> 0.500

                    Dim tmpOuterName As String = String.Format("{0}_{1}", NameList(ColIdx), tmpValue) ' Length_0.500
                    Dim tmpOuterType As String = "LeafNode"
                    Dim tmpInnerName As String = NameList(ColIdx) ' Length
                    Dim tmpInnerType As String = TypeList(ColIdx).Replace("LeafNode", "") ' LeafNodeDouble -> Double

                    XmlList.Add(String.Format("{0}<{1} Type=""{2}"">", Indents(StartLevel + 1), tmpOuterName, tmpOuterType))
                    XmlList.Add(String.Format("{0}<{1} Type=""{2}"">{3}</{1}>", Indents(StartLevel + 2), tmpInnerName, tmpInnerType, tmpValue))
                    XmlList.Add(String.Format("{0}</{1}>", Indents(StartLevel + 1), tmpOuterName))

                End If
            Next

            ' Close the outer tag for this row
            ' Check if any items have been added for this row
            If XmlList(XmlList.Count - 1) = String.Format("{0}<{1}_{2} Type=""Node"">", Indents(StartLevel), NameList(NodeIdx), Row(NodeIdx)) Then
                Return Nothing
            Else
                XmlList.Add(String.Format("{0}</{1}_{2}>", Indents(StartLevel), NameList(NodeIdx), Row(NodeIdx)))
            End If

        Next

        Return XmlList
    End Function

    Public Function XmlNodeFromPath(FullPath As String) As XmlNode

        Dim Node As XmlNode = Nothing
        Dim FullPathList As List(Of String) = FullPath.Split("\").ToList

        Dim CurrentNode = XmlDoc.ChildNodes(1) ' Root node

        For i = 0 To FullPathList.Count - 1
            Dim NextNodeName = ""
            If i < FullPathList.Count - 1 Then
                NextNodeName = FullPathList(i + 1)
            Else
                Node = CurrentNode
                Exit For
            End If

            Dim ChildNodes = CurrentNode.ChildNodes
            For Each tmpNode As Xml.XmlNode In ChildNodes

                If tmpNode.Name = StringToXml(NextNodeName) Then
                    CurrentNode = tmpNode
                    'Continue For
                    Exit For
                End If
            Next
        Next

        Return Node

    End Function

    Public Function PathFromXmlNode(Node As XmlNode) As String
        Dim FullPath As String = Nothing
        Dim ReversedList As New List(Of String)

        Dim CurrentNode As XmlNode = Node

        While CurrentNode IsNot Nothing
            ReversedList.Add(CurrentNode.Name)
            CurrentNode = CurrentNode.ParentNode
        End While

        ReversedList.RemoveAt(ReversedList.Count - 1)  ' Removes the #document entry

        For i = ReversedList.Count - 1 To 0 Step -1
            FullPath = $"{FullPath}\{ReversedList(i)}"
        Next

        Return FullPath
    End Function

    Public Function SearchTVFilename(Filename As String, _ErrorLogger As Logger) As TreeNode
        Dim TVOutNode As TreeNode = Nothing

        Dim TVCurrentNode As TreeNode = TreeView1.Nodes(0)

        TreeView1.BeginUpdate()
        DataGridViewDataInspector.Visible = False
        'ComboBoxMaterials.Visible = False
        Me.SearchingTVFilename = True

        DoSearchTVFilename(TVCurrentNode, Filename, TVOutNode, _ErrorLogger)

        TreeView1.EndUpdate()
        DataGridViewDataInspector.Visible = True
        'ComboBoxMaterials.Visible = True
        Me.SearchingTVFilename = False

        Return TVOutNode
    End Function

    Private Sub DoSearchTVFilename(TVInNode As TreeNode, Filename As String, ByRef TVOutNode As TreeNode, _ErrorLogger As Logger)

        If TVInNode.Nodes.Count > 0 Then
            For Each ChildNode As TreeNode In TVInNode.Nodes
                If TVOutNode IsNot Nothing Then
                    Exit For
                End If
                DoSearchTVFilename(ChildNode, Filename, TVOutNode, _ErrorLogger)
            Next
        Else
            Me.SelectedNodeFullPath = TVInNode.FullPath
            Dim tmpFilename = GetFilenameFromPropsFormula(IO.Path.GetExtension(Filename), _ErrorLogger)
            tmpFilename = IO.Path.GetFileName(tmpFilename)
            TextBoxStatus.Text = tmpFilename
            System.Windows.Forms.Application.DoEvents()

            If Not tmpFilename = "" Then
                If Me.MaterialsList IsNot Nothing Then
                    For Each Material As String In Me.MaterialsList
                        Filename = Filename.Replace(Material, "")
                        tmpFilename = tmpFilename.Replace(Material, "")
                    Next
                End If
                If tmpFilename = Filename Then
                    TVOutNode = TVInNode
                End If

            End If
        End If
    End Sub

    Public Sub ReloadXml()
        Dim PreviousAlwaysReadExcel As Boolean = Me.AlwaysReadExcel

        Me.TreeView1.Nodes.Clear()
        Dim Splash As New FormSplash
        Splash.Show()
        LoadXml(Splash)
        Splash.Dispose()

        Me.AlwaysReadExcel = PreviousAlwaysReadExcel
    End Sub



    ' ###### EVENT HANDLERS ######

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Startup()
    End Sub


    Private Sub TreeView1_NodeMouseClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles TreeView1.NodeMouseClick

        If Not Me.SelectedNodeFullPath = e.Node.FullPath Then Me.SelectedNodeFullPath = e.Node.FullPath

        TreeView1.SelectedNode = e.Node

        'If e.Node.Nodes.Count = 0 Then
        '    If e.Button = MouseButtons.Right Then
        '        ContextMenuStrip1.Show(TreeView1.PointToScreen(e.Location))
        '    End If
        'End If

        If e.Button = MouseButtons.Right Then
            ContextMenuStrip1.Show(TreeView1.PointToScreen(e.Location))
        End If

    End Sub

    Private Sub ButtonClose_Click(sender As Object, e As EventArgs) Handles ButtonClose.Click
        If ButtonClose.Text = "Stop" Then
            Me.ErrorLogger.RequestAbort()
        Else
            'Me.PrePopulate = False
            Me.AddToLibraryOnly = False

            Dim UP As New UtilsPreferences
            UP.SaveFormMainSettings(Me, SavingPresets:=False)
            Me.PropertiesData.Save()

            OleMessageFilter.Revoke()

            End
        End If
    End Sub

    Private Sub Form1_Closing(sender As Object, e As EventArgs) Handles Me.FormClosing
        'Me.PrePopulate = False
        Me.AddToLibraryOnly = False

        Dim UP As New UtilsPreferences
        UP.SaveFormMainSettings(Me, SavingPresets:=False)
        Me.PropertiesData.Save()

        OleMessageFilter.Revoke()

        End
    End Sub

    Private Sub AddToAssemblyMenuItem_Click(sender As Object, e As EventArgs) Handles AddToAssemblyMenuItem.Click
        Dim Node = TreeView1.SelectedNode
        If Node.Nodes.Count = 0 Then
            Me.ErrorLogger = New HCErrorLogger("Storekeeper")
            Me.FileLogger = Me.ErrorLogger.AddFile("Add to assembly")
            Try
                Process()
            Catch ex As Exception
                Me.FileLogger.AddMessage("Error processing file")
                Me.FileLogger.AddMessage(ex.ToString)
            End Try
            Me.ErrorLogger.ReportErrors(UseMessageBox:=True)
        Else
            MsgBox("This is a category header, not an individual part.  It cannot be added to an assembly", vbOKOnly, "Category header")
        End If
    End Sub

    Private Sub ButtonOptions_Click(sender As Object, e As EventArgs) Handles ButtonOptions.Click

        If Me.AlwaysOnTopTimer IsNot Nothing Then Me.AlwaysOnTopTimer.Stop()
        Me.TopMost = False

        Dim FO As New FormTreeSearchOptions(Me)
        FO.ShowDialog()

        If FO.DialogResult = DialogResult.OK Then
            ' Nothing to do here.  The options dialog updates parameters in Form_Main.
        End If

        If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()

    End Sub

    Public Sub DISEApplicationEvents_AfterCommandRun(ByVal theCommandID As Integer)
        If theCommandID = 57637 Then ' SolidEdgeConstants.AssemblyCommandConstants.AssemblyEditPaste
            AssemblyPasteComplete = True
        End If
    End Sub

    Private Sub ButtonCollapse_Click(sender As Object, e As EventArgs) Handles ButtonCollapse.Click
        TreeView1.CollapseAll()
        TreeView1.Nodes(0).Expand()
    End Sub

    Private Sub LabelCollapse_Click(sender As Object, e As EventArgs) Handles LabelSaveIn.Click
        ButtonCollapse.PerformClick()
    End Sub

    Private Sub ButtonPropertySearchOptions_Click(sender As Object, e As EventArgs) Handles ButtonPropertySearchOptions.Click

        If Me.AlwaysOnTopTimer IsNot Nothing Then Me.AlwaysOnTopTimer.Stop()
        Me.TopMost = False

        Dim FPSO As New FormPropertySearchOptions(Me)
        FPSO.ShowDialog()

        ' FormPropertySearchOptions populates relevant FMain properties on ButtonOK.Click

        If FPSO.DialogResult = DialogResult.OK Then
            Dim ColIdx As Integer

            DataGridViewVendorParts.Columns.Clear()
            ColIdx = DataGridViewVendorParts.Columns.Add("Filename", "Filename")
            DataGridViewVendorParts.Columns(ColIdx).Width = 150
            ColIdx = DataGridViewVendorParts.Columns.Add("Path", "Path")
            DataGridViewVendorParts.Columns(ColIdx).Width = 50
            For i = 0 To PropertiesToSearchList.Count - 1
                Dim PropString As String = PropertiesToSearchList(i)
                ColIdx = DataGridViewVendorParts.Columns.Add($"Prop_{i + 1}", PropString)
                DataGridViewVendorParts.Columns(ColIdx).AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
            Next
        End If

        If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()

    End Sub

    Private Function CheckPropertySearchStartConditions(StartLogger As Logger) As Boolean
        Dim Success As Boolean = True

        If Not IO.Path.Exists(AssemblyTemplate) Then
            StartLogger.AddMessage($"Assembly template not found '{AssemblyTemplate}'")
        End If
        If Not IO.Path.Exists(PartTemplate) Then
            StartLogger.AddMessage($"Part template not found '{PartTemplate}'")
        End If
        If Not IO.Path.Exists(SheetmetalTemplate) Then
            StartLogger.AddMessage($"Sheetmetal template not found '{SheetmetalTemplate}'")
        End If
        If Me.PropertyCacheDirectories IsNot Nothing Then
            If Me.PropertyCacheDirectories.Count = 0 Then
                StartLogger.AddMessage($"No property search directories specified")
            Else
                For Each Dirname In Me.PropertyCacheDirectories
                    If Not IO.Path.Exists(Dirname) Then
                        StartLogger.AddMessage($"Property search directory not found '{Dirname}'")
                    End If
                Next
            End If
        Else
            StartLogger.AddMessage($"Property search directories not initialized")
        End If
        If PropertiesToSearchList.Count = 0 Then
            StartLogger.AddMessage($"Properties to search not specified")
        Else
            Dim MissingProps As New List(Of String)
            For Each PropsetPropnamePair In PropertiesToSearchList
                Dim Splitter = PropsetPropnamePair.Split("."c, count:=2)
                If Not Splitter.Count = 2 Then
                    MissingProps.Add(PropsetPropnamePair)
                    Continue For
                End If
                Dim Propset = Splitter(0)
                Dim Propname = Splitter(1)

                Dim tmpPropertyData As PropertyData = Me.PropertiesData.GetPropertyData(Propset, Propname)

                ' Custom properties that have a duplicate name in System properties
                ' are stored as a System property with .IsDuplicate set to True.
                If tmpPropertyData Is Nothing AndAlso Propset.Equals("Custom", StringComparison.OrdinalIgnoreCase) Then
                    tmpPropertyData = Me.PropertiesData.GetPropertyData(Propname)
                    If tmpPropertyData IsNot Nothing AndAlso Not tmpPropertyData.IsDuplicate Then tmpPropertyData = Nothing
                End If

                If tmpPropertyData Is Nothing Then MissingProps.Add(PropsetPropnamePair)

            Next
            If MissingProps.Count > 0 Then
                StartLogger.AddMessage("Search properties not found.  Either repopulate from templates, or customize and add manually.")
                For Each MissingProp As String In MissingProps
                    StartLogger.AddMessage($"    {MissingProp}")
                Next
            End If
        End If

        If Me.PropertiesCache Is Nothing Then
            TextBoxStatus.Text = "Retrieving property cache"
            System.Windows.Forms.Application.DoEvents()
            Me.PropertiesCache = New HCPropertiesCache(Me, StartLogger)
            ' Reading the cache from disk does not make it up to date.  Don't set Me.PropertyCacheOutOfDate = False.
            TextBoxStatus.Text = ""
        End If

        If Me.PropertiesCache.Items.Count = 0 Then
            StartLogger.AddMessage($"The property cache is empty and needs to be updated")
        End If

        Success = Not StartLogger.HasErrors

        Return Success

    End Function

    Private Sub ButtonSearchProperties_Click(sender As Object, e As EventArgs) Handles ButtonSearchProperties.Click

        Dim ErrorLogger As New HCErrorLogger("Storekeeper")
        Dim StartLogger As Logger = ErrorLogger.AddFile("Check start conditions")

        If Not CheckPropertySearchStartConditions(StartLogger) Then
            ErrorLogger.ReportErrors(UseMessageBox:=True)
            Exit Sub
        ElseIf Me.PropertyCacheOutOfDate Then
            Dim s As String = ""
            s = $"The property cache is out of date.{vbCrLf}"
            s = $"{s}Click OK to use it as is.{vbCrLf}"
            s = $"{s}Click Cancel to stop the search, then update {vbCrLf}"
            s = $"{s}the cache on the Property Search options page.{vbCrLf}"
            Dim Result = MsgBox(s, vbOKCancel, "Property cache out of date")
            If Result = vbCancel Then Exit Sub
        End If

        Dim SearchTerms As New List(Of String)
        For Each SearchTerm As String In TextBoxSearchTerms.Text.Trim.Split(CChar(" ")).ToList
            If Not SearchTerm.Trim = "" Then
                SearchTerms.Add(SearchTerm)
            End If
        Next

        Dim MatchDict As New Dictionary(Of String, List(Of String))

        For Each Filename As String In PropertiesCache.Items.Keys

            TextBoxStatus.Text = $"Searching {IO.Path.GetFileName(Filename)}"
            System.Windows.Forms.Application.DoEvents()

            Dim ValueList As New List(Of String)

            For Each PropsetPropnamePair In PropertiesToSearchList

                Dim Splitter = PropsetPropnamePair.Split("."c, count:=2)
                Dim Propset = Splitter(0)
                Dim Propname = Splitter(1)

                If Propset.Equals("System", StringComparison.OrdinalIgnoreCase) Then
                    Dim tmpPropertyData = Me.PropertiesData.GetPropertyData(Propset, Propname)
                    If tmpPropertyData IsNot Nothing Then Propname = tmpPropertyData.EnglishName
                End If

                Dim PropertyValue = If(CStr(Me.PropertiesCache.GetPropValue(Filename, Propset, Propname)), "").Trim

                ValueList.Add(PropertyValue)
            Next

            Dim AllMatch As Boolean = True
            For Each SearchTerm As String In SearchTerms
                Dim TermMatch As Boolean = False
                For Each Value As String In ValueList
                    If Value.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) Then
                        TermMatch = True
                        Exit For
                    End If
                Next
                AllMatch = AllMatch And TermMatch
                If Not AllMatch Then Exit For
            Next
            If AllMatch Then MatchDict(Filename) = ValueList

        Next

        DataGridViewVendorParts.Rows.Clear()

        If MatchDict.Count > 0 Then
            For Each Filename As String In MatchDict.Keys
                Dim RowIdx As Integer = DataGridViewVendorParts.Rows.Add()
                DataGridViewVendorParts.Rows(RowIdx).Cells(0).Value = IO.Path.GetFileName(Filename)
                DataGridViewVendorParts.Rows(RowIdx).Cells(1).Value = Filename
                For i = 0 To MatchDict(Filename).Count - 1
                    DataGridViewVendorParts.Rows(RowIdx).Cells(i + 2).Value = MatchDict(Filename)(i)
                Next
            Next
        End If

        TextBoxStatus.Text = $"{MatchDict.Count} files found"

    End Sub

    Private Sub DataGridView2_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridViewVendorParts.CellMouseDown
        ' https://stackoverflow.com/questions/1718389/right-click-context-menu-for-datagridview

        If Not (e.RowIndex = -1 Or e.ColumnIndex = -1) Then
            DataGridViewVendorParts.CurrentCell = CType(sender, DataGridView).Rows(e.RowIndex).Cells(e.ColumnIndex)
            Dim PropertySearchFilename As String = CStr(DataGridViewVendorParts.Rows(e.RowIndex).Cells(1).Value)
            UpdateThumbnail(PropertySearchFilename, FullPathProvided:=True)

            If e.Button = MouseButtons.Right Then
            End If
        End If
    End Sub

    Private Sub AddToAssemblyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddToAssemblyToolStripMenuItem.Click
        Dim RowIdx As Integer = DataGridViewVendorParts.CurrentCell.RowIndex
        Dim PropertySearchFilename As String = CStr(DataGridViewVendorParts.Rows(RowIdx).Cells(1).Value)

        Me.ErrorLogger = New HCErrorLogger("Storekeeper")
        Me.FileLogger = Me.ErrorLogger.AddFile("Add to assembly")
        Try
            Process(PropertySearchFilename:=PropertySearchFilename)
        Catch ex As Exception
            Me.FileLogger.AddMessage("Error processing file")
            Me.FileLogger.AddMessage(ex.ToString)
        End Try
        Me.ErrorLogger.ReportErrors(UseMessageBox:=True)
    End Sub

    Private Sub ReplaceSelectedToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReplaceSelectedToolStripMenuItem1.Click
        Dim RowIdx As Integer = DataGridViewVendorParts.CurrentCell.RowIndex
        Dim PropertySearchFilename As String = CStr(DataGridViewVendorParts.Rows(RowIdx).Cells(1).Value)

        Me.ErrorLogger = New HCErrorLogger("Storekeeper")
        Me.FileLogger = Me.ErrorLogger.AddFile("Replace selected")
        Try
            Process(PropertySearchFilename:=PropertySearchFilename, Replace:=True)
        Catch ex As Exception
            Me.FileLogger.AddMessage("Error processing file")
            Me.FileLogger.AddMessage(ex.ToString)
        End Try
        Me.ErrorLogger.ReportErrors(UseMessageBox:=True)
    End Sub

    Private Sub ReplaceAllToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReplaceAllToolStripMenuItem1.Click
        Dim RowIdx As Integer = DataGridViewVendorParts.CurrentCell.RowIndex
        Dim PropertySearchFilename As String = CStr(DataGridViewVendorParts.Rows(RowIdx).Cells(1).Value)

        Me.ErrorLogger = New HCErrorLogger("Storekeeper")
        Me.FileLogger = Me.ErrorLogger.AddFile("Replace all")
        Try
            Process(PropertySearchFilename:=PropertySearchFilename, Replace:=True, ReplaceAll:=True)
        Catch ex As Exception
            Me.FileLogger.AddMessage("Error processing file")
            Me.FileLogger.AddMessage(ex.ToString)
        End Try
        Me.ErrorLogger.ReportErrors(UseMessageBox:=True)
    End Sub

    Private Sub OpenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        Dim RowIdx As Integer = DataGridViewVendorParts.CurrentCell.RowIndex
        Dim PropertySearchFilename As String = CStr(DataGridViewVendorParts.Rows(RowIdx).Cells(1).Value)

        Dim Info = New ProcessStartInfo()
        Info.FileName = PropertySearchFilename
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)

    End Sub

    Private Sub OpenFolderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenFolderToolStripMenuItem.Click
        Dim RowIdx As Integer = DataGridViewVendorParts.CurrentCell.RowIndex
        Dim PropertySearchFilename As String = CStr(DataGridViewVendorParts.Rows(RowIdx).Cells(1).Value)

        Dim Info = New ProcessStartInfo()
        Info.FileName = IO.Path.GetDirectoryName(PropertySearchFilename)
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)

        'System.Diagnostics.Process.Start(IO.Path.GetDirectoryName(PropertySearchFilename))

    End Sub

    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim Info = New ProcessStartInfo()
        Info.FileName = "https://github.com/rmcanany/SolidEdgeStorekeeper#readme"
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)
    End Sub

    Private Sub treeTestsSelection_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles TreeView1.AfterCheck
        ' https://stackoverflow.com/questions/7257356/checking-treeview-nodes

        If e.Action <> TreeViewAction.ByMouse And e.Action <> TreeViewAction.ByKeyboard Then Exit Sub

        CheckAllNodes(e.Node)
    End Sub

    Public Sub CheckAllNodes(ByRef TreeNodeToCheck As TreeNode)
        Dim val As Boolean = TreeNodeToCheck.Checked
        For Each n As TreeNode In TreeNodeToCheck.Nodes
            n.Checked = val
            If n.GetNodeCount(True) > 0 Then
                CheckAllNodes(n)
            End If
        Next
    End Sub

    Private Sub ButtonAddToLibrary_Click(sender As Object, e As EventArgs)
        Dim CheckedNodesList As New List(Of TreeNode)
        Dim RootNode = TreeView1.Nodes(0)
        GetCheckedNodes(RootNode, CheckedNodesList)
        Dim Count = CheckedNodesList.Count
        Dim MaxMsgCount = 30
        Dim s = ""

        If Count = 0 Then
            MsgBox("No checked items found", vbOKOnly)
            Exit Sub
        End If

        If Count = 1 Then
            s = $"Add this item to the library?{vbCrLf}{vbCrLf}"
        ElseIf Count <= MaxMsgCount Then
            s = $"Add these items to the library?{vbCrLf}{vbCrLf}"
        Else
            s = $"Add these items (and {Count - MaxMsgCount} more) to the library?{vbCrLf}{vbCrLf}"
        End If

        For i = 0 To CheckedNodesList.Count - 1
            If i = MaxMsgCount Then Exit For
            Dim Pathname = CheckedNodesList(i).FullPath
            Pathname = Pathname.Replace("Solid Edge Storekeeper\", "")
            s = $"{s}    {Pathname}{vbCrLf}"
        Next

        Dim Result = MsgBox(s, vbYesNo, "Add to Library")

        If Result = MsgBoxResult.Yes Then

            ErrorLogger = New HCErrorLogger("Storekeeper")

            AddToLibraryOnly = True
            ButtonClose.Text = "Stop"
            ButtonClose.BackColor = Color.Coral

            Dim AddedCount = 0

            For Each Node In CheckedNodesList
                Application.DoEvents()
                If ErrorLogger.Abort Then Exit For
                TreeView1.SelectedNode = Node
                FileLogger = ErrorLogger.AddFile("Add to library")
                Node.EnsureVisible()

                Try
                    Process()
                Catch ex As Exception
                    FileLogger.AddMessage("Error processing file")
                    FileLogger.AddMessage(ex.ToString)
                End Try

                AddedCount += 1
            Next

            'ReportErrors(ErrorLogger)
            Me.ErrorLogger.ReportErrors(UseMessageBox:=True)

            ButtonClose.Text = "Close"
            ButtonClose.BackColor = Color.White
            AddToLibraryOnly = False
            TextBoxStatus.Text = $"Added {AddedCount} items to the library"
        End If

    End Sub

    Private Sub GetCheckedNodes(Node As TreeNode, CheckedNodesList As List(Of TreeNode))

        If Node.Nodes.Count = 0 Then
            If Node.Checked Then CheckedNodesList.Add(Node)
        Else
            For Each SubNode As TreeNode In Node.Nodes
                GetCheckedNodes(SubNode, CheckedNodesList)
            Next
        End If
    End Sub

    Private Sub ReplaceSelectedToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReplaceSelectedToolStripMenuItem.Click

        Dim Node = TreeView1.SelectedNode
        If Node.Nodes.Count = 0 Then
            If Not (Me.FailedConstraintSuppress Or Me.FailedConstraintAllow) Then
                MsgBox("Set how to handle failed constraints on the Tree Search Options dialog", vbOKOnly, "Handling Failed Constraints")
                Exit Sub
            End If
            Me.ErrorLogger = New HCErrorLogger("Storekeeper")
            Me.FileLogger = Me.ErrorLogger.AddFile("Replace selected")

            Try
                Process(Replace:=True)
            Catch ex As Exception
                Me.FileLogger.AddMessage("Error processing file")
                Me.FileLogger.AddMessage(ex.ToString)
            End Try

            Me.ErrorLogger.ReportErrors(UseMessageBox:=True)
        Else
            MsgBox("This is a category header, not an individual part.  It cannot replace a part.", vbOKOnly, "Category header")
        End If

    End Sub

    Private Sub ReplaceAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReplaceAllToolStripMenuItem.Click

        Dim Node = TreeView1.SelectedNode
        If Node.Nodes.Count = 0 Then
            If Not (Me.FailedConstraintSuppress Or Me.FailedConstraintAllow) Then
                MsgBox("Set how to handle failed constraints on the Tree Search Options dialog", vbOKOnly, "Handle Failed Constraints")
                Exit Sub
            End If
            Me.ErrorLogger = New HCErrorLogger("Storekeeper")
            Me.FileLogger = Me.ErrorLogger.AddFile("Replace all")

            Try
                Process(Replace:=True, ReplaceAll:=True)
            Catch ex As Exception
                Me.FileLogger.AddMessage("Error processing file")
                Me.FileLogger.AddMessage(ex.ToString)
            End Try

            Me.ErrorLogger.ReportErrors(UseMessageBox:=True)
        Else
            MsgBox("This is a category header, not an individual part.  It cannot replace a part", vbOKOnly, "Category header")
        End If

    End Sub

    Private Sub ScrollToSelectedMenuItem_Click(sender As Object, e As EventArgs) Handles ScrollToSelectedMenuItem.Click

        Dim PreviousSelectedNodeFullPath As String = Me.SelectedNodeFullPath
        Dim Proceed As Boolean = True

        Me.ErrorLogger = New HCErrorLogger("Storekeeper")
        Me.FileLogger = Me.ErrorLogger.AddFile("Scroll to selected")

        If SEApp.ActiveSelectSet.Count = 0 Then
            Me.FileLogger.AddMessage("No parts selected in Solid Edge")
        Else
            Dim Occurrence As SolidEdgeAssembly.Occurrence = Nothing
            Dim Filename As String = ""

            Dim Item As Object = SEApp.ActiveSelectSet.Item(1)
            Dim ComType As Type = HCComObject.GetCOMObjectType(Item)

            Try
                If ComType IsNot Nothing Then
                    Select Case ComType.FullName.ToLower
                        Case "solidedgeassembly.occurrence"
                            Occurrence = CType(Item, SolidEdgeAssembly.Occurrence)
                        Case "solidedgeframework.reference"
                            Dim tmpReference As SolidEdgeFramework.Reference = CType(Item, SolidEdgeFramework.Reference)
                            Occurrence = CType(tmpReference.Object, SolidEdgeAssembly.Occurrence)
                        Case Else
                            Proceed = False
                            FileLogger.AddMessage($"Unable to process selected item of type '{ComType.FullName}'")
                    End Select
                Else
                    Proceed = False
                    FileLogger.AddMessage($"Unable to process selected item")
                End If
            Catch ex As Exception
                Proceed = False
                FileLogger.AddMessage($"Unable to process selected item")
            End Try

            If Proceed Then
                Filename = Occurrence.Name.Split(":")(0)  ' Part1.par:1 -> Part1.par

                Dim Node As TreeNode
                Node = SearchTVFilename(Filename, FileLogger)
                If Node IsNot Nothing Then
                    Me.SelectedNodeFullPath = Node.FullPath
                    Node.EnsureVisible()

                    Dim PreviousBackColor = Node.BackColor
                    TextBoxStatus.Text = Filename

                    For i = 0 To 5
                        If Node.BackColor = PreviousBackColor Then
                            Node.BackColor = Color.LightBlue
                        Else
                            Node.BackColor = PreviousBackColor
                        End If
                        System.Windows.Forms.Application.DoEvents()
                        System.Threading.Thread.Sleep(200)
                    Next
                    Node.BackColor = PreviousBackColor
                    System.Windows.Forms.Application.DoEvents()

                Else
                    Me.SelectedNodeFullPath = PreviousSelectedNodeFullPath
                    FileLogger.AddMessage($"Filename not found '{Filename}'")
                    TextBoxStatus.Text = ""
                End If
            End If



        End If

        Me.ErrorLogger.ReportErrors(UseMessageBox:=True)

    End Sub

    Private Sub FastenerStackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FastenerStackToolStripMenuItem.Click

        Dim Node = TreeView1.SelectedNode
        If Node.Nodes.Count = 0 Then
            If Me.AlwaysOnTopTimer IsNot Nothing Then Me.AlwaysOnTopTimer.Stop()
            Me.TopMost = False

            'Dim Node = TreeView1.SelectedNode

            Dim tmpErrorLogger As New HCErrorLogger("Storekeeper")
            Dim FastenerStackLogger = tmpErrorLogger.AddFile("Fastener stack")
            Dim Proceed As Boolean = CheckStartConditions(Nothing, FastenerStackLogger) ' Handles multiple material choices

            If tmpErrorLogger.HasErrors Then
                'ReportErrors(tmpErrorLogger)
                tmpErrorLogger.ReportErrors(UseMessageBox:=True)
            Else
                Dim FFS As New FormFastenerStack(Me)
                FFS.ShowDialog()
            End If

            If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()
        Else
            MsgBox("This is a category header, not an individual part.  It cannot be used in a fastener stack", vbOKOnly, "Category header")

        End If

    End Sub

    Private Sub EventTest(sender As Object, e As EventArgs)
        If TextBoxStatus.Text = "" Then
            TextBoxStatus.Text = "Clicked Set Style"
        Else
            TextBoxStatus.Text = ""
        End If
        Dim i = 0
    End Sub

    Private Sub HandleAlwaysOnTopTimerTick(sender As Object, e As EventArgs)

        Me.TopMost = True
        System.Windows.Forms.Application.DoEvents()
        Me.TopMost = False

    End Sub

    Private Sub ComboBoxSaveIn_TextChanged(sender As Object, e As EventArgs) Handles ComboBoxSaveIn.SelectedIndexChanged

        Select Case ComboBoxSaveIn.Text
            Case "Library"
                Me.SaveInLibrary = True
                Me.SaveInAssemblyDirectory = False
                Me.SaveInOther = False
            Case "Assy Dir"
                Me.SaveInLibrary = False
                Me.SaveInAssemblyDirectory = True
                Me.SaveInOther = False
            Case "Other"
                Me.SaveInLibrary = False
                Me.SaveInAssemblyDirectory = False
                Me.SaveInOther = True
        End Select

    End Sub

    Private Sub ComboBoxMaterials_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxMaterials.SelectedIndexChanged
        Me.ActiveMaterial = ComboBoxMaterials.Text
    End Sub

    Private Sub ComboBoxSaveIn_GotFocus(sender As Object, e As EventArgs) Handles ComboBoxSaveIn.GotFocus
        If Me.AlwaysOnTopTimer IsNot Nothing Then Me.AlwaysOnTopTimer.Stop()
    End Sub

    Private Sub ComboBoxSaveIn_LostFocus(sender As Object, e As EventArgs) Handles ComboBoxSaveIn.LostFocus
        If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()
    End Sub

    Private Sub ComboBoxMaterials_GotFocus(sender As Object, e As EventArgs) Handles ComboBoxMaterials.GotFocus
        If Me.AlwaysOnTopTimer IsNot Nothing Then Me.AlwaysOnTopTimer.Stop()
    End Sub

    Private Sub ComboBoxMaterials_LostFocus(sender As Object, e As EventArgs) Handles ComboBoxMaterials.LostFocus
        If Me.AlwaysOnTopTimer IsNot Nothing And Me.AlwaysOnTop Then Me.AlwaysOnTopTimer.Start()
    End Sub

    Private Sub ButtonAlwaysOnTop_Click(sender As Object, e As EventArgs) Handles ButtonAlwaysOnTop.Click
        Me.AlwaysOnTop = Not Me.AlwaysOnTop
    End Sub

    Private Sub ButtonAutoPattern_Click(sender As Object, e As EventArgs) Handles ButtonAutoPattern.Click
        Me.AutoPattern = Not Me.AutoPattern
    End Sub

    Private Sub ButtonFavoritesOnly_Click(sender As Object, e As EventArgs) Handles ButtonFavoritesOnly.Click

        'If ModifierKeys = Keys.Shift Then
        '    Me.UseXmlSchema = Not Me.UseXmlSchema
        'Else
        '    Me.FavoritesOnly = Not Me.FavoritesOnly
        '    ReloadXml()
        'End If

        Me.FavoritesOnly = Not Me.FavoritesOnly
        ReloadXml()

    End Sub

    Private Sub TextBoxSearchTerms_KeyUp(sender As Object, e As KeyEventArgs) Handles TextBoxSearchTerms.KeyUp
        If e.KeyCode = Keys.Enter Then
            ButtonSearchProperties.PerformClick()
        End If
    End Sub
End Class

Public Class Props
    Public Property Items As List(Of Prop)

    Public Sub New()
        Me.Items = New List(Of Prop)
    End Sub

    Public Function GetPropsOfType(Typename As String) As List(Of Prop)
        'Node
        'SEPropertyName             ' The name of a Property in the SE file.  Eg PartNumberProperty Type="SEPropertyName", %{Custom.PartNumber}
        'SEPropertyFormulaString    ' The value, of type String, to use to assign to the named property
        '                             PartNumberFormula Type="SEPropertyFormulaString", NA
        'SEPropertyFormulaBoolean   ' The value, of type Boolean, to use to assign to the named property
        '                             HardwareFormula Type="SEPropertyFormulaBoolean", TRUE
        'SEPropertyFormulaMaterial  ' The Material name.  This also causes other material properties to be updated.
        '                             MaterialFormula Type="SEPropertyFormulaMaterial", STEEL
        'TemplateFormula            ' The name of the template file
        'FilenameFormula            ' The name of the file to create (PROMPT is a special case that gets the name from the user)
        'String
        'Variable                   ' The name of a Variable in the SE file.
        'ParameterString            ' The API parameter to be used.  Any parameters must be handled in the file update code.
        '                             Currently the only valid ParameterString is ThreadDescription
        'LeafNode

        Dim PropList As New List(Of Prop)

        For Each Prop As Prop In Items
            If Prop.Type.ToLower = Typename.ToLower Then PropList.Add(Prop)
        Next

        Return PropList
    End Function

    Public Function GetProp(Name As String) As Prop
        Dim FoundProp As Prop = Nothing
        For Each Item As Prop In Me.Items
            If Item.Name = Name Then
                FoundProp = Item
                Exit For
            End If
        Next
        Return FoundProp
    End Function

    Public Function SubstitutePropFormulas(
        InString As String,
        ActiveMaterial As String,
        ErrorLogger As Logger
        ) As String

        Dim OutString As String = InString

        Dim PropDict As New Dictionary(Of String, String)

        For Each Item As Prop In Items
            If Not Item.Name = "MaterialFormula" Then
                Dim tmpValue = Item.Value
                PropDict($"%{{{Item.Name}}}") = tmpValue  ' "%{Length}": "0.500"
            Else
                PropDict($"%{{{Item.Name}}}") = ActiveMaterial
            End If
        Next

        For Each FormulaID In PropDict.Keys
            OutString = OutString.Replace(FormulaID, PropDict(FormulaID))
        Next

        Dim Matches As MatchCollection
        'Dim MatchString As Match
        Dim Pattern As String

        Pattern = "%{[^}]*}"  ' Any number of substrings that start with "%{" and end with the first encountered "}".
        Matches = Regex.Matches(OutString, Pattern)
        If Not Matches.Count = 0 Then
            If ErrorLogger IsNot Nothing Then ErrorLogger.AddMessage($"Some properties could not be resolved in '{OutString}'")
            Return Nothing
        End If

        Return OutString
    End Function

End Class

Public Class Prop
    Public Property Name As String
    Public Property Type As String
    Public Property Value As String

    Public Sub New(_Name As String, _Type As String, _Value As String)
        Me.Name = _Name
        Me.Type = _Type
        Me.Value = _Value
    End Sub
End Class

