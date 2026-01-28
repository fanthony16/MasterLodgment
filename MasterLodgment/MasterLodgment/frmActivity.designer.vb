<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmActivity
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
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.GroupBox7 = New System.Windows.Forms.GroupBox
        Me.txtPView = New System.Windows.Forms.Button
        Me.txtPEdit = New System.Windows.Forms.Button
        Me.btnGetApproval = New System.Windows.Forms.Button
        Me.btnPUnTagAll = New System.Windows.Forms.Button
        Me.btnPTagAll = New System.Windows.Forms.Button
        Me.btnNewRisk = New System.Windows.Forms.Button
        Me.GroupBox8 = New System.Windows.Forms.GroupBox
        Me.gridPending = New System.Windows.Forms.DataGrid
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.btnFView = New System.Windows.Forms.Button
        Me.btnApprove = New System.Windows.Forms.Button
        Me.btnRetrieve = New System.Windows.Forms.Button
        Me.btnFTagAll = New System.Windows.Forms.Button
        Me.btnFUnTagAll = New System.Windows.Forms.Button
        Me.GroupBox6 = New System.Windows.Forms.GroupBox
        Me.grid4Approval = New System.Windows.Forms.DataGrid
        Me.TabPage3 = New System.Windows.Forms.TabPage
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.btnAView = New System.Windows.Forms.Button
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.gridApproved = New System.Windows.Forms.DataGrid
        Me.TabPage4 = New System.Windows.Forms.TabPage
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.btnAlView = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.gridAll = New System.Windows.Forms.DataGrid
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        CType(Me.gridPending, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        CType(Me.grid4Approval, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.gridApproved, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.gridAll, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(3, 1)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(736, 543)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage1.Controls.Add(Me.GroupBox7)
        Me.TabPage1.Controls.Add(Me.GroupBox8)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage1.Size = New System.Drawing.Size(728, 514)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Pending"
        '
        'GroupBox7
        '
        Me.GroupBox7.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox7.Controls.Add(Me.txtPView)
        Me.GroupBox7.Controls.Add(Me.txtPEdit)
        Me.GroupBox7.Controls.Add(Me.btnGetApproval)
        Me.GroupBox7.Controls.Add(Me.btnPUnTagAll)
        Me.GroupBox7.Controls.Add(Me.btnPTagAll)
        Me.GroupBox7.Controls.Add(Me.btnNewRisk)
        Me.GroupBox7.Location = New System.Drawing.Point(7, 467)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(715, 42)
        Me.GroupBox7.TabIndex = 3
        Me.GroupBox7.TabStop = False
        '
        'txtPView
        '
        Me.txtPView.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtPView.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txtPView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.txtPView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
        Me.txtPView.Location = New System.Drawing.Point(679, 11)
        Me.txtPView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPView.Name = "txtPView"
        Me.txtPView.Size = New System.Drawing.Size(30, 26)
        Me.txtPView.TabIndex = 17
        Me.txtPView.UseVisualStyleBackColor = False
        '
        'txtPEdit
        '
        Me.txtPEdit.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtPEdit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txtPEdit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.txtPEdit.Image = Global.MasterLodgment.My.Resources.Resources.editicon1
        Me.txtPEdit.Location = New System.Drawing.Point(643, 11)
        Me.txtPEdit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPEdit.Name = "txtPEdit"
        Me.txtPEdit.Size = New System.Drawing.Size(30, 26)
        Me.txtPEdit.TabIndex = 19
        Me.txtPEdit.UseVisualStyleBackColor = False
        '
        'btnGetApproval
        '
        Me.btnGetApproval.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnGetApproval.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGetApproval.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnGetApproval.Image = Global.MasterLodgment.My.Resources.Resources.getapprovalicon
        Me.btnGetApproval.Location = New System.Drawing.Point(91, 11)
        Me.btnGetApproval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnGetApproval.Name = "btnGetApproval"
        Me.btnGetApproval.Size = New System.Drawing.Size(34, 26)
        Me.btnGetApproval.TabIndex = 18
        Me.btnGetApproval.UseVisualStyleBackColor = False
        '
        'btnPUnTagAll
        '
        Me.btnPUnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnPUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnPUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
        Me.btnPUnTagAll.Location = New System.Drawing.Point(65, 14)
        Me.btnPUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnPUnTagAll.Name = "btnPUnTagAll"
        Me.btnPUnTagAll.Size = New System.Drawing.Size(20, 20)
        Me.btnPUnTagAll.TabIndex = 15
        Me.btnPUnTagAll.UseVisualStyleBackColor = False
        '
        'btnPTagAll
        '
        Me.btnPTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnPTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnPTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
        Me.btnPTagAll.Location = New System.Drawing.Point(39, 14)
        Me.btnPTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnPTagAll.Name = "btnPTagAll"
        Me.btnPTagAll.Size = New System.Drawing.Size(20, 20)
        Me.btnPTagAll.TabIndex = 16
        Me.btnPTagAll.UseVisualStyleBackColor = False
        '
        'btnNewRisk
        '
        Me.btnNewRisk.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnNewRisk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNewRisk.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNewRisk.Image = Global.MasterLodgment.My.Resources.Resources.newicom1
        Me.btnNewRisk.Location = New System.Drawing.Point(6, 11)
        Me.btnNewRisk.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnNewRisk.Name = "btnNewRisk"
        Me.btnNewRisk.Size = New System.Drawing.Size(27, 26)
        Me.btnNewRisk.TabIndex = 14
        Me.btnNewRisk.UseVisualStyleBackColor = False
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.gridPending)
        Me.GroupBox8.Location = New System.Drawing.Point(5, -1)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(718, 469)
        Me.GroupBox8.TabIndex = 2
        Me.GroupBox8.TabStop = False
        '
        'gridPending
        '
        Me.gridPending.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridPending.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridPending.DataMember = ""
        Me.gridPending.GridLineColor = System.Drawing.SystemColors.ActiveBorder
        Me.gridPending.HeaderBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridPending.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridPending.Location = New System.Drawing.Point(6, 11)
        Me.gridPending.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridPending.Name = "gridPending"
        Me.gridPending.Size = New System.Drawing.Size(707, 450)
        Me.gridPending.TabIndex = 7
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage2.Controls.Add(Me.GroupBox5)
        Me.TabPage2.Controls.Add(Me.GroupBox6)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage2.Size = New System.Drawing.Size(728, 514)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "For Approval"
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox5.Controls.Add(Me.btnFView)
        Me.GroupBox5.Controls.Add(Me.btnApprove)
        Me.GroupBox5.Controls.Add(Me.btnRetrieve)
        Me.GroupBox5.Controls.Add(Me.btnFTagAll)
        Me.GroupBox5.Controls.Add(Me.btnFUnTagAll)
        Me.GroupBox5.Location = New System.Drawing.Point(7, 465)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(715, 43)
        Me.GroupBox5.TabIndex = 3
        Me.GroupBox5.TabStop = False
        '
        'btnFView
        '
        Me.btnFView.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnFView.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnFView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
        Me.btnFView.Location = New System.Drawing.Point(679, 11)
        Me.btnFView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFView.Name = "btnFView"
        Me.btnFView.Size = New System.Drawing.Size(30, 26)
        Me.btnFView.TabIndex = 11
        Me.btnFView.UseVisualStyleBackColor = False
        '
        'btnApprove
        '
        Me.btnApprove.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnApprove.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnApprove.Image = Global.MasterLodgment.My.Resources.Resources.approvalicon
        Me.btnApprove.Location = New System.Drawing.Point(94, 11)
        Me.btnApprove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(30, 26)
        Me.btnApprove.TabIndex = 14
        Me.btnApprove.UseVisualStyleBackColor = False
        '
        'btnRetrieve
        '
        Me.btnRetrieve.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnRetrieve.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRetrieve.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnRetrieve.Image = Global.MasterLodgment.My.Resources.Resources.retrieveicon
        Me.btnRetrieve.Location = New System.Drawing.Point(6, 11)
        Me.btnRetrieve.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnRetrieve.Name = "btnRetrieve"
        Me.btnRetrieve.Size = New System.Drawing.Size(30, 26)
        Me.btnRetrieve.TabIndex = 14
        Me.btnRetrieve.UseVisualStyleBackColor = False
        '
        'btnFTagAll
        '
        Me.btnFTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnFTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnFTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
        Me.btnFTagAll.Location = New System.Drawing.Point(42, 14)
        Me.btnFTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFTagAll.Name = "btnFTagAll"
        Me.btnFTagAll.Size = New System.Drawing.Size(20, 20)
        Me.btnFTagAll.TabIndex = 10
        Me.btnFTagAll.UseVisualStyleBackColor = False
        '
        'btnFUnTagAll
        '
        Me.btnFUnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnFUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnFUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
        Me.btnFUnTagAll.Location = New System.Drawing.Point(68, 14)
        Me.btnFUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFUnTagAll.Name = "btnFUnTagAll"
        Me.btnFUnTagAll.Size = New System.Drawing.Size(20, 20)
        Me.btnFUnTagAll.TabIndex = 9
        Me.btnFUnTagAll.UseVisualStyleBackColor = False
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.grid4Approval)
        Me.GroupBox6.Location = New System.Drawing.Point(5, -2)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(716, 468)
        Me.GroupBox6.TabIndex = 2
        Me.GroupBox6.TabStop = False
        '
        'grid4Approval
        '
        Me.grid4Approval.BackgroundColor = System.Drawing.SystemColors.Control
        Me.grid4Approval.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.grid4Approval.DataMember = ""
        Me.grid4Approval.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grid4Approval.Location = New System.Drawing.Point(6, 11)
        Me.grid4Approval.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.grid4Approval.Name = "grid4Approval"
        Me.grid4Approval.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.grid4Approval.Size = New System.Drawing.Size(706, 449)
        Me.grid4Approval.TabIndex = 7
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage3.Controls.Add(Me.GroupBox3)
        Me.TabPage3.Controls.Add(Me.GroupBox4)
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage3.Size = New System.Drawing.Size(728, 514)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Approved"
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox3.Controls.Add(Me.btnAView)
        Me.GroupBox3.Location = New System.Drawing.Point(7, 472)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(715, 39)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        '
        'btnAView
        '
        Me.btnAView.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnAView.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
        Me.btnAView.Location = New System.Drawing.Point(679, 11)
        Me.btnAView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAView.Name = "btnAView"
        Me.btnAView.Size = New System.Drawing.Size(30, 26)
        Me.btnAView.TabIndex = 12
        Me.btnAView.UseVisualStyleBackColor = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.gridApproved)
        Me.GroupBox4.Location = New System.Drawing.Point(5, -1)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(717, 474)
        Me.GroupBox4.TabIndex = 2
        Me.GroupBox4.TabStop = False
        '
        'gridApproved
        '
        Me.gridApproved.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridApproved.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridApproved.DataMember = ""
        Me.gridApproved.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridApproved.Location = New System.Drawing.Point(6, 11)
        Me.gridApproved.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridApproved.Name = "gridApproved"
        Me.gridApproved.Size = New System.Drawing.Size(707, 453)
        Me.gridApproved.TabIndex = 7
        '
        'TabPage4
        '
        Me.TabPage4.BackColor = System.Drawing.SystemColors.Control
        Me.TabPage4.Controls.Add(Me.GroupBox2)
        Me.TabPage4.Controls.Add(Me.GroupBox1)
        Me.TabPage4.Location = New System.Drawing.Point(4, 25)
        Me.TabPage4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage4.Size = New System.Drawing.Size(728, 514)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "All"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox2.Controls.Add(Me.btnAlView)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 470)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(715, 38)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'btnAlView
        '
        Me.btnAlView.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnAlView.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAlView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAlView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
        Me.btnAlView.Location = New System.Drawing.Point(679, 8)
        Me.btnAlView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAlView.Name = "btnAlView"
        Me.btnAlView.Size = New System.Drawing.Size(30, 26)
        Me.btnAlView.TabIndex = 13
        Me.btnAlView.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.gridAll)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(717, 471)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'gridAll
        '
        Me.gridAll.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridAll.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridAll.DataMember = ""
        Me.gridAll.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridAll.Location = New System.Drawing.Point(5, 11)
        Me.gridAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridAll.Name = "gridAll"
        Me.gridAll.Size = New System.Drawing.Size(707, 448)
        Me.gridAll.TabIndex = 7
        '
        'frmActivity
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(741, 545)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmActivity"
        Me.Text = "Risk Activities"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox8.ResumeLayout(False)
        CType(Me.gridPending, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox6.ResumeLayout(False)
        CType(Me.grid4Approval, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.gridApproved, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage4.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.gridAll, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents gridAll As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents gridPending As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents grid4Approval As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents gridApproved As System.Windows.Forms.DataGrid
    Friend WithEvents btnFView As System.Windows.Forms.Button
    Friend WithEvents btnFTagAll As System.Windows.Forms.Button
    Friend WithEvents btnFUnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnNewRisk As System.Windows.Forms.Button
    Friend WithEvents txtPEdit As System.Windows.Forms.Button
    Friend WithEvents btnGetApproval As System.Windows.Forms.Button
    Friend WithEvents txtPView As System.Windows.Forms.Button
    Friend WithEvents btnPUnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnPTagAll As System.Windows.Forms.Button
    Friend WithEvents btnRetrieve As System.Windows.Forms.Button
    Friend WithEvents btnApprove As System.Windows.Forms.Button
    Friend WithEvents btnAView As System.Windows.Forms.Button
    Friend WithEvents btnAlView As System.Windows.Forms.Button
End Class
