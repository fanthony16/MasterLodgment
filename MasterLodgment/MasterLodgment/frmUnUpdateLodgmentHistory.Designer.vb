<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUnUpdateLodgmentHistory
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUnUpdateLodgmentHistory))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtDate = New System.Windows.Forms.DateTimePicker
        Me.AutoUpdateExceptionHistoryViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.btnShowReport = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnShowReport)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtDate)
        Me.GroupBox1.Location = New System.Drawing.Point(0, -3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(914, 44)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(693, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Select Process Date"
        '
        'txtDate
        '
        Me.txtDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(803, 15)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(81, 20)
        Me.txtDate.TabIndex = 4
        '
        'AutoUpdateExceptionHistoryViewer
        '
        Me.AutoUpdateExceptionHistoryViewer.ActiveViewIndex = -1
        Me.AutoUpdateExceptionHistoryViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.AutoUpdateExceptionHistoryViewer.DisplayGroupTree = False
        Me.AutoUpdateExceptionHistoryViewer.Location = New System.Drawing.Point(0, 38)
        Me.AutoUpdateExceptionHistoryViewer.Name = "AutoUpdateExceptionHistoryViewer"
        Me.AutoUpdateExceptionHistoryViewer.SelectionFormula = ""
        Me.AutoUpdateExceptionHistoryViewer.ShowRefreshButton = False
        Me.AutoUpdateExceptionHistoryViewer.Size = New System.Drawing.Size(914, 604)
        Me.AutoUpdateExceptionHistoryViewer.TabIndex = 5
        Me.AutoUpdateExceptionHistoryViewer.ViewTimeSelectionFormula = ""
        '
        'btnShowReport
        '
        Me.btnShowReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShowReport.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnShowReport.Location = New System.Drawing.Point(882, 14)
        Me.btnShowReport.Name = "btnShowReport"
        Me.btnShowReport.Size = New System.Drawing.Size(24, 20)
        Me.btnShowReport.TabIndex = 6
        Me.btnShowReport.UseVisualStyleBackColor = True
        '
        'frmUnUpdateLodgmentHistory
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(914, 641)
        Me.Controls.Add(Me.AutoUpdateExceptionHistoryViewer)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUnUpdateLodgmentHistory"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Upload Update Exception Report"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnShowReport As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents AutoUpdateExceptionHistoryViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
