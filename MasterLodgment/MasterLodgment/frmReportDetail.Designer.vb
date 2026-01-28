<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportDetail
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
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnRemove = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtItemForm = New System.Windows.Forms.TextBox
        Me.btnTo = New System.Windows.Forms.Button
        Me.btnFrom = New System.Windows.Forms.Button
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtTo = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtFrom = New System.Windows.Forms.TextBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.rdAccountRange = New System.Windows.Forms.RadioButton
        Me.rdReportItem = New System.Windows.Forms.RadioButton
        Me.lstFormularNumbers = New System.Windows.Forms.ListBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtItemCode = New System.Windows.Forms.TextBox
        Me.txtItemDesc = New System.Windows.Forms.TextBox
        Me.txtMasterID = New System.Windows.Forms.TextBox
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.btnRemove)
        Me.GroupBox1.Controls.Add(Me.btnAdd)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtItemForm)
        Me.GroupBox1.Controls.Add(Me.btnTo)
        Me.GroupBox1.Controls.Add(Me.btnFrom)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtTo)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtFrom)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.lstFormularNumbers)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtItemCode)
        Me.GroupBox1.Controls.Add(Me.txtItemDesc)
        Me.GroupBox1.Controls.Add(Me.txtMasterID)
        Me.GroupBox1.Location = New System.Drawing.Point(4, -1)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(329, 400)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(266, 370)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(54, 23)
        Me.btnSave.TabIndex = 19
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnRemove
        '
        Me.btnRemove.Location = New System.Drawing.Point(8, 370)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(54, 23)
        Me.btnRemove.TabIndex = 18
        Me.btnRemove.Text = "&Remove"
        Me.btnRemove.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(281, 251)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(38, 23)
        Me.btnAdd.TabIndex = 17
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(14, 167)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(115, 16)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "Report Item Formular"
        '
        'txtItemForm
        '
        Me.txtItemForm.Location = New System.Drawing.Point(141, 164)
        Me.txtItemForm.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtItemForm.Name = "txtItemForm"
        Me.txtItemForm.Size = New System.Drawing.Size(179, 20)
        Me.txtItemForm.TabIndex = 15
        '
        'btnTo
        '
        Me.btnTo.Location = New System.Drawing.Point(287, 222)
        Me.btnTo.Name = "btnTo"
        Me.btnTo.Size = New System.Drawing.Size(32, 23)
        Me.btnTo.TabIndex = 14
        Me.btnTo.Text = "..."
        Me.btnTo.UseVisualStyleBackColor = True
        '
        'btnFrom
        '
        Me.btnFrom.Location = New System.Drawing.Point(287, 193)
        Me.btnFrom.Name = "btnFrom"
        Me.btnFrom.Size = New System.Drawing.Size(32, 23)
        Me.btnFrom.TabIndex = 13
        Me.btnFrom.Text = "..."
        Me.btnFrom.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 224)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(70, 16)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "End Account"
        '
        'txtTo
        '
        Me.txtTo.Location = New System.Drawing.Point(86, 224)
        Me.txtTo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTo.Name = "txtTo"
        Me.txtTo.Size = New System.Drawing.Size(195, 20)
        Me.txtTo.TabIndex = 11
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 196)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 16)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Begin Account"
        '
        'txtFrom
        '
        Me.txtFrom.Location = New System.Drawing.Point(86, 196)
        Me.txtFrom.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtFrom.Name = "txtFrom"
        Me.txtFrom.Size = New System.Drawing.Size(195, 20)
        Me.txtFrom.TabIndex = 9
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.rdAccountRange)
        Me.GroupBox3.Controls.Add(Me.rdReportItem)
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(8, 106)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(312, 51)
        Me.GroupBox3.TabIndex = 8
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Item Formular Source"
        '
        'rdAccountRange
        '
        Me.rdAccountRange.AutoSize = True
        Me.rdAccountRange.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdAccountRange.Location = New System.Drawing.Point(6, 19)
        Me.rdAccountRange.Name = "rdAccountRange"
        Me.rdAccountRange.Size = New System.Drawing.Size(100, 20)
        Me.rdAccountRange.TabIndex = 3
        Me.rdAccountRange.TabStop = True
        Me.rdAccountRange.Text = "Account Range"
        Me.rdAccountRange.UseVisualStyleBackColor = True
        '
        'rdReportItem
        '
        Me.rdReportItem.AutoSize = True
        Me.rdReportItem.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdReportItem.Location = New System.Drawing.Point(215, 19)
        Me.rdReportItem.Name = "rdReportItem"
        Me.rdReportItem.Size = New System.Drawing.Size(91, 20)
        Me.rdReportItem.TabIndex = 2
        Me.rdReportItem.TabStop = True
        Me.rdReportItem.Text = "Report Items"
        Me.rdReportItem.UseVisualStyleBackColor = True
        '
        'lstFormularNumbers
        '
        Me.lstFormularNumbers.FormattingEnabled = True
        Me.lstFormularNumbers.ItemHeight = 16
        Me.lstFormularNumbers.Location = New System.Drawing.Point(8, 280)
        Me.lstFormularNumbers.Name = "lstFormularNumbers"
        Me.lstFormularNumbers.Size = New System.Drawing.Size(312, 84)
        Me.lstFormularNumbers.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 77)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Item Description"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Item Code"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(94, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Report Master ID"
        '
        'txtItemCode
        '
        Me.txtItemCode.Location = New System.Drawing.Point(108, 49)
        Me.txtItemCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtItemCode.Name = "txtItemCode"
        Me.txtItemCode.Size = New System.Drawing.Size(212, 20)
        Me.txtItemCode.TabIndex = 2
        '
        'txtItemDesc
        '
        Me.txtItemDesc.Location = New System.Drawing.Point(108, 77)
        Me.txtItemDesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtItemDesc.Name = "txtItemDesc"
        Me.txtItemDesc.Size = New System.Drawing.Size(212, 20)
        Me.txtItemDesc.TabIndex = 1
        '
        'txtMasterID
        '
        Me.txtMasterID.Location = New System.Drawing.Point(108, 21)
        Me.txtMasterID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtMasterID.Name = "txtMasterID"
        Me.txtMasterID.Size = New System.Drawing.Size(212, 20)
        Me.txtMasterID.TabIndex = 0
        '
        'frmReportDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(337, 405)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmReportDetail"
        Me.Text = "frmReportDetail"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtItemCode As System.Windows.Forms.TextBox
    Friend WithEvents txtItemDesc As System.Windows.Forms.TextBox
    Friend WithEvents txtMasterID As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents lstFormularNumbers As System.Windows.Forms.ListBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtFrom As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtItemForm As System.Windows.Forms.TextBox
    Friend WithEvents btnTo As System.Windows.Forms.Button
    Friend WithEvents btnFrom As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtTo As System.Windows.Forms.TextBox
    Friend WithEvents btnRemove As System.Windows.Forms.Button
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents rdReportItem As System.Windows.Forms.RadioButton
    Friend WithEvents rdAccountRange As System.Windows.Forms.RadioButton
    Friend WithEvents btnSave As System.Windows.Forms.Button
End Class
