<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportsGenerator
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
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.Delete = New System.Windows.Forms.Button
        Me.btnItemChange = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.gridItems = New System.Windows.Forms.DataGrid
        Me.Splitter2 = New System.Windows.Forms.Splitter
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkNegative = New System.Windows.Forms.CheckBox
        Me.chkPositive = New System.Windows.Forms.CheckBox
        Me.chkMonthly = New System.Windows.Forms.CheckBox
        Me.chkYear2Date = New System.Windows.Forms.CheckBox
        Me.btnAccountSave = New System.Windows.Forms.Button
        Me.btnAccountRemove = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnRemove = New System.Windows.Forms.Button
        Me.btnAccountAdd = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtItemForm = New System.Windows.Forms.TextBox
        Me.btnTo = New System.Windows.Forms.Button
        Me.btnFrom = New System.Windows.Forms.Button
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtTo = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtFrom = New System.Windows.Forms.TextBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.rdProc = New System.Windows.Forms.RadioButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtProcedureName = New System.Windows.Forms.TextBox
        Me.chkUnderLine = New System.Windows.Forms.CheckBox
        Me.chkBold = New System.Windows.Forms.CheckBox
        Me.rdAccountRange = New System.Windows.Forms.RadioButton
        Me.rdReportItem = New System.Windows.Forms.RadioButton
        Me.lstFormularNumbers = New System.Windows.Forms.ListBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtItemCode = New System.Windows.Forms.TextBox
        Me.txtItemDesc = New System.Windows.Forms.TextBox
        Me.txtMasterID = New System.Windows.Forms.TextBox
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel8 = New System.Windows.Forms.Panel
        Me.gridPages = New System.Windows.Forms.DataGrid
        Me.Splitter5 = New System.Windows.Forms.Splitter
        Me.Panel7 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnDelete = New System.Windows.Forms.Button
        Me.btnGenerate = New System.Windows.Forms.Button
        Me.btnInsert = New System.Windows.Forms.Button
        Me.Splitter3 = New System.Windows.Forms.Splitter
        Me.Panel5 = New System.Windows.Forms.Panel
        Me.mgtcrpViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.reportDocument1 = New CrystalDecisions.CrystalReports.Engine.ReportDocument
        Me.btnEdit = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.lnkNext = New System.Windows.Forms.LinkLabel
        Me.lnkPrev = New System.Windows.Forms.LinkLabel
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.gridItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel8.SuspendLayout()
        CType(Me.gridPages, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Splitter2)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel1.Location = New System.Drawing.Point(427, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.MaximumSize = New System.Drawing.Size(400, 0)
        Me.Panel1.MinimumSize = New System.Drawing.Size(400, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(400, 545)
        Me.Panel1.TabIndex = 0
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Delete)
        Me.Panel4.Controls.Add(Me.btnItemChange)
        Me.Panel4.Controls.Add(Me.btnAdd)
        Me.Panel4.Controls.Add(Me.gridItems)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(400, 227)
        Me.Panel4.TabIndex = 4
        '
        'Delete
        '
        Me.Delete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Delete.Location = New System.Drawing.Point(333, -1)
        Me.Delete.Name = "Delete"
        Me.Delete.Size = New System.Drawing.Size(67, 20)
        Me.Delete.TabIndex = 13
        Me.Delete.Text = "&Delete"
        Me.Delete.UseVisualStyleBackColor = True
        '
        'btnItemChange
        '
        Me.btnItemChange.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnItemChange.Location = New System.Drawing.Point(261, -1)
        Me.btnItemChange.Name = "btnItemChange"
        Me.btnItemChange.Size = New System.Drawing.Size(67, 20)
        Me.btnItemChange.TabIndex = 12
        Me.btnItemChange.Text = "&Change"
        Me.btnItemChange.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Location = New System.Drawing.Point(189, -1)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(67, 20)
        Me.btnAdd.TabIndex = 11
        Me.btnAdd.Text = "A&dd"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'gridItems
        '
        Me.gridItems.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.gridItems.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridItems.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridItems.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridItems.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridItems.DataMember = ""
        Me.gridItems.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridItems.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridItems.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridItems.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridItems.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridItems.Location = New System.Drawing.Point(0, 0)
        Me.gridItems.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.gridItems.Name = "gridItems"
        Me.gridItems.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridItems.Size = New System.Drawing.Size(400, 227)
        Me.gridItems.TabIndex = 8
        '
        'Splitter2
        '
        Me.Splitter2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter2.Location = New System.Drawing.Point(0, 227)
        Me.Splitter2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(400, 3)
        Me.Splitter2.TabIndex = 3
        Me.Splitter2.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.GroupBox2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 230)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel3.MaximumSize = New System.Drawing.Size(400, 315)
        Me.Panel3.MinimumSize = New System.Drawing.Size(400, 315)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(400, 315)
        Me.Panel3.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkNegative)
        Me.GroupBox2.Controls.Add(Me.chkPositive)
        Me.GroupBox2.Controls.Add(Me.chkMonthly)
        Me.GroupBox2.Controls.Add(Me.chkYear2Date)
        Me.GroupBox2.Controls.Add(Me.btnAccountSave)
        Me.GroupBox2.Controls.Add(Me.btnAccountRemove)
        Me.GroupBox2.Controls.Add(Me.btnSave)
        Me.GroupBox2.Controls.Add(Me.btnRemove)
        Me.GroupBox2.Controls.Add(Me.btnAccountAdd)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.txtItemForm)
        Me.GroupBox2.Controls.Add(Me.btnTo)
        Me.GroupBox2.Controls.Add(Me.btnFrom)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.txtTo)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtFrom)
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Controls.Add(Me.lstFormularNumbers)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.txtItemCode)
        Me.GroupBox2.Controls.Add(Me.txtItemDesc)
        Me.GroupBox2.Controls.Add(Me.txtMasterID)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox2.MinimumSize = New System.Drawing.Size(432, 369)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.GroupBox2.Size = New System.Drawing.Size(432, 369)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        '
        'chkNegative
        '
        Me.chkNegative.AutoSize = True
        Me.chkNegative.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkNegative.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNegative.Location = New System.Drawing.Point(322, 37)
        Me.chkNegative.Name = "chkNegative"
        Me.chkNegative.Size = New System.Drawing.Size(70, 19)
        Me.chkNegative.TabIndex = 25
        Me.chkNegative.Text = "Report -VE"
        Me.chkNegative.UseVisualStyleBackColor = True
        '
        'chkPositive
        '
        Me.chkPositive.AutoSize = True
        Me.chkPositive.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkPositive.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPositive.Location = New System.Drawing.Point(322, 16)
        Me.chkPositive.Name = "chkPositive"
        Me.chkPositive.Size = New System.Drawing.Size(72, 19)
        Me.chkPositive.TabIndex = 24
        Me.chkPositive.Text = "Report +VE"
        Me.chkPositive.UseVisualStyleBackColor = True
        '
        'chkMonthly
        '
        Me.chkMonthly.AutoSize = True
        Me.chkMonthly.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkMonthly.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMonthly.Location = New System.Drawing.Point(244, 37)
        Me.chkMonthly.Name = "chkMonthly"
        Me.chkMonthly.Size = New System.Drawing.Size(58, 19)
        Me.chkMonthly.TabIndex = 23
        Me.chkMonthly.Text = "Monthly"
        Me.chkMonthly.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkMonthly.UseVisualStyleBackColor = True
        '
        'chkYear2Date
        '
        Me.chkYear2Date.AutoSize = True
        Me.chkYear2Date.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkYear2Date.Font = New System.Drawing.Font("Trebuchet MS", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkYear2Date.Location = New System.Drawing.Point(243, 15)
        Me.chkYear2Date.Name = "chkYear2Date"
        Me.chkYear2Date.Size = New System.Drawing.Size(77, 19)
        Me.chkYear2Date.TabIndex = 22
        Me.chkYear2Date.Text = "Year to Date"
        Me.chkYear2Date.UseVisualStyleBackColor = True
        '
        'btnAccountSave
        '
        Me.btnAccountSave.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAccountSave.Location = New System.Drawing.Point(309, 289)
        Me.btnAccountSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAccountSave.Name = "btnAccountSave"
        Me.btnAccountSave.Size = New System.Drawing.Size(40, 23)
        Me.btnAccountSave.TabIndex = 21
        Me.btnAccountSave.Text = "&Save"
        Me.btnAccountSave.UseVisualStyleBackColor = True
        '
        'btnAccountRemove
        '
        Me.btnAccountRemove.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAccountRemove.Location = New System.Drawing.Point(4, 289)
        Me.btnAccountRemove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAccountRemove.Name = "btnAccountRemove"
        Me.btnAccountRemove.Size = New System.Drawing.Size(56, 23)
        Me.btnAccountRemove.TabIndex = 20
        Me.btnAccountRemove.Text = "&Remove"
        Me.btnAccountRemove.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(266, 455)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(54, 28)
        Me.btnSave.TabIndex = 19
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnRemove
        '
        Me.btnRemove.Location = New System.Drawing.Point(8, 455)
        Me.btnRemove.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(54, 28)
        Me.btnRemove.TabIndex = 18
        Me.btnRemove.Text = "&Remove"
        Me.btnRemove.UseVisualStyleBackColor = True
        '
        'btnAccountAdd
        '
        Me.btnAccountAdd.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAccountAdd.Location = New System.Drawing.Point(355, 237)
        Me.btnAccountAdd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnAccountAdd.Name = "btnAccountAdd"
        Me.btnAccountAdd.Size = New System.Drawing.Size(34, 28)
        Me.btnAccountAdd.TabIndex = 17
        Me.btnAccountAdd.Text = "&Add"
        Me.btnAccountAdd.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 161)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(115, 16)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "Report Item Formular"
        '
        'txtItemForm
        '
        Me.txtItemForm.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtItemForm.Location = New System.Drawing.Point(127, 161)
        Me.txtItemForm.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtItemForm.Name = "txtItemForm"
        Me.txtItemForm.Size = New System.Drawing.Size(260, 20)
        Me.txtItemForm.TabIndex = 15
        '
        'btnTo
        '
        Me.btnTo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTo.Location = New System.Drawing.Point(355, 210)
        Me.btnTo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnTo.Name = "btnTo"
        Me.btnTo.Size = New System.Drawing.Size(32, 23)
        Me.btnTo.TabIndex = 14
        Me.btnTo.Text = "..."
        Me.btnTo.UseVisualStyleBackColor = True
        '
        'btnFrom
        '
        Me.btnFrom.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFrom.Location = New System.Drawing.Point(355, 184)
        Me.btnFrom.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFrom.Name = "btnFrom"
        Me.btnFrom.Size = New System.Drawing.Size(32, 24)
        Me.btnFrom.TabIndex = 13
        Me.btnFrom.Text = "..."
        Me.btnFrom.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 211)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(70, 16)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "End Account"
        '
        'txtTo
        '
        Me.txtTo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTo.Location = New System.Drawing.Point(89, 212)
        Me.txtTo.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtTo.Name = "txtTo"
        Me.txtTo.Size = New System.Drawing.Size(260, 20)
        Me.txtTo.TabIndex = 11
        '
        'Label4
        '
        Me.Label4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 186)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 16)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Begin Account"
        '
        'txtFrom
        '
        Me.txtFrom.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFrom.Location = New System.Drawing.Point(89, 187)
        Me.txtFrom.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtFrom.Name = "txtFrom"
        Me.txtFrom.Size = New System.Drawing.Size(260, 20)
        Me.txtFrom.TabIndex = 9
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.rdProc)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.txtProcedureName)
        Me.GroupBox3.Controls.Add(Me.chkUnderLine)
        Me.GroupBox3.Controls.Add(Me.chkBold)
        Me.GroupBox3.Controls.Add(Me.rdAccountRange)
        Me.GroupBox3.Controls.Add(Me.rdReportItem)
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(3, 88)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox3.Size = New System.Drawing.Size(388, 69)
        Me.GroupBox3.TabIndex = 8
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Item Formular Source"
        '
        'rdProc
        '
        Me.rdProc.AutoSize = True
        Me.rdProc.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdProc.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdProc.Location = New System.Drawing.Point(143, 17)
        Me.rdProc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdProc.Name = "rdProc"
        Me.rdProc.Size = New System.Drawing.Size(110, 20)
        Me.rdProc.TabIndex = 19
        Me.rdProc.TabStop = True
        Me.rdProc.Text = "StoredProcedure"
        Me.rdProc.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(1, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(90, 16)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Procedure Name"
        '
        'txtProcedureName
        '
        Me.txtProcedureName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtProcedureName.Location = New System.Drawing.Point(122, 42)
        Me.txtProcedureName.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtProcedureName.Name = "txtProcedureName"
        Me.txtProcedureName.Size = New System.Drawing.Size(261, 20)
        Me.txtProcedureName.TabIndex = 17
        '
        'chkUnderLine
        '
        Me.chkUnderLine.AutoSize = True
        Me.chkUnderLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkUnderLine.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUnderLine.Location = New System.Drawing.Point(309, 18)
        Me.chkUnderLine.Name = "chkUnderLine"
        Me.chkUnderLine.Size = New System.Drawing.Size(71, 20)
        Me.chkUnderLine.TabIndex = 5
        Me.chkUnderLine.Text = "Underline"
        Me.chkUnderLine.UseVisualStyleBackColor = True
        '
        'chkBold
        '
        Me.chkBold.AutoSize = True
        Me.chkBold.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkBold.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBold.Location = New System.Drawing.Point(255, 19)
        Me.chkBold.Name = "chkBold"
        Me.chkBold.Size = New System.Drawing.Size(48, 20)
        Me.chkBold.TabIndex = 4
        Me.chkBold.Text = "Bold"
        Me.chkBold.UseVisualStyleBackColor = True
        '
        'rdAccountRange
        '
        Me.rdAccountRange.AutoSize = True
        Me.rdAccountRange.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdAccountRange.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdAccountRange.Location = New System.Drawing.Point(3, 17)
        Me.rdAccountRange.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdAccountRange.Name = "rdAccountRange"
        Me.rdAccountRange.Size = New System.Drawing.Size(79, 20)
        Me.rdAccountRange.TabIndex = 3
        Me.rdAccountRange.TabStop = True
        Me.rdAccountRange.Text = "GLAccount"
        Me.rdAccountRange.UseVisualStyleBackColor = True
        '
        'rdReportItem
        '
        Me.rdReportItem.AutoSize = True
        Me.rdReportItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdReportItem.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdReportItem.Location = New System.Drawing.Point(83, 17)
        Me.rdReportItem.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdReportItem.Name = "rdReportItem"
        Me.rdReportItem.Size = New System.Drawing.Size(59, 20)
        Me.rdReportItem.TabIndex = 2
        Me.rdReportItem.TabStop = True
        Me.rdReportItem.Text = "Report"
        Me.rdReportItem.UseVisualStyleBackColor = True
        '
        'lstFormularNumbers
        '
        Me.lstFormularNumbers.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstFormularNumbers.FormattingEnabled = True
        Me.lstFormularNumbers.ItemHeight = 16
        Me.lstFormularNumbers.Location = New System.Drawing.Point(4, 237)
        Me.lstFormularNumbers.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lstFormularNumbers.Name = "lstFormularNumbers"
        Me.lstFormularNumbers.ScrollAlwaysVisible = True
        Me.lstFormularNumbers.Size = New System.Drawing.Size(343, 52)
        Me.lstFormularNumbers.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 67)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Item Description"
        '
        'Label7
        '
        Me.Label7.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(6, 40)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(59, 16)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "Item Code"
        '
        'Label8
        '
        Me.Label8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(6, 16)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(94, 16)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Report Master ID"
        '
        'txtItemCode
        '
        Me.txtItemCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtItemCode.Location = New System.Drawing.Point(100, 40)
        Me.txtItemCode.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtItemCode.Name = "txtItemCode"
        Me.txtItemCode.Size = New System.Drawing.Size(140, 20)
        Me.txtItemCode.TabIndex = 2
        '
        'txtItemDesc
        '
        Me.txtItemDesc.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtItemDesc.Location = New System.Drawing.Point(100, 67)
        Me.txtItemDesc.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtItemDesc.Name = "txtItemDesc"
        Me.txtItemDesc.Size = New System.Drawing.Size(281, 20)
        Me.txtItemDesc.TabIndex = 1
        '
        'txtMasterID
        '
        Me.txtMasterID.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtMasterID.Location = New System.Drawing.Point(100, 16)
        Me.txtMasterID.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtMasterID.Name = "txtMasterID"
        Me.txtMasterID.Size = New System.Drawing.Size(140, 20)
        Me.txtMasterID.TabIndex = 0
        '
        'Splitter1
        '
        Me.Splitter1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Splitter1.Location = New System.Drawing.Point(424, 0)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(3, 545)
        Me.Splitter1.TabIndex = 1
        Me.Splitter1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Panel8)
        Me.Panel2.Controls.Add(Me.Splitter5)
        Me.Panel2.Controls.Add(Me.Panel7)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel2.Location = New System.Drawing.Point(224, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(200, 545)
        Me.Panel2.TabIndex = 2
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.lnkPrev)
        Me.Panel8.Controls.Add(Me.lnkNext)
        Me.Panel8.Controls.Add(Me.Label2)
        Me.Panel8.Controls.Add(Me.gridPages)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(0, 0)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(200, 482)
        Me.Panel8.TabIndex = 2
        '
        'gridPages
        '
        Me.gridPages.AlternatingBackColor = System.Drawing.SystemColors.InactiveCaption
        Me.gridPages.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridPages.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridPages.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridPages.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridPages.DataMember = ""
        Me.gridPages.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridPages.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridPages.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridPages.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridPages.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridPages.Location = New System.Drawing.Point(0, 0)
        Me.gridPages.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.gridPages.Name = "gridPages"
        Me.gridPages.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridPages.Size = New System.Drawing.Size(200, 482)
        Me.gridPages.TabIndex = 8
        '
        'Splitter5
        '
        Me.Splitter5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter5.Location = New System.Drawing.Point(0, 482)
        Me.Splitter5.Name = "Splitter5"
        Me.Splitter5.Size = New System.Drawing.Size(200, 3)
        Me.Splitter5.TabIndex = 1
        Me.Splitter5.TabStop = False
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.GroupBox1)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel7.Location = New System.Drawing.Point(0, 485)
        Me.Panel7.MaximumSize = New System.Drawing.Size(0, 60)
        Me.Panel7.MinimumSize = New System.Drawing.Size(0, 60)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(200, 60)
        Me.Panel7.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnEdit)
        Me.GroupBox1.Controls.Add(Me.btnDelete)
        Me.GroupBox1.Controls.Add(Me.btnGenerate)
        Me.GroupBox1.Controls.Add(Me.btnInsert)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 60)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(137, 34)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(56, 22)
        Me.btnDelete.TabIndex = 23
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnGenerate
        '
        Me.btnGenerate.Location = New System.Drawing.Point(6, 37)
        Me.btnGenerate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(63, 22)
        Me.btnGenerate.TabIndex = 22
        Me.btnGenerate.Text = "Generate"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'btnInsert
        '
        Me.btnInsert.Location = New System.Drawing.Point(5, 10)
        Me.btnInsert.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnInsert.Name = "btnInsert"
        Me.btnInsert.Size = New System.Drawing.Size(64, 23)
        Me.btnInsert.TabIndex = 21
        Me.btnInsert.Text = "Insert"
        Me.btnInsert.UseVisualStyleBackColor = True
        '
        'Splitter3
        '
        Me.Splitter3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Right
        Me.Splitter3.Location = New System.Drawing.Point(221, 0)
        Me.Splitter3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter3.Name = "Splitter3"
        Me.Splitter3.Size = New System.Drawing.Size(3, 545)
        Me.Splitter3.TabIndex = 3
        Me.Splitter3.TabStop = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.mgtcrpViewer)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(0, 0)
        Me.Panel5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(221, 545)
        Me.Panel5.TabIndex = 4
        '
        'mgtcrpViewer
        '
        Me.mgtcrpViewer.ActiveViewIndex = -1
        Me.mgtcrpViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.mgtcrpViewer.DisplayGroupTree = False
        Me.mgtcrpViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mgtcrpViewer.Font = New System.Drawing.Font("Trebuchet MS", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mgtcrpViewer.Location = New System.Drawing.Point(0, 0)
        Me.mgtcrpViewer.Name = "mgtcrpViewer"
        Me.mgtcrpViewer.SelectionFormula = ""
        Me.mgtcrpViewer.Size = New System.Drawing.Size(221, 545)
        Me.mgtcrpViewer.TabIndex = 0
        Me.mgtcrpViewer.ViewTimeSelectionFormula = ""
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(137, 9)
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(56, 23)
        Me.btnEdit.TabIndex = 24
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label2.Location = New System.Drawing.Point(2, 1)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Preview Report"
        '
        'lnkNext
        '
        Me.lnkNext.AutoSize = True
        Me.lnkNext.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lnkNext.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkNext.Location = New System.Drawing.Point(180, 1)
        Me.lnkNext.Name = "lnkNext"
        Me.lnkNext.Size = New System.Drawing.Size(20, 16)
        Me.lnkNext.TabIndex = 12
        Me.lnkNext.TabStop = True
        Me.lnkNext.Text = ">>"
        '
        'lnkPrev
        '
        Me.lnkPrev.AutoSize = True
        Me.lnkPrev.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lnkPrev.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkPrev.Location = New System.Drawing.Point(147, 1)
        Me.lnkPrev.Name = "lnkPrev"
        Me.lnkPrev.Size = New System.Drawing.Size(20, 16)
        Me.lnkPrev.TabIndex = 13
        Me.lnkPrev.TabStop = True
        Me.lnkPrev.Text = "<<"
        '
        'frmReportsGenerator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 545)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Splitter3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmReportsGenerator"
        Me.Text = "Form8"
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.gridItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        CType(Me.gridPages, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnAccountSave As System.Windows.Forms.Button
    Friend WithEvents btnAccountRemove As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnRemove As System.Windows.Forms.Button
    Friend WithEvents btnAccountAdd As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtItemForm As System.Windows.Forms.TextBox
    Friend WithEvents btnTo As System.Windows.Forms.Button
    Friend WithEvents btnFrom As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtTo As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtFrom As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rdAccountRange As System.Windows.Forms.RadioButton
    Friend WithEvents rdReportItem As System.Windows.Forms.RadioButton
    Friend WithEvents lstFormularNumbers As System.Windows.Forms.ListBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtItemCode As System.Windows.Forms.TextBox
    Friend WithEvents txtItemDesc As System.Windows.Forms.TextBox
    Friend WithEvents txtMasterID As System.Windows.Forms.TextBox
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents gridItems As System.Windows.Forms.DataGrid
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents btnItemChange As System.Windows.Forms.Button
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents Splitter5 As System.Windows.Forms.Splitter
    Friend WithEvents gridPages As System.Windows.Forms.DataGrid
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnGenerate As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents mgtcrpViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents reportDocument1 As CrystalDecisions.CrystalReports.Engine.ReportDocument
    Friend WithEvents chkBold As System.Windows.Forms.CheckBox
    Friend WithEvents chkUnderLine As System.Windows.Forms.CheckBox
    Friend WithEvents Delete As System.Windows.Forms.Button
    Friend WithEvents rdProc As System.Windows.Forms.RadioButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtProcedureName As System.Windows.Forms.TextBox
    Friend WithEvents chkYear2Date As System.Windows.Forms.CheckBox
    Friend WithEvents chkMonthly As System.Windows.Forms.CheckBox
    Friend WithEvents chkNegative As System.Windows.Forms.CheckBox
    Friend WithEvents chkPositive As System.Windows.Forms.CheckBox
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents lnkPrev As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkNext As System.Windows.Forms.LinkLabel
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
