<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRevRef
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRevRef))
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.grpSummary = New System.Windows.Forms.GroupBox
Me.Label11 = New System.Windows.Forms.Label
Me.Label10 = New System.Windows.Forms.Label
Me.Label9 = New System.Windows.Forms.Label
Me.Label8 = New System.Windows.Forms.Label
Me.cbPayoutype = New System.Windows.Forms.ComboBox
Me.rdReversal = New System.Windows.Forms.CheckBox
Me.ChkDesc = New System.Windows.Forms.CheckBox
Me.Label7 = New System.Windows.Forms.Label
Me.txtdate = New System.Windows.Forms.DateTimePicker
Me.rdRefund = New System.Windows.Forms.RadioButton
Me.Label6 = New System.Windows.Forms.Label
Me.txtRemarks = New System.Windows.Forms.TextBox
Me.Label5 = New System.Windows.Forms.Label
Me.txtRefund = New System.Windows.Forms.TextBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtReversal = New System.Windows.Forms.TextBox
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
Me.btnUploadCSV = New System.Windows.Forms.Button
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.GroupBox1.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.grpSummary.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.GroupBox3)
Me.GroupBox1.Controls.Add(Me.GroupBox2)
Me.GroupBox1.Location = New System.Drawing.Point(3, -4)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(280, 359)
Me.GroupBox1.TabIndex = 13
Me.GroupBox1.TabStop = False
'
'GroupBox3
'
Me.GroupBox3.Controls.Add(Me.grpSummary)
Me.GroupBox3.Controls.Add(Me.cbPayoutype)
Me.GroupBox3.Controls.Add(Me.rdReversal)
Me.GroupBox3.Controls.Add(Me.ChkDesc)
Me.GroupBox3.Controls.Add(Me.Label7)
Me.GroupBox3.Controls.Add(Me.txtdate)
Me.GroupBox3.Controls.Add(Me.rdRefund)
Me.GroupBox3.Controls.Add(Me.Label6)
Me.GroupBox3.Controls.Add(Me.txtRemarks)
Me.GroupBox3.Controls.Add(Me.Label5)
Me.GroupBox3.Controls.Add(Me.txtRefund)
Me.GroupBox3.Controls.Add(Me.Label4)
Me.GroupBox3.Controls.Add(Me.txtReversal)
Me.GroupBox3.Controls.Add(Me.txtdesc)
Me.GroupBox3.Controls.Add(Me.Label1)
Me.GroupBox3.Controls.Add(Me.txtlodgmentAmt)
Me.GroupBox3.Controls.Add(Me.Label3)
Me.GroupBox3.Controls.Add(Me.txtBalance)
Me.GroupBox3.Controls.Add(Me.Label2)
Me.GroupBox3.Controls.Add(Me.txtledgmentID)
Me.GroupBox3.Location = New System.Drawing.Point(6, 7)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(270, 300)
Me.GroupBox3.TabIndex = 12
Me.GroupBox3.TabStop = False
'
'grpSummary
'
Me.grpSummary.Controls.Add(Me.Label11)
Me.grpSummary.Controls.Add(Me.Label10)
Me.grpSummary.Controls.Add(Me.Label9)
Me.grpSummary.Controls.Add(Me.Label8)
Me.grpSummary.Location = New System.Drawing.Point(4, 315)
Me.grpSummary.Name = "grpSummary"
Me.grpSummary.Size = New System.Drawing.Size(260, 10)
Me.grpSummary.TabIndex = 41
Me.grpSummary.TabStop = False
'
'Label11
'
Me.Label11.AutoSize = True
Me.Label11.Location = New System.Drawing.Point(181, 29)
Me.Label11.Name = "Label11"
Me.Label11.Size = New System.Drawing.Size(14, 16)
Me.Label11.TabIndex = 3
Me.Label11.Text = "0"
'
'Label10
'
Me.Label10.AutoSize = True
Me.Label10.Location = New System.Drawing.Point(2, 29)
Me.Label10.Name = "Label10"
Me.Label10.Size = New System.Drawing.Size(14, 16)
Me.Label10.TabIndex = 2
Me.Label10.Text = "0"
'
'Label9
'
Me.Label9.AutoSize = True
Me.Label9.Location = New System.Drawing.Point(181, 12)
Me.Label9.Name = "Label9"
Me.Label9.Size = New System.Drawing.Size(73, 16)
Me.Label9.TabIndex = 1
Me.Label9.Text = "Total Amount"
'
'Label8
'
Me.Label8.AutoSize = True
Me.Label8.Location = New System.Drawing.Point(2, 11)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(66, 16)
Me.Label8.TabIndex = 0
Me.Label8.Text = "Total Count"
'
'cbPayoutype
'
Me.cbPayoutype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
Me.cbPayoutype.FormattingEnabled = True
Me.cbPayoutype.Items.AddRange(New Object() {"--Select Transaction Type--", "Reversal", "Movement to TCF"})
Me.cbPayoutype.Location = New System.Drawing.Point(106, 138)
Me.cbPayoutype.Name = "cbPayoutype"
Me.cbPayoutype.Size = New System.Drawing.Size(156, 24)
Me.cbPayoutype.TabIndex = 39
'
'rdReversal
'
Me.rdReversal.AutoSize = True
Me.rdReversal.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.rdReversal.Location = New System.Drawing.Point(81, 119)
Me.rdReversal.Name = "rdReversal"
Me.rdReversal.Size = New System.Drawing.Size(13, 12)
Me.rdReversal.TabIndex = 38
Me.rdReversal.UseVisualStyleBackColor = True
Me.rdReversal.Visible = False
'
'ChkDesc
'
Me.ChkDesc.AutoSize = True
Me.ChkDesc.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.ChkDesc.Location = New System.Drawing.Point(9, 86)
Me.ChkDesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.ChkDesc.Name = "ChkDesc"
Me.ChkDesc.Size = New System.Drawing.Size(13, 12)
Me.ChkDesc.TabIndex = 37
Me.ChkDesc.UseVisualStyleBackColor = True
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Location = New System.Drawing.Point(7, 176)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(32, 16)
Me.Label7.TabIndex = 36
Me.Label7.Text = "Date"
'
'txtdate
'
Me.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtdate.Location = New System.Drawing.Point(106, 171)
Me.txtdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdate.Name = "txtdate"
Me.txtdate.Size = New System.Drawing.Size(157, 20)
Me.txtdate.TabIndex = 7
'
'rdRefund
'
Me.rdRefund.AutoSize = True
Me.rdRefund.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.rdRefund.Location = New System.Drawing.Point(81, 150)
Me.rdRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdRefund.Name = "rdRefund"
Me.rdRefund.Size = New System.Drawing.Size(13, 12)
Me.rdRefund.TabIndex = 5
Me.rdRefund.TabStop = True
Me.rdRefund.UseVisualStyleBackColor = True
Me.rdRefund.Visible = False
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(7, 204)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(50, 16)
Me.Label6.TabIndex = 32
Me.Label6.Text = "Remarks"
'
'txtRemarks
'
Me.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtRemarks.Location = New System.Drawing.Point(106, 200)
Me.txtRemarks.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtRemarks.Multiline = True
Me.txtRemarks.Name = "txtRemarks"
Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
Me.txtRemarks.Size = New System.Drawing.Size(157, 60)
Me.txtRemarks.TabIndex = 8
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(7, 141)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(95, 16)
Me.Label5.TabIndex = 30
Me.Label5.Text = "Transaction Type"
'
'txtRefund
'
Me.txtRefund.BackColor = System.Drawing.SystemColors.Window
Me.txtRefund.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtRefund.Location = New System.Drawing.Point(106, 146)
Me.txtRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtRefund.Name = "txtRefund"
Me.txtRefund.ReadOnly = True
Me.txtRefund.Size = New System.Drawing.Size(157, 20)
Me.txtRefund.TabIndex = 6
Me.txtRefund.Visible = False
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(7, 117)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(50, 16)
Me.Label4.TabIndex = 28
Me.Label4.Text = "Reversal"
'
'txtReversal
'
Me.txtReversal.BackColor = System.Drawing.SystemColors.Window
Me.txtReversal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtReversal.Enabled = False
Me.txtReversal.Location = New System.Drawing.Point(106, 114)
Me.txtReversal.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtReversal.Name = "txtReversal"
Me.txtReversal.ReadOnly = True
Me.txtReversal.Size = New System.Drawing.Size(157, 20)
Me.txtReversal.TabIndex = 4
'
'txtdesc
'
Me.txtdesc.BackColor = System.Drawing.SystemColors.Window
Me.txtdesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtdesc.Location = New System.Drawing.Point(30, 82)
Me.txtdesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdesc.Multiline = True
Me.txtdesc.Name = "txtdesc"
Me.txtdesc.ReadOnly = True
Me.txtdesc.Size = New System.Drawing.Size(232, 24)
Me.txtdesc.TabIndex = 2
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(7, 48)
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
Me.txtlodgmentAmt.Location = New System.Drawing.Point(106, 50)
Me.txtlodgmentAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtlodgmentAmt.Name = "txtlodgmentAmt"
Me.txtlodgmentAmt.ReadOnly = True
Me.txtlodgmentAmt.Size = New System.Drawing.Size(157, 20)
Me.txtlodgmentAmt.TabIndex = 1
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(7, 271)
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
Me.txtBalance.Location = New System.Drawing.Point(106, 268)
Me.txtBalance.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtBalance.Name = "txtBalance"
Me.txtBalance.ReadOnly = True
Me.txtBalance.Size = New System.Drawing.Size(157, 20)
Me.txtBalance.TabIndex = 9
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(7, 23)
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
Me.txtledgmentID.Location = New System.Drawing.Point(106, 20)
Me.txtledgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtledgmentID.Name = "txtledgmentID"
Me.txtledgmentID.ReadOnly = True
Me.txtledgmentID.Size = New System.Drawing.Size(157, 20)
Me.txtledgmentID.TabIndex = 0
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.btnCancel)
Me.GroupBox2.Controls.Add(Me.btnClose)
Me.GroupBox2.Controls.Add(Me.btnUpdate)
Me.GroupBox2.Controls.Add(Me.btnUploadCSV)
Me.GroupBox2.Location = New System.Drawing.Point(6, 308)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(270, 47)
Me.GroupBox2.TabIndex = 12
Me.GroupBox2.TabStop = False
'
'btnCancel
'
Me.btnCancel.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnCancel.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
Me.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnCancel.Location = New System.Drawing.Point(54, 16)
Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnCancel.Name = "btnCancel"
Me.btnCancel.Size = New System.Drawing.Size(30, 23)
Me.btnCancel.TabIndex = 11
Me.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnCancel.UseVisualStyleBackColor = False
'
'btnClose
'
Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnClose.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
Me.btnClose.Location = New System.Drawing.Point(98, 16)
Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnClose.Name = "btnClose"
Me.btnClose.Size = New System.Drawing.Size(25, 23)
Me.btnClose.TabIndex = 12
Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnClose.UseVisualStyleBackColor = False
'
'btnUpdate
'
Me.btnUpdate.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnUpdate.Location = New System.Drawing.Point(9, 16)
Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(30, 23)
Me.btnUpdate.TabIndex = 10
Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnUpdate.UseVisualStyleBackColor = False
'
'btnUploadCSV
'
Me.btnUploadCSV.Enabled = False
Me.btnUploadCSV.Location = New System.Drawing.Point(129, 13)
Me.btnUploadCSV.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUploadCSV.Name = "btnUploadCSV"
Me.btnUploadCSV.Size = New System.Drawing.Size(141, 28)
Me.btnUploadCSV.TabIndex = 13
Me.btnUploadCSV.Text = "Pick TCF Movement Schedule"
Me.btnUploadCSV.UseVisualStyleBackColor = True
Me.btnUploadCSV.Visible = False
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 200
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'frmRevRef
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.BackColor = System.Drawing.SystemColors.Control
Me.ClientSize = New System.Drawing.Size(287, 356)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmRevRef"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Lodgment Reversal/Refund..."
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.grpSummary.ResumeLayout(False)
Me.grpSummary.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtRefund As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtReversal As System.Windows.Forms.TextBox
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
    Friend WithEvents rdRefund As System.Windows.Forms.RadioButton
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents ChkDesc As System.Windows.Forms.CheckBox
    Friend WithEvents btnUploadCSV As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents rdReversal As System.Windows.Forms.CheckBox
    Friend WithEvents cbPayoutype As System.Windows.Forms.ComboBox
    Friend WithEvents grpSummary As System.Windows.Forms.GroupBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
End Class
