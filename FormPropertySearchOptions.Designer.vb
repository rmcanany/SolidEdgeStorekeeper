<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPropertySearchOptions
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormPropertySearchOptions))
        TableLayoutPanel1 = New TableLayoutPanel()
        ButtonSheetmetalTemplate = New Button()
        ButtonPartTemplate = New Button()
        ButtonAssemblyTemplate = New Button()
        Label1 = New Label()
        DataGridView1 = New DataGridView()
        SystemOrCustom = New DataGridViewTextBoxColumn()
        PropertyName = New DataGridViewTextBoxColumn()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        ButtonAddProperty = New ToolStripMenuItem()
        Label2 = New Label()
        LabelAssemblyTemplate = New Label()
        LabelPartTemplate = New Label()
        LabelSheetmetalTemplate = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        ButtonCancel = New Button()
        ButtonOK = New Button()
        ButtonHelp = New Button()
        ButtonUpdateCache = New Button()
        LabelUpdateCache = New Label()
        ButtonSelectDirectories = New Button()
        Label4 = New Label()
        Label3 = New Label()
        ButtonPopulateProperties = New Button()
        ButtonCustomizeProperties = New Button()
        Label5 = New Label()
        Label6 = New Label()
        ToolTip1 = New ToolTip(components)
        TableLayoutPanel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        ContextMenuStrip1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(ButtonSheetmetalTemplate, 0, 5)
        TableLayoutPanel1.Controls.Add(ButtonPartTemplate, 0, 4)
        TableLayoutPanel1.Controls.Add(ButtonAssemblyTemplate, 0, 3)
        TableLayoutPanel1.Controls.Add(Label1, 0, 2)
        TableLayoutPanel1.Controls.Add(DataGridView1, 0, 1)
        TableLayoutPanel1.Controls.Add(Label2, 0, 0)
        TableLayoutPanel1.Controls.Add(LabelAssemblyTemplate, 1, 3)
        TableLayoutPanel1.Controls.Add(LabelPartTemplate, 1, 4)
        TableLayoutPanel1.Controls.Add(LabelSheetmetalTemplate, 1, 5)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 11)
        TableLayoutPanel1.Controls.Add(ButtonUpdateCache, 0, 10)
        TableLayoutPanel1.Controls.Add(LabelUpdateCache, 1, 10)
        TableLayoutPanel1.Controls.Add(ButtonSelectDirectories, 0, 9)
        TableLayoutPanel1.Controls.Add(Label4, 1, 9)
        TableLayoutPanel1.Controls.Add(Label3, 0, 8)
        TableLayoutPanel1.Controls.Add(ButtonPopulateProperties, 0, 6)
        TableLayoutPanel1.Controls.Add(ButtonCustomizeProperties, 0, 7)
        TableLayoutPanel1.Controls.Add(Label5, 1, 6)
        TableLayoutPanel1.Controls.Add(Label6, 1, 7)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 12
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 30F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 40F))
        TableLayoutPanel1.Size = New Size(427, 473)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' ButtonSheetmetalTemplate
        ' 
        ButtonSheetmetalTemplate.Anchor = AnchorStyles.Left
        ButtonSheetmetalTemplate.Location = New Point(3, 266)
        ButtonSheetmetalTemplate.Name = "ButtonSheetmetalTemplate"
        ButtonSheetmetalTemplate.Size = New Size(75, 23)
        ButtonSheetmetalTemplate.TabIndex = 3
        ButtonSheetmetalTemplate.Text = "Sheetmetal"
        ButtonSheetmetalTemplate.UseVisualStyleBackColor = True
        ' 
        ' ButtonPartTemplate
        ' 
        ButtonPartTemplate.Anchor = AnchorStyles.Left
        ButtonPartTemplate.Location = New Point(3, 236)
        ButtonPartTemplate.Name = "ButtonPartTemplate"
        ButtonPartTemplate.Size = New Size(75, 23)
        ButtonPartTemplate.TabIndex = 2
        ButtonPartTemplate.Text = "Part"
        ButtonPartTemplate.UseVisualStyleBackColor = True
        ' 
        ' ButtonAssemblyTemplate
        ' 
        ButtonAssemblyTemplate.Anchor = AnchorStyles.Left
        ButtonAssemblyTemplate.Location = New Point(3, 206)
        ButtonAssemblyTemplate.Name = "ButtonAssemblyTemplate"
        ButtonAssemblyTemplate.Size = New Size(75, 23)
        ButtonAssemblyTemplate.TabIndex = 1
        ButtonAssemblyTemplate.Text = "Assembly"
        ButtonAssemblyTemplate.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        TableLayoutPanel1.SetColumnSpan(Label1, 2)
        Label1.Location = New Point(3, 185)
        Label1.Name = "Label1"
        Label1.Size = New Size(315, 15)
        Label1.TabIndex = 0
        Label1.Text = "Solid Edge Template Files (used to populate file properties)"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {SystemOrCustom, PropertyName})
        TableLayoutPanel1.SetColumnSpan(DataGridView1, 2)
        DataGridView1.ContextMenuStrip = ContextMenuStrip1
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(3, 33)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 30
        DataGridView1.Size = New Size(421, 147)
        DataGridView1.TabIndex = 8
        ' 
        ' SystemOrCustom
        ' 
        SystemOrCustom.HeaderText = "System/Custom"
        SystemOrCustom.Name = "SystemOrCustom"
        ' 
        ' PropertyName
        ' 
        PropertyName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        PropertyName.HeaderText = "Property Name"
        PropertyName.Name = "PropertyName"
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {ButtonAddProperty})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(145, 26)
        ' 
        ' ButtonAddProperty
        ' 
        ButtonAddProperty.Name = "ButtonAddProperty"
        ButtonAddProperty.Size = New Size(144, 22)
        ButtonAddProperty.Text = "Add property"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        TableLayoutPanel1.SetColumnSpan(Label2, 2)
        Label2.Location = New Point(3, 7)
        Label2.Name = "Label2"
        Label2.Size = New Size(111, 15)
        Label2.TabIndex = 9
        Label2.Text = "Properties to search"
        ' 
        ' LabelAssemblyTemplate
        ' 
        LabelAssemblyTemplate.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        LabelAssemblyTemplate.Location = New Point(84, 210)
        LabelAssemblyTemplate.Name = "LabelAssemblyTemplate"
        LabelAssemblyTemplate.Size = New Size(340, 15)
        LabelAssemblyTemplate.TabIndex = 11
        LabelAssemblyTemplate.Text = "Select assembly template"
        LabelAssemblyTemplate.UseMnemonic = False
        ' 
        ' LabelPartTemplate
        ' 
        LabelPartTemplate.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        LabelPartTemplate.Location = New Point(84, 240)
        LabelPartTemplate.Name = "LabelPartTemplate"
        LabelPartTemplate.Size = New Size(340, 15)
        LabelPartTemplate.TabIndex = 12
        LabelPartTemplate.Text = "Select part template"
        LabelPartTemplate.UseMnemonic = False
        ' 
        ' LabelSheetmetalTemplate
        ' 
        LabelSheetmetalTemplate.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        LabelSheetmetalTemplate.Location = New Point(84, 270)
        LabelSheetmetalTemplate.Name = "LabelSheetmetalTemplate"
        LabelSheetmetalTemplate.Size = New Size(340, 15)
        LabelSheetmetalTemplate.TabIndex = 13
        LabelSheetmetalTemplate.Text = "Select sheetmetal template"
        LabelSheetmetalTemplate.UseMnemonic = False
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle())
        TableLayoutPanel2.Controls.Add(ButtonCancel, 1, 0)
        TableLayoutPanel2.Controls.Add(ButtonOK, 0, 0)
        TableLayoutPanel2.Controls.Add(ButtonHelp, 2, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(84, 436)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(340, 34)
        TableLayoutPanel2.TabIndex = 7
        ' 
        ' ButtonCancel
        ' 
        ButtonCancel.Anchor = AnchorStyles.Bottom
        ButtonCancel.Location = New Point(181, 8)
        ButtonCancel.Name = "ButtonCancel"
        ButtonCancel.Size = New Size(75, 23)
        ButtonCancel.TabIndex = 0
        ButtonCancel.Text = "Cancel"
        ButtonCancel.UseVisualStyleBackColor = True
        ' 
        ' ButtonOK
        ' 
        ButtonOK.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonOK.Location = New Point(100, 8)
        ButtonOK.Name = "ButtonOK"
        ButtonOK.Size = New Size(75, 23)
        ButtonOK.TabIndex = 1
        ButtonOK.Text = "OK"
        ButtonOK.UseVisualStyleBackColor = True
        ' 
        ' ButtonHelp
        ' 
        ButtonHelp.Anchor = AnchorStyles.Bottom
        ButtonHelp.Location = New Point(262, 8)
        ButtonHelp.Name = "ButtonHelp"
        ButtonHelp.Size = New Size(75, 23)
        ButtonHelp.TabIndex = 2
        ButtonHelp.Text = "Help"
        ButtonHelp.UseVisualStyleBackColor = True
        ' 
        ' ButtonUpdateCache
        ' 
        ButtonUpdateCache.Anchor = AnchorStyles.Left
        ButtonUpdateCache.Location = New Point(3, 406)
        ButtonUpdateCache.Name = "ButtonUpdateCache"
        ButtonUpdateCache.Size = New Size(75, 23)
        ButtonUpdateCache.TabIndex = 15
        ButtonUpdateCache.Text = "Update"
        ToolTip1.SetToolTip(ButtonUpdateCache, "Updates the cache, saves the property list, templates, and directories.  Cancel won't undo them.")
        ButtonUpdateCache.UseVisualStyleBackColor = True
        ' 
        ' LabelUpdateCache
        ' 
        LabelUpdateCache.Anchor = AnchorStyles.Left
        LabelUpdateCache.AutoSize = True
        LabelUpdateCache.Location = New Point(84, 410)
        LabelUpdateCache.Name = "LabelUpdateCache"
        LabelUpdateCache.Size = New Size(152, 15)
        LabelUpdateCache.TabIndex = 16
        LabelUpdateCache.Text = "Update cache.  Last update:"
        ' 
        ' ButtonSelectDirectories
        ' 
        ButtonSelectDirectories.Location = New Point(3, 376)
        ButtonSelectDirectories.Name = "ButtonSelectDirectories"
        ButtonSelectDirectories.Size = New Size(75, 23)
        ButtonSelectDirectories.TabIndex = 17
        ButtonSelectDirectories.Text = "Directories"
        ButtonSelectDirectories.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Left
        Label4.AutoSize = True
        Label4.Location = New Point(84, 380)
        Label4.Name = "Label4"
        Label4.Size = New Size(144, 15)
        Label4.TabIndex = 19
        Label4.Text = "Select directories to cache"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Left
        Label3.AutoSize = True
        TableLayoutPanel1.SetColumnSpan(Label3, 2)
        Label3.Location = New Point(3, 355)
        Label3.Name = "Label3"
        Label3.Size = New Size(88, 15)
        Label3.TabIndex = 14
        Label3.Text = "Property Cache"
        ' 
        ' ButtonPopulateProperties
        ' 
        ButtonPopulateProperties.Location = New Point(3, 296)
        ButtonPopulateProperties.Name = "ButtonPopulateProperties"
        ButtonPopulateProperties.Size = New Size(75, 23)
        ButtonPopulateProperties.TabIndex = 20
        ButtonPopulateProperties.Text = "Populate"
        ButtonPopulateProperties.UseVisualStyleBackColor = True
        ' 
        ' ButtonCustomizeProperties
        ' 
        ButtonCustomizeProperties.Location = New Point(3, 326)
        ButtonCustomizeProperties.Name = "ButtonCustomizeProperties"
        ButtonCustomizeProperties.Size = New Size(75, 23)
        ButtonCustomizeProperties.TabIndex = 21
        ButtonCustomizeProperties.Text = "Customize"
        ButtonCustomizeProperties.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Left
        Label5.AutoSize = True
        Label5.Location = New Point(84, 300)
        Label5.Name = "Label5"
        Label5.Size = New Size(194, 15)
        Label5.TabIndex = 22
        Label5.Text = "Populate properties from templates"
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Left
        Label6.AutoSize = True
        Label6.Location = New Point(84, 330)
        Label6.Name = "Label6"
        Label6.Size = New Size(129, 15)
        Label6.TabIndex = 23
        Label6.Text = "Customize property list"
        ' 
        ' FormPropertySearchOptions
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(427, 473)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormPropertySearchOptions"
        StartPosition = FormStartPosition.CenterParent
        Text = "Property Search Options"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ContextMenuStrip1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents ButtonAssemblyTemplate As Button
    Friend WithEvents ButtonPartTemplate As Button
    Friend WithEvents ButtonSheetmetalTemplate As Button
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents ButtonCancel As Button
    Friend WithEvents ButtonOK As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents SystemOrCustom As DataGridViewTextBoxColumn
    Friend WithEvents PropertyName As DataGridViewTextBoxColumn
    Friend WithEvents ButtonHelp As Button
    Friend WithEvents LabelAssemblyTemplate As Label
    Friend WithEvents LabelPartTemplate As Label
    Friend WithEvents LabelSheetmetalTemplate As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ButtonUpdateCache As Button
    Friend WithEvents LabelUpdateCache As Label
    Friend WithEvents ButtonSelectDirectories As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents ButtonPopulateProperties As Button
    Friend WithEvents ButtonCustomizeProperties As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ButtonAddProperty As ToolStripMenuItem
    Friend WithEvents ToolTip1 As ToolTip
End Class
