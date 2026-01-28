<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConsolidatedUpdateReport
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.rdFailure = New System.Windows.Forms.RadioButton
        Me.rdSuccess = New System.Windows.Forms.RadioButton
        Me.btnGenerate = New System.Windows.Forms.Button
        Me.dteDate = New System.Windows.Forms.DateTimePicker
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.consolidatedViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.MaximumSize = New System.Drawing.Size(180, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(180, 544)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdFailure)
        Me.GroupBox1.Controls.Add(Me.rdSuccess)
        Me.GroupBox1.Controls.Add(Me.btnGenerate)
        Me.GroupBox1.Controls.Add(Me.dteDate)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(180, 152)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        '
        'rdFailure
        '
        Me.rdFailure.AutoSize = True
        Me.rdFailure.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdFailure.Location = New System.Drawing.Point(9, 86)
        Me.rdFailure.Name = "rdFailure"
        Me.rdFailure.Size = New System.Drawing.Size(97, 20)
        Me.rdFailure.TabIndex = 9
        Me.rdFailure.TabStop = True
        Me.rdFailure.Text = "Not Successful"
        Me.rdFailure.UseVisualStyleBackColor = True
        '
        'rdSuccess
        '
        Me.rdSuccess.AutoSize = True
        Me.rdSuccess.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdSuccess.Location = New System.Drawing.Point(9, 50)
        Me.rdSuccess.Name = "rdSuccess"
        Me.rdSuccess.Size = New System.Drawing.Size(76, 20)
        Me.rdSuccess.TabIndex = 8
        Me.rdSuccess.TabStop = True
        Me.rdSuccess.Text = "Successful"
        Me.rdSuccess.UseVisualStyleBackColor = True
        '
        'btnGenerate
        '
        Me.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerate.Location = New System.Drawing.Point(9, 122)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(162, 23)
        Me.btnGenerate.TabIndex = 7
        Me.btnGenerate.Text = "Generate"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'dteDate
        '
        Me.dteDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dteDate.Location = New System.Drawing.Point(9, 14)
        Me.dteDate.Name = "dteDate"
        Me.dteDate.Size = New System.Drawing.Size(162, 20)
        Me.dteDate.TabIndex = 3
        '
        'Splitter1
        '
        Me.Splitter1.Location = New System.Drawing.Point(180, 0)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(3, 544)
        Me.Splitter1.TabIndex = 1
        Me.Splitter1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(183, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(719, 544)
        Me.Panel2.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.consolidatedViewer)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(719, 544)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        '
        'consolidatedViewer
        '
        Me.consolidatedViewer.ActiveViewIndex = -1
        Me.consolidatedViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.consolidatedViewer.DisplayGroupTree = False
        Me.consolidatedViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.consolidatedViewer.Location = New System.Drawing.Point(3, 17)
        Me.consolidatedViewer.Name = "consolidatedViewer"
        Me.consolidatedViewer.SelectionFormula = ""
        Me.consolidatedViewer.Size = New System.Drawing.Size(713, 523)
        Me.consolidatedViewer.TabIndex = 0
        Me.consolidatedViewer.ViewTimeSelectionFormula = ""
        '
        'frmConsolidatedUpdateReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(902, 544)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmConsolidatedUpdateReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmConsolidatedUpdateReport"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents consolidatedViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dteDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents rdFailure As System.Windows.Forms.RadioButton
    Friend WithEvents rdSuccess As System.Windows.Forms.RadioButton
    Friend WithEvents btnGenerate As System.Windows.Forms.Button
End Class
