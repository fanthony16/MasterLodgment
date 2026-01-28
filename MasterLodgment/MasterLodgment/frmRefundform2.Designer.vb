<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRefundform2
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRefundform2))
Me.TabControl1 = New System.Windows.Forms.TabControl
Me.TabPage1 = New System.Windows.Forms.TabPage
Me.GroupBox7 = New System.Windows.Forms.GroupBox
Me.btnDelete = New System.Windows.Forms.Button
Me.txtfilename = New System.Windows.Forms.Label
Me.btnImport = New System.Windows.Forms.Button
Me.btnComments = New System.Windows.Forms.Button
Me.cmdPEdit = New System.Windows.Forms.Button
Me.btnGetApproval = New System.Windows.Forms.Button
Me.txtPView = New System.Windows.Forms.Button
Me.btnPTagAll = New System.Windows.Forms.Button
Me.btnPUnTagAll = New System.Windows.Forms.Button
Me.btnNew = New System.Windows.Forms.Button
Me.GroupBox8 = New System.Windows.Forms.GroupBox
Me.lbltotalPending = New System.Windows.Forms.Label
Me.gridPending = New System.Windows.Forms.DataGrid
Me.GroupBox9 = New System.Windows.Forms.GroupBox
Me.lblPartCount = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.lstReasons = New System.Windows.Forms.ListBox
Me.lblAmountRefund = New System.Windows.Forms.Label
Me.lblAmountRecieved = New System.Windows.Forms.Label
Me.lblEmployerName = New System.Windows.Forms.Label
Me.lblLodgmentID = New System.Windows.Forms.Label
Me.lblDate = New System.Windows.Forms.Label
Me.TabPage2 = New System.Windows.Forms.TabPage
Me.GroupBox5 = New System.Windows.Forms.GroupBox
Me.lblAmount = New System.Windows.Forms.Label
Me.Label2 = New System.Windows.Forms.Label
Me.btnCSOApprove = New System.Windows.Forms.Button
Me.btnFINApprove = New System.Windows.Forms.Button
Me.btnRSKApprove = New System.Windows.Forms.Button
Me.btnFADApprove = New System.Windows.Forms.Button
Me.btnFView = New System.Windows.Forms.Button
Me.btnFTagAll = New System.Windows.Forms.Button
Me.btnFUnTagAll = New System.Windows.Forms.Button
Me.btnRetrieve = New System.Windows.Forms.Button
Me.GroupBox6 = New System.Windows.Forms.GroupBox
Me.lbltotalForApproval = New System.Windows.Forms.Label
Me.grid4Approval = New System.Windows.Forms.DataGrid
Me.TabPage3 = New System.Windows.Forms.TabPage
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.btnAView = New System.Windows.Forms.Button
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.lbltotalApproved = New System.Windows.Forms.Label
Me.gridApproved = New System.Windows.Forms.DataGrid
Me.TabPage4 = New System.Windows.Forms.TabPage
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.btnAlView = New System.Windows.Forms.Button
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.lbltotalAll = New System.Windows.Forms.Label
Me.gridAll = New System.Windows.Forms.DataGrid
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.ToolTip2 = New System.Windows.Forms.ToolTip(Me.components)
Me.TabControl1.SuspendLayout()
Me.TabPage1.SuspendLayout()
Me.GroupBox7.SuspendLayout()
Me.GroupBox8.SuspendLayout()
CType(Me.gridPending, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox9.SuspendLayout()
Me.TabPage2.SuspendLayout()
Me.GroupBox5.SuspendLayout()
Me.GroupBox6.SuspendLayout()
CType(Me.grid4Approval, System.ComponentModel.ISupportInitialize).BeginInit()
Me.TabPage3.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.GroupBox4.SuspendLayout()
CType(Me.gridApproved, System.ComponentModel.ISupportInitialize).BeginInit()
Me.TabPage4.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.GroupBox1.SuspendLayout()
CType(Me.gridAll, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'TabControl1
'
Me.TabControl1.Controls.Add(Me.TabPage1)
Me.TabControl1.Controls.Add(Me.TabPage2)
Me.TabControl1.Controls.Add(Me.TabPage3)
Me.TabControl1.Controls.Add(Me.TabPage4)
Me.TabControl1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.TabControl1.Location = New System.Drawing.Point(3, 3)
Me.TabControl1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabControl1.Name = "TabControl1"
Me.TabControl1.SelectedIndex = 0
Me.TabControl1.Size = New System.Drawing.Size(736, 659)
Me.TabControl1.TabIndex = 1
'
'TabPage1
'
Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
Me.TabPage1.Controls.Add(Me.GroupBox7)
Me.TabPage1.Controls.Add(Me.GroupBox8)
Me.TabPage1.Controls.Add(Me.GroupBox9)
Me.TabPage1.Location = New System.Drawing.Point(4, 25)
Me.TabPage1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage1.Name = "TabPage1"
Me.TabPage1.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage1.Size = New System.Drawing.Size(728, 630)
Me.TabPage1.TabIndex = 0
Me.TabPage1.Text = "Pending"
'
'GroupBox7
'
Me.GroupBox7.BackColor = System.Drawing.SystemColors.Control
Me.GroupBox7.Controls.Add(Me.btnDelete)
Me.GroupBox7.Controls.Add(Me.txtfilename)
Me.GroupBox7.Controls.Add(Me.btnImport)
Me.GroupBox7.Controls.Add(Me.btnComments)
Me.GroupBox7.Controls.Add(Me.cmdPEdit)
Me.GroupBox7.Controls.Add(Me.btnGetApproval)
Me.GroupBox7.Controls.Add(Me.txtPView)
Me.GroupBox7.Controls.Add(Me.btnPTagAll)
Me.GroupBox7.Controls.Add(Me.btnPUnTagAll)
Me.GroupBox7.Controls.Add(Me.btnNew)
Me.GroupBox7.Location = New System.Drawing.Point(7, 583)
Me.GroupBox7.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox7.Name = "GroupBox7"
Me.GroupBox7.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox7.Size = New System.Drawing.Size(715, 43)
Me.GroupBox7.TabIndex = 3
Me.GroupBox7.TabStop = False
'
'btnDelete
'
Me.btnDelete.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnDelete.Image = Global.MasterLodgment.My.Resources.Resources.Untitled
Me.btnDelete.Location = New System.Drawing.Point(131, 12)
Me.btnDelete.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnDelete.Name = "btnDelete"
Me.btnDelete.Size = New System.Drawing.Size(27, 26)
Me.btnDelete.TabIndex = 9
Me.btnDelete.UseVisualStyleBackColor = False
'
'txtfilename
'
Me.txtfilename.AutoSize = True
Me.txtfilename.Location = New System.Drawing.Point(580, 17)
Me.txtfilename.Name = "txtfilename"
Me.txtfilename.RightToLeft = System.Windows.Forms.RightToLeft.Yes
Me.txtfilename.Size = New System.Drawing.Size(12, 16)
Me.txtfilename.TabIndex = 8
Me.txtfilename.Text = "."
Me.txtfilename.Visible = False
'
'btnImport
'
Me.btnImport.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnImport.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnImport.Image = Global.MasterLodgment.My.Resources.Resources.UploadIcon
Me.btnImport.Location = New System.Drawing.Point(606, 14)
Me.btnImport.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnImport.Name = "btnImport"
Me.btnImport.Size = New System.Drawing.Size(29, 22)
Me.btnImport.TabIndex = 7
Me.btnImport.UseVisualStyleBackColor = False
'
'btnComments
'
Me.btnComments.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnComments.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnComments.Image = Global.MasterLodgment.My.Resources.Resources.Information_icon
Me.btnComments.Location = New System.Drawing.Point(240, 13)
Me.btnComments.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnComments.Name = "btnComments"
Me.btnComments.Size = New System.Drawing.Size(34, 26)
Me.btnComments.TabIndex = 6
Me.btnComments.UseVisualStyleBackColor = False
Me.btnComments.Visible = False
'
'cmdPEdit
'
Me.cmdPEdit.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.cmdPEdit.Cursor = System.Windows.Forms.Cursors.Hand
Me.cmdPEdit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.cmdPEdit.Image = Global.MasterLodgment.My.Resources.Resources.editicon1
Me.cmdPEdit.Location = New System.Drawing.Point(643, 12)
Me.cmdPEdit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cmdPEdit.Name = "cmdPEdit"
Me.cmdPEdit.Size = New System.Drawing.Size(30, 26)
Me.cmdPEdit.TabIndex = 5
Me.cmdPEdit.UseVisualStyleBackColor = False
'
'btnGetApproval
'
Me.btnGetApproval.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnGetApproval.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnGetApproval.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnGetApproval.Image = Global.MasterLodgment.My.Resources.Resources.getapprovalicon
Me.btnGetApproval.Location = New System.Drawing.Point(91, 12)
Me.btnGetApproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnGetApproval.Name = "btnGetApproval"
Me.btnGetApproval.Size = New System.Drawing.Size(34, 26)
Me.btnGetApproval.TabIndex = 4
Me.btnGetApproval.UseVisualStyleBackColor = False
'
'txtPView
'
Me.txtPView.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.txtPView.Cursor = System.Windows.Forms.Cursors.Hand
Me.txtPView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.txtPView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
Me.txtPView.Location = New System.Drawing.Point(679, 12)
Me.txtPView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtPView.Name = "txtPView"
Me.txtPView.Size = New System.Drawing.Size(30, 26)
Me.txtPView.TabIndex = 3
Me.txtPView.UseVisualStyleBackColor = False
'
'btnPTagAll
'
Me.btnPTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnPTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnPTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnPTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnPTagAll.Location = New System.Drawing.Point(39, 12)
Me.btnPTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnPTagAll.Name = "btnPTagAll"
Me.btnPTagAll.Size = New System.Drawing.Size(20, 20)
Me.btnPTagAll.TabIndex = 2
Me.btnPTagAll.UseVisualStyleBackColor = False
'
'btnPUnTagAll
'
Me.btnPUnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnPUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnPUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnPUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnPUnTagAll.Location = New System.Drawing.Point(65, 12)
Me.btnPUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnPUnTagAll.Name = "btnPUnTagAll"
Me.btnPUnTagAll.Size = New System.Drawing.Size(20, 20)
Me.btnPUnTagAll.TabIndex = 1
Me.btnPUnTagAll.UseVisualStyleBackColor = False
'
'btnNew
'
Me.btnNew.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnNew.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnNew.Image = Global.MasterLodgment.My.Resources.Resources.newicom1
Me.btnNew.Location = New System.Drawing.Point(6, 12)
Me.btnNew.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnNew.Name = "btnNew"
Me.btnNew.Size = New System.Drawing.Size(27, 26)
Me.btnNew.TabIndex = 0
Me.btnNew.UseVisualStyleBackColor = False
Me.btnNew.Visible = False
'
'GroupBox8
'
Me.GroupBox8.Controls.Add(Me.lbltotalPending)
Me.GroupBox8.Controls.Add(Me.gridPending)
Me.GroupBox8.Location = New System.Drawing.Point(5, 1)
Me.GroupBox8.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox8.Name = "GroupBox8"
Me.GroupBox8.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox8.Size = New System.Drawing.Size(718, 583)
Me.GroupBox8.TabIndex = 2
Me.GroupBox8.TabStop = False
'
'lbltotalPending
'
Me.lbltotalPending.AutoSize = True
Me.lbltotalPending.BackColor = System.Drawing.SystemColors.ActiveCaption
Me.lbltotalPending.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lbltotalPending.ForeColor = System.Drawing.SystemColors.Window
Me.lbltotalPending.Location = New System.Drawing.Point(14, 15)
Me.lbltotalPending.Name = "lbltotalPending"
Me.lbltotalPending.Size = New System.Drawing.Size(43, 16)
Me.lbltotalPending.TabIndex = 8
Me.lbltotalPending.Text = "Label2"
Me.lbltotalPending.TextAlign = System.Drawing.ContentAlignment.MiddleRight
'
'gridPending
'
Me.gridPending.BackgroundColor = System.Drawing.SystemColors.Control
Me.gridPending.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.gridPending.DataMember = ""
Me.gridPending.GridLineColor = System.Drawing.SystemColors.ActiveBorder
Me.gridPending.HeaderBackColor = System.Drawing.SystemColors.ActiveCaption
Me.gridPending.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.gridPending.Location = New System.Drawing.Point(6, 14)
Me.gridPending.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.gridPending.Name = "gridPending"
Me.gridPending.Size = New System.Drawing.Size(707, 560)
Me.gridPending.TabIndex = 7
'
'GroupBox9
'
Me.GroupBox9.Controls.Add(Me.lblPartCount)
Me.GroupBox9.Controls.Add(Me.Label1)
Me.GroupBox9.Controls.Add(Me.lstReasons)
Me.GroupBox9.Controls.Add(Me.lblAmountRefund)
Me.GroupBox9.Controls.Add(Me.lblAmountRecieved)
Me.GroupBox9.Controls.Add(Me.lblEmployerName)
Me.GroupBox9.Controls.Add(Me.lblLodgmentID)
Me.GroupBox9.Controls.Add(Me.lblDate)
Me.GroupBox9.Location = New System.Drawing.Point(5, 514)
Me.GroupBox9.Name = "GroupBox9"
Me.GroupBox9.Size = New System.Drawing.Size(718, 26)
Me.GroupBox9.TabIndex = 4
Me.GroupBox9.TabStop = False
'
'lblPartCount
'
Me.lblPartCount.AutoSize = True
Me.lblPartCount.Location = New System.Drawing.Point(322, 106)
Me.lblPartCount.Name = "lblPartCount"
Me.lblPartCount.Size = New System.Drawing.Size(69, 16)
Me.lblPartCount.TabIndex = 7
Me.lblPartCount.Text = "lblPartCount"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(322, 16)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(113, 16)
Me.Label1.TabIndex = 6
Me.Label1.Text = "Reason(s) For Refund"
'
'lstReasons
'
Me.lstReasons.FormattingEnabled = True
Me.lstReasons.ItemHeight = 16
Me.lstReasons.Location = New System.Drawing.Point(441, 16)
Me.lstReasons.Name = "lstReasons"
Me.lstReasons.Size = New System.Drawing.Size(120, 84)
Me.lstReasons.TabIndex = 5
'
'lblAmountRefund
'
Me.lblAmountRefund.AutoSize = True
Me.lblAmountRefund.Location = New System.Drawing.Point(6, 189)
Me.lblAmountRefund.Name = "lblAmountRefund"
Me.lblAmountRefund.Size = New System.Drawing.Size(96, 16)
Me.lblAmountRefund.TabIndex = 4
Me.lblAmountRefund.Text = "Amount to Refund"
'
'lblAmountRecieved
'
Me.lblAmountRecieved.AutoSize = True
Me.lblAmountRecieved.Location = New System.Drawing.Point(6, 144)
Me.lblAmountRecieved.Name = "lblAmountRecieved"
Me.lblAmountRecieved.Size = New System.Drawing.Size(93, 16)
Me.lblAmountRecieved.TabIndex = 3
Me.lblAmountRecieved.Text = "Amount Recieved"
'
'lblEmployerName
'
Me.lblEmployerName.AutoSize = True
Me.lblEmployerName.Location = New System.Drawing.Point(6, 106)
Me.lblEmployerName.Name = "lblEmployerName"
Me.lblEmployerName.Size = New System.Drawing.Size(83, 16)
Me.lblEmployerName.TabIndex = 2
Me.lblEmployerName.Text = "Employer Name"
'
'lblLodgmentID
'
Me.lblLodgmentID.AutoSize = True
Me.lblLodgmentID.Location = New System.Drawing.Point(6, 61)
Me.lblLodgmentID.Name = "lblLodgmentID"
Me.lblLodgmentID.Size = New System.Drawing.Size(71, 16)
Me.lblLodgmentID.TabIndex = 1
Me.lblLodgmentID.Text = "Lodgment ID"
'
'lblDate
'
Me.lblDate.AutoSize = True
Me.lblDate.Location = New System.Drawing.Point(6, 16)
Me.lblDate.Name = "lblDate"
Me.lblDate.Size = New System.Drawing.Size(32, 16)
Me.lblDate.TabIndex = 0
Me.lblDate.Text = "Date"
'
'TabPage2
'
Me.TabPage2.BackColor = System.Drawing.SystemColors.Control
Me.TabPage2.Controls.Add(Me.GroupBox5)
Me.TabPage2.Controls.Add(Me.GroupBox6)
Me.TabPage2.Location = New System.Drawing.Point(4, 25)
Me.TabPage2.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage2.Name = "TabPage2"
Me.TabPage2.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage2.Size = New System.Drawing.Size(728, 630)
Me.TabPage2.TabIndex = 1
Me.TabPage2.Text = "For Approval"
'
'GroupBox5
'
Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
Me.GroupBox5.Controls.Add(Me.lblAmount)
Me.GroupBox5.Controls.Add(Me.Label2)
Me.GroupBox5.Controls.Add(Me.btnCSOApprove)
Me.GroupBox5.Controls.Add(Me.btnFINApprove)
Me.GroupBox5.Controls.Add(Me.btnRSKApprove)
Me.GroupBox5.Controls.Add(Me.btnFADApprove)
Me.GroupBox5.Controls.Add(Me.btnFView)
Me.GroupBox5.Controls.Add(Me.btnFTagAll)
Me.GroupBox5.Controls.Add(Me.btnFUnTagAll)
Me.GroupBox5.Controls.Add(Me.btnRetrieve)
Me.GroupBox5.Location = New System.Drawing.Point(7, 586)
Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Name = "GroupBox5"
Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Size = New System.Drawing.Size(715, 43)
Me.GroupBox5.TabIndex = 3
Me.GroupBox5.TabStop = False
'
'lblAmount
'
Me.lblAmount.AutoSize = True
Me.lblAmount.Location = New System.Drawing.Point(315, 17)
Me.lblAmount.Name = "lblAmount"
Me.lblAmount.Size = New System.Drawing.Size(14, 16)
Me.lblAmount.TabIndex = 9
Me.lblAmount.Text = "0"
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(219, 17)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(96, 16)
Me.Label2.TabIndex = 8
Me.Label2.Text = "Selected Amount :"
'
'btnCSOApprove
'
Me.btnCSOApprove.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnCSOApprove.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnCSOApprove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnCSOApprove.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnCSOApprove.Location = New System.Drawing.Point(96, 12)
Me.btnCSOApprove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnCSOApprove.Name = "btnCSOApprove"
Me.btnCSOApprove.Size = New System.Drawing.Size(30, 26)
Me.btnCSOApprove.TabIndex = 7
Me.btnCSOApprove.UseVisualStyleBackColor = False
'
'btnFINApprove
'
Me.btnFINApprove.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFINApprove.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFINApprove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFINApprove.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnFINApprove.Location = New System.Drawing.Point(96, 12)
Me.btnFINApprove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFINApprove.Name = "btnFINApprove"
Me.btnFINApprove.Size = New System.Drawing.Size(30, 26)
Me.btnFINApprove.TabIndex = 6
Me.btnFINApprove.UseVisualStyleBackColor = False
'
'btnRSKApprove
'
Me.btnRSKApprove.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnRSKApprove.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnRSKApprove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnRSKApprove.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnRSKApprove.Location = New System.Drawing.Point(96, 12)
Me.btnRSKApprove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnRSKApprove.Name = "btnRSKApprove"
Me.btnRSKApprove.Size = New System.Drawing.Size(30, 26)
Me.btnRSKApprove.TabIndex = 5
Me.btnRSKApprove.UseVisualStyleBackColor = False
'
'btnFADApprove
'
Me.btnFADApprove.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFADApprove.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFADApprove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFADApprove.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnFADApprove.Location = New System.Drawing.Point(96, 12)
Me.btnFADApprove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFADApprove.Name = "btnFADApprove"
Me.btnFADApprove.Size = New System.Drawing.Size(30, 26)
Me.btnFADApprove.TabIndex = 4
Me.btnFADApprove.UseVisualStyleBackColor = False
'
'btnFView
'
Me.btnFView.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFView.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
Me.btnFView.Location = New System.Drawing.Point(679, 12)
Me.btnFView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFView.Name = "btnFView"
Me.btnFView.Size = New System.Drawing.Size(29, 26)
Me.btnFView.TabIndex = 3
Me.btnFView.UseVisualStyleBackColor = False
'
'btnFTagAll
'
Me.btnFTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnFTagAll.Location = New System.Drawing.Point(42, 12)
Me.btnFTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFTagAll.Name = "btnFTagAll"
Me.btnFTagAll.Size = New System.Drawing.Size(21, 18)
Me.btnFTagAll.TabIndex = 2
Me.btnFTagAll.UseVisualStyleBackColor = False
'
'btnFUnTagAll
'
Me.btnFUnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnFUnTagAll.Location = New System.Drawing.Point(69, 12)
Me.btnFUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFUnTagAll.Name = "btnFUnTagAll"
Me.btnFUnTagAll.Size = New System.Drawing.Size(21, 18)
Me.btnFUnTagAll.TabIndex = 1
Me.btnFUnTagAll.UseVisualStyleBackColor = False
'
'btnRetrieve
'
Me.btnRetrieve.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnRetrieve.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnRetrieve.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnRetrieve.Image = Global.MasterLodgment.My.Resources.Resources.retrieveicon
Me.btnRetrieve.Location = New System.Drawing.Point(6, 12)
Me.btnRetrieve.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnRetrieve.Name = "btnRetrieve"
Me.btnRetrieve.Size = New System.Drawing.Size(30, 26)
Me.btnRetrieve.TabIndex = 0
Me.btnRetrieve.UseVisualStyleBackColor = False
'
'GroupBox6
'
Me.GroupBox6.Controls.Add(Me.lbltotalForApproval)
Me.GroupBox6.Controls.Add(Me.grid4Approval)
Me.GroupBox6.Location = New System.Drawing.Point(5, -2)
Me.GroupBox6.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox6.Name = "GroupBox6"
Me.GroupBox6.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox6.Size = New System.Drawing.Size(716, 588)
Me.GroupBox6.TabIndex = 2
Me.GroupBox6.TabStop = False
'
'lbltotalForApproval
'
Me.lbltotalForApproval.AutoSize = True
Me.lbltotalForApproval.BackColor = System.Drawing.SystemColors.ActiveCaption
Me.lbltotalForApproval.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lbltotalForApproval.ForeColor = System.Drawing.SystemColors.Window
Me.lbltotalForApproval.Location = New System.Drawing.Point(15, 15)
Me.lbltotalForApproval.Name = "lbltotalForApproval"
Me.lbltotalForApproval.Size = New System.Drawing.Size(43, 16)
Me.lbltotalForApproval.TabIndex = 9
Me.lbltotalForApproval.Text = "Label3"
'
'grid4Approval
'
Me.grid4Approval.BackgroundColor = System.Drawing.SystemColors.Control
Me.grid4Approval.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.grid4Approval.DataMember = ""
Me.grid4Approval.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.grid4Approval.Location = New System.Drawing.Point(6, 14)
Me.grid4Approval.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.grid4Approval.Name = "grid4Approval"
Me.grid4Approval.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaption
Me.grid4Approval.Size = New System.Drawing.Size(704, 569)
Me.grid4Approval.TabIndex = 7
'
'TabPage3
'
Me.TabPage3.BackColor = System.Drawing.SystemColors.Control
Me.TabPage3.Controls.Add(Me.GroupBox3)
Me.TabPage3.Controls.Add(Me.GroupBox4)
Me.TabPage3.Location = New System.Drawing.Point(4, 25)
Me.TabPage3.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage3.Name = "TabPage3"
Me.TabPage3.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage3.Size = New System.Drawing.Size(728, 630)
Me.TabPage3.TabIndex = 2
Me.TabPage3.Text = "Approved"
'
'GroupBox3
'
Me.GroupBox3.BackColor = System.Drawing.SystemColors.Control
Me.GroupBox3.Controls.Add(Me.btnAView)
Me.GroupBox3.Location = New System.Drawing.Point(7, 586)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(715, 43)
Me.GroupBox3.TabIndex = 3
Me.GroupBox3.TabStop = False
'
'btnAView
'
Me.btnAView.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnAView.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnAView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnAView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
Me.btnAView.Location = New System.Drawing.Point(685, 11)
Me.btnAView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnAView.Name = "btnAView"
Me.btnAView.Size = New System.Drawing.Size(26, 24)
Me.btnAView.TabIndex = 3
Me.btnAView.UseVisualStyleBackColor = False
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.lbltotalApproved)
Me.GroupBox4.Controls.Add(Me.gridApproved)
Me.GroupBox4.Location = New System.Drawing.Point(5, -1)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(717, 587)
Me.GroupBox4.TabIndex = 2
Me.GroupBox4.TabStop = False
'
'lbltotalApproved
'
Me.lbltotalApproved.AutoSize = True
Me.lbltotalApproved.BackColor = System.Drawing.SystemColors.ActiveCaption
Me.lbltotalApproved.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lbltotalApproved.ForeColor = System.Drawing.SystemColors.Window
Me.lbltotalApproved.Location = New System.Drawing.Point(14, 15)
Me.lbltotalApproved.Name = "lbltotalApproved"
Me.lbltotalApproved.Size = New System.Drawing.Size(43, 16)
Me.lbltotalApproved.TabIndex = 9
Me.lbltotalApproved.Text = "Label4"
'
'gridApproved
'
Me.gridApproved.BackgroundColor = System.Drawing.SystemColors.Control
Me.gridApproved.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.gridApproved.DataMember = ""
Me.gridApproved.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.gridApproved.Location = New System.Drawing.Point(6, 14)
Me.gridApproved.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.gridApproved.Name = "gridApproved"
Me.gridApproved.Size = New System.Drawing.Size(707, 567)
Me.gridApproved.TabIndex = 7
'
'TabPage4
'
Me.TabPage4.BackColor = System.Drawing.SystemColors.Control
Me.TabPage4.Controls.Add(Me.GroupBox2)
Me.TabPage4.Controls.Add(Me.GroupBox1)
Me.TabPage4.Location = New System.Drawing.Point(4, 25)
Me.TabPage4.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage4.Name = "TabPage4"
Me.TabPage4.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage4.Size = New System.Drawing.Size(728, 630)
Me.TabPage4.TabIndex = 3
Me.TabPage4.Text = "All"
'
'GroupBox2
'
Me.GroupBox2.BackColor = System.Drawing.SystemColors.Control
Me.GroupBox2.Controls.Add(Me.btnAlView)
Me.GroupBox2.Location = New System.Drawing.Point(6, 582)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(715, 43)
Me.GroupBox2.TabIndex = 1
Me.GroupBox2.TabStop = False
'
'btnAlView
'
Me.btnAlView.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnAlView.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnAlView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnAlView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
Me.btnAlView.Location = New System.Drawing.Point(681, 12)
Me.btnAlView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnAlView.Name = "btnAlView"
Me.btnAlView.Size = New System.Drawing.Size(28, 26)
Me.btnAlView.TabIndex = 3
Me.btnAlView.UseVisualStyleBackColor = False
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.lbltotalAll)
Me.GroupBox1.Controls.Add(Me.gridAll)
Me.GroupBox1.Location = New System.Drawing.Point(5, 0)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(717, 582)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'lbltotalAll
'
Me.lbltotalAll.AutoSize = True
Me.lbltotalAll.BackColor = System.Drawing.SystemColors.ActiveCaption
Me.lbltotalAll.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lbltotalAll.ForeColor = System.Drawing.SystemColors.Window
Me.lbltotalAll.Location = New System.Drawing.Point(15, 15)
Me.lbltotalAll.Name = "lbltotalAll"
Me.lbltotalAll.Size = New System.Drawing.Size(43, 16)
Me.lbltotalAll.TabIndex = 9
Me.lbltotalAll.Text = "Label5"
'
'gridAll
'
Me.gridAll.BackgroundColor = System.Drawing.SystemColors.Control
Me.gridAll.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.gridAll.DataMember = ""
Me.gridAll.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.gridAll.Location = New System.Drawing.Point(5, 14)
Me.gridAll.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.gridAll.Name = "gridAll"
Me.gridAll.Size = New System.Drawing.Size(707, 562)
Me.gridAll.TabIndex = 7
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 200
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'ToolTip2
'
Me.ToolTip2.AutomaticDelay = 200
Me.ToolTip2.AutoPopDelay = 5000
Me.ToolTip2.InitialDelay = 100
Me.ToolTip2.IsBalloon = True
Me.ToolTip2.ReshowDelay = 10
Me.ToolTip2.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'frmRefundform2
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(740, 663)
Me.Controls.Add(Me.TabControl1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmRefundform2"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Logdment Refund Authorisation"
Me.TabControl1.ResumeLayout(False)
Me.TabPage1.ResumeLayout(False)
Me.GroupBox7.ResumeLayout(False)
Me.GroupBox7.PerformLayout()
Me.GroupBox8.ResumeLayout(False)
Me.GroupBox8.PerformLayout()
CType(Me.gridPending, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox9.ResumeLayout(False)
Me.GroupBox9.PerformLayout()
Me.TabPage2.ResumeLayout(False)
Me.GroupBox5.ResumeLayout(False)
Me.GroupBox5.PerformLayout()
Me.GroupBox6.ResumeLayout(False)
Me.GroupBox6.PerformLayout()
CType(Me.grid4Approval, System.ComponentModel.ISupportInitialize).EndInit()
Me.TabPage3.ResumeLayout(False)
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox4.ResumeLayout(False)
Me.GroupBox4.PerformLayout()
CType(Me.gridApproved, System.ComponentModel.ISupportInitialize).EndInit()
Me.TabPage4.ResumeLayout(False)
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
CType(Me.gridAll, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents gridPending As System.Windows.Forms.DataGrid
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnFADApprove As System.Windows.Forms.Button
    Friend WithEvents btnFView As System.Windows.Forms.Button
    Friend WithEvents btnFTagAll As System.Windows.Forms.Button
    Friend WithEvents btnFUnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnRetrieve As System.Windows.Forms.Button
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents grid4Approval As System.Windows.Forms.DataGrid
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnAView As System.Windows.Forms.Button
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents gridApproved As System.Windows.Forms.DataGrid
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnAlView As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents gridAll As System.Windows.Forms.DataGrid
    Friend WithEvents btnCSOApprove As System.Windows.Forms.Button
    Friend WithEvents btnFINApprove As System.Windows.Forms.Button
    Friend WithEvents btnRSKApprove As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ToolTip2 As System.Windows.Forms.ToolTip
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents lblAmountRecieved As System.Windows.Forms.Label
    Friend WithEvents lblEmployerName As System.Windows.Forms.Label
    Friend WithEvents lblLodgmentID As System.Windows.Forms.Label
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents lblAmountRefund As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lstReasons As System.Windows.Forms.ListBox
    Friend WithEvents lblPartCount As System.Windows.Forms.Label
    Friend WithEvents lbltotalPending As System.Windows.Forms.Label
    Friend WithEvents lbltotalForApproval As System.Windows.Forms.Label
    Friend WithEvents lbltotalApproved As System.Windows.Forms.Label
    Friend WithEvents lbltotalAll As System.Windows.Forms.Label
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents txtfilename As System.Windows.Forms.Label
    Friend WithEvents btnImport As System.Windows.Forms.Button
    Friend WithEvents btnComments As System.Windows.Forms.Button
    Friend WithEvents cmdPEdit As System.Windows.Forms.Button
    Friend WithEvents btnGetApproval As System.Windows.Forms.Button
    Friend WithEvents txtPView As System.Windows.Forms.Button
    Friend WithEvents btnPTagAll As System.Windows.Forms.Button
    Friend WithEvents btnPUnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnNew As System.Windows.Forms.Button
End Class
