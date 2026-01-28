<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReconsLodgments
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReconsLodgments))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel9 = New System.Windows.Forms.Panel
        Me.LodgmentViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.Panel6 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtProcessDate = New System.Windows.Forms.DateTimePicker
        Me.Splitter5 = New System.Windows.Forms.Splitter
        Me.Panel7 = New System.Windows.Forms.Panel
        Me.movementViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.Panel8 = New System.Windows.Forms.Panel
        Me.gridViewDetails = New System.Windows.Forms.DataGridView
        Me.Splitter4 = New System.Windows.Forms.Splitter
        Me.Panel5 = New System.Windows.Forms.Panel
        Me.gridViewInterest = New System.Windows.Forms.DataGridView
        Me.Splitter2 = New System.Windows.Forms.Splitter
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel
        Me.lblClientID = New System.Windows.Forms.Label
        Me.cbClients = New System.Windows.Forms.ComboBox
        Me.chkClients = New System.Windows.Forms.CheckBox
        Me.txtClientName = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.Splitter3 = New System.Windows.Forms.Splitter
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.gridViewLodgments = New System.Windows.Forms.DataGridView
        Me.btnUploadExtract = New System.Windows.Forms.Button
        Me.btnLoad = New System.Windows.Forms.Button
        Me.btnView = New System.Windows.Forms.Button
        Me.Panel1.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel8.SuspendLayout()
        CType(Me.gridViewDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        CType(Me.gridViewInterest, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.gridViewLodgments, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel9)
        Me.Panel1.Controls.Add(Me.Panel6)
        Me.Panel1.Controls.Add(Me.Splitter5)
        Me.Panel1.Controls.Add(Me.Panel7)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 417)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1174, 123)
        Me.Panel1.TabIndex = 0
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.LodgmentViewer)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel9.Location = New System.Drawing.Point(0, 26)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(588, 97)
        Me.Panel9.TabIndex = 4
        '
        'LodgmentViewer
        '
        Me.LodgmentViewer.ActiveViewIndex = -1
        Me.LodgmentViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LodgmentViewer.DisplayGroupTree = False
        Me.LodgmentViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LodgmentViewer.Location = New System.Drawing.Point(0, 0)
        Me.LodgmentViewer.Name = "LodgmentViewer"
        Me.LodgmentViewer.SelectionFormula = ""
        Me.LodgmentViewer.Size = New System.Drawing.Size(588, 97)
        Me.LodgmentViewer.TabIndex = 0
        Me.LodgmentViewer.ViewTimeSelectionFormula = ""
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.GroupBox2)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(588, 26)
        Me.Panel6.TabIndex = 3
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnView)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtProcessDate)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(588, 26)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(3, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(66, 16)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Select Date"
        '
        'txtProcessDate
        '
        Me.txtProcessDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtProcessDate.Location = New System.Drawing.Point(70, 10)
        Me.txtProcessDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtProcessDate.Name = "txtProcessDate"
        Me.txtProcessDate.Size = New System.Drawing.Size(104, 20)
        Me.txtProcessDate.TabIndex = 15
        '
        'Splitter5
        '
        Me.Splitter5.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Splitter5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Splitter5.Dock = System.Windows.Forms.DockStyle.Right
        Me.Splitter5.Location = New System.Drawing.Point(588, 0)
        Me.Splitter5.Name = "Splitter5"
        Me.Splitter5.Size = New System.Drawing.Size(3, 123)
        Me.Splitter5.TabIndex = 2
        Me.Splitter5.TabStop = False
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.movementViewer)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel7.Location = New System.Drawing.Point(591, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(583, 123)
        Me.Panel7.TabIndex = 1
        '
        'movementViewer
        '
        Me.movementViewer.ActiveViewIndex = -1
        Me.movementViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.movementViewer.DisplayGroupTree = False
        Me.movementViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.movementViewer.Location = New System.Drawing.Point(0, 0)
        Me.movementViewer.Name = "movementViewer"
        Me.movementViewer.SelectionFormula = ""
        Me.movementViewer.Size = New System.Drawing.Size(583, 123)
        Me.movementViewer.TabIndex = 0
        Me.movementViewer.ViewTimeSelectionFormula = ""
        '
        'Splitter1
        '
        Me.Splitter1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter1.Location = New System.Drawing.Point(0, 413)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(1174, 4)
        Me.Splitter1.TabIndex = 1
        Me.Splitter1.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel8)
        Me.Panel3.Controls.Add(Me.Splitter4)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Controls.Add(Me.Splitter2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel3.Location = New System.Drawing.Point(868, 0)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(306, 413)
        Me.Panel3.TabIndex = 3
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.gridViewDetails)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(3, 0)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(303, 210)
        Me.Panel8.TabIndex = 3
        '
        'gridViewDetails
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gridViewDetails.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.gridViewDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridViewDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridViewDetails.Location = New System.Drawing.Point(0, 0)
        Me.gridViewDetails.Name = "gridViewDetails"
        Me.gridViewDetails.Size = New System.Drawing.Size(303, 210)
        Me.gridViewDetails.TabIndex = 1
        '
        'Splitter4
        '
        Me.Splitter4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter4.Location = New System.Drawing.Point(3, 210)
        Me.Splitter4.Name = "Splitter4"
        Me.Splitter4.Size = New System.Drawing.Size(303, 3)
        Me.Splitter4.TabIndex = 2
        Me.Splitter4.TabStop = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.gridViewInterest)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel5.Location = New System.Drawing.Point(3, 213)
        Me.Panel5.MinimumSize = New System.Drawing.Size(0, 180)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(303, 200)
        Me.Panel5.TabIndex = 1
        '
        'gridViewInterest
        '
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gridViewInterest.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        Me.gridViewInterest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridViewInterest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridViewInterest.Location = New System.Drawing.Point(0, 0)
        Me.gridViewInterest.Name = "gridViewInterest"
        Me.gridViewInterest.Size = New System.Drawing.Size(303, 200)
        Me.gridViewInterest.TabIndex = 1
        '
        'Splitter2
        '
        Me.Splitter2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter2.Location = New System.Drawing.Point(0, 0)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(3, 413)
        Me.Splitter2.TabIndex = 0
        Me.Splitter2.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.MaximumSize = New System.Drawing.Size(0, 50)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(868, 50)
        Me.Panel2.TabIndex = 4
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnUploadExtract)
        Me.GroupBox1.Controls.Add(Me.LinkLabel1)
        Me.GroupBox1.Controls.Add(Me.lblClientID)
        Me.GroupBox1.Controls.Add(Me.cbClients)
        Me.GroupBox1.Controls.Add(Me.chkClients)
        Me.GroupBox1.Controls.Add(Me.txtClientName)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtEndDate)
        Me.GroupBox1.Controls.Add(Me.btnLoad)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtStartDate)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(868, 50)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(898, 16)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(149, 16)
        Me.LinkLabel1.TabIndex = 43
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "View Interest Per Lodgment"
        Me.LinkLabel1.Visible = False
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Location = New System.Drawing.Point(183, 26)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(14, 16)
        Me.lblClientID.TabIndex = 42
        Me.lblClientID.Text = "0"
        Me.lblClientID.Visible = False
        '
        'cbClients
        '
        Me.cbClients.FormattingEnabled = True
        Me.cbClients.Location = New System.Drawing.Point(719, 13)
        Me.cbClients.Name = "cbClients"
        Me.cbClients.Size = New System.Drawing.Size(178, 24)
        Me.cbClients.TabIndex = 41
        Me.cbClients.Visible = False
        '
        'chkClients
        '
        Me.chkClients.AutoSize = True
        Me.chkClients.Location = New System.Drawing.Point(509, 15)
        Me.chkClients.Name = "chkClients"
        Me.chkClients.Size = New System.Drawing.Size(76, 20)
        Me.chkClients.TabIndex = 40
        Me.chkClients.Text = "Search By"
        Me.chkClients.UseVisualStyleBackColor = True
        Me.chkClients.Visible = False
        '
        'txtClientName
        '
        Me.txtClientName.BackColor = System.Drawing.SystemColors.Control
        Me.txtClientName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtClientName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientName.Location = New System.Drawing.Point(591, 15)
        Me.txtClientName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtClientName.Name = "txtClientName"
        Me.txtClientName.Size = New System.Drawing.Size(122, 20)
        Me.txtClientName.TabIndex = 38
        Me.txtClientName.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(193, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 22
        Me.Label2.Text = "End Date"
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(260, 13)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(104, 20)
        Me.txtEndDate.TabIndex = 21
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(73, 14)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(104, 20)
        Me.txtStartDate.TabIndex = 18
        '
        'Splitter3
        '
        Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter3.Location = New System.Drawing.Point(0, 50)
        Me.Splitter3.Name = "Splitter3"
        Me.Splitter3.Size = New System.Drawing.Size(868, 3)
        Me.Splitter3.TabIndex = 5
        Me.Splitter3.TabStop = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.gridViewLodgments)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 53)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(868, 360)
        Me.Panel4.TabIndex = 6
        '
        'gridViewLodgments
        '
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gridViewLodgments.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.gridViewLodgments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridViewLodgments.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridViewLodgments.Location = New System.Drawing.Point(0, 0)
        Me.gridViewLodgments.Name = "gridViewLodgments"
        Me.gridViewLodgments.Size = New System.Drawing.Size(868, 360)
        Me.gridViewLodgments.TabIndex = 0
        '
        'btnUploadExtract
        '
        Me.btnUploadExtract.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUploadExtract.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUploadExtract.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUploadExtract.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn
        Me.btnUploadExtract.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUploadExtract.Location = New System.Drawing.Point(694, 11)
        Me.btnUploadExtract.Name = "btnUploadExtract"
        Me.btnUploadExtract.Size = New System.Drawing.Size(171, 23)
        Me.btnUploadExtract.TabIndex = 44
        Me.btnUploadExtract.Text = "Open Upload Extract"
        Me.btnUploadExtract.UseVisualStyleBackColor = True
        '
        'btnLoad
        '
        Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.Location = New System.Drawing.Point(370, 13)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(24, 19)
        Me.btnLoad.TabIndex = 20
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'btnView
        '
        Me.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnView.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnView.Location = New System.Drawing.Point(175, 10)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(24, 19)
        Me.btnView.TabIndex = 17
        Me.btnView.UseVisualStyleBackColor = True
        '
        'frmReconsLodgments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1174, 540)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Splitter3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MinimizeBox = False
        Me.Name = "frmReconsLodgments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lodgments Reconciliation Module"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        CType(Me.gridViewDetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        CType(Me.gridViewInterest, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        CType(Me.gridViewLodgments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkClients As System.Windows.Forms.CheckBox
    Friend WithEvents txtClientName As System.Windows.Forms.TextBox
    Friend WithEvents cbClients As System.Windows.Forms.ComboBox
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents Splitter4 As System.Windows.Forms.Splitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents gridViewLodgments As System.Windows.Forms.DataGridView
    Friend WithEvents gridViewDetails As System.Windows.Forms.DataGridView
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents LodgmentViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnView As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtProcessDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Splitter5 As System.Windows.Forms.Splitter
    Friend WithEvents movementViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents gridViewInterest As System.Windows.Forms.DataGridView
    Friend WithEvents btnUploadExtract As System.Windows.Forms.Button
End Class
