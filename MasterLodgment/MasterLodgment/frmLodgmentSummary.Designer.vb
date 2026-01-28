<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgmentSummary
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLodgmentSummary))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.percentRefund = New System.Windows.Forms.Label
        Me.percentReversal = New System.Windows.Forms.Label
        Me.percentOutstanding = New System.Windows.Forms.Label
        Me.percentProcesssed = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtOutCSV = New System.Windows.Forms.TextBox
        Me.lbl = New System.Windows.Forms.Label
        Me.txtlodgmentCount = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtTProcessed = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtOutSch = New System.Windows.Forms.TextBox
        Me.txtTReversal = New System.Windows.Forms.TextBox
        Me.txtTRefund = New System.Windows.Forms.TextBox
        Me.txtTOustanding = New System.Windows.Forms.TextBox
        Me.txtTLodgement = New System.Windows.Forms.TextBox
        Me.lblSchedule = New System.Windows.Forms.Label
        Me.lblVerification = New System.Windows.Forms.Label
        Me.lblLedgmentID = New System.Windows.Forms.Label
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.lnkSave = New System.Windows.Forms.LinkLabel
        Me.btnLoad = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.lblSchedule)
        Me.GroupBox1.Controls.Add(Me.lblVerification)
        Me.GroupBox1.Controls.Add(Me.lblLedgmentID)
        Me.GroupBox1.Controls.Add(Me.GroupBox5)
        Me.GroupBox1.Location = New System.Drawing.Point(2, -1)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(851, 696)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.DataGrid1)
        Me.GroupBox4.Location = New System.Drawing.Point(3, 46)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Size = New System.Drawing.Size(842, 543)
        Me.GroupBox4.TabIndex = 49
        Me.GroupBox4.TabStop = False
        '
        'DataGrid1
        '
        Me.DataGrid1.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataGrid1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGrid1.DataMember = ""
        Me.DataGrid1.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.DataGrid1.HeaderBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Location = New System.Drawing.Point(4, 12)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.Size = New System.Drawing.Size(832, 520)
        Me.DataGrid1.TabIndex = 1
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.percentRefund)
        Me.GroupBox3.Controls.Add(Me.percentReversal)
        Me.GroupBox3.Controls.Add(Me.percentOutstanding)
        Me.GroupBox3.Controls.Add(Me.percentProcesssed)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.txtOutCSV)
        Me.GroupBox3.Controls.Add(Me.lbl)
        Me.GroupBox3.Controls.Add(Me.txtlodgmentCount)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.txtTProcessed)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.txtOutSch)
        Me.GroupBox3.Controls.Add(Me.txtTReversal)
        Me.GroupBox3.Controls.Add(Me.txtTRefund)
        Me.GroupBox3.Controls.Add(Me.txtTOustanding)
        Me.GroupBox3.Controls.Add(Me.txtTLodgement)
        Me.GroupBox3.Location = New System.Drawing.Point(3, 589)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(842, 102)
        Me.GroupBox3.TabIndex = 48
        Me.GroupBox3.TabStop = False
        '
        'percentRefund
        '
        Me.percentRefund.AutoSize = True
        Me.percentRefund.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.percentRefund.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.percentRefund.Location = New System.Drawing.Point(777, 14)
        Me.percentRefund.Name = "percentRefund"
        Me.percentRefund.Size = New System.Drawing.Size(22, 16)
        Me.percentRefund.TabIndex = 58
        Me.percentRefund.Text = "0%"
        '
        'percentReversal
        '
        Me.percentReversal.AutoSize = True
        Me.percentReversal.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.percentReversal.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.percentReversal.Location = New System.Drawing.Point(496, 14)
        Me.percentReversal.Name = "percentReversal"
        Me.percentReversal.Size = New System.Drawing.Size(22, 16)
        Me.percentReversal.TabIndex = 57
        Me.percentReversal.Text = "0%"
        '
        'percentOutstanding
        '
        Me.percentOutstanding.AutoSize = True
        Me.percentOutstanding.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.percentOutstanding.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.percentOutstanding.Location = New System.Drawing.Point(768, 45)
        Me.percentOutstanding.Name = "percentOutstanding"
        Me.percentOutstanding.Size = New System.Drawing.Size(22, 16)
        Me.percentOutstanding.TabIndex = 56
        Me.percentOutstanding.Text = "0%"
        '
        'percentProcesssed
        '
        Me.percentProcesssed.AutoSize = True
        Me.percentProcesssed.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.percentProcesssed.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.percentProcesssed.Location = New System.Drawing.Point(262, 45)
        Me.percentProcesssed.Name = "percentProcesssed"
        Me.percentProcesssed.Size = New System.Drawing.Size(22, 16)
        Me.percentProcesssed.TabIndex = 55
        Me.percentProcesssed.Text = "0%"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(273, 74)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(120, 16)
        Me.Label10.TabIndex = 54
        Me.Label10.Text = "Total CSV Outstanding"
        '
        'txtOutCSV
        '
        Me.txtOutCSV.BackColor = System.Drawing.SystemColors.Control
        Me.txtOutCSV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutCSV.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutCSV.Location = New System.Drawing.Point(399, 72)
        Me.txtOutCSV.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtOutCSV.Name = "txtOutCSV"
        Me.txtOutCSV.ReadOnly = True
        Me.txtOutCSV.Size = New System.Drawing.Size(118, 22)
        Me.txtOutCSV.TabIndex = 53
        '
        'lbl
        '
        Me.lbl.AutoSize = True
        Me.lbl.Location = New System.Drawing.Point(564, 73)
        Me.lbl.Name = "lbl"
        Me.lbl.Size = New System.Drawing.Size(85, 16)
        Me.lbl.TabIndex = 52
        Me.lbl.Text = "Total Lodgment"
        '
        'txtlodgmentCount
        '
        Me.txtlodgmentCount.BackColor = System.Drawing.SystemColors.Control
        Me.txtlodgmentCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtlodgmentCount.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlodgmentCount.Location = New System.Drawing.Point(651, 72)
        Me.txtlodgmentCount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtlodgmentCount.Name = "txtlodgmentCount"
        Me.txtlodgmentCount.ReadOnly = True
        Me.txtlodgmentCount.Size = New System.Drawing.Size(185, 22)
        Me.txtlodgmentCount.TabIndex = 51
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(459, 43)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(98, 16)
        Me.Label9.TabIndex = 50
        Me.Label9.Text = "Total Outstanding"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(5, 43)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(87, 16)
        Me.Label5.TabIndex = 49
        Me.Label5.Text = "Total Processed"
        '
        'txtTProcessed
        '
        Me.txtTProcessed.BackColor = System.Drawing.SystemColors.Control
        Me.txtTProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTProcessed.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTProcessed.Location = New System.Drawing.Point(98, 43)
        Me.txtTProcessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTProcessed.Name = "txtTProcessed"
        Me.txtTProcessed.ReadOnly = True
        Me.txtTProcessed.Size = New System.Drawing.Size(158, 22)
        Me.txtTProcessed.TabIndex = 48
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(5, 73)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(139, 16)
        Me.Label8.TabIndex = 47
        Me.Label8.Text = "Total Schedule Oustanding"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(566, 14)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 16)
        Me.Label7.TabIndex = 46
        Me.Label7.Text = "Total Refund"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(262, 14)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 16)
        Me.Label6.TabIndex = 45
        Me.Label6.Text = "Total Reversal"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(5, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(73, 16)
        Me.Label3.TabIndex = 43
        Me.Label3.Text = "Total Amount"
        '
        'txtOutSch
        '
        Me.txtOutSch.BackColor = System.Drawing.SystemColors.Control
        Me.txtOutSch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOutSch.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutSch.Location = New System.Drawing.Point(144, 72)
        Me.txtOutSch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtOutSch.Name = "txtOutSch"
        Me.txtOutSch.ReadOnly = True
        Me.txtOutSch.Size = New System.Drawing.Size(112, 22)
        Me.txtOutSch.TabIndex = 42
        '
        'txtTReversal
        '
        Me.txtTReversal.BackColor = System.Drawing.SystemColors.Control
        Me.txtTReversal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTReversal.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTReversal.Location = New System.Drawing.Point(346, 14)
        Me.txtTReversal.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTReversal.Name = "txtTReversal"
        Me.txtTReversal.ReadOnly = True
        Me.txtTReversal.Size = New System.Drawing.Size(144, 22)
        Me.txtTReversal.TabIndex = 41
        '
        'txtTRefund
        '
        Me.txtTRefund.BackColor = System.Drawing.SystemColors.Control
        Me.txtTRefund.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTRefund.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTRefund.Location = New System.Drawing.Point(639, 14)
        Me.txtTRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTRefund.Name = "txtTRefund"
        Me.txtTRefund.ReadOnly = True
        Me.txtTRefund.Size = New System.Drawing.Size(134, 22)
        Me.txtTRefund.TabIndex = 40
        '
        'txtTOustanding
        '
        Me.txtTOustanding.BackColor = System.Drawing.SystemColors.Control
        Me.txtTOustanding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTOustanding.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTOustanding.Location = New System.Drawing.Point(567, 42)
        Me.txtTOustanding.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTOustanding.Name = "txtTOustanding"
        Me.txtTOustanding.ReadOnly = True
        Me.txtTOustanding.Size = New System.Drawing.Size(197, 22)
        Me.txtTOustanding.TabIndex = 39
        '
        'txtTLodgement
        '
        Me.txtTLodgement.BackColor = System.Drawing.SystemColors.Control
        Me.txtTLodgement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTLodgement.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTLodgement.Location = New System.Drawing.Point(98, 14)
        Me.txtTLodgement.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTLodgement.Name = "txtTLodgement"
        Me.txtTLodgement.ReadOnly = True
        Me.txtTLodgement.Size = New System.Drawing.Size(158, 22)
        Me.txtTLodgement.TabIndex = 37
        '
        'lblSchedule
        '
        Me.lblSchedule.AutoSize = True
        Me.lblSchedule.Font = New System.Drawing.Font("Times New Roman", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSchedule.Location = New System.Drawing.Point(265, 815)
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
        Me.lblVerification.Location = New System.Drawing.Point(326, 815)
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
        Me.lblLedgmentID.Location = New System.Drawing.Point(192, 815)
        Me.lblLedgmentID.Name = "lblLedgmentID"
        Me.lblLedgmentID.Size = New System.Drawing.Size(48, 11)
        Me.lblLedgmentID.TabIndex = 45
        Me.lblLedgmentID.Text = "LedgmentID"
        Me.lblLedgmentID.Visible = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.lnkSave)
        Me.GroupBox5.Controls.Add(Me.btnLoad)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Controls.Add(Me.txtEndDate)
        Me.GroupBox5.Location = New System.Drawing.Point(3, 7)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox5.Size = New System.Drawing.Size(842, 39)
        Me.GroupBox5.TabIndex = 43
        Me.GroupBox5.TabStop = False
        '
        'lnkSave
        '
        Me.lnkSave.AutoSize = True
        Me.lnkSave.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkSave.Location = New System.Drawing.Point(777, 12)
        Me.lnkSave.Name = "lnkSave"
        Me.lnkSave.Size = New System.Drawing.Size(57, 15)
        Me.lnkSave.TabIndex = 12
        Me.lnkSave.TabStop = True
        Me.lnkSave.Text = "Save To File"
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.Location = New System.Drawing.Point(751, 10)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(25, 22)
        Me.btnLoad.TabIndex = 10
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(571, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(77, 12)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(111, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(632, 12)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(120, 20)
        Me.txtEndDate.TabIndex = 6
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'frmLodgmentSummary
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(857, 699)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLodgmentSummary"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Master Lodgment "
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtTProcessed As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtOutSch As System.Windows.Forms.TextBox
    Friend WithEvents txtTReversal As System.Windows.Forms.TextBox
    Friend WithEvents txtTRefund As System.Windows.Forms.TextBox
    Friend WithEvents txtTOustanding As System.Windows.Forms.TextBox
    Friend WithEvents txtTLodgement As System.Windows.Forms.TextBox
    Friend WithEvents lblSchedule As System.Windows.Forms.Label
    Friend WithEvents lblVerification As System.Windows.Forms.Label
    Friend WithEvents lblLedgmentID As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lbl As System.Windows.Forms.Label
    Friend WithEvents txtlodgmentCount As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtOutCSV As System.Windows.Forms.TextBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents lnkSave As System.Windows.Forms.LinkLabel
    Friend WithEvents percentProcesssed As System.Windows.Forms.Label
    Friend WithEvents percentOutstanding As System.Windows.Forms.Label
    Friend WithEvents percentRefund As System.Windows.Forms.Label
    Friend WithEvents percentReversal As System.Windows.Forms.Label
End Class
