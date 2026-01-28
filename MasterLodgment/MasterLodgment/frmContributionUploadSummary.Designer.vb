<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmContributionUploadSummary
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmContributionUploadSummary))
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.imgPicture = New System.Windows.Forms.PictureBox
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.ListView1 = New System.Windows.Forms.ListView
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnSave = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnFind = New System.Windows.Forms.Button
        Me.txtProcessDateEnd = New System.Windows.Forms.DateTimePicker
        Me.rdForUpdate = New System.Windows.Forms.RadioButton
        Me.rdAll = New System.Windows.Forms.RadioButton
        Me.txtProcessDate = New System.Windows.Forms.DateTimePicker
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Labeltimer = New System.Windows.Forms.Label
        Me.ProgressBar = New System.Windows.Forms.ProgressBar
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.gridContribution = New System.Windows.Forms.DataGrid
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Panel3.SuspendLayout()
        CType(Me.imgPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.imgPicture)
        Me.Panel3.Controls.Add(Me.Splitter1)
        Me.Panel3.Controls.Add(Me.ListView1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel3.Location = New System.Drawing.Point(563, 0)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(291, 423)
        Me.Panel3.TabIndex = 2
        '
        'imgPicture
        '
        Me.imgPicture.Location = New System.Drawing.Point(59, 4)
        Me.imgPicture.Name = "imgPicture"
        Me.imgPicture.Size = New System.Drawing.Size(182, 133)
        Me.imgPicture.TabIndex = 3
        Me.imgPicture.TabStop = False
        '
        'Splitter1
        '
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter1.Location = New System.Drawing.Point(0, -1)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(287, 3)
        Me.Splitter1.TabIndex = 2
        Me.Splitter1.TabStop = False
        '
        'ListView1
        '
        Me.ListView1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ListView1.GridLines = True
        Me.ListView1.Location = New System.Drawing.Point(0, 2)
        Me.ListView1.MinimumSize = New System.Drawing.Size(250, 4)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(287, 417)
        Me.ListView1.TabIndex = 1
        Me.ListView1.UseCompatibleStateImageBehavior = False
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(563, 48)
        Me.Panel1.TabIndex = 3
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.txtProcessDateEnd)
        Me.GroupBox1.Controls.Add(Me.rdForUpdate)
        Me.GroupBox1.Controls.Add(Me.rdAll)
        Me.GroupBox1.Controls.Add(Me.txtProcessDate)
        Me.GroupBox1.Location = New System.Drawing.Point(3, -5)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(554, 49)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatAppearance.BorderSize = 0
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.Location = New System.Drawing.Point(527, 16)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(19, 19)
        Me.btnSave.TabIndex = 10
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(199, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 16)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Start Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Start Date"
        '
        'btnFind
        '
        Me.btnFind.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFind.FlatAppearance.BorderSize = 0
        Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.imagesCAK479EX
        Me.btnFind.Location = New System.Drawing.Point(500, 16)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(22, 19)
        Me.btnFind.TabIndex = 9
        Me.btnFind.UseVisualStyleBackColor = True
        '
        'txtProcessDateEnd
        '
        Me.txtProcessDateEnd.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtProcessDateEnd.Location = New System.Drawing.Point(280, 14)
        Me.txtProcessDateEnd.Name = "txtProcessDateEnd"
        Me.txtProcessDateEnd.Size = New System.Drawing.Size(95, 20)
        Me.txtProcessDateEnd.TabIndex = 8
        '
        'rdForUpdate
        '
        Me.rdForUpdate.AutoSize = True
        Me.rdForUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdForUpdate.Location = New System.Drawing.Point(391, 16)
        Me.rdForUpdate.Name = "rdForUpdate"
        Me.rdForUpdate.Size = New System.Drawing.Size(109, 20)
        Me.rdForUpdate.TabIndex = 6
        Me.rdForUpdate.Text = "Show For Update"
        Me.rdForUpdate.UseVisualStyleBackColor = True
        '
        'rdAll
        '
        Me.rdAll.AutoSize = True
        Me.rdAll.Checked = True
        Me.rdAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdAll.Location = New System.Drawing.Point(390, 16)
        Me.rdAll.Name = "rdAll"
        Me.rdAll.Size = New System.Drawing.Size(63, 20)
        Me.rdAll.TabIndex = 5
        Me.rdAll.TabStop = True
        Me.rdAll.Text = "Show All"
        Me.rdAll.UseVisualStyleBackColor = True
        '
        'txtProcessDate
        '
        Me.txtProcessDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtProcessDate.Location = New System.Drawing.Point(88, 15)
        Me.txtProcessDate.Name = "txtProcessDate"
        Me.txtProcessDate.Size = New System.Drawing.Size(95, 20)
        Me.txtProcessDate.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.Labeltimer)
        Me.Panel2.Controls.Add(Me.ProgressBar)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 361)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(563, 62)
        Me.Panel2.TabIndex = 5
        '
        'Labeltimer
        '
        Me.Labeltimer.AutoSize = True
        Me.Labeltimer.Location = New System.Drawing.Point(106, 40)
        Me.Labeltimer.Name = "Labeltimer"
        Me.Labeltimer.Size = New System.Drawing.Size(40, 16)
        Me.Labeltimer.TabIndex = 1
        Me.Labeltimer.Text = "Label1"
        '
        'ProgressBar
        '
        Me.ProgressBar.Location = New System.Drawing.Point(0, 32)
        Me.ProgressBar.Name = "ProgressBar"
        Me.ProgressBar.Size = New System.Drawing.Size(100, 23)
        Me.ProgressBar.TabIndex = 0
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.gridContribution)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 48)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(563, 313)
        Me.Panel4.TabIndex = 7
        '
        'gridContribution
        '
        Me.gridContribution.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridContribution.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridContribution.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridContribution.DataMember = ""
        Me.gridContribution.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridContribution.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridContribution.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridContribution.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridContribution.LinkColor = System.Drawing.SystemColors.Control
        Me.gridContribution.Location = New System.Drawing.Point(0, 0)
        Me.gridContribution.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridContribution.Name = "gridContribution"
        Me.gridContribution.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridContribution.Size = New System.Drawing.Size(563, 313)
        Me.gridContribution.TabIndex = 3
        '
        'Timer1
        '
        '
        'BackgroundWorker1
        '
        '
        'ToolTip1
        '
        '
        'frmContributionUploadSummary
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(854, 423)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel3)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmContributionUploadSummary"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Participants For Employer Update"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel3.ResumeLayout(False)
        CType(Me.imgPicture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rdAll As System.Windows.Forms.RadioButton
    Friend WithEvents txtProcessDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents txtProcessDateEnd As System.Windows.Forms.DateTimePicker
    Friend WithEvents rdForUpdate As System.Windows.Forms.RadioButton
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents gridContribution As System.Windows.Forms.DataGrid
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ProgressBar As System.Windows.Forms.ProgressBar
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Labeltimer As System.Windows.Forms.Label
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents imgPicture As System.Windows.Forms.PictureBox
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
