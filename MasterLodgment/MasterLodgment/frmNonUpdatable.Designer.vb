<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNonUpdatable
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
        Me.NonUpdatableViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.AutoUpdateException1 = New MasterLodgment.AutoUpdateException
        Me.SuspendLayout()
        '
        'NonUpdatableViewer
        '
        Me.NonUpdatableViewer.ActiveViewIndex = 0
        Me.NonUpdatableViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.NonUpdatableViewer.DisplayBackgroundEdge = False
        Me.NonUpdatableViewer.DisplayGroupTree = False
        Me.NonUpdatableViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.NonUpdatableViewer.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.NonUpdatableViewer.Location = New System.Drawing.Point(0, 0)
        Me.NonUpdatableViewer.Name = "NonUpdatableViewer"
        Me.NonUpdatableViewer.ReportSource = Me.AutoUpdateException1
        Me.NonUpdatableViewer.ShowGroupTreeButton = False
        Me.NonUpdatableViewer.ShowRefreshButton = False
        Me.NonUpdatableViewer.Size = New System.Drawing.Size(854, 415)
        Me.NonUpdatableViewer.TabIndex = 0
        '
        'frmNonUpdatable
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(854, 415)
        Me.Controls.Add(Me.NonUpdatableViewer)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmNonUpdatable"
        Me.Text = "Update Exceptional Report"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents NonUpdatableViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents AutoUpdateException1 As MasterLodgment.AutoUpdateException
End Class
