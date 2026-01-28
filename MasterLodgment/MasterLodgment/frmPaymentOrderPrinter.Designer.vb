<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPaymentOrderPrinter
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
        Me.Button1 = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtfileName = New System.Windows.Forms.TextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.btn2Printer = New System.Windows.Forms.Button
        Me.btn2File = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(535, 286)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(88, 28)
        Me.Button1.TabIndex = 37
        Me.Button1.Text = "&Load CSV"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btn2File)
        Me.GroupBox1.Controls.Add(Me.btn2Printer)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtStartDate)
        Me.GroupBox1.Controls.Add(Me.txtfileName)
        Me.GroupBox1.Controls.Add(Me.btnSearch)
        Me.GroupBox1.Location = New System.Drawing.Point(3, -3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(637, 83)
        Me.GroupBox1.TabIndex = 38
        Me.GroupBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(94, 16)
        Me.Label1.TabIndex = 40
        Me.Label1.Text = "Select Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(112, 19)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(110, 20)
        Me.txtStartDate.TabIndex = 39
        '
        'txtfileName
        '
        Me.txtfileName.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfileName.Location = New System.Drawing.Point(228, 19)
        Me.txtfileName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtfileName.Name = "txtfileName"
        Me.txtfileName.Size = New System.Drawing.Size(330, 21)
        Me.txtfileName.TabIndex = 38
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(564, 19)
        Me.btnSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(65, 23)
        Me.btnSearch.TabIndex = 37
        Me.btnSearch.Text = "&Load CSV"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'btn2Printer
        '
        Me.btn2Printer.Location = New System.Drawing.Point(9, 48)
        Me.btn2Printer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btn2Printer.Name = "btn2Printer"
        Me.btn2Printer.Size = New System.Drawing.Size(92, 23)
        Me.btn2Printer.TabIndex = 41
        Me.btn2Printer.Text = "&Send to Printer"
        Me.btn2Printer.UseVisualStyleBackColor = True
        '
        'btn2File
        '
        Me.btn2File.Location = New System.Drawing.Point(545, 48)
        Me.btn2File.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btn2File.Name = "btn2File"
        Me.btn2File.Size = New System.Drawing.Size(84, 23)
        Me.btn2File.TabIndex = 42
        Me.btn2File.Text = "&Print to File"
        Me.btn2File.UseVisualStyleBackColor = True
        '
        'frmPaymentOrderPrinter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(772, 327)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmPaymentOrderPrinter"
        Me.Text = "frmPaymentOrderPrinter"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtfileName As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents btn2File As System.Windows.Forms.Button
    Friend WithEvents btn2Printer As System.Windows.Forms.Button
End Class
