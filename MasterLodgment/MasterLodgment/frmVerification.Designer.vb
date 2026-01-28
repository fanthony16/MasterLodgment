<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerification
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVerification))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.cbMilitary = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtSetNo = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtBatchNo = New System.Windows.Forms.TextBox
        Me.lblSubplan = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtEmpSearch = New System.Windows.Forms.TextBox
        Me.cbEmployer = New System.Windows.Forms.ComboBox
        Me.ChkDesc = New System.Windows.Forms.CheckBox
        Me.txtdesc = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtlodgmentAmt = New System.Windows.Forms.TextBox
        Me.chkVerification = New System.Windows.Forms.CheckBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtRemarks = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtledgmentID = New System.Windows.Forms.TextBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(5, -2)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(297, 404)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.cbMilitary)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.txtSetNo)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.txtBatchNo)
        Me.GroupBox3.Controls.Add(Me.lblSubplan)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.txtEmpSearch)
        Me.GroupBox3.Controls.Add(Me.cbEmployer)
        Me.GroupBox3.Controls.Add(Me.ChkDesc)
        Me.GroupBox3.Controls.Add(Me.txtdesc)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.txtlodgmentAmt)
        Me.GroupBox3.Controls.Add(Me.chkVerification)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.txtRemarks)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.txtledgmentID)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 7)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(286, 347)
        Me.GroupBox3.TabIndex = 12
        Me.GroupBox3.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(7, 180)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(90, 16)
        Me.Label6.TabIndex = 52
        Me.Label6.Text = "Civillian/Military"
        '
        'cbMilitary
        '
        Me.cbMilitary.FormattingEnabled = True
        Me.cbMilitary.Items.AddRange(New Object() {"", "Civilian", "Military"})
        Me.cbMilitary.Location = New System.Drawing.Point(117, 180)
        Me.cbMilitary.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbMilitary.Name = "cbMilitary"
        Me.cbMilitary.Size = New System.Drawing.Size(164, 24)
        Me.cbMilitary.Sorted = True
        Me.cbMilitary.TabIndex = 51
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(7, 232)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 16)
        Me.Label5.TabIndex = 50
        Me.Label5.Text = "Set Number"
        '
        'txtSetNo
        '
        Me.txtSetNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtSetNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSetNo.Location = New System.Drawing.Point(116, 238)
        Me.txtSetNo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSetNo.MaxLength = 5
        Me.txtSetNo.Name = "txtSetNo"
        Me.txtSetNo.Size = New System.Drawing.Size(163, 20)
        Me.txtSetNo.TabIndex = 49
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(7, 204)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 16)
        Me.Label4.TabIndex = 48
        Me.Label4.Text = "Batch Number"
        '
        'txtBatchNo
        '
        Me.txtBatchNo.BackColor = System.Drawing.SystemColors.Window
        Me.txtBatchNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBatchNo.Location = New System.Drawing.Point(116, 210)
        Me.txtBatchNo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBatchNo.MaxLength = 5
        Me.txtBatchNo.Name = "txtBatchNo"
        Me.txtBatchNo.Size = New System.Drawing.Size(163, 20)
        Me.txtBatchNo.TabIndex = 47
        '
        'lblSubplan
        '
        Me.lblSubplan.AutoSize = True
        Me.lblSubplan.Location = New System.Drawing.Point(13, 134)
        Me.lblSubplan.Name = "lblSubplan"
        Me.lblSubplan.Size = New System.Drawing.Size(0, 16)
        Me.lblSubplan.TabIndex = 46
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Times New Roman", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(7, 87)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(106, 12)
        Me.Label9.TabIndex = 45
        Me.Label9.Text = "Enter Part of Emp. Name"
        '
        'txtEmpSearch
        '
        Me.txtEmpSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmpSearch.Location = New System.Drawing.Point(117, 92)
        Me.txtEmpSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEmpSearch.Name = "txtEmpSearch"
        Me.txtEmpSearch.Size = New System.Drawing.Size(163, 20)
        Me.txtEmpSearch.TabIndex = 43
        '
        'cbEmployer
        '
        Me.cbEmployer.FormattingEnabled = True
        Me.cbEmployer.Location = New System.Drawing.Point(7, 121)
        Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbEmployer.Name = "cbEmployer"
        Me.cbEmployer.Size = New System.Drawing.Size(270, 24)
        Me.cbEmployer.Sorted = True
        Me.cbEmployer.TabIndex = 44
        '
        'ChkDesc
        '
        Me.ChkDesc.AutoSize = True
        Me.ChkDesc.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.ChkDesc.Location = New System.Drawing.Point(7, 154)
        Me.ChkDesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ChkDesc.Name = "ChkDesc"
        Me.ChkDesc.Size = New System.Drawing.Size(13, 12)
        Me.ChkDesc.TabIndex = 27
        Me.ChkDesc.UseVisualStyleBackColor = True
        '
        'txtdesc
        '
        Me.txtdesc.BackColor = System.Drawing.SystemColors.Window
        Me.txtdesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtdesc.Location = New System.Drawing.Point(31, 154)
        Me.txtdesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtdesc.Name = "txtdesc"
        Me.txtdesc.ReadOnly = True
        Me.txtdesc.Size = New System.Drawing.Size(248, 20)
        Me.txtdesc.TabIndex = 26
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 57)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(97, 16)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "Lodgment Amount"
        '
        'txtlodgmentAmt
        '
        Me.txtlodgmentAmt.BackColor = System.Drawing.SystemColors.Window
        Me.txtlodgmentAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtlodgmentAmt.Location = New System.Drawing.Point(117, 63)
        Me.txtlodgmentAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtlodgmentAmt.Name = "txtlodgmentAmt"
        Me.txtlodgmentAmt.ReadOnly = True
        Me.txtlodgmentAmt.Size = New System.Drawing.Size(163, 20)
        Me.txtlodgmentAmt.TabIndex = 24
        '
        'chkVerification
        '
        Me.chkVerification.AutoSize = True
        Me.chkVerification.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkVerification.Location = New System.Drawing.Point(10, 36)
        Me.chkVerification.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkVerification.Name = "chkVerification"
        Me.chkVerification.Size = New System.Drawing.Size(196, 20)
        Me.chkVerification.TabIndex = 23
        Me.chkVerification.Text = "Check If Verification is Completed"
        Me.chkVerification.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 267)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 16)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Comment"
        '
        'txtRemarks
        '
        Me.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRemarks.Location = New System.Drawing.Point(68, 265)
        Me.txtRemarks.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRemarks.Size = New System.Drawing.Size(212, 76)
        Me.txtRemarks.TabIndex = 21
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 16)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "Lodgement ID"
        '
        'txtledgmentID
        '
        Me.txtledgmentID.BackColor = System.Drawing.SystemColors.Window
        Me.txtledgmentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtledgmentID.Location = New System.Drawing.Point(117, 13)
        Me.txtledgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtledgmentID.Name = "txtledgmentID"
        Me.txtledgmentID.ReadOnly = True
        Me.txtledgmentID.Size = New System.Drawing.Size(163, 20)
        Me.txtledgmentID.TabIndex = 19
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnCancel)
        Me.GroupBox2.Controls.Add(Me.btnClose)
        Me.GroupBox2.Controls.Add(Me.btnUpdate)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 356)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(286, 44)
        Me.GroupBox2.TabIndex = 12
        Me.GroupBox2.TabStop = False
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
        Me.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCancel.Location = New System.Drawing.Point(129, 15)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(29, 23)
        Me.btnCancel.TabIndex = 22
        Me.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
        Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(250, 15)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(29, 23)
        Me.btnClose.TabIndex = 21
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(8, 15)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(29, 23)
        Me.btnUpdate.TabIndex = 20
        Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'frmVerification
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(306, 406)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmVerification"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lodgment CSV Verification..."
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtdesc As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtlodgmentAmt As System.Windows.Forms.TextBox
    Friend WithEvents chkVerification As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtledgmentID As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents ChkDesc As System.Windows.Forms.CheckBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtEmpSearch As System.Windows.Forms.TextBox
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents lblSubplan As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cbMilitary As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtSetNo As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtBatchNo As System.Windows.Forms.TextBox
End Class
