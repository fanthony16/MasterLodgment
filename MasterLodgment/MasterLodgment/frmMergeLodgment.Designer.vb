<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMergeLodgment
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
Me.components = New System.ComponentModel.Container
Me.grpSearchClientID = New System.Windows.Forms.GroupBox
Me.Label7 = New System.Windows.Forms.Label
Me.lblClientID = New System.Windows.Forms.Label
Me.Label3 = New System.Windows.Forms.Label
Me.cbEmployer = New System.Windows.Forms.ComboBox
Me.txtSearchClient = New System.Windows.Forms.TextBox
Me.Label4 = New System.Windows.Forms.Label
Me.btnUpdate = New System.Windows.Forms.Button
Me.btnClose = New System.Windows.Forms.Button
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.lblLedgmentID = New System.Windows.Forms.Label
Me.rdAmt = New System.Windows.Forms.RadioButton
Me.rdEmpName = New System.Windows.Forms.RadioButton
Me.Label11 = New System.Windows.Forms.Label
Me.txtAmount = New System.Windows.Forms.TextBox
Me.Label10 = New System.Windows.Forms.Label
Me.txtEmpName = New System.Windows.Forms.TextBox
Me.btnSearch = New System.Windows.Forms.Button
Me.GroupBox5 = New System.Windows.Forms.GroupBox
Me.btnLoad = New System.Windows.Forms.Button
Me.Label2 = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.gridMerge = New System.Windows.Forms.DataGrid
Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
Me.grpSearchClientID.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.GroupBox5.SuspendLayout()
Me.GroupBox4.SuspendLayout()
CType(Me.gridMerge, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'grpSearchClientID
'
Me.grpSearchClientID.Controls.Add(Me.Label7)
Me.grpSearchClientID.Controls.Add(Me.lblClientID)
Me.grpSearchClientID.Controls.Add(Me.Label3)
Me.grpSearchClientID.Controls.Add(Me.cbEmployer)
Me.grpSearchClientID.Controls.Add(Me.txtSearchClient)
Me.grpSearchClientID.Controls.Add(Me.Label4)
Me.grpSearchClientID.Controls.Add(Me.btnUpdate)
Me.grpSearchClientID.Controls.Add(Me.btnClose)
Me.grpSearchClientID.Location = New System.Drawing.Point(4, 591)
Me.grpSearchClientID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.grpSearchClientID.Name = "grpSearchClientID"
Me.grpSearchClientID.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.grpSearchClientID.Size = New System.Drawing.Size(601, 67)
Me.grpSearchClientID.TabIndex = 62
Me.grpSearchClientID.TabStop = False
'
'Label7
'
Me.Label7.AutoSize = True
Me.Label7.Location = New System.Drawing.Point(473, 13)
Me.Label7.Name = "Label7"
Me.Label7.Size = New System.Drawing.Size(58, 16)
Me.Label7.TabIndex = 35
Me.Label7.Text = "Client ID :"
'
'lblClientID
'
Me.lblClientID.AutoSize = True
Me.lblClientID.Location = New System.Drawing.Point(543, 13)
Me.lblClientID.Name = "lblClientID"
Me.lblClientID.Size = New System.Drawing.Size(0, 16)
Me.lblClientID.TabIndex = 34
'
'Label3
'
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(54, 13)
Me.Label3.Name = "Label3"
Me.Label3.Size = New System.Drawing.Size(97, 16)
Me.Label3.TabIndex = 33
Me.Label3.Text = "Search Client By.."
'
'cbEmployer
'
Me.cbEmployer.FormattingEnabled = True
Me.cbEmployer.Location = New System.Drawing.Point(132, 39)
Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
Me.cbEmployer.Name = "cbEmployer"
Me.cbEmployer.Size = New System.Drawing.Size(436, 24)
Me.cbEmployer.Sorted = True
Me.cbEmployer.TabIndex = 32
'
'txtSearchClient
'
Me.txtSearchClient.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtSearchClient.Location = New System.Drawing.Point(154, 12)
Me.txtSearchClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtSearchClient.Name = "txtSearchClient"
Me.txtSearchClient.Size = New System.Drawing.Size(313, 21)
Me.txtSearchClient.TabIndex = 27
'
'Label4
'
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(8, 42)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(100, 16)
Me.Label4.TabIndex = 21
Me.Label4.Text = "Select Client Name"
'
'btnUpdate
'
Me.btnUpdate.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnUpdate.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
Me.btnUpdate.Location = New System.Drawing.Point(569, 39)
Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUpdate.Name = "btnUpdate"
Me.btnUpdate.Size = New System.Drawing.Size(26, 21)
Me.btnUpdate.TabIndex = 19
Me.btnUpdate.UseVisualStyleBackColor = False
'
'btnClose
'
Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnClose.Location = New System.Drawing.Point(7, 12)
Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnClose.Name = "btnClose"
Me.btnClose.Size = New System.Drawing.Size(26, 21)
Me.btnClose.TabIndex = 15
Me.btnClose.UseVisualStyleBackColor = False
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.lblLedgmentID)
Me.GroupBox2.Controls.Add(Me.rdAmt)
Me.GroupBox2.Controls.Add(Me.rdEmpName)
Me.GroupBox2.Controls.Add(Me.Label11)
Me.GroupBox2.Controls.Add(Me.txtAmount)
Me.GroupBox2.Controls.Add(Me.Label10)
Me.GroupBox2.Controls.Add(Me.txtEmpName)
Me.GroupBox2.Controls.Add(Me.btnSearch)
Me.GroupBox2.Location = New System.Drawing.Point(4, 544)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(601, 48)
Me.GroupBox2.TabIndex = 61
Me.GroupBox2.TabStop = False
'
'lblLedgmentID
'
Me.lblLedgmentID.AutoSize = True
Me.lblLedgmentID.Location = New System.Drawing.Point(4, 16)
Me.lblLedgmentID.Name = "lblLedgmentID"
Me.lblLedgmentID.Size = New System.Drawing.Size(73, 16)
Me.lblLedgmentID.TabIndex = 35
Me.lblLedgmentID.Text = "Lodgemt Amt"
Me.lblLedgmentID.Visible = False
'
'rdAmt
'
Me.rdAmt.AutoSize = True
Me.rdAmt.Location = New System.Drawing.Point(21, 16)
Me.rdAmt.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdAmt.Name = "rdAmt"
Me.rdAmt.Size = New System.Drawing.Size(14, 13)
Me.rdAmt.TabIndex = 30
Me.rdAmt.TabStop = True
Me.rdAmt.UseVisualStyleBackColor = True
Me.rdAmt.Visible = False
'
'rdEmpName
'
Me.rdEmpName.AutoSize = True
Me.rdEmpName.Location = New System.Drawing.Point(372, 20)
Me.rdEmpName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.rdEmpName.Name = "rdEmpName"
Me.rdEmpName.Size = New System.Drawing.Size(14, 13)
Me.rdEmpName.TabIndex = 29
Me.rdEmpName.TabStop = True
Me.rdEmpName.UseVisualStyleBackColor = True
'
'Label11
'
Me.Label11.AutoSize = True
Me.Label11.Location = New System.Drawing.Point(13, 14)
Me.Label11.Name = "Label11"
Me.Label11.Size = New System.Drawing.Size(76, 16)
Me.Label11.TabIndex = 28
Me.Label11.Text = "Enter Amount"
Me.Label11.Visible = False
'
'txtAmount
'
Me.txtAmount.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtAmount.Location = New System.Drawing.Point(40, 14)
Me.txtAmount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtAmount.Name = "txtAmount"
Me.txtAmount.Size = New System.Drawing.Size(18, 21)
Me.txtAmount.TabIndex = 27
Me.txtAmount.Visible = False
'
'Label10
'
Me.Label10.AutoSize = True
Me.Label10.Location = New System.Drawing.Point(259, 17)
Me.Label10.Name = "Label10"
Me.Label10.Size = New System.Drawing.Size(114, 16)
Me.Label10.TabIndex = 21
Me.Label10.Text = "Enter Employer Name"
'
'txtEmpName
'
Me.txtEmpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.txtEmpName.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtEmpName.Location = New System.Drawing.Point(393, 17)
Me.txtEmpName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEmpName.Name = "txtEmpName"
Me.txtEmpName.Size = New System.Drawing.Size(175, 21)
Me.txtEmpName.TabIndex = 20
'
'btnSearch
'
Me.btnSearch.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnSearch.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnSearch.Location = New System.Drawing.Point(567, 17)
Me.btnSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnSearch.Name = "btnSearch"
Me.btnSearch.Size = New System.Drawing.Size(26, 21)
Me.btnSearch.TabIndex = 19
Me.btnSearch.UseVisualStyleBackColor = False
'
'GroupBox5
'
Me.GroupBox5.Controls.Add(Me.btnLoad)
Me.GroupBox5.Controls.Add(Me.Label2)
Me.GroupBox5.Controls.Add(Me.Label1)
Me.GroupBox5.Controls.Add(Me.txtStartDate)
Me.GroupBox5.Controls.Add(Me.txtEndDate)
Me.GroupBox5.Location = New System.Drawing.Point(4, -1)
Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Name = "GroupBox5"
Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Size = New System.Drawing.Size(601, 43)
Me.GroupBox5.TabIndex = 60
Me.GroupBox5.TabStop = False
Me.GroupBox5.Text = "Value Date"
'
'btnLoad
'
Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnLoad.Location = New System.Drawing.Point(567, 15)
Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnLoad.Name = "btnLoad"
Me.btnLoad.Size = New System.Drawing.Size(25, 20)
Me.btnLoad.TabIndex = 10
Me.btnLoad.UseVisualStyleBackColor = False
'
'Label2
'
Me.Label2.AutoSize = True
Me.Label2.Location = New System.Drawing.Point(440, 15)
Me.Label2.Name = "Label2"
Me.Label2.Size = New System.Drawing.Size(53, 16)
Me.Label2.TabIndex = 9
Me.Label2.Text = "End Date"
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(2, 15)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(61, 16)
Me.Label1.TabIndex = 8
Me.Label1.Text = "Start Date"
'
'txtStartDate
'
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(64, 15)
Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(73, 20)
Me.txtStartDate.TabIndex = 7
'
'txtEndDate
'
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(494, 15)
Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(73, 20)
Me.txtEndDate.TabIndex = 6
'
'GroupBox4
'
Me.GroupBox4.Controls.Add(Me.gridMerge)
Me.GroupBox4.Location = New System.Drawing.Point(4, 40)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(601, 505)
Me.GroupBox4.TabIndex = 59
Me.GroupBox4.TabStop = False
'
'gridMerge
'
Me.gridMerge.BackgroundColor = System.Drawing.SystemColors.Control
Me.gridMerge.BorderStyle = System.Windows.Forms.BorderStyle.None
Me.gridMerge.DataMember = ""
Me.gridMerge.HeaderForeColor = System.Drawing.SystemColors.ControlText
Me.gridMerge.Location = New System.Drawing.Point(7, 12)
Me.gridMerge.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.gridMerge.Name = "gridMerge"
Me.gridMerge.Size = New System.Drawing.Size(588, 485)
Me.gridMerge.TabIndex = 1
'
'ToolTip1
'
Me.ToolTip1.AutoPopDelay = 5000
Me.ToolTip1.InitialDelay = 200
Me.ToolTip1.IsBalloon = True
Me.ToolTip1.ReshowDelay = 100
Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
'
'frmMergeLodgment
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(610, 662)
Me.Controls.Add(Me.grpSearchClientID)
Me.Controls.Add(Me.GroupBox2)
Me.Controls.Add(Me.GroupBox5)
Me.Controls.Add(Me.GroupBox4)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.MaximizeBox = False
Me.MinimizeBox = False
Me.Name = "frmMergeLodgment"
Me.Text = "frmMergeLodgment"
Me.grpSearchClientID.ResumeLayout(False)
Me.grpSearchClientID.PerformLayout()
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox2.PerformLayout()
Me.GroupBox5.ResumeLayout(False)
Me.GroupBox5.PerformLayout()
Me.GroupBox4.ResumeLayout(False)
CType(Me.gridMerge, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents grpSearchClientID As System.Windows.Forms.GroupBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearchClient As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lblLedgmentID As System.Windows.Forms.Label
    Friend WithEvents rdAmt As System.Windows.Forms.RadioButton
    Friend WithEvents rdEmpName As System.Windows.Forms.RadioButton
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtEmpName As System.Windows.Forms.TextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents gridMerge As System.Windows.Forms.DataGrid
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
