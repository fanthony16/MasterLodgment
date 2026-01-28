<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFundAdmin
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFundAdmin))
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.rdCommentUpdate = New System.Windows.Forms.RadioButton
Me.rdContUpdate = New System.Windows.Forms.RadioButton
Me.grpCommentUpdate = New System.Windows.Forms.GroupBox
Me.txtLodgmentComment = New System.Windows.Forms.TextBox
Me.grpContUpdate = New System.Windows.Forms.GroupBox
Me.chkPenalty = New System.Windows.Forms.CheckBox
Me.chkNormal = New System.Windows.Forms.CheckBox
Me.Label9 = New System.Windows.Forms.Label
Me.txtEmpSearch = New System.Windows.Forms.TextBox
Me.cbEmployer = New System.Windows.Forms.ComboBox
Me.ChkDesc = New System.Windows.Forms.CheckBox
Me.rdReverse = New System.Windows.Forms.RadioButton
Me.rdProcess = New System.Windows.Forms.RadioButton
Me.Label8 = New System.Windows.Forms.Label
Me.txtReversal = New System.Windows.Forms.TextBox
Me.Label7 = New System.Windows.Forms.Label
Me.txtdate = New System.Windows.Forms.DateTimePicker
Me.Label6 = New System.Windows.Forms.Label
Me.txtRemarks = New System.Windows.Forms.TextBox
Me.Label5 = New System.Windows.Forms.Label
Me.txtOustanding = New System.Windows.Forms.TextBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtProcessed = New System.Windows.Forms.TextBox
Me.txtdesc = New System.Windows.Forms.TextBox
Me.Label1 = New System.Windows.Forms.Label
Me.txtlodgmentAmt = New System.Windows.Forms.TextBox
Me.Label3 = New System.Windows.Forms.Label
Me.txtBalance = New System.Windows.Forms.TextBox
Me.Label2 = New System.Windows.Forms.Label
Me.txtledgmentID = New System.Windows.Forms.TextBox
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.btnCancel = New System.Windows.Forms.Button
Me.btnClose = New System.Windows.Forms.Button
Me.btnUpdate = New System.Windows.Forms.Button
Me.lblSubplan = New System.Windows.Forms.Label
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.GroupBox1.SuspendLayout()
Me.grpCommentUpdate.SuspendLayout()
Me.grpContUpdate.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.rdCommentUpdate)
Me.GroupBox1.Controls.Add(Me.rdContUpdate)
Me.GroupBox1.Controls.Add(Me.grpCommentUpdate)
Me.GroupBox1.Controls.Add(Me.grpContUpdate)
Me.GroupBox1.Controls.Add(Me.GroupBox2)
Me.GroupBox1.Controls.Add(Me.lblSubplan)
Me.GroupBox1.Location = New System.Drawing.Point(3, -3)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(288, 508)
Me.GroupBox1.TabIndex = 14
Me.GroupBox1.TabStop = False
'
'rdCommentUpdate
'
Me.rdCommentUpdate.AutoSize = True
Me.rdCommentUpdate.Location = New System.Drawing.Point(167, 432)
Me.rdCommentUpdate.Name = "rdCommentUpdate"
Me.rdCommentUpdate.Size = New System.Drawing.Size(111, 20)
Me.rdCommentUpdate.TabIndex = 46
Me.rdCommentUpdate.Text = "Comment Update"
Me.rdCommentUpdate.UseVisualStyleBackColor = True
'
'rdContUpdate
'
Me.rdContUpdate.AutoSize = True
Me.rdContUpdate.Checked = True
Me.rdContUpdate.Location = New System.Drawing.Point(9, 432)
Me.rdContUpdate.Name = "rdContUpdate"
Me.rdContUpdate.Size = New System.Drawing.Size(129, 20)
Me.rdContUpdate.TabIndex = 45
Me.rdContUpdate.TabStop = True
Me.rdContUpdate.Text = "Contribution Update"
Me.rdContUpdate.UseVisualStyleBackColor = True
'
'grpCommentUpdate
'
Me.grpCommentUpdate.Controls.Add(Me.txtLodgmentComment)
Me.grpCommentUpdate.Location = New System.Drawing.Point(5, 355)
Me.grpCommentUpdate.Name = "grpCommentUpdate"
Me.grpCommentUpdate.Size = New System.Drawing.Size(276, 71)
Me.grpCommentUpdate.TabIndex = 44
Me.grpCommentUpdate.TabStop = False
Me.grpCommentUpdate.Text = "Lodgment Comments"
'
'txtLodgmentComment
'
Me.txtLodgmentComment.BackColor = System.Drawing.SystemColors.Window
Me.txtLodgmentComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtLodgmentComment.Location = New System.Drawing.Point(7, 17)
Me.txtLodgmentComment.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLodgmentComment.Multiline = True
Me.txtLodgmentComment.Name = "txtLodgmentComment"
Me.txtLodgmentComment.Size = New System.Drawing.Size(262, 47)
Me.txtLodgmentComment.TabIndex = 31
'
'grpContUpdate
'
Me.grpContUpdate.Controls.Add(Me.chkPenalty)
Me.grpContUpdate.Controls.Add(Me.chkNormal)
Me.grpContUpdate.Controls.Add(Me.Label9)
Me.grpContUpdate.Controls.Add(Me.txtEmpSearch)
Me.grpContUpdate.Controls.Add(Me.cbEmployer)
Me.grpContUpdate.Controls.Add(Me.ChkDesc)
Me.grpContUpdate.Controls.Add(Me.rdReverse)
Me.grpContUpdate.Controls.Add(Me.rdProcess)
Me.grpContUpdate.Controls.Add(Me.Label8)
Me.grpContUpdate.Controls.Add(Me.txtReversal)
Me.grpContUpdate.Controls.Add(Me.Label7)
Me.grpContUpdate.Controls.Add(Me.txtdate)
Me.grpContUpdate.Controls.Add(Me.Label6)
Me.grpContUpdate.Controls.Add(Me.txtRemarks)
Me.grpContUpdate.Controls.Add(Me.Label5)
Me.grpContUpdate.Controls.Add(Me.txtOustanding)
Me.grpContUpdate.Controls.Add(Me.Label4)
Me.grpContUpdate.Controls.Add(Me.txtProcessed)
Me.grpContUpdate.Controls.Add(Me.txtdesc)
Me.grpContUpdate.Controls.Add(Me.Label1)
Me.grpContUpdate.Controls.Add(Me.txtlodgmentAmt)
Me.grpContUpdate.Controls.Add(Me.Label3)
Me.grpContUpdate.Controls.Add(Me.txtBalance)
Me.grpContUpdate.Controls.Add(Me.Label2)
Me.grpContUpdate.Controls.Add(Me.txtledgmentID)
Me.grpContUpdate.Location = New System.Drawing.Point(6, 1)
Me.grpContUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.grpContUpdate.Name = "grpContUpdate"
Me.grpContUpdate.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.grpContUpdate.Size = New System.Drawing.Size(276, 349)
Me.grpContUpdate.TabIndex = 12
Me.grpContUpdate.TabStop = False
'
'chkPenalty
'
Me.chkPenalty.AutoSize = True
Me.chkPenalty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
Me.chkPenalty.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.chkPenalty.Location = New System.Drawing.Point(206, 13)
Me.chkPenalty.Name = "chkPenalty"
Me.chkPenalty.Size = New System.Drawing.Size(61, 20)
Me.chkPenalty.TabIndex = 44
Me.chkPenalty.Text = "Penalty"
Me.chkPenalty.UseVisualStyleBackColor = True
'
'chkNormal
'
Me.chkNormal.AutoSize = True
Me.chkNormal.Checked = True
Me.chkNormal.CheckState = System.Windows.Forms.CheckState.Checked
Me.chkNormal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.chkNormal.Location = New System.Drawing.Point(8, 13)
Me.chkNormal.Name = "chkNormal"
Me.chkNormal.Size = New System.Drawing.Size(125, 20)
Me.chkNormal.TabIndex = 43
Me.chkNormal.Text = "Normal Contribution"
Me.chkNormal.UseVisualStyleBackColor = True
'
'Label9
'
Me.Label9.AutoSize = True
Me.Label9.Font = New System.Drawing.Font("Times New Roman", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label9.Location = New System.Drawing.Point(5, 128)
Me.Label9.Name = "Label9"
Me.Label9.Size = New System.Drawing.Size(97, 12)
Me.Label9.TabIndex = 42
Me.Label9.Text = "Enter Part of Emp. Name"
'
'txtEmpSearch
'
Me.txtEmpSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtEmpSearch.Location = New System.Drawing.Point(105, 128)
Me.txtEmpSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEmpSearch.Name = "txtEmpSearch"
Me.txtEmpSearch.Size = New System.Drawing.Size(166, 20)
Me.txtEmpSearch.TabIndex = 3
'
'cbEmployer
'
Me.cbEmployer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.cbEmployer.FormattingEnabled = True
Me.cbEmployer.Location = New System.Drawing.Point(8, 156)
Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.cbEmployer.Name = "cbEmployer"
Me.cbEmployer.Size = New System.Drawing.Size(262, 24)
Me.cbEmployer.Sorted = True
Me.cbEmployer.TabIndex = 4
'
'ChkDesc
'
Me.ChkDesc.AutoSize = True
Me.ChkDesc.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.ChkDesc.Location = New System.Drawing.Point(7, 101)
Me.ChkDesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.ChkDesc.Name = "ChkDesc"
Me.ChkDesc.Size = New System.Drawing.Size(13, 12)
Me.ChkDesc.TabIndex = 39
Me.ChkDesc.UseVisualStyleBackColor = True
'
'rdReverse
'
Me.rdReverse.AutoSize = True
Me.rdReverse.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.rdReverse.Location = New System.Drawing.Point(78, 246)
Me.rdReverse.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdReverse.Name = "rdReverse"
Me.rdReverse.Size = New System.Drawing.Size(13, 12)
Me.rdReverse.TabIndex = 38
Me.rdReverse.UseVisualStyleBackColor = True
'
'rdProcess
'
Me.rdProcess.AutoSize = True
Me.rdProcess.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.rdProcess.Location = New System.Drawing.Point(78, 220)
Me.rdProcess.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdProcess.Name = "rdProcess"
Me.rdProcess.Size = New System.Drawing.Size(13, 12)
Me.rdProcess.TabIndex = 37
Me.rdProcess.UseVisualStyleBackColor = True
'
'Label8
'
Me.Label8.AutoSize = True
Me.Label8.Location = New System.Drawing.Point(4, 244)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(54, 16)
Me.Label8.TabIndex = 36
Me.Label8.Text = "Reversed"
'
'txtReversal
'
Me.txtReversal.BackColor = System.Drawing.SystemColors.Window
Me.txtReversal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtReversal.Location = New System.Drawing.Point(111, 244)
Me.txtReversal.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtReversal.Name = "txtReversal"
Me.txtReversal.ReadOnly = True
Me.txtReversal.Size = New System.Drawing.Size(159, 20)
Me.txtReversal.TabIndex = 7
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Location = New System.Drawing.Point(4, 273)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(32, 16)
Me.Label7.TabIndex = 34
Me.Label7.Text = "Date"
'
'txtdate
'
Me.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtdate.Location = New System.Drawing.Point(111, 272)
Me.txtdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdate.Name = "txtdate"
Me.txtdate.Size = New System.Drawing.Size(158, 20)
Me.txtdate.TabIndex = 8
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(4, 301)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(89, 16)
Me.Label6.TabIndex = 32
Me.Label6.Text = "Update Remarks"
'
'txtRemarks
'
Me.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtRemarks.Location = New System.Drawing.Point(111, 300)
Me.txtRemarks.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtRemarks.Name = "txtRemarks"
Me.txtRemarks.Size = New System.Drawing.Size(159, 20)
Me.txtRemarks.TabIndex = 9
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(4, 330)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(70, 16)
Me.Label5.TabIndex = 30
Me.Label5.Text = "Outstanding"
'
'txtOustanding
'
Me.txtOustanding.BackColor = System.Drawing.SystemColors.Window
Me.txtOustanding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtOustanding.Enabled = False
Me.txtOustanding.Location = New System.Drawing.Point(111, 328)
Me.txtOustanding.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtOustanding.Name = "txtOustanding"
Me.txtOustanding.ReadOnly = True
Me.txtOustanding.Size = New System.Drawing.Size(158, 20)
Me.txtOustanding.TabIndex = 10
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(4, 218)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(59, 16)
Me.Label4.TabIndex = 28
Me.Label4.Text = "Processed"
'
'txtProcessed
'
Me.txtProcessed.BackColor = System.Drawing.SystemColors.Window
Me.txtProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtProcessed.Location = New System.Drawing.Point(111, 216)
Me.txtProcessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtProcessed.Name = "txtProcessed"
Me.txtProcessed.ReadOnly = True
Me.txtProcessed.Size = New System.Drawing.Size(159, 20)
Me.txtProcessed.TabIndex = 6
'
'txtdesc
'
Me.txtdesc.BackColor = System.Drawing.SystemColors.Window
Me.txtdesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtdesc.Enabled = False
Me.txtdesc.Location = New System.Drawing.Point(38, 96)
Me.txtdesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdesc.Multiline = True
Me.txtdesc.Name = "txtdesc"
Me.txtdesc.ReadOnly = True
Me.txtdesc.Size = New System.Drawing.Size(233, 24)
Me.txtdesc.TabIndex = 2
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(4, 67)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(97, 16)
Me.Label1.TabIndex = 25
Me.Label1.Text = "Lodgment Amount"
'
'txtlodgmentAmt
'
Me.txtlodgmentAmt.BackColor = System.Drawing.SystemColors.Window
Me.txtlodgmentAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtlodgmentAmt.Enabled = False
Me.txtlodgmentAmt.Location = New System.Drawing.Point(111, 68)
Me.txtlodgmentAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtlodgmentAmt.Name = "txtlodgmentAmt"
Me.txtlodgmentAmt.ReadOnly = True
Me.txtlodgmentAmt.Size = New System.Drawing.Size(159, 20)
Me.txtlodgmentAmt.TabIndex = 1
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(5, 188)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(46, 16)
Me.Label3.TabIndex = 22
Me.Label3.Text = "Balance"
'
'txtBalance
'
Me.txtBalance.BackColor = System.Drawing.SystemColors.Window
Me.txtBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtBalance.Enabled = False
Me.txtBalance.Location = New System.Drawing.Point(111, 188)
Me.txtBalance.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtBalance.Name = "txtBalance"
Me.txtBalance.ReadOnly = True
Me.txtBalance.Size = New System.Drawing.Size(159, 20)
Me.txtBalance.TabIndex = 5
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(4, 41)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(77, 16)
Me.Label2.TabIndex = 20
Me.Label2.Text = "Lodgement ID"
'
'txtledgmentID
'
Me.txtledgmentID.BackColor = System.Drawing.SystemColors.Window
Me.txtledgmentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtledgmentID.Enabled = False
Me.txtledgmentID.Location = New System.Drawing.Point(111, 40)
Me.txtledgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtledgmentID.Name = "txtledgmentID"
Me.txtledgmentID.ReadOnly = True
Me.txtledgmentID.Size = New System.Drawing.Size(159, 20)
Me.txtledgmentID.TabIndex = 0
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.btnCancel)
Me.GroupBox2.Controls.Add(Me.btnClose)
Me.GroupBox2.Controls.Add(Me.btnUpdate)
Me.GroupBox2.Location = New System.Drawing.Point(6, 459)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(276, 43)
Me.GroupBox2.TabIndex = 1
Me.GroupBox2.TabStop = False
'
'btnCancel
'
Me.btnCancel.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnCancel.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
Me.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnCancel.Location = New System.Drawing.Point(123, 12)
Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnCancel.Name = "btnCancel"
Me.btnCancel.Size = New System.Drawing.Size(27, 23)
Me.btnCancel.TabIndex = 9
Me.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnCancel.UseVisualStyleBackColor = False
'
'btnClose
'
Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnClose.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnClose.Location = New System.Drawing.Point(241, 12)
Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnClose.Name = "btnClose"
Me.btnClose.Size = New System.Drawing.Size(27, 23)
Me.btnClose.TabIndex = 10
Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnClose.UseVisualStyleBackColor = False
'
'btnUpdate
'
Me.btnUpdate.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnUpdate.Location = New System.Drawing.Point(5, 12)
Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(27, 23)
Me.btnUpdate.TabIndex = 8
Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnUpdate.UseVisualStyleBackColor = False
'
'lblSubplan
'
Me.lblSubplan.AutoSize = True
Me.lblSubplan.Location = New System.Drawing.Point(97, 281)
Me.lblSubplan.Name = "lblSubplan"
Me.lblSubplan.Size = New System.Drawing.Size(45, 16)
Me.lblSubplan.TabIndex = 43
Me.lblSubplan.Text = "Subplan"
'
'frmFundAdmin
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.BackColor = System.Drawing.SystemColors.Control
Me.ClientSize = New System.Drawing.Size(294, 507)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmFundAdmin"
Me.Text = "Processed Lodgment..."
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.grpCommentUpdate.ResumeLayout(False)
Me.grpCommentUpdate.PerformLayout()
Me.grpContUpdate.ResumeLayout(False)
Me.grpContUpdate.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents grpContUpdate As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtOustanding As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtProcessed As System.Windows.Forms.TextBox
    Friend WithEvents txtdesc As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtlodgmentAmt As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtBalance As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtledgmentID As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtReversal As System.Windows.Forms.TextBox
    Friend WithEvents rdReverse As System.Windows.Forms.RadioButton
    Friend WithEvents rdProcess As System.Windows.Forms.RadioButton
    Friend WithEvents ChkDesc As System.Windows.Forms.CheckBox
    Friend WithEvents txtEmpSearch As System.Windows.Forms.TextBox
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents lblSubplan As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents chkPenalty As System.Windows.Forms.CheckBox
    Friend WithEvents chkNormal As System.Windows.Forms.CheckBox
    Friend WithEvents rdCommentUpdate As System.Windows.Forms.RadioButton
    Friend WithEvents rdContUpdate As System.Windows.Forms.RadioButton
    Friend WithEvents grpCommentUpdate As System.Windows.Forms.GroupBox
    Friend WithEvents txtLodgmentComment As System.Windows.Forms.TextBox
End Class
