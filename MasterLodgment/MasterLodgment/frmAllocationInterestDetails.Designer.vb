<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAllocationInterestDetails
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAllocationInterestDetails))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnFind = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblAmount = New System.Windows.Forms.Label
        Me.Labeltimer = New System.Windows.Forms.Label
        Me.btnSave = New System.Windows.Forms.Button
        Me.ProgressBar = New System.Windows.Forms.ProgressBar
        Me.gridDetails = New System.Windows.Forms.GroupBox
        Me.gridInterest = New System.Windows.Forms.DataGridView
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.gridcontextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cnmTag = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmUnTag = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmTagAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmUnTagAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmGenerateCSV = New System.Windows.Forms.ToolStripMenuItem
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.rdProcessed = New System.Windows.Forms.RadioButton
        Me.rdUnprocessed = New System.Windows.Forms.RadioButton
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.gridDetails.SuspendLayout()
        CType(Me.gridInterest, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gridcontextMenu.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtEndDate)
        Me.GroupBox1.Controls.Add(Me.txtStartDate)
        Me.GroupBox1.Location = New System.Drawing.Point(3, -3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(795, 45)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btnFind
        '
        Me.btnFind.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnFind.FlatAppearance.BorderSize = 0
        Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnFind.Location = New System.Drawing.Point(336, 13)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(59, 23)
        Me.btnFind.TabIndex = 3
        Me.btnFind.Text = "Find"
        Me.btnFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnFind.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(200, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Start Date"
        '
        'txtEndDate
        '
        Me.txtEndDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(250, 16)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(81, 20)
        Me.txtEndDate.TabIndex = 1
        '
        'txtStartDate
        '
        Me.txtStartDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(65, 15)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(80, 20)
        Me.txtStartDate.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.lblAmount)
        Me.GroupBox2.Controls.Add(Me.Labeltimer)
        Me.GroupBox2.Controls.Add(Me.btnSave)
        Me.GroupBox2.Controls.Add(Me.ProgressBar)
        Me.GroupBox2.Location = New System.Drawing.Point(2, 655)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(795, 36)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmount.Location = New System.Drawing.Point(128, 11)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(12, 16)
        Me.lblAmount.TabIndex = 31
        Me.lblAmount.Text = "."
        '
        'Labeltimer
        '
        Me.Labeltimer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Labeltimer.AutoSize = True
        Me.Labeltimer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labeltimer.Location = New System.Drawing.Point(607, 11)
        Me.Labeltimer.Name = "Labeltimer"
        Me.Labeltimer.Size = New System.Drawing.Size(36, 16)
        Me.Labeltimer.TabIndex = 30
        Me.Labeltimer.Text = "00:00"
        '
        'btnSave
        '
        Me.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnSave.FlatAppearance.BorderSize = 0
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.Location = New System.Drawing.Point(1, 8)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(104, 23)
        Me.btnSave.TabIndex = 4
        Me.btnSave.Text = "Save To File"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'ProgressBar
        '
        Me.ProgressBar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar.Location = New System.Drawing.Point(705, 8)
        Me.ProgressBar.Name = "ProgressBar"
        Me.ProgressBar.Size = New System.Drawing.Size(86, 23)
        Me.ProgressBar.TabIndex = 0
        '
        'gridDetails
        '
        Me.gridDetails.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gridDetails.Controls.Add(Me.gridInterest)
        Me.gridDetails.Location = New System.Drawing.Point(3, 41)
        Me.gridDetails.Name = "gridDetails"
        Me.gridDetails.Size = New System.Drawing.Size(795, 618)
        Me.gridDetails.TabIndex = 2
        Me.gridDetails.TabStop = False
        '
        'gridInterest
        '
        Me.gridInterest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridInterest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridInterest.Location = New System.Drawing.Point(3, 16)
        Me.gridInterest.Name = "gridInterest"
        Me.gridInterest.Size = New System.Drawing.Size(789, 599)
        Me.gridInterest.TabIndex = 0
        '
        'BackgroundWorker1
        '
        '
        'Timer1
        '
        '
        'gridcontextMenu
        '
        Me.gridcontextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.cnmTag, Me.cnmUnTag, Me.cnmTagAll, Me.cnmUnTagAll, Me.cnmGenerateCSV})
        Me.gridcontextMenu.Name = "contextMenuothers"
        Me.gridcontextMenu.Size = New System.Drawing.Size(201, 114)
        '
        'cnmTag
        '
        Me.cnmTag.Name = "cnmTag"
        Me.cnmTag.Size = New System.Drawing.Size(200, 22)
        Me.cnmTag.Text = "Tag Selected Row(s)"
        '
        'cnmUnTag
        '
        Me.cnmUnTag.Name = "cnmUnTag"
        Me.cnmUnTag.Size = New System.Drawing.Size(200, 22)
        Me.cnmUnTag.Text = "Un-Tag Selected Row(s)"
        '
        'cnmTagAll
        '
        Me.cnmTagAll.Name = "cnmTagAll"
        Me.cnmTagAll.Size = New System.Drawing.Size(200, 22)
        Me.cnmTagAll.Text = "Tag All Rows"
        '
        'cnmUnTagAll
        '
        Me.cnmUnTagAll.Name = "cnmUnTagAll"
        Me.cnmUnTagAll.Size = New System.Drawing.Size(200, 22)
        Me.cnmUnTagAll.Text = "UnTag All Rows"
        '
        'cnmGenerateCSV
        '
        Me.cnmGenerateCSV.Name = "cnmGenerateCSV"
        Me.cnmGenerateCSV.Size = New System.Drawing.Size(200, 22)
        Me.cnmGenerateCSV.Text = "Generate CSV"
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.rdUnprocessed)
        Me.GroupBox3.Controls.Add(Me.rdProcessed)
        Me.GroupBox3.Location = New System.Drawing.Point(490, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(299, 34)
        Me.GroupBox3.TabIndex = 4
        Me.GroupBox3.TabStop = False
        '
        'rdProcessed
        '
        Me.rdProcessed.AutoSize = True
        Me.rdProcessed.Location = New System.Drawing.Point(10, 10)
        Me.rdProcessed.Name = "rdProcessed"
        Me.rdProcessed.Size = New System.Drawing.Size(77, 20)
        Me.rdProcessed.TabIndex = 0
        Me.rdProcessed.TabStop = True
        Me.rdProcessed.Text = "Processed"
        Me.rdProcessed.UseVisualStyleBackColor = True
        '
        'rdUnprocessed
        '
        Me.rdUnprocessed.AutoSize = True
        Me.rdUnprocessed.Location = New System.Drawing.Point(199, 11)
        Me.rdUnprocessed.Name = "rdUnprocessed"
        Me.rdUnprocessed.Size = New System.Drawing.Size(94, 20)
        Me.rdUnprocessed.TabIndex = 1
        Me.rdUnprocessed.TabStop = True
        Me.rdUnprocessed.Text = "Un-Processed"
        Me.rdUnprocessed.UseVisualStyleBackColor = True
        '
        'frmAllocationInterestDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(801, 693)
        Me.Controls.Add(Me.gridDetails)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmAllocationInterestDetails"
        Me.Text = "Uploaded Contribution Accrued Interest on Allocaation"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.gridDetails.ResumeLayout(False)
        CType(Me.gridInterest, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gridcontextMenu.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents gridDetails As System.Windows.Forms.GroupBox
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents gridInterest As System.Windows.Forms.DataGridView
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents ProgressBar As System.Windows.Forms.ProgressBar
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Labeltimer As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents gridcontextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cnmTag As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmUnTag As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmGenerateCSV As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmTagAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmUnTagAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rdUnprocessed As System.Windows.Forms.RadioButton
    Friend WithEvents rdProcessed As System.Windows.Forms.RadioButton
End Class
