<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInternalControl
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInternalControl))
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.GroupBox7 = New System.Windows.Forms.GroupBox
Me.rdBlack = New System.Windows.Forms.RadioButton
Me.rdAll = New System.Windows.Forms.RadioButton
Me.rdBlue = New System.Windows.Forms.RadioButton
Me.rdPurple = New System.Windows.Forms.RadioButton
Me.rdGreen = New System.Windows.Forms.RadioButton
Me.rdTorquise = New System.Windows.Forms.RadioButton
Me.rdOrange = New System.Windows.Forms.RadioButton
Me.rdRed = New System.Windows.Forms.RadioButton
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.Label19 = New System.Windows.Forms.Label
Me.txtIntPenalty = New System.Windows.Forms.TextBox
Me.Label18 = New System.Windows.Forms.Label
Me.Label17 = New System.Windows.Forms.Label
Me.Label14 = New System.Windows.Forms.Label
Me.Label15 = New System.Windows.Forms.Label
Me.txtIntProcessed = New System.Windows.Forms.TextBox
Me.Label16 = New System.Windows.Forms.Label
Me.txtIntBalance = New System.Windows.Forms.TextBox
Me.txtIntOutStanding = New System.Windows.Forms.TextBox
Me.Panel1 = New System.Windows.Forms.Panel
Me.Label9 = New System.Windows.Forms.Label
Me.Label5 = New System.Windows.Forms.Label
Me.txtProcessed = New System.Windows.Forms.TextBox
Me.Label8 = New System.Windows.Forms.Label
Me.Label7 = New System.Windows.Forms.Label
Me.Label6 = New System.Windows.Forms.Label
Me.Label4 = New System.Windows.Forms.Label
Me.Label3 = New System.Windows.Forms.Label
Me.txtbalance = New System.Windows.Forms.TextBox
Me.txtReversal = New System.Windows.Forms.TextBox
Me.txtRefund = New System.Windows.Forms.TextBox
Me.txtOustanding = New System.Windows.Forms.TextBox
Me.txtdesc = New System.Windows.Forms.TextBox
Me.txtLodgementAmt = New System.Windows.Forms.TextBox
Me.lblSchedule = New System.Windows.Forms.Label
Me.lblVerification = New System.Windows.Forms.Label
Me.lblLedgmentID = New System.Windows.Forms.Label
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.txtLodgmentIDs = New System.Windows.Forms.RichTextBox
Me.rdLodgmentID = New System.Windows.Forms.RadioButton
Me.Label20 = New System.Windows.Forms.Label
Me.txtLodgmentID = New System.Windows.Forms.TextBox
Me.btnBrowse = New System.Windows.Forms.Button
Me.btnDebitTCF = New System.Windows.Forms.Button
Me.btnDeSelect = New System.Windows.Forms.Button
Me.btnSelect = New System.Windows.Forms.Button
Me.btnMovement = New System.Windows.Forms.Button
Me.Label13 = New System.Windows.Forms.Label
Me.cbClients = New System.Windows.Forms.ComboBox
Me.txtClientName = New System.Windows.Forms.TextBox
Me.rdClient = New System.Windows.Forms.RadioButton
Me.Label12 = New System.Windows.Forms.Label
Me.btnMerge = New System.Windows.Forms.Button
Me.btnUploadCSV = New System.Windows.Forms.Button
Me.rdAmt = New System.Windows.Forms.RadioButton
Me.rdEmpName = New System.Windows.Forms.RadioButton
Me.Label11 = New System.Windows.Forms.Label
Me.txtAmount = New System.Windows.Forms.TextBox
Me.Label10 = New System.Windows.Forms.Label
Me.txtEmpName = New System.Windows.Forms.TextBox
Me.btnSearch = New System.Windows.Forms.Button
Me.btnFAD = New System.Windows.Forms.Button
Me.btnAccount = New System.Windows.Forms.Button
Me.btnVerification = New System.Windows.Forms.Button
Me.btnCSD = New System.Windows.Forms.Button
Me.GroupBox5 = New System.Windows.Forms.GroupBox
Me.lnkSave = New System.Windows.Forms.LinkLabel
Me.btnLoad = New System.Windows.Forms.Button
Me.Label2 = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.GroupBox6 = New System.Windows.Forms.GroupBox
Me.gridContribution = New System.Windows.Forms.DataGridView
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.DataGrid1 = New System.Windows.Forms.DataGrid
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.Label21 = New System.Windows.Forms.Label
Me.txtTCFMovement = New System.Windows.Forms.TextBox
Me.GroupBox1.SuspendLayout()
Me.GroupBox7.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.GroupBox5.SuspendLayout()
Me.GroupBox6.SuspendLayout()
CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox4.SuspendLayout()
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox1.Controls.Add(Me.GroupBox7)
Me.GroupBox1.Controls.Add(Me.GroupBox3)
Me.GroupBox1.Controls.Add(Me.lblSchedule)
Me.GroupBox1.Controls.Add(Me.lblVerification)
Me.GroupBox1.Controls.Add(Me.lblLedgmentID)
Me.GroupBox1.Controls.Add(Me.GroupBox2)
Me.GroupBox1.Controls.Add(Me.GroupBox5)
Me.GroupBox1.Controls.Add(Me.GroupBox6)
Me.GroupBox1.Location = New System.Drawing.Point(3, -13)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(1093, 710)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'GroupBox7
'
Me.GroupBox7.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox7.Controls.Add(Me.rdBlack)
Me.GroupBox7.Controls.Add(Me.rdAll)
Me.GroupBox7.Controls.Add(Me.rdBlue)
Me.GroupBox7.Controls.Add(Me.rdPurple)
Me.GroupBox7.Controls.Add(Me.rdGreen)
Me.GroupBox7.Controls.Add(Me.rdTorquise)
Me.GroupBox7.Controls.Add(Me.rdOrange)
Me.GroupBox7.Controls.Add(Me.rdRed)
Me.GroupBox7.Location = New System.Drawing.Point(7, 52)
Me.GroupBox7.Name = "GroupBox7"
Me.GroupBox7.Size = New System.Drawing.Size(1080, 35)
Me.GroupBox7.TabIndex = 51
Me.GroupBox7.TabStop = False
Me.GroupBox7.Text = "Color Search"
'
'rdBlack
'
Me.rdBlack.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdBlack.AutoSize = True
Me.rdBlack.BackColor = System.Drawing.Color.Black
Me.rdBlack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdBlack.Location = New System.Drawing.Point(765, 11)
Me.rdBlack.Name = "rdBlack"
Me.rdBlack.Size = New System.Drawing.Size(28, 20)
Me.rdBlack.TabIndex = 7
Me.rdBlack.Text = " "
Me.rdBlack.UseVisualStyleBackColor = False
'
'rdAll
'
Me.rdAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdAll.AutoSize = True
Me.rdAll.BackColor = System.Drawing.SystemColors.Control
Me.rdAll.Checked = True
Me.rdAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdAll.Location = New System.Drawing.Point(719, 11)
Me.rdAll.Name = "rdAll"
Me.rdAll.Size = New System.Drawing.Size(35, 20)
Me.rdAll.TabIndex = 6
Me.rdAll.TabStop = True
Me.rdAll.Text = "All"
Me.rdAll.UseVisualStyleBackColor = False
'
'rdBlue
'
Me.rdBlue.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdBlue.AutoSize = True
Me.rdBlue.BackColor = System.Drawing.Color.Blue
Me.rdBlue.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdBlue.Location = New System.Drawing.Point(1041, 11)
Me.rdBlue.Name = "rdBlue"
Me.rdBlue.Size = New System.Drawing.Size(28, 20)
Me.rdBlue.TabIndex = 5
Me.rdBlue.Text = " "
Me.rdBlue.UseVisualStyleBackColor = False
'
'rdPurple
'
Me.rdPurple.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdPurple.AutoSize = True
Me.rdPurple.BackColor = System.Drawing.Color.Purple
Me.rdPurple.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdPurple.Location = New System.Drawing.Point(995, 11)
Me.rdPurple.Name = "rdPurple"
Me.rdPurple.Size = New System.Drawing.Size(28, 20)
Me.rdPurple.TabIndex = 4
Me.rdPurple.Text = " "
Me.rdPurple.UseVisualStyleBackColor = False
'
'rdGreen
'
Me.rdGreen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdGreen.AutoSize = True
Me.rdGreen.BackColor = System.Drawing.Color.Green
Me.rdGreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdGreen.Location = New System.Drawing.Point(949, 11)
Me.rdGreen.Name = "rdGreen"
Me.rdGreen.Size = New System.Drawing.Size(28, 20)
Me.rdGreen.TabIndex = 3
Me.rdGreen.Text = " "
Me.rdGreen.UseVisualStyleBackColor = False
'
'rdTorquise
'
Me.rdTorquise.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdTorquise.AutoSize = True
Me.rdTorquise.BackColor = System.Drawing.Color.Brown
Me.rdTorquise.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdTorquise.Location = New System.Drawing.Point(903, 11)
Me.rdTorquise.Name = "rdTorquise"
Me.rdTorquise.Size = New System.Drawing.Size(28, 20)
Me.rdTorquise.TabIndex = 2
Me.rdTorquise.Text = " "
Me.rdTorquise.UseVisualStyleBackColor = False
'
'rdOrange
'
Me.rdOrange.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdOrange.AutoSize = True
Me.rdOrange.BackColor = System.Drawing.Color.Orange
Me.rdOrange.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdOrange.Location = New System.Drawing.Point(857, 11)
Me.rdOrange.Name = "rdOrange"
Me.rdOrange.Size = New System.Drawing.Size(28, 20)
Me.rdOrange.TabIndex = 1
Me.rdOrange.Text = " "
Me.rdOrange.UseVisualStyleBackColor = False
'
'rdRed
'
Me.rdRed.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdRed.AutoSize = True
Me.rdRed.BackColor = System.Drawing.Color.Red
Me.rdRed.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdRed.Location = New System.Drawing.Point(811, 11)
Me.rdRed.Name = "rdRed"
Me.rdRed.Size = New System.Drawing.Size(28, 20)
Me.rdRed.TabIndex = 0
Me.rdRed.Text = " "
Me.rdRed.UseVisualStyleBackColor = False
'
'GroupBox3
'
Me.GroupBox3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox3.Controls.Add(Me.Label21)
Me.GroupBox3.Controls.Add(Me.txtTCFMovement)
Me.GroupBox3.Controls.Add(Me.Label19)
Me.GroupBox3.Controls.Add(Me.txtIntPenalty)
Me.GroupBox3.Controls.Add(Me.Label18)
Me.GroupBox3.Controls.Add(Me.Label17)
Me.GroupBox3.Controls.Add(Me.Label14)
Me.GroupBox3.Controls.Add(Me.Label15)
Me.GroupBox3.Controls.Add(Me.txtIntProcessed)
Me.GroupBox3.Controls.Add(Me.Label16)
Me.GroupBox3.Controls.Add(Me.txtIntBalance)
Me.GroupBox3.Controls.Add(Me.txtIntOutStanding)
Me.GroupBox3.Controls.Add(Me.Panel1)
Me.GroupBox3.Controls.Add(Me.Label9)
Me.GroupBox3.Controls.Add(Me.Label5)
Me.GroupBox3.Controls.Add(Me.txtProcessed)
Me.GroupBox3.Controls.Add(Me.Label8)
Me.GroupBox3.Controls.Add(Me.Label7)
Me.GroupBox3.Controls.Add(Me.Label6)
Me.GroupBox3.Controls.Add(Me.Label4)
Me.GroupBox3.Controls.Add(Me.Label3)
Me.GroupBox3.Controls.Add(Me.txtbalance)
Me.GroupBox3.Controls.Add(Me.txtReversal)
Me.GroupBox3.Controls.Add(Me.txtRefund)
Me.GroupBox3.Controls.Add(Me.txtOustanding)
Me.GroupBox3.Controls.Add(Me.txtdesc)
Me.GroupBox3.Controls.Add(Me.txtLodgementAmt)
Me.GroupBox3.Location = New System.Drawing.Point(7, 551)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(1082, 152)
Me.GroupBox3.TabIndex = 48
Me.GroupBox3.TabStop = False
'
'Label19
'
Me.Label19.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label19.AutoSize = True
Me.Label19.Location = New System.Drawing.Point(828, 31)
Me.Label19.Name = "Label19"
Me.Label19.Size = New System.Drawing.Size(45, 16)
Me.Label19.TabIndex = 61
Me.Label19.Text = "Panelty"
'
'txtIntPenalty
'
Me.txtIntPenalty.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtIntPenalty.BackColor = System.Drawing.SystemColors.Control
Me.txtIntPenalty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtIntPenalty.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtIntPenalty.Location = New System.Drawing.Point(895, 29)
Me.txtIntPenalty.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtIntPenalty.Name = "txtIntPenalty"
Me.txtIntPenalty.ReadOnly = True
Me.txtIntPenalty.Size = New System.Drawing.Size(179, 22)
Me.txtIntPenalty.TabIndex = 60
'
'Label18
'
Me.Label18.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label18.AutoSize = True
Me.Label18.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label18.Location = New System.Drawing.Point(875, 11)
Me.Label18.Name = "Label18"
Me.Label18.Size = New System.Drawing.Size(94, 16)
Me.Label18.TabIndex = 59
Me.Label18.Text = "Penalty Interest"
'
'Label17
'
Me.Label17.AutoSize = True
Me.Label17.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label17.Location = New System.Drawing.Point(212, 11)
Me.Label17.Name = "Label17"
Me.Label17.Size = New System.Drawing.Size(119, 16)
Me.Label17.TabIndex = 58
Me.Label17.Text = "Normal Contribution"
'
'Label14
'
Me.Label14.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label14.AutoSize = True
Me.Label14.Location = New System.Drawing.Point(804, 120)
Me.Label14.Name = "Label14"
Me.Label14.Size = New System.Drawing.Size(70, 16)
Me.Label14.TabIndex = 57
Me.Label14.Text = "Outstanding"
'
'Label15
'
Me.Label15.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label15.AutoSize = True
Me.Label15.Location = New System.Drawing.Point(815, 92)
Me.Label15.Name = "Label15"
Me.Label15.Size = New System.Drawing.Size(59, 16)
Me.Label15.TabIndex = 56
Me.Label15.Text = "Processed"
'
'txtIntProcessed
'
Me.txtIntProcessed.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtIntProcessed.BackColor = System.Drawing.SystemColors.Control
Me.txtIntProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtIntProcessed.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtIntProcessed.Location = New System.Drawing.Point(895, 87)
Me.txtIntProcessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtIntProcessed.Name = "txtIntProcessed"
Me.txtIntProcessed.ReadOnly = True
Me.txtIntProcessed.Size = New System.Drawing.Size(179, 22)
Me.txtIntProcessed.TabIndex = 55
'
'Label16
'
Me.Label16.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label16.AutoSize = True
Me.Label16.Location = New System.Drawing.Point(828, 61)
Me.Label16.Name = "Label16"
Me.Label16.Size = New System.Drawing.Size(46, 16)
Me.Label16.TabIndex = 54
Me.Label16.Text = "Balance"
'
'txtIntBalance
'
Me.txtIntBalance.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtIntBalance.BackColor = System.Drawing.SystemColors.Control
Me.txtIntBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtIntBalance.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtIntBalance.Location = New System.Drawing.Point(895, 58)
Me.txtIntBalance.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtIntBalance.Name = "txtIntBalance"
Me.txtIntBalance.ReadOnly = True
Me.txtIntBalance.Size = New System.Drawing.Size(179, 22)
Me.txtIntBalance.TabIndex = 53
'
'txtIntOutStanding
'
Me.txtIntOutStanding.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtIntOutStanding.BackColor = System.Drawing.SystemColors.Control
Me.txtIntOutStanding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtIntOutStanding.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtIntOutStanding.Location = New System.Drawing.Point(895, 116)
Me.txtIntOutStanding.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtIntOutStanding.Name = "txtIntOutStanding"
Me.txtIntOutStanding.ReadOnly = True
Me.txtIntOutStanding.Size = New System.Drawing.Size(179, 22)
Me.txtIntOutStanding.TabIndex = 52
'
'Panel1
'
Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.Panel1.Location = New System.Drawing.Point(797, 12)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(3, 138)
Me.Panel1.TabIndex = 51
'
'Label9
'
Me.Label9.AutoSize = True
Me.Label9.Location = New System.Drawing.Point(431, 117)
Me.Label9.Name = "Label9"
Me.Label9.Size = New System.Drawing.Size(70, 16)
Me.Label9.TabIndex = 50
Me.Label9.Text = "Outstanding"
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(442, 62)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(59, 16)
Me.Label5.TabIndex = 49
Me.Label5.Text = "Processed"
'
'txtProcessed
'
Me.txtProcessed.BackColor = System.Drawing.SystemColors.Control
Me.txtProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtProcessed.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtProcessed.Location = New System.Drawing.Point(507, 59)
Me.txtProcessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtProcessed.Name = "txtProcessed"
Me.txtProcessed.ReadOnly = True
Me.txtProcessed.Size = New System.Drawing.Size(179, 22)
Me.txtProcessed.TabIndex = 48
'
'Label8
'
Me.Label8.AutoSize = True
Me.Label8.Location = New System.Drawing.Point(455, 31)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(46, 16)
Me.Label8.TabIndex = 47
Me.Label8.Text = "Balance"
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Location = New System.Drawing.Point(6, 124)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(42, 16)
Me.Label7.TabIndex = 46
Me.Label7.Text = "Refund"
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(6, 88)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(50, 16)
Me.Label6.TabIndex = 45
Me.Label6.Text = "Reversal"
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(5, 30)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(66, 16)
Me.Label4.TabIndex = 44
Me.Label4.Text = "Description"
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(6, 61)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(63, 16)
Me.Label3.TabIndex = 43
Me.Label3.Text = "Lodgement"
'
'txtbalance
'
Me.txtbalance.BackColor = System.Drawing.SystemColors.Control
Me.txtbalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtbalance.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtbalance.Location = New System.Drawing.Point(507, 31)
Me.txtbalance.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtbalance.Name = "txtbalance"
Me.txtbalance.ReadOnly = True
Me.txtbalance.Size = New System.Drawing.Size(179, 22)
Me.txtbalance.TabIndex = 42
'
'txtReversal
'
Me.txtReversal.BackColor = System.Drawing.SystemColors.Control
Me.txtReversal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtReversal.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtReversal.Location = New System.Drawing.Point(71, 89)
Me.txtReversal.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtReversal.Name = "txtReversal"
Me.txtReversal.ReadOnly = True
Me.txtReversal.Size = New System.Drawing.Size(179, 22)
Me.txtReversal.TabIndex = 41
'
'txtRefund
'
Me.txtRefund.BackColor = System.Drawing.SystemColors.Control
Me.txtRefund.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtRefund.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtRefund.Location = New System.Drawing.Point(71, 117)
Me.txtRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtRefund.Name = "txtRefund"
Me.txtRefund.ReadOnly = True
Me.txtRefund.Size = New System.Drawing.Size(179, 22)
Me.txtRefund.TabIndex = 40
'
'txtOustanding
'
Me.txtOustanding.BackColor = System.Drawing.SystemColors.Control
Me.txtOustanding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtOustanding.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtOustanding.Location = New System.Drawing.Point(507, 114)
Me.txtOustanding.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtOustanding.Name = "txtOustanding"
Me.txtOustanding.ReadOnly = True
Me.txtOustanding.Size = New System.Drawing.Size(179, 22)
Me.txtOustanding.TabIndex = 39
'
'txtdesc
'
Me.txtdesc.BackColor = System.Drawing.SystemColors.Control
Me.txtdesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtdesc.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtdesc.Location = New System.Drawing.Point(71, 30)
Me.txtdesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdesc.Name = "txtdesc"
Me.txtdesc.ReadOnly = True
Me.txtdesc.Size = New System.Drawing.Size(371, 22)
Me.txtdesc.TabIndex = 38
'
'txtLodgementAmt
'
Me.txtLodgementAmt.BackColor = System.Drawing.SystemColors.Control
Me.txtLodgementAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtLodgementAmt.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtLodgementAmt.Location = New System.Drawing.Point(71, 61)
Me.txtLodgementAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLodgementAmt.Name = "txtLodgementAmt"
Me.txtLodgementAmt.ReadOnly = True
Me.txtLodgementAmt.Size = New System.Drawing.Size(179, 22)
Me.txtLodgementAmt.TabIndex = 37
'
'lblSchedule
'
Me.lblSchedule.AutoSize = True
Me.lblSchedule.Font = New System.Drawing.Font("Times New Roman", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblSchedule.Location = New System.Drawing.Point(208, 439)
Me.lblSchedule.Name = "lblSchedule"
Me.lblSchedule.Size = New System.Drawing.Size(35, 11)
Me.lblSchedule.TabIndex = 47
Me.lblSchedule.Text = "Schedule"
Me.lblSchedule.Visible = False
'
'lblVerification
'
Me.lblVerification.AutoSize = True
Me.lblVerification.Font = New System.Drawing.Font("Times New Roman", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblVerification.Location = New System.Drawing.Point(261, 439)
Me.lblVerification.Name = "lblVerification"
Me.lblVerification.Size = New System.Drawing.Size(46, 11)
Me.lblVerification.TabIndex = 46
Me.lblVerification.Text = "Verification"
Me.lblVerification.Visible = False
'
'lblLedgmentID
'
Me.lblLedgmentID.AutoSize = True
Me.lblLedgmentID.Font = New System.Drawing.Font("Times New Roman", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblLedgmentID.Location = New System.Drawing.Point(146, 439)
Me.lblLedgmentID.Name = "lblLedgmentID"
Me.lblLedgmentID.Size = New System.Drawing.Size(48, 11)
Me.lblLedgmentID.TabIndex = 45
Me.lblLedgmentID.Text = "LedgmentID"
Me.lblLedgmentID.Visible = False
'
'GroupBox2
'
Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox2.Controls.Add(Me.txtLodgmentIDs)
Me.GroupBox2.Controls.Add(Me.rdLodgmentID)
Me.GroupBox2.Controls.Add(Me.Label20)
Me.GroupBox2.Controls.Add(Me.txtLodgmentID)
Me.GroupBox2.Controls.Add(Me.btnBrowse)
Me.GroupBox2.Controls.Add(Me.btnDebitTCF)
Me.GroupBox2.Controls.Add(Me.btnDeSelect)
Me.GroupBox2.Controls.Add(Me.btnSelect)
Me.GroupBox2.Controls.Add(Me.btnMovement)
Me.GroupBox2.Controls.Add(Me.Label13)
Me.GroupBox2.Controls.Add(Me.cbClients)
Me.GroupBox2.Controls.Add(Me.txtClientName)
Me.GroupBox2.Controls.Add(Me.rdClient)
Me.GroupBox2.Controls.Add(Me.Label12)
Me.GroupBox2.Controls.Add(Me.btnMerge)
Me.GroupBox2.Controls.Add(Me.btnUploadCSV)
Me.GroupBox2.Controls.Add(Me.rdAmt)
Me.GroupBox2.Controls.Add(Me.rdEmpName)
Me.GroupBox2.Controls.Add(Me.Label11)
Me.GroupBox2.Controls.Add(Me.txtAmount)
Me.GroupBox2.Controls.Add(Me.Label10)
Me.GroupBox2.Controls.Add(Me.txtEmpName)
Me.GroupBox2.Controls.Add(Me.btnSearch)
Me.GroupBox2.Controls.Add(Me.btnFAD)
Me.GroupBox2.Controls.Add(Me.btnAccount)
Me.GroupBox2.Controls.Add(Me.btnVerification)
Me.GroupBox2.Controls.Add(Me.btnCSD)
Me.GroupBox2.Location = New System.Drawing.Point(6, 488)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(1083, 63)
Me.GroupBox2.TabIndex = 44
Me.GroupBox2.TabStop = False
'
'txtLodgmentIDs
'
Me.txtLodgmentIDs.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtLodgmentIDs.Location = New System.Drawing.Point(351, 10)
Me.txtLodgmentIDs.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLodgmentIDs.Name = "txtLodgmentIDs"
Me.txtLodgmentIDs.Size = New System.Drawing.Size(179, 34)
Me.txtLodgmentIDs.TabIndex = 62
Me.txtLodgmentIDs.Text = ""
'
'rdLodgmentID
'
Me.rdLodgmentID.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdLodgmentID.AutoSize = True
Me.rdLodgmentID.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdLodgmentID.Location = New System.Drawing.Point(332, 13)
Me.rdLodgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdLodgmentID.Name = "rdLodgmentID"
Me.rdLodgmentID.Size = New System.Drawing.Size(13, 12)
Me.rdLodgmentID.TabIndex = 45
Me.rdLodgmentID.TabStop = True
Me.rdLodgmentID.UseVisualStyleBackColor = True
'
'Label20
'
Me.Label20.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label20.AutoSize = True
Me.Label20.Location = New System.Drawing.Point(249, 13)
Me.Label20.Name = "Label20"
Me.Label20.Size = New System.Drawing.Size(84, 16)
Me.Label20.TabIndex = 44
Me.Label20.Text = "Lodgment ID(s)"
'
'txtLodgmentID
'
Me.txtLodgmentID.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtLodgmentID.BackColor = System.Drawing.SystemColors.Control
Me.txtLodgmentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtLodgmentID.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtLodgmentID.Location = New System.Drawing.Point(439, 13)
Me.txtLodgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLodgmentID.Name = "txtLodgmentID"
Me.txtLodgmentID.ReadOnly = True
Me.txtLodgmentID.Size = New System.Drawing.Size(90, 21)
Me.txtLodgmentID.TabIndex = 43
'
'btnBrowse
'
Me.btnBrowse.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnBrowse.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnBrowse.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn
Me.btnBrowse.Location = New System.Drawing.Point(220, 13)
Me.btnBrowse.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnBrowse.Name = "btnBrowse"
Me.btnBrowse.Size = New System.Drawing.Size(23, 21)
Me.btnBrowse.TabIndex = 42
Me.btnBrowse.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnBrowse.UseVisualStyleBackColor = False
Me.btnBrowse.Visible = False
'
'btnDebitTCF
'
Me.btnDebitTCF.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnDebitTCF.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnDebitTCF.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnDebitTCF.Image = Global.MasterLodgment.My.Resources.Resources._118677_matte_grey_square_icon_arrows_arrow_circle_refresh
Me.btnDebitTCF.Location = New System.Drawing.Point(188, 13)
Me.btnDebitTCF.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnDebitTCF.Name = "btnDebitTCF"
Me.btnDebitTCF.Size = New System.Drawing.Size(27, 21)
Me.btnDebitTCF.TabIndex = 41
Me.btnDebitTCF.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnDebitTCF.UseVisualStyleBackColor = False
Me.btnDebitTCF.Visible = False
'
'btnDeSelect
'
Me.btnDeSelect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnDeSelect.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnDeSelect.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnDeSelect.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnDeSelect.Location = New System.Drawing.Point(115, 13)
Me.btnDeSelect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnDeSelect.Name = "btnDeSelect"
Me.btnDeSelect.Size = New System.Drawing.Size(23, 21)
Me.btnDeSelect.TabIndex = 40
Me.btnDeSelect.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnDeSelect.UseVisualStyleBackColor = False
Me.btnDeSelect.Visible = False
'
'btnSelect
'
Me.btnSelect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnSelect.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnSelect.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnSelect.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon4
Me.btnSelect.Location = New System.Drawing.Point(88, 13)
Me.btnSelect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnSelect.Name = "btnSelect"
Me.btnSelect.Size = New System.Drawing.Size(23, 21)
Me.btnSelect.TabIndex = 39
Me.btnSelect.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnSelect.UseVisualStyleBackColor = False
Me.btnSelect.Visible = False
'
'btnMovement
'
Me.btnMovement.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnMovement.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnMovement.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnMovement.Image = Global.MasterLodgment.My.Resources.Resources.icon_next
Me.btnMovement.Location = New System.Drawing.Point(141, 13)
Me.btnMovement.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnMovement.Name = "btnMovement"
Me.btnMovement.Size = New System.Drawing.Size(42, 21)
Me.btnMovement.TabIndex = 38
Me.btnMovement.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnMovement.UseVisualStyleBackColor = False
Me.btnMovement.Visible = False
'
'Label13
'
Me.Label13.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label13.AutoSize = True
Me.Label13.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label13.Location = New System.Drawing.Point(473, 45)
Me.Label13.Name = "Label13"
Me.Label13.Size = New System.Drawing.Size(55, 16)
Me.Label13.TabIndex = 37
Me.Label13.Text = "Search By"
'
'cbClients
'
Me.cbClients.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.cbClients.FormattingEnabled = True
Me.cbClients.Location = New System.Drawing.Point(663, 37)
Me.cbClients.Name = "cbClients"
Me.cbClients.Size = New System.Drawing.Size(412, 24)
Me.cbClients.TabIndex = 36
'
'txtClientName
'
Me.txtClientName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtClientName.BackColor = System.Drawing.SystemColors.Control
Me.txtClientName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtClientName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtClientName.Location = New System.Drawing.Point(537, 38)
Me.txtClientName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtClientName.Name = "txtClientName"
Me.txtClientName.Size = New System.Drawing.Size(122, 20)
Me.txtClientName.TabIndex = 35
'
'rdClient
'
Me.rdClient.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdClient.AutoSize = True
Me.rdClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdClient.Location = New System.Drawing.Point(608, 13)
Me.rdClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdClient.Name = "rdClient"
Me.rdClient.Size = New System.Drawing.Size(13, 12)
Me.rdClient.TabIndex = 34
Me.rdClient.TabStop = True
Me.rdClient.UseVisualStyleBackColor = True
'
'Label12
'
Me.Label12.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label12.AutoSize = True
Me.Label12.Location = New System.Drawing.Point(539, 13)
Me.Label12.Name = "Label12"
Me.Label12.Size = New System.Drawing.Size(67, 16)
Me.Label12.TabIndex = 33
Me.Label12.Text = "Client Name"
'
'btnMerge
'
Me.btnMerge.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnMerge.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnMerge.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnMerge.Image = Global.MasterLodgment.My.Resources.Resources.CNFNOT
Me.btnMerge.Location = New System.Drawing.Point(32, 13)
Me.btnMerge.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnMerge.Name = "btnMerge"
Me.btnMerge.Size = New System.Drawing.Size(23, 21)
Me.btnMerge.TabIndex = 32
Me.btnMerge.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnMerge.UseVisualStyleBackColor = False
Me.btnMerge.Visible = False
'
'btnUploadCSV
'
Me.btnUploadCSV.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnUploadCSV.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUploadCSV.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUploadCSV.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnUploadCSV.Location = New System.Drawing.Point(54, 13)
Me.btnUploadCSV.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUploadCSV.Name = "btnUploadCSV"
Me.btnUploadCSV.Size = New System.Drawing.Size(23, 21)
Me.btnUploadCSV.TabIndex = 31
Me.btnUploadCSV.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnUploadCSV.UseVisualStyleBackColor = False
Me.btnUploadCSV.Visible = False
'
'rdAmt
'
Me.rdAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdAmt.AutoSize = True
Me.rdAmt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdAmt.Location = New System.Drawing.Point(674, 13)
Me.rdAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdAmt.Name = "rdAmt"
Me.rdAmt.Size = New System.Drawing.Size(13, 12)
Me.rdAmt.TabIndex = 30
Me.rdAmt.TabStop = True
Me.rdAmt.UseVisualStyleBackColor = True
'
'rdEmpName
'
Me.rdEmpName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdEmpName.AutoSize = True
Me.rdEmpName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdEmpName.Location = New System.Drawing.Point(879, 13)
Me.rdEmpName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdEmpName.Name = "rdEmpName"
Me.rdEmpName.Size = New System.Drawing.Size(13, 12)
Me.rdEmpName.TabIndex = 29
Me.rdEmpName.TabStop = True
Me.rdEmpName.UseVisualStyleBackColor = True
'
'Label11
'
Me.Label11.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label11.AutoSize = True
Me.Label11.Location = New System.Drawing.Point(625, 13)
Me.Label11.Name = "Label11"
Me.Label11.Size = New System.Drawing.Size(45, 16)
Me.Label11.TabIndex = 28
Me.Label11.Text = "Amount"
'
'txtAmount
'
Me.txtAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtAmount.BackColor = System.Drawing.SystemColors.Control
Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtAmount.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtAmount.Location = New System.Drawing.Point(691, 13)
Me.txtAmount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtAmount.Name = "txtAmount"
Me.txtAmount.ReadOnly = True
Me.txtAmount.Size = New System.Drawing.Size(122, 21)
Me.txtAmount.TabIndex = 27
'
'Label10
'
Me.Label10.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label10.AutoSize = True
Me.Label10.Location = New System.Drawing.Point(821, 13)
Me.Label10.Name = "Label10"
Me.Label10.Size = New System.Drawing.Size(57, 16)
Me.Label10.TabIndex = 21
Me.Label10.Text = "Narration"
'
'txtEmpName
'
Me.txtEmpName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtEmpName.BackColor = System.Drawing.SystemColors.Control
Me.txtEmpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtEmpName.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtEmpName.Location = New System.Drawing.Point(896, 13)
Me.txtEmpName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEmpName.Name = "txtEmpName"
Me.txtEmpName.ReadOnly = True
Me.txtEmpName.Size = New System.Drawing.Size(149, 21)
Me.txtEmpName.TabIndex = 20
'
'btnSearch
'
Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnSearch.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnSearch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnSearch.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnSearch.Location = New System.Drawing.Point(1051, 13)
Me.btnSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnSearch.Name = "btnSearch"
Me.btnSearch.Size = New System.Drawing.Size(24, 21)
Me.btnSearch.TabIndex = 19
Me.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnSearch.UseVisualStyleBackColor = False
'
'btnFAD
'
Me.btnFAD.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnFAD.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFAD.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnFAD.Image = Global.MasterLodgment.My.Resources.Resources.about
Me.btnFAD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnFAD.Location = New System.Drawing.Point(10, 13)
Me.btnFAD.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFAD.Name = "btnFAD"
Me.btnFAD.Size = New System.Drawing.Size(23, 21)
Me.btnFAD.TabIndex = 18
Me.btnFAD.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnFAD.UseVisualStyleBackColor = False
Me.btnFAD.Visible = False
'
'btnAccount
'
Me.btnAccount.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnAccount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnAccount.Image = Global.MasterLodgment.My.Resources.Resources.about
Me.btnAccount.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnAccount.Location = New System.Drawing.Point(10, 13)
Me.btnAccount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnAccount.Name = "btnAccount"
Me.btnAccount.Size = New System.Drawing.Size(23, 21)
Me.btnAccount.TabIndex = 17
Me.btnAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnAccount.UseVisualStyleBackColor = False
Me.btnAccount.Visible = False
'
'btnVerification
'
Me.btnVerification.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnVerification.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnVerification.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnVerification.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnVerification.Image = Global.MasterLodgment.My.Resources.Resources.about
Me.btnVerification.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnVerification.Location = New System.Drawing.Point(10, 13)
Me.btnVerification.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnVerification.Name = "btnVerification"
Me.btnVerification.Size = New System.Drawing.Size(23, 21)
Me.btnVerification.TabIndex = 16
Me.btnVerification.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnVerification.UseVisualStyleBackColor = False
Me.btnVerification.Visible = False
'
'btnCSD
'
Me.btnCSD.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnCSD.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnCSD.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnCSD.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnCSD.Image = Global.MasterLodgment.My.Resources.Resources.about
Me.btnCSD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnCSD.Location = New System.Drawing.Point(10, 13)
Me.btnCSD.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnCSD.Name = "btnCSD"
Me.btnCSD.Size = New System.Drawing.Size(23, 21)
Me.btnCSD.TabIndex = 15
Me.btnCSD.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnCSD.UseVisualStyleBackColor = False
Me.btnCSD.Visible = False
'
'GroupBox5
'
Me.GroupBox5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox5.Controls.Add(Me.lnkSave)
Me.GroupBox5.Controls.Add(Me.btnLoad)
Me.GroupBox5.Controls.Add(Me.Label2)
Me.GroupBox5.Controls.Add(Me.Label1)
Me.GroupBox5.Controls.Add(Me.txtStartDate)
Me.GroupBox5.Controls.Add(Me.txtEndDate)
Me.GroupBox5.Location = New System.Drawing.Point(7, 10)
Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Name = "GroupBox5"
Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Size = New System.Drawing.Size(1082, 43)
Me.GroupBox5.TabIndex = 43
Me.GroupBox5.TabStop = False
Me.GroupBox5.Text = "Value Date"
'
'lnkSave
'
Me.lnkSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.lnkSave.AutoSize = True
Me.lnkSave.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lnkSave.Location = New System.Drawing.Point(650, 14)
Me.lnkSave.Name = "lnkSave"
Me.lnkSave.Size = New System.Drawing.Size(57, 15)
Me.lnkSave.TabIndex = 11
Me.lnkSave.TabStop = True
Me.lnkSave.Text = "Save To File"
'
'btnLoad
'
Me.btnLoad.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnLoad.Location = New System.Drawing.Point(1049, 14)
Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnLoad.Name = "btnLoad"
Me.btnLoad.Size = New System.Drawing.Size(25, 20)
Me.btnLoad.TabIndex = 10
Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnLoad.UseVisualStyleBackColor = False
'
'Label2
'
Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(880, 14)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(53, 16)
Me.Label2.TabIndex = 9
Me.Label2.Text = "End Date"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(5, 14)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(61, 16)
Me.Label1.TabIndex = 8
Me.Label1.Text = "Start Date"
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(68, 14)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(103, 20)
Me.txtStartDate.TabIndex = 7
'
'txtEndDate
'
Me.txtEndDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(938, 14)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(112, 20)
Me.txtEndDate.TabIndex = 6
'
'GroupBox6
'
Me.GroupBox6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox6.Controls.Add(Me.gridContribution)
Me.GroupBox6.Controls.Add(Me.GroupBox4)
Me.GroupBox6.Location = New System.Drawing.Point(6, 82)
Me.GroupBox6.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox6.Name = "GroupBox6"
Me.GroupBox6.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox6.Size = New System.Drawing.Size(1082, 407)
Me.GroupBox6.TabIndex = 50
Me.GroupBox6.TabStop = False
'
'gridContribution
'
Me.gridContribution.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridContribution.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridContribution.Location = New System.Drawing.Point(3, 17)
Me.gridContribution.Name = "gridContribution"
Me.gridContribution.Size = New System.Drawing.Size(1076, 386)
Me.gridContribution.TabIndex = 0
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.DataGrid1)
Me.GroupBox4.Location = New System.Drawing.Point(32, 21)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(257, 51)
Me.GroupBox4.TabIndex = 49
Me.GroupBox4.TabStop = False
'
'DataGrid1
'
Me.DataGrid1.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.DataGrid1.BackgroundColor = System.Drawing.SystemColors.Control
Me.DataGrid1.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.DataGrid1.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.DataGrid1.DataMember = ""
Me.DataGrid1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.DataGrid1.GridLineColor = System.Drawing.SystemColors.ActiveCaption
Me.DataGrid1.HeaderBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.DataGrid1.LinkColor = System.Drawing.SystemColors.GradientActiveCaption
Me.DataGrid1.Location = New System.Drawing.Point(17, 14)
Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.DataGrid1.Name = "DataGrid1"
Me.DataGrid1.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.DataGrid1.Size = New System.Drawing.Size(234, 32)
Me.DataGrid1.TabIndex = 2
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 100
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'Label21
'
Me.Label21.AutoSize = True
Me.Label21.Location = New System.Drawing.Point(420, 89)
Me.Label21.Name = "Label21"
Me.Label21.Size = New System.Drawing.Size(81, 16)
Me.Label21.TabIndex = 63
Me.Label21.Text = "TCF Movement"
'
'txtTCFMovement
'
Me.txtTCFMovement.BackColor = System.Drawing.SystemColors.Control
Me.txtTCFMovement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtTCFMovement.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtTCFMovement.Location = New System.Drawing.Point(507, 86)
Me.txtTCFMovement.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtTCFMovement.Name = "txtTCFMovement"
Me.txtTCFMovement.ReadOnly = True
Me.txtTCFMovement.Size = New System.Drawing.Size(179, 22)
Me.txtTCFMovement.TabIndex = 62
'
'frmInternalControl
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.BackColor = System.Drawing.SystemColors.Control
Me.ClientSize = New System.Drawing.Size(1100, 700)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmInternalControl"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Master Lodgment..."
Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.GroupBox7.ResumeLayout(False)
Me.GroupBox7.PerformLayout()
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox2.PerformLayout()
Me.GroupBox5.ResumeLayout(False)
Me.GroupBox5.PerformLayout()
Me.GroupBox6.ResumeLayout(False)
CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox4.ResumeLayout(False)
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtProcessed As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtbalance As System.Windows.Forms.TextBox
    Friend WithEvents txtReversal As System.Windows.Forms.TextBox
    Friend WithEvents txtRefund As System.Windows.Forms.TextBox
    Friend WithEvents txtOustanding As System.Windows.Forms.TextBox
    Friend WithEvents txtdesc As System.Windows.Forms.TextBox
    Friend WithEvents txtLodgementAmt As System.Windows.Forms.TextBox
    Friend WithEvents lblSchedule As System.Windows.Forms.Label
    Friend WithEvents lblVerification As System.Windows.Forms.Label
    Friend WithEvents lblLedgmentID As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnFAD As System.Windows.Forms.Button
    Friend WithEvents btnAccount As System.Windows.Forms.Button
    Friend WithEvents btnVerification As System.Windows.Forms.Button
    Friend WithEvents btnCSD As System.Windows.Forms.Button
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtEmpName As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents rdAmt As System.Windows.Forms.RadioButton
    Friend WithEvents rdEmpName As System.Windows.Forms.RadioButton
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents btnUploadCSV As System.Windows.Forms.Button
    Friend WithEvents btnMerge As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents lnkSave As System.Windows.Forms.LinkLabel
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents cbClients As System.Windows.Forms.ComboBox
    Friend WithEvents txtClientName As System.Windows.Forms.TextBox
    Friend WithEvents rdClient As System.Windows.Forms.RadioButton
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents gridContribution As System.Windows.Forms.DataGridView
    Friend WithEvents btnDeSelect As System.Windows.Forms.Button
    Friend WithEvents btnSelect As System.Windows.Forms.Button
    Friend WithEvents btnMovement As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtIntPenalty As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtIntProcessed As System.Windows.Forms.TextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtIntBalance As System.Windows.Forms.TextBox
    Friend WithEvents txtIntOutStanding As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents rdGreen As System.Windows.Forms.RadioButton
    Friend WithEvents rdTorquise As System.Windows.Forms.RadioButton
    Friend WithEvents rdOrange As System.Windows.Forms.RadioButton
    Friend WithEvents rdRed As System.Windows.Forms.RadioButton
    Friend WithEvents rdBlue As System.Windows.Forms.RadioButton
    Friend WithEvents rdPurple As System.Windows.Forms.RadioButton
    Friend WithEvents rdAll As System.Windows.Forms.RadioButton
    Friend WithEvents rdBlack As System.Windows.Forms.RadioButton
    Friend WithEvents btnDebitTCF As System.Windows.Forms.Button
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents rdLodgmentID As System.Windows.Forms.RadioButton
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtLodgmentID As System.Windows.Forms.TextBox
    Friend WithEvents txtLodgmentIDs As System.Windows.Forms.RichTextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtTCFMovement As System.Windows.Forms.TextBox
End Class
