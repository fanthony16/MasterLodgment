<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnrollmentNoImage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
Me.Panel1 = New System.Windows.Forms.Panel
Me.btnDate = New System.Windows.Forms.GroupBox
Me.btnTagAll = New System.Windows.Forms.Button
Me.btnUnTagAll = New System.Windows.Forms.Button
Me.btnSave = New System.Windows.Forms.Button
Me.btnSaved = New System.Windows.Forms.Button
Me.btnReset = New System.Windows.Forms.Button
Me.Label65 = New System.Windows.Forms.Label
Me.Label64 = New System.Windows.Forms.Label
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.Label63 = New System.Windows.Forms.Label
Me.cbErrors = New System.Windows.Forms.ComboBox
Me.btnFind = New System.Windows.Forms.Button
Me.Label62 = New System.Windows.Forms.Label
Me.txtformRef = New System.Windows.Forms.TextBox
Me.btnUpdate = New System.Windows.Forms.Button
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.gridEmployee = New System.Windows.Forms.DataGridView
Me.Panel1.SuspendLayout()
Me.btnDate.SuspendLayout()
Me.Panel2.SuspendLayout()
CType(Me.gridEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'Panel1
'
Me.Panel1.Controls.Add(Me.btnDate)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel1.Location = New System.Drawing.Point(0, 0)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(1220, 46)
Me.Panel1.TabIndex = 3
'
'btnDate
'
Me.btnDate.Controls.Add(Me.btnTagAll)
Me.btnDate.Controls.Add(Me.btnUnTagAll)
Me.btnDate.Controls.Add(Me.btnSave)
Me.btnDate.Controls.Add(Me.btnSaved)
Me.btnDate.Controls.Add(Me.btnReset)
Me.btnDate.Controls.Add(Me.Label65)
Me.btnDate.Controls.Add(Me.Label64)
Me.btnDate.Controls.Add(Me.txtEndDate)
Me.btnDate.Controls.Add(Me.txtStartDate)
Me.btnDate.Controls.Add(Me.Label63)
Me.btnDate.Controls.Add(Me.cbErrors)
Me.btnDate.Controls.Add(Me.btnFind)
Me.btnDate.Controls.Add(Me.Label62)
Me.btnDate.Controls.Add(Me.txtformRef)
Me.btnDate.Controls.Add(Me.btnUpdate)
Me.btnDate.Dock = System.Windows.Forms.DockStyle.Fill
Me.btnDate.Location = New System.Drawing.Point(0, 0)
Me.btnDate.Name = "btnDate"
Me.btnDate.Size = New System.Drawing.Size(1220, 46)
Me.btnDate.TabIndex = 3
Me.btnDate.TabStop = False
'
'btnTagAll
'
Me.btnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnTagAll.Location = New System.Drawing.Point(127, 15)
Me.btnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnTagAll.Name = "btnTagAll"
Me.btnTagAll.Size = New System.Drawing.Size(20, 20)
Me.btnTagAll.TabIndex = 199
Me.btnTagAll.UseVisualStyleBackColor = False
'
'btnUnTagAll
'
Me.btnUnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnUnTagAll.Location = New System.Drawing.Point(161, 15)
Me.btnUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUnTagAll.Name = "btnUnTagAll"
Me.btnUnTagAll.Size = New System.Drawing.Size(20, 20)
Me.btnUnTagAll.TabIndex = 198
Me.btnUnTagAll.UseVisualStyleBackColor = False
'
'btnSave
'
Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnSave.Location = New System.Drawing.Point(87, 12)
Me.btnSave.Name = "btnSave"
Me.btnSave.Size = New System.Drawing.Size(26, 23)
Me.btnSave.TabIndex = 197
Me.btnSave.UseVisualStyleBackColor = True
'
'btnSaved
'
Me.btnSaved.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnSaved.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSaved.Location = New System.Drawing.Point(506, 12)
Me.btnSaved.Name = "btnSaved"
Me.btnSaved.Size = New System.Drawing.Size(24, 20)
Me.btnSaved.TabIndex = 196
Me.btnSaved.Text = "---"
Me.btnSaved.UseVisualStyleBackColor = True
'
'btnReset
'
Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnReset.Image = Global.MasterLodgment.My.Resources.Resources.reset
Me.btnReset.Location = New System.Drawing.Point(47, 12)
Me.btnReset.Name = "btnReset"
Me.btnReset.Size = New System.Drawing.Size(26, 23)
Me.btnReset.TabIndex = 194
Me.btnReset.UseVisualStyleBackColor = True
'
'Label65
'
Me.Label65.AutoSize = True
Me.Label65.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label65.Location = New System.Drawing.Point(371, 13)
Me.Label65.Name = "Label65"
Me.Label65.Size = New System.Drawing.Size(55, 16)
Me.Label65.TabIndex = 192
Me.Label65.Text = "End Date"
'
'Label64
'
Me.Label64.AutoSize = True
Me.Label64.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label64.Location = New System.Drawing.Point(217, 15)
Me.Label64.Name = "Label64"
Me.Label64.Size = New System.Drawing.Size(60, 16)
Me.Label64.TabIndex = 191
Me.Label64.Text = "Start Date"
'
'txtEndDate
'
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(428, 12)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(80, 20)
Me.txtEndDate.TabIndex = 190
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(278, 12)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(80, 20)
Me.txtStartDate.TabIndex = 189
'
'Label63
'
Me.Label63.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label63.AutoSize = True
Me.Label63.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label63.Location = New System.Drawing.Point(701, 12)
Me.Label63.Name = "Label63"
Me.Label63.Size = New System.Drawing.Size(47, 16)
Me.Label63.TabIndex = 188
Me.Label63.Text = "Sort By"
'
'cbErrors
'
Me.cbErrors.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.cbErrors.BackColor = System.Drawing.SystemColors.Window
Me.cbErrors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.cbErrors.FormattingEnabled = True
Me.cbErrors.Location = New System.Drawing.Point(748, 10)
Me.cbErrors.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.cbErrors.Name = "cbErrors"
Me.cbErrors.Size = New System.Drawing.Size(158, 21)
Me.cbErrors.Sorted = True
Me.cbErrors.TabIndex = 187
'
'btnFind
'
Me.btnFind.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnFind.Location = New System.Drawing.Point(1190, 13)
Me.btnFind.Name = "btnFind"
Me.btnFind.Size = New System.Drawing.Size(24, 20)
Me.btnFind.TabIndex = 186
Me.btnFind.Text = "---"
Me.btnFind.UseVisualStyleBackColor = True
'
'Label62
'
Me.Label62.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label62.AutoSize = True
Me.Label62.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label62.Location = New System.Drawing.Point(908, 14)
Me.Label62.Name = "Label62"
Me.Label62.Size = New System.Drawing.Size(87, 16)
Me.Label62.TabIndex = 185
Me.Label62.Text = "Enter Form Ref"
'
'txtformRef
'
Me.txtformRef.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtformRef.BackColor = System.Drawing.SystemColors.Window
Me.txtformRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtformRef.Location = New System.Drawing.Point(997, 13)
Me.txtformRef.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtformRef.Name = "txtformRef"
Me.txtformRef.Size = New System.Drawing.Size(194, 20)
Me.txtformRef.TabIndex = 27
'
'btnUpdate
'
Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.update1
Me.btnUpdate.Location = New System.Drawing.Point(6, 12)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(26, 23)
Me.btnUpdate.TabIndex = 3
Me.btnUpdate.UseVisualStyleBackColor = True
'
'Splitter1
'
Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter1.Location = New System.Drawing.Point(0, 46)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(1220, 3)
Me.Splitter1.TabIndex = 4
Me.Splitter1.TabStop = False
'
'Panel2
'
Me.Panel2.Controls.Add(Me.gridEmployee)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel2.Location = New System.Drawing.Point(0, 49)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(1220, 355)
Me.Panel2.TabIndex = 5
'
'gridEmployee
'
Me.gridEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridEmployee.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridEmployee.Location = New System.Drawing.Point(0, 0)
Me.gridEmployee.Name = "gridEmployee"
Me.gridEmployee.Size = New System.Drawing.Size(1220, 355)
Me.gridEmployee.TabIndex = 2
'
'frmEnrollmentNoImage
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1220, 404)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel1)
Me.Name = "frmEnrollmentNoImage"
Me.Text = "frmEnrollmentNoImage"
Me.Panel1.ResumeLayout(False)
Me.btnDate.ResumeLayout(False)
Me.btnDate.PerformLayout()
Me.Panel2.ResumeLayout(False)
CType(Me.gridEmployee, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnDate As System.Windows.Forms.GroupBox
    Friend WithEvents btnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnUnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnSaved As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents Label65 As System.Windows.Forms.Label
    Friend WithEvents Label64 As System.Windows.Forms.Label
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label63 As System.Windows.Forms.Label
    Friend WithEvents cbErrors As System.Windows.Forms.ComboBox
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents Label62 As System.Windows.Forms.Label
    Friend WithEvents txtformRef As System.Windows.Forms.TextBox
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents gridEmployee As System.Windows.Forms.DataGridView
End Class
