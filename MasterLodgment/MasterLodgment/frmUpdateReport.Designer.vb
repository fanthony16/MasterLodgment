<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpdateReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUpdateReport))
        Me.UpdateReportViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.AutoUpdate1 = New MasterLodgment.AutoUpdate
        Me.SuspendLayout()
        '
        'UpdateReportViewer
        '
        Me.UpdateReportViewer.ActiveViewIndex = 0
        Me.UpdateReportViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.UpdateReportViewer.DisplayBackgroundEdge = False
        Me.UpdateReportViewer.DisplayGroupTree = False
        Me.UpdateReportViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UpdateReportViewer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UpdateReportViewer.Location = New System.Drawing.Point(0, 0)
        Me.UpdateReportViewer.Name = "UpdateReportViewer"
        Me.UpdateReportViewer.ReportSource = Me.AutoUpdate1
        Me.UpdateReportViewer.ShowGroupTreeButton = False
        Me.UpdateReportViewer.ShowRefreshButton = False
        Me.UpdateReportViewer.Size = New System.Drawing.Size(801, 431)
        Me.UpdateReportViewer.TabIndex = 0
        '
        'frmUpdateReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(801, 431)
        Me.Controls.Add(Me.UpdateReportViewer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUpdateReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Update Summary Report"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UpdateReportViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents AutoUpdate1 As MasterLodgment.AutoUpdate
End Class
