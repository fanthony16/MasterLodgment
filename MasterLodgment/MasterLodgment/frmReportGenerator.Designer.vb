<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportGenerator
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
Me.Panel3 = New System.Windows.Forms.Panel
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.Panel6 = New System.Windows.Forms.Panel
Me.Label1 = New System.Windows.Forms.Label
Me.gridPages = New System.Windows.Forms.DataGrid
Me.Splitter4 = New System.Windows.Forms.Splitter
Me.Panel5 = New System.Windows.Forms.Panel
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.btnGenerate = New System.Windows.Forms.Button
Me.btnDelete = New System.Windows.Forms.Button
Me.btnInsert = New System.Windows.Forms.Button
Me.Splitter2 = New System.Windows.Forms.Splitter
Me.Panel4 = New System.Windows.Forms.Panel
Me.GroupBox2 = New System.Windows.Forms.GroupBox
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
Me.rdAccountRange = New System.Windows.Forms.RadioButton
Me.rdReportItem = New System.Windows.Forms.RadioButton
Me.lstFormularNumbers = New System.Windows.Forms.ListBox
Me.Label3 = New System.Windows.Forms.Label
Me.Label7 = New System.Windows.Forms.Label
Me.Label8 = New System.Windows.Forms.Label
Me.txtItemCode = New System.Windows.Forms.TextBox
Me.txtItemDesc = New System.Windows.Forms.TextBox
Me.txtMasterID = New System.Windows.Forms.TextBox
Me.Splitter3 = New System.Windows.Forms.Splitter
Me.Panel1 = New System.Windows.Forms.Panel
Me.btnItemChange = New System.Windows.Forms.Button
Me.btnAdd = New System.Windows.Forms.Button
Me.gridItems = New System.Windows.Forms.DataGrid
Me.Panel2.SuspendLayout()
Me.Panel6.SuspendLayout()
CType(Me.gridPages, System.ComponentModel.ISupportInitialize).BeginInit()
Me.Panel5.SuspendLayout()
Me.GroupBox1.SuspendLayout()
Me.Panel4.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.Panel1.SuspendLayout()
CType(Me.gridItems, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'Panel3
'
Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
Me.Panel3.Location = New System.Drawing.Point(0, 0)
Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel3.MinimumSize = New System.Drawing.Size(200, 742)
Me.Panel3.Name = "Panel3"
Me.Panel3.Size = New System.Drawing.Size(200, 742)
Me.Panel3.TabIndex = 2
'
'Splitter1
'
Me.Splitter1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.Splitter1.Location = New System.Drawing.Point(200, 0)
Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(3, 741)
Me.Splitter1.TabIndex = 3
Me.Splitter1.TabStop = False
'
'Panel2
'
Me.Panel2.Controls.Add(Me.Panel6)
Me.Panel2.Controls.Add(Me.Splitter4)
Me.Panel2.Controls.Add(Me.Panel5)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Left
Me.Panel2.Location = New System.Drawing.Point(203, 0)
Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel2.MinimumSize = New System.Drawing.Size(400, 0)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(400, 741)
Me.Panel2.TabIndex = 4
'
'Panel6
'
Me.Panel6.Controls.Add(Me.Label1)
Me.Panel6.Controls.Add(Me.gridPages)
Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel6.Location = New System.Drawing.Point(0, 0)
Me.Panel6.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel6.Name = "Panel6"
Me.Panel6.Size = New System.Drawing.Size(400, 663)
Me.Panel6.TabIndex = 2
'
'Label1
'
Me.Label1.AutoSize = True
Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
Me.Label1.Location = New System.Drawing.Point(2, 1)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(77, 16)
Me.Label1.TabIndex = 11
Me.Label1.Text = "Report Names"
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
Me.gridPages.Size = New System.Drawing.Size(400, 663)
Me.gridPages.TabIndex = 7
'
'Splitter4
'
Me.Splitter4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter4.Location = New System.Drawing.Point(0, 663)
Me.Splitter4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter4.Name = "Splitter4"
Me.Splitter4.Size = New System.Drawing.Size(400, 3)
Me.Splitter4.TabIndex = 1
Me.Splitter4.TabStop = False
'
'Panel5
'
Me.Panel5.Controls.Add(Me.GroupBox1)
Me.Panel5.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel5.Location = New System.Drawing.Point(0, 666)
Me.Panel5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel5.MaximumSize = New System.Drawing.Size(0, 75)
Me.Panel5.MinimumSize = New System.Drawing.Size(225, 75)
Me.Panel5.Name = "Panel5"
Me.Panel5.Size = New System.Drawing.Size(400, 75)
Me.Panel5.TabIndex = 0
'
'GroupBox1
'
Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox1.Controls.Add(Me.btnGenerate)
Me.GroupBox1.Controls.Add(Me.btnDelete)
Me.GroupBox1.Controls.Add(Me.btnInsert)
Me.GroupBox1.Location = New System.Drawing.Point(6, 0)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(48670, 60)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
Me.GroupBox1.Text = "GroupBox1"
'
'btnGenerate
'
Me.btnGenerate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnGenerate.Location = New System.Drawing.Point(32707, 18)
Me.btnGenerate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnGenerate.Name = "btnGenerate"
Me.btnGenerate.Size = New System.Drawing.Size(71, 22)
Me.btnGenerate.TabIndex = 3
Me.btnGenerate.Text = "Generate"
Me.btnGenerate.UseVisualStyleBackColor = True
'
'btnDelete
'
Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnDelete.Location = New System.Drawing.Point(32707, 18)
Me.btnDelete.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnDelete.Name = "btnDelete"
Me.btnDelete.Size = New System.Drawing.Size(50, 22)
Me.btnDelete.TabIndex = 1
Me.btnDelete.Text = "Delete"
Me.btnDelete.UseVisualStyleBackColor = True
'
'btnInsert
'
Me.btnInsert.Location = New System.Drawing.Point(3, 18)
Me.btnInsert.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.btnInsert.Name = "btnInsert"
Me.btnInsert.Size = New System.Drawing.Size(50, 23)
Me.btnInsert.TabIndex = 0
Me.btnInsert.Text = "Insert"
Me.btnInsert.UseVisualStyleBackColor = True
'
'Splitter2
'
Me.Splitter2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.Splitter2.Location = New System.Drawing.Point(603, 0)
Me.Splitter2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter2.Name = "Splitter2"
Me.Splitter2.Size = New System.Drawing.Size(3, 741)
Me.Splitter2.TabIndex = 5
Me.Splitter2.TabStop = False
'
'Panel4
'
Me.Panel4.Controls.Add(Me.GroupBox2)
Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel4.Location = New System.Drawing.Point(606, 441)
Me.Panel4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel4.MaximumSize = New System.Drawing.Size(432, 300)
Me.Panel4.Name = "Panel4"
Me.Panel4.Size = New System.Drawing.Size(432, 300)
Me.Panel4.TabIndex = 8
'
'GroupBox2
'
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
Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.MinimumSize = New System.Drawing.Size(432, 300)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox2.Size = New System.Drawing.Size(432, 300)
Me.GroupBox2.TabIndex = 1
Me.GroupBox2.TabStop = False
'
'btnAccountSave
'
Me.btnAccountSave.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnAccountSave.Location = New System.Drawing.Point(347, 269)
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
Me.btnAccountRemove.Location = New System.Drawing.Point(6, 269)
Me.btnAccountRemove.Name = "btnAccountRemove"
Me.btnAccountRemove.Size = New System.Drawing.Size(56, 23)
Me.btnAccountRemove.TabIndex = 20
Me.btnAccountRemove.Text = "&Remove"
Me.btnAccountRemove.UseVisualStyleBackColor = True
'
'btnSave
'
Me.btnSave.Location = New System.Drawing.Point(266, 370)
Me.btnSave.Name = "btnSave"
Me.btnSave.Size = New System.Drawing.Size(54, 23)
Me.btnSave.TabIndex = 19
Me.btnSave.Text = "&Save"
Me.btnSave.UseVisualStyleBackColor = True
'
'btnRemove
'
Me.btnRemove.Location = New System.Drawing.Point(8, 370)
Me.btnRemove.Name = "btnRemove"
Me.btnRemove.Size = New System.Drawing.Size(54, 23)
Me.btnRemove.TabIndex = 18
Me.btnRemove.Text = "&Remove"
Me.btnRemove.UseVisualStyleBackColor = True
'
'btnAccountAdd
'
Me.btnAccountAdd.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnAccountAdd.Location = New System.Drawing.Point(391, 215)
Me.btnAccountAdd.Name = "btnAccountAdd"
Me.btnAccountAdd.Size = New System.Drawing.Size(34, 23)
Me.btnAccountAdd.TabIndex = 17
Me.btnAccountAdd.Text = "&Add"
Me.btnAccountAdd.UseVisualStyleBackColor = True
'
'Label6
'
Me.Label6.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label6.AutoSize = True
Me.Label6.Location = New System.Drawing.Point(6, 142)
Me.Label6.Name = "Label6"
Me.Label6.Size = New System.Drawing.Size(115, 16)
Me.Label6.TabIndex = 16
Me.Label6.Text = "Report Item Formular"
'
'txtItemForm
'
Me.txtItemForm.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtItemForm.Location = New System.Drawing.Point(127, 139)
Me.txtItemForm.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtItemForm.Name = "txtItemForm"
Me.txtItemForm.Size = New System.Drawing.Size(299, 20)
Me.txtItemForm.TabIndex = 15
'
'btnTo
'
Me.btnTo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnTo.Location = New System.Drawing.Point(393, 188)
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
Me.btnFrom.Location = New System.Drawing.Point(393, 161)
Me.btnFrom.Name = "btnFrom"
Me.btnFrom.Size = New System.Drawing.Size(32, 23)
Me.btnFrom.TabIndex = 13
Me.btnFrom.Text = "..."
Me.btnFrom.UseVisualStyleBackColor = True
'
'Label5
'
Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label5.AutoSize = True
Me.Label5.Location = New System.Drawing.Point(6, 190)
Me.Label5.Name = "Label5"
Me.Label5.Size = New System.Drawing.Size(69, 16)
Me.Label5.TabIndex = 12
Me.Label5.Text = "End Account"
'
'txtTo
'
Me.txtTo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtTo.Location = New System.Drawing.Point(127, 190)
Me.txtTo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtTo.Name = "txtTo"
Me.txtTo.Size = New System.Drawing.Size(260, 20)
Me.txtTo.TabIndex = 11
'
'Label4
'
Me.Label4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label4.AutoSize = True
Me.Label4.Location = New System.Drawing.Point(6, 164)
Me.Label4.Name = "Label4"
Me.Label4.Size = New System.Drawing.Size(78, 16)
Me.Label4.TabIndex = 10
Me.Label4.Text = "Begin Account"
'
'txtFrom
'
Me.txtFrom.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtFrom.Location = New System.Drawing.Point(127, 164)
Me.txtFrom.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtFrom.Name = "txtFrom"
Me.txtFrom.Size = New System.Drawing.Size(260, 20)
Me.txtFrom.TabIndex = 9
'
'GroupBox3
'
Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox3.Controls.Add(Me.rdAccountRange)
Me.GroupBox3.Controls.Add(Me.rdReportItem)
Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.GroupBox3.Location = New System.Drawing.Point(6, 81)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Size = New System.Drawing.Size(419, 51)
Me.GroupBox3.TabIndex = 8
Me.GroupBox3.TabStop = False
Me.GroupBox3.Text = "Item Formular Source"
'
'rdAccountRange
'
Me.rdAccountRange.AutoSize = True
Me.rdAccountRange.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdAccountRange.Location = New System.Drawing.Point(6, 19)
Me.rdAccountRange.Name = "rdAccountRange"
Me.rdAccountRange.Size = New System.Drawing.Size(100, 20)
Me.rdAccountRange.TabIndex = 3
Me.rdAccountRange.TabStop = True
Me.rdAccountRange.Text = "Account Range"
Me.rdAccountRange.UseVisualStyleBackColor = True
'
'rdReportItem
'
Me.rdReportItem.AutoSize = True
Me.rdReportItem.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.rdReportItem.Location = New System.Drawing.Point(322, 19)
Me.rdReportItem.Name = "rdReportItem"
Me.rdReportItem.Size = New System.Drawing.Size(91, 20)
Me.rdReportItem.TabIndex = 2
Me.rdReportItem.TabStop = True
Me.rdReportItem.Text = "Report Items"
Me.rdReportItem.UseVisualStyleBackColor = True
'
'lstFormularNumbers
'
Me.lstFormularNumbers.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.lstFormularNumbers.FormattingEnabled = True
Me.lstFormularNumbers.ItemHeight = 16
Me.lstFormularNumbers.Location = New System.Drawing.Point(6, 215)
Me.lstFormularNumbers.Name = "lstFormularNumbers"
Me.lstFormularNumbers.Size = New System.Drawing.Size(381, 52)
Me.lstFormularNumbers.TabIndex = 7
'
'Label3
'
Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label3.AutoSize = True
Me.Label3.Location = New System.Drawing.Point(6, 63)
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
Me.Label7.Location = New System.Drawing.Point(6, 37)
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
Me.Label8.Location = New System.Drawing.Point(6, 13)
Me.Label8.Name = "Label8"
Me.Label8.Size = New System.Drawing.Size(94, 16)
Me.Label8.TabIndex = 3
Me.Label8.Text = "Report Master ID"
'
'txtItemCode
'
Me.txtItemCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtItemCode.Location = New System.Drawing.Point(106, 37)
Me.txtItemCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtItemCode.Name = "txtItemCode"
Me.txtItemCode.Size = New System.Drawing.Size(320, 20)
Me.txtItemCode.TabIndex = 2
'
'txtItemDesc
'
Me.txtItemDesc.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtItemDesc.Location = New System.Drawing.Point(106, 63)
Me.txtItemDesc.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtItemDesc.Name = "txtItemDesc"
Me.txtItemDesc.Size = New System.Drawing.Size(320, 20)
Me.txtItemDesc.TabIndex = 1
'
'txtMasterID
'
Me.txtMasterID.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtMasterID.Location = New System.Drawing.Point(106, 13)
Me.txtMasterID.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.txtMasterID.Name = "txtMasterID"
Me.txtMasterID.Size = New System.Drawing.Size(320, 20)
Me.txtMasterID.TabIndex = 0
'
'Splitter3
'
Me.Splitter3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter3.Location = New System.Drawing.Point(606, 438)
Me.Splitter3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter3.Name = "Splitter3"
Me.Splitter3.Size = New System.Drawing.Size(437, 3)
Me.Splitter3.TabIndex = 9
Me.Splitter3.TabStop = False
'
'Panel1
'
Me.Panel1.BackColor = System.Drawing.SystemColors.Control
Me.Panel1.Controls.Add(Me.btnItemChange)
Me.Panel1.Controls.Add(Me.btnAdd)
Me.Panel1.Controls.Add(Me.gridItems)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel1.Location = New System.Drawing.Point(606, 0)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(437, 438)
Me.Panel1.TabIndex = 10
'
'btnItemChange
'
Me.btnItemChange.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnItemChange.Location = New System.Drawing.Point(362, -2)
Me.btnItemChange.Name = "btnItemChange"
Me.btnItemChange.Size = New System.Drawing.Size(75, 23)
Me.btnItemChange.TabIndex = 10
Me.btnItemChange.Text = "&Change"
Me.btnItemChange.UseVisualStyleBackColor = True
'
'btnAdd
'
Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnAdd.Location = New System.Drawing.Point(281, -2)
Me.btnAdd.Name = "btnAdd"
Me.btnAdd.Size = New System.Drawing.Size(75, 23)
Me.btnAdd.TabIndex = 9
Me.btnAdd.Text = "&Add"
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
Me.gridItems.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
Me.gridItems.Name = "gridItems"
Me.gridItems.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
Me.gridItems.Size = New System.Drawing.Size(437, 438)
Me.gridItems.TabIndex = 8
'
'frmReportGenerator
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1043, 741)
Me.Controls.Add(Me.Panel1)
Me.Controls.Add(Me.Splitter3)
Me.Controls.Add(Me.Panel4)
Me.Controls.Add(Me.Splitter2)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel3)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmReportGenerator"
Me.Text = "frmReportGenerator"
Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
Me.Panel2.ResumeLayout(False)
Me.Panel6.ResumeLayout(False)
Me.Panel6.PerformLayout()
CType(Me.gridPages, System.ComponentModel.ISupportInitialize).EndInit()
Me.Panel5.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
Me.Panel4.ResumeLayout(False)
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox2.PerformLayout()
Me.GroupBox3.ResumeLayout(False)
Me.GroupBox3.PerformLayout()
Me.Panel1.ResumeLayout(False)
CType(Me.gridItems, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Splitter4 As System.Windows.Forms.Splitter
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnInsert As System.Windows.Forms.Button
    Friend WithEvents gridPages As System.Windows.Forms.DataGrid
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnGenerate As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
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
    Friend WithEvents btnAccountRemove As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents gridItems As System.Windows.Forms.DataGrid
    Friend WithEvents btnItemChange As System.Windows.Forms.Button
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnAccountSave As System.Windows.Forms.Button
End Class
