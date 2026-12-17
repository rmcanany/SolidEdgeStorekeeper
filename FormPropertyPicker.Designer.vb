<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPropertyPicker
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormPropertyPicker))
        ToolStrip1 = New ToolStrip()
        ButtonPropOnly = New ToolStripButton()
        ButtonPropAndIndex = New ToolStripButton()
        ToolStripSeparator1 = New ToolStripSeparator()
        ButtonShowAll = New ToolStripButton()
        ButtonAddProp = New ToolStripButton()
        ComboBoxPropSetNamePair = New ComboBox()
        ButtonOK = New Button()
        ButtonCancel = New Button()
        ButtonHelp = New Button()
        ToolStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Items.AddRange(New ToolStripItem() {ButtonPropOnly, ButtonPropAndIndex, ToolStripSeparator1, ButtonShowAll, ButtonAddProp})
        ToolStrip1.Location = New Point(0, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.RenderMode = ToolStripRenderMode.Professional
        ToolStrip1.Size = New Size(333, 25)
        ToolStrip1.TabIndex = 0
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' ButtonPropOnly
        ' 
        ButtonPropOnly.Checked = True
        ButtonPropOnly.CheckOnClick = True
        ButtonPropOnly.CheckState = CheckState.Checked
        ButtonPropOnly.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ButtonPropOnly.Image = My.Resources.Resources.Checked
        ButtonPropOnly.ImageAlign = ContentAlignment.MiddleLeft
        ButtonPropOnly.ImageTransparentColor = Color.Magenta
        ButtonPropOnly.Name = "ButtonPropOnly"
        ButtonPropOnly.Size = New Size(57, 22)
        ButtonPropOnly.Text = "%{~}"
        ButtonPropOnly.TextAlign = ContentAlignment.MiddleRight
        ButtonPropOnly.ToolTipText = "Property only"
        ' 
        ' ButtonPropAndIndex
        ' 
        ButtonPropAndIndex.CheckOnClick = True
        ButtonPropAndIndex.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ButtonPropAndIndex.Image = My.Resources.Resources.Unchecked
        ButtonPropAndIndex.ImageTransparentColor = Color.Magenta
        ButtonPropAndIndex.Name = "ButtonPropAndIndex"
        ButtonPropAndIndex.Size = New Size(79, 22)
        ButtonPropAndIndex.Text = "%{~|R1}"
        ' 
        ' ToolStripSeparator1
        ' 
        ToolStripSeparator1.Name = "ToolStripSeparator1"
        ToolStripSeparator1.Size = New Size(6, 25)
        ' 
        ' ButtonShowAll
        ' 
        ButtonShowAll.CheckOnClick = True
        ButtonShowAll.Image = My.Resources.Resources.Unchecked
        ButtonShowAll.ImageTransparentColor = Color.Magenta
        ButtonShowAll.Name = "ButtonShowAll"
        ButtonShowAll.Size = New Size(106, 22)
        ButtonShowAll.Text = "Show All Props"
        ' 
        ' ButtonAddProp
        ' 
        ButtonAddProp.DisplayStyle = ToolStripItemDisplayStyle.Text
        ButtonAddProp.Image = CType(resources.GetObject("ButtonAddProp.Image"), Image)
        ButtonAddProp.ImageTransparentColor = Color.Magenta
        ButtonAddProp.Name = "ButtonAddProp"
        ButtonAddProp.Size = New Size(61, 22)
        ButtonAddProp.Text = "Add Prop"
        ' 
        ' ComboBoxPropSetNamePair
        ' 
        ComboBoxPropSetNamePair.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ComboBoxPropSetNamePair.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxPropSetNamePair.FormattingEnabled = True
        ComboBoxPropSetNamePair.Location = New Point(12, 35)
        ComboBoxPropSetNamePair.Name = "ComboBoxPropSetNamePair"
        ComboBoxPropSetNamePair.Size = New Size(309, 23)
        ComboBoxPropSetNamePair.TabIndex = 1
        ' 
        ' ButtonOK
        ' 
        ButtonOK.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonOK.Location = New Point(56, 69)
        ButtonOK.Name = "ButtonOK"
        ButtonOK.Size = New Size(85, 23)
        ButtonOK.TabIndex = 2
        ButtonOK.Text = "OK"
        ButtonOK.UseVisualStyleBackColor = True
        ' 
        ' ButtonCancel
        ' 
        ButtonCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonCancel.Location = New Point(146, 69)
        ButtonCancel.Name = "ButtonCancel"
        ButtonCancel.Size = New Size(85, 23)
        ButtonCancel.TabIndex = 3
        ButtonCancel.Text = "Cancel"
        ButtonCancel.UseVisualStyleBackColor = True
        ' 
        ' ButtonHelp
        ' 
        ButtonHelp.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonHelp.Location = New Point(236, 69)
        ButtonHelp.Name = "ButtonHelp"
        ButtonHelp.Size = New Size(85, 23)
        ButtonHelp.TabIndex = 5
        ButtonHelp.Text = "Help"
        ButtonHelp.UseVisualStyleBackColor = True
        ' 
        ' FormPropertyPicker
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(333, 101)
        Controls.Add(ButtonHelp)
        Controls.Add(ButtonCancel)
        Controls.Add(ButtonOK)
        Controls.Add(ComboBoxPropSetNamePair)
        Controls.Add(ToolStrip1)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(4)
        Name = "FormPropertyPicker"
        StartPosition = FormStartPosition.CenterParent
        Text = "Property Selector"
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ButtonPropOnly As ToolStripButton
    Friend WithEvents ButtonPropAndIndex As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ButtonShowAll As ToolStripButton
    Friend WithEvents ComboBoxPropSetNamePair As ComboBox
    Friend WithEvents ButtonOK As Button
    Friend WithEvents ButtonCancel As Button
    Friend WithEvents ButtonAddProp As ToolStripButton
    Friend WithEvents ButtonHelp As Button
End Class
