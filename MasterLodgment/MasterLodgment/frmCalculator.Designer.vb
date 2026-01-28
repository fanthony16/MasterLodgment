<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCalculator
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCalculator))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.btnCalculate = New System.Windows.Forms.Button
        Me.lblMonthlyCont = New System.Windows.Forms.Label
        Me.lblRequiredRSA = New System.Windows.Forms.Label
        Me.txtPensionTenure = New System.Windows.Forms.TextBox
        Me.txtReturn = New System.Windows.Forms.TextBox
        Me.txtYrsRetirement = New System.Windows.Forms.TextBox
        Me.txtPensionCont = New System.Windows.Forms.TextBox
        Me.TextBox1 = New System.Windows.Forms.TextBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label39 = New System.Windows.Forms.Label
        Me.Label38 = New System.Windows.Forms.Label
        Me.Label37 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label34 = New System.Windows.Forms.Label
        Me.Label33 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.txtPensionTenure1 = New System.Windows.Forms.TextBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.btnCalculate2 = New System.Windows.Forms.Button
        Me.lblMonthlyPmt = New System.Windows.Forms.Label
        Me.lblClosingRSA = New System.Windows.Forms.Label
        Me.txtReturn1 = New System.Windows.Forms.TextBox
        Me.txtYrsRetirement1 = New System.Windows.Forms.TextBox
        Me.txtMonthCont = New System.Windows.Forms.TextBox
        Me.txtOpenBal = New System.Windows.Forms.TextBox
        Me.TextBox2 = New System.Windows.Forms.TextBox
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider2 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.btnCalculate)
        Me.GroupBox1.Controls.Add(Me.lblMonthlyCont)
        Me.GroupBox1.Controls.Add(Me.lblRequiredRSA)
        Me.GroupBox1.Controls.Add(Me.txtPensionTenure)
        Me.GroupBox1.Controls.Add(Me.txtReturn)
        Me.GroupBox1.Controls.Add(Me.txtYrsRetirement)
        Me.GroupBox1.Controls.Add(Me.txtPensionCont)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Location = New System.Drawing.Point(5, -2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(503, 264)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.DarkRed
        Me.Label15.Location = New System.Drawing.Point(6, 213)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(231, 16)
        Me.Label15.TabIndex = 20
        Me.Label15.Text = "Amount you need to contribute monthly:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.DarkRed
        Me.Label14.Location = New System.Drawing.Point(6, 190)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(84, 16)
        Me.Label14.TabIndex = 19
        Me.Label14.Text = "RSA required:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(6, 165)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(129, 16)
        Me.Label13.TabIndex = 18
        Me.Label13.Text = "to collect your pension? "
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(6, 149)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(219, 16)
        Me.Label12.TabIndex = 17
        Me.Label12.Text = "For how long after retirement do you wish"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(6, 127)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(119, 16)
        Me.Label11.TabIndex = 16
        Me.Label11.Text = "get on your pensions? "
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(6, 111)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(175, 16)
        Me.Label10.TabIndex = 15
        Me.Label10.Text = "What return do you think you will"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(6, 77)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(194, 16)
        Me.Label9.TabIndex = 14
        Me.Label9.Text = "How long do you have to retirement? "
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(6, 53)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(150, 16)
        Me.Label8.TabIndex = 13
        Me.Label8.Text = "per month after retirement?"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(6, 37)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(172, 16)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "How much do you want to collect"
        '
        'btnCalculate
        '
        Me.btnCalculate.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnCalculate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnCalculate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculate.Image = Global.MasterLodgment.My.Resources.Resources.msnms
        Me.btnCalculate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCalculate.Location = New System.Drawing.Point(243, 236)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(106, 20)
        Me.btnCalculate.TabIndex = 4
        Me.btnCalculate.Text = "&Calculate"
        Me.btnCalculate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCalculate.UseVisualStyleBackColor = False
        '
        'lblMonthlyCont
        '
        Me.lblMonthlyCont.AutoSize = True
        Me.lblMonthlyCont.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyCont.Location = New System.Drawing.Point(243, 213)
        Me.lblMonthlyCont.Name = "lblMonthlyCont"
        Me.lblMonthlyCont.Size = New System.Drawing.Size(30, 16)
        Me.lblMonthlyCont.TabIndex = 6
        Me.lblMonthlyCont.Text = "0.00"
        '
        'lblRequiredRSA
        '
        Me.lblRequiredRSA.AutoSize = True
        Me.lblRequiredRSA.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRequiredRSA.Location = New System.Drawing.Point(243, 190)
        Me.lblRequiredRSA.Name = "lblRequiredRSA"
        Me.lblRequiredRSA.Size = New System.Drawing.Size(30, 16)
        Me.lblRequiredRSA.TabIndex = 5
        Me.lblRequiredRSA.Text = "0.00"
        '
        'txtPensionTenure
        '
        Me.txtPensionTenure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPensionTenure.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPensionTenure.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtPensionTenure.Location = New System.Drawing.Point(243, 148)
        Me.txtPensionTenure.Name = "txtPensionTenure"
        Me.txtPensionTenure.Size = New System.Drawing.Size(241, 20)
        Me.txtPensionTenure.TabIndex = 3
        '
        'txtReturn
        '
        Me.txtReturn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReturn.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReturn.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtReturn.Location = New System.Drawing.Point(243, 111)
        Me.txtReturn.Name = "txtReturn"
        Me.txtReturn.Size = New System.Drawing.Size(241, 20)
        Me.txtReturn.TabIndex = 2
        '
        'txtYrsRetirement
        '
        Me.txtYrsRetirement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYrsRetirement.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYrsRetirement.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtYrsRetirement.Location = New System.Drawing.Point(243, 74)
        Me.txtYrsRetirement.Name = "txtYrsRetirement"
        Me.txtYrsRetirement.Size = New System.Drawing.Size(241, 20)
        Me.txtYrsRetirement.TabIndex = 1
        '
        'txtPensionCont
        '
        Me.txtPensionCont.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPensionCont.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPensionCont.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtPensionCont.Location = New System.Drawing.Point(243, 37)
        Me.txtPensionCont.Name = "txtPensionCont"
        Me.txtPensionCont.Size = New System.Drawing.Size(241, 20)
        Me.txtPensionCont.TabIndex = 0
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.RoyalBlue
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.SystemColors.Menu
        Me.TextBox1.Location = New System.Drawing.Point(6, 14)
        Me.TextBox1.MinimumSize = New System.Drawing.Size(491, 15)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(491, 16)
        Me.TextBox1.TabIndex = 0
        Me.TextBox1.Text = "How much do I need to Contribute monthly to get my desired Pension ?"
        Me.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.GroupBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.GroupBox2.Controls.Add(Me.Label39)
        Me.GroupBox2.Controls.Add(Me.Label38)
        Me.GroupBox2.Controls.Add(Me.Label37)
        Me.GroupBox2.Controls.Add(Me.Label36)
        Me.GroupBox2.Controls.Add(Me.Label35)
        Me.GroupBox2.Controls.Add(Me.Label34)
        Me.GroupBox2.Controls.Add(Me.Label33)
        Me.GroupBox2.Controls.Add(Me.Label23)
        Me.GroupBox2.Controls.Add(Me.Label20)
        Me.GroupBox2.Controls.Add(Me.txtPensionTenure1)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.Label18)
        Me.GroupBox2.Controls.Add(Me.Label19)
        Me.GroupBox2.Controls.Add(Me.Label21)
        Me.GroupBox2.Controls.Add(Me.Label22)
        Me.GroupBox2.Controls.Add(Me.Label24)
        Me.GroupBox2.Controls.Add(Me.btnCalculate2)
        Me.GroupBox2.Controls.Add(Me.lblMonthlyPmt)
        Me.GroupBox2.Controls.Add(Me.lblClosingRSA)
        Me.GroupBox2.Controls.Add(Me.txtReturn1)
        Me.GroupBox2.Controls.Add(Me.txtYrsRetirement1)
        Me.GroupBox2.Controls.Add(Me.txtMonthCont)
        Me.GroupBox2.Controls.Add(Me.txtOpenBal)
        Me.GroupBox2.Controls.Add(Me.TextBox2)
        Me.GroupBox2.Location = New System.Drawing.Point(5, 262)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(503, 433)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label39.Location = New System.Drawing.Point(6, 405)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(358, 16)
        Me.Label39.TabIndex = 51
        Me.Label39.Text = "6.     For payouts, the balances are reinvested monthly at same rates."
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label38.Location = New System.Drawing.Point(6, 387)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(104, 16)
        Me.Label38.TabIndex = 50
        Me.Label38.Text = "5.     No tax effect."
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label37.Location = New System.Drawing.Point(6, 369)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(408, 16)
        Me.Label37.TabIndex = 49
        Me.Label37.Text = "4.     The return for the annuity is same as that over the period of contribution" & _
            "."
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label36.Location = New System.Drawing.Point(6, 351)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(376, 16)
        Me.Label36.TabIndex = 48
        Me.Label36.Text = "3.     An annuity is purchased with the total RSA amount upon retirement. "
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label35.Location = New System.Drawing.Point(6, 333)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(360, 16)
        Me.Label35.TabIndex = 47
        Me.Label35.Text = "2.     The return on these contributions are constant over the period. "
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label34.Location = New System.Drawing.Point(6, 315)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(281, 16)
        Me.Label34.TabIndex = 46
        Me.Label34.Text = "1.     Pension contribution is constant over the period."
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.ForeColor = System.Drawing.Color.RoyalBlue
        Me.Label33.Location = New System.Drawing.Point(6, 297)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(310, 18)
        Me.Label33.TabIndex = 45
        Me.Label33.Text = "This calculator is based on the following assumptions :"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(6, 194)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(126, 16)
        Me.Label23.TabIndex = 43
        Me.Label23.Text = "to collect your pension?"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(6, 178)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(222, 16)
        Me.Label20.TabIndex = 42
        Me.Label20.Text = "For how long after retirement do you wish "
        '
        'txtPensionTenure1
        '
        Me.txtPensionTenure1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPensionTenure1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPensionTenure1.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtPensionTenure1.Location = New System.Drawing.Point(246, 176)
        Me.txtPensionTenure1.Name = "txtPensionTenure1"
        Me.txtPensionTenure1.Size = New System.Drawing.Size(241, 20)
        Me.txtPensionTenure1.TabIndex = 9
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.DarkRed
        Me.Label16.Location = New System.Drawing.Point(6, 246)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(202, 16)
        Me.Label16.TabIndex = 40
        Me.Label16.Text = "Amount to be collected per month :"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.DarkRed
        Me.Label17.Location = New System.Drawing.Point(6, 223)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(74, 16)
        Me.Label17.TabIndex = 39
        Me.Label17.Text = "Closing RSA:"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(6, 158)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(79, 16)
        Me.Label18.TabIndex = 38
        Me.Label18.Text = "your pension? "
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(6, 142)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(213, 16)
        Me.Label19.TabIndex = 37
        Me.Label19.Text = "What return do you think you will get on "
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(6, 112)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(228, 16)
        Me.Label21.TabIndex = 35
        Me.Label21.Text = "How many years do you have to retirement?"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(6, 82)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(197, 16)
        Me.Label22.TabIndex = 34
        Me.Label22.Text = "How much do you contribute monthly?"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(6, 52)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(170, 16)
        Me.Label24.TabIndex = 32
        Me.Label24.Text = "Lump sum initial amount? (if any)"
        '
        'btnCalculate2
        '
        Me.btnCalculate2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnCalculate2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnCalculate2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnCalculate2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculate2.Image = Global.MasterLodgment.My.Resources.Resources.msnms
        Me.btnCalculate2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCalculate2.Location = New System.Drawing.Point(246, 271)
        Me.btnCalculate2.Name = "btnCalculate2"
        Me.btnCalculate2.Size = New System.Drawing.Size(106, 20)
        Me.btnCalculate2.TabIndex = 10
        Me.btnCalculate2.Text = "&Calculate"
        Me.btnCalculate2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCalculate2.UseVisualStyleBackColor = False
        '
        'lblMonthlyPmt
        '
        Me.lblMonthlyPmt.AutoSize = True
        Me.lblMonthlyPmt.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyPmt.Location = New System.Drawing.Point(246, 246)
        Me.lblMonthlyPmt.Name = "lblMonthlyPmt"
        Me.lblMonthlyPmt.Size = New System.Drawing.Size(30, 16)
        Me.lblMonthlyPmt.TabIndex = 26
        Me.lblMonthlyPmt.Text = "0.00"
        '
        'lblClosingRSA
        '
        Me.lblClosingRSA.AutoSize = True
        Me.lblClosingRSA.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClosingRSA.Location = New System.Drawing.Point(246, 223)
        Me.lblClosingRSA.Name = "lblClosingRSA"
        Me.lblClosingRSA.Size = New System.Drawing.Size(30, 16)
        Me.lblClosingRSA.TabIndex = 25
        Me.lblClosingRSA.Text = "0.00"
        '
        'txtReturn1
        '
        Me.txtReturn1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReturn1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReturn1.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtReturn1.Location = New System.Drawing.Point(246, 142)
        Me.txtReturn1.Name = "txtReturn1"
        Me.txtReturn1.Size = New System.Drawing.Size(241, 20)
        Me.txtReturn1.TabIndex = 8
        '
        'txtYrsRetirement1
        '
        Me.txtYrsRetirement1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYrsRetirement1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYrsRetirement1.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtYrsRetirement1.Location = New System.Drawing.Point(246, 112)
        Me.txtYrsRetirement1.Name = "txtYrsRetirement1"
        Me.txtYrsRetirement1.Size = New System.Drawing.Size(241, 20)
        Me.txtYrsRetirement1.TabIndex = 7
        '
        'txtMonthCont
        '
        Me.txtMonthCont.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMonthCont.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonthCont.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtMonthCont.Location = New System.Drawing.Point(246, 82)
        Me.txtMonthCont.Name = "txtMonthCont"
        Me.txtMonthCont.Size = New System.Drawing.Size(241, 20)
        Me.txtMonthCont.TabIndex = 6
        '
        'txtOpenBal
        '
        Me.txtOpenBal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOpenBal.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpenBal.ForeColor = System.Drawing.Color.RoyalBlue
        Me.txtOpenBal.Location = New System.Drawing.Point(246, 52)
        Me.txtOpenBal.Name = "txtOpenBal"
        Me.txtOpenBal.Size = New System.Drawing.Size(241, 20)
        Me.txtOpenBal.TabIndex = 5
        '
        'TextBox2
        '
        Me.TextBox2.BackColor = System.Drawing.Color.RoyalBlue
        Me.TextBox2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox2.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.ForeColor = System.Drawing.SystemColors.Menu
        Me.TextBox2.Location = New System.Drawing.Point(6, 15)
        Me.TextBox2.MinimumSize = New System.Drawing.Size(491, 15)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(491, 16)
        Me.TextBox2.TabIndex = 1
        Me.TextBox2.Text = "Based on my Current Contributions, how much can I collect when I retire ?"
        Me.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.BlinkRate = 300
        Me.ErrorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink
        Me.ErrorProvider1.ContainerControl = Me
        '
        'ErrorProvider2
        '
        Me.ErrorProvider2.BlinkRate = 300
        Me.ErrorProvider2.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink
        Me.ErrorProvider2.ContainerControl = Me
        '
        'frmCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.BackgroundImage = Global.MasterLodgment.My.Resources.Resources.logo1
        Me.ClientSize = New System.Drawing.Size(668, 698)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCalculator"
        Me.Text = "Pension Benefit Projection Calculator v1.0.1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents lblMonthlyCont As System.Windows.Forms.Label
    Friend WithEvents lblRequiredRSA As System.Windows.Forms.Label
    Friend WithEvents txtPensionTenure As System.Windows.Forms.TextBox
    Friend WithEvents txtReturn As System.Windows.Forms.TextBox
    Friend WithEvents txtYrsRetirement As System.Windows.Forms.TextBox
    Friend WithEvents txtPensionCont As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents btnCalculate2 As System.Windows.Forms.Button
    Friend WithEvents lblMonthlyPmt As System.Windows.Forms.Label
    Friend WithEvents lblClosingRSA As System.Windows.Forms.Label
    Friend WithEvents txtReturn1 As System.Windows.Forms.TextBox
    Friend WithEvents txtYrsRetirement1 As System.Windows.Forms.TextBox
    Friend WithEvents txtMonthCont As System.Windows.Forms.TextBox
    Friend WithEvents txtOpenBal As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtPensionTenure1 As System.Windows.Forms.TextBox
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents ErrorProvider2 As System.Windows.Forms.ErrorProvider
End Class
