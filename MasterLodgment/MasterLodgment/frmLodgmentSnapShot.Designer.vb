<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgmentSnapShot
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLodgmentSnapShot))
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.rdAmount = New System.Windows.Forms.RadioButton
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.rdClient = New System.Windows.Forms.RadioButton
        Me.Button4 = New System.Windows.Forms.Button
        Me.rdDate = New System.Windows.Forms.RadioButton
        Me.Button5 = New System.Windows.Forms.Button
        Me.btnSearch = New System.Windows.Forms.Button
        Me.txtAmount = New System.Windows.Forms.TextBox
        Me.txtClientName = New System.Windows.Forms.TextBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
        Me.Splitter3 = New System.Windows.Forms.Splitter
        Me.TreeView1 = New System.Windows.Forms.TreeView
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel7 = New System.Windows.Forms.Panel
        Me.LodgmentTabControl = New System.Windows.Forms.TabControl
        Me.tabForUpdate = New System.Windows.Forms.TabPage
        Me.lbUpdateSelected = New System.Windows.Forms.Label
        Me.btnFind = New System.Windows.Forms.Button
        Me.btnUploadCSV = New System.Windows.Forms.Button
        Me.btnFAD = New System.Windows.Forms.Button
        Me.btnAccount = New System.Windows.Forms.Button
        Me.btnVerification = New System.Windows.Forms.Button
        Me.btnCSD = New System.Windows.Forms.Button
        Me.gridLodgment = New System.Windows.Forms.DataGrid
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuCSV = New System.Windows.Forms.ToolStripMenuItem
        Me.mnuSchedule = New System.Windows.Forms.ToolStripMenuItem
        Me.mnuFAD = New System.Windows.Forms.ToolStripMenuItem
        Me.mnuFIN = New System.Windows.Forms.ToolStripMenuItem
        Me.TabForMapping = New System.Windows.Forms.TabPage
        Me.lbMapSelected = New System.Windows.Forms.Label
        Me.btnSearchMapping = New System.Windows.Forms.Button
        Me.lblClientID = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtSearchClient = New System.Windows.Forms.TextBox
        Me.Button1 = New System.Windows.Forms.Button
        Me.cbEmployer = New System.Windows.Forms.ComboBox
        Me.gridMapLodgement = New System.Windows.Forms.DataGrid
        Me.btnMap = New System.Windows.Forms.Button
        Me.tabForMerging = New System.Windows.Forms.TabPage
        Me.lblMergeClientID = New System.Windows.Forms.Label
        Me.btnSearchMerge = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtSearchClientMerger = New System.Windows.Forms.TextBox
        Me.Button3 = New System.Windows.Forms.Button
        Me.cbClients = New System.Windows.Forms.ComboBox
        Me.btnMerger = New System.Windows.Forms.Button
        Me.gridMergeLodgement = New System.Windows.Forms.DataGrid
        Me.Panel6 = New System.Windows.Forms.Panel
        Me.txttotal = New System.Windows.Forms.Label
        Me.gridDetails = New System.Windows.Forms.DataGrid
        Me.Splitter4 = New System.Windows.Forms.Splitter
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.Splitter2 = New System.Windows.Forms.Splitter
        Me.ListView1 = New System.Windows.Forms.ListView
        Me.Panel5 = New System.Windows.Forms.Panel
        Me.DataGrid1 = New System.Windows.Forms.DataGrid
        Me.lbMergeSelected = New System.Windows.Forms.Label
        Me.Panel2.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.LodgmentTabControl.SuspendLayout()
        Me.tabForUpdate.SuspendLayout()
        CType(Me.gridLodgment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.TabForMapping.SuspendLayout()
        CType(Me.gridMapLodgement, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabForMerging.SuspendLayout()
        CType(Me.gridMergeLodgement, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        CType(Me.gridDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel4)
        Me.Panel2.Controls.Add(Me.Splitter3)
        Me.Panel2.Controls.Add(Me.TreeView1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(212, 534)
        Me.Panel2.TabIndex = 8
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.rdAmount)
        Me.Panel4.Controls.Add(Me.rdClient)
        Me.Panel4.Controls.Add(Me.Button4)
        Me.Panel4.Controls.Add(Me.rdDate)
        Me.Panel4.Controls.Add(Me.Button5)
        Me.Panel4.Controls.Add(Me.btnSearch)
        Me.Panel4.Controls.Add(Me.txtAmount)
        Me.Panel4.Controls.Add(Me.txtClientName)
        Me.Panel4.Controls.Add(Me.GroupBox3)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(212, 135)
        Me.Panel4.TabIndex = 14
        '
        'rdAmount
        '
        Me.rdAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rdAmount.AutoSize = True
        Me.rdAmount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdAmount.ImageIndex = 11
        Me.rdAmount.ImageList = Me.ImageList1
        Me.rdAmount.Location = New System.Drawing.Point(170, 113)
        Me.rdAmount.Name = "rdAmount"
        Me.rdAmount.Size = New System.Drawing.Size(29, 16)
        Me.rdAmount.TabIndex = 26
        Me.rdAmount.TabStop = True
        Me.rdAmount.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "DISTLSTL.ICO")
        Me.ImageList1.Images.SetKeyName(1, "imagesCAK479EX.jpg")
        Me.ImageList1.Images.SetKeyName(2, "msnms.ico")
        Me.ImageList1.Images.SetKeyName(3, "OOFL.ICO")
        Me.ImageList1.Images.SetKeyName(4, "approvalicon.jpg")
        Me.ImageList1.Images.SetKeyName(5, "BINOCULR.ICO")
        Me.ImageList1.Images.SetKeyName(6, "saveicon.jpg")
        Me.ImageList1.Images.SetKeyName(7, "viewiconn.jpg")
        Me.ImageList1.Images.SetKeyName(8, "Calc.ico")
        Me.ImageList1.Images.SetKeyName(9, "icon.png")
        Me.ImageList1.Images.SetKeyName(10, "Customer.ico")
        Me.ImageList1.Images.SetKeyName(11, "$.ico")
        '
        'rdClient
        '
        Me.rdClient.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rdClient.AutoSize = True
        Me.rdClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdClient.ImageIndex = 0
        Me.rdClient.ImageList = Me.ImageList1
        Me.rdClient.Location = New System.Drawing.Point(110, 113)
        Me.rdClient.Name = "rdClient"
        Me.rdClient.Size = New System.Drawing.Size(29, 16)
        Me.rdClient.TabIndex = 25
        Me.rdClient.TabStop = True
        Me.rdClient.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.FlatAppearance.BorderSize = 0
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.ImageIndex = 11
        Me.Button4.ImageList = Me.ImageList1
        Me.Button4.Location = New System.Drawing.Point(6, 79)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(27, 23)
        Me.Button4.TabIndex = 24
        Me.Button4.UseVisualStyleBackColor = True
        '
        'rdDate
        '
        Me.rdDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rdDate.AutoSize = True
        Me.rdDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdDate.ImageIndex = 9
        Me.rdDate.ImageList = Me.ImageList1
        Me.rdDate.Location = New System.Drawing.Point(49, 113)
        Me.rdDate.Name = "rdDate"
        Me.rdDate.Size = New System.Drawing.Size(29, 16)
        Me.rdDate.TabIndex = 23
        Me.rdDate.TabStop = True
        Me.rdDate.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button5.FlatAppearance.BorderSize = 0
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.ImageIndex = 0
        Me.Button5.ImageList = Me.ImageList1
        Me.Button5.Location = New System.Drawing.Point(4, 60)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(27, 23)
        Me.Button5.TabIndex = 22
        Me.Button5.UseVisualStyleBackColor = True
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.ImageIndex = 5
        Me.btnSearch.ImageList = Me.ImageList1
        Me.btnSearch.Location = New System.Drawing.Point(9, 106)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(33, 23)
        Me.btnSearch.TabIndex = 21
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'txtAmount
        '
        Me.txtAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAmount.Location = New System.Drawing.Point(49, 87)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(150, 20)
        Me.txtAmount.TabIndex = 20
        '
        'txtClientName
        '
        Me.txtClientName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtClientName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtClientName.Location = New System.Drawing.Point(49, 63)
        Me.txtClientName.Name = "txtClientName"
        Me.txtClientName.Size = New System.Drawing.Size(150, 20)
        Me.txtClientName.TabIndex = 19
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.txtStartDate)
        Me.GroupBox3.Controls.Add(Me.txtEndDate)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox3.Location = New System.Drawing.Point(7, -2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(199, 61)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(6, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(26, 16)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "End"
        '
        'txtStartDate
        '
        Me.txtStartDate.AllowDrop = True
        Me.txtStartDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtStartDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(48, 10)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(145, 20)
        Me.txtStartDate.TabIndex = 6
        '
        'txtEndDate
        '
        Me.txtEndDate.AllowDrop = True
        Me.txtEndDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtEndDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(48, 33)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(144, 20)
        Me.txtEndDate.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(6, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Start"
        '
        'Splitter3
        '
        Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter3.Location = New System.Drawing.Point(0, 139)
        Me.Splitter3.Name = "Splitter3"
        Me.Splitter3.Size = New System.Drawing.Size(212, 3)
        Me.Splitter3.TabIndex = 6
        Me.Splitter3.TabStop = False
        '
        'TreeView1
        '
        Me.TreeView1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TreeView1.ImageIndex = 0
        Me.TreeView1.ImageList = Me.ImageList1
        Me.TreeView1.Location = New System.Drawing.Point(0, 142)
        Me.TreeView1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TreeView1.Name = "TreeView1"
        Me.TreeView1.SelectedImageIndex = 0
        Me.TreeView1.Size = New System.Drawing.Size(212, 392)
        Me.TreeView1.TabIndex = 5
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel7)
        Me.Panel1.Controls.Add(Me.Panel6)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(212, 206)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(744, 328)
        Me.Panel1.TabIndex = 11
        '
        'Panel7
        '
        Me.Panel7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel7.Controls.Add(Me.LodgmentTabControl)
        Me.Panel7.Location = New System.Drawing.Point(285, 0)
        Me.Panel7.MaximumSize = New System.Drawing.Size(0, 328)
        Me.Panel7.MinimumSize = New System.Drawing.Size(459, 328)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(459, 328)
        Me.Panel7.TabIndex = 1
        '
        'LodgmentTabControl
        '
        Me.LodgmentTabControl.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LodgmentTabControl.Controls.Add(Me.tabForUpdate)
        Me.LodgmentTabControl.Controls.Add(Me.TabForMapping)
        Me.LodgmentTabControl.Controls.Add(Me.tabForMerging)
        Me.LodgmentTabControl.Location = New System.Drawing.Point(0, 0)
        Me.LodgmentTabControl.Name = "LodgmentTabControl"
        Me.LodgmentTabControl.SelectedIndex = 0
        Me.LodgmentTabControl.Size = New System.Drawing.Size(459, 328)
        Me.LodgmentTabControl.TabIndex = 0
        '
        'tabForUpdate
        '
        Me.tabForUpdate.BackColor = System.Drawing.SystemColors.Control
        Me.tabForUpdate.Controls.Add(Me.lbUpdateSelected)
        Me.tabForUpdate.Controls.Add(Me.btnFind)
        Me.tabForUpdate.Controls.Add(Me.btnUploadCSV)
        Me.tabForUpdate.Controls.Add(Me.btnFAD)
        Me.tabForUpdate.Controls.Add(Me.btnAccount)
        Me.tabForUpdate.Controls.Add(Me.btnVerification)
        Me.tabForUpdate.Controls.Add(Me.btnCSD)
        Me.tabForUpdate.Controls.Add(Me.gridLodgment)
        Me.tabForUpdate.Location = New System.Drawing.Point(4, 25)
        Me.tabForUpdate.Name = "tabForUpdate"
        Me.tabForUpdate.Padding = New System.Windows.Forms.Padding(3)
        Me.tabForUpdate.Size = New System.Drawing.Size(451, 299)
        Me.tabForUpdate.TabIndex = 0
        Me.tabForUpdate.Text = "For Update"
        '
        'lbUpdateSelected
        '
        Me.lbUpdateSelected.AutoSize = True
        Me.lbUpdateSelected.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lbUpdateSelected.Location = New System.Drawing.Point(6, 3)
        Me.lbUpdateSelected.Name = "lbUpdateSelected"
        Me.lbUpdateSelected.Size = New System.Drawing.Size(12, 16)
        Me.lbUpdateSelected.TabIndex = 35
        Me.lbUpdateSelected.Text = "."
        Me.lbUpdateSelected.Visible = False
        '
        'btnFind
        '
        Me.btnFind.BackColor = System.Drawing.SystemColors.Control
        Me.btnFind.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFind.FlatAppearance.BorderSize = 0
        Me.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFind.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.imagesCAK479EX
        Me.btnFind.Location = New System.Drawing.Point(6, 268)
        Me.btnFind.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(27, 25)
        Me.btnFind.TabIndex = 34
        Me.btnFind.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFind.UseVisualStyleBackColor = False
        '
        'btnUploadCSV
        '
        Me.btnUploadCSV.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUploadCSV.BackColor = System.Drawing.SystemColors.Control
        Me.btnUploadCSV.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUploadCSV.FlatAppearance.BorderSize = 0
        Me.btnUploadCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUploadCSV.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUploadCSV.Image = Global.MasterLodgment.My.Resources.Resources.getapprovalicon1
        Me.btnUploadCSV.Location = New System.Drawing.Point(71, 268)
        Me.btnUploadCSV.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnUploadCSV.Name = "btnUploadCSV"
        Me.btnUploadCSV.Size = New System.Drawing.Size(29, 25)
        Me.btnUploadCSV.TabIndex = 33
        Me.btnUploadCSV.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnUploadCSV.UseVisualStyleBackColor = False
        '
        'btnFAD
        '
        Me.btnFAD.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnFAD.BackColor = System.Drawing.SystemColors.Control
        Me.btnFAD.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFAD.FlatAppearance.BorderSize = 0
        Me.btnFAD.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFAD.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFAD.Image = Global.MasterLodgment.My.Resources.Resources.Information_icon1
        Me.btnFAD.Location = New System.Drawing.Point(35, 269)
        Me.btnFAD.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFAD.Name = "btnFAD"
        Me.btnFAD.Size = New System.Drawing.Size(32, 24)
        Me.btnFAD.TabIndex = 22
        Me.btnFAD.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnFAD.UseVisualStyleBackColor = False
        '
        'btnAccount
        '
        Me.btnAccount.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAccount.BackColor = System.Drawing.SystemColors.Control
        Me.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAccount.FlatAppearance.BorderSize = 0
        Me.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAccount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAccount.Image = CType(resources.GetObject("btnAccount.Image"), System.Drawing.Image)
        Me.btnAccount.Location = New System.Drawing.Point(35, 268)
        Me.btnAccount.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAccount.Name = "btnAccount"
        Me.btnAccount.Size = New System.Drawing.Size(32, 24)
        Me.btnAccount.TabIndex = 21
        Me.btnAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAccount.UseVisualStyleBackColor = False
        '
        'btnVerification
        '
        Me.btnVerification.BackColor = System.Drawing.SystemColors.Control
        Me.btnVerification.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVerification.FlatAppearance.BorderSize = 0
        Me.btnVerification.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVerification.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVerification.Image = CType(resources.GetObject("btnVerification.Image"), System.Drawing.Image)
        Me.btnVerification.Location = New System.Drawing.Point(35, 268)
        Me.btnVerification.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnVerification.Name = "btnVerification"
        Me.btnVerification.Size = New System.Drawing.Size(32, 24)
        Me.btnVerification.TabIndex = 20
        Me.btnVerification.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnVerification.UseVisualStyleBackColor = False
        '
        'btnCSD
        '
        Me.btnCSD.BackColor = System.Drawing.SystemColors.Control
        Me.btnCSD.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCSD.FlatAppearance.BorderSize = 0
        Me.btnCSD.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCSD.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCSD.Image = CType(resources.GetObject("btnCSD.Image"), System.Drawing.Image)
        Me.btnCSD.Location = New System.Drawing.Point(31, 268)
        Me.btnCSD.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCSD.Name = "btnCSD"
        Me.btnCSD.Size = New System.Drawing.Size(34, 24)
        Me.btnCSD.TabIndex = 19
        Me.btnCSD.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnCSD.UseVisualStyleBackColor = False
        '
        'gridLodgment
        '
        Me.gridLodgment.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.gridLodgment.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gridLodgment.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridLodgment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridLodgment.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridLodgment.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridLodgment.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gridLodgment.DataMember = ""
        Me.gridLodgment.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridLodgment.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridLodgment.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridLodgment.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridLodgment.Location = New System.Drawing.Point(3, 3)
        Me.gridLodgment.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridLodgment.Name = "gridLodgment"
        Me.gridLodgment.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridLodgment.Size = New System.Drawing.Size(445, 260)
        Me.gridLodgment.TabIndex = 5
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuCSV, Me.mnuSchedule, Me.mnuFAD, Me.mnuFIN})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(207, 92)
        '
        'mnuCSV
        '
        Me.mnuCSV.Image = Global.MasterLodgment.My.Resources.Resources.Information_icon
        Me.mnuCSV.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.mnuCSV.Name = "mnuCSV"
        Me.mnuCSV.Size = New System.Drawing.Size(206, 22)
        Me.mnuCSV.Text = "Update CSV's Status"
        '
        'mnuSchedule
        '
        Me.mnuSchedule.Image = Global.MasterLodgment.My.Resources.Resources.Information_icon
        Me.mnuSchedule.Name = "mnuSchedule"
        Me.mnuSchedule.Size = New System.Drawing.Size(206, 22)
        Me.mnuSchedule.Text = "Update Schedule's Status"
        '
        'mnuFAD
        '
        Me.mnuFAD.Image = Global.MasterLodgment.My.Resources.Resources.Information_icon
        Me.mnuFAD.Name = "mnuFAD"
        Me.mnuFAD.Size = New System.Drawing.Size(206, 22)
        Me.mnuFAD.Text = "Update Processed Fund"
        '
        'mnuFIN
        '
        Me.mnuFIN.Image = Global.MasterLodgment.My.Resources.Resources.Information_icon
        Me.mnuFIN.Name = "mnuFIN"
        Me.mnuFIN.Size = New System.Drawing.Size(206, 22)
        Me.mnuFIN.Text = "Update Reversals"
        '
        'TabForMapping
        '
        Me.TabForMapping.BackColor = System.Drawing.SystemColors.Control
        Me.TabForMapping.Controls.Add(Me.lbMapSelected)
        Me.TabForMapping.Controls.Add(Me.btnSearchMapping)
        Me.TabForMapping.Controls.Add(Me.lblClientID)
        Me.TabForMapping.Controls.Add(Me.Label1)
        Me.TabForMapping.Controls.Add(Me.txtSearchClient)
        Me.TabForMapping.Controls.Add(Me.Button1)
        Me.TabForMapping.Controls.Add(Me.cbEmployer)
        Me.TabForMapping.Controls.Add(Me.gridMapLodgement)
        Me.TabForMapping.Controls.Add(Me.btnMap)
        Me.TabForMapping.Location = New System.Drawing.Point(4, 25)
        Me.TabForMapping.Name = "TabForMapping"
        Me.TabForMapping.Padding = New System.Windows.Forms.Padding(3)
        Me.TabForMapping.Size = New System.Drawing.Size(451, 299)
        Me.TabForMapping.TabIndex = 1
        Me.TabForMapping.Text = "For Mapping"
        '
        'lbMapSelected
        '
        Me.lbMapSelected.AutoSize = True
        Me.lbMapSelected.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lbMapSelected.Location = New System.Drawing.Point(3, 3)
        Me.lbMapSelected.Name = "lbMapSelected"
        Me.lbMapSelected.Size = New System.Drawing.Size(12, 16)
        Me.lbMapSelected.TabIndex = 43
        Me.lbMapSelected.Text = "."
        Me.lbMapSelected.Visible = False
        '
        'btnSearchMapping
        '
        Me.btnSearchMapping.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearchMapping.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearchMapping.FlatAppearance.BorderSize = 0
        Me.btnSearchMapping.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchMapping.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearchMapping.Image = Global.MasterLodgment.My.Resources.Resources.imagesCAK479EX
        Me.btnSearchMapping.Location = New System.Drawing.Point(6, 268)
        Me.btnSearchMapping.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSearchMapping.Name = "btnSearchMapping"
        Me.btnSearchMapping.Size = New System.Drawing.Size(27, 25)
        Me.btnSearchMapping.TabIndex = 42
        Me.btnSearchMapping.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSearchMapping.UseVisualStyleBackColor = False
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Location = New System.Drawing.Point(423, 2)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(0, 16)
        Me.lblClientID.TabIndex = 41
        Me.lblClientID.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.Control
        Me.Label1.Location = New System.Drawing.Point(97, 268)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 16)
        Me.Label1.TabIndex = 40
        Me.Label1.Text = "Find By"
        '
        'txtSearchClient
        '
        Me.txtSearchClient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchClient.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchClient.Location = New System.Drawing.Point(142, 268)
        Me.txtSearchClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSearchClient.Name = "txtSearchClient"
        Me.txtSearchClient.Size = New System.Drawing.Size(73, 20)
        Me.txtSearchClient.TabIndex = 39
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.SystemColors.Control
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Image = Global.MasterLodgment.My.Resources.Resources.DISTLSTL
        Me.Button1.Location = New System.Drawing.Point(71, 268)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(23, 21)
        Me.Button1.TabIndex = 38
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button1.UseVisualStyleBackColor = False
        '
        'cbEmployer
        '
        Me.cbEmployer.FormattingEnabled = True
        Me.cbEmployer.Location = New System.Drawing.Point(217, 268)
        Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbEmployer.Name = "cbEmployer"
        Me.cbEmployer.Size = New System.Drawing.Size(209, 24)
        Me.cbEmployer.Sorted = True
        Me.cbEmployer.TabIndex = 37
        '
        'gridMapLodgement
        '
        Me.gridMapLodgement.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.gridMapLodgement.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gridMapLodgement.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridMapLodgement.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridMapLodgement.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridMapLodgement.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridMapLodgement.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gridMapLodgement.DataMember = ""
        Me.gridMapLodgement.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridMapLodgement.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridMapLodgement.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridMapLodgement.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridMapLodgement.Location = New System.Drawing.Point(2, 2)
        Me.gridMapLodgement.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridMapLodgement.Name = "gridMapLodgement"
        Me.gridMapLodgement.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridMapLodgement.Size = New System.Drawing.Size(447, 260)
        Me.gridMapLodgement.TabIndex = 36
        '
        'btnMap
        '
        Me.btnMap.BackColor = System.Drawing.SystemColors.Control
        Me.btnMap.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMap.FlatAppearance.BorderSize = 0
        Me.btnMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMap.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMap.Image = Global.MasterLodgment.My.Resources.Resources.CNFNOT
        Me.btnMap.Location = New System.Drawing.Point(426, 268)
        Me.btnMap.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnMap.Name = "btnMap"
        Me.btnMap.Size = New System.Drawing.Size(23, 21)
        Me.btnMap.TabIndex = 35
        Me.btnMap.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnMap.UseVisualStyleBackColor = False
        '
        'tabForMerging
        '
        Me.tabForMerging.BackColor = System.Drawing.SystemColors.Control
        Me.tabForMerging.Controls.Add(Me.lbMergeSelected)
        Me.tabForMerging.Controls.Add(Me.lblMergeClientID)
        Me.tabForMerging.Controls.Add(Me.btnSearchMerge)
        Me.tabForMerging.Controls.Add(Me.Label2)
        Me.tabForMerging.Controls.Add(Me.txtSearchClientMerger)
        Me.tabForMerging.Controls.Add(Me.Button3)
        Me.tabForMerging.Controls.Add(Me.cbClients)
        Me.tabForMerging.Controls.Add(Me.btnMerger)
        Me.tabForMerging.Controls.Add(Me.gridMergeLodgement)
        Me.tabForMerging.Location = New System.Drawing.Point(4, 25)
        Me.tabForMerging.Name = "tabForMerging"
        Me.tabForMerging.Padding = New System.Windows.Forms.Padding(3)
        Me.tabForMerging.Size = New System.Drawing.Size(451, 299)
        Me.tabForMerging.TabIndex = 2
        Me.tabForMerging.Text = "For Merging"
        '
        'lblMergeClientID
        '
        Me.lblMergeClientID.AutoSize = True
        Me.lblMergeClientID.BackColor = System.Drawing.SystemColors.Control
        Me.lblMergeClientID.Location = New System.Drawing.Point(404, 0)
        Me.lblMergeClientID.Name = "lblMergeClientID"
        Me.lblMergeClientID.Size = New System.Drawing.Size(0, 16)
        Me.lblMergeClientID.TabIndex = 49
        '
        'btnSearchMerge
        '
        Me.btnSearchMerge.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearchMerge.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearchMerge.FlatAppearance.BorderSize = 0
        Me.btnSearchMerge.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearchMerge.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearchMerge.Image = Global.MasterLodgment.My.Resources.Resources.imagesCAK479EX
        Me.btnSearchMerge.Location = New System.Drawing.Point(5, 269)
        Me.btnSearchMerge.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSearchMerge.Name = "btnSearchMerge"
        Me.btnSearchMerge.Size = New System.Drawing.Size(27, 25)
        Me.btnSearchMerge.TabIndex = 48
        Me.btnSearchMerge.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSearchMerge.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Location = New System.Drawing.Point(96, 269)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 16)
        Me.Label2.TabIndex = 47
        Me.Label2.Text = "Find By"
        '
        'txtSearchClientMerger
        '
        Me.txtSearchClientMerger.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchClientMerger.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchClientMerger.Location = New System.Drawing.Point(141, 269)
        Me.txtSearchClientMerger.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSearchClientMerger.Name = "txtSearchClientMerger"
        Me.txtSearchClientMerger.Size = New System.Drawing.Size(73, 20)
        Me.txtSearchClientMerger.TabIndex = 46
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.Control
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.FlatAppearance.BorderSize = 0
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Image = Global.MasterLodgment.My.Resources.Resources.DISTLSTL
        Me.Button3.Location = New System.Drawing.Point(70, 269)
        Me.Button3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(23, 21)
        Me.Button3.TabIndex = 45
        Me.Button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button3.UseVisualStyleBackColor = False
        '
        'cbClients
        '
        Me.cbClients.FormattingEnabled = True
        Me.cbClients.Location = New System.Drawing.Point(216, 269)
        Me.cbClients.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbClients.Name = "cbClients"
        Me.cbClients.Size = New System.Drawing.Size(209, 24)
        Me.cbClients.Sorted = True
        Me.cbClients.TabIndex = 44
        '
        'btnMerger
        '
        Me.btnMerger.BackColor = System.Drawing.SystemColors.Control
        Me.btnMerger.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMerger.FlatAppearance.BorderSize = 0
        Me.btnMerger.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMerger.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMerger.Image = Global.MasterLodgment.My.Resources.Resources.CNFNOT
        Me.btnMerger.Location = New System.Drawing.Point(425, 269)
        Me.btnMerger.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnMerger.Name = "btnMerger"
        Me.btnMerger.Size = New System.Drawing.Size(23, 21)
        Me.btnMerger.TabIndex = 43
        Me.btnMerger.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnMerger.UseVisualStyleBackColor = False
        '
        'gridMergeLodgement
        '
        Me.gridMergeLodgement.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.gridMergeLodgement.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gridMergeLodgement.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridMergeLodgement.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridMergeLodgement.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridMergeLodgement.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridMergeLodgement.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gridMergeLodgement.DataMember = ""
        Me.gridMergeLodgement.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridMergeLodgement.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridMergeLodgement.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridMergeLodgement.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridMergeLodgement.Location = New System.Drawing.Point(2, 1)
        Me.gridMergeLodgement.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridMergeLodgement.Name = "gridMergeLodgement"
        Me.gridMergeLodgement.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridMergeLodgement.Size = New System.Drawing.Size(449, 260)
        Me.gridMergeLodgement.TabIndex = 6
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.txttotal)
        Me.Panel6.Controls.Add(Me.gridDetails)
        Me.Panel6.Controls.Add(Me.Splitter4)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(285, 328)
        Me.Panel6.TabIndex = 0
        '
        'txttotal
        '
        Me.txttotal.AutoSize = True
        Me.txttotal.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txttotal.Location = New System.Drawing.Point(6, 0)
        Me.txttotal.Name = "txttotal"
        Me.txttotal.Size = New System.Drawing.Size(12, 16)
        Me.txttotal.TabIndex = 7
        Me.txttotal.Text = "."
        '
        'gridDetails
        '
        Me.gridDetails.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.gridDetails.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridDetails.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridDetails.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridDetails.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridDetails.DataMember = ""
        Me.gridDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridDetails.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridDetails.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridDetails.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridDetails.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridDetails.Location = New System.Drawing.Point(0, 0)
        Me.gridDetails.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridDetails.Name = "gridDetails"
        Me.gridDetails.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridDetails.Size = New System.Drawing.Size(282, 328)
        Me.gridDetails.TabIndex = 6
        '
        'Splitter4
        '
        Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Right
        Me.Splitter4.Location = New System.Drawing.Point(282, 0)
        Me.Splitter4.Name = "Splitter4"
        Me.Splitter4.Size = New System.Drawing.Size(3, 328)
        Me.Splitter4.TabIndex = 0
        Me.Splitter4.TabStop = False
        '
        'Splitter1
        '
        Me.Splitter1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter1.Location = New System.Drawing.Point(212, 202)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(744, 4)
        Me.Splitter1.TabIndex = 12
        Me.Splitter1.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Splitter2)
        Me.Panel3.Controls.Add(Me.ListView1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel3.Location = New System.Drawing.Point(656, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(300, 202)
        Me.Panel3.TabIndex = 13
        '
        'Splitter2
        '
        Me.Splitter2.Location = New System.Drawing.Point(0, 0)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(3, 202)
        Me.Splitter2.TabIndex = 6
        Me.Splitter2.TabStop = False
        '
        'ListView1
        '
        Me.ListView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ListView1.FullRowSelect = True
        Me.ListView1.GridLines = True
        Me.ListView1.Location = New System.Drawing.Point(0, 0)
        Me.ListView1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(300, 202)
        Me.ListView1.TabIndex = 5
        Me.ListView1.UseCompatibleStateImageBehavior = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.DataGrid1)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(212, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(444, 202)
        Me.Panel5.TabIndex = 14
        '
        'DataGrid1
        '
        Me.DataGrid1.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.DataGrid1.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataGrid1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGrid1.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid1.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.DataMember = ""
        Me.DataGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGrid1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid1.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.DataGrid1.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid1.Location = New System.Drawing.Point(0, 0)
        Me.DataGrid1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.DataGrid1.Name = "DataGrid1"
        Me.DataGrid1.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.DataGrid1.Size = New System.Drawing.Size(444, 202)
        Me.DataGrid1.TabIndex = 4
        '
        'lbMergeSelected
        '
        Me.lbMergeSelected.AutoSize = True
        Me.lbMergeSelected.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lbMergeSelected.Location = New System.Drawing.Point(6, -1)
        Me.lbMergeSelected.Name = "lbMergeSelected"
        Me.lbMergeSelected.Size = New System.Drawing.Size(12, 16)
        Me.lbMergeSelected.TabIndex = 50
        Me.lbMergeSelected.Text = "."
        Me.lbMergeSelected.Visible = False
        '
        'frmLodgmentSnapShot
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(956, 534)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmLodgmentSnapShot"
        Me.Text = "frmLodgmentSnapShot"
        Me.Panel2.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.LodgmentTabControl.ResumeLayout(False)
        Me.tabForUpdate.ResumeLayout(False)
        Me.tabForUpdate.PerformLayout()
        CType(Me.gridLodgment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.TabForMapping.ResumeLayout(False)
        Me.TabForMapping.PerformLayout()
        CType(Me.gridMapLodgement, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabForMerging.ResumeLayout(False)
        Me.tabForMerging.PerformLayout()
        CType(Me.gridMergeLodgement, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        CType(Me.gridDetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        CType(Me.DataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents TreeView1 As System.Windows.Forms.TreeView
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents rdAmount As System.Windows.Forms.RadioButton
    Friend WithEvents rdClient As System.Windows.Forms.RadioButton
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents rdDate As System.Windows.Forms.RadioButton
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents txtAmount As System.Windows.Forms.TextBox
    Friend WithEvents txtClientName As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents DataGrid1 As System.Windows.Forms.DataGrid
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Splitter4 As System.Windows.Forms.Splitter
    Friend WithEvents LodgmentTabControl As System.Windows.Forms.TabControl
    Friend WithEvents tabForUpdate As System.Windows.Forms.TabPage
    Friend WithEvents TabForMapping As System.Windows.Forms.TabPage
    Friend WithEvents gridLodgment As System.Windows.Forms.DataGrid
    Friend WithEvents btnFAD As System.Windows.Forms.Button
    Friend WithEvents btnAccount As System.Windows.Forms.Button
    Friend WithEvents btnVerification As System.Windows.Forms.Button
    Friend WithEvents btnCSD As System.Windows.Forms.Button
    Friend WithEvents btnUploadCSV As System.Windows.Forms.Button
    Friend WithEvents tabForMerging As System.Windows.Forms.TabPage
    Friend WithEvents btnMap As System.Windows.Forms.Button
    Friend WithEvents gridDetails As System.Windows.Forms.DataGrid
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents txttotal As System.Windows.Forms.Label
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuCSV As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSchedule As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFAD As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFIN As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents gridMapLodgement As System.Windows.Forms.DataGrid
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSearchClient As System.Windows.Forms.TextBox
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents btnSearchMapping As System.Windows.Forms.Button
    Friend WithEvents lbUpdateSelected As System.Windows.Forms.Label
    Friend WithEvents lbMapSelected As System.Windows.Forms.Label
    Friend WithEvents gridMergeLodgement As System.Windows.Forms.DataGrid
    Friend WithEvents btnSearchMerge As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtSearchClientMerger As System.Windows.Forms.TextBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents cbClients As System.Windows.Forms.ComboBox
    Friend WithEvents btnMerger As System.Windows.Forms.Button
    Friend WithEvents lblMergeClientID As System.Windows.Forms.Label
    Friend WithEvents lbMergeSelected As System.Windows.Forms.Label
End Class
