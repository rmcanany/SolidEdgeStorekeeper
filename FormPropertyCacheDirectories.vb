Option Strict On

Public Class FormPropertyCacheDirectories

    Private _PropertyCacheDirectories As List(Of String)
    Public Property PropertyCacheDirectories As List(Of String)
        Get
            Return _PropertyCacheDirectories
        End Get
        Set(value As List(Of String))
            _PropertyCacheDirectories = value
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

    Private Property FMain As Form_Main

    Public Sub New(_FMain As Form_Main)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        FMain = _FMain

        If FMain.PropertyCacheDirectories Is Nothing Then
            FMain.PropertyCacheDirectories = New List(Of String)
        End If
        Me.PropertyCacheDirectories = FMain.PropertyCacheDirectories.Distinct(StringComparer.OrdinalIgnoreCase).ToList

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
        tmpFolderDialog.InitialDirectory = FMain.LibraryDirectory

        If tmpFolderDialog.ShowDialog() = DialogResult.OK Then
            For Each tmpFolder As String In tmpFolderDialog.FileNames
                Me.PropertyCacheDirectories.Add(tmpFolder)
            Next
        End If

        Me.PropertyCacheDirectories = Me.PropertyCacheDirectories.Distinct(StringComparer.OrdinalIgnoreCase).ToList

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
            TextRenderer.DrawText(e.Graphics, CStr(e.Value), e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, e.CellStyle.BackColor, TextFormatFlags.PathEllipsis)
        End If
    End Sub

    Private Sub FormPropertyCacheDirectories_Load(sender As Object, e As EventArgs) Handles Me.Load
        DataGridViewDirectories.ClearSelection()

    End Sub
End Class