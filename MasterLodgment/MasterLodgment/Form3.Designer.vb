<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
Me.ProgressBar1 = New System.Windows.Forms.ProgressBar
Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
Me.LabelProgress = New System.Windows.Forms.Label
Me.Labeltimer = New System.Windows.Forms.Label
Me.DataGrid1 = New System.Windows.Forms.DataGrid
Me.Button1 = New System.Windows.Forms.Button
Me.Button2 = New System.Windows.Forms.Button
Me.lblRowCount = New System.Windows.Forms.Label
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
Me.Button3 = New System.Windows.Forms.Button
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.rdNNPC = New System.Windows.Forms.RadioButton
Me.rdRSA = New System.Windows.Forms.RadioButton
Me.rdTCF = New System.Windows.Forms.RadioButton
Me.rdLTF = New System.Windows.Forms.RadioButton
Me.rdCBN = New System.Windows.Forms.RadioButton
Me.rdWap = New System.Windows.Forms.RadioButton
Me.rdRetiree = New System.Windows.Forms.RadioButton
Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
Me.CachedAutoUpdate1 = New MasterLodgment.CachedAutoUpdate
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox1.SuspendLayout()
Me.SuspendLayout()
'
'BackgroundWorker1
'
Me.BackgroundWorker1.WorkerReportsProgress = True
'
'StatusStrip1
'
Me.StatusStrip1.Location = New System.Drawing.Point(0, 48)
Me.StatusStrip1.Name = "StatusStrip1"
Me.StatusStrip1.Size = New System.Drawing.Size(703, 22)
Me.StatusStrip1.TabIndex = 0
Me.StatusStrip1.Text = "StatusStrip1"
'
'ProgressBar1
'
Me.ProgressBar1.Location = New System.Drawing.Point(0, 409)
Me.ProgressBar1.Name = "ProgressBar1"
Me.ProgressBar1.Size = New System.Drawing.Size(107, 18)
Me.ProgressBar1.TabIndex = 1
'
'Timer1
'
'
'LabelProgress
'
Me.LabelProgress.AutoSize = True
Me.LabelProgress.Location = New System.Drawing.Point(224, 414)
Me.LabelProgress.Name = "LabelProgress"
Me.LabelProgress.Size = New System.Drawing.Size(39, 13)
Me.LabelProgress.TabIndex = 2
Me.LabelProgress.Text = "Label1"
'
'Labeltimer
'
Me.Labeltimer.AutoSize = True
Me.Labeltimer.Location = New System.Drawing.Point(357, 414)
Me.Labeltimer.Name = "Labeltimer"
Me.Labeltimer.Size = New System.Drawing.Size(39, 13)
Me.Labeltimer.TabIndex = 3
Me.Labeltimer.Text = "Label2"
'
'DataGrid1
'
Me.DataGrid1.DataMember = ""
Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.DataGrid1.Location = New System.Drawing.Point(38, 72)
Me.DataGrid1.Name = "DataGrid1"
Me.DataGrid1.Size = New System.Drawing.Size(563, 275)
Me.DataGrid1.TabIndex = 4
'
'Button1
'
Me.Button1.Location = New System.Drawing.Point(653, 14)
Me.Button1.Name = "Button1"
Me.Button1.Size = New System.Drawing.Size(38, 25)
Me.Button1.TabIndex = 5
Me.Button1.Text = "Button1"
Me.Button1.UseVisualStyleBackColor = True
'
'Button2
'
Me.Button2.Location = New System.Drawing.Point(435, 365)
Me.Button2.Name = "Button2"
Me.Button2.Size = New System.Drawing.Size(75, 25)
Me.Button2.TabIndex = 6
Me.Button2.Text = "Button2"
Me.Button2.UseVisualStyleBackColor = True
'
'lblRowCount
'
Me.lblRowCount.AutoSize = True
Me.lblRowCount.Location = New System.Drawing.Point(68, 368)
Me.lblRowCount.Name = "lblRowCount"
Me.lblRowCount.Size = New System.Drawing.Size(39, 13)
Me.lblRowCount.TabIndex = 7
Me.lblRowCount.Text = "Label1"
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(38, 12)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(120, 20)
Me.txtStartDate.TabIndex = 8
'
'DateTimePicker1
'
Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.DateTimePicker1.Location = New System.Drawing.Point(481, 12)
Me.DateTimePicker1.Name = "DateTimePicker1"
Me.DateTimePicker1.Size = New System.Drawing.Size(120, 20)
Me.DateTimePicker1.TabIndex = 9
'
'Button3
'
Me.Button3.Location = New System.Drawing.Point(586, 40)
Me.Button3.Name = "Button3"
Me.Button3.Size = New System.Drawing.Size(75, 23)
Me.Button3.TabIndex = 10
Me.Button3.Text = "Button3"
Me.Button3.UseVisualStyleBackColor = True
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.rdNNPC)
Me.GroupBox1.Controls.Add(Me.rdRSA)
Me.GroupBox1.Controls.Add(Me.rdTCF)
Me.GroupBox1.Controls.Add(Me.rdLTF)
Me.GroupBox1.Controls.Add(Me.rdCBN)
Me.GroupBox1.Controls.Add(Me.rdWap)
Me.GroupBox1.Controls.Add(Me.rdRetiree)
Me.GroupBox1.Location = New System.Drawing.Point(5, 6)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Size = New System.Drawing.Size(642, 39)
Me.GroupBox1.TabIndex = 11
Me.GroupBox1.TabStop = False
Me.GroupBox1.Text = "XML FileEditor"
'
'rdNNPC
'
Me.rdNNPC.AutoSize = True
Me.rdNNPC.Location = New System.Drawing.Point(581, 15)
Me.rdNNPC.Name = "rdNNPC"
Me.rdNNPC.Size = New System.Drawing.Size(55, 17)
Me.rdNNPC.TabIndex = 7
Me.rdNNPC.TabStop = True
Me.rdNNPC.Text = "NNPC"
Me.rdNNPC.UseVisualStyleBackColor = True
'
'rdRSA
'
Me.rdRSA.AutoSize = True
Me.rdRSA.Location = New System.Drawing.Point(512, 16)
Me.rdRSA.Name = "rdRSA"
Me.rdRSA.Size = New System.Drawing.Size(47, 17)
Me.rdRSA.TabIndex = 6
Me.rdRSA.TabStop = True
Me.rdRSA.Text = "RSA"
Me.rdRSA.UseVisualStyleBackColor = True
'
'rdTCF
'
Me.rdTCF.AutoSize = True
Me.rdTCF.Location = New System.Drawing.Point(403, 16)
Me.rdTCF.Name = "rdTCF"
Me.rdTCF.Size = New System.Drawing.Size(45, 17)
Me.rdTCF.TabIndex = 5
Me.rdTCF.TabStop = True
Me.rdTCF.Text = "TCF"
Me.rdTCF.UseVisualStyleBackColor = True
'
'rdLTF
'
Me.rdLTF.AutoSize = True
Me.rdLTF.Location = New System.Drawing.Point(295, 16)
Me.rdLTF.Name = "rdLTF"
Me.rdLTF.Size = New System.Drawing.Size(69, 17)
Me.rdLTF.TabIndex = 4
Me.rdLTF.TabStop = True
Me.rdLTF.Text = "Guinness"
Me.rdLTF.UseVisualStyleBackColor = True
'
'rdCBN
'
Me.rdCBN.AutoSize = True
Me.rdCBN.Location = New System.Drawing.Point(194, 15)
Me.rdCBN.Name = "rdCBN"
Me.rdCBN.Size = New System.Drawing.Size(47, 17)
Me.rdCBN.TabIndex = 3
Me.rdCBN.TabStop = True
Me.rdCBN.Text = "CBN"
Me.rdCBN.UseVisualStyleBackColor = True
'
'rdWap
'
Me.rdWap.AutoSize = True
Me.rdWap.Location = New System.Drawing.Point(107, 14)
Me.rdWap.Name = "rdWap"
Me.rdWap.Size = New System.Drawing.Size(46, 17)
Me.rdWap.TabIndex = 2
Me.rdWap.TabStop = True
Me.rdWap.Text = "FBN"
Me.rdWap.UseVisualStyleBackColor = True
'
'rdRetiree
'
Me.rdRetiree.AutoSize = True
Me.rdRetiree.Location = New System.Drawing.Point(13, 15)
Me.rdRetiree.Name = "rdRetiree"
Me.rdRetiree.Size = New System.Drawing.Size(72, 17)
Me.rdRetiree.TabIndex = 1
Me.rdRetiree.TabStop = True
Me.rdRetiree.Text = "RETIREE"
Me.rdRetiree.UseVisualStyleBackColor = True
'
'ContextMenuStrip1
'
Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
'
'Form3
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(703, 70)
Me.Controls.Add(Me.GroupBox1)
Me.Controls.Add(Me.txtStartDate)
Me.Controls.Add(Me.Button3)
Me.Controls.Add(Me.lblRowCount)
Me.Controls.Add(Me.Button2)
Me.Controls.Add(Me.Button1)
Me.Controls.Add(Me.DataGrid1)
Me.Controls.Add(Me.Labeltimer)
Me.Controls.Add(Me.LabelProgress)
Me.Controls.Add(Me.ProgressBar1)
Me.Controls.Add(Me.StatusStrip1)
Me.Controls.Add(Me.DateTimePicker1)
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "Form3"
Me.Text = "PENCOM XML File Editor"
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.ResumeLayout(False)
Me.PerformLayout()

End Sub
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents LabelProgress As System.Windows.Forms.Label
    Friend WithEvents Labeltimer As System.Windows.Forms.Label
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents lblRowCount As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rdWap As System.Windows.Forms.RadioButton
    Friend WithEvents rdRetiree As System.Windows.Forms.RadioButton
    Friend WithEvents rdCBN As System.Windows.Forms.RadioButton
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents rdLTF As System.Windows.Forms.RadioButton
    Friend WithEvents CachedAutoUpdate1 As MasterLodgment.CachedAutoUpdate
    Friend WithEvents rdTCF As System.Windows.Forms.RadioButton
    Friend WithEvents rdNNPC As System.Windows.Forms.RadioButton
    Friend WithEvents rdRSA As System.Windows.Forms.RadioButton
End Class
