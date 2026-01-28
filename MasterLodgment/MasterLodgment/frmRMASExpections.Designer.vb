<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRMASExpections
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRMASExpections))
Me.btnBrowse = New System.Windows.Forms.Button
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.gridXMLException = New System.Windows.Forms.DataGridView
Me.GroupBox1.SuspendLayout()
CType(Me.gridXMLException, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'btnBrowse
'
Me.btnBrowse.Location = New System.Drawing.Point(12, 12)
Me.btnBrowse.Name = "btnBrowse"
Me.btnBrowse.Size = New System.Drawing.Size(115, 23)
Me.btnBrowse.TabIndex = 0
Me.btnBrowse.Text = "Browse Return Set"
Me.btnBrowse.UseVisualStyleBackColor = True
'
'GroupBox1
'
Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox1.Controls.Add(Me.gridXMLException)
Me.GroupBox1.Location = New System.Drawing.Point(6, 48)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Size = New System.Drawing.Size(806, 426)
Me.GroupBox1.TabIndex = 2
Me.GroupBox1.TabStop = False
'
'gridXMLException
'
Me.gridXMLException.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridXMLException.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridXMLException.Location = New System.Drawing.Point(3, 16)
Me.gridXMLException.Name = "gridXMLException"
Me.gridXMLException.Size = New System.Drawing.Size(800, 407)
Me.gridXMLException.TabIndex = 0
'
'frmRMASExpections
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(815, 477)
Me.Controls.Add(Me.GroupBox1)
Me.Controls.Add(Me.btnBrowse)
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Name = "frmRMASExpections"
Me.Text = "RMAS Return Exception Screen"
Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
Me.GroupBox1.ResumeLayout(False)
CType(Me.gridXMLException, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents gridXMLException As System.Windows.Forms.DataGridView
End Class
