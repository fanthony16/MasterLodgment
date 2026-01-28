<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPayoutgeneration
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkPIN = New System.Windows.Forms.CheckBox
        Me.chkBatchRef = New System.Windows.Forms.CheckBox
        Me.lnkLoadFile = New System.Windows.Forms.LinkLabel
        Me.txtfile = New System.Windows.Forms.TextBox
        Me.dteDate = New System.Windows.Forms.DateTimePicker
        Me.Label6 = New System.Windows.Forms.Label
        Me.btnTagAll = New System.Windows.Forms.Button
        Me.btnUnTagAll = New System.Windows.Forms.Button
        Me.dtePayout = New System.Windows.Forms.DateTimePicker
        Me.cbPaymentDescription = New System.Windows.Forms.ComboBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtbatchref = New System.Windows.Forms.TextBox
        Me.Splitter2 = New System.Windows.Forms.Splitter
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.btnBatchUpdate = New System.Windows.Forms.Button
        Me.btnFind = New System.Windows.Forms.Button
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtSearchBatch = New System.Windows.Forms.TextBox
        Me.lblAmount = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar
        Me.lblTimer = New System.Windows.Forms.Label
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnUpdate = New System.Windows.Forms.Button
        Me.btnGenerate = New System.Windows.Forms.Button
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.gridContribution = New System.Windows.Forms.DataGridView
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.gridcontextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.cnmSelectAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmTag = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmUnTag = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmGenerateCSV = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmTagAll = New System.Windows.Forms.ToolStripMenuItem
        Me.cnmUnTagAll = New System.Windows.Forms.ToolStripMenuItem
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gridcontextMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1243, 51)
        Me.Panel1.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkPIN)
        Me.GroupBox1.Controls.Add(Me.chkBatchRef)
        Me.GroupBox1.Controls.Add(Me.lnkLoadFile)
        Me.GroupBox1.Controls.Add(Me.txtfile)
        Me.GroupBox1.Controls.Add(Me.dteDate)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.btnTagAll)
        Me.GroupBox1.Controls.Add(Me.btnUnTagAll)
        Me.GroupBox1.Controls.Add(Me.dtePayout)
        Me.GroupBox1.Controls.Add(Me.cbPaymentDescription)
        Me.GroupBox1.Controls.Add(Me.btnSearch)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtbatchref)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(1243, 51)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'chkPIN
        '
        Me.chkPIN.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkPIN.AutoSize = True
        Me.chkPIN.Checked = True
        Me.chkPIN.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkPIN.Location = New System.Drawing.Point(55, 16)
        Me.chkPIN.Name = "chkPIN"
        Me.chkPIN.Size = New System.Drawing.Size(85, 20)
        Me.chkPIN.TabIndex = 0
        Me.chkPIN.Text = "&Pencom PIN"
        Me.chkPIN.UseVisualStyleBackColor = True
        '
        'chkBatchRef
        '
        Me.chkBatchRef.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkBatchRef.AutoSize = True
        Me.chkBatchRef.Location = New System.Drawing.Point(536, 16)
        Me.chkBatchRef.Name = "chkBatchRef"
        Me.chkBatchRef.Size = New System.Drawing.Size(75, 20)
        Me.chkBatchRef.TabIndex = 3
        Me.chkBatchRef.Text = "&Batch Ref"
        Me.chkBatchRef.UseVisualStyleBackColor = True
        '
        'lnkLoadFile
        '
        Me.lnkLoadFile.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lnkLoadFile.AutoSize = True
        Me.lnkLoadFile.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkLoadFile.Location = New System.Drawing.Point(285, 16)
        Me.lnkLoadFile.Name = "lnkLoadFile"
        Me.lnkLoadFile.Size = New System.Drawing.Size(48, 15)
        Me.lnkLoadFile.TabIndex = 1
        Me.lnkLoadFile.TabStop = True
        Me.lnkLoadFile.Text = "Load PIN"
        '
        'txtfile
        '
        Me.txtfile.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtfile.Enabled = False
        Me.txtfile.Location = New System.Drawing.Point(144, 16)
        Me.txtfile.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtfile.Name = "txtfile"
        Me.txtfile.Size = New System.Drawing.Size(135, 20)
        Me.txtfile.TabIndex = 204
        '
        'dteDate
        '
        Me.dteDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dteDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dteDate.Location = New System.Drawing.Point(425, 16)
        Me.dteDate.Name = "dteDate"
        Me.dteDate.Size = New System.Drawing.Size(93, 20)
        Me.dteDate.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(341, 16)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 16)
        Me.Label6.TabIndex = 202
        Me.Label6.Text = "Effective Date"
        '
        'btnTagAll
        '
        Me.btnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
        Me.btnTagAll.Location = New System.Drawing.Point(6, 16)
        Me.btnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnTagAll.Name = "btnTagAll"
        Me.btnTagAll.Size = New System.Drawing.Size(20, 20)
        Me.btnTagAll.TabIndex = 201
        Me.btnTagAll.UseVisualStyleBackColor = False
        '
        'btnUnTagAll
        '
        Me.btnUnTagAll.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnUnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnUnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.untagAllicon1
        Me.btnUnTagAll.Location = New System.Drawing.Point(33, 16)
        Me.btnUnTagAll.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnUnTagAll.Name = "btnUnTagAll"
        Me.btnUnTagAll.Size = New System.Drawing.Size(20, 20)
        Me.btnUnTagAll.TabIndex = 200
        Me.btnUnTagAll.UseVisualStyleBackColor = False
        '
        'dtePayout
        '
        Me.dtePayout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtePayout.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtePayout.Location = New System.Drawing.Point(809, 16)
        Me.dtePayout.Name = "dtePayout"
        Me.dtePayout.Size = New System.Drawing.Size(93, 20)
        Me.dtePayout.TabIndex = 5
        '
        'cbPaymentDescription
        '
        Me.cbPaymentDescription.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbPaymentDescription.FormattingEnabled = True
        Me.cbPaymentDescription.Location = New System.Drawing.Point(994, 16)
        Me.cbPaymentDescription.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbPaymentDescription.Name = "cbPaymentDescription"
        Me.cbPaymentDescription.Size = New System.Drawing.Size(210, 24)
        Me.cbPaymentDescription.TabIndex = 6
        '
        'btnSearch
        '
        Me.btnSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSearch.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnSearch.Location = New System.Drawing.Point(1204, 16)
        Me.btnSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(34, 21)
        Me.btnSearch.TabIndex = 7
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(910, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Description"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(738, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Value Date"
        '
        'txtbatchref
        '
        Me.txtbatchref.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtbatchref.Location = New System.Drawing.Point(612, 16)
        Me.txtbatchref.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtbatchref.Name = "txtbatchref"
        Me.txtbatchref.Size = New System.Drawing.Size(119, 20)
        Me.txtbatchref.TabIndex = 4
        '
        'Splitter2
        '
        Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter2.Location = New System.Drawing.Point(0, 51)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(1243, 3)
        Me.Splitter2.TabIndex = 3
        Me.Splitter2.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 497)
        Me.Panel2.MaximumSize = New System.Drawing.Size(0, 40)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1243, 40)
        Me.Panel2.TabIndex = 4
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnUpdate)
        Me.GroupBox3.Controls.Add(Me.btnBatchUpdate)
        Me.GroupBox3.Controls.Add(Me.btnFind)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.txtSearchBatch)
        Me.GroupBox3.Controls.Add(Me.lblAmount)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.ProgressBar1)
        Me.GroupBox3.Controls.Add(Me.lblTimer)
        Me.GroupBox3.Controls.Add(Me.btnCancel)
        Me.GroupBox3.Controls.Add(Me.btnGenerate)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(1243, 40)
        Me.GroupBox3.TabIndex = 0
        Me.GroupBox3.TabStop = False
        '
        'btnBatchUpdate
        '
        Me.btnBatchUpdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBatchUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatchUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBatchUpdate.Location = New System.Drawing.Point(932, 11)
        Me.btnBatchUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnBatchUpdate.Name = "btnBatchUpdate"
        Me.btnBatchUpdate.Size = New System.Drawing.Size(109, 25)
        Me.btnBatchUpdate.TabIndex = 23
        Me.btnBatchUpdate.Text = "Batch ML Update"
        Me.btnBatchUpdate.UseVisualStyleBackColor = True
        '
        'btnFind
        '
        Me.btnFind.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFind.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnFind.Location = New System.Drawing.Point(798, 13)
        Me.btnFind.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(34, 21)
        Me.btnFind.TabIndex = 22
        Me.btnFind.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(339, 15)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(279, 16)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = "Retrieve CSV For ML Update. Enter Batach Ref  >>>"
        '
        'txtSearchBatch
        '
        Me.txtSearchBatch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearchBatch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBatch.Location = New System.Drawing.Point(623, 13)
        Me.txtSearchBatch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSearchBatch.Name = "txtSearchBatch"
        Me.txtSearchBatch.Size = New System.Drawing.Size(176, 20)
        Me.txtSearchBatch.TabIndex = 20
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmount.Location = New System.Drawing.Point(289, 20)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(14, 16)
        Me.lblAmount.TabIndex = 19
        Me.lblAmount.Text = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(192, 20)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 16)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Selected Amount: "
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(0, 19)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(100, 19)
        Me.ProgressBar1.Step = 5
        Me.ProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.ProgressBar1.TabIndex = 16
        '
        'lblTimer
        '
        Me.lblTimer.AutoSize = True
        Me.lblTimer.Location = New System.Drawing.Point(103, 21)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(46, 16)
        Me.lblTimer.TabIndex = 17
        Me.lblTimer.Text = "0:00:00"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(1178, 11)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(57, 26)
        Me.btnCancel.TabIndex = 10
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Location = New System.Drawing.Point(1165, 11)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(70, 26)
        Me.btnUpdate.TabIndex = 9
        Me.btnUpdate.Text = "&Update ML"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnGenerate
        '
        Me.btnGenerate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenerate.Location = New System.Drawing.Point(1049, 11)
        Me.btnGenerate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(108, 26)
        Me.btnGenerate.TabIndex = 8
        Me.btnGenerate.Text = "&Generate CSV"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'Splitter1
        '
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter1.Location = New System.Drawing.Point(0, 494)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(1243, 3)
        Me.Splitter1.TabIndex = 5
        Me.Splitter1.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.GroupBox2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 54)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1243, 440)
        Me.Panel3.TabIndex = 6
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.gridContribution)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1243, 440)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        '
        'gridContribution
        '
        Me.gridContribution.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridContribution.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridContribution.Location = New System.Drawing.Point(3, 16)
        Me.gridContribution.Name = "gridContribution"
        Me.gridContribution.Size = New System.Drawing.Size(1237, 421)
        Me.gridContribution.TabIndex = 1
        '
        'BackgroundWorker1
        '
        '
        'Timer1
        '
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 100
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'gridcontextMenu
        '
        Me.gridcontextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.cnmSelectAll, Me.cnmTag, Me.cnmUnTag, Me.cnmGenerateCSV, Me.cnmTagAll, Me.cnmUnTagAll})
        Me.gridcontextMenu.Name = "contextMenuothers"
        Me.gridcontextMenu.Size = New System.Drawing.Size(201, 136)
        '
        'cnmSelectAll
        '
        Me.cnmSelectAll.Name = "cnmSelectAll"
        Me.cnmSelectAll.Size = New System.Drawing.Size(200, 22)
        Me.cnmSelectAll.Text = "Select All Row(s)"
        '
        'cnmTag
        '
        Me.cnmTag.Name = "cnmTag"
        Me.cnmTag.Size = New System.Drawing.Size(200, 22)
        Me.cnmTag.Text = "Tag Selected Row(s)"
        '
        'cnmUnTag
        '
        Me.cnmUnTag.Name = "cnmUnTag"
        Me.cnmUnTag.Size = New System.Drawing.Size(200, 22)
        Me.cnmUnTag.Text = "Un-Tag Selected Row(s)"
        '
        'cnmGenerateCSV
        '
        Me.cnmGenerateCSV.Name = "cnmGenerateCSV"
        Me.cnmGenerateCSV.Size = New System.Drawing.Size(200, 22)
        Me.cnmGenerateCSV.Text = "Generate CSV"
        '
        'cnmTagAll
        '
        Me.cnmTagAll.Name = "cnmTagAll"
        Me.cnmTagAll.Size = New System.Drawing.Size(200, 22)
        Me.cnmTagAll.Text = "Tag All Rows"
        '
        'cnmUnTagAll
        '
        Me.cnmUnTagAll.Name = "cnmUnTagAll"
        Me.cnmUnTagAll.Size = New System.Drawing.Size(200, 22)
        Me.cnmUnTagAll.Text = "UnTag All Rows"
        '
        'frmPayoutgeneration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1243, 537)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Splitter2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MinimumSize = New System.Drawing.Size(951, 38)
        Me.Name = "frmPayoutgeneration"
        Me.Text = "frmPayoutgeneration"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.gridContribution, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gridcontextMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtbatchref As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cbPaymentDescription As System.Windows.Forms.ComboBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dtePayout As System.Windows.Forms.DateTimePicker
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnGenerate As System.Windows.Forms.Button
    Friend WithEvents gridContribution As System.Windows.Forms.DataGridView
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents lblTimer As System.Windows.Forms.Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents btnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnUnTagAll As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents lblAmount As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtSearchBatch As System.Windows.Forms.TextBox
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents contextMenuothers As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cnmTag As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents gridcontextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents cnmUnTag As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmSelectAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmGenerateCSV As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmTagAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents cnmUnTagAll As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lnkLoadFile As System.Windows.Forms.LinkLabel
    Friend WithEvents txtfile As System.Windows.Forms.TextBox
    Friend WithEvents dteDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents chkBatchRef As System.Windows.Forms.CheckBox
    Friend WithEvents chkPIN As System.Windows.Forms.CheckBox
    Friend WithEvents btnBatchUpdate As System.Windows.Forms.Button
End Class
