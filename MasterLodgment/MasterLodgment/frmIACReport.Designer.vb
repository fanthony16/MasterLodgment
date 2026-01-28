<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIACReport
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
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.Label65 = New System.Windows.Forms.Label
Me.Label64 = New System.Windows.Forms.Label
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.btnSaved = New System.Windows.Forms.Button
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.gridEmployee = New System.Windows.Forms.DataGridView
Me.GroupBox1.SuspendLayout()
Me.GroupBox2.SuspendLayout()
CType(Me.gridEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.btnSaved)
Me.GroupBox1.Controls.Add(Me.Label65)
Me.GroupBox1.Controls.Add(Me.Label64)
Me.GroupBox1.Controls.Add(Me.txtEndDate)
Me.GroupBox1.Controls.Add(Me.txtStartDate)
Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Size = New System.Drawing.Size(564, 56)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
Me.GroupBox1.Text = "GroupBox1"
'
'Label65
'
Me.Label65.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label65.AutoSize = True
Me.Label65.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label65.Location = New System.Drawing.Point(392, 19)
Me.Label65.Name = "Label65"
Me.Label65.Size = New System.Drawing.Size(55, 16)
Me.Label65.TabIndex = 200
Me.Label65.Text = "End Date"
'
'Label64
'
Me.Label64.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label64.AutoSize = True
Me.Label64.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label64.Location = New System.Drawing.Point(190, 21)
Me.Label64.Name = "Label64"
Me.Label64.Size = New System.Drawing.Size(60, 16)
Me.Label64.TabIndex = 199
Me.Label64.Text = "Start Date"
'
'txtEndDate
'
Me.txtEndDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(449, 18)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(80, 20)
Me.txtEndDate.TabIndex = 198
'
'txtStartDate
'
Me.txtStartDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(251, 18)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(80, 20)
Me.txtStartDate.TabIndex = 197
'
'btnSaved
'
Me.btnSaved.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnSaved.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnSaved.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSaved.Location = New System.Drawing.Point(527, 18)
Me.btnSaved.Name = "btnSaved"
Me.btnSaved.Size = New System.Drawing.Size(24, 20)
Me.btnSaved.TabIndex = 201
Me.btnSaved.Text = "---"
Me.btnSaved.UseVisualStyleBackColor = True
'
'Splitter1
'
Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter1.Location = New System.Drawing.Point(0, 56)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(564, 3)
Me.Splitter1.TabIndex = 1
Me.Splitter1.TabStop = False
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.gridEmployee)
Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox2.Location = New System.Drawing.Point(0, 59)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Size = New System.Drawing.Size(564, 255)
Me.GroupBox2.TabIndex = 2
Me.GroupBox2.TabStop = False
Me.GroupBox2.Text = "GroupBox2"
'
'gridEmployee
'
Me.gridEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridEmployee.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridEmployee.Location = New System.Drawing.Point(3, 16)
Me.gridEmployee.Name = "gridEmployee"
Me.gridEmployee.Size = New System.Drawing.Size(558, 236)
Me.gridEmployee.TabIndex = 2
'
'frmIACReport
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(564, 314)
Me.Controls.Add(Me.GroupBox2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.GroupBox1)
Me.Name = "frmIACReport"
Me.Text = "frmIACReport"
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
CType(Me.gridEmployee, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnSaved As System.Windows.Forms.Button
    Friend WithEvents Label65 As System.Windows.Forms.Label
    Friend WithEvents Label64 As System.Windows.Forms.Label
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents gridEmployee As System.Windows.Forms.DataGridView
End Class
