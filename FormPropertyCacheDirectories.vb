Option Strict On

Public Class FormPropertyCacheDirectories

    Private _PropertyCacheDirectories As List(Of String)
    Public Property PropertyCacheDirectories As List(Of String)
        Get
            Return _PropertyCacheDirectories
        End Get
        Set(value As List(Of String))
            _PropertyCacheDirectories = value.Distinct(StringComparer.OrdinalIgnoreCase).ToList
            If Me.DataGridViewDirectories IsNot Nothing Then
                Dim Rows = DataGridViewDirectories.Rows
                Rows.Clear()

                For Each DirName As String In PropertyCacheDirectories
                    Dim Idx As Integer = Rows.Add(DirName)
                Next

                DataGridViewDirectories.ClearSelection()
            End If
        End Set
    End Property

    Private Property LibraryDirectory As String

    Public Sub New(_PropertyCacheDirectories As List(Of String), _LibraryDirectory As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        Dim tmpList As New List(Of String)
        For Each Dir As String In _PropertyCacheDirectories
            tmpList.Add(Dir)
        Next

        Me.PropertyCacheDirectories = tmpList

        Me.LibraryDirectory = _LibraryDirectory

    End Sub


    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click
        Dim UC As New UtilsCommon

        Me.PropertyCacheDirectories = UC.RemoveNestedFolders(Me.PropertyCacheDirectories)

        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub ButtonAdd_Click(sender As Object, e As EventArgs) Handles ButtonAdd.Click

        Dim tmpFolderDialog As New Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
        tmpFolderDialog.IsFolderPicker = True
        tmpFolderDialog.Multiselect = True

        Dim UP As New UtilsPreferences
        tmpFolderDialog.InitialDirectory = UP.GetPreferredDirFromDir(Me.LibraryDirectory, "StorekeeperLibrary")

        If tmpFolderDialog.ShowDialog() = DialogResult.OK Then
            Dim tmpList As New List(Of String)
            For Each tmpFolder As String In Me.PropertyCacheDirectories
                tmpList.Add(tmpFolder)
            Next
            For Each tmpFolder As String In tmpFolderDialog.FileNames
                tmpList.Add(tmpFolder)
            Next
            Me.PropertyCacheDirectories = tmpList
        End If

    End Sub

    Private Sub DataGridViewDirectories_UserDeletedRow(sender As Object, e As DataGridViewRowEventArgs) Handles DataGridViewDirectories.UserDeletedRow
        Me.PropertyCacheDirectories.Clear()

        For Each Row As DataGridViewRow In DataGridViewDirectories.Rows
            Dim Content As Object = Row.Cells("ColumnDirectory").Value
            If Content IsNot Nothing Then Me.PropertyCacheDirectories.Add(Content.ToString)
        Next

    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub ButtonDeleteAll_Click(sender As Object, e As EventArgs) Handles ButtonDeleteAll.Click
        DataGridViewDirectories.Rows.Clear()
        Me.PropertyCacheDirectories.Clear()
    End Sub

    Private Sub DataGridViewDirectories_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridViewDirectories.CellPainting
        If Not e.RowIndex < 0 Then
            e.Handled = True
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All And Not DataGridViewPaintParts.ContentForeground)

            Dim Flags = TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.VerticalCenter

            Dim IsSelected = (e.State And DataGridViewElementStates.Selected) <> 0
            Dim TextColor = If(IsSelected, e.CellStyle.SelectionForeColor, e.CellStyle.ForeColor)

            Dim MaxWidth = e.CellBounds.Width - 4
            Dim DisplayText = UtilsCommon.TruncateDirectoryName(CStr(e.Value), e.CellStyle.Font, MaxWidth)

            TextRenderer.DrawText(e.Graphics, DisplayText, e.CellStyle.Font, e.CellBounds, TextColor, Flags)
        End If
    End Sub

    Private Sub FormPropertyCacheDirectories_Load(sender As Object, e As EventArgs) Handles Me.Load
        DataGridViewDirectories.ClearSelection()

    End Sub
End Class