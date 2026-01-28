<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNSITFApplicationReport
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.NSITFReportViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.rdDate = New System.Windows.Forms.RadioButton
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtPIN = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtBatchNo = New System.Windows.Forms.TextBox
        Me.btnLoad = New System.Windows.Forms.Button
        Me.lblEndDate = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.rdBatch = New System.Windows.Forms.RadioButton
        Me.rdPIN = New System.Windows.Forms.RadioButton
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.NSITFReportViewer)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 34)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(927, 575)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        '
        'NSITFReportViewer
        '
        Me.NSITFReportViewer.ActiveViewIndex = -1
        Me.NSITFReportViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.NSITFReportViewer.DisplayGroupTree = False
        Me.NSITFReportViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.NSITFReportViewer.Location = New System.Drawing.Point(3, 17)
        Me.NSITFReportViewer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.NSITFReportViewer.Name = "NSITFReportViewer"
        Me.NSITFReportViewer.SelectionFormula = ""
        Me.NSITFReportViewer.Size = New System.Drawing.Size(921, 554)
        Me.NSITFReportViewer.TabIndex = 0
        Me.NSITFReportViewer.ViewTimeSelectionFormula = ""
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdDate)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtPIN)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtBatchNo)
        Me.GroupBox1.Controls.Add(Me.btnLoad)
        Me.GroupBox1.Controls.Add(Me.lblEndDate)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.rdBatch)
        Me.GroupBox1.Controls.Add(Me.rdPIN)
        Me.GroupBox1.Controls.Add(Me.txtEndDate)
        Me.GroupBox1.Controls.Add(Me.txtStartDate)
        Me.GroupBox1.Location = New System.Drawing.Point(3, -4)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(927, 39)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'rdDate
        '
        Me.rdDate.AutoSize = True
        Me.rdDate.Location = New System.Drawing.Point(369, 14)
        Me.rdDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdDate.Name = "rdDate"
        Me.rdDate.Size = New System.Drawing.Size(14, 13)
        Me.rdDate.TabIndex = 11
        Me.rdDate.TabStop = True
        Me.rdDate.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(669, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 16)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "PIN"
        '
        'txtPIN
        '
        Me.txtPIN.Location = New System.Drawing.Point(700, 14)
        Me.txtPIN.Name = "txtPIN"
        Me.txtPIN.Size = New System.Drawing.Size(152, 20)
        Me.txtPIN.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(429, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Batch No"
        '
        'txtBatchNo
        '
        Me.txtBatchNo.Location = New System.Drawing.Point(485, 14)
        Me.txtBatchNo.Name = "txtBatchNo"
        Me.txtBatchNo.Size = New System.Drawing.Size(141, 20)
        Me.txtBatchNo.TabIndex = 7
        '
        'btnLoad
        '
        Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.Location = New System.Drawing.Point(895, 11)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(24, 24)
        Me.btnLoad.TabIndex = 6
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'lblEndDate
        '
        Me.lblEndDate.AutoSize = True
        Me.lblEndDate.Location = New System.Drawing.Point(214, 14)
        Me.lblEndDate.Name = "lblEndDate"
        Me.lblEndDate.Size = New System.Drawing.Size(50, 16)
        Me.lblEndDate.TabIndex = 5
        Me.lblEndDate.Text = "EndDate"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 16)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "StartDate"
        '
        'rdBatch
        '
        Me.rdBatch.AutoSize = True
        Me.rdBatch.Location = New System.Drawing.Point(632, 14)
        Me.rdBatch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdBatch.Name = "rdBatch"
        Me.rdBatch.Size = New System.Drawing.Size(14, 13)
        Me.rdBatch.TabIndex = 3
        Me.rdBatch.TabStop = True
        Me.rdBatch.UseVisualStyleBackColor = True
        '
        'rdPIN
        '
        Me.rdPIN.AutoSize = True
        Me.rdPIN.Location = New System.Drawing.Point(858, 14)
        Me.rdPIN.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdPIN.Name = "rdPIN"
        Me.rdPIN.Size = New System.Drawing.Size(14, 13)
        Me.rdPIN.TabIndex = 2
        Me.rdPIN.TabStop = True
        Me.rdPIN.UseVisualStyleBackColor = True
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(270, 14)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(93, 20)
        Me.txtEndDate.TabIndex = 1
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(70, 14)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(101, 20)
        Me.txtStartDate.TabIndex = 0
        '
        'frmNSITFApplicationReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(931, 609)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmNSITFApplicationReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "NSITF Summary Report"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents NSITFReportViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents lblEndDate As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rdBatch As System.Windows.Forms.RadioButton
    Friend WithEvents rdPIN As System.Windows.Forms.RadioButton
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtPIN As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtBatchNo As System.Windows.Forms.TextBox
    Friend WithEvents rdDate As System.Windows.Forms.RadioButton
End Class
