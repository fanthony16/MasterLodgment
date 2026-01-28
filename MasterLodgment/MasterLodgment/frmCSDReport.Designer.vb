<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCSDReport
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
        Me.UpdateReportManualViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkSchUnprocessed = New System.Windows.Forms.RadioButton
        Me.chkNoSchPerClient = New System.Windows.Forms.RadioButton
        Me.chkSchNoCSV = New System.Windows.Forms.RadioButton
        Me.chkSch = New System.Windows.Forms.RadioButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
        Me.btnShowReport = New System.Windows.Forms.Button
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtDate = New System.Windows.Forms.DateTimePicker
        Me.rdUnprocessedCSV = New System.Windows.Forms.RadioButton
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'UpdateReportManualViewer
        '
        Me.UpdateReportManualViewer.ActiveViewIndex = -1
        Me.UpdateReportManualViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.UpdateReportManualViewer.DisplayGroupTree = False
        Me.UpdateReportManualViewer.Location = New System.Drawing.Point(1, 84)
        Me.UpdateReportManualViewer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.UpdateReportManualViewer.Name = "UpdateReportManualViewer"
        Me.UpdateReportManualViewer.SelectionFormula = ""
        Me.UpdateReportManualViewer.ShowRefreshButton = False
        Me.UpdateReportManualViewer.Size = New System.Drawing.Size(913, 814)
        Me.UpdateReportManualViewer.TabIndex = 11
        Me.UpdateReportManualViewer.ViewTimeSelectionFormula = ""
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.DateTimePicker1)
        Me.GroupBox1.Controls.Add(Me.btnShowReport)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtDate)
        Me.GroupBox1.Location = New System.Drawing.Point(1, -6)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(914, 82)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rdUnprocessedCSV)
        Me.GroupBox2.Controls.Add(Me.chkSchUnprocessed)
        Me.GroupBox2.Controls.Add(Me.chkNoSchPerClient)
        Me.GroupBox2.Controls.Add(Me.chkSchNoCSV)
        Me.GroupBox2.Controls.Add(Me.chkSch)
        Me.GroupBox2.Location = New System.Drawing.Point(5, 36)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(903, 40)
        Me.GroupBox2.TabIndex = 13
        Me.GroupBox2.TabStop = False
        '
        'chkSchUnprocessed
        '
        Me.chkSchUnprocessed.AutoSize = True
        Me.chkSchUnprocessed.Location = New System.Drawing.Point(338, 9)
        Me.chkSchUnprocessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkSchUnprocessed.Name = "chkSchUnprocessed"
        Me.chkSchUnprocessed.Size = New System.Drawing.Size(156, 20)
        Me.chkSchUnprocessed.TabIndex = 16
        Me.chkSchUnprocessed.TabStop = True
        Me.chkSchUnprocessed.Text = "Schedule but Unprocessed"
        Me.chkSchUnprocessed.UseVisualStyleBackColor = True
        '
        'chkNoSchPerClient
        '
        Me.chkNoSchPerClient.AutoSize = True
        Me.chkNoSchPerClient.Location = New System.Drawing.Point(544, 11)
        Me.chkNoSchPerClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkNoSchPerClient.Name = "chkNoSchPerClient"
        Me.chkNoSchPerClient.Size = New System.Drawing.Size(149, 20)
        Me.chkNoSchPerClient.TabIndex = 15
        Me.chkNoSchPerClient.TabStop = True
        Me.chkNoSchPerClient.Text = "No Schedule Per Contact"
        Me.chkNoSchPerClient.UseVisualStyleBackColor = True
        '
        'chkSchNoCSV
        '
        Me.chkSchNoCSV.AutoSize = True
        Me.chkSchNoCSV.Location = New System.Drawing.Point(162, 11)
        Me.chkSchNoCSV.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkSchNoCSV.Name = "chkSchNoCSV"
        Me.chkSchNoCSV.Size = New System.Drawing.Size(131, 20)
        Me.chkSchNoCSV.TabIndex = 14
        Me.chkSchNoCSV.TabStop = True
        Me.chkSchNoCSV.Text = "Schedule with no CSV"
        Me.chkSchNoCSV.UseVisualStyleBackColor = True
        '
        'chkSch
        '
        Me.chkSch.AutoSize = True
        Me.chkSch.Location = New System.Drawing.Point(14, 12)
        Me.chkSch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkSch.Name = "chkSch"
        Me.chkSch.Size = New System.Drawing.Size(117, 20)
        Me.chkSch.TabIndex = 13
        Me.chkSch.TabStop = True
        Me.chkSch.Text = "Schedule Recieved"
        Me.chkSch.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 16)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Start Date"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(66, 14)
        Me.DateTimePicker1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(81, 20)
        Me.DateTimePicker1.TabIndex = 7
        '
        'btnShowReport
        '
        Me.btnShowReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShowReport.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnShowReport.Location = New System.Drawing.Point(882, 14)
        Me.btnShowReport.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnShowReport.Name = "btnShowReport"
        Me.btnShowReport.Size = New System.Drawing.Size(24, 25)
        Me.btnShowReport.TabIndex = 6
        Me.btnShowReport.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(744, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "End Date"
        '
        'txtDate
        '
        Me.txtDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(803, 14)
        Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(81, 20)
        Me.txtDate.TabIndex = 4
        '
        'rdUnprocessedCSV
        '
        Me.rdUnprocessedCSV.AutoSize = True
        Me.rdUnprocessedCSV.Location = New System.Drawing.Point(748, 11)
        Me.rdUnprocessedCSV.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdUnprocessedCSV.Name = "rdUnprocessedCSV"
        Me.rdUnprocessedCSV.Size = New System.Drawing.Size(137, 20)
        Me.rdUnprocessedCSV.TabIndex = 17
        Me.rdUnprocessedCSV.TabStop = True
        Me.rdUnprocessedCSV.Text = "Unprocessed with CSV"
        Me.rdUnprocessedCSV.UseVisualStyleBackColor = True
        '
        'frmCSDReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(916, 742)
        Me.Controls.Add(Me.UpdateReportManualViewer)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmCSDReport"
        Me.Text = "frmCSDReport"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UpdateReportManualViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnShowReport As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents chkSchUnprocessed As System.Windows.Forms.RadioButton
    Friend WithEvents chkNoSchPerClient As System.Windows.Forms.RadioButton
    Friend WithEvents chkSchNoCSV As System.Windows.Forms.RadioButton
    Friend WithEvents chkSch As System.Windows.Forms.RadioButton
    Friend WithEvents rdUnprocessedCSV As System.Windows.Forms.RadioButton
End Class
