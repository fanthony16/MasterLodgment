<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmClientLodgmentAcknowledger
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmClientLodgmentAcknowledger))
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.GroupBox8 = New System.Windows.Forms.GroupBox
        Me.lblSelAmount = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.GroupBox9 = New System.Windows.Forms.GroupBox
        Me.lnkAddresses = New System.Windows.Forms.LinkLabel
        Me.btnRemove = New System.Windows.Forms.Button
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtCC = New System.Windows.Forms.TextBox
        Me.btnSend = New System.Windows.Forms.Button
        Me.btnCC = New System.Windows.Forms.Button
        Me.Label18 = New System.Windows.Forms.Label
        Me.lstAddresses = New System.Windows.Forms.ListBox
        Me.Label19 = New System.Windows.Forms.Label
        Me.txtTo = New System.Windows.Forms.TextBox
        Me.GroupBox10 = New System.Windows.Forms.GroupBox
        Me.gridClient = New System.Windows.Forms.DataGrid
        Me.GroupBox11 = New System.Windows.Forms.GroupBox
        Me.btnLoadd = New System.Windows.Forms.Button
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.lblClientID = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.cbEmployer = New System.Windows.Forms.ComboBox
        Me.txtSearchBy = New System.Windows.Forms.TextBox
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblDefaultotal = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.GroupBox7 = New System.Windows.Forms.GroupBox
        Me.lnkDefault = New System.Windows.Forms.LinkLabel
        Me.btnDRemove = New System.Windows.Forms.Button
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtDCC = New System.Windows.Forms.TextBox
        Me.btnSendDefault = New System.Windows.Forms.Button
        Me.btnDAdd = New System.Windows.Forms.Button
        Me.Label15 = New System.Windows.Forms.Label
        Me.lstDefault = New System.Windows.Forms.ListBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtDTo = New System.Windows.Forms.TextBox
        Me.GroupBox6 = New System.Windows.Forms.GroupBox
        Me.gridDefault = New System.Windows.Forms.DataGrid
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.TabPage2.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.GroupBox10.SuspendLayout()
        CType(Me.gridClient, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox11.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        CType(Me.gridDefault, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TabPage2.Controls.Add(Me.GroupBox8)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(684, 601)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Client Search"
        '
        'GroupBox8
        '
        Me.GroupBox8.BackColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBox8.Controls.Add(Me.lblSelAmount)
        Me.GroupBox8.Controls.Add(Me.Label10)
        Me.GroupBox8.Controls.Add(Me.GroupBox9)
        Me.GroupBox8.Controls.Add(Me.GroupBox10)
        Me.GroupBox8.Controls.Add(Me.GroupBox11)
        Me.GroupBox8.Location = New System.Drawing.Point(2, 0)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(680, 601)
        Me.GroupBox8.TabIndex = 1
        Me.GroupBox8.TabStop = False
        '
        'lblSelAmount
        '
        Me.lblSelAmount.AutoSize = True
        Me.lblSelAmount.Location = New System.Drawing.Point(485, 447)
        Me.lblSelAmount.Name = "lblSelAmount"
        Me.lblSelAmount.Size = New System.Drawing.Size(57, 16)
        Me.lblSelAmount.TabIndex = 56
        Me.lblSelAmount.Text = "Search By"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(398, 447)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(85, 16)
        Me.Label10.TabIndex = 55
        Me.Label10.Text = "Total Selected :"
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.lnkAddresses)
        Me.GroupBox9.Controls.Add(Me.btnRemove)
        Me.GroupBox9.Controls.Add(Me.Label17)
        Me.GroupBox9.Controls.Add(Me.txtCC)
        Me.GroupBox9.Controls.Add(Me.btnSend)
        Me.GroupBox9.Controls.Add(Me.btnCC)
        Me.GroupBox9.Controls.Add(Me.Label18)
        Me.GroupBox9.Controls.Add(Me.lstAddresses)
        Me.GroupBox9.Controls.Add(Me.Label19)
        Me.GroupBox9.Controls.Add(Me.txtTo)
        Me.GroupBox9.Location = New System.Drawing.Point(6, 434)
        Me.GroupBox9.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox9.Size = New System.Drawing.Size(373, 156)
        Me.GroupBox9.TabIndex = 54
        Me.GroupBox9.TabStop = False
        '
        'lnkAddresses
        '
        Me.lnkAddresses.AutoSize = True
        Me.lnkAddresses.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkAddresses.Location = New System.Drawing.Point(277, 17)
        Me.lnkAddresses.Name = "lnkAddresses"
        Me.lnkAddresses.Size = New System.Drawing.Size(92, 15)
        Me.lnkAddresses.TabIndex = 55
        Me.lnkAddresses.TabStop = True
        Me.lnkAddresses.Text = "<<< Apply Addresses"
        '
        'btnRemove
        '
        Me.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRemove.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
        Me.btnRemove.Location = New System.Drawing.Point(241, 127)
        Me.btnRemove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(35, 23)
        Me.btnRemove.TabIndex = 21
        Me.btnRemove.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(5, 36)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(28, 16)
        Me.Label17.TabIndex = 20
        Me.Label17.Text = "Cc :"
        '
        'txtCC
        '
        Me.txtCC.Location = New System.Drawing.Point(51, 36)
        Me.txtCC.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtCC.Name = "txtCC"
        Me.txtCC.Size = New System.Drawing.Size(190, 20)
        Me.txtCC.TabIndex = 19
        '
        'btnSend
        '
        Me.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSend.Image = Global.MasterLodgment.My.Resources.Resources.editicon
        Me.btnSend.Location = New System.Drawing.Point(51, 127)
        Me.btnSend.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Size = New System.Drawing.Size(35, 23)
        Me.btnSend.TabIndex = 18
        Me.btnSend.UseVisualStyleBackColor = True
        '
        'btnCC
        '
        Me.btnCC.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCC.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
        Me.btnCC.Location = New System.Drawing.Point(241, 36)
        Me.btnCC.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCC.Name = "btnCC"
        Me.btnCC.Size = New System.Drawing.Size(35, 20)
        Me.btnCC.TabIndex = 9
        Me.btnCC.UseVisualStyleBackColor = True
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(5, 60)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(28, 16)
        Me.Label18.TabIndex = 13
        Me.Label18.Text = "Cc :"
        '
        'lstAddresses
        '
        Me.lstAddresses.FormattingEnabled = True
        Me.lstAddresses.ItemHeight = 16
        Me.lstAddresses.Location = New System.Drawing.Point(51, 60)
        Me.lstAddresses.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lstAddresses.Name = "lstAddresses"
        Me.lstAddresses.Size = New System.Drawing.Size(225, 68)
        Me.lstAddresses.TabIndex = 12
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(4, 13)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(27, 16)
        Me.Label19.TabIndex = 11
        Me.Label19.Text = "To :"
        '
        'txtTo
        '
        Me.txtTo.Location = New System.Drawing.Point(51, 13)
        Me.txtTo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTo.Name = "txtTo"
        Me.txtTo.Size = New System.Drawing.Size(225, 20)
        Me.txtTo.TabIndex = 8
        '
        'GroupBox10
        '
        Me.GroupBox10.Controls.Add(Me.gridClient)
        Me.GroupBox10.Location = New System.Drawing.Point(6, 77)
        Me.GroupBox10.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox10.Name = "GroupBox10"
        Me.GroupBox10.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox10.Size = New System.Drawing.Size(667, 352)
        Me.GroupBox10.TabIndex = 53
        Me.GroupBox10.TabStop = False
        '
        'gridClient
        '
        Me.gridClient.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridClient.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridClient.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridClient.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridClient.DataMember = ""
        Me.gridClient.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridClient.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridClient.HeaderBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridClient.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridClient.LinkColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.gridClient.Location = New System.Drawing.Point(6, 11)
        Me.gridClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridClient.Name = "gridClient"
        Me.gridClient.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridClient.Size = New System.Drawing.Size(655, 333)
        Me.gridClient.TabIndex = 1
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.btnLoadd)
        Me.GroupBox11.Controls.Add(Me.Label23)
        Me.GroupBox11.Controls.Add(Me.Label24)
        Me.GroupBox11.Controls.Add(Me.txtStartDate)
        Me.GroupBox11.Controls.Add(Me.txtEndDate)
        Me.GroupBox11.Controls.Add(Me.lblClientID)
        Me.GroupBox11.Controls.Add(Me.Label21)
        Me.GroupBox11.Controls.Add(Me.Label22)
        Me.GroupBox11.Controls.Add(Me.cbEmployer)
        Me.GroupBox11.Controls.Add(Me.txtSearchBy)
        Me.GroupBox11.Location = New System.Drawing.Point(5, 10)
        Me.GroupBox11.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox11.Size = New System.Drawing.Size(669, 68)
        Me.GroupBox11.TabIndex = 52
        Me.GroupBox11.TabStop = False
        Me.GroupBox11.Text = "Value Date"
        '
        'btnLoadd
        '
        Me.btnLoadd.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoadd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoadd.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoadd.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoadd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLoadd.Location = New System.Drawing.Point(636, 13)
        Me.btnLoadd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnLoadd.Name = "btnLoadd"
        Me.btnLoadd.Size = New System.Drawing.Size(25, 20)
        Me.btnLoadd.TabIndex = 21
        Me.btnLoadd.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoadd.UseVisualStyleBackColor = False
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(467, 13)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(53, 16)
        Me.Label23.TabIndex = 20
        Me.Label23.Text = "End Date"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(4, 12)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(61, 16)
        Me.Label24.TabIndex = 19
        Me.Label24.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(67, 12)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(103, 20)
        Me.txtStartDate.TabIndex = 18
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(525, 13)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(112, 20)
        Me.txtEndDate.TabIndex = 17
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Location = New System.Drawing.Point(239, 12)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(48, 16)
        Me.lblClientID.TabIndex = 16
        Me.lblClientID.Text = "ClientID"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(227, 37)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(86, 16)
        Me.Label21.TabIndex = 15
        Me.Label21.Text = "Select Employer"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(4, 37)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(57, 16)
        Me.Label22.TabIndex = 13
        Me.Label22.Text = "Search By"
        '
        'cbEmployer
        '
        Me.cbEmployer.FormattingEnabled = True
        Me.cbEmployer.Location = New System.Drawing.Point(318, 37)
        Me.cbEmployer.Name = "cbEmployer"
        Me.cbEmployer.Size = New System.Drawing.Size(343, 24)
        Me.cbEmployer.TabIndex = 12
        '
        'txtSearchBy
        '
        Me.txtSearchBy.Location = New System.Drawing.Point(67, 37)
        Me.txtSearchBy.Name = "txtSearchBy"
        Me.txtSearchBy.Size = New System.Drawing.Size(156, 20)
        Me.txtSearchBy.TabIndex = 11
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupBox2)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(684, 601)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Default View"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.GroupBox2.Controls.Add(Me.lblDefaultotal)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.GroupBox7)
        Me.GroupBox2.Controls.Add(Me.GroupBox6)
        Me.GroupBox2.Location = New System.Drawing.Point(0, -6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(680, 601)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        '
        'lblDefaultotal
        '
        Me.lblDefaultotal.AutoSize = True
        Me.lblDefaultotal.Location = New System.Drawing.Point(474, 443)
        Me.lblDefaultotal.Name = "lblDefaultotal"
        Me.lblDefaultotal.Size = New System.Drawing.Size(57, 16)
        Me.lblDefaultotal.TabIndex = 58
        Me.lblDefaultotal.Text = "Search By"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(387, 443)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 16)
        Me.Label2.TabIndex = 57
        Me.Label2.Text = "Total Selected :"
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.lnkDefault)
        Me.GroupBox7.Controls.Add(Me.btnDRemove)
        Me.GroupBox7.Controls.Add(Me.Label14)
        Me.GroupBox7.Controls.Add(Me.txtDCC)
        Me.GroupBox7.Controls.Add(Me.btnSendDefault)
        Me.GroupBox7.Controls.Add(Me.btnDAdd)
        Me.GroupBox7.Controls.Add(Me.Label15)
        Me.GroupBox7.Controls.Add(Me.lstDefault)
        Me.GroupBox7.Controls.Add(Me.Label16)
        Me.GroupBox7.Controls.Add(Me.txtDTo)
        Me.GroupBox7.Location = New System.Drawing.Point(6, 434)
        Me.GroupBox7.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox7.Size = New System.Drawing.Size(373, 156)
        Me.GroupBox7.TabIndex = 54
        Me.GroupBox7.TabStop = False
        '
        'lnkDefault
        '
        Me.lnkDefault.AutoSize = True
        Me.lnkDefault.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkDefault.Location = New System.Drawing.Point(277, 17)
        Me.lnkDefault.Name = "lnkDefault"
        Me.lnkDefault.Size = New System.Drawing.Size(92, 15)
        Me.lnkDefault.TabIndex = 55
        Me.lnkDefault.TabStop = True
        Me.lnkDefault.Text = "<<< Apply Addresses"
        '
        'btnDRemove
        '
        Me.btnDRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDRemove.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
        Me.btnDRemove.Location = New System.Drawing.Point(241, 127)
        Me.btnDRemove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnDRemove.Name = "btnDRemove"
        Me.btnDRemove.Size = New System.Drawing.Size(35, 23)
        Me.btnDRemove.TabIndex = 21
        Me.btnDRemove.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(5, 36)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(28, 16)
        Me.Label14.TabIndex = 20
        Me.Label14.Text = "Cc :"
        '
        'txtDCC
        '
        Me.txtDCC.Location = New System.Drawing.Point(51, 36)
        Me.txtDCC.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtDCC.Name = "txtDCC"
        Me.txtDCC.Size = New System.Drawing.Size(190, 20)
        Me.txtDCC.TabIndex = 19
        '
        'btnSendDefault
        '
        Me.btnSendDefault.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSendDefault.Image = Global.MasterLodgment.My.Resources.Resources.editicon
        Me.btnSendDefault.Location = New System.Drawing.Point(51, 127)
        Me.btnSendDefault.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSendDefault.Name = "btnSendDefault"
        Me.btnSendDefault.Size = New System.Drawing.Size(35, 23)
        Me.btnSendDefault.TabIndex = 18
        Me.btnSendDefault.UseVisualStyleBackColor = True
        '
        'btnDAdd
        '
        Me.btnDAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDAdd.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
        Me.btnDAdd.Location = New System.Drawing.Point(241, 36)
        Me.btnDAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnDAdd.Name = "btnDAdd"
        Me.btnDAdd.Size = New System.Drawing.Size(35, 20)
        Me.btnDAdd.TabIndex = 9
        Me.btnDAdd.UseVisualStyleBackColor = True
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(5, 60)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(28, 16)
        Me.Label15.TabIndex = 13
        Me.Label15.Text = "Cc :"
        '
        'lstDefault
        '
        Me.lstDefault.FormattingEnabled = True
        Me.lstDefault.ItemHeight = 16
        Me.lstDefault.Location = New System.Drawing.Point(51, 60)
        Me.lstDefault.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lstDefault.Name = "lstDefault"
        Me.lstDefault.Size = New System.Drawing.Size(225, 68)
        Me.lstDefault.TabIndex = 12
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(4, 13)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(27, 16)
        Me.Label16.TabIndex = 11
        Me.Label16.Text = "To :"
        '
        'txtDTo
        '
        Me.txtDTo.Location = New System.Drawing.Point(51, 13)
        Me.txtDTo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtDTo.Name = "txtDTo"
        Me.txtDTo.Size = New System.Drawing.Size(225, 20)
        Me.txtDTo.TabIndex = 8
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.gridDefault)
        Me.GroupBox6.Location = New System.Drawing.Point(6, 8)
        Me.GroupBox6.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox6.Size = New System.Drawing.Size(667, 426)
        Me.GroupBox6.TabIndex = 53
        Me.GroupBox6.TabStop = False
        '
        'gridDefault
        '
        Me.gridDefault.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridDefault.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridDefault.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridDefault.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridDefault.DataMember = ""
        Me.gridDefault.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridDefault.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridDefault.HeaderBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridDefault.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridDefault.LinkColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.gridDefault.Location = New System.Drawing.Point(6, 9)
        Me.gridDefault.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridDefault.Name = "gridDefault"
        Me.gridDefault.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridDefault.Size = New System.Drawing.Size(655, 407)
        Me.gridDefault.TabIndex = 1
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Location = New System.Drawing.Point(0, -1)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(692, 630)
        Me.TabControl1.TabIndex = 54
        '
        'frmClientLodgmentAcknowledger
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(691, 630)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmClientLodgmentAcknowledger"
        Me.Text = "frmClientLodgmentAcknowledger"
        Me.TabPage2.ResumeLayout(False)
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.GroupBox10.ResumeLayout(False)
        CType(Me.gridClient, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox11.ResumeLayout(False)
        Me.GroupBox11.PerformLayout()
        Me.TabPage1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        CType(Me.gridDefault, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents lblSelAmount As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents lnkAddresses As System.Windows.Forms.LinkLabel
    Friend WithEvents btnRemove As System.Windows.Forms.Button
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtCC As System.Windows.Forms.TextBox
    Friend WithEvents btnSend As System.Windows.Forms.Button
    Friend WithEvents btnCC As System.Windows.Forms.Button
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents lstAddresses As System.Windows.Forms.ListBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtTo As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox10 As System.Windows.Forms.GroupBox
    Friend WithEvents gridClient As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox11 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoadd As System.Windows.Forms.Button
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearchBy As System.Windows.Forms.TextBox
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents lnkDefault As System.Windows.Forms.LinkLabel
    Friend WithEvents btnDRemove As System.Windows.Forms.Button
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtDCC As System.Windows.Forms.TextBox
    Friend WithEvents btnSendDefault As System.Windows.Forms.Button
    Friend WithEvents btnDAdd As System.Windows.Forms.Button
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents lstDefault As System.Windows.Forms.ListBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtDTo As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents gridDefault As System.Windows.Forms.DataGrid
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents lblDefaultotal As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
