<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddUser))
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.GridUser = New System.Windows.Forms.DataGrid
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.cbDept = New System.Windows.Forms.ComboBox
        Me.lblUID = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkAutoUpdate = New System.Windows.Forms.CheckBox
        Me.chkRefund = New System.Windows.Forms.CheckBox
        Me.chkRskAdmin = New System.Windows.Forms.CheckBox
        Me.chkRisk = New System.Windows.Forms.CheckBox
        Me.ChkSuperUser = New System.Windows.Forms.CheckBox
        Me.chkFAD = New System.Windows.Forms.CheckBox
        Me.chkACC = New System.Windows.Forms.CheckBox
        Me.chkVER = New System.Windows.Forms.CheckBox
        Me.chkCSD = New System.Windows.Forms.CheckBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtCpwd = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtpwd = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtusername = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtothernames = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtsurname = New System.Windows.Forms.TextBox
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.btnDelete = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.chkDataUpdate = New System.Windows.Forms.CheckBox
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.GridUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.GroupBox4)
        Me.GroupBox5.Controls.Add(Me.GroupBox3)
        Me.GroupBox5.Controls.Add(Me.GroupBox1)
        Me.GroupBox5.Location = New System.Drawing.Point(3, -4)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox5.Size = New System.Drawing.Size(566, 381)
        Me.GroupBox5.TabIndex = 21
        Me.GroupBox5.TabStop = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.btnDelete)
        Me.GroupBox4.Controls.Add(Me.btnClose)
        Me.GroupBox4.Controls.Add(Me.btnCancel)
        Me.GroupBox4.Controls.Add(Me.btnSave)
        Me.GroupBox4.Location = New System.Drawing.Point(281, 269)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Size = New System.Drawing.Size(278, 46)
        Me.GroupBox4.TabIndex = 22
        Me.GroupBox4.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.GridUser)
        Me.GroupBox3.Location = New System.Drawing.Point(281, 9)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(278, 260)
        Me.GroupBox3.TabIndex = 26
        Me.GroupBox3.TabStop = False
        '
        'GridUser
        '
        Me.GridUser.BackgroundColor = System.Drawing.SystemColors.Control
        Me.GridUser.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.GridUser.DataMember = ""
        Me.GridUser.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.GridUser.Location = New System.Drawing.Point(6, 11)
        Me.GridUser.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GridUser.Name = "GridUser"
        Me.GridUser.Size = New System.Drawing.Size(265, 241)
        Me.GridUser.TabIndex = 16
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.cbDept)
        Me.GroupBox1.Controls.Add(Me.lblUID)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtCpwd)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtpwd)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtusername)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtothernames)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtsurname)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 9)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(270, 353)
        Me.GroupBox1.TabIndex = 21
        Me.GroupBox1.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(4, 172)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(68, 16)
        Me.Label6.TabIndex = 24
        Me.Label6.Text = "Department"
        '
        'cbDept
        '
        Me.cbDept.FormattingEnabled = True
        Me.cbDept.Location = New System.Drawing.Point(101, 172)
        Me.cbDept.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbDept.Name = "cbDept"
        Me.cbDept.Size = New System.Drawing.Size(163, 24)
        Me.cbDept.TabIndex = 23
        '
        'lblUID
        '
        Me.lblUID.AutoSize = True
        Me.lblUID.Location = New System.Drawing.Point(213, 102)
        Me.lblUID.Name = "lblUID"
        Me.lblUID.Size = New System.Drawing.Size(0, 16)
        Me.lblUID.TabIndex = 22
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkDataUpdate)
        Me.GroupBox2.Controls.Add(Me.chkAutoUpdate)
        Me.GroupBox2.Controls.Add(Me.chkRefund)
        Me.GroupBox2.Controls.Add(Me.chkRskAdmin)
        Me.GroupBox2.Controls.Add(Me.chkRisk)
        Me.GroupBox2.Controls.Add(Me.ChkSuperUser)
        Me.GroupBox2.Controls.Add(Me.chkFAD)
        Me.GroupBox2.Controls.Add(Me.chkACC)
        Me.GroupBox2.Controls.Add(Me.chkVER)
        Me.GroupBox2.Controls.Add(Me.chkCSD)
        Me.GroupBox2.Location = New System.Drawing.Point(4, 196)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(260, 139)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = False
        '
        'chkAutoUpdate
        '
        Me.chkAutoUpdate.AutoSize = True
        Me.chkAutoUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkAutoUpdate.Location = New System.Drawing.Point(6, 68)
        Me.chkAutoUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkAutoUpdate.Name = "chkAutoUpdate"
        Me.chkAutoUpdate.Size = New System.Drawing.Size(87, 20)
        Me.chkAutoUpdate.TabIndex = 13
        Me.chkAutoUpdate.Text = "Auto Update"
        Me.chkAutoUpdate.UseVisualStyleBackColor = True
        '
        'chkRefund
        '
        Me.chkRefund.AutoSize = True
        Me.chkRefund.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkRefund.Location = New System.Drawing.Point(91, 41)
        Me.chkRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkRefund.Name = "chkRefund"
        Me.chkRefund.Size = New System.Drawing.Size(82, 20)
        Me.chkRefund.TabIndex = 12
        Me.chkRefund.Text = "Refund Sys."
        Me.chkRefund.UseVisualStyleBackColor = True
        '
        'chkRskAdmin
        '
        Me.chkRskAdmin.AutoSize = True
        Me.chkRskAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkRskAdmin.Location = New System.Drawing.Point(172, 69)
        Me.chkRskAdmin.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkRskAdmin.Name = "chkRskAdmin"
        Me.chkRskAdmin.Size = New System.Drawing.Size(77, 20)
        Me.chkRskAdmin.TabIndex = 11
        Me.chkRskAdmin.Text = "Risk Admin"
        Me.chkRskAdmin.UseVisualStyleBackColor = True
        '
        'chkRisk
        '
        Me.chkRisk.AutoSize = True
        Me.chkRisk.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkRisk.Location = New System.Drawing.Point(93, 68)
        Me.chkRisk.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkRisk.Name = "chkRisk"
        Me.chkRisk.Size = New System.Drawing.Size(68, 20)
        Me.chkRisk.TabIndex = 10
        Me.chkRisk.Text = "Risk Sys."
        Me.chkRisk.UseVisualStyleBackColor = True
        '
        'ChkSuperUser
        '
        Me.ChkSuperUser.AutoSize = True
        Me.ChkSuperUser.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.ChkSuperUser.Location = New System.Drawing.Point(6, 93)
        Me.ChkSuperUser.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ChkSuperUser.Name = "ChkSuperUser"
        Me.ChkSuperUser.Size = New System.Drawing.Size(79, 20)
        Me.ChkSuperUser.TabIndex = 9
        Me.ChkSuperUser.Text = "Super User"
        Me.ChkSuperUser.UseVisualStyleBackColor = True
        '
        'chkFAD
        '
        Me.chkFAD.AutoSize = True
        Me.chkFAD.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkFAD.Location = New System.Drawing.Point(172, 39)
        Me.chkFAD.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkFAD.Name = "chkFAD"
        Me.chkFAD.Size = New System.Drawing.Size(81, 20)
        Me.chkFAD.TabIndex = 8
        Me.chkFAD.Text = "Fund Admin"
        Me.chkFAD.UseVisualStyleBackColor = True
        '
        'chkACC
        '
        Me.chkACC.AutoSize = True
        Me.chkACC.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkACC.Location = New System.Drawing.Point(5, 41)
        Me.chkACC.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkACC.Name = "chkACC"
        Me.chkACC.Size = New System.Drawing.Size(66, 20)
        Me.chkACC.TabIndex = 6
        Me.chkACC.Text = "Account"
        Me.chkACC.UseVisualStyleBackColor = True
        '
        'chkVER
        '
        Me.chkVER.AutoSize = True
        Me.chkVER.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkVER.Location = New System.Drawing.Point(172, 14)
        Me.chkVER.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkVER.Name = "chkVER"
        Me.chkVER.Size = New System.Drawing.Size(85, 20)
        Me.chkVER.TabIndex = 7
        Me.chkVER.Text = "Verification"
        Me.chkVER.UseVisualStyleBackColor = True
        '
        'chkCSD
        '
        Me.chkCSD.AutoSize = True
        Me.chkCSD.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkCSD.Location = New System.Drawing.Point(5, 16)
        Me.chkCSD.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkCSD.Name = "chkCSD"
        Me.chkCSD.Size = New System.Drawing.Size(113, 20)
        Me.chkCSD.TabIndex = 5
        Me.chkCSD.Text = "Customer Service"
        Me.chkCSD.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(4, 145)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 16)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = "Confirm Password"
        '
        'txtCpwd
        '
        Me.txtCpwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCpwd.Location = New System.Drawing.Point(101, 145)
        Me.txtCpwd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtCpwd.Name = "txtCpwd"
        Me.txtCpwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtCpwd.Size = New System.Drawing.Size(163, 20)
        Me.txtCpwd.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(4, 113)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(55, 16)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Password"
        '
        'txtpwd
        '
        Me.txtpwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtpwd.Location = New System.Drawing.Point(101, 113)
        Me.txtpwd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtpwd.Name = "txtpwd"
        Me.txtpwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtpwd.Size = New System.Drawing.Size(163, 20)
        Me.txtpwd.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 81)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 16)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "User Name"
        '
        'txtusername
        '
        Me.txtusername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtusername.Location = New System.Drawing.Point(101, 81)
        Me.txtusername.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(163, 20)
        Me.txtusername.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 16)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Othernames"
        '
        'txtothernames
        '
        Me.txtothernames.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtothernames.Location = New System.Drawing.Point(101, 49)
        Me.txtothernames.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtothernames.Name = "txtothernames"
        Me.txtothernames.Size = New System.Drawing.Size(163, 20)
        Me.txtothernames.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 16)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Surname"
        '
        'txtsurname
        '
        Me.txtsurname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsurname.Location = New System.Drawing.Point(101, 17)
        Me.txtsurname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtsurname.Name = "txtsurname"
        Me.txtsurname.Size = New System.Drawing.Size(163, 20)
        Me.txtsurname.TabIndex = 0
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.Image = Global.MasterLodgment.My.Resources.Resources.W95mbx01
        Me.btnDelete.Location = New System.Drawing.Point(167, 13)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(25, 27)
        Me.btnDelete.TabIndex = 12
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
        Me.btnClose.Location = New System.Drawing.Point(246, 13)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(25, 27)
        Me.btnClose.TabIndex = 11
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
        Me.btnCancel.Location = New System.Drawing.Point(88, 13)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(25, 27)
        Me.btnCancel.TabIndex = 10
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.Location = New System.Drawing.Point(6, 13)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(25, 27)
        Me.btnSave.TabIndex = 9
        Me.btnSave.Text = "\"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'chkDataUpdate
        '
        Me.chkDataUpdate.AutoSize = True
        Me.chkDataUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkDataUpdate.Location = New System.Drawing.Point(93, 93)
        Me.chkDataUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkDataUpdate.Name = "chkDataUpdate"
        Me.chkDataUpdate.Size = New System.Drawing.Size(88, 20)
        Me.chkDataUpdate.TabIndex = 14
        Me.chkDataUpdate.Text = "Data Update"
        Me.chkDataUpdate.UseVisualStyleBackColor = True
        '
        'frmAddUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(575, 403)
        Me.Controls.Add(Me.GroupBox5)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAddUser"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "System Users..."
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.GridUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GridUser As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents chkFAD As System.Windows.Forms.CheckBox
    Friend WithEvents chkACC As System.Windows.Forms.CheckBox
    Friend WithEvents chkVER As System.Windows.Forms.CheckBox
    Friend WithEvents chkCSD As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCpwd As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtpwd As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtusername As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtothernames As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtsurname As System.Windows.Forms.TextBox
    Friend WithEvents lblUID As System.Windows.Forms.Label
    Friend WithEvents ChkSuperUser As System.Windows.Forms.CheckBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents cbDept As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents chkRisk As System.Windows.Forms.CheckBox
    Friend WithEvents chkRskAdmin As System.Windows.Forms.CheckBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents chkRefund As System.Windows.Forms.CheckBox
    Friend WithEvents chkAutoUpdate As System.Windows.Forms.CheckBox
    Friend WithEvents chkDataUpdate As System.Windows.Forms.CheckBox

End Class
