<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPropertyCacheDirectories
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        ButtonCancel = New Button()
        ButtonOK = New Button()
        ButtonDeleteAll = New Button()
        ButtonAdd = New Button()
        DataGridViewDirectories = New DataGridView()
        ColumnDirectory = New DataGridViewTextBoxColumn()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        CType(DataGridViewDirectories, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 1)
        TableLayoutPanel1.Controls.Add(DataGridViewDirectories, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 40F))
        TableLayoutPanel1.Size = New Size(474, 250)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 5
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel2.Controls.Add(ButtonCancel, 4, 0)
        TableLayoutPanel2.Controls.Add(ButtonOK, 3, 0)
        TableLayoutPanel2.Controls.Add(ButtonDeleteAll, 2, 0)
        TableLayoutPanel2.Controls.Add(ButtonAdd, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 213)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(468, 34)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' ButtonCancel
        ' 
        ButtonCancel.Location = New Point(390, 3)
        ButtonCancel.Name = "ButtonCancel"
        ButtonCancel.Size = New Size(75, 25)
        ButtonCancel.TabIndex = 0
        ButtonCancel.Text = "Cancel"
        ButtonCancel.UseVisualStyleBackColor = True
        ' 
        ' ButtonOK
        ' 
        ButtonOK.Location = New Point(309, 3)
        ButtonOK.Name = "ButtonOK"
        ButtonOK.Size = New Size(75, 25)
        ButtonOK.TabIndex = 1
        ButtonOK.Text = "OK"
        ButtonOK.UseVisualStyleBackColor = True
        ' 
        ' ButtonDeleteAll
        ' 
        ButtonDeleteAll.Location = New Point(228, 3)
        ButtonDeleteAll.Name = "ButtonDeleteAll"
        ButtonDeleteAll.Size = New Size(75, 25)
        ButtonDeleteAll.TabIndex = 2
        ButtonDeleteAll.Text = "Delete All"
        ButtonDeleteAll.UseVisualStyleBackColor = True
        ' 
        ' ButtonAdd
        ' 
        ButtonAdd.Location = New Point(147, 3)
        ButtonAdd.Name = "ButtonAdd"
        ButtonAdd.Size = New Size(75, 25)
        ButtonAdd.TabIndex = 3
        ButtonAdd.Text = "Add"
        ButtonAdd.UseVisualStyleBackColor = True
        ' 
        ' DataGridViewDirectories
        ' 
        DataGridViewDirectories.AllowUserToAddRows = False
        DataGridViewDirectories.AllowUserToResizeRows = False
        DataGridViewDirectories.BackgroundColor = Color.White
        DataGridViewDirectories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewDirectories.Columns.AddRange(New DataGridViewColumn() {ColumnDirectory})
        DataGridViewDirectories.Dock = DockStyle.Fill
        DataGridViewDirectories.Location = New Point(3, 3)
        DataGridViewDirectories.Name = "DataGridViewDirectories"
        DataGridViewDirectories.RowHeadersWidth = 30
        DataGridViewDirectories.Size = New Size(468, 204)
        DataGridViewDirectories.TabIndex = 1
        ' 
        ' ColumnDirectory
        ' 
        ColumnDirectory.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        ColumnDirectory.HeaderText = "Directories to search"
        ColumnDirectory.Name = "ColumnDirectory"
        ' 
        ' FormPropertyCacheDirectories
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(474, 250)
        Controls.Add(TableLayoutPanel1)
        Name = "FormPropertyCacheDirectories"
        StartPosition = FormStartPosition.CenterParent
        Text = "Property cache directories"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        CType(DataGridViewDirectories, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents ButtonCancel As Button
    Friend WithEvents ButtonOK As Button
    Friend WithEvents ButtonDeleteAll As Button
    Friend WithEvents ButtonAdd As Button
    Friend WithEvents DataGridViewDirectories As DataGridView
    Friend WithEvents ColumnDirectory As DataGridViewTextBoxColumn
End Class
