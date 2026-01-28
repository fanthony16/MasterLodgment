<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm2LVReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm2LVReport))
        Me.SecondLevelViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.rdStaff = New System.Windows.Forms.RadioButton
        Me.rdEmployer = New System.Windows.Forms.RadioButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.btnLoad = New System.Windows.Forms.Button
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'SecondLevelViewer
        '
        Me.SecondLevelViewer.ActiveViewIndex = -1
        Me.SecondLevelViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SecondLevelViewer.DisplayGroupTree = False
        Me.SecondLevelViewer.Location = New System.Drawing.Point(3, 46)
        Me.SecondLevelViewer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.SecondLevelViewer.Name = "SecondLevelViewer"
        Me.SecondLevelViewer.SelectionFormula = ""
        Me.SecondLevelViewer.ShowRefreshButton = False
        Me.SecondLevelViewer.Size = New System.Drawing.Size(923, 656)
        Me.SecondLevelViewer.TabIndex = 56
        Me.SecondLevelViewer.ViewTimeSelectionFormula = ""
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox5.Controls.Add(Me.rdStaff)
        Me.GroupBox5.Controls.Add(Me.rdEmployer)
        Me.GroupBox5.Controls.Add(Me.btnLoad)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Controls.Add(Me.txtEndDate)
        Me.GroupBox5.Location = New System.Drawing.Point(2, -5)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.GroupBox5.Size = New System.Drawing.Size(925, 49)
        Me.GroupBox5.TabIndex = 55
        Me.GroupBox5.TabStop = False
        '
        'rdStaff
        '
        Me.rdStaff.AutoSize = True
        Me.rdStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdStaff.Location = New System.Drawing.Point(762, 16)
        Me.rdStaff.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.rdStaff.Name = "rdStaff"
        Me.rdStaff.Size = New System.Drawing.Size(65, 17)
        Me.rdStaff.TabIndex = 16
        Me.rdStaff.TabStop = True
        Me.rdStaff.Text = "Per Staff"
        Me.rdStaff.UseVisualStyleBackColor = True
        '
        'rdEmployer
        '
        Me.rdEmployer.AutoSize = True
        Me.rdEmployer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdEmployer.Location = New System.Drawing.Point(581, 16)
        Me.rdEmployer.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.rdEmployer.Name = "rdEmployer"
        Me.rdEmployer.Size = New System.Drawing.Size(86, 17)
        Me.rdEmployer.TabIndex = 15
        Me.rdEmployer.TabStop = True
        Me.rdEmployer.Text = "Per Employer"
        Me.rdEmployer.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(397, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 13)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(63, 16)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(111, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(464, 17)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(111, 20)
        Me.txtEndDate.TabIndex = 6
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLoad.Location = New System.Drawing.Point(893, 16)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(26, 27)
        Me.btnLoad.TabIndex = 10
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'frm2LVReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(928, 708)
        Me.Controls.Add(Me.SecondLevelViewer)
        Me.Controls.Add(Me.GroupBox5)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm2LVReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Second Level Verification Summary Report"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SecondLevelViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents rdStaff As System.Windows.Forms.RadioButton
    Friend WithEvents rdEmployer As System.Windows.Forms.RadioButton
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
End Class
