<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCSDControl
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCSDControl))
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.lblSubplan = New System.Windows.Forms.Label
Me.Label10 = New System.Windows.Forms.Label
Me.txtEmpSearch = New System.Windows.Forms.TextBox
Me.cbEmployer = New System.Windows.Forms.ComboBox
Me.btnRemove = New System.Windows.Forms.Button
Me.btnAdd = New System.Windows.Forms.Button
Me.lstContDate = New System.Windows.Forms.ListBox
Me.Label9 = New System.Windows.Forms.Label
Me.contDateEnd = New System.Windows.Forms.DateTimePicker
Me.Label8 = New System.Windows.Forms.Label
Me.contDateStart = New System.Windows.Forms.DateTimePicker
Me.chkScanned = New System.Windows.Forms.CheckBox
Me.chkSoft = New System.Windows.Forms.CheckBox
Me.Label7 = New System.Windows.Forms.Label
Me.txtPartNo = New System.Windows.Forms.TextBox
Me.Label6 = New System.Windows.Forms.Label
Me.txtDate = New System.Windows.Forms.DateTimePicker
Me.Label5 = New System.Windows.Forms.Label
Me.txtLocation = New System.Windows.Forms.TextBox
Me.txtdesc = New System.Windows.Forms.TextBox
Me.Label1 = New System.Windows.Forms.Label
Me.txtlodgmentAmt = New System.Windows.Forms.TextBox
Me.chkHard = New System.Windows.Forms.CheckBox
Me.Label3 = New System.Windows.Forms.Label
Me.txtRemarks = New System.Windows.Forms.TextBox
Me.Label2 = New System.Windows.Forms.Label
Me.txtledgmentID = New System.Windows.Forms.TextBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtContriMonth = New System.Windows.Forms.TextBox
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.btnBrowse = New System.Windows.Forms.Button
Me.btnCancel = New System.Windows.Forms.Button
Me.Button2 = New System.Windows.Forms.Button
Me.btnUpdate = New System.Windows.Forms.Button
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.GroupBox1.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.GroupBox3)
Me.GroupBox1.Controls.Add(Me.GroupBox2)
Me.GroupBox1.Location = New System.Drawing.Point(3, -2)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(272, 453)
Me.GroupBox1.TabIndex = 11
Me.GroupBox1.TabStop = False
'
'GroupBox3
'
Me.GroupBox3.Controls.Add(Me.lblSubplan)
Me.GroupBox3.Controls.Add(Me.Label10)
Me.GroupBox3.Controls.Add(Me.txtEmpSearch)
Me.GroupBox3.Controls.Add(Me.cbEmployer)
Me.GroupBox3.Controls.Add(Me.btnRemove)
Me.GroupBox3.Controls.Add(Me.btnAdd)
Me.GroupBox3.Controls.Add(Me.lstContDate)
Me.GroupBox3.Controls.Add(Me.Label9)
Me.GroupBox3.Controls.Add(Me.contDateEnd)
Me.GroupBox3.Controls.Add(Me.Label8)
Me.GroupBox3.Controls.Add(Me.contDateStart)
Me.GroupBox3.Controls.Add(Me.chkScanned)
Me.GroupBox3.Controls.Add(Me.chkSoft)
Me.GroupBox3.Controls.Add(Me.Label7)
Me.GroupBox3.Controls.Add(Me.txtPartNo)
Me.GroupBox3.Controls.Add(Me.Label6)
Me.GroupBox3.Controls.Add(Me.txtDate)
Me.GroupBox3.Controls.Add(Me.Label5)
Me.GroupBox3.Controls.Add(Me.txtLocation)
Me.GroupBox3.Controls.Add(Me.txtdesc)
Me.GroupBox3.Controls.Add(Me.Label1)
Me.GroupBox3.Controls.Add(Me.txtlodgmentAmt)
Me.GroupBox3.Controls.Add(Me.chkHard)
Me.GroupBox3.Controls.Add(Me.Label3)
Me.GroupBox3.Controls.Add(Me.txtRemarks)
Me.GroupBox3.Controls.Add(Me.Label2)
Me.GroupBox3.Controls.Add(Me.txtledgmentID)
Me.GroupBox3.Controls.Add(Me.Label4)
Me.GroupBox3.Controls.Add(Me.txtContriMonth)
Me.GroupBox3.Location = New System.Drawing.Point(5, 7)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(263, 406)
Me.GroupBox3.TabIndex = 12
Me.GroupBox3.TabStop = False
'
'lblSubplan
'
Me.lblSubplan.AutoSize = True
Me.lblSubplan.Font = New System.Drawing.Font("Times New Roman", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblSubplan.Location = New System.Drawing.Point(22, 132)
Me.lblSubplan.Name = "lblSubplan"
Me.lblSubplan.Size = New System.Drawing.Size(0, 12)
Me.lblSubplan.TabIndex = 49
'
'Label10
'
Me.Label10.AutoSize = True
Me.Label10.Font = New System.Drawing.Font("Times New Roman", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label10.Location = New System.Drawing.Point(3, 112)
Me.Label10.Name = "Label10"
Me.Label10.Size = New System.Drawing.Size(106, 12)
Me.Label10.TabIndex = 48
Me.Label10.Text = "Enter Part of Emp. Name"
'
'txtEmpSearch
'
Me.txtEmpSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtEmpSearch.Location = New System.Drawing.Point(113, 117)
Me.txtEmpSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEmpSearch.Name = "txtEmpSearch"
Me.txtEmpSearch.Size = New System.Drawing.Size(145, 20)
Me.txtEmpSearch.TabIndex = 46
'
'cbEmployer
'
Me.cbEmployer.FormattingEnabled = True
Me.cbEmployer.Location = New System.Drawing.Point(3, 146)
Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.cbEmployer.Name = "cbEmployer"
Me.cbEmployer.Size = New System.Drawing.Size(255, 24)
Me.cbEmployer.Sorted = True
Me.cbEmployer.TabIndex = 47
'
'btnRemove
'
Me.btnRemove.FlatAppearance.BorderSize = 0
Me.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnRemove.Image = Global.MasterLodgment.My.Resources.Resources.outicon
Me.btnRemove.Location = New System.Drawing.Point(11, 224)
Me.btnRemove.Name = "btnRemove"
Me.btnRemove.Size = New System.Drawing.Size(29, 23)
Me.btnRemove.TabIndex = 43
Me.btnRemove.UseVisualStyleBackColor = True
'
'btnAdd
'
Me.btnAdd.FlatAppearance.BorderSize = 0
Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnAdd.Image = Global.MasterLodgment.My.Resources.Resources.inicon
Me.btnAdd.Location = New System.Drawing.Point(227, 224)
Me.btnAdd.Name = "btnAdd"
Me.btnAdd.Size = New System.Drawing.Size(29, 23)
Me.btnAdd.TabIndex = 42
Me.btnAdd.UseVisualStyleBackColor = True
'
'lstContDate
'
Me.lstContDate.FormattingEnabled = True
Me.lstContDate.ItemHeight = 16
Me.lstContDate.Location = New System.Drawing.Point(11, 249)
Me.lstContDate.Name = "lstContDate"
Me.lstContDate.Size = New System.Drawing.Size(244, 36)
Me.lstContDate.TabIndex = 41
'
'Label9
'
Me.Label9.AutoSize = True
Me.Label9.Location = New System.Drawing.Point(8, 205)
Me.Label9.Name = "Label9"
Me.Label9.Size = New System.Drawing.Size(120, 16)
Me.Label9.TabIndex = 40
Me.Label9.Text = "Contribution End Date"
'
'contDateEnd
'
Me.contDateEnd.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.contDateEnd.Location = New System.Drawing.Point(157, 204)
Me.contDateEnd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.contDateEnd.Name = "contDateEnd"
Me.contDateEnd.Size = New System.Drawing.Size(98, 20)
Me.contDateEnd.TabIndex = 39
'
'Label8
'
Me.Label8.AutoSize = True
Me.Label8.Location = New System.Drawing.Point(7, 184)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(128, 16)
Me.Label8.TabIndex = 38
Me.Label8.Text = "Contribution Start Date"
'
'contDateStart
'
Me.contDateStart.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.contDateStart.Location = New System.Drawing.Point(157, 183)
Me.contDateStart.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.contDateStart.Name = "contDateStart"
Me.contDateStart.Size = New System.Drawing.Size(99, 20)
Me.contDateStart.TabIndex = 37
'
'chkScanned
'
Me.chkScanned.AutoSize = True
Me.chkScanned.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.chkScanned.Location = New System.Drawing.Point(165, 38)
Me.chkScanned.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkScanned.Name = "chkScanned"
Me.chkScanned.Size = New System.Drawing.Size(94, 20)
Me.chkScanned.TabIndex = 36
Me.chkScanned.Text = "Scanned Copy"
Me.chkScanned.UseVisualStyleBackColor = True
'
'chkSoft
'
Me.chkSoft.AutoSize = True
Me.chkSoft.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.chkSoft.Location = New System.Drawing.Point(89, 38)
Me.chkSoft.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkSoft.Name = "chkSoft"
Me.chkSoft.Size = New System.Drawing.Size(70, 20)
Me.chkSoft.TabIndex = 35
Me.chkSoft.Text = "SoftCopy"
Me.chkSoft.UseVisualStyleBackColor = True
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Location = New System.Drawing.Point(6, 316)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(99, 16)
Me.Label7.TabIndex = 34
Me.Label7.Text = "No of Participants"
'
'txtPartNo
'
Me.txtPartNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtPartNo.Location = New System.Drawing.Point(113, 316)
Me.txtPartNo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtPartNo.Name = "txtPartNo"
Me.txtPartNo.Size = New System.Drawing.Size(145, 20)
Me.txtPartNo.TabIndex = 33
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(7, 288)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(80, 16)
Me.Label6.TabIndex = 32
Me.Label6.Text = "Date Recieved"
'
'txtDate
'
Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtDate.Location = New System.Drawing.Point(113, 290)
Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtDate.Name = "txtDate"
Me.txtDate.Size = New System.Drawing.Size(144, 20)
Me.txtDate.TabIndex = 31
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(7, 341)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(94, 16)
Me.Label5.TabIndex = 30
Me.Label5.Text = "Schedule location"
'
'txtLocation
'
Me.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtLocation.Location = New System.Drawing.Point(113, 340)
Me.txtLocation.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLocation.Name = "txtLocation"
Me.txtLocation.Size = New System.Drawing.Size(145, 20)
Me.txtLocation.TabIndex = 5
'
'txtdesc
'
Me.txtdesc.BackColor = System.Drawing.SystemColors.Window
Me.txtdesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtdesc.Location = New System.Drawing.Point(7, 89)
Me.txtdesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdesc.Name = "txtdesc"
Me.txtdesc.ReadOnly = True
Me.txtdesc.Size = New System.Drawing.Size(250, 20)
Me.txtdesc.TabIndex = 3
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(6, 58)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(97, 16)
Me.Label1.TabIndex = 25
Me.Label1.Text = "Lodgment Amount"
'
'txtlodgmentAmt
'
Me.txtlodgmentAmt.BackColor = System.Drawing.SystemColors.Window
Me.txtlodgmentAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtlodgmentAmt.Location = New System.Drawing.Point(104, 61)
Me.txtlodgmentAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtlodgmentAmt.Name = "txtlodgmentAmt"
Me.txtlodgmentAmt.ReadOnly = True
Me.txtlodgmentAmt.Size = New System.Drawing.Size(153, 20)
Me.txtlodgmentAmt.TabIndex = 2
'
'chkHard
'
Me.chkHard.AutoSize = True
Me.chkHard.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.chkHard.Location = New System.Drawing.Point(9, 37)
Me.chkHard.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkHard.Name = "chkHard"
Me.chkHard.Size = New System.Drawing.Size(74, 20)
Me.chkHard.TabIndex = 1
Me.chkHard.Text = "HardCopy"
Me.chkHard.UseVisualStyleBackColor = True
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(7, 372)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(59, 16)
Me.Label3.TabIndex = 22
Me.Label3.Text = "Comments"
'
'txtRemarks
'
Me.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtRemarks.Location = New System.Drawing.Point(66, 365)
Me.txtRemarks.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtRemarks.Multiline = True
Me.txtRemarks.Name = "txtRemarks"
Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Both
Me.txtRemarks.Size = New System.Drawing.Size(192, 33)
Me.txtRemarks.TabIndex = 6
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(6, 13)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(77, 16)
Me.Label2.TabIndex = 20
Me.Label2.Text = "Lodgement ID"
'
'txtledgmentID
'
Me.txtledgmentID.BackColor = System.Drawing.SystemColors.Window
Me.txtledgmentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtledgmentID.Location = New System.Drawing.Point(104, 13)
Me.txtledgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtledgmentID.Name = "txtledgmentID"
Me.txtledgmentID.ReadOnly = True
Me.txtledgmentID.Size = New System.Drawing.Size(153, 20)
Me.txtledgmentID.TabIndex = 0
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(4, 375)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(106, 16)
Me.Label4.TabIndex = 28
Me.Label4.Text = "Contribution Month"
Me.Label4.Visible = False
'
'txtContriMonth
'
Me.txtContriMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtContriMonth.Location = New System.Drawing.Point(111, 376)
Me.txtContriMonth.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtContriMonth.Name = "txtContriMonth"
Me.txtContriMonth.Size = New System.Drawing.Size(145, 20)
Me.txtContriMonth.TabIndex = 4
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.btnBrowse)
Me.GroupBox2.Controls.Add(Me.btnCancel)
Me.GroupBox2.Controls.Add(Me.Button2)
Me.GroupBox2.Controls.Add(Me.btnUpdate)
Me.GroupBox2.Location = New System.Drawing.Point(5, 410)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(263, 43)
Me.GroupBox2.TabIndex = 12
Me.GroupBox2.TabStop = False
'
'btnBrowse
'
Me.btnBrowse.Location = New System.Drawing.Point(5, 13)
Me.btnBrowse.Name = "btnBrowse"
Me.btnBrowse.Size = New System.Drawing.Size(104, 23)
Me.btnBrowse.TabIndex = 10
Me.btnBrowse.Text = "Browse Schedule"
Me.btnBrowse.UseVisualStyleBackColor = True
'
'btnCancel
'
Me.btnCancel.BackColor = System.Drawing.SystemColors.Control
Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnCancel.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
Me.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnCancel.Location = New System.Drawing.Point(200, 13)
Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnCancel.Name = "btnCancel"
Me.btnCancel.Size = New System.Drawing.Size(28, 23)
Me.btnCancel.TabIndex = 8
Me.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnCancel.UseVisualStyleBackColor = False
'
'Button2
'
Me.Button2.BackColor = System.Drawing.SystemColors.Control
Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.Button2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Button2.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
Me.Button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.Button2.Location = New System.Drawing.Point(227, 13)
Me.Button2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Button2.Name = "Button2"
Me.Button2.Size = New System.Drawing.Size(28, 23)
Me.Button2.TabIndex = 9
Me.Button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.Button2.UseVisualStyleBackColor = False
'
'btnUpdate
'
Me.btnUpdate.BackColor = System.Drawing.SystemColors.Control
Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnUpdate.Location = New System.Drawing.Point(173, 13)
Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(28, 23)
Me.btnUpdate.TabIndex = 7
Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.BottomLeft
Me.btnUpdate.UseVisualStyleBackColor = False
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 200
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'frmCSDControl
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.BackColor = System.Drawing.SystemColors.Control
Me.ClientSize = New System.Drawing.Size(278, 454)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmCSDControl"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Lodgment Schedule..."
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtledgmentID As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtlodgmentAmt As System.Windows.Forms.TextBox
    Friend WithEvents chkHard As System.Windows.Forms.CheckBox
    Friend WithEvents txtdesc As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtLocation As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtContriMonth As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtPartNo As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkSoft As System.Windows.Forms.CheckBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents chkScanned As System.Windows.Forms.CheckBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents contDateEnd As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents contDateStart As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents lstContDate As System.Windows.Forms.ListBox
    Friend WithEvents btnRemove As System.Windows.Forms.Button
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtEmpSearch As System.Windows.Forms.TextBox
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents lblSubplan As System.Windows.Forms.Label
End Class
