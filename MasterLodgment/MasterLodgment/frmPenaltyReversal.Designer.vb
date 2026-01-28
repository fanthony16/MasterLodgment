<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPenaltyReversal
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
Me.TabControl1 = New System.Windows.Forms.TabControl
Me.TabPage1 = New System.Windows.Forms.TabPage
Me.Panel2 = New System.Windows.Forms.Panel
Me.Panel3 = New System.Windows.Forms.Panel
Me.Panel5 = New System.Windows.Forms.Panel
Me.gridPending = New System.Windows.Forms.DataGridView
Me.Splitter3 = New System.Windows.Forms.Splitter
Me.Panel4 = New System.Windows.Forms.Panel
Me.btnGetApproval = New System.Windows.Forms.Button
Me.btnSelect = New System.Windows.Forms.Button
Me.btnDeSelect = New System.Windows.Forms.Button
Me.btnNew = New System.Windows.Forms.Button
Me.btnDelete = New System.Windows.Forms.Button
Me.Splitter2 = New System.Windows.Forms.Splitter
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel1 = New System.Windows.Forms.Panel
Me.grpNewEntry = New System.Windows.Forms.GroupBox
Me.btnFind = New System.Windows.Forms.Button
Me.btnSave = New System.Windows.Forms.Button
Me.txtComments = New System.Windows.Forms.TextBox
Me.Label8 = New System.Windows.Forms.Label
Me.Label6 = New System.Windows.Forms.Label
Me.Panel6 = New System.Windows.Forms.Panel
Me.Label5 = New System.Windows.Forms.Label
Me.txtDescription = New System.Windows.Forms.TextBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtNetPenalty = New System.Windows.Forms.TextBox
Me.Label3 = New System.Windows.Forms.Label
Me.txtPenalty = New System.Windows.Forms.TextBox
Me.txtReversalAmount = New System.Windows.Forms.TextBox
Me.Label2 = New System.Windows.Forms.Label
Me.txtLodgmentID = New System.Windows.Forms.TextBox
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
Me.Panel7 = New System.Windows.Forms.Panel
Me.Panel9 = New System.Windows.Forms.Panel
Me.gridForApproval = New System.Windows.Forms.DataGridView
Me.Splitter4 = New System.Windows.Forms.Splitter
Me.Panel8 = New System.Windows.Forms.Panel
Me.Panel10 = New System.Windows.Forms.Panel
Me.btnApproved = New System.Windows.Forms.Button
Me.btnFSelect = New System.Windows.Forms.Button
Me.btnFDeSelect = New System.Windows.Forms.Button
Me.btnRetrieve = New System.Windows.Forms.Button
Me.TabPage3 = New System.Windows.Forms.TabPage
Me.Splitter5 = New System.Windows.Forms.Splitter
Me.Panel11 = New System.Windows.Forms.Panel
Me.gridApproved = New System.Windows.Forms.DataGridView
Me.TabPage4 = New System.Windows.Forms.TabPage
Me.Panel12 = New System.Windows.Forms.Panel
Me.gridAll = New System.Windows.Forms.DataGridView
Me.TabControl1.SuspendLayout()
Me.TabPage1.SuspendLayout()
Me.Panel2.SuspendLayout()
Me.Panel3.SuspendLayout()
Me.Panel5.SuspendLayout()
CType(Me.gridPending, System.ComponentModel.ISupportInitialize).BeginInit()
Me.Panel4.SuspendLayout()
Me.Panel1.SuspendLayout()
Me.grpNewEntry.SuspendLayout()
Me.GroupBox9.SuspendLayout()
Me.TabPage2.SuspendLayout()
Me.Panel7.SuspendLayout()
Me.Panel9.SuspendLayout()
CType(Me.gridForApproval, System.ComponentModel.ISupportInitialize).BeginInit()
Me.Panel8.SuspendLayout()
Me.Panel10.SuspendLayout()
Me.TabPage3.SuspendLayout()
Me.Panel11.SuspendLayout()
CType(Me.gridApproved, System.ComponentModel.ISupportInitialize).BeginInit()
Me.TabPage4.SuspendLayout()
Me.Panel12.SuspendLayout()
CType(Me.gridAll, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'TabControl1
'
Me.TabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons
Me.TabControl1.Controls.Add(Me.TabPage1)
Me.TabControl1.Controls.Add(Me.TabPage2)
Me.TabControl1.Controls.Add(Me.TabPage3)
Me.TabControl1.Controls.Add(Me.TabPage4)
Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
Me.TabControl1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.TabControl1.Location = New System.Drawing.Point(0, 0)
Me.TabControl1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabControl1.Multiline = True
Me.TabControl1.Name = "TabControl1"
Me.TabControl1.SelectedIndex = 0
Me.TabControl1.Size = New System.Drawing.Size(782, 628)
Me.TabControl1.TabIndex = 2
'
'TabPage1
'
Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
Me.TabPage1.Controls.Add(Me.Panel2)
Me.TabPage1.Controls.Add(Me.GroupBox9)
Me.TabPage1.Location = New System.Drawing.Point(4, 28)
Me.TabPage1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage1.Name = "TabPage1"
Me.TabPage1.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage1.Size = New System.Drawing.Size(774, 596)
Me.TabPage1.TabIndex = 0
Me.TabPage1.Text = "Pending"
'
'Panel2
'
Me.Panel2.Controls.Add(Me.Panel3)
Me.Panel2.Controls.Add(Me.Splitter1)
Me.Panel2.Controls.Add(Me.Panel1)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel2.Location = New System.Drawing.Point(3, 5)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(768, 586)
Me.Panel2.TabIndex = 6
'
'Panel3
'
Me.Panel3.BackColor = System.Drawing.SystemColors.Control
Me.Panel3.Controls.Add(Me.Panel5)
Me.Panel3.Controls.Add(Me.Splitter3)
Me.Panel3.Controls.Add(Me.Panel4)
Me.Panel3.Controls.Add(Me.Splitter2)
Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel3.Location = New System.Drawing.Point(0, 0)
Me.Panel3.Name = "Panel3"
Me.Panel3.Size = New System.Drawing.Size(768, 461)
Me.Panel3.TabIndex = 2
'
'Panel5
'
Me.Panel5.BackColor = System.Drawing.SystemColors.Control
Me.Panel5.Controls.Add(Me.gridPending)
Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel5.Location = New System.Drawing.Point(0, 0)
Me.Panel5.Name = "Panel5"
Me.Panel5.Size = New System.Drawing.Size(768, 426)
Me.Panel5.TabIndex = 5
'
'gridPending
'
Me.gridPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridPending.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridPending.Location = New System.Drawing.Point(0, 0)
Me.gridPending.Name = "gridPending"
Me.gridPending.Size = New System.Drawing.Size(768, 426)
Me.gridPending.TabIndex = 0
'
'Splitter3
'
Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter3.Location = New System.Drawing.Point(0, 426)
Me.Splitter3.Name = "Splitter3"
Me.Splitter3.Size = New System.Drawing.Size(768, 3)
Me.Splitter3.TabIndex = 4
Me.Splitter3.TabStop = False
'
'Panel4
'
Me.Panel4.Controls.Add(Me.btnGetApproval)
Me.Panel4.Controls.Add(Me.btnSelect)
Me.Panel4.Controls.Add(Me.btnDeSelect)
Me.Panel4.Controls.Add(Me.btnNew)
Me.Panel4.Controls.Add(Me.btnDelete)
Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel4.Location = New System.Drawing.Point(0, 429)
Me.Panel4.Name = "Panel4"
Me.Panel4.Size = New System.Drawing.Size(768, 29)
Me.Panel4.TabIndex = 3
'
'btnGetApproval
'
Me.btnGetApproval.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnGetApproval.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnGetApproval.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnGetApproval.Image = Global.MasterLodgment.My.Resources.Resources.getapprovalicon
Me.btnGetApproval.Location = New System.Drawing.Point(88, 2)
Me.btnGetApproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnGetApproval.Name = "btnGetApproval"
Me.btnGetApproval.Size = New System.Drawing.Size(34, 26)
Me.btnGetApproval.TabIndex = 8
Me.btnGetApproval.UseVisualStyleBackColor = False
'
'btnSelect
'
Me.btnSelect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnSelect.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnSelect.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnSelect.Location = New System.Drawing.Point(36, 2)
Me.btnSelect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnSelect.Name = "btnSelect"
Me.btnSelect.Size = New System.Drawing.Size(20, 20)
Me.btnSelect.TabIndex = 7
Me.btnSelect.UseVisualStyleBackColor = False
'
'btnDeSelect
'
Me.btnDeSelect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnDeSelect.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnDeSelect.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnDeSelect.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnDeSelect.Location = New System.Drawing.Point(62, 2)
Me.btnDeSelect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnDeSelect.Name = "btnDeSelect"
Me.btnDeSelect.Size = New System.Drawing.Size(20, 20)
Me.btnDeSelect.TabIndex = 6
Me.btnDeSelect.UseVisualStyleBackColor = False
'
'btnNew
'
Me.btnNew.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnNew.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnNew.Image = Global.MasterLodgment.My.Resources.Resources.newicom1
Me.btnNew.Location = New System.Drawing.Point(3, 2)
Me.btnNew.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnNew.Name = "btnNew"
Me.btnNew.Size = New System.Drawing.Size(27, 26)
Me.btnNew.TabIndex = 5
Me.btnNew.UseVisualStyleBackColor = False
'
'btnDelete
'
Me.btnDelete.Location = New System.Drawing.Point(136, 3)
Me.btnDelete.Name = "btnDelete"
Me.btnDelete.Size = New System.Drawing.Size(48, 23)
Me.btnDelete.TabIndex = 2
Me.btnDelete.Text = "&Delete"
Me.btnDelete.UseVisualStyleBackColor = True
Me.btnDelete.Visible = False
'
'Splitter2
'
Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter2.Location = New System.Drawing.Point(0, 458)
Me.Splitter2.Name = "Splitter2"
Me.Splitter2.Size = New System.Drawing.Size(768, 3)
Me.Splitter2.TabIndex = 2
Me.Splitter2.TabStop = False
'
'Splitter1
'
Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter1.Location = New System.Drawing.Point(0, 461)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(768, 3)
Me.Splitter1.TabIndex = 1
Me.Splitter1.TabStop = False
'
'Panel1
'
Me.Panel1.Controls.Add(Me.grpNewEntry)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel1.Location = New System.Drawing.Point(0, 464)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(768, 122)
Me.Panel1.TabIndex = 0
'
'grpNewEntry
'
Me.grpNewEntry.Controls.Add(Me.btnFind)
Me.grpNewEntry.Controls.Add(Me.btnSave)
Me.grpNewEntry.Controls.Add(Me.txtComments)
Me.grpNewEntry.Controls.Add(Me.Label8)
Me.grpNewEntry.Controls.Add(Me.Label6)
Me.grpNewEntry.Controls.Add(Me.Panel6)
Me.grpNewEntry.Controls.Add(Me.Label5)
Me.grpNewEntry.Controls.Add(Me.txtDescription)
Me.grpNewEntry.Controls.Add(Me.Label4)
Me.grpNewEntry.Controls.Add(Me.txtNetPenalty)
Me.grpNewEntry.Controls.Add(Me.Label3)
Me.grpNewEntry.Controls.Add(Me.txtPenalty)
Me.grpNewEntry.Controls.Add(Me.txtReversalAmount)
Me.grpNewEntry.Controls.Add(Me.Label2)
Me.grpNewEntry.Controls.Add(Me.txtLodgmentID)
Me.grpNewEntry.Dock = System.Windows.Forms.DockStyle.Fill
Me.grpNewEntry.Location = New System.Drawing.Point(0, 0)
Me.grpNewEntry.Name = "grpNewEntry"
Me.grpNewEntry.Size = New System.Drawing.Size(768, 122)
Me.grpNewEntry.TabIndex = 0
Me.grpNewEntry.TabStop = False
Me.grpNewEntry.Text = "GroupBox8"
'
'btnFind
'
Me.btnFind.Location = New System.Drawing.Point(339, 13)
Me.btnFind.Name = "btnFind"
Me.btnFind.Size = New System.Drawing.Size(43, 23)
Me.btnFind.TabIndex = 18
Me.btnFind.Text = "---"
Me.btnFind.UseVisualStyleBackColor = True
'
'btnSave
'
Me.btnSave.Location = New System.Drawing.Point(690, 93)
Me.btnSave.Name = "btnSave"
Me.btnSave.Size = New System.Drawing.Size(75, 23)
Me.btnSave.TabIndex = 6
Me.btnSave.Text = "&Save"
Me.btnSave.UseVisualStyleBackColor = True
'
'txtComments
'
Me.txtComments.Location = New System.Drawing.Point(493, 36)
Me.txtComments.Multiline = True
Me.txtComments.Name = "txtComments"
Me.txtComments.Size = New System.Drawing.Size(272, 53)
Me.txtComments.TabIndex = 5
'
'Label8
'
Me.Label8.AutoSize = True
Me.Label8.Location = New System.Drawing.Point(397, 38)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(66, 16)
Me.Label8.TabIndex = 15
Me.Label8.Text = "Description"
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(397, 15)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(90, 16)
Me.Label6.TabIndex = 12
Me.Label6.Text = "Reversal Amount"
'
'Panel6
'
Me.Panel6.BackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.Panel6.Location = New System.Drawing.Point(388, 9)
Me.Panel6.Name = "Panel6"
Me.Panel6.Size = New System.Drawing.Size(3, 109)
Me.Panel6.TabIndex = 11
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(7, 42)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(66, 16)
Me.Label5.TabIndex = 10
Me.Label5.Text = "Description"
'
'txtDescription
'
Me.txtDescription.Enabled = False
Me.txtDescription.Location = New System.Drawing.Point(79, 42)
Me.txtDescription.Name = "txtDescription"
Me.txtDescription.Size = New System.Drawing.Size(303, 20)
Me.txtDescription.TabIndex = 1
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(7, 96)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(131, 16)
Me.Label4.TabIndex = 8
Me.Label4.Text = "Penalty Interest Balance"
'
'txtNetPenalty
'
Me.txtNetPenalty.Enabled = False
Me.txtNetPenalty.Location = New System.Drawing.Point(139, 96)
Me.txtNetPenalty.Name = "txtNetPenalty"
Me.txtNetPenalty.Size = New System.Drawing.Size(243, 20)
Me.txtNetPenalty.TabIndex = 3
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(7, 69)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(90, 16)
Me.Label3.TabIndex = 6
Me.Label3.Text = "Penalty Interest"
'
'txtPenalty
'
Me.txtPenalty.Enabled = False
Me.txtPenalty.Location = New System.Drawing.Point(139, 69)
Me.txtPenalty.Name = "txtPenalty"
Me.txtPenalty.Size = New System.Drawing.Size(243, 20)
Me.txtPenalty.TabIndex = 2
'
'txtReversalAmount
'
Me.txtReversalAmount.Location = New System.Drawing.Point(493, 12)
Me.txtReversalAmount.Name = "txtReversalAmount"
Me.txtReversalAmount.Size = New System.Drawing.Size(133, 20)
Me.txtReversalAmount.TabIndex = 4
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(5, 15)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(105, 16)
Me.Label2.TabIndex = 3
Me.Label2.Text = "Enter LodgementID"
'
'txtLodgmentID
'
Me.txtLodgmentID.Location = New System.Drawing.Point(113, 15)
Me.txtLodgmentID.Name = "txtLodgmentID"
Me.txtLodgmentID.Size = New System.Drawing.Size(225, 20)
Me.txtLodgmentID.TabIndex = 0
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
Me.GroupBox9.Size = New System.Drawing.Size(718, 24)
Me.GroupBox9.TabIndex = 4
Me.GroupBox9.TabStop = False
'
'lblPartCount
'
Me.lblPartCount.AutoSize = True
Me.lblPartCount.Location = New System.Drawing.Point(322, 106)
Me.lblPartCount.Name = "lblPartCount"
Me.lblPartCount.Size = New System.Drawing.Size(70, 16)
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
Me.TabPage2.Controls.Add(Me.Panel7)
Me.TabPage2.Location = New System.Drawing.Point(4, 28)
Me.TabPage2.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage2.Name = "TabPage2"
Me.TabPage2.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage2.Size = New System.Drawing.Size(774, 596)
Me.TabPage2.TabIndex = 1
Me.TabPage2.Text = "For Approval"
'
'Panel7
'
Me.Panel7.Controls.Add(Me.Panel9)
Me.Panel7.Controls.Add(Me.Splitter4)
Me.Panel7.Controls.Add(Me.Panel8)
Me.Panel7.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel7.Location = New System.Drawing.Point(3, 5)
Me.Panel7.Name = "Panel7"
Me.Panel7.Size = New System.Drawing.Size(768, 586)
Me.Panel7.TabIndex = 4
'
'Panel9
'
Me.Panel9.BackColor = System.Drawing.SystemColors.Control
Me.Panel9.Controls.Add(Me.gridForApproval)
Me.Panel9.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel9.Location = New System.Drawing.Point(0, 0)
Me.Panel9.Name = "Panel9"
Me.Panel9.Size = New System.Drawing.Size(768, 550)
Me.Panel9.TabIndex = 2
'
'gridForApproval
'
Me.gridForApproval.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridForApproval.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridForApproval.Location = New System.Drawing.Point(0, 0)
Me.gridForApproval.Name = "gridForApproval"
Me.gridForApproval.Size = New System.Drawing.Size(768, 550)
Me.gridForApproval.TabIndex = 1
'
'Splitter4
'
Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter4.Location = New System.Drawing.Point(0, 550)
Me.Splitter4.Name = "Splitter4"
Me.Splitter4.Size = New System.Drawing.Size(768, 3)
Me.Splitter4.TabIndex = 1
Me.Splitter4.TabStop = False
'
'Panel8
'
Me.Panel8.Controls.Add(Me.Panel10)
Me.Panel8.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel8.Location = New System.Drawing.Point(0, 553)
Me.Panel8.Name = "Panel8"
Me.Panel8.Size = New System.Drawing.Size(768, 33)
Me.Panel8.TabIndex = 0
'
'Panel10
'
Me.Panel10.Controls.Add(Me.btnApproved)
Me.Panel10.Controls.Add(Me.btnFSelect)
Me.Panel10.Controls.Add(Me.btnFDeSelect)
Me.Panel10.Controls.Add(Me.btnRetrieve)
Me.Panel10.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel10.Location = New System.Drawing.Point(0, 0)
Me.Panel10.Name = "Panel10"
Me.Panel10.Size = New System.Drawing.Size(768, 33)
Me.Panel10.TabIndex = 4
'
'btnApproved
'
Me.btnApproved.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnApproved.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnApproved.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnApproved.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnApproved.Location = New System.Drawing.Point(95, 3)
Me.btnApproved.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnApproved.Name = "btnApproved"
Me.btnApproved.Size = New System.Drawing.Size(30, 26)
Me.btnApproved.TabIndex = 11
Me.btnApproved.UseVisualStyleBackColor = False
'
'btnFSelect
'
Me.btnFSelect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFSelect.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFSelect.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFSelect.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnFSelect.Location = New System.Drawing.Point(41, 3)
Me.btnFSelect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFSelect.Name = "btnFSelect"
Me.btnFSelect.Size = New System.Drawing.Size(21, 18)
Me.btnFSelect.TabIndex = 10
Me.btnFSelect.UseVisualStyleBackColor = False
'
'btnFDeSelect
'
Me.btnFDeSelect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFDeSelect.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFDeSelect.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFDeSelect.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnFDeSelect.Location = New System.Drawing.Point(68, 3)
Me.btnFDeSelect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFDeSelect.Name = "btnFDeSelect"
Me.btnFDeSelect.Size = New System.Drawing.Size(21, 18)
Me.btnFDeSelect.TabIndex = 9
Me.btnFDeSelect.UseVisualStyleBackColor = False
'
'btnRetrieve
'
Me.btnRetrieve.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnRetrieve.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnRetrieve.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnRetrieve.Image = Global.MasterLodgment.My.Resources.Resources.retrieveicon
Me.btnRetrieve.Location = New System.Drawing.Point(5, 3)
Me.btnRetrieve.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnRetrieve.Name = "btnRetrieve"
Me.btnRetrieve.Size = New System.Drawing.Size(30, 26)
Me.btnRetrieve.TabIndex = 8
Me.btnRetrieve.UseVisualStyleBackColor = False
'
'TabPage3
'
Me.TabPage3.BackColor = System.Drawing.SystemColors.Control
Me.TabPage3.Controls.Add(Me.Splitter5)
Me.TabPage3.Controls.Add(Me.Panel11)
Me.TabPage3.Location = New System.Drawing.Point(4, 28)
Me.TabPage3.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage3.Name = "TabPage3"
Me.TabPage3.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage3.Size = New System.Drawing.Size(774, 596)
Me.TabPage3.TabIndex = 2
Me.TabPage3.Text = "Approved"
'
'Splitter5
'
Me.Splitter5.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter5.Location = New System.Drawing.Point(3, 588)
Me.Splitter5.Name = "Splitter5"
Me.Splitter5.Size = New System.Drawing.Size(768, 3)
Me.Splitter5.TabIndex = 8
Me.Splitter5.TabStop = False
'
'Panel11
'
Me.Panel11.Controls.Add(Me.gridApproved)
Me.Panel11.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel11.Location = New System.Drawing.Point(3, 5)
Me.Panel11.Name = "Panel11"
Me.Panel11.Size = New System.Drawing.Size(768, 586)
Me.Panel11.TabIndex = 6
'
'gridApproved
'
Me.gridApproved.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridApproved.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridApproved.Location = New System.Drawing.Point(0, 0)
Me.gridApproved.Name = "gridApproved"
Me.gridApproved.Size = New System.Drawing.Size(768, 586)
Me.gridApproved.TabIndex = 2
'
'TabPage4
'
Me.TabPage4.BackColor = System.Drawing.SystemColors.Control
Me.TabPage4.Controls.Add(Me.Panel12)
Me.TabPage4.Location = New System.Drawing.Point(4, 28)
Me.TabPage4.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage4.Name = "TabPage4"
Me.TabPage4.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.TabPage4.Size = New System.Drawing.Size(774, 596)
Me.TabPage4.TabIndex = 3
Me.TabPage4.Text = "All"
'
'Panel12
'
Me.Panel12.Controls.Add(Me.gridAll)
Me.Panel12.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel12.Location = New System.Drawing.Point(3, 5)
Me.Panel12.Name = "Panel12"
Me.Panel12.Size = New System.Drawing.Size(768, 586)
Me.Panel12.TabIndex = 0
'
'gridAll
'
Me.gridAll.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridAll.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridAll.Location = New System.Drawing.Point(0, 0)
Me.gridAll.Name = "gridAll"
Me.gridAll.Size = New System.Drawing.Size(768, 586)
Me.gridAll.TabIndex = 3
'
'frmPenaltyReversal
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(782, 628)
Me.Controls.Add(Me.TabControl1)
Me.Name = "frmPenaltyReversal"
Me.Text = "frmPenaltyReversal"
Me.TabControl1.ResumeLayout(False)
Me.TabPage1.ResumeLayout(False)
Me.Panel2.ResumeLayout(False)
Me.Panel3.ResumeLayout(False)
Me.Panel5.ResumeLayout(False)
CType(Me.gridPending, System.ComponentModel.ISupportInitialize).EndInit()
Me.Panel4.ResumeLayout(False)
Me.Panel1.ResumeLayout(False)
Me.grpNewEntry.ResumeLayout(False)
Me.grpNewEntry.PerformLayout()
Me.GroupBox9.ResumeLayout(False)
Me.GroupBox9.PerformLayout()
Me.TabPage2.ResumeLayout(False)
Me.Panel7.ResumeLayout(False)
Me.Panel9.ResumeLayout(False)
CType(Me.gridForApproval, System.ComponentModel.ISupportInitialize).EndInit()
Me.Panel8.ResumeLayout(False)
Me.Panel10.ResumeLayout(False)
Me.TabPage3.ResumeLayout(False)
Me.Panel11.ResumeLayout(False)
CType(Me.gridApproved, System.ComponentModel.ISupportInitialize).EndInit()
Me.TabPage4.ResumeLayout(False)
Me.Panel12.ResumeLayout(False)
CType(Me.gridAll, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents lblPartCount As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lstReasons As System.Windows.Forms.ListBox
    Friend WithEvents lblAmountRefund As System.Windows.Forms.Label
    Friend WithEvents lblAmountRecieved As System.Windows.Forms.Label
    Friend WithEvents lblEmployerName As System.Windows.Forms.Label
    Friend WithEvents lblLodgmentID As System.Windows.Forms.Label
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents grpNewEntry As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents txtReversalAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtLodgmentID As System.Windows.Forms.TextBox
    Friend WithEvents txtPenalty As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtNetPenalty As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtComments As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtDescription As System.Windows.Forms.TextBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents gridPending As System.Windows.Forms.DataGridView
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents Splitter4 As System.Windows.Forms.Splitter
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents gridForApproval As System.Windows.Forms.DataGridView
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents btnApproved As System.Windows.Forms.Button
    Friend WithEvents btnFSelect As System.Windows.Forms.Button
    Friend WithEvents btnFDeSelect As System.Windows.Forms.Button
    Friend WithEvents btnRetrieve As System.Windows.Forms.Button
    Friend WithEvents btnGetApproval As System.Windows.Forms.Button
    Friend WithEvents btnSelect As System.Windows.Forms.Button
    Friend WithEvents btnDeSelect As System.Windows.Forms.Button
    Friend WithEvents btnNew As System.Windows.Forms.Button
    Friend WithEvents Splitter5 As System.Windows.Forms.Splitter
    Friend WithEvents Panel11 As System.Windows.Forms.Panel
    Friend WithEvents gridApproved As System.Windows.Forms.DataGridView
    Friend WithEvents Panel12 As System.Windows.Forms.Panel
    Friend WithEvents gridAll As System.Windows.Forms.DataGridView
End Class
