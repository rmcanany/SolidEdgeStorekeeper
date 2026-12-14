Option Strict On

Public Class HCPropertiesCache

    Public Property Items As Dictionary(Of String, FileCache)

    Private Property FMain As Form_Main
    Private Property CachedProperties As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    Private ReadOnly Property PropertiesData As HCPropertiesData
        Get
            Return Me.FMain.PropertiesData
        End Get
    End Property


    Public Sub New(_FMain As Form_Main, ErrorLogger As Logger)
        Me.FMain = _FMain

        Me.Items = New Dictionary(Of String, FileCache)(StringComparer.OrdinalIgnoreCase)
        LoadCache(ErrorLogger)

    End Sub

    Private Sub LoadCache(ErrorLogger As Logger)
        Dim UP As New UtilsPreferences
        Dim Infile As String = UP.GetPropertiesCacheFilename(CheckExisting:=True)

        If Infile = "" Then
            FMain.PropertyCacheOutOfDate = True
        Else
            Dim JSONString As String = Nothing
            Try
                JSONString = IO.File.ReadAllText(Infile)

            Catch ex As Exception
                ErrorLogger.AddMessage($"Unable to open property cache '{IO.Path.GetFileName(Infile)}'.  Exception: '{ex.Message}'")
                Exit Sub
            End Try

            Dim tmpLibraryCache As LibraryCache
            Try
                tmpLibraryCache = Newtonsoft.Json.JsonConvert.DeserializeObject(Of LibraryCache)(JSONString)

                If tmpLibraryCache Is Nothing OrElse Not tmpLibraryCache.Version = LibraryCache.CurrentVersion Then
                    FMain.PropertyCacheOutOfDate = True
                    ErrorLogger.AddMessage($"Cache from an older version.  Run 'Update' on the Property Search options page.")
                    Exit Sub
                End If

                ' Save cached properties
                Me.CachedProperties = tmpLibraryCache.CachedProperties

                Dim Count As Integer = 0
                Dim Total As Integer = tmpLibraryCache.Items.Count

                For Each Filename As String In tmpLibraryCache.Items.Keys
                    If FileInCacheDirectories(Filename) Then
                        Me.Items(Filename) = tmpLibraryCache.Items(Filename)

                        Me.FMain.TextBoxStatus.Text = $"Loading cache {Count}/{Total} {IO.Path.GetFileName(Filename)}"
                        System.Windows.Forms.Application.DoEvents()

                        Count += 1
                    End If
                Next

            Catch ex As Newtonsoft.Json.JsonException
                ' Unreadable, or from an older version
                FMain.PropertyCacheOutOfDate = True
                ErrorLogger.AddMessage("Cache file format not recognized.  Run 'Update' on the Property Search options page.")
                Exit Sub

            Catch ex As Exception
                FMain.PropertyCacheOutOfDate = True
                ErrorLogger.AddMessage($"Cache not loaded.  Run 'Update' on the Property Search options page.  Exception: {ex.Message}")
                Exit Sub
            End Try

        End If

    End Sub

    Public Function Save(ErrorLogger As Logger) As Boolean

        Dim Success As Boolean = True

        Dim UP As New UtilsPreferences
        Dim Outfile As String = UP.GetPropertiesCacheFilename(CheckExisting:=False)

        Dim LibCache As New LibraryCache
        LibCache.Version = LibraryCache.CurrentVersion
        LibCache.Items = Me.Items

        ' Record which properties are in the cache.
        For Each PD As PropertyData In Me.PropertiesData.Items
            Dim KeyPairs As List(Of String) = FileCache.GetPropCacheKeys(PD)
            For Each KeyPair As String In KeyPairs
                LibCache.CachedProperties.Add(KeyPair)
            Next
        Next
        Me.CachedProperties = LibCache.CachedProperties

        Dim JSONString As String = Nothing

        Try
            Dim CreateIndentedJSON As Boolean = False
            If Not CreateIndentedJSON Then
                JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(LibCache)
            Else
                JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(LibCache, Newtonsoft.Json.Formatting.Indented)
            End If

            Dim tmpOutfile As String = $"{Outfile}.tmp"
            Try
                IO.File.WriteAllText(tmpOutfile, JSONString)
                IO.File.Move(tmpOutfile, Outfile, overwrite:=True)
            Catch ex As Exception
                Success = False
                ErrorLogger.AddMessage($"Could not save cache file '{IO.Path.GetFileName(Outfile)}'. Exception: {ex.Message}")
                If IO.File.Exists(tmpOutfile) Then IO.File.Delete(tmpOutfile)
            End Try

        Catch ex As Exception
            Success = False
            ErrorLogger.AddMessage($"Could not convert cache to JSON. Exception: {ex.Message}")
        End Try

        Return Success
    End Function

    Public Function Update(
        Filenames As List(Of String),
        ByRef StopProcess As Boolean,
        FoundFilesComplete As Boolean,
        ErrorLogger As Logger) As Boolean

        Dim Success As Boolean = True

        If Filenames.Count = 0 Then
            Return False
        End If

        ' Check if the cache knows about all current properties.
        For Each PD As PropertyData In Me.PropertiesData.Items
            Dim KeyPairs As List(Of String) = FileCache.GetPropCacheKeys(PD)
            Dim OneMissing As Boolean = False
            For Each KeyPair As String In KeyPairs
                If Not Me.CachedProperties.Contains(KeyPair) Then
                    OneMissing = True
                    Me.Items.Clear()
                    Exit For
                End If
            Next
            If OneMissing Then Exit For
        Next

        For Each Filename As String In Filenames

            System.Windows.Forms.Application.DoEvents()
            If StopProcess Then
                Save(ErrorLogger.AddLogger("Save partial cache"))
                Success = False
                Return Success
            End If

            Dim SSDoc As HCStructuredStorageDoc = Nothing

            Me.FMain.TextBoxStatus.Text = $"Updating cache {IO.Path.GetFileName(Filename)}"
            System.Windows.Forms.Application.DoEvents()

            Dim tmpFileCache As FileCache = GetFileCache(Filename)
            Dim SystemModifiedDate = IO.File.GetLastWriteTimeUtc(Filename)

            If tmpFileCache IsNot Nothing Then
                ' Times in one test had a difference of 0.008s, even though the source was SystemModifiedDate for both
                Dim TimeDiff = (SystemModifiedDate - tmpFileCache.ModifiedDate).TotalSeconds
                TimeDiff = Math.Abs(TimeDiff)
                If TimeDiff < 1 Then
                    Continue For
                End If
            Else
                tmpFileCache = New FileCache(SystemModifiedDate)
            End If

            Try
                SSDoc = New HCStructuredStorageDoc(Filename, _OpenReadWrite:=False)
                SSDoc.ReadProperties(Me.PropertiesData)
                tmpFileCache.PopulateProps(SSDoc, Me.PropertiesData)
            Catch ex As Exception
                If SSDoc IsNot Nothing Then SSDoc.Close()
                ' Not a big enough error to stop cache creation.  Don't set Success = False.
                ErrorLogger.AddMessage($"Warning: Could not process {Filename}.  Exception: {ex.Message}")
                Continue For
            End Try

            ' A new FileCache already has the correct date.  An existing one is already updated.
            ' The following lines don't discriminate, but do no harm.
            tmpFileCache.ModifiedDate = SystemModifiedDate
            Me.Items(Filename) = tmpFileCache

            If SSDoc IsNot Nothing Then SSDoc.Close()

        Next

        If FoundFilesComplete Then
            ' Check for files in the cache that are not in the file list
            Dim FilesToRemove As New List(Of String)

            Dim tmpFilenames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            tmpFilenames.UnionWith(Filenames)

            For Each Filename As String In Me.Items.Keys
                If Not tmpFilenames.Contains(Filename) Then FilesToRemove.Add(Filename)
            Next

            For Each Filename In FilesToRemove
                Me.Items.Remove(Filename)
            Next
        End If

        If Not Save(ErrorLogger.AddLogger("Save cache")) Then Success = False

        Me.FMain.TextBoxStatus.Text = ""
        System.Windows.Forms.Application.DoEvents()

        Return Success
    End Function

    Public Function GetPropValue(Filename As String, PropSetName As String, EnglishName As String) As Object
        Dim Value As Object = Nothing

        Dim FileCache As FileCache = GetFileCache(Filename)
        If FileCache IsNot Nothing Then
            FileCache.PropCaches.TryGetValue($"{PropSetName}.{EnglishName}", Value)
        End If

        Return Value
    End Function

    Private Function GetFileCache(Filename As String) As FileCache
        Dim tmpFileCache As FileCache = Nothing

        Me.Items.TryGetValue(Filename, tmpFileCache)

        Return tmpFileCache
    End Function

    Private Function FileInCacheDirectories(Filename As String) As Boolean
        Dim IsIn As Boolean = False

        For Each Dirname In FMain.PropertyCacheDirectories
            If Not Dirname.EndsWith("\") Then Dirname = $"{Dirname}\"

            If Filename.StartsWith(Dirname, StringComparison.OrdinalIgnoreCase) Then
                IsIn = True
                Exit For
            End If
        Next

        Return IsIn
    End Function

End Class

Public Class LibraryCache

    Public Property Version As Integer = 0
    Public Property Items As New Dictionary(Of String, FileCache)(StringComparer.OrdinalIgnoreCase)
    Public Property CachedProperties As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    Public Const CurrentVersion As Integer = 5

    Public Sub New()
    End Sub
End Class

Public Class FileCache

    Public Property ModifiedDate As DateTime
    'Public Property PropCaches As New Dictionary(Of String, PropCache)(StringComparer.OrdinalIgnoreCase)
    Public Property PropCaches As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)

    Public Sub New()
    End Sub

    Public Sub New(_ModifiedDate As DateTime)
        Me.ModifiedDate = _ModifiedDate
    End Sub

    Public Sub PopulateProps(SSDoc As HCStructuredStorageDoc, PropertiesData As HCPropertiesData)
        Me.PropCaches.Clear()

        For Each tmpPropertyData As PropertyData In PropertiesData.Items

            Dim KeyList As List(Of String) = GetPropCacheKeys(tmpPropertyData)

            For Each KeyPair As String In KeyList
                Dim SplitList = KeyPair.Split("."c, count:=2)

                Dim Propset = SplitList(0)
                Dim Propname = SplitList(1)
                Dim Value = SSDoc.GetPropValue(Propset, Propname)

                If Value Is Nothing Then Continue For
                If TypeOf Value Is String AndAlso CStr(Value).Trim = "" Then Continue For

                Me.PropCaches(KeyPair) = Value
            Next
        Next

    End Sub

    Shared Function GetPropCacheKeys(PD As PropertyData) As List(Of String)
        Dim KeyList As New List(Of String)

        Dim SystemConstant = PropertyData.PropertySetNameConstants.System
        Dim CustomConstant = PropertyData.PropertySetNameConstants.Custom

        If PD.PropertySetName = SystemConstant OrElse PD.PropertySetName = CustomConstant Then
            Dim PropertySetName = PD.PropertySetName.ToString
            Dim EnglishName As String = PD.EnglishName
            KeyList.Add($"{PropertySetName}.{EnglishName}")
            If PD.IsDuplicate Then
                Dim Name = PD.Name
                KeyList.Add($"Custom.{Name}")
            End If
        End If

        Return KeyList
    End Function

End Class
