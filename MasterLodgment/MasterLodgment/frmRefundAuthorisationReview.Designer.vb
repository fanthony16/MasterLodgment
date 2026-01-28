<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRefundAuthorisationReview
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
Me.Splitter9 = New System.Windows.Forms.Splitter
Me.Panel10 = New System.Windows.Forms.Panel
Me.GroupBox6 = New System.Windows.Forms.GroupBox
Me.btnClear = New System.Windows.Forms.Button
Me.btnFind = New System.Windows.Forms.Button
Me.Panel9 = New System.Windows.Forms.Panel
Me.txtLodgmentID = New System.Windows.Forms.RichTextBox
Me.Splitter8 = New System.Windows.Forms.Splitter
Me.Panel5 = New System.Windows.Forms.Panel
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.btnUpload = New System.Windows.Forms.Button
Me.txtfilename = New System.Windows.Forms.TextBox
Me.Splitter7 = New System.Windows.Forms.Splitter
Me.Panel8 = New System.Windows.Forms.Panel
Me.GroupBox5 = New System.Windows.Forms.GroupBox
Me.btnClearSurname = New System.Windows.Forms.Button
Me.btnFindSurname = New System.Windows.Forms.Button
Me.GroupBox4 = New System.Windows.Forms.GroupBox
Me.txtSurname = New System.Windows.Forms.TextBox
Me.Splitter4 = New System.Windows.Forms.Splitter
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Splitter2 = New System.Windows.Forms.Splitter
Me.Panel4 = New System.Windows.Forms.Panel
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.btnPostApplication = New System.Windows.Forms.Button
Me.txtPView = New System.Windows.Forms.Button
Me.Splitter5 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.Panel6 = New System.Windows.Forms.Panel
Me.gridCSVRows = New System.Windows.Forms.DataGridView
Me.Splitter6 = New System.Windows.Forms.Splitter
Me.Panel7 = New System.Windows.Forms.Panel
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.cmdPEdit = New System.Windows.Forms.Button
Me.btnTagAll = New System.Windows.Forms.Button
Me.btnUnTagAll = New System.Windows.Forms.Button
Me.Splitter3 = New System.Windows.Forms.Splitter
Me.Panel3 = New System.Windows.Forms.Panel
Me.gridLodgmentSummary = New System.Windows.Forms.DataGridView
Me.lblRowCount = New System.Windows.Forms.Label
Me.Panel1.SuspendLayout()
Me.Panel10.SuspendLayout()
Me.GroupBox6.SuspendLayout()
Me.Panel9.SuspendLayout()
Me.Panel5.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.Panel8.SuspendLayout()
Me.GroupBox5.SuspendLayout()
Me.GroupBox4.SuspendLayout()
Me.Panel4.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.Panel2.SuspendLayout()
Me.Panel6.SuspendLayout()
CType(Me.gridCSVRows, System.ComponentModel.ISupportInitialize).BeginInit()
Me.Panel7.SuspendLayout()
Me.GroupBox1.SuspendLayout()
Me.Panel3.SuspendLayout()
CType(Me.gridLodgmentSummary, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'Panel1
'
Me.Panel1.Controls.Add(Me.Splitter9)
Me.Panel1.Controls.Add(Me.Panel10)
Me.Panel1.Controls.Add(Me.Panel9)
Me.Panel1.Controls.Add(Me.Splitter8)
Me.Panel1.Controls.Add(Me.Panel5)
Me.Panel1.Controls.Add(Me.Splitter7)
Me.Panel1.Controls.Add(Me.Panel8)
Me.Panel1.Controls.Add(Me.Splitter4)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
Me.Panel1.Location = New System.Drawing.Point(0, 0)
Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(203, 522)
Me.Panel1.TabIndex = 0
'
'Splitter9
'
Me.Splitter9.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter9.Location = New System.Drawing.Point(0, 235)
Me.Splitter9.Name = "Splitter9"
Me.Splitter9.Size = New System.Drawing.Size(203, 3)
Me.Splitter9.TabIndex = 8
Me.Splitter9.TabStop = False
'
'Panel10
'
Me.Panel10.Controls.Add(Me.GroupBox6)
Me.Panel10.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel10.Location = New System.Drawing.Point(0, 238)
Me.Panel10.Name = "Panel10"
Me.Panel10.Size = New System.Drawing.Size(203, 73)
Me.Panel10.TabIndex = 7
'
'GroupBox6
'
Me.GroupBox6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox6.Controls.Add(Me.btnClear)
Me.GroupBox6.Controls.Add(Me.btnFind)
Me.GroupBox6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox6.Location = New System.Drawing.Point(1, 5)
Me.GroupBox6.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox6.Name = "GroupBox6"
Me.GroupBox6.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox6.Size = New System.Drawing.Size(200, 62)
Me.GroupBox6.TabIndex = 5
Me.GroupBox6.TabStop = False
Me.GroupBox6.Text = "Search By Lodgment ID"
'
'btnClear
'
Me.btnClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnClear.BackColor = System.Drawing.SystemColors.Control
Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnClear.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnClear.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
Me.btnClear.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnClear.Location = New System.Drawing.Point(117, 25)
Me.btnClear.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnClear.Name = "btnClear"
Me.btnClear.Size = New System.Drawing.Size(74, 22)
Me.btnClear.TabIndex = 6
Me.btnClear.Text = "&Clear"
Me.btnClear.UseVisualStyleBackColor = False
'
'btnFind
'
Me.btnFind.BackColor = System.Drawing.SystemColors.Control
Me.btnFind.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFind.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnFind.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnFind.Location = New System.Drawing.Point(6, 25)
Me.btnFind.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFind.Name = "btnFind"
Me.btnFind.Size = New System.Drawing.Size(74, 22)
Me.btnFind.TabIndex = 5
Me.btnFind.Text = "&Find"
Me.btnFind.UseVisualStyleBackColor = False
'
'Panel9
'
Me.Panel9.Controls.Add(Me.txtLodgmentID)
Me.Panel9.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel9.Location = New System.Drawing.Point(0, 3)
Me.Panel9.Name = "Panel9"
Me.Panel9.Size = New System.Drawing.Size(203, 308)
Me.Panel9.TabIndex = 6
'
'txtLodgmentID
'
Me.txtLodgmentID.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtLodgmentID.Location = New System.Drawing.Point(0, 0)
Me.txtLodgmentID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtLodgmentID.Name = "txtLodgmentID"
Me.txtLodgmentID.Size = New System.Drawing.Size(203, 233)
Me.txtLodgmentID.TabIndex = 3
Me.txtLodgmentID.Text = ""
'
'Splitter8
'
Me.Splitter8.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter8.Location = New System.Drawing.Point(0, 311)
Me.Splitter8.Name = "Splitter8"
Me.Splitter8.Size = New System.Drawing.Size(203, 3)
Me.Splitter8.TabIndex = 5
Me.Splitter8.TabStop = False
'
'Panel5
'
Me.Panel5.BackColor = System.Drawing.SystemColors.Control
Me.Panel5.Controls.Add(Me.GroupBox3)
Me.Panel5.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel5.Location = New System.Drawing.Point(0, 314)
Me.Panel5.Name = "Panel5"
Me.Panel5.Size = New System.Drawing.Size(203, 80)
Me.Panel5.TabIndex = 4
'
'GroupBox3
'
Me.GroupBox3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox3.Controls.Add(Me.btnUpload)
Me.GroupBox3.Controls.Add(Me.txtfilename)
Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox3.Location = New System.Drawing.Point(6, 7)
Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox3.Size = New System.Drawing.Size(194, 66)
Me.GroupBox3.TabIndex = 3
Me.GroupBox3.TabStop = False
Me.GroupBox3.Text = "Upload File"
'
'btnUpload
'
Me.btnUpload.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnUpload.BackColor = System.Drawing.SystemColors.Control
Me.btnUpload.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUpload.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnUpload.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUpload.Image = Global.MasterLodgment.My.Resources.Resources.outicon
Me.btnUpload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnUpload.Location = New System.Drawing.Point(94, 39)
Me.btnUpload.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUpload.Name = "btnUpload"
Me.btnUpload.Size = New System.Drawing.Size(94, 22)
Me.btnUpload.TabIndex = 6
Me.btnUpload.Text = "&Upload File"
Me.btnUpload.TextAlign = System.Drawing.ContentAlignment.MiddleRight
Me.btnUpload.UseVisualStyleBackColor = False
'
'txtfilename
'
Me.txtfilename.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtfilename.Location = New System.Drawing.Point(6, 18)
Me.txtfilename.Name = "txtfilename"
Me.txtfilename.Size = New System.Drawing.Size(182, 20)
Me.txtfilename.TabIndex = 5
'
'Splitter7
'
Me.Splitter7.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter7.Location = New System.Drawing.Point(0, 394)
Me.Splitter7.Name = "Splitter7"
Me.Splitter7.Size = New System.Drawing.Size(203, 3)
Me.Splitter7.TabIndex = 3
Me.Splitter7.TabStop = False
'
'Panel8
'
Me.Panel8.Controls.Add(Me.GroupBox5)
Me.Panel8.Controls.Add(Me.GroupBox4)
Me.Panel8.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel8.Location = New System.Drawing.Point(0, 397)
Me.Panel8.Name = "Panel8"
Me.Panel8.Size = New System.Drawing.Size(203, 125)
Me.Panel8.TabIndex = 2
'
'GroupBox5
'
Me.GroupBox5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox5.Controls.Add(Me.btnClearSurname)
Me.GroupBox5.Controls.Add(Me.btnFindSurname)
Me.GroupBox5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox5.Location = New System.Drawing.Point(0, 64)
Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Name = "GroupBox5"
Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox5.Size = New System.Drawing.Size(203, 56)
Me.GroupBox5.TabIndex = 5
Me.GroupBox5.TabStop = False
Me.GroupBox5.Text = "Search Rows By Surname"
'
'btnClearSurname
'
Me.btnClearSurname.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnClearSurname.BackColor = System.Drawing.SystemColors.Control
Me.btnClearSurname.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnClearSurname.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnClearSurname.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnClearSurname.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
Me.btnClearSurname.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnClearSurname.Location = New System.Drawing.Point(120, 25)
Me.btnClearSurname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnClearSurname.Name = "btnClearSurname"
Me.btnClearSurname.Size = New System.Drawing.Size(74, 22)
Me.btnClearSurname.TabIndex = 6
Me.btnClearSurname.Text = "&Clear"
Me.btnClearSurname.UseVisualStyleBackColor = False
'
'btnFindSurname
'
Me.btnFindSurname.BackColor = System.Drawing.SystemColors.Control
Me.btnFindSurname.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnFindSurname.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnFindSurname.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnFindSurname.Image = Global.MasterLodgment.My.Resources.Resources.DISTLSTL
Me.btnFindSurname.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnFindSurname.Location = New System.Drawing.Point(6, 25)
Me.btnFindSurname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnFindSurname.Name = "btnFindSurname"
Me.btnFindSurname.Size = New System.Drawing.Size(74, 22)
Me.btnFindSurname.TabIndex = 5
Me.btnFindSurname.Text = "&Find"
Me.btnFindSurname.UseVisualStyleBackColor = False
'
'GroupBox4
'
Me.GroupBox4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox4.Controls.Add(Me.txtSurname)
Me.GroupBox4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox4.Location = New System.Drawing.Point(0, 7)
Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Name = "GroupBox4"
Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox4.Size = New System.Drawing.Size(203, 50)
Me.GroupBox4.TabIndex = 4
Me.GroupBox4.TabStop = False
Me.GroupBox4.Text = "Enter Surname"
'
'txtSurname
'
Me.txtSurname.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtSurname.Location = New System.Drawing.Point(6, 20)
Me.txtSurname.Name = "txtSurname"
Me.txtSurname.Size = New System.Drawing.Size(190, 20)
Me.txtSurname.TabIndex = 4
'
'Splitter4
'
Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter4.Location = New System.Drawing.Point(0, 0)
Me.Splitter4.Name = "Splitter4"
Me.Splitter4.Size = New System.Drawing.Size(203, 3)
Me.Splitter4.TabIndex = 1
Me.Splitter4.TabStop = False
'
'Splitter1
'
Me.Splitter1.Location = New System.Drawing.Point(203, 0)
Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(3, 522)
Me.Splitter1.TabIndex = 1
Me.Splitter1.TabStop = False
'
'Splitter2
'
Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter2.Location = New System.Drawing.Point(206, 310)
Me.Splitter2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter2.Name = "Splitter2"
Me.Splitter2.Size = New System.Drawing.Size(808, 4)
Me.Splitter2.TabIndex = 3
Me.Splitter2.TabStop = False
'
'Panel4
'
Me.Panel4.BackColor = System.Drawing.SystemColors.Control
Me.Panel4.Controls.Add(Me.GroupBox2)
Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel4.Location = New System.Drawing.Point(206, 447)
Me.Panel4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel4.Name = "Panel4"
Me.Panel4.Size = New System.Drawing.Size(808, 75)
Me.Panel4.TabIndex = 6
'
'GroupBox2
'
Me.GroupBox2.Controls.Add(Me.btnPostApplication)
Me.GroupBox2.Controls.Add(Me.txtPView)
Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(808, 75)
Me.GroupBox2.TabIndex = 1
Me.GroupBox2.TabStop = False
'
'btnPostApplication
'
Me.btnPostApplication.BackColor = System.Drawing.SystemColors.ControlLightLight
Me.btnPostApplication.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnPostApplication.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnPostApplication.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnPostApplication.Image = Global.MasterLodgment.My.Resources.Resources.getapprovalicon
Me.btnPostApplication.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnPostApplication.Location = New System.Drawing.Point(6, 27)
Me.btnPostApplication.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnPostApplication.Name = "btnPostApplication"
Me.btnPostApplication.Size = New System.Drawing.Size(170, 26)
Me.btnPostApplication.TabIndex = 5
Me.btnPostApplication.Text = "&Post Application"
Me.btnPostApplication.UseVisualStyleBackColor = False
'
'txtPView
'
Me.txtPView.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtPView.BackColor = System.Drawing.SystemColors.Control
Me.txtPView.Cursor = System.Windows.Forms.Cursors.Hand
Me.txtPView.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.txtPView.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.txtPView.Image = Global.MasterLodgment.My.Resources.Resources.viewiconn1
Me.txtPView.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.txtPView.Location = New System.Drawing.Point(636, 27)
Me.txtPView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtPView.Name = "txtPView"
Me.txtPView.Size = New System.Drawing.Size(160, 26)
Me.txtPView.TabIndex = 4
Me.txtPView.Text = "&View Application"
Me.txtPView.UseVisualStyleBackColor = False
'
'Splitter5
'
Me.Splitter5.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter5.Location = New System.Drawing.Point(0, 0)
Me.Splitter5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter5.Name = "Splitter5"
Me.Splitter5.Size = New System.Drawing.Size(808, 4)
Me.Splitter5.TabIndex = 5
Me.Splitter5.TabStop = False
'
'Panel2
'
Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaption
Me.Panel2.Controls.Add(Me.Panel6)
Me.Panel2.Controls.Add(Me.Splitter6)
Me.Panel2.Controls.Add(Me.Panel7)
Me.Panel2.Controls.Add(Me.Splitter5)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel2.Location = New System.Drawing.Point(206, 0)
Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(808, 310)
Me.Panel2.TabIndex = 2
'
'Panel6
'
Me.Panel6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Panel6.BackColor = System.Drawing.SystemColors.ButtonFace
Me.Panel6.Controls.Add(Me.gridCSVRows)
Me.Panel6.Location = New System.Drawing.Point(-3, 3)
Me.Panel6.Name = "Panel6"
Me.Panel6.Size = New System.Drawing.Size(811, 237)
Me.Panel6.TabIndex = 9
'
'gridCSVRows
'
Me.gridCSVRows.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridCSVRows.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridCSVRows.Location = New System.Drawing.Point(0, 0)
Me.gridCSVRows.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.gridCSVRows.Name = "gridCSVRows"
Me.gridCSVRows.Size = New System.Drawing.Size(811, 237)
Me.gridCSVRows.TabIndex = 2
'
'Splitter6
'
Me.Splitter6.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter6.Location = New System.Drawing.Point(0, 237)
Me.Splitter6.Name = "Splitter6"
Me.Splitter6.Size = New System.Drawing.Size(808, 3)
Me.Splitter6.TabIndex = 8
Me.Splitter6.TabStop = False
'
'Panel7
'
Me.Panel7.BackColor = System.Drawing.SystemColors.Control
Me.Panel7.Controls.Add(Me.GroupBox1)
Me.Panel7.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel7.Location = New System.Drawing.Point(0, 240)
Me.Panel7.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel7.Name = "Panel7"
Me.Panel7.Size = New System.Drawing.Size(808, 70)
Me.Panel7.TabIndex = 7
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.lblRowCount)
Me.GroupBox1.Controls.Add(Me.cmdPEdit)
Me.GroupBox1.Controls.Add(Me.btnTagAll)
Me.GroupBox1.Controls.Add(Me.btnUnTagAll)
Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(808, 70)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'cmdPEdit
'
Me.cmdPEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.cmdPEdit.BackColor = System.Drawing.SystemColors.Control
Me.cmdPEdit.Cursor = System.Windows.Forms.Cursors.Hand
Me.cmdPEdit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.cmdPEdit.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.cmdPEdit.Image = Global.MasterLodgment.My.Resources.Resources._118677_matte_grey_square_icon_arrows_arrow_circle_refresh
Me.cmdPEdit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.cmdPEdit.Location = New System.Drawing.Point(613, 25)
Me.cmdPEdit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cmdPEdit.Name = "cmdPEdit"
Me.cmdPEdit.Size = New System.Drawing.Size(189, 32)
Me.cmdPEdit.TabIndex = 6
Me.cmdPEdit.Text = "&Refresh Summary By ID"
Me.cmdPEdit.UseVisualStyleBackColor = False
'
'btnTagAll
'
Me.btnTagAll.BackColor = System.Drawing.SystemColors.Control
Me.btnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnTagAll.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
Me.btnTagAll.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnTagAll.Location = New System.Drawing.Point(6, 30)
Me.btnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnTagAll.Name = "btnTagAll"
Me.btnTagAll.Size = New System.Drawing.Size(84, 22)
Me.btnTagAll.TabIndex = 4
Me.btnTagAll.Text = "&Tag All"
Me.btnTagAll.UseVisualStyleBackColor = False
'
'btnUnTagAll
'
Me.btnUnTagAll.BackColor = System.Drawing.SystemColors.Control
Me.btnUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
Me.btnUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
Me.btnUnTagAll.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.btnUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
Me.btnUnTagAll.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
Me.btnUnTagAll.Location = New System.Drawing.Point(98, 30)
Me.btnUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnUnTagAll.Name = "btnUnTagAll"
Me.btnUnTagAll.Size = New System.Drawing.Size(100, 22)
Me.btnUnTagAll.TabIndex = 3
Me.btnUnTagAll.Text = "&Un-Tag All"
Me.btnUnTagAll.UseVisualStyleBackColor = False
'
'Splitter3
'
Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter3.Location = New System.Drawing.Point(206, 444)
Me.Splitter3.Name = "Splitter3"
Me.Splitter3.Size = New System.Drawing.Size(808, 3)
Me.Splitter3.TabIndex = 7
Me.Splitter3.TabStop = False
'
'Panel3
'
Me.Panel3.BackColor = System.Drawing.SystemColors.Control
Me.Panel3.Controls.Add(Me.gridLodgmentSummary)
Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel3.Location = New System.Drawing.Point(206, 314)
Me.Panel3.Name = "Panel3"
Me.Panel3.Size = New System.Drawing.Size(808, 130)
Me.Panel3.TabIndex = 8
'
'gridLodgmentSummary
'
Me.gridLodgmentSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
Me.gridLodgmentSummary.Dock = System.Windows.Forms.DockStyle.Fill
Me.gridLodgmentSummary.Location = New System.Drawing.Point(0, 0)
Me.gridLodgmentSummary.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.gridLodgmentSummary.Name = "gridLodgmentSummary"
Me.gridLodgmentSummary.Size = New System.Drawing.Size(808, 130)
Me.gridLodgmentSummary.TabIndex = 3
'
'lblRowCount
'
Me.lblRowCount.AutoSize = True
Me.lblRowCount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.lblRowCount.Location = New System.Drawing.Point(220, 31)
Me.lblRowCount.Name = "lblRowCount"
Me.lblRowCount.Size = New System.Drawing.Size(12, 16)
Me.lblRowCount.TabIndex = 7
Me.lblRowCount.Text = "."
'
'frmRefundAuthorisationReview
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1014, 522)
Me.Controls.Add(Me.Panel3)
Me.Controls.Add(Me.Splitter3)
Me.Controls.Add(Me.Panel4)
Me.Controls.Add(Me.Splitter2)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmRefundAuthorisationReview"
Me.Text = "frmRefundAuthorisationReview"
Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
Me.Panel1.ResumeLayout(False)
Me.Panel10.ResumeLayout(False)
Me.GroupBox6.ResumeLayout(False)
Me.Panel9.ResumeLayout(False)
Me.Panel5.ResumeLayout(False)
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.Panel8.ResumeLayout(False)
Me.GroupBox5.ResumeLayout(False)
Me.GroupBox4.ResumeLayout(False)
Me.GroupBox4.PerformLayout()
Me.Panel4.ResumeLayout(False)
Me.GroupBox2.ResumeLayout(False)
Me.Panel2.ResumeLayout(False)
Me.Panel6.ResumeLayout(False)
CType(Me.gridCSVRows, System.ComponentModel.ISupportInitialize).EndInit()
Me.Panel7.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.Panel3.ResumeLayout(False)
CType(Me.gridLodgmentSummary, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Splitter5 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Splitter6 As System.Windows.Forms.Splitter
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdPEdit As System.Windows.Forms.Button
    Friend WithEvents btnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnUnTagAll As System.Windows.Forms.Button
    Friend WithEvents gridCSVRows As System.Windows.Forms.DataGridView
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnPostApplication As System.Windows.Forms.Button
    Friend WithEvents txtPView As System.Windows.Forms.Button
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents gridLodgmentSummary As System.Windows.Forms.DataGridView
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents Splitter4 As System.Windows.Forms.Splitter
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClearSurname As System.Windows.Forms.Button
    Friend WithEvents btnFindSurname As System.Windows.Forms.Button
    Friend WithEvents txtSurname As System.Windows.Forms.TextBox
    Friend WithEvents Splitter7 As System.Windows.Forms.Splitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents Splitter8 As System.Windows.Forms.Splitter
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnUpload As System.Windows.Forms.Button
    Friend WithEvents txtfilename As System.Windows.Forms.TextBox
    Friend WithEvents txtLodgmentID As System.Windows.Forms.RichTextBox
    Friend WithEvents Splitter9 As System.Windows.Forms.Splitter
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents lblRowCount As System.Windows.Forms.Label
End Class
