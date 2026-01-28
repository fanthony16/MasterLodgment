<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRptViewerRefundForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRptViewerRefundForm))
        Me.CrystalReportViewerRefund = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.SuspendLayout()
        '
        'CrystalReportViewerRefund
        '
        Me.CrystalReportViewerRefund.ActiveViewIndex = 0
        Me.CrystalReportViewerRefund.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewerRefund.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrystalReportViewerRefund.Location = New System.Drawing.Point(0, 0)
        Me.CrystalReportViewerRefund.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.CrystalReportViewerRefund.Name = "CrystalReportViewerRefund"
        Me.CrystalReportViewerRefund.ReportSource = "C:\GeneralProject\MasterLodgment\Reports\RefundAuthorisation.rpt"
        Me.CrystalReportViewerRefund.Size = New System.Drawing.Size(900, 750)
        Me.CrystalReportViewerRefund.TabIndex = 0
        '
        'frmRptViewerRefundForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 750)
        Me.Controls.Add(Me.CrystalReportViewerRefund)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmRptViewerRefundForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Refund Authorisation Form"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CrystalReportViewerRefund As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
