<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAutoException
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
        Me.gridLodgment = New System.Windows.Forms.DataGrid
        Me.txtOutstanding = New System.Windows.Forms.TextBox
        Me.txtProcessed = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnAdd = New System.Windows.Forms.Button
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.lblintLodgmentID = New System.Windows.Forms.Label
        Me.lblLodgmentID = New System.Windows.Forms.Label
        Me.lblAmount = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.lblAddAmount = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        CType(Me.gridLodgment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gridLodgment
        '
        Me.gridLodgment.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridLodgment.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridLodgment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridLodgment.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridLodgment.DataMember = ""
        Me.gridLodgment.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridLodgment.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridLodgment.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridLodgment.LinkColor = System.Drawing.SystemColors.Control
        Me.gridLodgment.Location = New System.Drawing.Point(3, 4)
        Me.gridLodgment.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.gridLodgment.Name = "gridLodgment"
        Me.gridLodgment.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridLodgment.Size = New System.Drawing.Size(321, 223)
        Me.gridLodgment.TabIndex = 3
        '
        'txtOutstanding
        '
        Me.txtOutstanding.Location = New System.Drawing.Point(95, 288)
        Me.txtOutstanding.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtOutstanding.Name = "txtOutstanding"
        Me.txtOutstanding.ReadOnly = True
        Me.txtOutstanding.Size = New System.Drawing.Size(229, 20)
        Me.txtOutstanding.TabIndex = 4
        '
        'txtProcessed
        '
        Me.txtProcessed.Location = New System.Drawing.Point(95, 314)
        Me.txtProcessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtProcessed.Name = "txtProcessed"
        Me.txtProcessed.Size = New System.Drawing.Size(229, 20)
        Me.txtProcessed.TabIndex = 5
        Me.txtProcessed.Text = "0"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(5, 288)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(70, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Outstanding"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(5, 314)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 16)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Processed"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(94, 336)
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(38, 22)
        Me.btnAdd.TabIndex = 9
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(263, 336)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(58, 22)
        Me.btnUpdate.TabIndex = 10
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(180, 337)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(47, 22)
        Me.btnCancel.TabIndex = 11
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'lblintLodgmentID
        '
        Me.lblintLodgmentID.AutoSize = True
        Me.lblintLodgmentID.Location = New System.Drawing.Point(5, 247)
        Me.lblintLodgmentID.Name = "lblintLodgmentID"
        Me.lblintLodgmentID.Size = New System.Drawing.Size(24, 16)
        Me.lblintLodgmentID.TabIndex = 12
        Me.lblintLodgmentID.Text = "Gid"
        Me.lblintLodgmentID.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblLodgmentID
        '
        Me.lblLodgmentID.AutoSize = True
        Me.lblLodgmentID.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLodgmentID.Location = New System.Drawing.Point(92, 263)
        Me.lblLodgmentID.Name = "lblLodgmentID"
        Me.lblLodgmentID.Size = New System.Drawing.Size(25, 16)
        Me.lblLodgmentID.TabIndex = 13
        Me.lblLodgmentID.Text = "Lid"
        Me.lblLodgmentID.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmount.Location = New System.Drawing.Point(103, 247)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(20, 16)
        Me.lblAmount.TabIndex = 14
        Me.lblAmount.Text = "..."
        Me.lblAmount.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(5, 247)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(95, 16)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Total Un-Updated"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(163, 247)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 16)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Amount Added"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblAddAmount
        '
        Me.lblAddAmount.AutoSize = True
        Me.lblAddAmount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddAmount.Location = New System.Drawing.Point(247, 247)
        Me.lblAddAmount.Name = "lblAddAmount"
        Me.lblAddAmount.Size = New System.Drawing.Size(14, 16)
        Me.lblAddAmount.TabIndex = 17
        Me.lblAddAmount.Text = "0"
        Me.lblAddAmount.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(5, 263)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 16)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Selected ID"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'frmAutoException
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(330, 360)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblAddAmount)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblAmount)
        Me.Controls.Add(Me.lblLodgmentID)
        Me.Controls.Add(Me.lblintLodgmentID)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtProcessed)
        Me.Controls.Add(Me.txtOutstanding)
        Me.Controls.Add(Me.gridLodgment)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmAutoException"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "frmAutoException"
        CType(Me.gridLodgment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gridLodgment As System.Windows.Forms.DataGrid
    Friend WithEvents txtOutstanding As System.Windows.Forms.TextBox
    Friend WithEvents txtProcessed As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents lblintLodgmentID As System.Windows.Forms.Label
    Friend WithEvents lblLodgmentID As System.Windows.Forms.Label
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblAddAmount As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
