<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBrowsefile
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
        Me.lblfilePath = New System.Windows.Forms.Label
        Me.FilesList = New System.Windows.Forms.ListBox
        Me.FoldersList = New System.Windows.Forms.ListBox
        Me.DrivesList = New System.Windows.Forms.ComboBox
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblfilePath)
        Me.GroupBox1.Controls.Add(Me.FilesList)
        Me.GroupBox1.Controls.Add(Me.FoldersList)
        Me.GroupBox1.Controls.Add(Me.DrivesList)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(583, 257)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'lblfilePath
        '
        Me.lblfilePath.AutoSize = True
        Me.lblfilePath.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblfilePath.Location = New System.Drawing.Point(121, 14)
        Me.lblfilePath.Name = "lblfilePath"
        Me.lblfilePath.Size = New System.Drawing.Size(77, 13)
        Me.lblfilePath.TabIndex = 10
        Me.lblfilePath.Text = "Select Drive :"
        '
        'FilesList
        '
        Me.FilesList.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FilesList.FormattingEnabled = True
        Me.FilesList.Location = New System.Drawing.Point(217, 40)
        Me.FilesList.Name = "FilesList"
        Me.FilesList.Size = New System.Drawing.Size(362, 212)
        Me.FilesList.TabIndex = 9
        '
        'FoldersList
        '
        Me.FoldersList.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FoldersList.FormattingEnabled = True
        Me.FoldersList.Location = New System.Drawing.Point(7, 40)
        Me.FoldersList.Name = "FoldersList"
        Me.FoldersList.Size = New System.Drawing.Size(202, 212)
        Me.FoldersList.TabIndex = 8
        '
        'DrivesList
        '
        Me.DrivesList.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DrivesList.FormattingEnabled = True
        Me.DrivesList.Location = New System.Drawing.Point(7, 13)
        Me.DrivesList.Name = "DrivesList"
        Me.DrivesList.Size = New System.Drawing.Size(107, 22)
        Me.DrivesList.TabIndex = 7
        '
        'frmBrowsefile
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(593, 261)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmBrowsefile"
        Me.Text = "Select File"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblfilePath As System.Windows.Forms.Label
    Friend WithEvents FilesList As System.Windows.Forms.ListBox
    Friend WithEvents FoldersList As System.Windows.Forms.ListBox
    Friend WithEvents DrivesList As System.Windows.Forms.ComboBox
End Class
