<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataCorrectionReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDataCorrectionReport))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.txtDate = New System.Windows.Forms.DateTimePicker
        Me.rdSummary = New System.Windows.Forms.RadioButton
        Me.rdDIndividual = New System.Windows.Forms.RadioButton
        Me.btnShow = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.cbUsers = New System.Windows.Forms.ComboBox
        Me.lbltotalRecord = New System.Windows.Forms.Label
        Me.DataGrid2 = New System.Windows.Forms.DataGrid
        Me.btnSave = New System.Windows.Forms.Button
        Me.rdFieldCount = New System.Windows.Forms.RadioButton
        Me.DataGrid3 = New System.Windows.Forms.DataGrid
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DataGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGrid3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DataGrid3)
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.DataGrid2)
        Me.GroupBox1.Controls.Add(Me.lbltotalRecord)
        Me.GroupBox1.Controls.Add(Me.DataGrid1)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 31)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(684, 483)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'DataGrid1
        '
        Me.DataGrid1.DataMember = ""
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Location = New System.Drawing.Point(6, 10)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.Size = New System.Drawing.Size(673, 436)
        Me.DataGrid1.TabIndex = 27
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rdFieldCount)
        Me.GroupBox2.Controls.Add(Me.cbUsers)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.btnShow)
        Me.GroupBox2.Controls.Add(Me.rdDIndividual)
        Me.GroupBox2.Controls.Add(Me.rdSummary)
        Me.GroupBox2.Controls.Add(Me.txtDate)
        Me.GroupBox2.Location = New System.Drawing.Point(2, -5)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(685, 38)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        '
        'txtDate
        '
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(565, 8)
        Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(81, 20)
        Me.txtDate.TabIndex = 16
        '
        'rdSummary
        '
        Me.rdSummary.AutoSize = True
        Me.rdSummary.Location = New System.Drawing.Point(6, 10)
        Me.rdSummary.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdSummary.Name = "rdSummary"
        Me.rdSummary.Size = New System.Drawing.Size(70, 20)
        Me.rdSummary.TabIndex = 17
        Me.rdSummary.TabStop = True
        Me.rdSummary.Text = "Summary"
        Me.rdSummary.UseVisualStyleBackColor = True
        '
        'rdDIndividual
        '
        Me.rdDIndividual.AutoSize = True
        Me.rdDIndividual.Location = New System.Drawing.Point(128, 10)
        Me.rdDIndividual.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdDIndividual.Name = "rdDIndividual"
        Me.rdDIndividual.Size = New System.Drawing.Size(131, 20)
        Me.rdDIndividual.TabIndex = 18
        Me.rdDIndividual.TabStop = True
        Me.rdDIndividual.Text = "Show Updated Values"
        Me.rdDIndividual.UseVisualStyleBackColor = True
        '
        'btnShow
        '
        Me.btnShow.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShow.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShow.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnShow.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnShow.Location = New System.Drawing.Point(652, 8)
        Me.btnShow.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New System.Drawing.Size(27, 20)
        Me.btnShow.TabIndex = 20
        Me.btnShow.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnShow.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(329, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(94, 16)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Select User Name"
        Me.Label1.Visible = False
        '
        'cbUsers
        '
        Me.cbUsers.FormattingEnabled = True
        Me.cbUsers.Location = New System.Drawing.Point(428, 8)
        Me.cbUsers.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbUsers.Name = "cbUsers"
        Me.cbUsers.Size = New System.Drawing.Size(130, 24)
        Me.cbUsers.TabIndex = 23
        Me.cbUsers.Visible = False
        '
        'lbltotalRecord
        '
        Me.lbltotalRecord.AutoSize = True
        Me.lbltotalRecord.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbltotalRecord.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotalRecord.ForeColor = System.Drawing.SystemColors.Window
        Me.lbltotalRecord.Location = New System.Drawing.Point(6, 451)
        Me.lbltotalRecord.Name = "lbltotalRecord"
        Me.lbltotalRecord.Size = New System.Drawing.Size(44, 16)
        Me.lbltotalRecord.TabIndex = 28
        Me.lbltotalRecord.Text = "Label2"
        Me.lbltotalRecord.Visible = False
        '
        'DataGrid2
        '
        Me.DataGrid2.DataMember = ""
        Me.DataGrid2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid2.Location = New System.Drawing.Point(6, 9)
        Me.DataGrid2.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.DataGrid2.Name = "DataGrid2"
        Me.DataGrid2.Size = New System.Drawing.Size(673, 436)
        Me.DataGrid2.TabIndex = 29
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnSave.Location = New System.Drawing.Point(654, 448)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(24, 22)
        Me.btnSave.TabIndex = 30
        Me.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'rdFieldCount
        '
        Me.rdFieldCount.AutoSize = True
        Me.rdFieldCount.Location = New System.Drawing.Point(306, 10)
        Me.rdFieldCount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdFieldCount.Name = "rdFieldCount"
        Me.rdFieldCount.Size = New System.Drawing.Size(115, 20)
        Me.rdFieldCount.TabIndex = 24
        Me.rdFieldCount.TabStop = True
        Me.rdFieldCount.Text = "Show Fields Count"
        Me.rdFieldCount.UseVisualStyleBackColor = True
        '
        'DataGrid3
        '
        Me.DataGrid3.DataMember = ""
        Me.DataGrid3.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid3.Location = New System.Drawing.Point(6, 8)
        Me.DataGrid3.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.DataGrid3.Name = "DataGrid3"
        Me.DataGrid3.Size = New System.Drawing.Size(673, 436)
        Me.DataGrid3.TabIndex = 31
        '
        'frmDataCorrectionReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(690, 517)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDataCorrectionReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "DataUpdate Report Screen"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.DataGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGrid3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents rdDIndividual As System.Windows.Forms.RadioButton
    Friend WithEvents rdSummary As System.Windows.Forms.RadioButton
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbUsers As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnShow As System.Windows.Forms.Button
    Friend WithEvents lbltotalRecord As System.Windows.Forms.Label
    Friend WithEvents DataGrid2 As System.Windows.Forms.DataGrid
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents rdFieldCount As System.Windows.Forms.RadioButton
    Friend WithEvents DataGrid3 As System.Windows.Forms.DataGrid
End Class
