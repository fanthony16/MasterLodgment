<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmScheduleReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmScheduleReport))
        Me.LodgmentPositionViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.rdUnprocessedCSV = New System.Windows.Forms.RadioButton
        Me.rdNoSchPerContact = New System.Windows.Forms.RadioButton
        Me.rdSchRecievedUnprocessed = New System.Windows.Forms.RadioButton
        Me.rdSchRecievedNoCSV = New System.Windows.Forms.RadioButton
        Me.rdSchRecieved = New System.Windows.Forms.RadioButton
        Me.btnLoad = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.LodgmentPerContactViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.CachedLodgmentFADReportt1 = New MasterLodgment.CachedLodgmentFADReportt
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'LodgmentPositionViewer
        '
        Me.LodgmentPositionViewer.ActiveViewIndex = -1
        Me.LodgmentPositionViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LodgmentPositionViewer.DisplayGroupTree = False
        Me.LodgmentPositionViewer.Location = New System.Drawing.Point(3, 42)
        Me.LodgmentPositionViewer.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.LodgmentPositionViewer.Name = "LodgmentPositionViewer"
        Me.LodgmentPositionViewer.SelectionFormula = ""
        Me.LodgmentPositionViewer.ShowRefreshButton = False
        Me.LodgmentPositionViewer.Size = New System.Drawing.Size(1123, 609)
        Me.LodgmentPositionViewer.TabIndex = 56
        Me.LodgmentPositionViewer.ViewTimeSelectionFormula = ""
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox5.Controls.Add(Me.rdUnprocessedCSV)
        Me.GroupBox5.Controls.Add(Me.rdNoSchPerContact)
        Me.GroupBox5.Controls.Add(Me.rdSchRecievedUnprocessed)
        Me.GroupBox5.Controls.Add(Me.rdSchRecievedNoCSV)
        Me.GroupBox5.Controls.Add(Me.rdSchRecieved)
        Me.GroupBox5.Controls.Add(Me.btnLoad)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Controls.Add(Me.txtEndDate)
        Me.GroupBox5.Location = New System.Drawing.Point(3, -5)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.GroupBox5.Size = New System.Drawing.Size(1123, 44)
        Me.GroupBox5.TabIndex = 55
        Me.GroupBox5.TabStop = False
        '
        'rdUnprocessedCSV
        '
        Me.rdUnprocessedCSV.AutoSize = True
        Me.rdUnprocessedCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdUnprocessedCSV.Location = New System.Drawing.Point(954, 15)
        Me.rdUnprocessedCSV.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.rdUnprocessedCSV.Name = "rdUnprocessedCSV"
        Me.rdUnprocessedCSV.Size = New System.Drawing.Size(136, 20)
        Me.rdUnprocessedCSV.TabIndex = 19
        Me.rdUnprocessedCSV.TabStop = True
        Me.rdUnprocessedCSV.Text = "Unprocessed with CSV"
        Me.rdUnprocessedCSV.UseVisualStyleBackColor = True
        '
        'rdNoSchPerContact
        '
        Me.rdNoSchPerContact.AutoSize = True
        Me.rdNoSchPerContact.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdNoSchPerContact.Location = New System.Drawing.Point(809, 14)
        Me.rdNoSchPerContact.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.rdNoSchPerContact.Name = "rdNoSchPerContact"
        Me.rdNoSchPerContact.Size = New System.Drawing.Size(148, 20)
        Me.rdNoSchPerContact.TabIndex = 18
        Me.rdNoSchPerContact.TabStop = True
        Me.rdNoSchPerContact.Text = "No Schedule Per Contact"
        Me.rdNoSchPerContact.UseVisualStyleBackColor = True
        '
        'rdSchRecievedUnprocessed
        '
        Me.rdSchRecievedUnprocessed.AutoSize = True
        Me.rdSchRecievedUnprocessed.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdSchRecievedUnprocessed.Location = New System.Drawing.Point(604, 14)
        Me.rdSchRecievedUnprocessed.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.rdSchRecievedUnprocessed.Name = "rdSchRecievedUnprocessed"
        Me.rdSchRecievedUnprocessed.Size = New System.Drawing.Size(203, 20)
        Me.rdSchRecievedUnprocessed.TabIndex = 17
        Me.rdSchRecievedUnprocessed.TabStop = True
        Me.rdSchRecievedUnprocessed.Text = "Schedule Recieved But Unprocessed"
        Me.rdSchRecievedUnprocessed.UseVisualStyleBackColor = True
        '
        'rdSchRecievedNoCSV
        '
        Me.rdSchRecievedNoCSV.AutoSize = True
        Me.rdSchRecievedNoCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdSchRecievedNoCSV.Location = New System.Drawing.Point(419, 14)
        Me.rdSchRecievedNoCSV.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.rdSchRecievedNoCSV.Name = "rdSchRecievedNoCSV"
        Me.rdSchRecievedNoCSV.Size = New System.Drawing.Size(182, 20)
        Me.rdSchRecievedNoCSV.TabIndex = 16
        Me.rdSchRecievedNoCSV.TabStop = True
        Me.rdSchRecievedNoCSV.Text = "Schedule Recieved Without CSV"
        Me.rdSchRecievedNoCSV.UseVisualStyleBackColor = True
        '
        'rdSchRecieved
        '
        Me.rdSchRecieved.AutoSize = True
        Me.rdSchRecieved.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdSchRecieved.Location = New System.Drawing.Point(297, 14)
        Me.rdSchRecieved.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.rdSchRecieved.Name = "rdSchRecieved"
        Me.rdSchRecieved.Size = New System.Drawing.Size(116, 20)
        Me.rdSchRecieved.TabIndex = 15
        Me.rdSchRecieved.TabStop = True
        Me.rdSchRecieved.Text = "Schedule Recieved"
        Me.rdSchRecieved.UseVisualStyleBackColor = True
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLoad.Location = New System.Drawing.Point(1093, 14)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(26, 25)
        Me.btnLoad.TabIndex = 10
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(156, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(63, 14)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(82, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(211, 14)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 7, 3, 7)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(82, 20)
        Me.txtEndDate.TabIndex = 6
        '
        'LodgmentPerContactViewer
        '
        Me.LodgmentPerContactViewer.ActiveViewIndex = -1
        Me.LodgmentPerContactViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LodgmentPerContactViewer.DisplayGroupTree = False
        Me.LodgmentPerContactViewer.Location = New System.Drawing.Point(3, 42)
        Me.LodgmentPerContactViewer.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.LodgmentPerContactViewer.Name = "LodgmentPerContactViewer"
        Me.LodgmentPerContactViewer.SelectionFormula = ""
        Me.LodgmentPerContactViewer.ShowRefreshButton = False
        Me.LodgmentPerContactViewer.Size = New System.Drawing.Size(1123, 609)
        Me.LodgmentPerContactViewer.TabIndex = 57
        Me.LodgmentPerContactViewer.ViewTimeSelectionFormula = ""
        Me.LodgmentPerContactViewer.Visible = False
        '
        'frmScheduleReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1128, 654)
        Me.Controls.Add(Me.LodgmentPerContactViewer)
        Me.Controls.Add(Me.LodgmentPositionViewer)
        Me.Controls.Add(Me.GroupBox5)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmScheduleReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lodgment Schedule Report"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LodgmentPositionViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents rdSchRecievedNoCSV As System.Windows.Forms.RadioButton
    Friend WithEvents rdSchRecieved As System.Windows.Forms.RadioButton
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents rdSchRecievedUnprocessed As System.Windows.Forms.RadioButton
    Friend WithEvents rdNoSchPerContact As System.Windows.Forms.RadioButton
    Friend WithEvents LodgmentPerContactViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents rdUnprocessedCSV As System.Windows.Forms.RadioButton
    Friend WithEvents CachedLodgmentFADReportt1 As MasterLodgment.CachedLodgmentFADReportt
End Class
