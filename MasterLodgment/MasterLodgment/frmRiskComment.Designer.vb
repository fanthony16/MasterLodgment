<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRiskComment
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
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.cbRiskDescription = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblActID = New System.Windows.Forms.Label
        Me.txtComment = New System.Windows.Forms.TextBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtdate = New System.Windows.Forms.DateTimePicker
        Me.txtActDescription = New System.Windows.Forms.TextBox
        Me.txtRiskDescription = New System.Windows.Forms.TextBox
        Me.cbEventCode = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.cbRiskDescription)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.lblActID)
        Me.GroupBox1.Controls.Add(Me.txtComment)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtdate)
        Me.GroupBox1.Controls.Add(Me.txtActDescription)
        Me.GroupBox1.Controls.Add(Me.txtRiskDescription)
        Me.GroupBox1.Controls.Add(Me.cbEventCode)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(3, -3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(683, 214)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(336, 101)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(10, 13)
        Me.Label3.TabIndex = 46
        Me.Label3.Text = "."
        Me.Label3.Visible = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(389, 133)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(56, 13)
        Me.Label7.TabIndex = 45
        Me.Label7.Text = "Comments"
        '
        'cbRiskDescription
        '
        Me.cbRiskDescription.FormattingEnabled = True
        Me.cbRiskDescription.Location = New System.Drawing.Point(481, 15)
        Me.cbRiskDescription.Name = "cbRiskDescription"
        Me.cbRiskDescription.Size = New System.Drawing.Size(194, 21)
        Me.cbRiskDescription.TabIndex = 44
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(389, 15)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(84, 13)
        Me.Label6.TabIndex = 43
        Me.Label6.Text = "Risk Description"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(389, 120)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 13)
        Me.Label2.TabIndex = 42
        Me.Label2.Text = "Further "
        '
        'lblActID
        '
        Me.lblActID.AutoSize = True
        Me.lblActID.Location = New System.Drawing.Point(299, 166)
        Me.lblActID.Name = "lblActID"
        Me.lblActID.Size = New System.Drawing.Size(10, 13)
        Me.lblActID.TabIndex = 41
        Me.lblActID.Text = "."
        Me.lblActID.Visible = False
        '
        'txtComment
        '
        Me.txtComment.Location = New System.Drawing.Point(451, 123)
        Me.txtComment.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtComment.Multiline = True
        Me.txtComment.Name = "txtComment"
        Me.txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtComment.Size = New System.Drawing.Size(224, 79)
        Me.txtComment.TabIndex = 40
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnSave)
        Me.GroupBox3.Controls.Add(Me.btnCancel)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 166)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(281, 39)
        Me.GroupBox3.TabIndex = 39
        Me.GroupBox3.TabStop = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(250, 10)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(26, 25)
        Me.btnSave.TabIndex = 33
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
        Me.btnCancel.Location = New System.Drawing.Point(6, 10)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(26, 25)
        Me.btnCancel.TabIndex = 32
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 122)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(30, 13)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "Date"
        '
        'txtdate
        '
        Me.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtdate.Location = New System.Drawing.Point(82, 122)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.Size = New System.Drawing.Size(210, 20)
        Me.txtdate.TabIndex = 19
        '
        'txtActDescription
        '
        Me.txtActDescription.Location = New System.Drawing.Point(6, 43)
        Me.txtActDescription.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtActDescription.Multiline = True
        Me.txtActDescription.Name = "txtActDescription"
        Me.txtActDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtActDescription.Size = New System.Drawing.Size(286, 72)
        Me.txtActDescription.TabIndex = 16
        '
        'txtRiskDescription
        '
        Me.txtRiskDescription.Enabled = False
        Me.txtRiskDescription.Location = New System.Drawing.Point(389, 43)
        Me.txtRiskDescription.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRiskDescription.Multiline = True
        Me.txtRiskDescription.Name = "txtRiskDescription"
        Me.txtRiskDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRiskDescription.Size = New System.Drawing.Size(286, 72)
        Me.txtRiskDescription.TabIndex = 14
        '
        'cbEventCode
        '
        Me.cbEventCode.FormattingEnabled = True
        Me.cbEventCode.Location = New System.Drawing.Point(98, 15)
        Me.cbEventCode.Name = "cbEventCode"
        Me.cbEventCode.Size = New System.Drawing.Size(194, 21)
        Me.cbEventCode.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Risk Event Code"
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'frmRiskComment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(691, 217)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmRiskComment"
        Me.Text = "New Risk Activity"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cbRiskDescription As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblActID As System.Windows.Forms.Label
    Friend WithEvents txtComment As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtActDescription As System.Windows.Forms.TextBox
    Friend WithEvents txtRiskDescription As System.Windows.Forms.TextBox
    Friend WithEvents cbEventCode As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
