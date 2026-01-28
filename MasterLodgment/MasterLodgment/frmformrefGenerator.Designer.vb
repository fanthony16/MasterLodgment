<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmformrefGenerator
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmformrefGenerator))
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.gridHistory = New System.Windows.Forms.DataGrid
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.btnAddPrinter = New System.Windows.Forms.Button
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtLastNo = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtfirstNo = New System.Windows.Forms.TextBox
        Me.btnGenerate = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtQuantity = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.cbPrinters = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.ListBox1 = New System.Windows.Forms.ListBox
        Me.lnkSave = New System.Windows.Forms.LinkLabel
        Me.lblStatus = New System.Windows.Forms.Label
        Me.GroupBox4.SuspendLayout()
        CType(Me.gridHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.gridHistory)
        Me.GroupBox4.Location = New System.Drawing.Point(236, 78)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox4.Size = New System.Drawing.Size(401, 311)
        Me.GroupBox4.TabIndex = 53
        Me.GroupBox4.TabStop = False
        '
        'gridHistory
        '
        Me.gridHistory.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridHistory.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridHistory.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridHistory.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridHistory.DataMember = ""
        Me.gridHistory.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridHistory.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridHistory.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridHistory.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridHistory.Location = New System.Drawing.Point(6, 10)
        Me.gridHistory.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.gridHistory.Name = "gridHistory"
        Me.gridHistory.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridHistory.Size = New System.Drawing.Size(386, 296)
        Me.gridHistory.TabIndex = 2
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.btnAddPrinter)
        Me.GroupBox5.Controls.Add(Me.Label7)
        Me.GroupBox5.Controls.Add(Me.txtLastNo)
        Me.GroupBox5.Controls.Add(Me.Label6)
        Me.GroupBox5.Controls.Add(Me.txtfirstNo)
        Me.GroupBox5.Controls.Add(Me.btnGenerate)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.txtQuantity)
        Me.GroupBox5.Controls.Add(Me.Label3)
        Me.GroupBox5.Controls.Add(Me.cbPrinters)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Location = New System.Drawing.Point(5, -5)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox5.Size = New System.Drawing.Size(632, 83)
        Me.GroupBox5.TabIndex = 52
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Value Date"
        '
        'btnAddPrinter
        '
        Me.btnAddPrinter.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnAddPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddPrinter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddPrinter.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddPrinter.Image = Global.MasterLodgment.My.Resources.Resources.inicon
        Me.btnAddPrinter.Location = New System.Drawing.Point(589, 17)
        Me.btnAddPrinter.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnAddPrinter.Name = "btnAddPrinter"
        Me.btnAddPrinter.Size = New System.Drawing.Size(37, 24)
        Me.btnAddPrinter.TabIndex = 25
        Me.btnAddPrinter.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAddPrinter.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(372, 52)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(74, 16)
        Me.Label7.TabIndex = 24
        Me.Label7.Text = "Last Form No"
        '
        'txtLastNo
        '
        Me.txtLastNo.Location = New System.Drawing.Point(462, 49)
        Me.txtLastNo.Name = "txtLastNo"
        Me.txtLastNo.Size = New System.Drawing.Size(121, 20)
        Me.txtLastNo.TabIndex = 23
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(163, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(76, 16)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "First Form No" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'txtfirstNo
        '
        Me.txtfirstNo.Location = New System.Drawing.Point(245, 49)
        Me.txtfirstNo.Name = "txtfirstNo"
        Me.txtfirstNo.Size = New System.Drawing.Size(121, 20)
        Me.txtfirstNo.TabIndex = 21
        '
        'btnGenerate
        '
        Me.btnGenerate.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenerate.Image = Global.MasterLodgment.My.Resources.Resources.update
        Me.btnGenerate.Location = New System.Drawing.Point(589, 44)
        Me.btnGenerate.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(37, 29)
        Me.btnGenerate.TabIndex = 19
        Me.btnGenerate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnGenerate.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 50)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 16)
        Me.Label2.TabIndex = 18
        Me.Label2.Text = "Forms Quantity"
        '
        'txtQuantity
        '
        Me.txtQuantity.Location = New System.Drawing.Point(99, 50)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(58, 20)
        Me.txtQuantity.TabIndex = 17
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(163, 21)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(114, 16)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Select Printer's Name"
        '
        'cbPrinters
        '
        Me.cbPrinters.FormattingEnabled = True
        Me.cbPrinters.Location = New System.Drawing.Point(288, 18)
        Me.cbPrinters.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.cbPrinters.Name = "cbPrinters"
        Me.cbPrinters.Size = New System.Drawing.Size(295, 24)
        Me.cbPrinters.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(5, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(68, 21)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(89, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ListBox1)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 78)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(227, 311)
        Me.GroupBox1.TabIndex = 54
        Me.GroupBox1.TabStop = False
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 16
        Me.ListBox1.Location = New System.Drawing.Point(6, 14)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(216, 292)
        Me.ListBox1.TabIndex = 0
        '
        'lnkSave
        '
        Me.lnkSave.AutoSize = True
        Me.lnkSave.Location = New System.Drawing.Point(162, 394)
        Me.lnkSave.Name = "lnkSave"
        Me.lnkSave.Size = New System.Drawing.Size(65, 16)
        Me.lnkSave.TabIndex = 55
        Me.lnkSave.TabStop = True
        Me.lnkSave.Text = "Save to File"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatus.Location = New System.Drawing.Point(10, 394)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(114, 16)
        Me.lblStatus.TabIndex = 56
        Me.lblStatus.Text = "Select Printer's Name"
        '
        'frmformrefGenerator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(642, 412)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lnkSave)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox5)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmformrefGenerator"
        Me.Text = "Enrollment's Form Ref Generator"
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.gridHistory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents gridHistory As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbPrinters As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtQuantity As System.Windows.Forms.TextBox
    Friend WithEvents btnGenerate As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents lnkSave As System.Windows.Forms.LinkLabel
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtLastNo As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtfirstNo As System.Windows.Forms.TextBox
    Friend WithEvents btnAddPrinter As System.Windows.Forms.Button
End Class
