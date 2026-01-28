<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmActivityEntry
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblActID = New System.Windows.Forms.Label
        Me.txtComment = New System.Windows.Forms.TextBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.btnSave = New System.Windows.Forms.Button
        Me.Button2 = New System.Windows.Forms.Button
        Me.GroupBox7 = New System.Windows.Forms.GroupBox
        Me.chkMitigationNo = New System.Windows.Forms.CheckBox
        Me.chkMitigationYes = New System.Windows.Forms.CheckBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.btnMAdd = New System.Windows.Forms.Button
        Me.btnMRemove = New System.Windows.Forms.Button
        Me.lstMitigation = New System.Windows.Forms.ListBox
        Me.txtMitigation = New System.Windows.Forms.TextBox
        Me.txtWarning = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtdate = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtActDescription = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtEventDesc = New System.Windows.Forms.TextBox
        Me.cbEventCode = New System.Windows.Forms.ComboBox
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Risk Event Code"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.lblActID)
        Me.GroupBox1.Controls.Add(Me.txtComment)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox7)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.txtWarning)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtdate)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtActDescription)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtEventDesc)
        Me.GroupBox1.Controls.Add(Me.cbEventCode)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(6, -2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(677, 348)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 166)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 16)
        Me.Label2.TabIndex = 42
        Me.Label2.Text = "Comment"
        '
        'lblActID
        '
        Me.lblActID.AutoSize = True
        Me.lblActID.Location = New System.Drawing.Point(299, 166)
        Me.lblActID.Name = "lblActID"
        Me.lblActID.Size = New System.Drawing.Size(12, 16)
        Me.lblActID.TabIndex = 41
        Me.lblActID.Text = "."
        Me.lblActID.Visible = False
        '
        'txtComment
        '
        Me.txtComment.Location = New System.Drawing.Point(82, 169)
        Me.txtComment.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtComment.Multiline = True
        Me.txtComment.Name = "txtComment"
        Me.txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtComment.Size = New System.Drawing.Size(210, 79)
        Me.txtComment.TabIndex = 40
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnSave)
        Me.GroupBox3.Controls.Add(Me.Button2)
        Me.GroupBox3.Location = New System.Drawing.Point(11, 308)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(281, 34)
        Me.GroupBox3.TabIndex = 39
        Me.GroupBox3.TabStop = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Location = New System.Drawing.Point(233, 10)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(43, 21)
        Me.btnSave.TabIndex = 33
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button2.Location = New System.Drawing.Point(179, 10)
        Me.Button2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(54, 21)
        Me.Button2.TabIndex = 32
        Me.Button2.Text = "&Clear"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.chkMitigationNo)
        Me.GroupBox7.Controls.Add(Me.chkMitigationYes)
        Me.GroupBox7.Location = New System.Drawing.Point(11, 246)
        Me.GroupBox7.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox7.Size = New System.Drawing.Size(281, 62)
        Me.GroupBox7.TabIndex = 38
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Check If Yes"
        '
        'chkMitigationNo
        '
        Me.chkMitigationNo.AutoSize = True
        Me.chkMitigationNo.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkMitigationNo.Location = New System.Drawing.Point(7, 37)
        Me.chkMitigationNo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkMitigationNo.Name = "chkMitigationNo"
        Me.chkMitigationNo.Size = New System.Drawing.Size(229, 20)
        Me.chkMitigationNo.TabIndex = 37
        Me.chkMitigationNo.Text = "No. Mitigating Actions are not Effective."
        Me.chkMitigationNo.UseVisualStyleBackColor = True
        '
        'chkMitigationYes
        '
        Me.chkMitigationYes.AutoSize = True
        Me.chkMitigationYes.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkMitigationYes.Location = New System.Drawing.Point(7, 14)
        Me.chkMitigationYes.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkMitigationYes.Name = "chkMitigationYes"
        Me.chkMitigationYes.Size = New System.Drawing.Size(214, 20)
        Me.chkMitigationYes.TabIndex = 36
        Me.chkMitigationYes.Text = "Yes, Mitigating Actions are Effective."
        Me.chkMitigationYes.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnMAdd)
        Me.GroupBox2.Controls.Add(Me.btnMRemove)
        Me.GroupBox2.Controls.Add(Me.lstMitigation)
        Me.GroupBox2.Controls.Add(Me.txtMitigation)
        Me.GroupBox2.Location = New System.Drawing.Point(381, 157)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(291, 186)
        Me.GroupBox2.TabIndex = 28
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Mitigation"
        '
        'btnMAdd
        '
        Me.btnMAdd.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnMAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnMAdd.Location = New System.Drawing.Point(242, 76)
        Me.btnMAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnMAdd.Name = "btnMAdd"
        Me.btnMAdd.Size = New System.Drawing.Size(43, 21)
        Me.btnMAdd.TabIndex = 31
        Me.btnMAdd.Text = "&Add"
        Me.btnMAdd.UseVisualStyleBackColor = False
        '
        'btnMRemove
        '
        Me.btnMRemove.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnMRemove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnMRemove.Location = New System.Drawing.Point(188, 76)
        Me.btnMRemove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnMRemove.Name = "btnMRemove"
        Me.btnMRemove.Size = New System.Drawing.Size(54, 21)
        Me.btnMRemove.TabIndex = 30
        Me.btnMRemove.Text = "&Remove"
        Me.btnMRemove.UseVisualStyleBackColor = False
        '
        'lstMitigation
        '
        Me.lstMitigation.FormattingEnabled = True
        Me.lstMitigation.ItemHeight = 16
        Me.lstMitigation.Location = New System.Drawing.Point(5, 97)
        Me.lstMitigation.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lstMitigation.Name = "lstMitigation"
        Me.lstMitigation.Size = New System.Drawing.Size(280, 84)
        Me.lstMitigation.TabIndex = 29
        '
        'txtMitigation
        '
        Me.txtMitigation.Location = New System.Drawing.Point(5, 12)
        Me.txtMitigation.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtMitigation.Multiline = True
        Me.txtMitigation.Name = "txtMitigation"
        Me.txtMitigation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtMitigation.Size = New System.Drawing.Size(280, 64)
        Me.txtMitigation.TabIndex = 28
        '
        'txtWarning
        '
        Me.txtWarning.Enabled = False
        Me.txtWarning.Location = New System.Drawing.Point(381, 85)
        Me.txtWarning.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtWarning.Multiline = True
        Me.txtWarning.Name = "txtWarning"
        Me.txtWarning.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtWarning.Size = New System.Drawing.Size(291, 72)
        Me.txtWarning.TabIndex = 21
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 144)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(32, 16)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "Date"
        '
        'txtdate
        '
        Me.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtdate.Location = New System.Drawing.Point(82, 144)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.Size = New System.Drawing.Size(210, 20)
        Me.txtdate.TabIndex = 19
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(294, 85)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 16)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Early Warning"
        '
        'txtActDescription
        '
        Me.txtActDescription.Location = New System.Drawing.Point(381, 11)
        Me.txtActDescription.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtActDescription.Multiline = True
        Me.txtActDescription.Name = "txtActDescription"
        Me.txtActDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtActDescription.Size = New System.Drawing.Size(291, 72)
        Me.txtActDescription.TabIndex = 16
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(294, 11)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 16)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Risk Description"
        '
        'txtEventDesc
        '
        Me.txtEventDesc.Enabled = False
        Me.txtEventDesc.Location = New System.Drawing.Point(11, 40)
        Me.txtEventDesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEventDesc.Multiline = True
        Me.txtEventDesc.Name = "txtEventDesc"
        Me.txtEventDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtEventDesc.Size = New System.Drawing.Size(281, 102)
        Me.txtEventDesc.TabIndex = 14
        '
        'cbEventCode
        '
        Me.cbEventCode.FormattingEnabled = True
        Me.cbEventCode.Location = New System.Drawing.Point(98, 12)
        Me.cbEventCode.Name = "cbEventCode"
        Me.cbEventCode.Size = New System.Drawing.Size(194, 24)
        Me.cbEventCode.TabIndex = 1
        '
        'frmActivityEntry
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(687, 351)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmActivityEntry"
        Me.Text = "frmActivityEntry"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cbEventCode As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtActDescription As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtEventDesc As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtWarning As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnMAdd As System.Windows.Forms.Button
    Friend WithEvents btnMRemove As System.Windows.Forms.Button
    Friend WithEvents lstMitigation As System.Windows.Forms.ListBox
    Friend WithEvents txtMitigation As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents chkMitigationNo As System.Windows.Forms.CheckBox
    Friend WithEvents chkMitigationYes As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents txtComment As System.Windows.Forms.TextBox
    Friend WithEvents lblActID As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
