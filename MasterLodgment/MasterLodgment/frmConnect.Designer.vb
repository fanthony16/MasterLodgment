<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConnect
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConnect))
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.rdUBN = New System.Windows.Forms.RadioButton
Me.rdTransitional = New System.Windows.Forms.RadioButton
Me.rdGuiness = New System.Windows.Forms.RadioButton
Me.rdWAPC = New System.Windows.Forms.RadioButton
Me.rdRetiree = New System.Windows.Forms.RadioButton
Me.rdRSA = New System.Windows.Forms.RadioButton
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.btnExit = New System.Windows.Forms.Button
Me.btnConnect = New System.Windows.Forms.Button
Me.GroupBox1.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.rdUBN)
Me.GroupBox1.Controls.Add(Me.rdTransitional)
Me.GroupBox1.Controls.Add(Me.rdGuiness)
Me.GroupBox1.Controls.Add(Me.rdWAPC)
Me.GroupBox1.Controls.Add(Me.rdRetiree)
Me.GroupBox1.Controls.Add(Me.rdRSA)
Me.GroupBox1.Location = New System.Drawing.Point(4, -2)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(256, 168)
Me.GroupBox1.TabIndex = 2
Me.GroupBox1.TabStop = False
'
'rdUBN
'
Me.rdUBN.AutoSize = True
Me.rdUBN.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdUBN.Location = New System.Drawing.Point(6, 116)
Me.rdUBN.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdUBN.Name = "rdUBN"
Me.rdUBN.Size = New System.Drawing.Size(160, 20)
Me.rdUBN.TabIndex = 7
Me.rdUBN.TabStop = True
Me.rdUBN.Text = "Union Bank Retiree Fund"
Me.rdUBN.UseVisualStyleBackColor = True
'
'rdTransitional
'
Me.rdTransitional.AutoSize = True
Me.rdTransitional.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdTransitional.Location = New System.Drawing.Point(6, 142)
Me.rdTransitional.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdTransitional.Name = "rdTransitional"
Me.rdTransitional.Size = New System.Drawing.Size(119, 20)
Me.rdTransitional.TabIndex = 6
Me.rdTransitional.TabStop = True
Me.rdTransitional.Text = "Transitional Fund"
Me.rdTransitional.UseVisualStyleBackColor = True
'
'rdGuiness
'
Me.rdGuiness.AutoSize = True
Me.rdGuiness.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdGuiness.Location = New System.Drawing.Point(6, 89)
Me.rdGuiness.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdGuiness.Name = "rdGuiness"
Me.rdGuiness.Size = New System.Drawing.Size(150, 20)
Me.rdGuiness.TabIndex = 5
Me.rdGuiness.TabStop = True
Me.rdGuiness.Text = "Guniness Gratuity Fund"
Me.rdGuiness.UseVisualStyleBackColor = True
'
'rdWAPC
'
Me.rdWAPC.AutoSize = True
Me.rdWAPC.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdWAPC.Location = New System.Drawing.Point(6, 62)
Me.rdWAPC.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdWAPC.Name = "rdWAPC"
Me.rdWAPC.Size = New System.Drawing.Size(96, 20)
Me.rdWAPC.TabIndex = 4
Me.rdWAPC.TabStop = True
Me.rdWAPC.Text = "WAPMC Fund"
Me.rdWAPC.UseVisualStyleBackColor = True
'
'rdRetiree
'
Me.rdRetiree.AutoSize = True
Me.rdRetiree.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdRetiree.Location = New System.Drawing.Point(6, 34)
Me.rdRetiree.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdRetiree.Name = "rdRetiree"
Me.rdRetiree.Size = New System.Drawing.Size(99, 20)
Me.rdRetiree.TabIndex = 3
Me.rdRetiree.TabStop = True
Me.rdRetiree.Text = "Retiree Fund "
Me.rdRetiree.UseVisualStyleBackColor = True
'
'rdRSA
'
Me.rdRSA.AutoSize = True
Me.rdRSA.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdRSA.Location = New System.Drawing.Point(6, 9)
Me.rdRSA.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdRSA.Name = "rdRSA"
Me.rdRSA.Size = New System.Drawing.Size(203, 20)
Me.rdRSA.TabIndex = 2
Me.rdRSA.TabStop = True
Me.rdRSA.Text = "Retirement Saving Account Fund"
Me.rdRSA.UseVisualStyleBackColor = True
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.btnExit)
Me.GroupBox2.Controls.Add(Me.btnConnect)
Me.GroupBox2.Location = New System.Drawing.Point(4, 168)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(256, 39)
Me.GroupBox2.TabIndex = 3
Me.GroupBox2.TabStop = False
'
'btnExit
'
Me.btnExit.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnExit.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnExit.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
Me.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnExit.Location = New System.Drawing.Point(196, 11)
Me.btnExit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnExit.Name = "btnExit"
Me.btnExit.Size = New System.Drawing.Size(53, 23)
Me.btnExit.TabIndex = 5
Me.btnExit.Text = "Exit"
Me.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnExit.UseVisualStyleBackColor = False
'
'btnConnect
'
Me.btnConnect.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnConnect.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnConnect.Image = Global.MasterLodgment.My.Resources.Resources.ARW03RT
Me.btnConnect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnConnect.Location = New System.Drawing.Point(6, 11)
Me.btnConnect.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnConnect.Name = "btnConnect"
Me.btnConnect.Size = New System.Drawing.Size(77, 23)
Me.btnConnect.TabIndex = 4
Me.btnConnect.Text = "Connect"
Me.btnConnect.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnConnect.UseVisualStyleBackColor = False
'
'frmConnect
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.BackColor = System.Drawing.SystemColors.Control
Me.ClientSize = New System.Drawing.Size(263, 212)
Me.Controls.Add(Me.GroupBox2)
Me.Controls.Add(Me.GroupBox1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmConnect"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Text = "Select Applied Fund"
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rdRetiree As System.Windows.Forms.RadioButton
    Friend WithEvents rdRSA As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnConnect As System.Windows.Forms.Button
    Friend WithEvents rdWAPC As System.Windows.Forms.RadioButton
    Friend WithEvents rdGuiness As System.Windows.Forms.RadioButton
    Friend WithEvents rdTransitional As System.Windows.Forms.RadioButton
    Friend WithEvents rdUBN As System.Windows.Forms.RadioButton
End Class
