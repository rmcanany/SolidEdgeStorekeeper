Option Strict On

Public Class UtilsDocumentation

    Public Function GenerateVersionURL(Tag As String) As String
        ' Modified copy of Housekeeper's tag generator
        ' Always points to the current readme

        Dim VersionURL As String = ""
        Dim BaseURL As String = "https://github.com/rmcanany/SolidEdgeStorekeeper"
        VersionURL = $"{BaseURL}#{Tag.Replace("#", "")}"

        Return VersionURL

    End Function
End Class
