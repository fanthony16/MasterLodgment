<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTelethronAdmin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTelethronAdmin))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.cbCategory = New System.Windows.Forms.ComboBox
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.btnFind = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.cbCallStatus = New System.Windows.Forms.ComboBox
        Me.cbAgents = New System.Windows.Forms.ComboBox
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel7 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.tellReportViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.Splitter5 = New System.Windows.Forms.Splitter
        Me.Panel6 = New System.Windows.Forms.Panel
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.gridCalls = New System.Windows.Forms.DataGrid
        Me.TabPage3 = New System.Windows.Forms.TabPage
        Me.lblComplaints = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.gridCallLocation = New System.Windows.Forms.DataGrid
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.gridAgentSummary = New System.Windows.Forms.DataGrid
        Me.TabPage4 = New System.Windows.Forms.TabPage
        Me.gridCallBack = New System.Windows.Forms.DataGrid
        Me.TabPage5 = New System.Windows.Forms.TabPage
        Me.btnRelease = New System.Windows.Forms.Button
        Me.lblPIN = New System.Windows.Forms.Label
        Me.gridCallDelay = New System.Windows.Forms.DataGrid
        Me.TabPage6 = New System.Windows.Forms.TabPage
        Me.gridRequestSummary = New System.Windows.Forms.DataGrid
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Splitter2 = New System.Windows.Forms.Splitter
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.gridComplaints = New System.Windows.Forms.DataGrid
        Me.Splitter3 = New System.Windows.Forms.Splitter
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.gridComments = New System.Windows.Forms.DataGrid
        Me.Splitter4 = New System.Windows.Forms.Splitter
        Me.Panel5 = New System.Windows.Forms.Panel
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.gridUpdateRequest = New System.Windows.Forms.DataGrid
        Me.lnkSave1 = New System.Windows.Forms.LinkLabel
        Me.lnkSave3 = New System.Windows.Forms.LinkLabel
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.gridCalls, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        CType(Me.gridCallLocation, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.gridAgentSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage4.SuspendLayout()
        CType(Me.gridCallBack, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage5.SuspendLayout()
        CType(Me.gridCallDelay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage6.SuspendLayout()
        CType(Me.gridRequestSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.gridComplaints, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.gridComments, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.gridUpdateRequest, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.MaximumSize = New System.Drawing.Size(0, 50)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(905, 50)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtEndDate)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.cbCategory)
        Me.GroupBox1.Controls.Add(Me.txtStartDate)
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cbCallStatus)
        Me.GroupBox1.Controls.Add(Me.cbAgents)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.MaximumSize = New System.Drawing.Size(0, 50)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(905, 50)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(768, 15)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(82, 20)
        Me.txtEndDate.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(606, 15)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 16)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Call Date"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(391, 15)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 16)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "Other Category"
        '
        'cbCategory
        '
        Me.cbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbCategory.FormattingEnabled = True
        Me.cbCategory.Items.AddRange(New Object() {"SATISFIED", "DISSATISFIED", "IRATE", "INDIFFERENT", "LANGUAGE BARRIER", "RINGING NO RESPONSE", "TEMPORARILY INACCESSIBLE", "WRONG PARTY ANSWERED", "ALL"})
        Me.cbCategory.Location = New System.Drawing.Point(479, 15)
        Me.cbCategory.Name = "cbCategory"
        Me.cbCategory.Size = New System.Drawing.Size(121, 24)
        Me.cbCategory.TabIndex = 2
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(664, 15)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(82, 20)
        Me.txtStartDate.TabIndex = 3
        '
        'btnFind
        '
        Me.btnFind.Location = New System.Drawing.Point(856, 15)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(37, 23)
        Me.btnFind.TabIndex = 5
        Me.btnFind.Text = "Find"
        Me.btnFind.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(203, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Call Status"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Agent Name"
        '
        'cbCallStatus
        '
        Me.cbCallStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbCallStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbCallStatus.FormattingEnabled = True
        Me.cbCallStatus.Items.AddRange(New Object() {"Dropped", "Out Of coverage", "Switched Off", "Invalid Number", "Number Busy", "Valid", "ALL"})
        Me.cbCallStatus.Location = New System.Drawing.Point(264, 15)
        Me.cbCallStatus.Name = "cbCallStatus"
        Me.cbCallStatus.Size = New System.Drawing.Size(121, 24)
        Me.cbCallStatus.TabIndex = 1
        '
        'cbAgents
        '
        Me.cbAgents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbAgents.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbAgents.FormattingEnabled = True
        Me.cbAgents.Location = New System.Drawing.Point(74, 15)
        Me.cbAgents.Name = "cbAgents"
        Me.cbAgents.Size = New System.Drawing.Size(121, 24)
        Me.cbAgents.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel7)
        Me.Panel2.Controls.Add(Me.Splitter5)
        Me.Panel2.Controls.Add(Me.Panel6)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(0, 50)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(500, 461)
        Me.Panel2.TabIndex = 1
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.GroupBox2)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel7.Location = New System.Drawing.Point(0, 203)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(500, 258)
        Me.Panel7.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.tellReportViewer)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(500, 258)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Call Statistics"
        '
        'tellReportViewer
        '
        Me.tellReportViewer.ActiveViewIndex = -1
        Me.tellReportViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tellReportViewer.DisplayGroupTree = False
        Me.tellReportViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tellReportViewer.Location = New System.Drawing.Point(3, 16)
        Me.tellReportViewer.Name = "tellReportViewer"
        Me.tellReportViewer.SelectionFormula = ""
        Me.tellReportViewer.Size = New System.Drawing.Size(494, 239)
        Me.tellReportViewer.TabIndex = 0
        Me.tellReportViewer.ViewTimeSelectionFormula = ""
        '
        'Splitter5
        '
        Me.Splitter5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter5.Location = New System.Drawing.Point(0, 200)
        Me.Splitter5.Name = "Splitter5"
        Me.Splitter5.Size = New System.Drawing.Size(500, 3)
        Me.Splitter5.TabIndex = 1
        Me.Splitter5.TabStop = False
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.TabControl1)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(500, 200)
        Me.Panel6.TabIndex = 0
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage5)
        Me.TabControl1.Controls.Add(Me.TabPage6)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(500, 200)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.lnkSave1)
        Me.TabPage1.Controls.Add(Me.gridCalls)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(492, 171)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "All Call Details"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'gridCalls
        '
        Me.gridCalls.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridCalls.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridCalls.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCalls.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCalls.DataMember = ""
        Me.gridCalls.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCalls.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCalls.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridCalls.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCalls.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridCalls.Location = New System.Drawing.Point(3, 3)
        Me.gridCalls.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridCalls.Name = "gridCalls"
        Me.gridCalls.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCalls.Size = New System.Drawing.Size(486, 165)
        Me.gridCalls.TabIndex = 4
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.lblComplaints)
        Me.TabPage3.Controls.Add(Me.Label5)
        Me.TabPage3.Controls.Add(Me.gridCallLocation)
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(492, 171)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Summary By Location"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'lblComplaints
        '
        Me.lblComplaints.AutoSize = True
        Me.lblComplaints.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblComplaints.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblComplaints.Location = New System.Drawing.Point(121, 4)
        Me.lblComplaints.Name = "lblComplaints"
        Me.lblComplaints.Size = New System.Drawing.Size(12, 16)
        Me.lblComplaints.TabIndex = 9
        Me.lblComplaints.Text = "."
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(4, 4)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(114, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Total Complaints is :"
        '
        'gridCallLocation
        '
        Me.gridCallLocation.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridCallLocation.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridCallLocation.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallLocation.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCallLocation.DataMember = ""
        Me.gridCallLocation.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCallLocation.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallLocation.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridCallLocation.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallLocation.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridCallLocation.Location = New System.Drawing.Point(3, 3)
        Me.gridCallLocation.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridCallLocation.Name = "gridCallLocation"
        Me.gridCallLocation.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCallLocation.Size = New System.Drawing.Size(486, 165)
        Me.gridCallLocation.TabIndex = 5
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.lnkSave3)
        Me.TabPage2.Controls.Add(Me.gridAgentSummary)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(492, 171)
        Me.TabPage2.TabIndex = 3
        Me.TabPage2.Text = "Summary By Agents"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'gridAgentSummary
        '
        Me.gridAgentSummary.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridAgentSummary.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridAgentSummary.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridAgentSummary.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridAgentSummary.DataMember = ""
        Me.gridAgentSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridAgentSummary.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridAgentSummary.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridAgentSummary.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridAgentSummary.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridAgentSummary.Location = New System.Drawing.Point(3, 3)
        Me.gridAgentSummary.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridAgentSummary.Name = "gridAgentSummary"
        Me.gridAgentSummary.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridAgentSummary.Size = New System.Drawing.Size(486, 165)
        Me.gridAgentSummary.TabIndex = 6
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.gridCallBack)
        Me.TabPage4.Location = New System.Drawing.Point(4, 25)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(492, 171)
        Me.TabPage4.TabIndex = 4
        Me.TabPage4.Text = "Call Back List"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'gridCallBack
        '
        Me.gridCallBack.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridCallBack.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridCallBack.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallBack.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCallBack.DataMember = ""
        Me.gridCallBack.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCallBack.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallBack.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridCallBack.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallBack.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridCallBack.Location = New System.Drawing.Point(3, 3)
        Me.gridCallBack.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridCallBack.Name = "gridCallBack"
        Me.gridCallBack.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCallBack.Size = New System.Drawing.Size(486, 165)
        Me.gridCallBack.TabIndex = 9
        '
        'TabPage5
        '
        Me.TabPage5.Controls.Add(Me.btnRelease)
        Me.TabPage5.Controls.Add(Me.lblPIN)
        Me.TabPage5.Controls.Add(Me.gridCallDelay)
        Me.TabPage5.Location = New System.Drawing.Point(4, 25)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(492, 171)
        Me.TabPage5.TabIndex = 5
        Me.TabPage5.Text = "Delayed Call List"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'btnRelease
        '
        Me.btnRelease.Location = New System.Drawing.Point(3, 3)
        Me.btnRelease.Name = "btnRelease"
        Me.btnRelease.Size = New System.Drawing.Size(53, 20)
        Me.btnRelease.TabIndex = 10
        Me.btnRelease.Text = "Release"
        Me.btnRelease.UseVisualStyleBackColor = True
        '
        'lblPIN
        '
        Me.lblPIN.AutoSize = True
        Me.lblPIN.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lblPIN.Location = New System.Drawing.Point(299, 3)
        Me.lblPIN.Name = "lblPIN"
        Me.lblPIN.Size = New System.Drawing.Size(40, 16)
        Me.lblPIN.TabIndex = 9
        Me.lblPIN.Text = "Label6"
        Me.lblPIN.Visible = False
        '
        'gridCallDelay
        '
        Me.gridCallDelay.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridCallDelay.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridCallDelay.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallDelay.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCallDelay.DataMember = ""
        Me.gridCallDelay.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCallDelay.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallDelay.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridCallDelay.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridCallDelay.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridCallDelay.Location = New System.Drawing.Point(3, 3)
        Me.gridCallDelay.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridCallDelay.Name = "gridCallDelay"
        Me.gridCallDelay.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridCallDelay.Size = New System.Drawing.Size(486, 165)
        Me.gridCallDelay.TabIndex = 8
        '
        'TabPage6
        '
        Me.TabPage6.Controls.Add(Me.gridRequestSummary)
        Me.TabPage6.Location = New System.Drawing.Point(4, 25)
        Me.TabPage6.Name = "TabPage6"
        Me.TabPage6.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage6.Size = New System.Drawing.Size(492, 171)
        Me.TabPage6.TabIndex = 6
        Me.TabPage6.Text = "Request Summary"
        Me.TabPage6.UseVisualStyleBackColor = True
        '
        'gridRequestSummary
        '
        Me.gridRequestSummary.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridRequestSummary.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridRequestSummary.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridRequestSummary.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridRequestSummary.DataMember = ""
        Me.gridRequestSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridRequestSummary.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridRequestSummary.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridRequestSummary.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridRequestSummary.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridRequestSummary.Location = New System.Drawing.Point(3, 3)
        Me.gridRequestSummary.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridRequestSummary.Name = "gridRequestSummary"
        Me.gridRequestSummary.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridRequestSummary.Size = New System.Drawing.Size(486, 165)
        Me.gridRequestSummary.TabIndex = 10
        '
        'Splitter1
        '
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter1.Location = New System.Drawing.Point(500, 50)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(405, 3)
        Me.Splitter1.TabIndex = 2
        Me.Splitter1.TabStop = False
        '
        'Splitter2
        '
        Me.Splitter2.Location = New System.Drawing.Point(500, 53)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(3, 458)
        Me.Splitter2.TabIndex = 3
        Me.Splitter2.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.GroupBox3)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(503, 53)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(402, 100)
        Me.Panel3.TabIndex = 4
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.gridComplaints)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(402, 100)
        Me.GroupBox3.TabIndex = 0
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Complaints"
        '
        'gridComplaints
        '
        Me.gridComplaints.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridComplaints.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridComplaints.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridComplaints.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridComplaints.DataMember = ""
        Me.gridComplaints.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridComplaints.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridComplaints.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridComplaints.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridComplaints.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridComplaints.Location = New System.Drawing.Point(3, 16)
        Me.gridComplaints.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridComplaints.Name = "gridComplaints"
        Me.gridComplaints.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridComplaints.Size = New System.Drawing.Size(396, 81)
        Me.gridComplaints.TabIndex = 3
        '
        'Splitter3
        '
        Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter3.Location = New System.Drawing.Point(503, 153)
        Me.Splitter3.Name = "Splitter3"
        Me.Splitter3.Size = New System.Drawing.Size(402, 3)
        Me.Splitter3.TabIndex = 5
        Me.Splitter3.TabStop = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.GroupBox4)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(503, 156)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(402, 100)
        Me.Panel4.TabIndex = 6
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.gridComments)
        Me.GroupBox4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox4.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(402, 100)
        Me.GroupBox4.TabIndex = 0
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "General Comments"
        '
        'gridComments
        '
        Me.gridComments.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridComments.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridComments.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridComments.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridComments.DataMember = ""
        Me.gridComments.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridComments.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridComments.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridComments.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridComments.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridComments.Location = New System.Drawing.Point(3, 16)
        Me.gridComments.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridComments.Name = "gridComments"
        Me.gridComments.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridComments.Size = New System.Drawing.Size(396, 81)
        Me.gridComments.TabIndex = 4
        '
        'Splitter4
        '
        Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter4.Location = New System.Drawing.Point(503, 256)
        Me.Splitter4.Name = "Splitter4"
        Me.Splitter4.Size = New System.Drawing.Size(402, 3)
        Me.Splitter4.TabIndex = 7
        Me.Splitter4.TabStop = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.GroupBox5)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(503, 259)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(402, 252)
        Me.Panel5.TabIndex = 8
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.gridUpdateRequest)
        Me.GroupBox5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox5.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(402, 252)
        Me.GroupBox5.TabIndex = 1
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Data Update Request"
        '
        'gridUpdateRequest
        '
        Me.gridUpdateRequest.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridUpdateRequest.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridUpdateRequest.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridUpdateRequest.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridUpdateRequest.DataMember = ""
        Me.gridUpdateRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridUpdateRequest.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridUpdateRequest.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridUpdateRequest.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridUpdateRequest.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridUpdateRequest.Location = New System.Drawing.Point(3, 16)
        Me.gridUpdateRequest.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridUpdateRequest.Name = "gridUpdateRequest"
        Me.gridUpdateRequest.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridUpdateRequest.Size = New System.Drawing.Size(396, 233)
        Me.gridUpdateRequest.TabIndex = 5
        '
        'lnkSave1
        '
        Me.lnkSave1.AutoSize = True
        Me.lnkSave1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lnkSave1.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkSave1.Location = New System.Drawing.Point(425, 3)
        Me.lnkSave1.Name = "lnkSave1"
        Me.lnkSave1.Size = New System.Drawing.Size(63, 15)
        Me.lnkSave1.TabIndex = 5
        Me.lnkSave1.TabStop = True
        Me.lnkSave1.Text = "Save To File"
        '
        'lnkSave3
        '
        Me.lnkSave3.AutoSize = True
        Me.lnkSave3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lnkSave3.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkSave3.Location = New System.Drawing.Point(423, 3)
        Me.lnkSave3.Name = "lnkSave3"
        Me.lnkSave3.Size = New System.Drawing.Size(63, 15)
        Me.lnkSave3.TabIndex = 7
        Me.lnkSave3.TabStop = True
        Me.lnkSave3.Text = "Save To File"
        '
        'frmTelethronAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(905, 511)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Splitter4)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Splitter3)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Splitter2)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmTelethronAdmin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmTelethronAdmin"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.gridCalls, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        CType(Me.gridCallLocation, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.gridAgentSummary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage4.ResumeLayout(False)
        CType(Me.gridCallBack, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        CType(Me.gridCallDelay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage6.ResumeLayout(False)
        CType(Me.gridRequestSummary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.gridComplaints, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.gridComments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        CType(Me.gridUpdateRequest, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cbCallStatus As System.Windows.Forms.ComboBox
    Friend WithEvents cbAgents As System.Windows.Forms.ComboBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbCategory As System.Windows.Forms.ComboBox
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Splitter4 As System.Windows.Forms.Splitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents gridComplaints As System.Windows.Forms.DataGrid
    Friend WithEvents gridComments As System.Windows.Forms.DataGrid
    Friend WithEvents gridUpdateRequest As System.Windows.Forms.DataGrid
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Splitter5 As System.Windows.Forms.Splitter
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents tellReportViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents gridCalls As System.Windows.Forms.DataGrid
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents gridCallLocation As System.Windows.Forms.DataGrid
    Friend WithEvents lblComplaints As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents gridAgentSummary As System.Windows.Forms.DataGrid
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage5 As System.Windows.Forms.TabPage
    Friend WithEvents gridCallDelay As System.Windows.Forms.DataGrid
    Friend WithEvents lblPIN As System.Windows.Forms.Label
    Friend WithEvents btnRelease As System.Windows.Forms.Button
    Friend WithEvents gridCallBack As System.Windows.Forms.DataGrid
    Friend WithEvents TabPage6 As System.Windows.Forms.TabPage
    Friend WithEvents gridRequestSummary As System.Windows.Forms.DataGrid
    Friend WithEvents lnkSave1 As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkSave3 As System.Windows.Forms.LinkLabel
End Class
