<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmContributionBrakedown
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmContributionBrakedown))
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Labeltimer = New System.Windows.Forms.Label
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.ProgressBar = New System.Windows.Forms.ToolStripProgressBar
        Me.lblRowCount1 = New System.Windows.Forms.ToolStripStatusLabel
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnSave = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnProcess = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtfileName = New System.Windows.Forms.Label
        Me.lnkLoadFile = New System.Windows.Forms.LinkLabel
        Me.rdEmployer = New System.Windows.Forms.RadioButton
        Me.rdParticipant = New System.Windows.Forms.RadioButton
        Me.lblClientID = New System.Windows.Forms.Label
        Me.txtSearch = New System.Windows.Forms.TextBox
        Me.cbEmployer = New System.Windows.Forms.ComboBox
        Me.txtdate = New System.Windows.Forms.DateTimePicker
        Me.lblEmployerCode = New System.Windows.Forms.Label
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.gridContribution = New System.Windows.Forms.DataGridView
        Me.lblRecordCount = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "Customer.ico")
        Me.ImageList1.Images.SetKeyName(1, "DISTLSTL.ICO")
        Me.ImageList1.Images.SetKeyName(2, "saveicon.jpg")
        Me.ImageList1.Images.SetKeyName(3, "icon.png")
        Me.ImageList1.Images.SetKeyName(4, "imagesCAK479EX.jpg")
        Me.ImageList1.Images.SetKeyName(5, "about.ico")
        Me.ImageList1.Images.SetKeyName(6, "BINOCULR.ICO")
        '
        'Timer1
        '
        '
        'BackgroundWorker1
        '
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblRecordCount)
        Me.Panel1.Controls.Add(Me.Labeltimer)
        Me.Panel1.Controls.Add(Me.StatusStrip1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 613)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(825, 28)
        Me.Panel1.TabIndex = 30
        '
        'Labeltimer
        '
        Me.Labeltimer.AutoSize = True
        Me.Labeltimer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labeltimer.Location = New System.Drawing.Point(137, 11)
        Me.Labeltimer.Name = "Labeltimer"
        Me.Labeltimer.Size = New System.Drawing.Size(36, 16)
        Me.Labeltimer.TabIndex = 30
        Me.Labeltimer.Text = "00:00"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProgressBar, Me.lblRowCount1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 2)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(825, 26)
        Me.StatusStrip1.TabIndex = 29
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ProgressBar
        '
        Me.ProgressBar.Name = "ProgressBar"
        Me.ProgressBar.Size = New System.Drawing.Size(100, 20)
        '
        'lblRowCount1
        '
        Me.lblRowCount1.Name = "lblRowCount1"
        Me.lblRowCount1.Size = New System.Drawing.Size(121, 21)
        Me.lblRowCount1.Text = "ToolStripStatusLabel1"
        Me.lblRowCount1.Visible = False
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.Controls.Add(Me.GroupBox1)
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(825, 47)
        Me.Panel2.TabIndex = 31
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.btnProcess)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtfileName)
        Me.GroupBox1.Controls.Add(Me.lnkLoadFile)
        Me.GroupBox1.Controls.Add(Me.rdEmployer)
        Me.GroupBox1.Controls.Add(Me.rdParticipant)
        Me.GroupBox1.Controls.Add(Me.lblClientID)
        Me.GroupBox1.Controls.Add(Me.txtSearch)
        Me.GroupBox1.Controls.Add(Me.cbEmployer)
        Me.GroupBox1.Controls.Add(Me.txtdate)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(825, 47)
        Me.GroupBox1.TabIndex = 29
        Me.GroupBox1.TabStop = False
        '
        'btnSave
        '
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.Location = New System.Drawing.Point(789, 8)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(31, 23)
        Me.btnSave.TabIndex = 48
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(600, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(32, 16)
        Me.Label1.TabIndex = 47
        Me.Label1.Text = "Date"
        '
        'btnProcess
        '
        Me.btnProcess.Image = Global.MasterLodgment.My.Resources.Resources.imagesCAK479EX
        Me.btnProcess.Location = New System.Drawing.Point(750, 9)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(33, 23)
        Me.btnProcess.TabIndex = 46
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 16)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Find By"
        '
        'txtfileName
        '
        Me.txtfileName.AutoSize = True
        Me.txtfileName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfileName.Location = New System.Drawing.Point(137, 47)
        Me.txtfileName.Name = "txtfileName"
        Me.txtfileName.Size = New System.Drawing.Size(14, 16)
        Me.txtfileName.TabIndex = 43
        Me.txtfileName.Text = "0"
        Me.txtfileName.Visible = False
        '
        'lnkLoadFile
        '
        Me.lnkLoadFile.AutoSize = True
        Me.lnkLoadFile.Location = New System.Drawing.Point(238, 48)
        Me.lnkLoadFile.Name = "lnkLoadFile"
        Me.lnkLoadFile.Size = New System.Drawing.Size(52, 16)
        Me.lnkLoadFile.TabIndex = 42
        Me.lnkLoadFile.TabStop = True
        Me.lnkLoadFile.Text = "Load File"
        '
        'rdEmployer
        '
        Me.rdEmployer.AutoSize = True
        Me.rdEmployer.Location = New System.Drawing.Point(131, 47)
        Me.rdEmployer.Name = "rdEmployer"
        Me.rdEmployer.Size = New System.Drawing.Size(91, 20)
        Me.rdEmployer.TabIndex = 41
        Me.rdEmployer.TabStop = True
        Me.rdEmployer.Text = "Per Employer"
        Me.rdEmployer.UseVisualStyleBackColor = True
        '
        'rdParticipant
        '
        Me.rdParticipant.AutoSize = True
        Me.rdParticipant.Location = New System.Drawing.Point(9, 47)
        Me.rdParticipant.Name = "rdParticipant"
        Me.rdParticipant.Size = New System.Drawing.Size(103, 20)
        Me.rdParticipant.TabIndex = 40
        Me.rdParticipant.TabStop = True
        Me.rdParticipant.Text = "Per Participant"
        Me.rdParticipant.UseVisualStyleBackColor = True
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientID.Location = New System.Drawing.Point(322, 47)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(14, 16)
        Me.lblClientID.TabIndex = 38
        Me.lblClientID.Text = "0"
        Me.lblClientID.Visible = False
        '
        'txtSearch
        '
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(54, 11)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(144, 20)
        Me.txtSearch.TabIndex = 36
        '
        'cbEmployer
        '
        Me.cbEmployer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbEmployer.FormattingEnabled = True
        Me.cbEmployer.Location = New System.Drawing.Point(204, 9)
        Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbEmployer.Name = "cbEmployer"
        Me.cbEmployer.Size = New System.Drawing.Size(360, 24)
        Me.cbEmployer.TabIndex = 34
        '
        'txtdate
        '
        Me.txtdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtdate.Location = New System.Drawing.Point(635, 11)
        Me.txtdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.Size = New System.Drawing.Size(109, 20)
        Me.txtdate.TabIndex = 22
        '
        'lblEmployerCode
        '
        Me.lblEmployerCode.AutoSize = True
        Me.lblEmployerCode.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployerCode.Location = New System.Drawing.Point(342, 30)
        Me.lblEmployerCode.Name = "lblEmployerCode"
        Me.lblEmployerCode.Size = New System.Drawing.Size(90, 16)
        Me.lblEmployerCode.TabIndex = 30
        Me.lblEmployerCode.Text = "Employer Code"
        Me.lblEmployerCode.Visible = False
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.Controls.Add(Me.GroupBox2)
        Me.Panel3.Location = New System.Drawing.Point(0, 49)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(825, 563)
        Me.Panel3.TabIndex = 32
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.gridContribution)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(825, 563)
        Me.GroupBox2.TabIndex = 28
        Me.GroupBox2.TabStop = False
        '
        'gridContribution
        '
        Me.gridContribution.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridContribution.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridContribution.Location = New System.Drawing.Point(3, 17)
        Me.gridContribution.Name = "gridContribution"
        Me.gridContribution.Size = New System.Drawing.Size(819, 542)
        Me.gridContribution.TabIndex = 0
        '
        'lblRecordCount
        '
        Me.lblRecordCount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblRecordCount.AutoSize = True
        Me.lblRecordCount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecordCount.Location = New System.Drawing.Point(254, 7)
        Me.lblRecordCount.Name = "lblRecordCount"
        Me.lblRecordCount.Size = New System.Drawing.Size(14, 16)
        Me.lblRecordCount.TabIndex = 31
        Me.lblRecordCount.Text = "0"
        Me.lblRecordCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblRecordCount.Visible = False
        '
        'frmContributionBrakedown
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(825, 641)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.lblEmployerCode)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmContributionBrakedown"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Contribution BreakDown"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Labeltimer As System.Windows.Forms.Label
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ProgressBar As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents lblRowCount1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtfileName As System.Windows.Forms.Label
    Friend WithEvents lnkLoadFile As System.Windows.Forms.LinkLabel
    Friend WithEvents rdEmployer As System.Windows.Forms.RadioButton
    Friend WithEvents rdParticipant As System.Windows.Forms.RadioButton
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents lblEmployerCode As System.Windows.Forms.Label
    Friend WithEvents txtdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents gridContribution As System.Windows.Forms.DataGridView
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
End Class
