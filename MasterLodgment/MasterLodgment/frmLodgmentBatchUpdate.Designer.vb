<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgmentBatchUpdate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLodgmentBatchUpdate))
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.grpBoxUnUpdatable = New System.Windows.Forms.GroupBox
        Me.lblException = New System.Windows.Forms.Label
        Me.gridUnUpdated = New System.Windows.Forms.DataGrid
        Me.grdBoxUpdatable = New System.Windows.Forms.GroupBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.lblUpperCount = New System.Windows.Forms.Label
        Me.lblUpdateStatus = New System.Windows.Forms.Label
        Me.gridBatchUpdate = New System.Windows.Forms.DataGrid
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblCount = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtTotalAmount = New System.Windows.Forms.TextBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtProcessDate = New System.Windows.Forms.DateTimePicker
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.ProgressBar1 = New System.Windows.Forms.ToolStripProgressBar
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.link_twenty = New System.Windows.Forms.LinkLabel
        Me.link_All = New System.Windows.Forms.LinkLabel
        Me.gridException = New System.Windows.Forms.DataGrid
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.lblTimer = New System.Windows.Forms.Label
        Me.btnShow = New System.Windows.Forms.Button
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.GroupBox4.SuspendLayout()
        Me.grpBoxUnUpdatable.SuspendLayout()
        CType(Me.gridUnUpdated, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grdBoxUpdatable.SuspendLayout()
        CType(Me.gridBatchUpdate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.gridException, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.grpBoxUnUpdatable)
        Me.GroupBox4.Controls.Add(Me.grdBoxUpdatable)
        Me.GroupBox4.Controls.Add(Me.GroupBox2)
        Me.GroupBox4.Location = New System.Drawing.Point(302, 34)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Size = New System.Drawing.Size(887, 639)
        Me.GroupBox4.TabIndex = 50
        Me.GroupBox4.TabStop = False
        '
        'grpBoxUnUpdatable
        '
        Me.grpBoxUnUpdatable.Controls.Add(Me.lblException)
        Me.grpBoxUnUpdatable.Controls.Add(Me.gridUnUpdated)
        Me.grpBoxUnUpdatable.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpBoxUnUpdatable.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.grpBoxUnUpdatable.Location = New System.Drawing.Point(6, 323)
        Me.grpBoxUnUpdatable.Name = "grpBoxUnUpdatable"
        Me.grpBoxUnUpdatable.Size = New System.Drawing.Size(875, 273)
        Me.grpBoxUnUpdatable.TabIndex = 10
        Me.grpBoxUnUpdatable.TabStop = False
        Me.grpBoxUnUpdatable.Text = "Excempted Uploads for Updated"
        '
        'lblException
        '
        Me.lblException.AutoSize = True
        Me.lblException.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblException.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblException.ForeColor = System.Drawing.Color.Red
        Me.lblException.Location = New System.Drawing.Point(12, 12)
        Me.lblException.Name = "lblException"
        Me.lblException.Size = New System.Drawing.Size(23, 18)
        Me.lblException.TabIndex = 3
        Me.lblException.Text = "..."
        '
        'gridUnUpdated
        '
        Me.gridUnUpdated.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridUnUpdated.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridUnUpdated.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridUnUpdated.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridUnUpdated.DataMember = ""
        Me.gridUnUpdated.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridUnUpdated.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridUnUpdated.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridUnUpdated.LinkColor = System.Drawing.SystemColors.Control
        Me.gridUnUpdated.Location = New System.Drawing.Point(6, 12)
        Me.gridUnUpdated.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridUnUpdated.Name = "gridUnUpdated"
        Me.gridUnUpdated.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridUnUpdated.Size = New System.Drawing.Size(864, 252)
        Me.gridUnUpdated.TabIndex = 2
        '
        'grdBoxUpdatable
        '
        Me.grdBoxUpdatable.Controls.Add(Me.Label5)
        Me.grdBoxUpdatable.Controls.Add(Me.lblUpperCount)
        Me.grdBoxUpdatable.Controls.Add(Me.lblUpdateStatus)
        Me.grdBoxUpdatable.Controls.Add(Me.gridBatchUpdate)
        Me.grdBoxUpdatable.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdBoxUpdatable.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.grdBoxUpdatable.Location = New System.Drawing.Point(6, 7)
        Me.grdBoxUpdatable.Name = "grdBoxUpdatable"
        Me.grdBoxUpdatable.Size = New System.Drawing.Size(875, 317)
        Me.grdBoxUpdatable.TabIndex = 9
        Me.grdBoxUpdatable.TabStop = False
        Me.grdBoxUpdatable.Text = "Uploads to be Updated"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.Window
        Me.Label5.Location = New System.Drawing.Point(716, 12)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 18)
        Me.Label5.TabIndex = 55
        Me.Label5.Text = "Updating..."
        '
        'lblUpperCount
        '
        Me.lblUpperCount.AutoSize = True
        Me.lblUpperCount.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblUpperCount.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUpperCount.ForeColor = System.Drawing.SystemColors.Window
        Me.lblUpperCount.Location = New System.Drawing.Point(827, 12)
        Me.lblUpperCount.Name = "lblUpperCount"
        Me.lblUpperCount.Size = New System.Drawing.Size(23, 18)
        Me.lblUpperCount.TabIndex = 54
        Me.lblUpperCount.Text = "..."
        '
        'lblUpdateStatus
        '
        Me.lblUpdateStatus.AutoSize = True
        Me.lblUpdateStatus.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblUpdateStatus.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUpdateStatus.ForeColor = System.Drawing.SystemColors.Window
        Me.lblUpdateStatus.Location = New System.Drawing.Point(797, 12)
        Me.lblUpdateStatus.Name = "lblUpdateStatus"
        Me.lblUpdateStatus.Size = New System.Drawing.Size(16, 18)
        Me.lblUpdateStatus.TabIndex = 53
        Me.lblUpdateStatus.Text = "0"
        '
        'gridBatchUpdate
        '
        Me.gridBatchUpdate.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridBatchUpdate.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridBatchUpdate.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridBatchUpdate.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridBatchUpdate.DataMember = ""
        Me.gridBatchUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridBatchUpdate.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridBatchUpdate.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridBatchUpdate.LinkColor = System.Drawing.SystemColors.Control
        Me.gridBatchUpdate.Location = New System.Drawing.Point(6, 12)
        Me.gridBatchUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridBatchUpdate.Name = "gridBatchUpdate"
        Me.gridBatchUpdate.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridBatchUpdate.Size = New System.Drawing.Size(864, 297)
        Me.gridBatchUpdate.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.btnUpdate)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.lblCount)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.txtTotalAmount)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 596)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(875, 39)
        Me.GroupBox2.TabIndex = 8
        Me.GroupBox2.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(763, 15)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 16)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Update ML>>>"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(239, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(128, 16)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Total Amount Fetched"
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCount.Location = New System.Drawing.Point(200, 13)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(14, 16)
        Me.lblCount.TabIndex = 10
        Me.lblCount.Text = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(2, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(148, 16)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Total Updatable Count >>>"
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalAmount.Enabled = False
        Me.txtTotalAmount.Location = New System.Drawing.Point(381, 13)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.Size = New System.Drawing.Size(235, 20)
        Me.txtTotalAmount.TabIndex = 8
        Me.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.btnShow)
        Me.GroupBox1.Controls.Add(Me.txtProcessDate)
        Me.GroupBox1.Location = New System.Drawing.Point(302, -1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(887, 39)
        Me.GroupBox1.TabIndex = 51
        Me.GroupBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(676, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Process Date"
        '
        'txtProcessDate
        '
        Me.txtProcessDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtProcessDate.Location = New System.Drawing.Point(753, 14)
        Me.txtProcessDate.Name = "txtProcessDate"
        Me.txtProcessDate.Size = New System.Drawing.Size(102, 20)
        Me.txtProcessDate.TabIndex = 0
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProgressBar1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 676)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1197, 22)
        Me.StatusStrip1.TabIndex = 52
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(100, 16)
        Me.ProgressBar1.Step = 5
        Me.ProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        '
        'BackgroundWorker1
        '
        '
        'Timer1
        '
        '
        'Timer2
        '
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.link_twenty)
        Me.GroupBox3.Controls.Add(Me.link_All)
        Me.GroupBox3.Controls.Add(Me.gridException)
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox3.Location = New System.Drawing.Point(4, -1)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(296, 674)
        Me.GroupBox3.TabIndex = 53
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Un-Updated List"
        '
        'link_twenty
        '
        Me.link_twenty.AutoSize = True
        Me.link_twenty.Cursor = System.Windows.Forms.Cursors.Hand
        Me.link_twenty.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.link_twenty.Location = New System.Drawing.Point(5, 653)
        Me.link_twenty.Name = "link_twenty"
        Me.link_twenty.Size = New System.Drawing.Size(210, 16)
        Me.link_twenty.TabIndex = 7
        Me.link_twenty.TabStop = True
        Me.link_twenty.Text = "Lists First 20 Un-Updated Lodgements"
        '
        'link_All
        '
        Me.link_All.AutoSize = True
        Me.link_All.Cursor = System.Windows.Forms.Cursors.Hand
        Me.link_All.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.link_All.Location = New System.Drawing.Point(244, 653)
        Me.link_All.Name = "link_All"
        Me.link_All.Size = New System.Drawing.Size(54, 16)
        Me.link_All.TabIndex = 6
        Me.link_All.TabStop = True
        Me.link_All.Text = "Show All"
        '
        'gridException
        '
        Me.gridException.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridException.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridException.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridException.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridException.DataMember = ""
        Me.gridException.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridException.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridException.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridException.LinkColor = System.Drawing.SystemColors.Control
        Me.gridException.Location = New System.Drawing.Point(5, 13)
        Me.gridException.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridException.Name = "gridException"
        Me.gridException.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridException.Size = New System.Drawing.Size(286, 635)
        Me.gridException.TabIndex = 4
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UpdateToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(113, 26)
        '
        'UpdateToolStripMenuItem
        '
        Me.UpdateToolStripMenuItem.Name = "UpdateToolStripMenuItem"
        Me.UpdateToolStripMenuItem.Size = New System.Drawing.Size(112, 22)
        Me.UpdateToolStripMenuItem.Text = "Update"
        '
        'lblTimer
        '
        Me.lblTimer.AutoSize = True
        Me.lblTimer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTimer.Location = New System.Drawing.Point(109, 679)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(44, 16)
        Me.lblTimer.TabIndex = 54
        Me.lblTimer.Text = "Label6"
        '
        'btnShow
        '
        Me.btnShow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShow.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnShow.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnShow.Location = New System.Drawing.Point(854, 14)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(26, 20)
        Me.btnShow.TabIndex = 1
        Me.btnShow.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnUpdate.Location = New System.Drawing.Point(845, 11)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(23, 23)
        Me.btnUpdate.TabIndex = 12
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'frmLodgmentBatchUpdate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1197, 698)
        Me.Controls.Add(Me.lblTimer)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox4)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLodgmentBatchUpdate"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Batch Lodgement Update"
        Me.GroupBox4.ResumeLayout(False)
        Me.grpBoxUnUpdatable.ResumeLayout(False)
        Me.grpBoxUnUpdatable.PerformLayout()
        CType(Me.gridUnUpdated, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grdBoxUpdatable.ResumeLayout(False)
        Me.grdBoxUpdatable.PerformLayout()
        CType(Me.gridBatchUpdate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.gridException, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents txtProcessDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblCount As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtTotalAmount As System.Windows.Forms.TextBox
    Friend WithEvents grdBoxUpdatable As System.Windows.Forms.GroupBox
    Friend WithEvents gridBatchUpdate As System.Windows.Forms.DataGrid
    Friend WithEvents grpBoxUnUpdatable As System.Windows.Forms.GroupBox
    Friend WithEvents gridUnUpdated As System.Windows.Forms.DataGrid
    Friend WithEvents lblUpdateStatus As System.Windows.Forms.Label
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents lblUpperCount As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblException As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents gridException As System.Windows.Forms.DataGrid
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents UpdateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents link_twenty As System.Windows.Forms.LinkLabel
    Friend WithEvents link_All As System.Windows.Forms.LinkLabel
    Friend WithEvents lblTimer As System.Windows.Forms.Label
End Class
