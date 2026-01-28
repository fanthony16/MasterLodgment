<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRefundform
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
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.txtValueDate = New System.Windows.Forms.DateTimePicker
Me.Label12 = New System.Windows.Forms.Label
Me.Label11 = New System.Windows.Forms.Label
Me.btnFile = New System.Windows.Forms.Button
Me.txtFile = New System.Windows.Forms.TextBox
Me.lblClientID = New System.Windows.Forms.Label
Me.btnSearch = New System.Windows.Forms.Button
Me.Label9 = New System.Windows.Forms.Label
Me.txtLodgmentID = New System.Windows.Forms.TextBox
Me.lblSelID = New System.Windows.Forms.Label
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.lnkFirst = New System.Windows.Forms.LinkLabel
Me.lnkLast = New System.Windows.Forms.LinkLabel
Me.lnkNext = New System.Windows.Forms.LinkLabel
Me.lnkBack = New System.Windows.Forms.LinkLabel
Me.btnCSOApprove = New System.Windows.Forms.Button
Me.cmdClose = New System.Windows.Forms.Button
Me.cmdCancel = New System.Windows.Forms.Button
Me.cmdPrint = New System.Windows.Forms.Button
Me.cmdSave = New System.Windows.Forms.Button
Me.Label5 = New System.Windows.Forms.Label
Me.txtReqOfficer = New System.Windows.Forms.TextBox
Me.Label8 = New System.Windows.Forms.Label
Me.txtOtherComments = New System.Windows.Forms.TextBox
Me.Label7 = New System.Windows.Forms.Label
Me.txtIntOfficer = New System.Windows.Forms.TextBox
Me.Label6 = New System.Windows.Forms.Label
Me.cbDepartment = New System.Windows.Forms.ComboBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtPartCount = New System.Windows.Forms.TextBox
Me.Label3 = New System.Windows.Forms.Label
Me.txtReasons = New System.Windows.Forms.TextBox
Me.Label2 = New System.Windows.Forms.Label
Me.txtAmtRefunded = New System.Windows.Forms.TextBox
Me.Label10 = New System.Windows.Forms.Label
Me.txtAmtRecieved = New System.Windows.Forms.TextBox
Me.Label61 = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.txtDate = New System.Windows.Forms.DateTimePicker
Me.txtEmployerName = New System.Windows.Forms.TextBox
Me.cbEmployers = New System.Windows.Forms.ComboBox
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.gridRefund = New System.Windows.Forms.DataGrid
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.chkRSKapproval = New System.Windows.Forms.CheckBox
Me.chkCOOapproval = New System.Windows.Forms.CheckBox
Me.chkFINapproval = New System.Windows.Forms.CheckBox
Me.chkFADapproval = New System.Windows.Forms.CheckBox
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.GroupBox1.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.GroupBox2.SuspendLayout()
CType(Me.gridRefund, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox4.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.txtValueDate)
Me.GroupBox1.Controls.Add(Me.Label12)
Me.GroupBox1.Controls.Add(Me.Label11)
Me.GroupBox1.Controls.Add(Me.btnFile)
Me.GroupBox1.Controls.Add(Me.txtFile)
Me.GroupBox1.Controls.Add(Me.lblClientID)
Me.GroupBox1.Controls.Add(Me.btnSearch)
Me.GroupBox1.Controls.Add(Me.Label9)
Me.GroupBox1.Controls.Add(Me.txtLodgmentID)
Me.GroupBox1.Controls.Add(Me.lblSelID)
Me.GroupBox1.Controls.Add(Me.GroupBox3)
Me.GroupBox1.Controls.Add(Me.Label5)
Me.GroupBox1.Controls.Add(Me.txtReqOfficer)
Me.GroupBox1.Controls.Add(Me.Label8)
Me.GroupBox1.Controls.Add(Me.txtOtherComments)
Me.GroupBox1.Controls.Add(Me.Label7)
Me.GroupBox1.Controls.Add(Me.txtIntOfficer)
Me.GroupBox1.Controls.Add(Me.Label6)
Me.GroupBox1.Controls.Add(Me.cbDepartment)
Me.GroupBox1.Controls.Add(Me.Label4)
Me.GroupBox1.Controls.Add(Me.txtPartCount)
Me.GroupBox1.Controls.Add(Me.Label3)
Me.GroupBox1.Controls.Add(Me.txtReasons)
Me.GroupBox1.Controls.Add(Me.Label2)
Me.GroupBox1.Controls.Add(Me.txtAmtRefunded)
Me.GroupBox1.Controls.Add(Me.Label10)
Me.GroupBox1.Controls.Add(Me.txtAmtRecieved)
Me.GroupBox1.Controls.Add(Me.Label61)
Me.GroupBox1.Controls.Add(Me.Label1)
Me.GroupBox1.Controls.Add(Me.txtDate)
Me.GroupBox1.Controls.Add(Me.txtEmployerName)
Me.GroupBox1.Controls.Add(Me.cbEmployers)
Me.GroupBox1.Location = New System.Drawing.Point(4, -4)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(374, 468)
Me.GroupBox1.TabIndex = 210
Me.GroupBox1.TabStop = False
'
'txtValueDate
'
Me.txtValueDate.Enabled = False
Me.txtValueDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtValueDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtValueDate.Location = New System.Drawing.Point(134, 63)
Me.txtValueDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtValueDate.Name = "txtValueDate"
Me.txtValueDate.Size = New System.Drawing.Size(120, 20)
Me.txtValueDate.TabIndex = 241
'
'Label12
'
Me.Label12.AutoSize = True
Me.Label12.Location = New System.Drawing.Point(6, 63)
Me.Label12.Name = "Label12"
Me.Label12.Size = New System.Drawing.Size(62, 16)
Me.Label12.TabIndex = 240
Me.Label12.Text = "Value Date"
'
'Label11
'
Me.Label11.AutoSize = True
Me.Label11.Location = New System.Drawing.Point(36, 388)
Me.Label11.Name = "Label11"
Me.Label11.Size = New System.Drawing.Size(92, 16)
Me.Label11.TabIndex = 238
Me.Label11.Text = "PIN File Location"
Me.Label11.Visible = False
'
'btnFile
'
Me.btnFile.Location = New System.Drawing.Point(338, 388)
Me.btnFile.Name = "btnFile"
Me.btnFile.Size = New System.Drawing.Size(30, 23)
Me.btnFile.TabIndex = 13
Me.btnFile.Text = "..."
Me.btnFile.UseVisualStyleBackColor = True
Me.btnFile.Visible = False
'
'txtFile
'
Me.txtFile.Enabled = False
Me.txtFile.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtFile.Location = New System.Drawing.Point(134, 389)
Me.txtFile.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtFile.Name = "txtFile"
Me.txtFile.Size = New System.Drawing.Size(202, 20)
Me.txtFile.TabIndex = 237
Me.txtFile.Visible = False
'
'lblClientID
'
Me.lblClientID.AutoSize = True
Me.lblClientID.Location = New System.Drawing.Point(255, 20)
Me.lblClientID.Name = "lblClientID"
Me.lblClientID.Size = New System.Drawing.Size(14, 16)
Me.lblClientID.TabIndex = 236
Me.lblClientID.Text = "0"
Me.lblClientID.Visible = False
'
'btnSearch
'
Me.btnSearch.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlText
Me.btnSearch.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSearch.Location = New System.Drawing.Point(233, 40)
Me.btnSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnSearch.Name = "btnSearch"
Me.btnSearch.Size = New System.Drawing.Size(24, 21)
Me.btnSearch.TabIndex = 1
Me.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnSearch.UseVisualStyleBackColor = False
'
'Label9
'
Me.Label9.AutoSize = True
Me.Label9.Location = New System.Drawing.Point(6, 40)
Me.Label9.Name = "Label9"
Me.Label9.Size = New System.Drawing.Size(116, 16)
Me.Label9.TabIndex = 234
Me.Label9.Text = "Select the Lodgement"
'
'txtLodgmentID
'
Me.txtLodgmentID.Enabled = False
Me.txtLodgmentID.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtLodgmentID.Location = New System.Drawing.Point(134, 40)
Me.txtLodgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLodgmentID.Name = "txtLodgmentID"
Me.txtLodgmentID.Size = New System.Drawing.Size(101, 20)
Me.txtLodgmentID.TabIndex = 2
'
'lblSelID
'
Me.lblSelID.AutoSize = True
Me.lblSelID.Location = New System.Drawing.Point(111, 20)
Me.lblSelID.Name = "lblSelID"
Me.lblSelID.Size = New System.Drawing.Size(14, 16)
Me.lblSelID.TabIndex = 231
Me.lblSelID.Text = "0"
Me.lblSelID.Visible = False
'
'GroupBox3
'
Me.GroupBox3.Controls.Add(Me.lnkFirst)
Me.GroupBox3.Controls.Add(Me.lnkLast)
Me.GroupBox3.Controls.Add(Me.lnkNext)
Me.GroupBox3.Controls.Add(Me.lnkBack)
Me.GroupBox3.Controls.Add(Me.btnCSOApprove)
Me.GroupBox3.Controls.Add(Me.cmdClose)
Me.GroupBox3.Controls.Add(Me.cmdCancel)
Me.GroupBox3.Controls.Add(Me.cmdPrint)
Me.GroupBox3.Controls.Add(Me.cmdSave)
Me.GroupBox3.Location = New System.Drawing.Point(8, 421)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(360, 42)
Me.GroupBox3.TabIndex = 230
Me.GroupBox3.TabStop = False
'
'lnkFirst
'
Me.lnkFirst.AutoSize = True
Me.lnkFirst.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lnkFirst.Location = New System.Drawing.Point(5, 9)
Me.lnkFirst.Name = "lnkFirst"
Me.lnkFirst.Size = New System.Drawing.Size(28, 22)
Me.lnkFirst.TabIndex = 12
Me.lnkFirst.TabStop = True
Me.lnkFirst.Text = "<<"
'
'lnkLast
'
Me.lnkLast.AutoSize = True
Me.lnkLast.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lnkLast.Location = New System.Drawing.Point(81, 9)
Me.lnkLast.Name = "lnkLast"
Me.lnkLast.Size = New System.Drawing.Size(28, 22)
Me.lnkLast.TabIndex = 11
Me.lnkLast.TabStop = True
Me.lnkLast.Text = ">>"
'
'lnkNext
'
Me.lnkNext.AutoSize = True
Me.lnkNext.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lnkNext.Location = New System.Drawing.Point(58, 9)
Me.lnkNext.Name = "lnkNext"
Me.lnkNext.Size = New System.Drawing.Size(19, 22)
Me.lnkNext.TabIndex = 10
Me.lnkNext.TabStop = True
Me.lnkNext.Text = ">"
'
'lnkBack
'
Me.lnkBack.AutoSize = True
Me.lnkBack.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lnkBack.Location = New System.Drawing.Point(35, 9)
Me.lnkBack.Name = "lnkBack"
Me.lnkBack.Size = New System.Drawing.Size(19, 22)
Me.lnkBack.TabIndex = 9
Me.lnkBack.TabStop = True
Me.lnkBack.Text = "<"
'
'btnCSOApprove
'
Me.btnCSOApprove.BackColor = System.Drawing.SystemColors.Control
Me.btnCSOApprove.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnCSOApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnCSOApprove.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnCSOApprove.Location = New System.Drawing.Point(250, 14)
Me.btnCSOApprove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnCSOApprove.Name = "btnCSOApprove"
Me.btnCSOApprove.Size = New System.Drawing.Size(28, 24)
Me.btnCSOApprove.TabIndex = 8
Me.btnCSOApprove.UseVisualStyleBackColor = False
'
'cmdClose
'
Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
Me.cmdClose.Cursor = System.Windows.Forms.Cursors.Hand
Me.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.cmdClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
Me.cmdClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.cmdClose.Location = New System.Drawing.Point(325, 13)
Me.cmdClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cmdClose.Name = "cmdClose"
Me.cmdClose.Size = New System.Drawing.Size(28, 24)
Me.cmdClose.TabIndex = 3
Me.cmdClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.cmdClose.UseVisualStyleBackColor = False
'
'cmdCancel
'
Me.cmdCancel.BackColor = System.Drawing.SystemColors.Control
Me.cmdCancel.Cursor = System.Windows.Forms.Cursors.Hand
Me.cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.cmdCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
Me.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.cmdCancel.Location = New System.Drawing.Point(300, 13)
Me.cmdCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cmdCancel.Name = "cmdCancel"
Me.cmdCancel.Size = New System.Drawing.Size(28, 24)
Me.cmdCancel.TabIndex = 2
Me.cmdCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.cmdCancel.UseVisualStyleBackColor = False
'
'cmdPrint
'
Me.cmdPrint.BackColor = System.Drawing.SystemColors.Control
Me.cmdPrint.Cursor = System.Windows.Forms.Cursors.Hand
Me.cmdPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.cmdPrint.Image = Global.MasterLodgment.My.Resources.Resources.Printer
Me.cmdPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.cmdPrint.Location = New System.Drawing.Point(223, 13)
Me.cmdPrint.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cmdPrint.Name = "cmdPrint"
Me.cmdPrint.Size = New System.Drawing.Size(28, 24)
Me.cmdPrint.TabIndex = 1
Me.cmdPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.cmdPrint.UseVisualStyleBackColor = False
'
'cmdSave
'
Me.cmdSave.BackColor = System.Drawing.SystemColors.Control
Me.cmdSave.Cursor = System.Windows.Forms.Cursors.Hand
Me.cmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.cmdSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.cmdSave.Location = New System.Drawing.Point(275, 13)
Me.cmdSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cmdSave.Name = "cmdSave"
Me.cmdSave.Size = New System.Drawing.Size(28, 24)
Me.cmdSave.TabIndex = 0
Me.cmdSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.cmdSave.UseVisualStyleBackColor = False
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(7, 285)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(102, 16)
Me.Label5.TabIndex = 229
Me.Label5.Text = "Requesting Officer"
'
'txtReqOfficer
'
Me.txtReqOfficer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtReqOfficer.Location = New System.Drawing.Point(135, 286)
Me.txtReqOfficer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtReqOfficer.Name = "txtReqOfficer"
Me.txtReqOfficer.Size = New System.Drawing.Size(234, 20)
Me.txtReqOfficer.TabIndex = 9
'
'Label8
'
Me.Label8.AutoSize = True
Me.Label8.Location = New System.Drawing.Point(7, 330)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(92, 16)
Me.Label8.TabIndex = 227
Me.Label8.Text = "Other Comments"
'
'txtOtherComments
'
Me.txtOtherComments.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtOtherComments.Location = New System.Drawing.Point(134, 332)
Me.txtOtherComments.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtOtherComments.Multiline = True
Me.txtOtherComments.Name = "txtOtherComments"
Me.txtOtherComments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
Me.txtOtherComments.Size = New System.Drawing.Size(234, 49)
Me.txtOtherComments.TabIndex = 11
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Location = New System.Drawing.Point(7, 308)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(127, 16)
Me.Label7.TabIndex = 225
Me.Label7.Text = "Internal Control Officer"
'
'txtIntOfficer
'
Me.txtIntOfficer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtIntOfficer.Location = New System.Drawing.Point(135, 309)
Me.txtIntOfficer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtIntOfficer.Name = "txtIntOfficer"
Me.txtIntOfficer.Size = New System.Drawing.Size(234, 20)
Me.txtIntOfficer.TabIndex = 10
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(6, 252)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(128, 16)
Me.Label6.TabIndex = 223
Me.Label6.Text = "Originating Department"
'
'cbDepartment
'
Me.cbDepartment.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.cbDepartment.FormattingEnabled = True
Me.cbDepartment.Location = New System.Drawing.Point(134, 259)
Me.cbDepartment.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cbDepartment.Name = "cbDepartment"
Me.cbDepartment.Size = New System.Drawing.Size(234, 24)
Me.cbDepartment.TabIndex = 8
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(7, 231)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(124, 16)
Me.Label4.TabIndex = 221
Me.Label4.Text = "Number of Participants"
'
'txtPartCount
'
Me.txtPartCount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtPartCount.Location = New System.Drawing.Point(135, 235)
Me.txtPartCount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtPartCount.Name = "txtPartCount"
Me.txtPartCount.Size = New System.Drawing.Size(234, 20)
Me.txtPartCount.TabIndex = 7
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(6, 171)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(113, 16)
Me.Label3.TabIndex = 219
Me.Label3.Text = "Reason(s) For Refund"
'
'txtReasons
'
Me.txtReasons.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtReasons.Location = New System.Drawing.Point(134, 168)
Me.txtReasons.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtReasons.Multiline = True
Me.txtReasons.Name = "txtReasons"
Me.txtReasons.ScrollBars = System.Windows.Forms.ScrollBars.Both
Me.txtReasons.Size = New System.Drawing.Size(234, 63)
Me.txtReasons.TabIndex = 6
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(6, 141)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(123, 16)
Me.Label2.TabIndex = 217
Me.Label2.Text = "Amount to Be Refunded"
'
'txtAmtRefunded
'
Me.txtAmtRefunded.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtAmtRefunded.Location = New System.Drawing.Point(134, 143)
Me.txtAmtRefunded.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtAmtRefunded.Name = "txtAmtRefunded"
Me.txtAmtRefunded.Size = New System.Drawing.Size(234, 20)
Me.txtAmtRefunded.TabIndex = 5
'
'Label10
'
Me.Label10.AutoSize = True
Me.Label10.Location = New System.Drawing.Point(6, 116)
Me.Label10.Name = "Label10"
Me.Label10.Size = New System.Drawing.Size(93, 16)
Me.Label10.TabIndex = 215
Me.Label10.Text = "Amount Recieved"
'
'txtAmtRecieved
'
Me.txtAmtRecieved.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtAmtRecieved.Location = New System.Drawing.Point(134, 116)
Me.txtAmtRecieved.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtAmtRecieved.Name = "txtAmtRecieved"
Me.txtAmtRecieved.Size = New System.Drawing.Size(234, 20)
Me.txtAmtRecieved.TabIndex = 4
'
'Label61
'
Me.Label61.AutoSize = True
Me.Label61.Location = New System.Drawing.Point(6, 89)
Me.Label61.Name = "Label61"
Me.Label61.Size = New System.Drawing.Size(83, 16)
Me.Label61.TabIndex = 213
Me.Label61.Text = "Employer Name"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(6, 16)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(82, 16)
Me.Label1.TabIndex = 211
Me.Label1.Text = "Date of Refund"
'
'txtDate
'
Me.txtDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtDate.Location = New System.Drawing.Point(134, 16)
Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtDate.Name = "txtDate"
Me.txtDate.Size = New System.Drawing.Size(120, 20)
Me.txtDate.TabIndex = 0
'
'txtEmployerName
'
Me.txtEmployerName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtEmployerName.Location = New System.Drawing.Point(134, 89)
Me.txtEmployerName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEmployerName.Name = "txtEmployerName"
Me.txtEmployerName.Size = New System.Drawing.Size(234, 20)
Me.txtEmployerName.TabIndex = 3
'
'cbEmployers
'
Me.cbEmployers.FormattingEnabled = True
Me.cbEmployers.Location = New System.Drawing.Point(135, 88)
Me.cbEmployers.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cbEmployers.Name = "cbEmployers"
Me.cbEmployers.Size = New System.Drawing.Size(225, 24)
Me.cbEmployers.TabIndex = 212
Me.cbEmployers.Visible = False
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.gridRefund)
Me.GroupBox2.Location = New System.Drawing.Point(383, -4)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(251, 341)
Me.GroupBox2.TabIndex = 211
Me.GroupBox2.TabStop = False
'
'gridRefund
'
Me.gridRefund.DataMember = ""
Me.gridRefund.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.gridRefund.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.gridRefund.Location = New System.Drawing.Point(6, 15)
Me.gridRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.gridRefund.Name = "gridRefund"
Me.gridRefund.Size = New System.Drawing.Size(242, 318)
Me.gridRefund.TabIndex = 2
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.chkRSKapproval)
Me.GroupBox4.Controls.Add(Me.chkCOOapproval)
Me.GroupBox4.Controls.Add(Me.chkFINapproval)
Me.GroupBox4.Controls.Add(Me.chkFADapproval)
Me.GroupBox4.Location = New System.Drawing.Point(383, 336)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(249, 128)
Me.GroupBox4.TabIndex = 212
Me.GroupBox4.TabStop = False
'
'chkRSKapproval
'
Me.chkRSKapproval.AutoSize = True
Me.chkRSKapproval.Enabled = False
Me.chkRSKapproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.chkRSKapproval.Location = New System.Drawing.Point(5, 55)
Me.chkRSKapproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkRSKapproval.Name = "chkRSKapproval"
Me.chkRSKapproval.Size = New System.Drawing.Size(208, 20)
Me.chkRSKapproval.TabIndex = 3
Me.chkRSKapproval.Text = "Head, Risk & Internal Control Approval"
Me.chkRSKapproval.UseVisualStyleBackColor = True
'
'chkCOOapproval
'
Me.chkCOOapproval.AutoSize = True
Me.chkCOOapproval.Enabled = False
Me.chkCOOapproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.chkCOOapproval.Location = New System.Drawing.Point(5, 93)
Me.chkCOOapproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkCOOapproval.Name = "chkCOOapproval"
Me.chkCOOapproval.Size = New System.Drawing.Size(189, 20)
Me.chkCOOapproval.TabIndex = 2
Me.chkCOOapproval.Text = "Chief Operating Officer Approval"
Me.chkCOOapproval.UseVisualStyleBackColor = True
Me.chkCOOapproval.Visible = False
'
'chkFINapproval
'
Me.chkFINapproval.AutoSize = True
Me.chkFINapproval.Enabled = False
Me.chkFINapproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.chkFINapproval.Location = New System.Drawing.Point(5, 93)
Me.chkFINapproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkFINapproval.Name = "chkFINapproval"
Me.chkFINapproval.Size = New System.Drawing.Size(150, 20)
Me.chkFINapproval.TabIndex = 1
Me.chkFINapproval.Text = "Head of Finance Approval"
Me.chkFINapproval.UseVisualStyleBackColor = True
'
'chkFADapproval
'
Me.chkFADapproval.AutoSize = True
Me.chkFADapproval.Enabled = False
Me.chkFADapproval.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.chkFADapproval.Location = New System.Drawing.Point(5, 18)
Me.chkFADapproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.chkFADapproval.Name = "chkFADapproval"
Me.chkFADapproval.Size = New System.Drawing.Size(158, 20)
Me.chkFADapproval.TabIndex = 0
Me.chkFADapproval.Text = "Head, Fund Admin Approval"
Me.chkFADapproval.UseVisualStyleBackColor = True
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 200
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'frmRefundform
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(637, 468)
Me.Controls.Add(Me.GroupBox4)
Me.Controls.Add(Me.GroupBox2)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmRefundform"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Refund Authorisation Form"
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
CType(Me.gridRefund, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox4.ResumeLayout(False)
Me.GroupBox4.PerformLayout()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtReqOfficer As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtOtherComments As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtIntOfficer As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cbDepartment As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPartCount As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtReasons As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtAmtRefunded As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtAmtRecieved As System.Windows.Forms.TextBox
    Friend WithEvents Label61 As System.Windows.Forms.Label
    Friend WithEvents cbEmployers As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents gridRefund As System.Windows.Forms.DataGrid
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents cmdPrint As System.Windows.Forms.Button
    Friend WithEvents cmdSave As System.Windows.Forms.Button
    Friend WithEvents lblSelID As System.Windows.Forms.Label
    Friend WithEvents txtLodgmentID As System.Windows.Forms.TextBox
    Friend WithEvents txtEmployerName As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents chkRSKapproval As System.Windows.Forms.CheckBox
    Friend WithEvents chkCOOapproval As System.Windows.Forms.CheckBox
    Friend WithEvents chkFINapproval As System.Windows.Forms.CheckBox
    Friend WithEvents chkFADapproval As System.Windows.Forms.CheckBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents btnCSOApprove As System.Windows.Forms.Button
    Friend WithEvents lnkFirst As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkLast As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkNext As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkBack As System.Windows.Forms.LinkLabel
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents btnFile As System.Windows.Forms.Button
    Friend WithEvents txtFile As System.Windows.Forms.TextBox
    Friend WithEvents txtValueDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label12 As System.Windows.Forms.Label
End Class
