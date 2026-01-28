<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgementAnalysis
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
        Me.txtSave = New System.Windows.Forms.Button
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtUnProcessed = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtProcessed = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txttotal = New System.Windows.Forms.TextBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.rdIdPart = New System.Windows.Forms.RadioButton
        Me.rdIdFull = New System.Windows.Forms.RadioButton
        Me.rdPart = New System.Windows.Forms.RadioButton
        Me.rdFull = New System.Windows.Forms.RadioButton
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnLoad = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.ProgressBar = New System.Windows.Forms.ToolStripProgressBar
        Me.lblRowCount1 = New System.Windows.Forms.ToolStripStatusLabel
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar
        Me.Labeltimer = New System.Windows.Forms.Label
        Me.LabelProgress = New System.Windows.Forms.Label
        Me.lblRow = New System.Windows.Forms.Label
        Me.lblRowCount = New System.Windows.Forms.Label
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox1.Controls.Add(Me.txtSave)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtUnProcessed)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtProcessed)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txttotal)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox5)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(810, 531)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'txtSave
        '
        Me.txtSave.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txtSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.txtSave.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.txtSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.txtSave.Location = New System.Drawing.Point(775, 497)
        Me.txtSave.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtSave.Name = "txtSave"
        Me.txtSave.Size = New System.Drawing.Size(26, 24)
        Me.txtSave.TabIndex = 60
        Me.txtSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.txtSave.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(502, 499)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(100, 16)
        Me.Label5.TabIndex = 59
        Me.Label5.Text = "Total UnProcessed"
        '
        'txtUnProcessed
        '
        Me.txtUnProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUnProcessed.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUnProcessed.Location = New System.Drawing.Point(602, 499)
        Me.txtUnProcessed.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtUnProcessed.Name = "txtUnProcessed"
        Me.txtUnProcessed.ReadOnly = True
        Me.txtUnProcessed.Size = New System.Drawing.Size(157, 22)
        Me.txtUnProcessed.TabIndex = 58
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(256, 499)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 16)
        Me.Label3.TabIndex = 57
        Me.Label3.Text = "Total Processed"
        '
        'txtProcessed
        '
        Me.txtProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProcessed.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProcessed.Location = New System.Drawing.Point(343, 499)
        Me.txtProcessed.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtProcessed.Name = "txtProcessed"
        Me.txtProcessed.ReadOnly = True
        Me.txtProcessed.Size = New System.Drawing.Size(157, 22)
        Me.txtProcessed.TabIndex = 56
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(4, 499)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 16)
        Me.Label4.TabIndex = 55
        Me.Label4.Text = "Total Lodgement"
        '
        'txttotal
        '
        Me.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotal.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotal.Location = New System.Drawing.Point(95, 499)
        Me.txttotal.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txttotal.Name = "txttotal"
        Me.txttotal.ReadOnly = True
        Me.txttotal.Size = New System.Drawing.Size(157, 22)
        Me.txttotal.TabIndex = 54
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.DataGrid1)
        Me.GroupBox4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.GroupBox4.Location = New System.Drawing.Point(7, 76)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox4.Size = New System.Drawing.Size(795, 419)
        Me.GroupBox4.TabIndex = 53
        Me.GroupBox4.TabStop = False
        '
        'DataGrid1
        '
        Me.DataGrid1.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataGrid1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGrid1.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid1.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.DataMember = ""
        Me.DataGrid1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid1.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.DataGrid1.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Location = New System.Drawing.Point(5, 12)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.Size = New System.Drawing.Size(784, 398)
        Me.DataGrid1.TabIndex = 1
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox5.Controls.Add(Me.rdIdPart)
        Me.GroupBox5.Controls.Add(Me.rdIdFull)
        Me.GroupBox5.Controls.Add(Me.rdPart)
        Me.GroupBox5.Controls.Add(Me.rdFull)
        Me.GroupBox5.Controls.Add(Me.btnClose)
        Me.GroupBox5.Controls.Add(Me.btnLoad)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Controls.Add(Me.txtEndDate)
        Me.GroupBox5.Location = New System.Drawing.Point(7, 7)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox5.Size = New System.Drawing.Size(795, 69)
        Me.GroupBox5.TabIndex = 52
        Me.GroupBox5.TabStop = False
        '
        'rdIdPart
        '
        Me.rdIdPart.AutoSize = True
        Me.rdIdPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdIdPart.Location = New System.Drawing.Point(572, 41)
        Me.rdIdPart.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.rdIdPart.Name = "rdIdPart"
        Me.rdIdPart.Size = New System.Drawing.Size(217, 20)
        Me.rdIdPart.TabIndex = 18
        Me.rdIdPart.TabStop = True
        Me.rdIdPart.Text = "All Identified Fully Unprocessed No CSV"
        Me.rdIdPart.UseVisualStyleBackColor = True
        '
        'rdIdFull
        '
        Me.rdIdFull.AutoSize = True
        Me.rdIdFull.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdIdFull.Location = New System.Drawing.Point(279, 39)
        Me.rdIdFull.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.rdIdFull.Name = "rdIdFull"
        Me.rdIdFull.Size = New System.Drawing.Size(241, 20)
        Me.rdIdFull.TabIndex = 17
        Me.rdIdFull.TabStop = True
        Me.rdIdFull.Text = "All Identified Fully Unprocessed No Schedule"
        Me.rdIdFull.UseVisualStyleBackColor = True
        '
        'rdPart
        '
        Me.rdPart.AutoSize = True
        Me.rdPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdPart.Location = New System.Drawing.Point(617, 11)
        Me.rdPart.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.rdPart.Name = "rdPart"
        Me.rdPart.Size = New System.Drawing.Size(135, 20)
        Me.rdPart.TabIndex = 16
        Me.rdPart.TabStop = True
        Me.rdPart.Text = "All Partly Unprocessed"
        Me.rdPart.UseVisualStyleBackColor = True
        '
        'rdFull
        '
        Me.rdFull.AutoSize = True
        Me.rdFull.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdFull.Location = New System.Drawing.Point(393, 11)
        Me.rdFull.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.rdFull.Name = "rdFull"
        Me.rdFull.Size = New System.Drawing.Size(127, 20)
        Me.rdFull.TabIndex = 15
        Me.rdFull.TabStop = True
        Me.rdFull.Text = "All Fully Unprocessed"
        Me.rdFull.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(909, 26)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(61, 34)
        Me.btnClose.TabIndex = 11
        Me.btnClose.Text = "&Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLoad.Location = New System.Drawing.Point(763, 13)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(26, 24)
        Me.btnLoad.TabIndex = 10
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(207, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(65, 13)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(111, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(266, 13)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(111, 20)
        Me.txtEndDate.TabIndex = 6
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProgressBar, Me.lblRowCount1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 536)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(816, 22)
        Me.StatusStrip1.TabIndex = 3
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ProgressBar
        '
        Me.ProgressBar.Name = "ProgressBar"
        Me.ProgressBar.Size = New System.Drawing.Size(100, 16)
        '
        'lblRowCount1
        '
        Me.lblRowCount1.Name = "lblRowCount1"
        Me.lblRowCount1.Size = New System.Drawing.Size(121, 17)
        Me.lblRowCount1.Text = "ToolStripStatusLabel1"
        Me.lblRowCount1.Visible = False
        '
        'Timer1
        '
        '
        'BackgroundWorker1
        '
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(0, 847)
        Me.ProgressBar1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(110, 23)
        Me.ProgressBar1.TabIndex = 4
        '
        'Labeltimer
        '
        Me.Labeltimer.AutoSize = True
        Me.Labeltimer.BackColor = System.Drawing.SystemColors.Control
        Me.Labeltimer.Location = New System.Drawing.Point(667, 852)
        Me.Labeltimer.Name = "Labeltimer"
        Me.Labeltimer.Size = New System.Drawing.Size(36, 16)
        Me.Labeltimer.TabIndex = 5
        Me.Labeltimer.Text = "00:00"
        '
        'LabelProgress
        '
        Me.LabelProgress.AutoSize = True
        Me.LabelProgress.BackColor = System.Drawing.SystemColors.Control
        Me.LabelProgress.Location = New System.Drawing.Point(116, 849)
        Me.LabelProgress.Name = "LabelProgress"
        Me.LabelProgress.Size = New System.Drawing.Size(20, 16)
        Me.LabelProgress.TabIndex = 6
        Me.LabelProgress.Text = "..."
        '
        'lblRow
        '
        Me.lblRow.AutoSize = True
        Me.lblRow.BackColor = System.Drawing.SystemColors.Control
        Me.lblRow.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRow.Location = New System.Drawing.Point(270, 852)
        Me.lblRow.Name = "lblRow"
        Me.lblRow.Size = New System.Drawing.Size(152, 13)
        Me.lblRow.TabIndex = 7
        Me.lblRow.Text = "Total Record Fetched is :"
        '
        'lblRowCount
        '
        Me.lblRowCount.AutoSize = True
        Me.lblRowCount.BackColor = System.Drawing.SystemColors.Control
        Me.lblRowCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRowCount.Location = New System.Drawing.Point(428, 852)
        Me.lblRowCount.Name = "lblRowCount"
        Me.lblRowCount.Size = New System.Drawing.Size(19, 13)
        Me.lblRowCount.TabIndex = 8
        Me.lblRowCount.Text = "..."
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'frmLodgementAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(816, 558)
        Me.Controls.Add(Me.lblRowCount)
        Me.Controls.Add(Me.lblRow)
        Me.Controls.Add(Me.LabelProgress)
        Me.Controls.Add(Me.Labeltimer)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLodgementAnalysis"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lodgement Analysis"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txttotal As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents rdPart As System.Windows.Forms.RadioButton
    Friend WithEvents rdFull As System.Windows.Forms.RadioButton
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtUnProcessed As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtProcessed As System.Windows.Forms.TextBox
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents Labeltimer As System.Windows.Forms.Label
    Friend WithEvents LabelProgress As System.Windows.Forms.Label
    Friend WithEvents lblRow As System.Windows.Forms.Label
    Friend WithEvents lblRowCount As System.Windows.Forms.Label
    Friend WithEvents ProgressBar As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents lblRowCount1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents txtSave As System.Windows.Forms.Button
    Friend WithEvents rdIdPart As System.Windows.Forms.RadioButton
    Friend WithEvents rdIdFull As System.Windows.Forms.RadioButton
End Class
