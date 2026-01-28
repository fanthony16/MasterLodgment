<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataCorrectionApproval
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
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.pnlComponent = New System.Windows.Forms.GroupBox
        Me.lblErrorName = New System.Windows.Forms.Label
        Me.txtEnpower = New System.Windows.Forms.TextBox
        Me.txtPenconData = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.btnNext = New System.Windows.Forms.Button
        Me.lblFullName = New System.Windows.Forms.Label
        Me.lblPIN = New System.Windows.Forms.Label
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlComponent.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataGrid1
        '
        Me.DataGrid1.DataMember = ""
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Location = New System.Drawing.Point(7, 32)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.Size = New System.Drawing.Size(637, 359)
        Me.DataGrid1.TabIndex = 29
        '
        'pnlComponent
        '
        Me.pnlComponent.Controls.Add(Me.lblErrorName)
        Me.pnlComponent.Controls.Add(Me.txtEnpower)
        Me.pnlComponent.Controls.Add(Me.txtPenconData)
        Me.pnlComponent.Controls.Add(Me.Label2)
        Me.pnlComponent.Controls.Add(Me.Label1)
        Me.pnlComponent.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlComponent.Location = New System.Drawing.Point(6, 386)
        Me.pnlComponent.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.pnlComponent.Name = "pnlComponent"
        Me.pnlComponent.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.pnlComponent.Size = New System.Drawing.Size(637, 181)
        Me.pnlComponent.TabIndex = 27
        Me.pnlComponent.TabStop = False
        Me.pnlComponent.Visible = False
        '
        'lblErrorName
        '
        Me.lblErrorName.AutoSize = True
        Me.lblErrorName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblErrorName.ForeColor = System.Drawing.Color.Black
        Me.lblErrorName.Location = New System.Drawing.Point(182, 10)
        Me.lblErrorName.Name = "lblErrorName"
        Me.lblErrorName.Size = New System.Drawing.Size(20, 16)
        Me.lblErrorName.TabIndex = 26
        Me.lblErrorName.Text = "..."
        '
        'txtEnpower
        '
        Me.txtEnpower.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtEnpower.ForeColor = System.Drawing.Color.Red
        Me.txtEnpower.Location = New System.Drawing.Point(344, 36)
        Me.txtEnpower.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEnpower.Multiline = True
        Me.txtEnpower.Name = "txtEnpower"
        Me.txtEnpower.Size = New System.Drawing.Size(287, 133)
        Me.txtEnpower.TabIndex = 25
        '
        'txtPenconData
        '
        Me.txtPenconData.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPenconData.Location = New System.Drawing.Point(6, 36)
        Me.txtPenconData.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPenconData.Multiline = True
        Me.txtPenconData.Name = "txtPenconData"
        Me.txtPenconData.Size = New System.Drawing.Size(287, 133)
        Me.txtPenconData.TabIndex = 24
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(491, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 18)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "Enpower Date Source"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label1.Location = New System.Drawing.Point(6, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 18)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Pencom Data Source"
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.update1
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUpdate.Location = New System.Drawing.Point(606, 571)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(34, 33)
        Me.btnUpdate.TabIndex = 19
        Me.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnNext
        '
        Me.btnNext.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNext.Image = Global.MasterLodgment.My.Resources.Resources.icon_next
        Me.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnNext.Location = New System.Drawing.Point(7, 4)
        Me.btnNext.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(51, 23)
        Me.btnNext.TabIndex = 28
        Me.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnNext.UseVisualStyleBackColor = False
        '
        'lblFullName
        '
        Me.lblFullName.AutoSize = True
        Me.lblFullName.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblFullName.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullName.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblFullName.Location = New System.Drawing.Point(21, 34)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(20, 18)
        Me.lblFullName.TabIndex = 30
        Me.lblFullName.Text = "..."
        '
        'lblPIN
        '
        Me.lblPIN.AutoSize = True
        Me.lblPIN.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblPIN.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPIN.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblPIN.Location = New System.Drawing.Point(345, 34)
        Me.lblPIN.Name = "lblPIN"
        Me.lblPIN.Size = New System.Drawing.Size(20, 18)
        Me.lblPIN.TabIndex = 31
        Me.lblPIN.Text = "..."
        '
        'frmDataCorrectionApproval
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(646, 610)
        Me.Controls.Add(Me.lblPIN)
        Me.Controls.Add(Me.lblFullName)
        Me.Controls.Add(Me.DataGrid1)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.pnlComponent)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDataCorrectionApproval"
        Me.Text = "frmDataCorrectionApproval"
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlComponent.ResumeLayout(False)
        Me.pnlComponent.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents btnNext As System.Windows.Forms.Button
    Friend WithEvents pnlComponent As System.Windows.Forms.GroupBox
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents txtEnpower As System.Windows.Forms.TextBox
    Friend WithEvents txtPenconData As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblFullName As System.Windows.Forms.Label
    Friend WithEvents lblPIN As System.Windows.Forms.Label
    Friend WithEvents lblErrorName As System.Windows.Forms.Label
End Class
