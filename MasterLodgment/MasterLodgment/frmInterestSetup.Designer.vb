<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInterestSetup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInterestSetup))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkTillDate = New System.Windows.Forms.CheckBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.lblRateID = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.chkRate = New System.Windows.Forms.CheckBox
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.txtRate = New System.Windows.Forms.TextBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.gridRate = New System.Windows.Forms.DataGrid
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.gridRate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkTillDate)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.lblRateID)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.chkRate)
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.txtRate)
        Me.GroupBox1.Location = New System.Drawing.Point(2, -5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(483, 112)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'chkTillDate
        '
        Me.chkTillDate.AutoSize = True
        Me.chkTillDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkTillDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkTillDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkTillDate.Location = New System.Drawing.Point(299, 52)
        Me.chkTillDate.Name = "chkTillDate"
        Me.chkTillDate.Size = New System.Drawing.Size(178, 20)
        Me.chkTillDate.TabIndex = 7
        Me.chkTillDate.Text = "Enable Rate Till Current Date"
        Me.chkTillDate.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.txtEndDate)
        Me.GroupBox3.Controls.Add(Me.txtStartDate)
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(6, 3)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(473, 44)
        Me.GroupBox3.TabIndex = 6
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Interest Rate Period"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(272, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 16)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "End Date"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 16)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Start Date"
        '
        'txtEndDate
        '
        Me.txtEndDate.Location = New System.Drawing.Point(334, 16)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(133, 20)
        Me.txtEndDate.TabIndex = 10
        '
        'txtStartDate
        '
        Me.txtStartDate.Location = New System.Drawing.Point(66, 16)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(133, 20)
        Me.txtStartDate.TabIndex = 9
        '
        'lblRateID
        '
        Me.lblRateID.AutoSize = True
        Me.lblRateID.Location = New System.Drawing.Point(226, 53)
        Me.lblRateID.Name = "lblRateID"
        Me.lblRateID.Size = New System.Drawing.Size(14, 16)
        Me.lblRateID.TabIndex = 5
        Me.lblRateID.Text = "0"
        Me.lblRateID.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(211, 78)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 16)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Enter New Rate"
        '
        'chkRate
        '
        Me.chkRate.AutoSize = True
        Me.chkRate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkRate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkRate.Location = New System.Drawing.Point(6, 53)
        Me.chkRate.Name = "chkRate"
        Me.chkRate.Size = New System.Drawing.Size(87, 20)
        Me.chkRate.TabIndex = 3
        Me.chkRate.Text = "Enable Rate"
        Me.chkRate.UseVisualStyleBackColor = True
        Me.chkRate.Visible = False
        '
        'btnSave
        '
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Location = New System.Drawing.Point(72, 78)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(49, 23)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnCancel.Location = New System.Drawing.Point(10, 78)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(49, 23)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "Ca&ncel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'txtRate
        '
        Me.txtRate.Location = New System.Drawing.Point(307, 78)
        Me.txtRate.Name = "txtRate"
        Me.txtRate.Size = New System.Drawing.Size(170, 20)
        Me.txtRate.TabIndex = 0
        Me.txtRate.Text = "0"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.gridRate)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 106)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(482, 203)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'gridRate
        '
        Me.gridRate.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridRate.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridRate.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridRate.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridRate.DataMember = ""
        Me.gridRate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridRate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridRate.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridRate.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridRate.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridRate.Location = New System.Drawing.Point(3, 16)
        Me.gridRate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridRate.Name = "gridRate"
        Me.gridRate.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridRate.Size = New System.Drawing.Size(476, 184)
        Me.gridRate.TabIndex = 2
        '
        'frmInterestSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(488, 312)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmInterestSetup"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmInterestSetup"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.gridRate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents chkRate As System.Windows.Forms.CheckBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents txtRate As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents gridRate As System.Windows.Forms.DataGrid
    Friend WithEvents lblRateID As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkTillDate As System.Windows.Forms.CheckBox
End Class
