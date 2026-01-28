<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPayoutforUpdate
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.btnDetails = New System.Windows.Forms.Button
        Me.chkAll = New System.Windows.Forms.CheckBox
        Me.chkTop = New System.Windows.Forms.CheckBox
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblAmount = New System.Windows.Forms.Label
        Me.lblTimer = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar
        Me.gridcontextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cnmSelectAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmTag = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmUnTag = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmTagAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmUnTagAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cmnDetail = New System.Windows.Forms.ToolStripMenuItem
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.gridUpload = New System.Windows.Forms.DataGridView
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.gridcontextMenu.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.gridUpload, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(539, 41)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnUpdate)
        Me.GroupBox1.Controls.Add(Me.btnDetails)
        Me.GroupBox1.Controls.Add(Me.chkAll)
        Me.GroupBox1.Controls.Add(Me.chkTop)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(539, 41)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(121, 11)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(75, 23)
        Me.btnUpdate.TabIndex = 3
        Me.btnUpdate.Text = "Update ML"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDetails
        '
        Me.btnDetails.Location = New System.Drawing.Point(6, 11)
        Me.btnDetails.Name = "btnDetails"
        Me.btnDetails.Size = New System.Drawing.Size(110, 23)
        Me.btnDetails.TabIndex = 2
        Me.btnDetails.Text = "Get Batch Details"
        Me.btnDetails.UseVisualStyleBackColor = True
        '
        'chkAll
        '
        Me.chkAll.AutoSize = True
        Me.chkAll.Location = New System.Drawing.Point(468, 11)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(65, 20)
        Me.chkAll.TabIndex = 1
        Me.chkAll.Text = "Show All"
        Me.chkAll.UseVisualStyleBackColor = True
        '
        'chkTop
        '
        Me.chkTop.AutoSize = True
        Me.chkTop.Checked = True
        Me.chkTop.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTop.Location = New System.Drawing.Point(330, 11)
        Me.chkTop.Name = "chkTop"
        Me.chkTop.Size = New System.Drawing.Size(132, 20)
        Me.chkTop.TabIndex = 0
        Me.chkTop.Text = "Show Top 100 Record"
        Me.chkTop.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 307)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(539, 42)
        Me.Panel2.TabIndex = 1
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblAmount)
        Me.GroupBox2.Controls.Add(Me.lblTimer)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.ProgressBar1)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(539, 42)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmount.Location = New System.Drawing.Point(415, 21)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(14, 16)
        Me.lblAmount.TabIndex = 23
        Me.lblAmount.Text = "0"
        '
        'lblTimer
        '
        Me.lblTimer.AutoSize = True
        Me.lblTimer.Location = New System.Drawing.Point(106, 21)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(46, 16)
        Me.lblTimer.TabIndex = 21
        Me.lblTimer.Text = "0:00:00"
        Me.lblTimer.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(318, 21)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 16)
        Me.Label4.TabIndex = 22
        Me.Label4.Text = "Selected Amount: "
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(3, 19)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(100, 19)
        Me.ProgressBar1.Step = 5
        Me.ProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.ProgressBar1.TabIndex = 20
        Me.ProgressBar1.Visible = False
        '
        'gridcontextMenu
        '
        Me.gridcontextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.cnmSelectAll, Me.cnmTag, Me.cnmUnTag, Me.cnmTagAll, Me.cnmUnTagAll, Me.cmnDetail})
        Me.gridcontextMenu.Name = "contextMenuothers"
        Me.gridcontextMenu.Size = New System.Drawing.Size(220, 136)
        '
        'cnmSelectAll
        '
        Me.cnmSelectAll.Name = "cnmSelectAll"
        Me.cnmSelectAll.Size = New System.Drawing.Size(219, 22)
        Me.cnmSelectAll.Text = "Select All Row(s)"
        '
        'cnmTag
        '
        Me.cnmTag.Name = "cnmTag"
        Me.cnmTag.Size = New System.Drawing.Size(219, 22)
        Me.cnmTag.Text = "Tag Selected Row(s)"
        '
        'cnmUnTag
        '
        Me.cnmUnTag.Name = "cnmUnTag"
        Me.cnmUnTag.Size = New System.Drawing.Size(219, 22)
        Me.cnmUnTag.Text = "Un-Tag Selected Row(s)"
        '
        'cnmTagAll
        '
        Me.cnmTagAll.Name = "cnmTagAll"
        Me.cnmTagAll.Size = New System.Drawing.Size(219, 22)
        Me.cnmTagAll.Text = "Tag All Rows"
        '
        'cnmUnTagAll
        '
        Me.cnmUnTagAll.Name = "cnmUnTagAll"
        Me.cnmUnTagAll.Size = New System.Drawing.Size(219, 22)
        Me.cnmUnTagAll.Text = "UnTag All Rows"
        '
        'cmnDetail
        '
        Me.cmnDetail.Name = "cmnDetail"
        Me.cmnDetail.Size = New System.Drawing.Size(219, 22)
        Me.cmnDetail.Text = "Get Details For Tagged Row"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.GroupBox3)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 41)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(539, 270)
        Me.Panel3.TabIndex = 3
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.gridUpload)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(539, 270)
        Me.GroupBox3.TabIndex = 0
        Me.GroupBox3.TabStop = False
        '
        'gridUpload
        '
        Me.gridUpload.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridUpload.ContextMenuStrip = Me.gridcontextMenu
        Me.gridUpload.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridUpload.Location = New System.Drawing.Point(3, 16)
        Me.gridUpload.Name = "gridUpload"
        Me.gridUpload.Size = New System.Drawing.Size(533, 251)
        Me.gridUpload.TabIndex = 2
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 100
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'frmPayoutforUpdate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(539, 349)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmPayoutforUpdate"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Enpower Batch For ML Update"
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.gridcontextMenu.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.gridUpload, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAll As System.Windows.Forms.CheckBox
    Friend WithEvents chkTop As System.Windows.Forms.CheckBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents gridcontextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cnmSelectAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmTag As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmUnTag As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmTagAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmUnTagAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDetails As System.Windows.Forms.Button
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents gridUpload As System.Windows.Forms.DataGridView
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents lblTimer As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents cmnDetail As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
