<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUploadOthers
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
Me.Label5 = New System.Windows.Forms.Label
Me.txtfilename = New System.Windows.Forms.TextBox
Me.Label4 = New System.Windows.Forms.Label
Me.txtdateto = New System.Windows.Forms.DateTimePicker
Me.Label3 = New System.Windows.Forms.Label
Me.txttotal = New System.Windows.Forms.TextBox
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.DataGrid1 = New System.Windows.Forms.DataGrid
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.rdOthers = New System.Windows.Forms.RadioButton
Me.rdAllocation = New System.Windows.Forms.RadioButton
Me.lblFileRName = New System.Windows.Forms.Label
Me.lblFilePath = New System.Windows.Forms.Label
Me.Label2 = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.txtdatefrom = New System.Windows.Forms.DateTimePicker
Me.btnUpdate = New System.Windows.Forms.Button
Me.btnbrowse = New System.Windows.Forms.Button
Me.GroupBox1.SuspendLayout()
Me.GroupBox4.SuspendLayout()
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox2.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.Label5)
Me.GroupBox1.Controls.Add(Me.txtfilename)
Me.GroupBox1.Controls.Add(Me.Label4)
Me.GroupBox1.Controls.Add(Me.txtdateto)
Me.GroupBox1.Controls.Add(Me.Label3)
Me.GroupBox1.Controls.Add(Me.txttotal)
Me.GroupBox1.Controls.Add(Me.btnUpdate)
Me.GroupBox1.Controls.Add(Me.GroupBox4)
Me.GroupBox1.Controls.Add(Me.GroupBox2)
Me.GroupBox1.Controls.Add(Me.lblFileRName)
Me.GroupBox1.Controls.Add(Me.lblFilePath)
Me.GroupBox1.Controls.Add(Me.btnbrowse)
Me.GroupBox1.Controls.Add(Me.Label2)
Me.GroupBox1.Controls.Add(Me.Label1)
Me.GroupBox1.Controls.Add(Me.txtdatefrom)
Me.GroupBox1.Location = New System.Drawing.Point(2, -6)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(514, 386)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'Label5
'
Me.Label5.AutoSize = True
Me.Label5.BackColor = System.Drawing.SystemColors.Control
Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label5.Location = New System.Drawing.Point(7, 10)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(485, 16)
Me.Label5.TabIndex = 59
Me.Label5.Text = "Narration, Amount,ValueDate(MM/DD/YYYY),TransDate(MM/DD/YYYY),Processed,Outstandi" & _
    "ng"
'
'txtfilename
'
Me.txtfilename.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtfilename.Location = New System.Drawing.Point(6, 28)
Me.txtfilename.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtfilename.Name = "txtfilename"
Me.txtfilename.Size = New System.Drawing.Size(464, 20)
Me.txtfilename.TabIndex = 8
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label4.Location = New System.Drawing.Point(6, 28)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(19, 16)
Me.Label4.TabIndex = 58
Me.Label4.Text = "To"
Me.Label4.Visible = False
'
'txtdateto
'
Me.txtdateto.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtdateto.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtdateto.Location = New System.Drawing.Point(34, 28)
Me.txtdateto.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdateto.Name = "txtdateto"
Me.txtdateto.Size = New System.Drawing.Size(84, 20)
Me.txtdateto.TabIndex = 57
Me.txtdateto.Visible = False
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label3.Location = New System.Drawing.Point(7, 357)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(88, 16)
Me.Label3.TabIndex = 56
Me.Label3.Text = "Total Uploaded"
'
'txttotal
'
Me.txttotal.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txttotal.Location = New System.Drawing.Point(238, 357)
Me.txttotal.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txttotal.Name = "txttotal"
Me.txttotal.Size = New System.Drawing.Size(237, 20)
Me.txttotal.TabIndex = 55
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.DataGrid1)
Me.GroupBox4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox4.Location = New System.Drawing.Point(6, 85)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(505, 270)
Me.GroupBox4.TabIndex = 54
Me.GroupBox4.TabStop = False
'
'DataGrid1
'
Me.DataGrid1.DataMember = ""
Me.DataGrid1.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.DataGrid1.Location = New System.Drawing.Point(6, 12)
Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.DataGrid1.Name = "DataGrid1"
Me.DataGrid1.Size = New System.Drawing.Size(494, 252)
Me.DataGrid1.TabIndex = 1
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.rdOthers)
Me.GroupBox2.Controls.Add(Me.rdAllocation)
Me.GroupBox2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox2.Location = New System.Drawing.Point(7, 49)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(504, 36)
Me.GroupBox2.TabIndex = 7
Me.GroupBox2.TabStop = False
'
'rdOthers
'
Me.rdOthers.AutoSize = True
Me.rdOthers.Checked = True
Me.rdOthers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdOthers.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdOthers.Location = New System.Drawing.Point(436, 11)
Me.rdOthers.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdOthers.Name = "rdOthers"
Me.rdOthers.Size = New System.Drawing.Size(61, 17)
Me.rdOthers.TabIndex = 11
Me.rdOthers.TabStop = True
Me.rdOthers.Text = "Others"
Me.rdOthers.UseVisualStyleBackColor = True
'
'rdAllocation
'
Me.rdAllocation.AutoSize = True
Me.rdAllocation.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.rdAllocation.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdAllocation.Location = New System.Drawing.Point(6, 11)
Me.rdAllocation.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdAllocation.Name = "rdAllocation"
Me.rdAllocation.Size = New System.Drawing.Size(78, 17)
Me.rdAllocation.TabIndex = 2
Me.rdAllocation.Text = "Allocation"
Me.rdAllocation.UseVisualStyleBackColor = True
'
'lblFileRName
'
Me.lblFileRName.AutoSize = True
Me.lblFileRName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblFileRName.Location = New System.Drawing.Point(136, 73)
Me.lblFileRName.Name = "lblFileRName"
Me.lblFileRName.Size = New System.Drawing.Size(40, 16)
Me.lblFileRName.TabIndex = 13
Me.lblFileRName.Text = "Label3"
'
'lblFilePath
'
Me.lblFilePath.AutoSize = True
Me.lblFilePath.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblFilePath.Location = New System.Drawing.Point(186, 79)
Me.lblFilePath.Name = "lblFilePath"
Me.lblFilePath.Size = New System.Drawing.Size(40, 16)
Me.lblFilePath.TabIndex = 12
Me.lblFilePath.Text = "Label3"
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label2.Location = New System.Drawing.Point(11, 30)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(55, 16)
Me.Label2.TabIndex = 10
Me.Label2.Text = "File Name"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Label1.Location = New System.Drawing.Point(6, 28)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(33, 16)
Me.Label1.TabIndex = 9
Me.Label1.Text = "From"
Me.Label1.Visible = False
'
'txtdatefrom
'
Me.txtdatefrom.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtdatefrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtdatefrom.Location = New System.Drawing.Point(45, 28)
Me.txtdatefrom.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtdatefrom.Name = "txtdatefrom"
Me.txtdatefrom.Size = New System.Drawing.Size(84, 20)
Me.txtdatefrom.TabIndex = 6
Me.txtdatefrom.Visible = False
'
'btnUpdate
'
Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnUpdate.Location = New System.Drawing.Point(478, 357)
Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(30, 24)
Me.btnUpdate.TabIndex = 7
Me.btnUpdate.UseVisualStyleBackColor = True
'
'btnbrowse
'
Me.btnbrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnbrowse.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnbrowse.Image = Global.MasterLodgment.My.Resources.Resources.UploadIcon
Me.btnbrowse.Location = New System.Drawing.Point(473, 26)
Me.btnbrowse.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnbrowse.Name = "btnbrowse"
Me.btnbrowse.Size = New System.Drawing.Size(33, 24)
Me.btnbrowse.TabIndex = 11
Me.btnbrowse.UseVisualStyleBackColor = True
'
'frmUploadOthers
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(517, 384)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmUploadOthers"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
Me.Text = "Other Lodgments Imports"
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.GroupBox4.ResumeLayout(False)
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox2.PerformLayout()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents txtdatefrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtfilename As System.Windows.Forms.TextBox
    Friend WithEvents btnbrowse As System.Windows.Forms.Button
    Friend WithEvents lblFileRName As System.Windows.Forms.Label
    Friend WithEvents lblFilePath As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txttotal As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtdateto As System.Windows.Forms.DateTimePicker
    Friend WithEvents rdAllocation As System.Windows.Forms.RadioButton
    Friend WithEvents rdOthers As System.Windows.Forms.RadioButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
