<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReversalDataGenerator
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReversalDataGenerator))
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.gridReversal = New System.Windows.Forms.DataGridView
        Me.lblTotal = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.rdGuniness = New System.Windows.Forms.RadioButton
        Me.rdRetiree = New System.Windows.Forms.RadioButton
        Me.rdRSA = New System.Windows.Forms.RadioButton
        Me.chkFilter = New System.Windows.Forms.CheckBox
        Me.lnkPreview = New System.Windows.Forms.LinkLabel
        Me.lblProcessedTime = New System.Windows.Forms.Label
        Me.lblProcessDate = New System.Windows.Forms.Label
        Me.txtProcessedDate = New System.Windows.Forms.DateTimePicker
        Me.txtProcessedTime = New System.Windows.Forms.TextBox
        Me.chkExceptions = New System.Windows.Forms.CheckBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtDate = New System.Windows.Forms.DateTimePicker
        Me.txtfileName = New System.Windows.Forms.TextBox
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel
        Me.txtBatchRef = New System.Windows.Forms.TextBox
        Me.rdBatchRef = New System.Windows.Forms.RadioButton
        Me.rdPin = New System.Windows.Forms.RadioButton
        Me.btnLoad = New System.Windows.Forms.Button
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.chkMLDetails = New System.Windows.Forms.CheckBox
        Me.btnFileUpload = New System.Windows.Forms.Button
        Me.gridContribution = New System.Windows.Forms.DataGridView
        Me.lblLodgmentReversal = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.btnApply = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.GroupBox4.SuspendLayout()
        CType(Me.gridReversal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.Label3)
        Me.GroupBox4.Controls.Add(Me.gridReversal)
        Me.GroupBox4.Controls.Add(Me.lblTotal)
        Me.GroupBox4.Controls.Add(Me.Label2)
        Me.GroupBox4.Controls.Add(Me.DataGrid1)
        Me.GroupBox4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.GroupBox4.Location = New System.Drawing.Point(4, 58)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Size = New System.Drawing.Size(914, 314)
        Me.GroupBox4.TabIndex = 54
        Me.GroupBox4.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(868, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 16)
        Me.Label3.TabIndex = 66
        Me.Label3.Text = "Label3"
        Me.Label3.Visible = False
        '
        'gridReversal
        '
        Me.gridReversal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridReversal.Location = New System.Drawing.Point(5, 13)
        Me.gridReversal.Name = "gridReversal"
        Me.gridReversal.Size = New System.Drawing.Size(905, 280)
        Me.gridReversal.TabIndex = 65
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(134, 296)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(14, 16)
        Me.lblTotal.TabIndex = 61
        Me.lblTotal.Text = "0"
        Me.lblTotal.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 296)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 16)
        Me.Label2.TabIndex = 60
        Me.Label2.Text = "Total Amount  :"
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
        Me.DataGrid1.Location = New System.Drawing.Point(5, 13)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.Size = New System.Drawing.Size(905, 291)
        Me.DataGrid1.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.chkFilter)
        Me.GroupBox1.Controls.Add(Me.lnkPreview)
        Me.GroupBox1.Controls.Add(Me.lblProcessedTime)
        Me.GroupBox1.Controls.Add(Me.lblProcessDate)
        Me.GroupBox1.Controls.Add(Me.txtProcessedDate)
        Me.GroupBox1.Controls.Add(Me.txtProcessedTime)
        Me.GroupBox1.Controls.Add(Me.chkExceptions)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtDate)
        Me.GroupBox1.Controls.Add(Me.txtfileName)
        Me.GroupBox1.Controls.Add(Me.LinkLabel1)
        Me.GroupBox1.Controls.Add(Me.txtBatchRef)
        Me.GroupBox1.Controls.Add(Me.rdBatchRef)
        Me.GroupBox1.Controls.Add(Me.rdPin)
        Me.GroupBox1.Controls.Add(Me.btnLoad)
        Me.GroupBox1.Location = New System.Drawing.Point(4, -5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(914, 65)
        Me.GroupBox1.TabIndex = 58
        Me.GroupBox1.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rdGuniness)
        Me.GroupBox2.Controls.Add(Me.rdRetiree)
        Me.GroupBox2.Controls.Add(Me.rdRSA)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 32)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(235, 30)
        Me.GroupBox2.TabIndex = 76
        Me.GroupBox2.TabStop = False
        '
        'rdGuniness
        '
        Me.rdGuniness.AutoSize = True
        Me.rdGuniness.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdGuniness.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdGuniness.Location = New System.Drawing.Point(160, 8)
        Me.rdGuniness.Name = "rdGuniness"
        Me.rdGuniness.Size = New System.Drawing.Size(72, 20)
        Me.rdGuniness.TabIndex = 78
        Me.rdGuniness.TabStop = True
        Me.rdGuniness.Text = "Guniness "
        Me.rdGuniness.UseVisualStyleBackColor = True
        '
        'rdRetiree
        '
        Me.rdRetiree.AutoSize = True
        Me.rdRetiree.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdRetiree.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdRetiree.Location = New System.Drawing.Point(74, 9)
        Me.rdRetiree.Name = "rdRetiree"
        Me.rdRetiree.Size = New System.Drawing.Size(62, 20)
        Me.rdRetiree.TabIndex = 77
        Me.rdRetiree.TabStop = True
        Me.rdRetiree.Text = "Retiree"
        Me.rdRetiree.UseVisualStyleBackColor = True
        '
        'rdRSA
        '
        Me.rdRSA.AutoSize = True
        Me.rdRSA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdRSA.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdRSA.Location = New System.Drawing.Point(6, 9)
        Me.rdRSA.Name = "rdRSA"
        Me.rdRSA.Size = New System.Drawing.Size(45, 20)
        Me.rdRSA.TabIndex = 76
        Me.rdRSA.TabStop = True
        Me.rdRSA.Text = "RSA "
        Me.rdRSA.UseVisualStyleBackColor = True
        '
        'chkFilter
        '
        Me.chkFilter.AutoSize = True
        Me.chkFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkFilter.Location = New System.Drawing.Point(423, 11)
        Me.chkFilter.Name = "chkFilter"
        Me.chkFilter.Size = New System.Drawing.Size(71, 20)
        Me.chkFilter.TabIndex = 75
        Me.chkFilter.Text = "Filter PIN"
        Me.chkFilter.UseVisualStyleBackColor = True
        '
        'lnkPreview
        '
        Me.lnkPreview.AutoSize = True
        Me.lnkPreview.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkPreview.Location = New System.Drawing.Point(326, 44)
        Me.lnkPreview.Name = "lnkPreview"
        Me.lnkPreview.Size = New System.Drawing.Size(92, 15)
        Me.lnkPreview.TabIndex = 74
        Me.lnkPreview.TabStop = True
        Me.lnkPreview.Text = "View Transactions"
        '
        'lblProcessedTime
        '
        Me.lblProcessedTime.AutoSize = True
        Me.lblProcessedTime.Location = New System.Drawing.Point(631, 41)
        Me.lblProcessedTime.Name = "lblProcessedTime"
        Me.lblProcessedTime.Size = New System.Drawing.Size(85, 16)
        Me.lblProcessedTime.TabIndex = 73
        Me.lblProcessedTime.Text = "Processed Time"
        '
        'lblProcessDate
        '
        Me.lblProcessDate.AutoSize = True
        Me.lblProcessDate.Location = New System.Drawing.Point(424, 41)
        Me.lblProcessDate.Name = "lblProcessDate"
        Me.lblProcessDate.Size = New System.Drawing.Size(86, 16)
        Me.lblProcessDate.TabIndex = 71
        Me.lblProcessDate.Text = "Processed Date"
        '
        'txtProcessedDate
        '
        Me.txtProcessedDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtProcessedDate.Location = New System.Drawing.Point(514, 41)
        Me.txtProcessedDate.Name = "txtProcessedDate"
        Me.txtProcessedDate.Size = New System.Drawing.Size(78, 20)
        Me.txtProcessedDate.TabIndex = 70
        '
        'txtProcessedTime
        '
        Me.txtProcessedTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProcessedTime.Location = New System.Drawing.Point(730, 41)
        Me.txtProcessedTime.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtProcessedTime.Name = "txtProcessedTime"
        Me.txtProcessedTime.Size = New System.Drawing.Size(180, 20)
        Me.txtProcessedTime.TabIndex = 69
        '
        'chkExceptions
        '
        Me.chkExceptions.AutoSize = True
        Me.chkExceptions.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkExceptions.Location = New System.Drawing.Point(248, 43)
        Me.chkExceptions.Name = "chkExceptions"
        Me.chkExceptions.Size = New System.Drawing.Size(79, 20)
        Me.chkExceptions.TabIndex = 68
        Me.chkExceptions.Text = "Exceptions"
        Me.chkExceptions.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(502, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 16)
        Me.Label1.TabIndex = 67
        Me.Label1.Text = "ValueDate"
        '
        'txtDate
        '
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(561, 11)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(78, 20)
        Me.txtDate.TabIndex = 66
        '
        'txtfileName
        '
        Me.txtfileName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtfileName.Location = New System.Drawing.Point(139, 12)
        Me.txtfileName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtfileName.Name = "txtfileName"
        Me.txtfileName.ReadOnly = True
        Me.txtfileName.Size = New System.Drawing.Size(282, 20)
        Me.txtfileName.TabIndex = 65
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel1.Location = New System.Drawing.Point(92, 12)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(46, 15)
        Me.LinkLabel1.TabIndex = 64
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Load PIN"
        '
        'txtBatchRef
        '
        Me.txtBatchRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBatchRef.Location = New System.Drawing.Point(730, 14)
        Me.txtBatchRef.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBatchRef.Name = "txtBatchRef"
        Me.txtBatchRef.Size = New System.Drawing.Size(158, 20)
        Me.txtBatchRef.TabIndex = 63
        '
        'rdBatchRef
        '
        Me.rdBatchRef.AutoSize = True
        Me.rdBatchRef.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdBatchRef.Location = New System.Drawing.Point(660, 14)
        Me.rdBatchRef.Name = "rdBatchRef"
        Me.rdBatchRef.Size = New System.Drawing.Size(73, 20)
        Me.rdBatchRef.TabIndex = 62
        Me.rdBatchRef.TabStop = True
        Me.rdBatchRef.Text = "Batch Ref"
        Me.rdBatchRef.UseVisualStyleBackColor = True
        '
        'rdPin
        '
        Me.rdPin.AutoSize = True
        Me.rdPin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdPin.Location = New System.Drawing.Point(8, 12)
        Me.rdPin.Name = "rdPin"
        Me.rdPin.Size = New System.Drawing.Size(87, 20)
        Me.rdPin.TabIndex = 61
        Me.rdPin.TabStop = True
        Me.rdPin.Text = "PENCOM PIN"
        Me.rdPin.UseVisualStyleBackColor = True
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.Location = New System.Drawing.Point(887, 14)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(23, 20)
        Me.btnLoad.TabIndex = 58
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkMLDetails)
        Me.GroupBox3.Controls.Add(Me.btnFileUpload)
        Me.GroupBox3.Controls.Add(Me.gridContribution)
        Me.GroupBox3.Controls.Add(Me.lblLodgmentReversal)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.btnApply)
        Me.GroupBox3.Controls.Add(Me.btnSave)
        Me.GroupBox3.Location = New System.Drawing.Point(4, 369)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(912, 255)
        Me.GroupBox3.TabIndex = 59
        Me.GroupBox3.TabStop = False
        '
        'chkMLDetails
        '
        Me.chkMLDetails.AutoSize = True
        Me.chkMLDetails.Location = New System.Drawing.Point(442, 231)
        Me.chkMLDetails.Name = "chkMLDetails"
        Me.chkMLDetails.Size = New System.Drawing.Size(106, 20)
        Me.chkMLDetails.TabIndex = 67
        Me.chkMLDetails.Text = "Show ML Details"
        Me.chkMLDetails.UseVisualStyleBackColor = True
        '
        'btnFileUpload
        '
        Me.btnFileUpload.Location = New System.Drawing.Point(679, 230)
        Me.btnFileUpload.Name = "btnFileUpload"
        Me.btnFileUpload.Size = New System.Drawing.Size(146, 22)
        Me.btnFileUpload.TabIndex = 65
        Me.btnFileUpload.Text = "Upload File For Update"
        Me.btnFileUpload.UseVisualStyleBackColor = True
        '
        'gridContribution
        '
        Me.gridContribution.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridContribution.Location = New System.Drawing.Point(5, 13)
        Me.gridContribution.Name = "gridContribution"
        Me.gridContribution.Size = New System.Drawing.Size(901, 216)
        Me.gridContribution.TabIndex = 64
        '
        'lblLodgmentReversal
        '
        Me.lblLodgmentReversal.AutoSize = True
        Me.lblLodgmentReversal.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLodgmentReversal.Location = New System.Drawing.Point(137, 232)
        Me.lblLodgmentReversal.Name = "lblLodgmentReversal"
        Me.lblLodgmentReversal.Size = New System.Drawing.Size(14, 16)
        Me.lblLodgmentReversal.TabIndex = 63
        Me.lblLodgmentReversal.Text = "0"
        Me.lblLodgmentReversal.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(9, 232)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(90, 16)
        Me.Label5.TabIndex = 62
        Me.Label5.Text = "Total Amount  :"
        '
        'btnApply
        '
        Me.btnApply.Location = New System.Drawing.Point(554, 230)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(119, 22)
        Me.btnApply.TabIndex = 4
        Me.btnApply.Text = "Apply On Lodgment"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(831, 230)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 21)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "Save To File"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'frmReversalDataGenerator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(920, 627)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmReversalDataGenerator"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Contribution Import Reversal"
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.gridReversal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents rdBatchRef As System.Windows.Forms.RadioButton
    Friend WithEvents rdPin As System.Windows.Forms.RadioButton
    Friend WithEvents txtBatchRef As System.Windows.Forms.TextBox
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents txtfileName As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents chkExceptions As System.Windows.Forms.CheckBox
    Friend WithEvents lblProcessedTime As System.Windows.Forms.Label
    Friend WithEvents lblProcessDate As System.Windows.Forms.Label
    Friend WithEvents txtProcessedDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtProcessedTime As System.Windows.Forms.TextBox
    Friend WithEvents lnkPreview As System.Windows.Forms.LinkLabel
    Friend WithEvents chkFilter As System.Windows.Forms.CheckBox
    Friend WithEvents rdRetiree As System.Windows.Forms.RadioButton
    Friend WithEvents rdRSA As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents rdGuniness As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnApply As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents lblLodgmentReversal As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents gridContribution As System.Windows.Forms.DataGridView
    Friend WithEvents btnFileUpload As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents gridReversal As System.Windows.Forms.DataGridView
    Friend WithEvents chkMLDetails As System.Windows.Forms.CheckBox
End Class
