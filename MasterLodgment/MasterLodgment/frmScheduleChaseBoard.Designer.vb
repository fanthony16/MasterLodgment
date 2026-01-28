<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmScheduleChaseBoard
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
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmScheduleChaseBoard))
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.lblOutStanding = New System.Windows.Forms.Label
Me.lblCountUpdated = New System.Windows.Forms.Label
Me.lblRecordCount = New System.Windows.Forms.Label
Me.DataGrid1 = New System.Windows.Forms.DataGrid
Me.GroupBox5 = New System.Windows.Forms.GroupBox
Me.lnkLodgments = New System.Windows.Forms.LinkLabel
Me.txtfileName = New System.Windows.Forms.TextBox
Me.btnLoad = New System.Windows.Forms.Button
Me.Label2 = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.GroupBox4.SuspendLayout()
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.GroupBox5.SuspendLayout()
Me.SuspendLayout()
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.lblOutStanding)
Me.GroupBox4.Controls.Add(Me.lblCountUpdated)
Me.GroupBox4.Controls.Add(Me.lblRecordCount)
Me.GroupBox4.Controls.Add(Me.DataGrid1)
Me.GroupBox4.Location = New System.Drawing.Point(4, 48)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.GroupBox4.Size = New System.Drawing.Size(797, 603)
Me.GroupBox4.TabIndex = 51
Me.GroupBox4.TabStop = False
'
'lblOutStanding
'
Me.lblOutStanding.AutoSize = True
Me.lblOutStanding.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblOutStanding.Location = New System.Drawing.Point(513, 577)
Me.lblOutStanding.Name = "lblOutStanding"
Me.lblOutStanding.Size = New System.Drawing.Size(44, 16)
Me.lblOutStanding.TabIndex = 13
Me.lblOutStanding.Text = "Label4"
'
'lblCountUpdated
'
Me.lblCountUpdated.AutoSize = True
Me.lblCountUpdated.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblCountUpdated.Location = New System.Drawing.Point(254, 577)
Me.lblCountUpdated.Name = "lblCountUpdated"
Me.lblCountUpdated.Size = New System.Drawing.Size(44, 16)
Me.lblCountUpdated.TabIndex = 12
Me.lblCountUpdated.Text = "Label4"
'
'lblRecordCount
'
Me.lblRecordCount.AutoSize = True
Me.lblRecordCount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblRecordCount.Location = New System.Drawing.Point(7, 577)
Me.lblRecordCount.Name = "lblRecordCount"
Me.lblRecordCount.Size = New System.Drawing.Size(44, 16)
Me.lblRecordCount.TabIndex = 11
Me.lblRecordCount.Text = "Label3"
'
'DataGrid1
'
Me.DataGrid1.AlternatingBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.DataGrid1.BackgroundColor = System.Drawing.SystemColors.Control
Me.DataGrid1.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.DataGrid1.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.DataGrid1.DataMember = ""
Me.DataGrid1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.DataGrid1.GridLineColor = System.Drawing.SystemColors.ActiveCaption
Me.DataGrid1.HeaderBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.DataGrid1.LinkColor = System.Drawing.SystemColors.GradientActiveCaption
Me.DataGrid1.Location = New System.Drawing.Point(5, 14)
Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.DataGrid1.Name = "DataGrid1"
Me.DataGrid1.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.DataGrid1.Size = New System.Drawing.Size(786, 547)
Me.DataGrid1.TabIndex = 1
'
'GroupBox5
'
Me.GroupBox5.Controls.Add(Me.lnkLodgments)
Me.GroupBox5.Controls.Add(Me.txtfileName)
Me.GroupBox5.Controls.Add(Me.btnLoad)
Me.GroupBox5.Controls.Add(Me.Label2)
Me.GroupBox5.Controls.Add(Me.Label1)
Me.GroupBox5.Controls.Add(Me.txtStartDate)
Me.GroupBox5.Controls.Add(Me.txtEndDate)
Me.GroupBox5.Location = New System.Drawing.Point(4, -4)
Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.GroupBox5.Name = "GroupBox5"
Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.GroupBox5.Size = New System.Drawing.Size(797, 53)
Me.GroupBox5.TabIndex = 50
Me.GroupBox5.TabStop = False
Me.GroupBox5.Text = "Value Date"
'
'lnkLodgments
'
Me.lnkLodgments.AutoSize = True
Me.lnkLodgments.Location = New System.Drawing.Point(701, 20)
Me.lnkLodgments.Name = "lnkLodgments"
Me.lnkLodgments.Size = New System.Drawing.Size(89, 16)
Me.lnkLodgments.TabIndex = 12
Me.lnkLodgments.TabStop = True
Me.lnkLodgments.Text = "Load Lodgments"
'
'txtfileName
'
Me.txtfileName.Location = New System.Drawing.Point(440, 19)
Me.txtfileName.Name = "txtfileName"
Me.txtfileName.Size = New System.Drawing.Size(259, 20)
Me.txtfileName.TabIndex = 11
'
'btnLoad
'
Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnLoad.Location = New System.Drawing.Point(409, 18)
Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.btnLoad.Name = "btnLoad"
Me.btnLoad.Size = New System.Drawing.Size(25, 20)
Me.btnLoad.TabIndex = 10
Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnLoad.UseVisualStyleBackColor = False
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(240, 18)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(53, 16)
Me.Label2.TabIndex = 9
Me.Label2.Text = "End Date"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(5, 17)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(61, 16)
Me.Label1.TabIndex = 8
Me.Label1.Text = "Start Date"
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(68, 17)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(103, 20)
Me.txtStartDate.TabIndex = 7
'
'txtEndDate
'
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(298, 18)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(112, 20)
Me.txtEndDate.TabIndex = 6
'
'frmScheduleChaseBoard
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(805, 654)
Me.Controls.Add(Me.GroupBox4)
Me.Controls.Add(Me.GroupBox5)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmScheduleChaseBoard"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
Me.Text = "Lodgment Schedule Chase Board"
Me.GroupBox4.ResumeLayout(False)
Me.GroupBox4.PerformLayout()
CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
Me.GroupBox5.ResumeLayout(False)
Me.GroupBox5.PerformLayout()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
    Friend WithEvents lblCountUpdated As System.Windows.Forms.Label
    Friend WithEvents lblOutStanding As System.Windows.Forms.Label
    Friend WithEvents lnkLodgments As System.Windows.Forms.LinkLabel
    Friend WithEvents txtfileName As System.Windows.Forms.TextBox
End Class
