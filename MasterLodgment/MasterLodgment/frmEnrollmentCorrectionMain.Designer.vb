<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnrollmentCorrectionMain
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
Me.components = New System.ComponentModel.Container
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEnrollmentCorrectionMain))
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
Me.btnRefresh = New System.Windows.Forms.Button
Me.btnView = New System.Windows.Forms.Button
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.gridEmployee = New System.Windows.Forms.DataGridView
Me.ImgList = New System.Windows.Forms.ImageList(Me.components)
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.Panel1.SuspendLayout()
Me.btnDate.SuspendLayout()
Me.Panel2.SuspendLayout()
Me.GroupBox1.SuspendLayout()
CType(Me.gridEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'Panel1
'
Me.Panel1.Controls.Add(Me.btnDate)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel1.Location = New System.Drawing.Point(0, 0)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(1140, 53)
Me.Panel1.TabIndex = 0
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
Me.btnDate.Controls.Add(Me.btnRefresh)
Me.btnDate.Controls.Add(Me.btnView)
Me.btnDate.Location = New System.Drawing.Point(3, 3)
Me.btnDate.Name = "btnDate"
Me.btnDate.Size = New System.Drawing.Size(1134, 44)
Me.btnDate.TabIndex = 1
Me.btnDate.TabStop = False
'
'btnTagAll
'
Me.btnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnTagAll.Location = New System.Drawing.Point(208, 15)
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
Me.btnUnTagAll.Location = New System.Drawing.Point(242, 15)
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
Me.btnSave.Location = New System.Drawing.Point(168, 12)
Me.btnSave.Name = "btnSave"
Me.btnSave.Size = New System.Drawing.Size(26, 23)
Me.btnSave.TabIndex = 197
Me.btnSave.UseVisualStyleBackColor = True
'
'btnSaved
'
Me.btnSaved.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnSaved.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSaved.Location = New System.Drawing.Point(584, 12)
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
Me.btnReset.Location = New System.Drawing.Point(128, 12)
Me.btnReset.Name = "btnReset"
Me.btnReset.Size = New System.Drawing.Size(26, 23)
Me.btnReset.TabIndex = 194
Me.btnReset.UseVisualStyleBackColor = True
'
'Label65
'
Me.Label65.AutoSize = True
Me.Label65.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label65.Location = New System.Drawing.Point(449, 13)
Me.Label65.Name = "Label65"
Me.Label65.Size = New System.Drawing.Size(55, 16)
Me.Label65.TabIndex = 192
Me.Label65.Text = "End Date"
'
'Label64
'
Me.Label64.AutoSize = True
Me.Label64.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label64.Location = New System.Drawing.Point(295, 15)
Me.Label64.Name = "Label64"
Me.Label64.Size = New System.Drawing.Size(60, 16)
Me.Label64.TabIndex = 191
Me.Label64.Text = "Start Date"
'
'txtEndDate
'
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(506, 12)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(80, 20)
Me.txtEndDate.TabIndex = 190
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(356, 12)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(80, 20)
Me.txtStartDate.TabIndex = 189
'
'Label63
'
Me.Label63.AutoSize = True
Me.Label63.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label63.Location = New System.Drawing.Point(618, 12)
Me.Label63.Name = "Label63"
Me.Label63.Size = New System.Drawing.Size(47, 16)
Me.Label63.TabIndex = 188
Me.Label63.Text = "Sort By"
'
'cbErrors
'
Me.cbErrors.BackColor = System.Drawing.SystemColors.Window
Me.cbErrors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.cbErrors.FormattingEnabled = True
Me.cbErrors.Location = New System.Drawing.Point(665, 10)
Me.cbErrors.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.cbErrors.Name = "cbErrors"
Me.cbErrors.Size = New System.Drawing.Size(158, 24)
Me.cbErrors.Sorted = True
Me.cbErrors.TabIndex = 187
'
'btnFind
'
Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnFind.Location = New System.Drawing.Point(1107, 13)
Me.btnFind.Name = "btnFind"
Me.btnFind.Size = New System.Drawing.Size(24, 20)
Me.btnFind.TabIndex = 186
Me.btnFind.Text = "---"
Me.btnFind.UseVisualStyleBackColor = True
'
'Label62
'
Me.Label62.AutoSize = True
Me.Label62.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label62.Location = New System.Drawing.Point(825, 14)
Me.Label62.Name = "Label62"
Me.Label62.Size = New System.Drawing.Size(87, 16)
Me.Label62.TabIndex = 185
Me.Label62.Text = "Enter Form Ref"
'
'txtformRef
'
Me.txtformRef.BackColor = System.Drawing.SystemColors.Window
Me.txtformRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtformRef.Location = New System.Drawing.Point(914, 13)
Me.txtformRef.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtformRef.Name = "txtformRef"
Me.txtformRef.Size = New System.Drawing.Size(194, 20)
Me.txtformRef.TabIndex = 27
'
'btnUpdate
'
Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.update1
Me.btnUpdate.Location = New System.Drawing.Point(87, 12)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(26, 23)
Me.btnUpdate.TabIndex = 3
Me.btnUpdate.UseVisualStyleBackColor = True
'
'btnRefresh
'
Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnRefresh.Image = Global.MasterLodgment.My.Resources.Resources._118677_matte_grey_square_icon_arrows_arrow_circle_refresh
Me.btnRefresh.Location = New System.Drawing.Point(46, 12)
Me.btnRefresh.Name = "btnRefresh"
Me.btnRefresh.Size = New System.Drawing.Size(26, 23)
Me.btnRefresh.TabIndex = 2
Me.btnRefresh.UseVisualStyleBackColor = True
'
'btnView
'
Me.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnView.Image = Global.MasterLodgment.My.Resources.Resources.Preview_icon
Me.btnView.Location = New System.Drawing.Point(5, 12)
Me.btnView.Name = "btnView"
Me.btnView.Size = New System.Drawing.Size(26, 23)
Me.btnView.TabIndex = 0
Me.btnView.UseVisualStyleBackColor = True
'
'Splitter1
'
Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter1.Location = New System.Drawing.Point(0, 53)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(1140, 3)
Me.Splitter1.TabIndex = 1
Me.Splitter1.TabStop = False
'
'Panel2
'
Me.Panel2.Controls.Add(Me.GroupBox1)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel2.Location = New System.Drawing.Point(0, 56)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(1140, 421)
Me.Panel2.TabIndex = 2
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.gridEmployee)
Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Size = New System.Drawing.Size(1140, 421)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'gridEmployee
'
Me.gridEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridEmployee.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridEmployee.Location = New System.Drawing.Point(3, 16)
Me.gridEmployee.Name = "gridEmployee"
Me.gridEmployee.Size = New System.Drawing.Size(1134, 402)
Me.gridEmployee.TabIndex = 1
'
'ImgList
'
Me.ImgList.ImageStream = CType(resources.GetObject("ImgList.ImageStream"), System.Windows.Forms.ImageListStreamer)
Me.ImgList.TransparentColor = System.Drawing.Color.Transparent
Me.ImgList.Images.SetKeyName(0, "viewiconn1.jpg")
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 200
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'frmEnrollmentCorrectionMain
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1140, 477)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmEnrollmentCorrectionMain"
Me.Text = "frmEnrollmentCorrectionMain"
Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
Me.Panel1.ResumeLayout(False)
Me.btnDate.ResumeLayout(False)
Me.btnDate.PerformLayout()
Me.Panel2.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
CType(Me.gridEmployee, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnDate As System.Windows.Forms.GroupBox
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
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnView As System.Windows.Forms.Button
    Friend WithEvents btnSaved As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents gridEmployee As System.Windows.Forms.DataGridView
    Friend WithEvents ImgList As System.Windows.Forms.ImageList
    Friend WithEvents btnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnUnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
