<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataCorrectionManual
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDataCorrectionManual))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtMemberPIN = New System.Windows.Forms.TextBox
        Me.txtPhoneNo = New System.Windows.Forms.TextBox
        Me.txtPIN = New System.Windows.Forms.TextBox
        Me.lblClientName = New System.Windows.Forms.Label
        Me.lblPIN = New System.Windows.Forms.Label
        Me.lblPhoneNo = New System.Windows.Forms.Label
        Me.gridquestion = New System.Windows.Forms.GroupBox
        Me.chkFirstName = New System.Windows.Forms.CheckBox
        Me.chkStateOrigin = New System.Windows.Forms.CheckBox
        Me.chMonthOfBirth = New System.Windows.Forms.CheckBox
        Me.chYearOfBirth = New System.Windows.Forms.CheckBox
        Me.chkLGAOrigin = New System.Windows.Forms.CheckBox
        Me.chkSurname = New System.Windows.Forms.CheckBox
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblFullName = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblErrorName = New System.Windows.Forms.Label
        Me.pnlComponent = New System.Windows.Forms.GroupBox
        Me.dcClient = New System.Windows.Forms.ComboBox
        Me.dcSalaryStructure = New System.Windows.Forms.ComboBox
        Me.lblCorrectData = New System.Windows.Forms.Label
        Me.dcLGA = New System.Windows.Forms.ComboBox
        Me.dcState = New System.Windows.Forms.ComboBox
        Me.txtdate = New System.Windows.Forms.DateTimePicker
        Me.txtContribution = New System.Windows.Forms.TextBox
        Me.txtOthers = New System.Windows.Forms.TextBox
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.contextMenuothers = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.LogOtherRequestToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.btnFind = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnCall = New System.Windows.Forms.Button
        Me.btnNext = New System.Windows.Forms.Button
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        Me.gridquestion.SuspendLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.pnlComponent.SuspendLayout()
        Me.contextMenuothers.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.txtMemberPIN)
        Me.GroupBox1.Controls.Add(Me.txtPhoneNo)
        Me.GroupBox1.Controls.Add(Me.txtPIN)
        Me.GroupBox1.Controls.Add(Me.btnClose)
        Me.GroupBox1.Controls.Add(Me.btnCall)
        Me.GroupBox1.Controls.Add(Me.lblClientName)
        Me.GroupBox1.Controls.Add(Me.lblPIN)
        Me.GroupBox1.Controls.Add(Me.lblPhoneNo)
        Me.GroupBox1.Controls.Add(Me.gridquestion)
        Me.GroupBox1.Controls.Add(Me.DataGrid1)
        Me.GroupBox1.Controls.Add(Me.btnNext)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.lblErrorName)
        Me.GroupBox1.Controls.Add(Me.pnlComponent)
        Me.GroupBox1.Location = New System.Drawing.Point(4, -1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(870, 683)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'txtMemberPIN
        '
        Me.txtMemberPIN.BackColor = System.Drawing.SystemColors.Window
        Me.txtMemberPIN.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMemberPIN.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtMemberPIN.Location = New System.Drawing.Point(269, 12)
        Me.txtMemberPIN.Multiline = True
        Me.txtMemberPIN.Name = "txtMemberPIN"
        Me.txtMemberPIN.Size = New System.Drawing.Size(200, 22)
        Me.txtMemberPIN.TabIndex = 34
        '
        'txtPhoneNo
        '
        Me.txtPhoneNo.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtPhoneNo.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPhoneNo.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhoneNo.ForeColor = System.Drawing.SystemColors.Window
        Me.txtPhoneNo.Location = New System.Drawing.Point(587, 44)
        Me.txtPhoneNo.Multiline = True
        Me.txtPhoneNo.Name = "txtPhoneNo"
        Me.txtPhoneNo.Size = New System.Drawing.Size(272, 17)
        Me.txtPhoneNo.TabIndex = 33
        '
        'txtPIN
        '
        Me.txtPIN.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtPIN.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPIN.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPIN.ForeColor = System.Drawing.SystemColors.Window
        Me.txtPIN.Location = New System.Drawing.Point(234, 44)
        Me.txtPIN.Multiline = True
        Me.txtPIN.Name = "txtPIN"
        Me.txtPIN.Size = New System.Drawing.Size(297, 17)
        Me.txtPIN.TabIndex = 32
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientName.Location = New System.Drawing.Point(475, 13)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(99, 16)
        Me.lblClientName.TabIndex = 30
        Me.lblClientName.Text = "Paste script here"
        Me.lblClientName.Visible = False
        '
        'lblPIN
        '
        Me.lblPIN.AutoSize = True
        Me.lblPIN.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblPIN.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPIN.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lblPIN.Location = New System.Drawing.Point(230, 44)
        Me.lblPIN.Name = "lblPIN"
        Me.lblPIN.Size = New System.Drawing.Size(23, 18)
        Me.lblPIN.TabIndex = 29
        Me.lblPIN.Text = "..."
        Me.lblPIN.Visible = False
        '
        'lblPhoneNo
        '
        Me.lblPhoneNo.AutoSize = True
        Me.lblPhoneNo.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblPhoneNo.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPhoneNo.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lblPhoneNo.Location = New System.Drawing.Point(607, 44)
        Me.lblPhoneNo.Name = "lblPhoneNo"
        Me.lblPhoneNo.Size = New System.Drawing.Size(23, 18)
        Me.lblPhoneNo.TabIndex = 28
        Me.lblPhoneNo.Text = "..."
        Me.lblPhoneNo.Visible = False
        '
        'gridquestion
        '
        Me.gridquestion.Controls.Add(Me.chkFirstName)
        Me.gridquestion.Controls.Add(Me.chkStateOrigin)
        Me.gridquestion.Controls.Add(Me.chMonthOfBirth)
        Me.gridquestion.Controls.Add(Me.chYearOfBirth)
        Me.gridquestion.Controls.Add(Me.chkLGAOrigin)
        Me.gridquestion.Controls.Add(Me.chkSurname)
        Me.gridquestion.Location = New System.Drawing.Point(6, 8)
        Me.gridquestion.Name = "gridquestion"
        Me.gridquestion.Size = New System.Drawing.Size(218, 442)
        Me.gridquestion.TabIndex = 27
        Me.gridquestion.TabStop = False
        '
        'chkFirstName
        '
        Me.chkFirstName.AutoSize = True
        Me.chkFirstName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkFirstName.Location = New System.Drawing.Point(11, 99)
        Me.chkFirstName.Name = "chkFirstName"
        Me.chkFirstName.Size = New System.Drawing.Size(15, 14)
        Me.chkFirstName.TabIndex = 32
        Me.chkFirstName.UseVisualStyleBackColor = True
        '
        'chkStateOrigin
        '
        Me.chkStateOrigin.AutoSize = True
        Me.chkStateOrigin.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkStateOrigin.Location = New System.Drawing.Point(11, 336)
        Me.chkStateOrigin.Name = "chkStateOrigin"
        Me.chkStateOrigin.Size = New System.Drawing.Size(15, 14)
        Me.chkStateOrigin.TabIndex = 31
        Me.chkStateOrigin.UseVisualStyleBackColor = True
        '
        'chMonthOfBirth
        '
        Me.chMonthOfBirth.AutoSize = True
        Me.chMonthOfBirth.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chMonthOfBirth.Location = New System.Drawing.Point(11, 178)
        Me.chMonthOfBirth.Name = "chMonthOfBirth"
        Me.chMonthOfBirth.Size = New System.Drawing.Size(15, 14)
        Me.chMonthOfBirth.TabIndex = 30
        Me.chMonthOfBirth.UseVisualStyleBackColor = True
        '
        'chYearOfBirth
        '
        Me.chYearOfBirth.AutoSize = True
        Me.chYearOfBirth.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chYearOfBirth.Location = New System.Drawing.Point(11, 257)
        Me.chYearOfBirth.Name = "chYearOfBirth"
        Me.chYearOfBirth.Size = New System.Drawing.Size(15, 14)
        Me.chYearOfBirth.TabIndex = 29
        Me.chYearOfBirth.UseVisualStyleBackColor = True
        '
        'chkLGAOrigin
        '
        Me.chkLGAOrigin.AutoSize = True
        Me.chkLGAOrigin.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkLGAOrigin.Location = New System.Drawing.Point(11, 415)
        Me.chkLGAOrigin.Name = "chkLGAOrigin"
        Me.chkLGAOrigin.Size = New System.Drawing.Size(15, 14)
        Me.chkLGAOrigin.TabIndex = 28
        Me.chkLGAOrigin.UseVisualStyleBackColor = True
        '
        'chkSurname
        '
        Me.chkSurname.AutoSize = True
        Me.chkSurname.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSurname.Location = New System.Drawing.Point(11, 20)
        Me.chkSurname.Name = "chkSurname"
        Me.chkSurname.Size = New System.Drawing.Size(15, 14)
        Me.chkSurname.TabIndex = 27
        Me.chkSurname.UseVisualStyleBackColor = True
        '
        'DataGrid1
        '
        Me.DataGrid1.DataMember = ""
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Location = New System.Drawing.Point(229, 42)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.Size = New System.Drawing.Size(637, 354)
        Me.DataGrid1.TabIndex = 25
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.Window
        Me.GroupBox2.Controls.Add(Me.lblFullName)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(6, 446)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(859, 231)
        Me.GroupBox2.TabIndex = 18
        Me.GroupBox2.TabStop = False
        '
        'lblFullName
        '
        Me.lblFullName.AutoSize = True
        Me.lblFullName.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullName.ForeColor = System.Drawing.Color.Navy
        Me.lblFullName.Location = New System.Drawing.Point(331, 27)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(13, 18)
        Me.lblFullName.TabIndex = 25
        Me.lblFullName.Text = "."
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.MediumBlue
        Me.Label7.Location = New System.Drawing.Point(6, 145)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(843, 83)
        Me.Label7.TabIndex = 24
        Me.Label7.Text = resources.GetString("Label7.Text")
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(6, 83)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(843, 18)
        Me.Label6.TabIndex = 23
        Me.Label6.Text = "May I have your...(i.e check that information given tallies with the security que" & _
            "stion on  screen and click the box" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & ")" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(6, 119)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(843, 18)
        Me.Label5.TabIndex = 22
        Me.Label5.Text = "Thank you for your time. Have a pleasant day."
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 102)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(843, 18)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Thank for the information provided. I will now proceed with asking you for the mi" & _
            "ssing information."
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 48)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(843, 35)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = resources.GetString("Label3.Text")
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 29)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(328, 16)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "I am calling from Leadway Pensure PFA. Am I speaking with "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(174, 16)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Good morning/Good Afternoon"
        '
        'lblErrorName
        '
        Me.lblErrorName.AutoSize = True
        Me.lblErrorName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblErrorName.Location = New System.Drawing.Point(227, 398)
        Me.lblErrorName.Name = "lblErrorName"
        Me.lblErrorName.Size = New System.Drawing.Size(96, 16)
        Me.lblErrorName.TabIndex = 17
        Me.lblErrorName.Text = "You Selected ..."
        Me.lblErrorName.Visible = False
        '
        'pnlComponent
        '
        Me.pnlComponent.Controls.Add(Me.dcClient)
        Me.pnlComponent.Controls.Add(Me.dcSalaryStructure)
        Me.pnlComponent.Controls.Add(Me.lblCorrectData)
        Me.pnlComponent.Controls.Add(Me.dcLGA)
        Me.pnlComponent.Controls.Add(Me.btnUpdate)
        Me.pnlComponent.Controls.Add(Me.dcState)
        Me.pnlComponent.Controls.Add(Me.txtdate)
        Me.pnlComponent.Controls.Add(Me.txtContribution)
        Me.pnlComponent.Controls.Add(Me.txtOthers)
        Me.pnlComponent.Location = New System.Drawing.Point(228, 406)
        Me.pnlComponent.Name = "pnlComponent"
        Me.pnlComponent.Size = New System.Drawing.Size(637, 41)
        Me.pnlComponent.TabIndex = 16
        Me.pnlComponent.TabStop = False
        Me.pnlComponent.Visible = False
        '
        'dcClient
        '
        Me.dcClient.FormattingEnabled = True
        Me.dcClient.Location = New System.Drawing.Point(6, 10)
        Me.dcClient.Name = "dcClient"
        Me.dcClient.Size = New System.Drawing.Size(308, 24)
        Me.dcClient.TabIndex = 21
        '
        'dcSalaryStructure
        '
        Me.dcSalaryStructure.FormattingEnabled = True
        Me.dcSalaryStructure.Location = New System.Drawing.Point(5, 9)
        Me.dcSalaryStructure.Name = "dcSalaryStructure"
        Me.dcSalaryStructure.Size = New System.Drawing.Size(308, 24)
        Me.dcSalaryStructure.TabIndex = 18
        '
        'lblCorrectData
        '
        Me.lblCorrectData.AutoSize = True
        Me.lblCorrectData.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCorrectData.Location = New System.Drawing.Point(410, 10)
        Me.lblCorrectData.Name = "lblCorrectData"
        Me.lblCorrectData.Size = New System.Drawing.Size(20, 16)
        Me.lblCorrectData.TabIndex = 20
        Me.lblCorrectData.Text = "..."
        Me.lblCorrectData.Visible = False
        '
        'dcLGA
        '
        Me.dcLGA.FormattingEnabled = True
        Me.dcLGA.Location = New System.Drawing.Point(160, 11)
        Me.dcLGA.Name = "dcLGA"
        Me.dcLGA.Size = New System.Drawing.Size(151, 24)
        Me.dcLGA.TabIndex = 11
        '
        'dcState
        '
        Me.dcState.FormattingEnabled = True
        Me.dcState.Location = New System.Drawing.Point(6, 11)
        Me.dcState.Name = "dcState"
        Me.dcState.Size = New System.Drawing.Size(151, 24)
        Me.dcState.TabIndex = 12
        '
        'txtdate
        '
        Me.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtdate.Location = New System.Drawing.Point(6, 12)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.Size = New System.Drawing.Size(151, 20)
        Me.txtdate.TabIndex = 10
        '
        'txtContribution
        '
        Me.txtContribution.Location = New System.Drawing.Point(6, 12)
        Me.txtContribution.Name = "txtContribution"
        Me.txtContribution.Size = New System.Drawing.Size(186, 20)
        Me.txtContribution.TabIndex = 13
        '
        'txtOthers
        '
        Me.txtOthers.Location = New System.Drawing.Point(6, 13)
        Me.txtOthers.Name = "txtOthers"
        Me.txtOthers.Size = New System.Drawing.Size(186, 20)
        Me.txtOthers.TabIndex = 9
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 100
        Me.ToolTip1.ReshowDelay = 100
        '
        'contextMenuothers
        '
        Me.contextMenuothers.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LogOtherRequestToolStripMenuItem})
        Me.contextMenuothers.Name = "contextMenuothers"
        Me.contextMenuothers.Size = New System.Drawing.Size(173, 26)
        '
        'LogOtherRequestToolStripMenuItem
        '
        Me.LogOtherRequestToolStripMenuItem.Name = "LogOtherRequestToolStripMenuItem"
        Me.LogOtherRequestToolStripMenuItem.Size = New System.Drawing.Size(172, 22)
        Me.LogOtherRequestToolStripMenuItem.Text = "Log Other Request"
        '
        'btnFind
        '
        Me.btnFind.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.icon_next
        Me.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFind.Location = New System.Drawing.Point(229, 12)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(36, 21)
        Me.btnFind.TabIndex = 35
        Me.btnFind.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFind.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
        Me.btnClose.Location = New System.Drawing.Point(-3, 0)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(19, 18)
        Me.btnClose.TabIndex = 31
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnCall
        '
        Me.btnCall.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnCall.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCall.Image = Global.MasterLodgment.My.Resources.Resources.imagesCACWU6WA
        Me.btnCall.Location = New System.Drawing.Point(829, 13)
        Me.btnCall.Name = "btnCall"
        Me.btnCall.Size = New System.Drawing.Size(36, 27)
        Me.btnCall.TabIndex = 8
        Me.btnCall.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCall.UseVisualStyleBackColor = False
        '
        'btnNext
        '
        Me.btnNext.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNext.Image = Global.MasterLodgment.My.Resources.Resources.icon_next
        Me.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNext.Location = New System.Drawing.Point(229, 12)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(37, 21)
        Me.btnNext.TabIndex = 19
        Me.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnNext.UseVisualStyleBackColor = False
        Me.btnNext.Visible = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.update1
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUpdate.Location = New System.Drawing.Point(596, 10)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(34, 27)
        Me.btnUpdate.TabIndex = 19
        Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'frmDataCorrectionManual
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(876, 686)
        Me.ControlBox = False
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDataCorrectionManual"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gridquestion.ResumeLayout(False)
        Me.gridquestion.PerformLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.pnlComponent.ResumeLayout(False)
        Me.pnlComponent.PerformLayout()
        Me.contextMenuothers.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtContribution As System.Windows.Forms.TextBox
    Friend WithEvents dcState As System.Windows.Forms.ComboBox
    Friend WithEvents dcLGA As System.Windows.Forms.ComboBox
    Friend WithEvents txtdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtOthers As System.Windows.Forms.TextBox
    Friend WithEvents btnCall As System.Windows.Forms.Button
    Friend WithEvents pnlComponent As System.Windows.Forms.GroupBox
    Friend WithEvents lblErrorName As System.Windows.Forms.Label
    Friend WithEvents dcSalaryStructure As System.Windows.Forms.ComboBox
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents lblCorrectData As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnNext As System.Windows.Forms.Button
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents gridquestion As System.Windows.Forms.GroupBox
    Friend WithEvents chkFirstName As System.Windows.Forms.CheckBox
    Friend WithEvents chkStateOrigin As System.Windows.Forms.CheckBox
    Friend WithEvents chMonthOfBirth As System.Windows.Forms.CheckBox
    Friend WithEvents chYearOfBirth As System.Windows.Forms.CheckBox
    Friend WithEvents chkLGAOrigin As System.Windows.Forms.CheckBox
    Friend WithEvents chkSurname As System.Windows.Forms.CheckBox
    Friend WithEvents lblPhoneNo As System.Windows.Forms.Label
    Friend WithEvents lblPIN As System.Windows.Forms.Label
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents dcClient As System.Windows.Forms.ComboBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents lblFullName As System.Windows.Forms.Label
    Friend WithEvents contextMenuothers As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents LogOtherRequestToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtPhoneNo As System.Windows.Forms.TextBox
    Friend WithEvents txtPIN As System.Windows.Forms.TextBox
    Friend WithEvents txtMemberPIN As System.Windows.Forms.TextBox
    Friend WithEvents btnFind As System.Windows.Forms.Button

End Class
