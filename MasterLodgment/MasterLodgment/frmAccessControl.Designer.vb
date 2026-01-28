<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAccessControl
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccessControl))
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.GridUser = New System.Windows.Forms.DataGrid
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkGrantAccess = New System.Windows.Forms.CheckBox
        Me.txtAccessLevel = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.btnDelete = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.cbDept = New System.Windows.Forms.ComboBox
        Me.lblUID = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkNSITF = New System.Windows.Forms.CheckBox
        Me.chk2Level = New System.Windows.Forms.CheckBox
        Me.chkTelethon = New System.Windows.Forms.CheckBox
        Me.chkDataUpdate = New System.Windows.Forms.CheckBox
        Me.chReversal = New System.Windows.Forms.CheckBox
        Me.chkAutoUpdate = New System.Windows.Forms.CheckBox
        Me.chkRefund = New System.Windows.Forms.CheckBox
        Me.chkRskAdmin = New System.Windows.Forms.CheckBox
        Me.chkRisk = New System.Windows.Forms.CheckBox
        Me.ChkSuperUser = New System.Windows.Forms.CheckBox
        Me.chkFAD = New System.Windows.Forms.CheckBox
        Me.chkACC = New System.Windows.Forms.CheckBox
        Me.chkVER = New System.Windows.Forms.CheckBox
        Me.chkCSD = New System.Windows.Forms.CheckBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtusername = New System.Windows.Forms.TextBox
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.chkRecons = New System.Windows.Forms.CheckBox
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.GridUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.GroupBox3)
        Me.GroupBox5.Controls.Add(Me.GroupBox1)
        Me.GroupBox5.Location = New System.Drawing.Point(0, -5)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox5.Size = New System.Drawing.Size(573, 413)
        Me.GroupBox5.TabIndex = 22
        Me.GroupBox5.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.GroupBox3.Controls.Add(Me.GridUser)
        Me.GroupBox3.Location = New System.Drawing.Point(290, 9)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox3.Size = New System.Drawing.Size(278, 394)
        Me.GroupBox3.TabIndex = 26
        Me.GroupBox3.TabStop = False
        '
        'GridUser
        '
        Me.GridUser.BackgroundColor = System.Drawing.SystemColors.Control
        Me.GridUser.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.GridUser.ContextMenuStrip = Me.ContextMenuStrip1
        Me.GridUser.DataMember = ""
        Me.GridUser.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.GridUser.Location = New System.Drawing.Point(6, 14)
        Me.GridUser.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GridUser.Name = "GridUser"
        Me.GridUser.Size = New System.Drawing.Size(265, 370)
        Me.GridUser.TabIndex = 16
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'GroupBox1
        '
        Me.GroupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.GroupBox1.Controls.Add(Me.chkGrantAccess)
        Me.GroupBox1.Controls.Add(Me.txtAccessLevel)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.cbDept)
        Me.GroupBox1.Controls.Add(Me.lblUID)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtusername)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 9)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox1.Size = New System.Drawing.Size(281, 395)
        Me.GroupBox1.TabIndex = 21
        Me.GroupBox1.TabStop = False
        '
        'chkGrantAccess
        '
        Me.chkGrantAccess.AutoSize = True
        Me.chkGrantAccess.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkGrantAccess.Location = New System.Drawing.Point(184, 75)
        Me.chkGrantAccess.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkGrantAccess.Name = "chkGrantAccess"
        Me.chkGrantAccess.Size = New System.Drawing.Size(91, 20)
        Me.chkGrantAccess.TabIndex = 28
        Me.chkGrantAccess.Text = "Grant Access"
        Me.chkGrantAccess.UseVisualStyleBackColor = True
        '
        'txtAccessLevel
        '
        Me.txtAccessLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccessLevel.Location = New System.Drawing.Point(101, 76)
        Me.txtAccessLevel.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtAccessLevel.Name = "txtAccessLevel"
        Me.txtAccessLevel.Size = New System.Drawing.Size(47, 20)
        Me.txtAccessLevel.TabIndex = 27
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Control
        Me.Label1.Location = New System.Drawing.Point(4, 79)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 16)
        Me.Label1.TabIndex = 26
        Me.Label1.Text = "Access Level"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.btnDelete)
        Me.GroupBox4.Controls.Add(Me.btnClose)
        Me.GroupBox4.Controls.Add(Me.btnCancel)
        Me.GroupBox4.Controls.Add(Me.btnSave)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 344)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox4.Size = New System.Drawing.Size(269, 46)
        Me.GroupBox4.TabIndex = 22
        Me.GroupBox4.TabStop = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnDelete.Image = Global.MasterLodgment.My.Resources.Resources.W95mbx01
        Me.btnDelete.Location = New System.Drawing.Point(152, 15)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(25, 25)
        Me.btnDelete.TabIndex = 12
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
        Me.btnClose.Location = New System.Drawing.Point(225, 15)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(25, 25)
        Me.btnClose.TabIndex = 11
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
        Me.btnCancel.Location = New System.Drawing.Point(72, 15)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(25, 25)
        Me.btnCancel.TabIndex = 10
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.Location = New System.Drawing.Point(6, 15)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(25, 25)
        Me.btnSave.TabIndex = 9
        Me.btnSave.Text = "\"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(4, 43)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(68, 16)
        Me.Label6.TabIndex = 24
        Me.Label6.Text = "Department"
        '
        'cbDept
        '
        Me.cbDept.FormattingEnabled = True
        Me.cbDept.Location = New System.Drawing.Point(101, 43)
        Me.cbDept.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.cbDept.Name = "cbDept"
        Me.cbDept.Size = New System.Drawing.Size(174, 24)
        Me.cbDept.TabIndex = 23
        '
        'lblUID
        '
        Me.lblUID.AutoSize = True
        Me.lblUID.Location = New System.Drawing.Point(213, 126)
        Me.lblUID.Name = "lblUID"
        Me.lblUID.Size = New System.Drawing.Size(0, 16)
        Me.lblUID.TabIndex = 22
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkRecons)
        Me.GroupBox2.Controls.Add(Me.chkNSITF)
        Me.GroupBox2.Controls.Add(Me.chk2Level)
        Me.GroupBox2.Controls.Add(Me.chkTelethon)
        Me.GroupBox2.Controls.Add(Me.chkDataUpdate)
        Me.GroupBox2.Controls.Add(Me.chReversal)
        Me.GroupBox2.Controls.Add(Me.chkAutoUpdate)
        Me.GroupBox2.Controls.Add(Me.chkRefund)
        Me.GroupBox2.Controls.Add(Me.chkRskAdmin)
        Me.GroupBox2.Controls.Add(Me.chkRisk)
        Me.GroupBox2.Controls.Add(Me.ChkSuperUser)
        Me.GroupBox2.Controls.Add(Me.chkFAD)
        Me.GroupBox2.Controls.Add(Me.chkACC)
        Me.GroupBox2.Controls.Add(Me.chkVER)
        Me.GroupBox2.Controls.Add(Me.chkCSD)
        Me.GroupBox2.Location = New System.Drawing.Point(5, 102)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox2.Size = New System.Drawing.Size(270, 243)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = False
        '
        'chkNSITF
        '
        Me.chkNSITF.AutoSize = True
        Me.chkNSITF.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkNSITF.Location = New System.Drawing.Point(148, 135)
        Me.chkNSITF.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkNSITF.Name = "chkNSITF"
        Me.chkNSITF.Size = New System.Drawing.Size(91, 20)
        Me.chkNSITF.TabIndex = 18
        Me.chkNSITF.Text = "NSITF System"
        Me.chkNSITF.UseVisualStyleBackColor = True
        '
        'chk2Level
        '
        Me.chk2Level.AutoSize = True
        Me.chk2Level.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chk2Level.Location = New System.Drawing.Point(5, 217)
        Me.chk2Level.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chk2Level.Name = "chk2Level"
        Me.chk2Level.Size = New System.Drawing.Size(152, 20)
        Me.chk2Level.TabIndex = 17
        Me.chk2Level.Text = "Second Level Verification"
        Me.chk2Level.UseVisualStyleBackColor = True
        '
        'chkTelethon
        '
        Me.chkTelethon.AutoSize = True
        Me.chkTelethon.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkTelethon.Location = New System.Drawing.Point(5, 77)
        Me.chkTelethon.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkTelethon.Name = "chkTelethon"
        Me.chkTelethon.Size = New System.Drawing.Size(68, 20)
        Me.chkTelethon.TabIndex = 16
        Me.chkTelethon.Text = "Telethon"
        Me.chkTelethon.UseVisualStyleBackColor = True
        '
        'chkDataUpdate
        '
        Me.chkDataUpdate.AutoSize = True
        Me.chkDataUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkDataUpdate.Location = New System.Drawing.Point(5, 106)
        Me.chkDataUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkDataUpdate.Name = "chkDataUpdate"
        Me.chkDataUpdate.Size = New System.Drawing.Size(88, 20)
        Me.chkDataUpdate.TabIndex = 15
        Me.chkDataUpdate.Text = "Data Update"
        Me.chkDataUpdate.UseVisualStyleBackColor = True
        '
        'chReversal
        '
        Me.chReversal.AutoSize = True
        Me.chReversal.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chReversal.Location = New System.Drawing.Point(148, 47)
        Me.chReversal.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chReversal.Name = "chReversal"
        Me.chReversal.Size = New System.Drawing.Size(122, 20)
        Me.chReversal.TabIndex = 14
        Me.chReversal.Text = "Reversal Generator"
        Me.chReversal.UseVisualStyleBackColor = True
        '
        'chkAutoUpdate
        '
        Me.chkAutoUpdate.AutoSize = True
        Me.chkAutoUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkAutoUpdate.Location = New System.Drawing.Point(5, 192)
        Me.chkAutoUpdate.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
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
        Me.chkRefund.Location = New System.Drawing.Point(5, 135)
        Me.chkRefund.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkRefund.Name = "chkRefund"
        Me.chkRefund.Size = New System.Drawing.Size(97, 20)
        Me.chkRefund.TabIndex = 12
        Me.chkRefund.Text = "Refund System"
        Me.chkRefund.UseVisualStyleBackColor = True
        '
        'chkRskAdmin
        '
        Me.chkRskAdmin.AutoSize = True
        Me.chkRskAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkRskAdmin.Location = New System.Drawing.Point(148, 107)
        Me.chkRskAdmin.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkRskAdmin.Name = "chkRskAdmin"
        Me.chkRskAdmin.Size = New System.Drawing.Size(77, 20)
        Me.chkRskAdmin.TabIndex = 11
        Me.chkRskAdmin.Text = "Risk Admin"
        Me.chkRskAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkRskAdmin.UseVisualStyleBackColor = True
        '
        'chkRisk
        '
        Me.chkRisk.AutoSize = True
        Me.chkRisk.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkRisk.Location = New System.Drawing.Point(5, 165)
        Me.chkRisk.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkRisk.Name = "chkRisk"
        Me.chkRisk.Size = New System.Drawing.Size(149, 20)
        Me.chkRisk.TabIndex = 10
        Me.chkRisk.Text = "Risk Management System"
        Me.chkRisk.UseVisualStyleBackColor = True
        '
        'ChkSuperUser
        '
        Me.ChkSuperUser.AutoSize = True
        Me.ChkSuperUser.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.ChkSuperUser.Location = New System.Drawing.Point(148, 77)
        Me.ChkSuperUser.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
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
        Me.chkFAD.Location = New System.Drawing.Point(5, 47)
        Me.chkFAD.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkFAD.Name = "chkFAD"
        Me.chkFAD.Size = New System.Drawing.Size(92, 20)
        Me.chkFAD.TabIndex = 8
        Me.chkFAD.Text = "Cont. Update"
        Me.chkFAD.UseVisualStyleBackColor = True
        '
        'chkACC
        '
        Me.chkACC.AutoSize = True
        Me.chkACC.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkACC.Location = New System.Drawing.Point(5, 17)
        Me.chkACC.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkACC.Name = "chkACC"
        Me.chkACC.Size = New System.Drawing.Size(76, 20)
        Me.chkACC.TabIndex = 6
        Me.chkACC.Text = "ML Import"
        Me.chkACC.UseVisualStyleBackColor = True
        '
        'chkVER
        '
        Me.chkVER.AutoSize = True
        Me.chkVER.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkVER.Location = New System.Drawing.Point(81, 17)
        Me.chkVER.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkVER.Name = "chkVER"
        Me.chkVER.Size = New System.Drawing.Size(83, 20)
        Me.chkVER.TabIndex = 7
        Me.chkVER.Text = "CSV Update"
        Me.chkVER.UseVisualStyleBackColor = True
        '
        'chkCSD
        '
        Me.chkCSD.AutoSize = True
        Me.chkCSD.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkCSD.Location = New System.Drawing.Point(164, 17)
        Me.chkCSD.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkCSD.Name = "chkCSD"
        Me.chkCSD.Size = New System.Drawing.Size(107, 20)
        Me.chkCSD.TabIndex = 5
        Me.chkCSD.Text = "Schedule Update"
        Me.chkCSD.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkCSD.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(4, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 16)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "User Name"
        '
        'txtusername
        '
        Me.txtusername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtusername.Location = New System.Drawing.Point(101, 15)
        Me.txtusername.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(174, 20)
        Me.txtusername.TabIndex = 2
        '
        'chkRecons
        '
        Me.chkRecons.AutoSize = True
        Me.chkRecons.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkRecons.Location = New System.Drawing.Point(148, 187)
        Me.chkRecons.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.chkRecons.Name = "chkRecons"
        Me.chkRecons.Size = New System.Drawing.Size(97, 20)
        Me.chkRecons.TabIndex = 19
        Me.chkRecons.Text = "Recons Module"
        Me.chkRecons.UseVisualStyleBackColor = True
        '
        'frmAccessControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(576, 413)
        Me.Controls.Add(Me.GroupBox5)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAccessControl"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmAccessControl"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.GridUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GridUser As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cbDept As System.Windows.Forms.ComboBox
    Friend WithEvents lblUID As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAutoUpdate As System.Windows.Forms.CheckBox
    Friend WithEvents chkRefund As System.Windows.Forms.CheckBox
    Friend WithEvents chkRskAdmin As System.Windows.Forms.CheckBox
    Friend WithEvents chkRisk As System.Windows.Forms.CheckBox
    Friend WithEvents ChkSuperUser As System.Windows.Forms.CheckBox
    Friend WithEvents chkFAD As System.Windows.Forms.CheckBox
    Friend WithEvents chkACC As System.Windows.Forms.CheckBox
    Friend WithEvents chkVER As System.Windows.Forms.CheckBox
    Friend WithEvents chkCSD As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtusername As System.Windows.Forms.TextBox
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents txtAccessLevel As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents chkGrantAccess As System.Windows.Forms.CheckBox
    Friend WithEvents chReversal As System.Windows.Forms.CheckBox
    Friend WithEvents chkDataUpdate As System.Windows.Forms.CheckBox
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents chkTelethon As System.Windows.Forms.CheckBox
    Friend WithEvents chk2Level As System.Windows.Forms.CheckBox
    Friend WithEvents chkNSITF As System.Windows.Forms.CheckBox
    Friend WithEvents chkRecons As System.Windows.Forms.CheckBox
End Class
