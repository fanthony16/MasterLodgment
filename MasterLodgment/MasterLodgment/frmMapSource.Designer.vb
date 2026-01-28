<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMapSource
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMapSource))
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.lblAmount = New System.Windows.Forms.Label
Me.lblID = New System.Windows.Forms.Label
Me.btnMap = New System.Windows.Forms.Button
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.gridSourceLodgments = New System.Windows.Forms.DataGridView
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.btnSaved = New System.Windows.Forms.Button
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.cbFund = New System.Windows.Forms.ComboBox
Me.Label3 = New System.Windows.Forms.Label
Me.Label2 = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.Label4 = New System.Windows.Forms.Label
Me.Label5 = New System.Windows.Forms.Label
Me.GroupBox1.SuspendLayout()
Me.GroupBox4.SuspendLayout()
Me.GroupBox3.SuspendLayout()
CType(Me.gridSourceLodgments, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox2.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.GroupBox4)
Me.GroupBox1.Controls.Add(Me.GroupBox3)
Me.GroupBox1.Controls.Add(Me.GroupBox2)
Me.GroupBox1.Location = New System.Drawing.Point(5, -4)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(434, 387)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.Label5)
Me.GroupBox4.Controls.Add(Me.Label4)
Me.GroupBox4.Controls.Add(Me.lblAmount)
Me.GroupBox4.Controls.Add(Me.lblID)
Me.GroupBox4.Controls.Add(Me.btnMap)
Me.GroupBox4.Location = New System.Drawing.Point(6, 336)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(421, 46)
Me.GroupBox4.TabIndex = 2
Me.GroupBox4.TabStop = False
'
'lblAmount
'
Me.lblAmount.AutoSize = True
Me.lblAmount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblAmount.Location = New System.Drawing.Point(212, 17)
Me.lblAmount.Name = "lblAmount"
Me.lblAmount.Size = New System.Drawing.Size(12, 16)
Me.lblAmount.TabIndex = 2
Me.lblAmount.Text = "."
'
'lblID
'
Me.lblID.AutoSize = True
Me.lblID.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblID.Location = New System.Drawing.Point(80, 17)
Me.lblID.Name = "lblID"
Me.lblID.Size = New System.Drawing.Size(12, 16)
Me.lblID.TabIndex = 1
Me.lblID.Text = "."
'
'btnMap
'
Me.btnMap.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnMap.Location = New System.Drawing.Point(309, 13)
Me.btnMap.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnMap.Name = "btnMap"
Me.btnMap.Size = New System.Drawing.Size(106, 28)
Me.btnMap.TabIndex = 0
Me.btnMap.Text = "Map"
Me.btnMap.UseVisualStyleBackColor = True
'
'GroupBox3
'
Me.GroupBox3.Controls.Add(Me.gridSourceLodgments)
Me.GroupBox3.Location = New System.Drawing.Point(7, 110)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(421, 228)
Me.GroupBox3.TabIndex = 1
Me.GroupBox3.TabStop = False
'
'gridSourceLodgments
'
Me.gridSourceLodgments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridSourceLodgments.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridSourceLodgments.Location = New System.Drawing.Point(3, 17)
Me.gridSourceLodgments.Name = "gridSourceLodgments"
Me.gridSourceLodgments.Size = New System.Drawing.Size(415, 207)
Me.gridSourceLodgments.TabIndex = 1
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.txtStartDate)
Me.GroupBox2.Controls.Add(Me.btnSaved)
Me.GroupBox2.Controls.Add(Me.txtEndDate)
Me.GroupBox2.Controls.Add(Me.cbFund)
Me.GroupBox2.Controls.Add(Me.Label3)
Me.GroupBox2.Controls.Add(Me.Label2)
Me.GroupBox2.Controls.Add(Me.Label1)
Me.GroupBox2.Location = New System.Drawing.Point(7, 10)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(421, 100)
Me.GroupBox2.TabIndex = 0
Me.GroupBox2.TabStop = False
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(74, 62)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(90, 20)
Me.txtStartDate.TabIndex = 199
'
'btnSaved
'
Me.btnSaved.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnSaved.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSaved.Location = New System.Drawing.Point(388, 62)
Me.btnSaved.Name = "btnSaved"
Me.btnSaved.Size = New System.Drawing.Size(24, 20)
Me.btnSaved.TabIndex = 198
Me.btnSaved.Text = "---"
Me.btnSaved.UseVisualStyleBackColor = True
'
'txtEndDate
'
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(294, 62)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(96, 20)
Me.txtEndDate.TabIndex = 197
'
'cbFund
'
Me.cbFund.FormattingEnabled = True
Me.cbFund.Location = New System.Drawing.Point(74, 23)
Me.cbFund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cbFund.Name = "cbFund"
Me.cbFund.Size = New System.Drawing.Size(341, 24)
Me.cbFund.TabIndex = 6
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(235, 66)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(53, 16)
Me.Label3.TabIndex = 4
Me.Label3.Text = "End Date"
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(7, 66)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(61, 16)
Me.Label2.TabIndex = 2
Me.Label2.Text = "Start Date"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(7, 23)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(65, 16)
Me.Label1.TabIndex = 1
Me.Label1.Text = "Select Fund"
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label4.Location = New System.Drawing.Point(1, 17)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(81, 16)
Me.Label4.TabIndex = 3
Me.Label4.Text = "Lodgment ID :"
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label5.Location = New System.Drawing.Point(155, 17)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(57, 16)
Me.Label5.TabIndex = 4
Me.Label5.Text = "Amount :"
'
'frmMapSource
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(444, 338)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmMapSource"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "MapSource"
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox4.ResumeLayout(False)
Me.GroupBox4.PerformLayout()
Me.GroupBox3.ResumeLayout(False)
CType(Me.gridSourceLodgments, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox2.PerformLayout()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cbFund As System.Windows.Forms.ComboBox
    Friend WithEvents btnMap As System.Windows.Forms.Button
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSaved As System.Windows.Forms.Button
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents gridSourceLodgments As System.Windows.Forms.DataGridView
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents lblID As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
End Class
