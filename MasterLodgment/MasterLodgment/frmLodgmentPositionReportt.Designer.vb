<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgmentPositionReportt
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
        Me.btnLoad = New System.Windows.Forms.Button
        Me.lblEndDate = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.rdPart = New System.Windows.Forms.RadioButton
        Me.rdFull = New System.Windows.Forms.RadioButton
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.LodgmentPositionViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnLoad)
        Me.GroupBox1.Controls.Add(Me.lblEndDate)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.rdPart)
        Me.GroupBox1.Controls.Add(Me.rdFull)
        Me.GroupBox1.Controls.Add(Me.txtEndDate)
        Me.GroupBox1.Controls.Add(Me.txtStartDate)
        Me.GroupBox1.Location = New System.Drawing.Point(2, -3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(927, 53)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btnLoad
        '
        Me.btnLoad.Location = New System.Drawing.Point(877, 18)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(42, 23)
        Me.btnLoad.TabIndex = 6
        Me.btnLoad.Text = "Load"
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'lblEndDate
        '
        Me.lblEndDate.AutoSize = True
        Me.lblEndDate.Location = New System.Drawing.Point(269, 19)
        Me.lblEndDate.Name = "lblEndDate"
        Me.lblEndDate.Size = New System.Drawing.Size(50, 16)
        Me.lblEndDate.TabIndex = 5
        Me.lblEndDate.Text = "EndDate"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 16)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "StartDate"
        '
        'rdPart
        '
        Me.rdPart.AutoSize = True
        Me.rdPart.Location = New System.Drawing.Point(701, 19)
        Me.rdPart.Name = "rdPart"
        Me.rdPart.Size = New System.Drawing.Size(123, 20)
        Me.rdPart.TabIndex = 3
        Me.rdPart.TabStop = True
        Me.rdPart.Text = "Partly UnProcessed"
        Me.rdPart.UseVisualStyleBackColor = True
        '
        'rdFull
        '
        Me.rdFull.AutoSize = True
        Me.rdFull.Location = New System.Drawing.Point(531, 19)
        Me.rdFull.Name = "rdFull"
        Me.rdFull.Size = New System.Drawing.Size(115, 20)
        Me.rdFull.TabIndex = 2
        Me.rdFull.TabStop = True
        Me.rdFull.Text = "Fully UnProcessed"
        Me.rdFull.UseVisualStyleBackColor = True
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(331, 19)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(93, 20)
        Me.txtEndDate.TabIndex = 1
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(72, 19)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(96, 20)
        Me.txtStartDate.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.LodgmentPositionViewer)
        Me.GroupBox2.Location = New System.Drawing.Point(2, 53)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(928, 407)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'LodgmentPositionViewer
        '
        Me.LodgmentPositionViewer.ActiveViewIndex = -1
        Me.LodgmentPositionViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LodgmentPositionViewer.DisplayGroupTree = False
        Me.LodgmentPositionViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LodgmentPositionViewer.Location = New System.Drawing.Point(3, 16)
        Me.LodgmentPositionViewer.Name = "LodgmentPositionViewer"
        Me.LodgmentPositionViewer.SelectionFormula = ""
        Me.LodgmentPositionViewer.Size = New System.Drawing.Size(922, 388)
        Me.LodgmentPositionViewer.TabIndex = 0
        Me.LodgmentPositionViewer.ViewTimeSelectionFormula = ""
        '
        'frmLodgmentPositionReportt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(933, 507)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmLodgmentPositionReportt"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmLodgmentPositionReportt"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblEndDate As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rdPart As System.Windows.Forms.RadioButton
    Friend WithEvents rdFull As System.Windows.Forms.RadioButton
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents LodgmentPositionViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents btnLoad As System.Windows.Forms.Button
End Class
