<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmQuarterSMS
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
Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
Me.Panel1 = New System.Windows.Forms.Panel
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.Label7 = New System.Windows.Forms.Label
Me.cbFund = New System.Windows.Forms.ComboBox
Me.btnLoadPIN = New System.Windows.Forms.Button
Me.Label5 = New System.Windows.Forms.Label
Me.Label6 = New System.Windows.Forms.Label
Me.dteEndDate = New System.Windows.Forms.DateTimePicker
Me.dteStartDate = New System.Windows.Forms.DateTimePicker
Me.chkBackEnd = New System.Windows.Forms.CheckBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtYear = New System.Windows.Forms.TextBox
Me.btnSaveToFile = New System.Windows.Forms.Button
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.Label3 = New System.Windows.Forms.Label
Me.Label2 = New System.Windows.Forms.Label
Me.dteContributionPeriodEnd = New System.Windows.Forms.DateTimePicker
Me.dteContributionPeriod = New System.Windows.Forms.DateTimePicker
Me.chkContribution = New System.Windows.Forms.CheckBox
Me.rdSingle = New System.Windows.Forms.RadioButton
Me.rdMultiple = New System.Windows.Forms.RadioButton
Me.btnSendSMS = New System.Windows.Forms.Button
Me.Label1 = New System.Windows.Forms.Label
Me.Button1 = New System.Windows.Forms.Button
Me.cbQrtType = New System.Windows.Forms.ComboBox
Me.txtfilename = New System.Windows.Forms.TextBox
Me.btnbrowse = New System.Windows.Forms.Button
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.btnViewBackEnd = New System.Windows.Forms.Button
Me.btnClear = New System.Windows.Forms.Button
Me.lblRecordCount = New System.Windows.Forms.Label
Me.Labeltimer = New System.Windows.Forms.Label
Me.ProgressBar = New System.Windows.Forms.ProgressBar
Me.Splitter2 = New System.Windows.Forms.Splitter
Me.Panel3 = New System.Windows.Forms.Panel
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.gridSMS = New System.Windows.Forms.DataGridView
Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
Me.Panel1.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.Panel2.SuspendLayout()
Me.Panel3.SuspendLayout()
Me.GroupBox1.SuspendLayout()
CType(Me.gridSMS, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'Panel1
'
Me.Panel1.Controls.Add(Me.GroupBox3)
Me.Panel1.Controls.Add(Me.Label4)
Me.Panel1.Controls.Add(Me.txtYear)
Me.Panel1.Controls.Add(Me.btnSaveToFile)
Me.Panel1.Controls.Add(Me.GroupBox2)
Me.Panel1.Controls.Add(Me.rdSingle)
Me.Panel1.Controls.Add(Me.rdMultiple)
Me.Panel1.Controls.Add(Me.btnSendSMS)
Me.Panel1.Controls.Add(Me.Label1)
Me.Panel1.Controls.Add(Me.Button1)
Me.Panel1.Controls.Add(Me.cbQrtType)
Me.Panel1.Controls.Add(Me.txtfilename)
Me.Panel1.Controls.Add(Me.btnbrowse)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel1.Location = New System.Drawing.Point(0, 0)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(1345, 128)
Me.Panel1.TabIndex = 0
'
'GroupBox3
'
Me.GroupBox3.Controls.Add(Me.Label7)
Me.GroupBox3.Controls.Add(Me.cbFund)
Me.GroupBox3.Controls.Add(Me.btnLoadPIN)
Me.GroupBox3.Controls.Add(Me.Label5)
Me.GroupBox3.Controls.Add(Me.Label6)
Me.GroupBox3.Controls.Add(Me.dteEndDate)
Me.GroupBox3.Controls.Add(Me.dteStartDate)
Me.GroupBox3.Controls.Add(Me.chkBackEnd)
Me.GroupBox3.Location = New System.Drawing.Point(3, 74)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Size = New System.Drawing.Size(382, 37)
Me.GroupBox3.TabIndex = 24
Me.GroupBox3.TabStop = False
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label7.Location = New System.Drawing.Point(142, 11)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(75, 13)
Me.Label7.TabIndex = 18
Me.Label7.Text = "Select Fund"
'
'cbFund
'
Me.cbFund.FormattingEnabled = True
Me.cbFund.Items.AddRange(New Object() {"RSA", "RF"})
Me.cbFund.Location = New System.Drawing.Point(223, 9)
Me.cbFund.Name = "cbFund"
Me.cbFund.Size = New System.Drawing.Size(153, 21)
Me.cbFund.TabIndex = 17
'
'btnLoadPIN
'
Me.btnLoadPIN.Enabled = False
Me.btnLoadPIN.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnLoadPIN.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnLoadPIN.Location = New System.Drawing.Point(586, 10)
Me.btnLoadPIN.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnLoadPIN.Name = "btnLoadPIN"
Me.btnLoadPIN.Size = New System.Drawing.Size(78, 24)
Me.btnLoadPIN.TabIndex = 14
Me.btnLoadPIN.Text = "Load PIN"
Me.btnLoadPIN.UseVisualStyleBackColor = True
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label5.Location = New System.Drawing.Point(447, 12)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(69, 13)
Me.Label5.TabIndex = 4
Me.Label5.Text = "End Period"
'
'Label6
'
Me.Label6.AutoSize = True
Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label6.Location = New System.Drawing.Point(448, 12)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(74, 13)
Me.Label6.TabIndex = 3
Me.Label6.Text = "Start Period"
'
'dteEndDate
'
Me.dteEndDate.Location = New System.Drawing.Point(448, 10)
Me.dteEndDate.Name = "dteEndDate"
Me.dteEndDate.Size = New System.Drawing.Size(132, 20)
Me.dteEndDate.TabIndex = 2
'
'dteStartDate
'
Me.dteStartDate.Location = New System.Drawing.Point(446, 10)
Me.dteStartDate.Name = "dteStartDate"
Me.dteStartDate.Size = New System.Drawing.Size(135, 20)
Me.dteStartDate.TabIndex = 1
'
'chkBackEnd
'
Me.chkBackEnd.AutoSize = True
Me.chkBackEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.chkBackEnd.Location = New System.Drawing.Point(12, 15)
Me.chkBackEnd.Name = "chkBackEnd"
Me.chkBackEnd.Size = New System.Drawing.Size(109, 17)
Me.chkBackEnd.TabIndex = 0
Me.chkBackEnd.Text = "BackEnd Load"
Me.chkBackEnd.UseVisualStyleBackColor = True
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label4.Location = New System.Drawing.Point(841, 7)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(33, 13)
Me.Label4.TabIndex = 23
Me.Label4.Text = "Year"
'
'txtYear
'
Me.txtYear.Location = New System.Drawing.Point(878, 7)
Me.txtYear.MaxLength = 4
Me.txtYear.Name = "txtYear"
Me.txtYear.Size = New System.Drawing.Size(85, 20)
Me.txtYear.TabIndex = 22
'
'btnSaveToFile
'
Me.btnSaveToFile.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnSaveToFile.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnSaveToFile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnSaveToFile.Location = New System.Drawing.Point(1126, 46)
Me.btnSaveToFile.Name = "btnSaveToFile"
Me.btnSaveToFile.Size = New System.Drawing.Size(207, 31)
Me.btnSaveToFile.TabIndex = 21
Me.btnSaveToFile.Text = "Save To File"
Me.btnSaveToFile.UseVisualStyleBackColor = True
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.Label3)
Me.GroupBox2.Controls.Add(Me.Label2)
Me.GroupBox2.Controls.Add(Me.dteContributionPeriodEnd)
Me.GroupBox2.Controls.Add(Me.dteContributionPeriod)
Me.GroupBox2.Controls.Add(Me.chkContribution)
Me.GroupBox2.Location = New System.Drawing.Point(522, 40)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Size = New System.Drawing.Size(598, 37)
Me.GroupBox2.TabIndex = 20
Me.GroupBox2.TabStop = False
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label3.Location = New System.Drawing.Point(372, 12)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(69, 13)
Me.Label3.TabIndex = 4
Me.Label3.Text = "End Period"
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label2.Location = New System.Drawing.Point(143, 12)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(74, 13)
Me.Label2.TabIndex = 3
Me.Label2.Text = "Start Period"
'
'dteContributionPeriodEnd
'
Me.dteContributionPeriodEnd.Location = New System.Drawing.Point(448, 10)
Me.dteContributionPeriodEnd.Name = "dteContributionPeriodEnd"
Me.dteContributionPeriodEnd.Size = New System.Drawing.Size(132, 20)
Me.dteContributionPeriodEnd.TabIndex = 2
'
'dteContributionPeriod
'
Me.dteContributionPeriod.Location = New System.Drawing.Point(222, 10)
Me.dteContributionPeriod.Name = "dteContributionPeriod"
Me.dteContributionPeriod.Size = New System.Drawing.Size(135, 20)
Me.dteContributionPeriod.TabIndex = 1
'
'chkContribution
'
Me.chkContribution.AutoSize = True
Me.chkContribution.Enabled = False
Me.chkContribution.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.chkContribution.Location = New System.Drawing.Point(12, 15)
Me.chkContribution.Name = "chkContribution"
Me.chkContribution.Size = New System.Drawing.Size(124, 17)
Me.chkContribution.TabIndex = 0
Me.chkContribution.Text = "Contribution SMS"
Me.chkContribution.UseVisualStyleBackColor = True
'
'rdSingle
'
Me.rdSingle.AutoSize = True
Me.rdSingle.Location = New System.Drawing.Point(3, 50)
Me.rdSingle.Name = "rdSingle"
Me.rdSingle.Size = New System.Drawing.Size(82, 17)
Me.rdSingle.TabIndex = 19
Me.rdSingle.Text = "Send Single"
Me.rdSingle.UseVisualStyleBackColor = True
'
'rdMultiple
'
Me.rdMultiple.AutoSize = True
Me.rdMultiple.Checked = True
Me.rdMultiple.Location = New System.Drawing.Point(3, 12)
Me.rdMultiple.Name = "rdMultiple"
Me.rdMultiple.Size = New System.Drawing.Size(89, 17)
Me.rdMultiple.TabIndex = 18
Me.rdMultiple.TabStop = True
Me.rdMultiple.Text = "Send Multiple"
Me.rdMultiple.UseVisualStyleBackColor = True
'
'btnSendSMS
'
Me.btnSendSMS.Enabled = False
Me.btnSendSMS.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnSendSMS.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
Me.btnSendSMS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnSendSMS.Location = New System.Drawing.Point(1207, 7)
Me.btnSendSMS.Name = "btnSendSMS"
Me.btnSendSMS.Size = New System.Drawing.Size(126, 33)
Me.btnSendSMS.TabIndex = 17
Me.btnSendSMS.Text = "Send SMS"
Me.btnSendSMS.UseVisualStyleBackColor = True
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label1.Location = New System.Drawing.Point(531, 10)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(125, 13)
Me.Label1.TabIndex = 16
Me.Label1.Text = "Select Quarter Name"
'
'Button1
'
Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Button1.Image = Global.MasterLodgment.My.Resources.Resources._118677_matte_grey_square_icon_arrows_arrow_circle_refresh
Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.Button1.Location = New System.Drawing.Point(1046, 7)
Me.Button1.Name = "Button1"
Me.Button1.Size = New System.Drawing.Size(144, 33)
Me.Button1.TabIndex = 15
Me.Button1.Text = "Generate SMS"
Me.Button1.UseVisualStyleBackColor = True
'
'cbQrtType
'
Me.cbQrtType.Enabled = False
Me.cbQrtType.FormattingEnabled = True
Me.cbQrtType.Items.AddRange(New Object() {"", "First", "Second", "Third", "Fourth"})
Me.cbQrtType.Location = New System.Drawing.Point(682, 7)
Me.cbQrtType.Name = "cbQrtType"
Me.cbQrtType.Size = New System.Drawing.Size(153, 21)
Me.cbQrtType.TabIndex = 14
'
'txtfilename
'
Me.txtfilename.Enabled = False
Me.txtfilename.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtfilename.Location = New System.Drawing.Point(98, 28)
Me.txtfilename.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtfilename.Name = "txtfilename"
Me.txtfilename.Size = New System.Drawing.Size(363, 20)
Me.txtfilename.TabIndex = 12
'
'btnbrowse
'
Me.btnbrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnbrowse.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnbrowse.Image = Global.MasterLodgment.My.Resources.Resources.UploadIcon
Me.btnbrowse.Location = New System.Drawing.Point(467, 24)
Me.btnbrowse.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnbrowse.Name = "btnbrowse"
Me.btnbrowse.Size = New System.Drawing.Size(33, 24)
Me.btnbrowse.TabIndex = 13
Me.btnbrowse.UseVisualStyleBackColor = True
'
'Splitter1
'
Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter1.Location = New System.Drawing.Point(0, 128)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(1345, 3)
Me.Splitter1.TabIndex = 1
Me.Splitter1.TabStop = False
'
'Panel2
'
Me.Panel2.Controls.Add(Me.btnViewBackEnd)
Me.Panel2.Controls.Add(Me.btnClear)
Me.Panel2.Controls.Add(Me.lblRecordCount)
Me.Panel2.Controls.Add(Me.Labeltimer)
Me.Panel2.Controls.Add(Me.ProgressBar)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel2.Location = New System.Drawing.Point(0, 449)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(1345, 62)
Me.Panel2.TabIndex = 2
'
'btnViewBackEnd
'
Me.btnViewBackEnd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnViewBackEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnViewBackEnd.Location = New System.Drawing.Point(710, 11)
Me.btnViewBackEnd.Name = "btnViewBackEnd"
Me.btnViewBackEnd.Size = New System.Drawing.Size(145, 44)
Me.btnViewBackEnd.TabIndex = 34
Me.btnViewBackEnd.Text = "View BackEnd SMS"
Me.btnViewBackEnd.UseVisualStyleBackColor = True
'
'btnClear
'
Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnClear.Location = New System.Drawing.Point(12, 8)
Me.btnClear.Name = "btnClear"
Me.btnClear.Size = New System.Drawing.Size(145, 44)
Me.btnClear.TabIndex = 33
Me.btnClear.Text = "Clear SMS"
Me.btnClear.UseVisualStyleBackColor = True
'
'lblRecordCount
'
Me.lblRecordCount.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
Me.lblRecordCount.AutoSize = True
Me.lblRecordCount.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblRecordCount.Location = New System.Drawing.Point(168, 17)
Me.lblRecordCount.Name = "lblRecordCount"
Me.lblRecordCount.Size = New System.Drawing.Size(16, 22)
Me.lblRecordCount.TabIndex = 32
Me.lblRecordCount.Text = "."
Me.lblRecordCount.Visible = False
'
'Labeltimer
'
Me.Labeltimer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Labeltimer.AutoSize = True
Me.Labeltimer.Font = New System.Drawing.Font("Trebuchet MS", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Labeltimer.Location = New System.Drawing.Point(1010, 17)
Me.Labeltimer.Name = "Labeltimer"
Me.Labeltimer.Size = New System.Drawing.Size(51, 20)
Me.Labeltimer.TabIndex = 31
Me.Labeltimer.Text = "00:00"
'
'ProgressBar
'
Me.ProgressBar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.ProgressBar.Location = New System.Drawing.Point(1142, 17)
Me.ProgressBar.MarqueeAnimationSpeed = 10
Me.ProgressBar.Name = "ProgressBar"
Me.ProgressBar.Size = New System.Drawing.Size(191, 23)
Me.ProgressBar.TabIndex = 1
'
'Splitter2
'
Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter2.Location = New System.Drawing.Point(0, 446)
Me.Splitter2.Name = "Splitter2"
Me.Splitter2.Size = New System.Drawing.Size(1345, 3)
Me.Splitter2.TabIndex = 3
Me.Splitter2.TabStop = False
'
'Panel3
'
Me.Panel3.Controls.Add(Me.GroupBox1)
Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel3.Location = New System.Drawing.Point(0, 131)
Me.Panel3.Name = "Panel3"
Me.Panel3.Size = New System.Drawing.Size(1345, 315)
Me.Panel3.TabIndex = 4
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.gridSMS)
Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Size = New System.Drawing.Size(1345, 315)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
Me.GroupBox1.Text = "Generated SMS"
'
'gridSMS
'
DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
Me.gridSMS.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
Me.gridSMS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText
DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
Me.gridSMS.DefaultCellStyle = DataGridViewCellStyle5
Me.gridSMS.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridSMS.Location = New System.Drawing.Point(3, 16)
Me.gridSMS.Name = "gridSMS"
DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
Me.gridSMS.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
Me.gridSMS.Size = New System.Drawing.Size(1339, 296)
Me.gridSMS.TabIndex = 1
'
'BackgroundWorker1
'
'
'Timer1
'
'
'frmQuarterSMS
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1345, 511)
Me.Controls.Add(Me.Panel3)
Me.Controls.Add(Me.Splitter2)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel1)
Me.Name = "frmQuarterSMS"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Customer Quarter SMS"
Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
Me.Panel1.ResumeLayout(False)
Me.Panel1.PerformLayout()
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox2.PerformLayout()
Me.Panel2.ResumeLayout(False)
Me.Panel2.PerformLayout()
Me.Panel3.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
CType(Me.gridSMS, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents txtfilename As System.Windows.Forms.TextBox
    Friend WithEvents btnbrowse As System.Windows.Forms.Button
    Friend WithEvents cbQrtType As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents gridSMS As System.Windows.Forms.DataGridView
    Friend WithEvents ProgressBar As System.Windows.Forms.ProgressBar
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Labeltimer As System.Windows.Forms.Label
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
    Friend WithEvents btnSendSMS As System.Windows.Forms.Button
    Friend WithEvents rdSingle As System.Windows.Forms.RadioButton
    Friend WithEvents rdMultiple As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents dteContributionPeriod As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkContribution As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dteContributionPeriodEnd As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSaveToFile As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtYear As System.Windows.Forms.TextBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoadPIN As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents dteEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dteStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkBackEnd As System.Windows.Forms.CheckBox
    Friend WithEvents btnViewBackEnd As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cbFund As System.Windows.Forms.ComboBox
End Class
