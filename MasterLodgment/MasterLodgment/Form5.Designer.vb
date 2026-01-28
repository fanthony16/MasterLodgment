<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Me.components = New System.ComponentModel.Container
        Me.trvwDashBoard = New System.Windows.Forms.TreeView
        Me.rbtnRootNode = New System.Windows.Forms.RadioButton
        Me.rbtnChildNode = New System.Windows.Forms.RadioButton
        Me.txtRootNode = New System.Windows.Forms.TextBox
        Me.txtChildNode = New System.Windows.Forms.TextBox
        Me.btnAddNodes = New System.Windows.Forms.Button
        Me.lblFilePath = New System.Windows.Forms.Label
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Button1 = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AddToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ChangeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.txtUserName = New System.Windows.Forms.TextBox
        Me.txtPassword = New System.Windows.Forms.TextBox
        Me.Button2 = New System.Windows.Forms.Button
        Me.Button3 = New System.Windows.Forms.Button
        Me.Button4 = New System.Windows.Forms.Button
        Me.OpenFileDialog = New System.Windows.Forms.OpenFileDialog
        Me.Button5 = New System.Windows.Forms.Button
        Me.Button6 = New System.Windows.Forms.Button
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'trvwDashBoard
        '
        Me.trvwDashBoard.Location = New System.Drawing.Point(12, 12)
        Me.trvwDashBoard.Name = "trvwDashBoard"
        Me.trvwDashBoard.Size = New System.Drawing.Size(121, 260)
        Me.trvwDashBoard.TabIndex = 0
        '
        'rbtnRootNode
        '
        Me.rbtnRootNode.AutoSize = True
        Me.rbtnRootNode.Location = New System.Drawing.Point(12, 287)
        Me.rbtnRootNode.Name = "rbtnRootNode"
        Me.rbtnRootNode.Size = New System.Drawing.Size(77, 17)
        Me.rbtnRootNode.TabIndex = 1
        Me.rbtnRootNode.TabStop = True
        Me.rbtnRootNode.Text = "Root Node"
        Me.rbtnRootNode.UseVisualStyleBackColor = True
        '
        'rbtnChildNode
        '
        Me.rbtnChildNode.AutoSize = True
        Me.rbtnChildNode.Location = New System.Drawing.Point(166, 287)
        Me.rbtnChildNode.Name = "rbtnChildNode"
        Me.rbtnChildNode.Size = New System.Drawing.Size(77, 17)
        Me.rbtnChildNode.TabIndex = 2
        Me.rbtnChildNode.TabStop = True
        Me.rbtnChildNode.Text = "Child Node"
        Me.rbtnChildNode.UseVisualStyleBackColor = True
        '
        'txtRootNode
        '
        Me.txtRootNode.Location = New System.Drawing.Point(12, 310)
        Me.txtRootNode.Name = "txtRootNode"
        Me.txtRootNode.Size = New System.Drawing.Size(100, 20)
        Me.txtRootNode.TabIndex = 3
        '
        'txtChildNode
        '
        Me.txtChildNode.Location = New System.Drawing.Point(166, 310)
        Me.txtChildNode.Name = "txtChildNode"
        Me.txtChildNode.Size = New System.Drawing.Size(100, 20)
        Me.txtChildNode.TabIndex = 4
        '
        'btnAddNodes
        '
        Me.btnAddNodes.Location = New System.Drawing.Point(278, 159)
        Me.btnAddNodes.Name = "btnAddNodes"
        Me.btnAddNodes.Size = New System.Drawing.Size(75, 23)
        Me.btnAddNodes.TabIndex = 5
        Me.btnAddNodes.Text = "Add Nodes"
        Me.btnAddNodes.UseVisualStyleBackColor = True
        '
        'lblFilePath
        '
        Me.lblFilePath.AutoSize = True
        Me.lblFilePath.Location = New System.Drawing.Point(139, 189)
        Me.lblFilePath.Name = "lblFilePath"
        Me.lblFilePath.Size = New System.Drawing.Size(39, 13)
        Me.lblFilePath.TabIndex = 6
        Me.lblFilePath.Text = "Label1"
        '
        'Timer1
        '
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(384, 217)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(391, 96)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(16, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "..."
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddToolStripMenuItem, Me.ChangeToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(116, 48)
        '
        'AddToolStripMenuItem
        '
        Me.AddToolStripMenuItem.Name = "AddToolStripMenuItem"
        Me.AddToolStripMenuItem.Size = New System.Drawing.Size(115, 22)
        Me.AddToolStripMenuItem.Text = "Add"
        '
        'ChangeToolStripMenuItem
        '
        Me.ChangeToolStripMenuItem.Name = "ChangeToolStripMenuItem"
        Me.ChangeToolStripMenuItem.Size = New System.Drawing.Size(115, 22)
        Me.ChangeToolStripMenuItem.Text = "Change"
        '
        'txtUserName
        '
        Me.txtUserName.Location = New System.Drawing.Point(278, 67)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(143, 20)
        Me.txtUserName.TabIndex = 9
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(278, 123)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(143, 20)
        Me.txtPassword.TabIndex = 10
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(278, 318)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(111, 23)
        Me.Button2.TabIndex = 11
        Me.Button2.Text = "Compliants"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(278, 347)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(111, 23)
        Me.Button3.TabIndex = 12
        Me.Button3.Text = "Data Changes"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(139, 217)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(102, 23)
        Me.Button4.TabIndex = 13
        Me.Button4.Text = "Browse File"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'OpenFileDialog
        '
        Me.OpenFileDialog.FileName = "OpenFileDialog"
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(247, 217)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(106, 23)
        Me.Button5.TabIndex = 14
        Me.Button5.Text = "Open Excel"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button6
        '
        Me.Button6.Location = New System.Drawing.Point(166, 41)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(75, 23)
        Me.Button6.TabIndex = 15
        Me.Button6.Text = "Button6"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(465, 382)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.txtUserName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lblFilePath)
        Me.Controls.Add(Me.txtChildNode)
        Me.Controls.Add(Me.btnAddNodes)
        Me.Controls.Add(Me.txtRootNode)
        Me.Controls.Add(Me.rbtnChildNode)
        Me.Controls.Add(Me.rbtnRootNode)
        Me.Controls.Add(Me.trvwDashBoard)
        Me.Name = "Form5"
        Me.Text = "Form5"
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents trvwDashBoard As System.Windows.Forms.TreeView
    Friend WithEvents rbtnRootNode As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnChildNode As System.Windows.Forms.RadioButton
    Friend WithEvents txtRootNode As System.Windows.Forms.TextBox
    Friend WithEvents txtChildNode As System.Windows.Forms.TextBox
    Friend WithEvents btnAddNodes As System.Windows.Forms.Button
    Friend WithEvents lblFilePath As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AddToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ChangeToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtUserName As System.Windows.Forms.TextBox
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents OpenFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
End Class
