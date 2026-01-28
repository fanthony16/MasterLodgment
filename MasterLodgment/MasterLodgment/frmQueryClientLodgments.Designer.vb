<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmQueryClientLodgments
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
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.txtSearchClient = New System.Windows.Forms.TextBox
        Me.rdUnremitted = New System.Windows.Forms.RadioButton
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lblRepID = New System.Windows.Forms.Label
        Me.rdSaleRep = New System.Windows.Forms.RadioButton
        Me.cbSales = New System.Windows.Forms.ComboBox
        Me.rdPerClient = New System.Windows.Forms.RadioButton
        Me.rdAllClients = New System.Windows.Forms.RadioButton
        Me.lblClientID = New System.Windows.Forms.Label
        Me.lblSearch = New System.Windows.Forms.Label
        Me.lblClientName = New System.Windows.Forms.Label
        Me.cbEmployer = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.DataGrid2 = New System.Windows.Forms.DataGrid
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblCount = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtotalOutstanding = New System.Windows.Forms.TextBox
        Me.txtotalProcessed = New System.Windows.Forms.TextBox
        Me.txtotalodgment = New System.Windows.Forms.TextBox
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnLoad = New System.Windows.Forms.Button
        Me.rdRemitted = New System.Windows.Forms.RadioButton
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.DataGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.txtSearchClient)
        Me.GroupBox5.Controls.Add(Me.rdUnremitted)
        Me.GroupBox5.Controls.Add(Me.rdRemitted)
        Me.GroupBox5.Controls.Add(Me.GroupBox1)
        Me.GroupBox5.Controls.Add(Me.lblClientID)
        Me.GroupBox5.Controls.Add(Me.lblSearch)
        Me.GroupBox5.Controls.Add(Me.lblClientName)
        Me.GroupBox5.Controls.Add(Me.cbEmployer)
        Me.GroupBox5.Controls.Add(Me.btnLoad)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Controls.Add(Me.txtEndDate)
        Me.GroupBox5.Location = New System.Drawing.Point(3, 0)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox5.Size = New System.Drawing.Size(947, 84)
        Me.GroupBox5.TabIndex = 53
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Value Date"
        '
        'txtSearchClient
        '
        Me.txtSearchClient.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchClient.Location = New System.Drawing.Point(360, 13)
        Me.txtSearchClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSearchClient.Name = "txtSearchClient"
        Me.txtSearchClient.Size = New System.Drawing.Size(158, 20)
        Me.txtSearchClient.TabIndex = 57
        '
        'rdUnremitted
        '
        Me.rdUnremitted.AutoSize = True
        Me.rdUnremitted.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdUnremitted.Location = New System.Drawing.Point(810, 51)
        Me.rdUnremitted.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdUnremitted.Name = "rdUnremitted"
        Me.rdUnremitted.Size = New System.Drawing.Size(130, 20)
        Me.rdUnremitted.TabIndex = 54
        Me.rdUnremitted.TabStop = True
        Me.rdUnremitted.Text = "Remittance Summary"
        Me.rdUnremitted.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblRepID)
        Me.GroupBox1.Controls.Add(Me.rdSaleRep)
        Me.GroupBox1.Controls.Add(Me.cbSales)
        Me.GroupBox1.Controls.Add(Me.rdPerClient)
        Me.GroupBox1.Controls.Add(Me.rdAllClients)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 41)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(635, 38)
        Me.GroupBox1.TabIndex = 46
        Me.GroupBox1.TabStop = False
        '
        'lblRepID
        '
        Me.lblRepID.AutoSize = True
        Me.lblRepID.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRepID.Location = New System.Drawing.Point(620, 13)
        Me.lblRepID.Name = "lblRepID"
        Me.lblRepID.Size = New System.Drawing.Size(11, 16)
        Me.lblRepID.TabIndex = 52
        Me.lblRepID.Text = "i"
        Me.lblRepID.Visible = False
        '
        'rdSaleRep
        '
        Me.rdSaleRep.AutoSize = True
        Me.rdSaleRep.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdSaleRep.Location = New System.Drawing.Point(217, 10)
        Me.rdSaleRep.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdSaleRep.Name = "rdSaleRep"
        Me.rdSaleRep.Size = New System.Drawing.Size(96, 20)
        Me.rdSaleRep.TabIndex = 51
        Me.rdSaleRep.TabStop = True
        Me.rdSaleRep.Text = "Per Sales Reps"
        Me.rdSaleRep.UseVisualStyleBackColor = True
        '
        'cbSales
        '
        Me.cbSales.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbSales.FormattingEnabled = True
        Me.cbSales.Location = New System.Drawing.Point(318, 9)
        Me.cbSales.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbSales.Name = "cbSales"
        Me.cbSales.Size = New System.Drawing.Size(296, 24)
        Me.cbSales.Sorted = True
        Me.cbSales.TabIndex = 48
        '
        'rdPerClient
        '
        Me.rdPerClient.AutoSize = True
        Me.rdPerClient.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdPerClient.Location = New System.Drawing.Point(106, 11)
        Me.rdPerClient.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdPerClient.Name = "rdPerClient"
        Me.rdPerClient.Size = New System.Drawing.Size(75, 20)
        Me.rdPerClient.TabIndex = 47
        Me.rdPerClient.TabStop = True
        Me.rdPerClient.Text = "Per Client"
        Me.rdPerClient.UseVisualStyleBackColor = True
        '
        'rdAllClients
        '
        Me.rdAllClients.AutoSize = True
        Me.rdAllClients.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdAllClients.Location = New System.Drawing.Point(6, 10)
        Me.rdAllClients.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdAllClients.Name = "rdAllClients"
        Me.rdAllClients.Size = New System.Drawing.Size(76, 20)
        Me.rdAllClients.TabIndex = 46
        Me.rdAllClients.TabStop = True
        Me.rdAllClients.Text = "All Clients "
        Me.rdAllClients.UseVisualStyleBackColor = True
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientID.Location = New System.Drawing.Point(515, 34)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(11, 16)
        Me.lblClientID.TabIndex = 43
        Me.lblClientID.Text = "i"
        Me.lblClientID.Visible = False
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearch.Location = New System.Drawing.Point(309, 15)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(50, 16)
        Me.lblSearch.TabIndex = 42
        Me.lblSearch.Text = "Search.."
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientName.Location = New System.Drawing.Point(520, 15)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(100, 16)
        Me.lblClientName.TabIndex = 40
        Me.lblClientName.Text = "Select Client Name"
        '
        'cbEmployer
        '
        Me.cbEmployer.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbEmployer.FormattingEnabled = True
        Me.cbEmployer.Location = New System.Drawing.Point(625, 15)
        Me.cbEmployer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbEmployer.Name = "cbEmployer"
        Me.cbEmployer.Size = New System.Drawing.Size(290, 24)
        Me.cbEmployer.Sorted = True
        Me.cbEmployer.TabIndex = 39
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(158, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(3, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(66, 15)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(87, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'txtEndDate
        '
        Me.txtEndDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(213, 15)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(90, 20)
        Me.txtEndDate.TabIndex = 6
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.DataGrid2)
        Me.GroupBox4.Location = New System.Drawing.Point(3, 84)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox4.Size = New System.Drawing.Size(947, 554)
        Me.GroupBox4.TabIndex = 52
        Me.GroupBox4.TabStop = False
        '
        'DataGrid2
        '
        Me.DataGrid2.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataGrid2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGrid2.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid2.DataMember = ""
        Me.DataGrid2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGrid2.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.DataGrid2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGrid2.LinkColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.DataGrid2.Location = New System.Drawing.Point(5, 10)
        Me.DataGrid2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.DataGrid2.Name = "DataGrid2"
        Me.DataGrid2.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaption
        Me.DataGrid2.Size = New System.Drawing.Size(937, 537)
        Me.DataGrid2.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblCount)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.txtotalOutstanding)
        Me.GroupBox2.Controls.Add(Me.txtotalProcessed)
        Me.GroupBox2.Controls.Add(Me.txtotalodgment)
        Me.GroupBox2.Controls.Add(Me.btnClose)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 638)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(947, 38)
        Me.GroupBox2.TabIndex = 54
        Me.GroupBox2.TabStop = False
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCount.Location = New System.Drawing.Point(175, 11)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(12, 16)
        Me.lblCount.TabIndex = 49
        Me.lblCount.Text = "."
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(76, 11)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(90, 16)
        Me.Label6.TabIndex = 48
        Me.Label6.Text = "Lodgment Count"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(688, 11)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(98, 16)
        Me.Label5.TabIndex = 47
        Me.Label5.Text = "Total Outstanding"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(442, 11)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 16)
        Me.Label4.TabIndex = 46
        Me.Label4.Text = "Total Processed"
        Me.Label4.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(211, 11)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 16)
        Me.Label3.TabIndex = 45
        Me.Label3.Text = "Total Lodged"
        '
        'txtotalOutstanding
        '
        Me.txtotalOutstanding.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtotalOutstanding.Location = New System.Drawing.Point(791, 11)
        Me.txtotalOutstanding.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtotalOutstanding.Name = "txtotalOutstanding"
        Me.txtotalOutstanding.Size = New System.Drawing.Size(149, 21)
        Me.txtotalOutstanding.TabIndex = 44
        '
        'txtotalProcessed
        '
        Me.txtotalProcessed.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtotalProcessed.Location = New System.Drawing.Point(533, 11)
        Me.txtotalProcessed.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtotalProcessed.Name = "txtotalProcessed"
        Me.txtotalProcessed.Size = New System.Drawing.Size(149, 21)
        Me.txtotalProcessed.TabIndex = 43
        Me.txtotalProcessed.Visible = False
        '
        'txtotalodgment
        '
        Me.txtotalodgment.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtotalodgment.Location = New System.Drawing.Point(286, 11)
        Me.txtotalodgment.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtotalodgment.Name = "txtotalodgment"
        Me.txtotalodgment.Size = New System.Drawing.Size(149, 21)
        Me.txtotalodgment.TabIndex = 42
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnClose.Image = Global.MasterLodgment.My.Resources.Resources.OOFL
        Me.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(4, 11)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(63, 23)
        Me.btnClose.TabIndex = 0
        Me.btnClose.Text = "&Close"
        Me.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLoad.Location = New System.Drawing.Point(915, 15)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(25, 22)
        Me.btnLoad.TabIndex = 10
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'rdRemitted
        '
        Me.rdRemitted.AutoSize = True
        Me.rdRemitted.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdRemitted.Location = New System.Drawing.Point(661, 50)
        Me.rdRemitted.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.rdRemitted.Name = "rdRemitted"
        Me.rdRemitted.Size = New System.Drawing.Size(115, 20)
        Me.rdRemitted.TabIndex = 53
        Me.rdRemitted.TabStop = True
        Me.rdRemitted.Text = "Remittance Detail"
        Me.rdRemitted.UseVisualStyleBackColor = True
        '
        'frmQueryClientLodgments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(953, 679)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox4)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmQueryClientLodgments"
        Me.Text = "frmQueryClientLodgments"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.DataGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents lblSearch As System.Windows.Forms.Label
    Friend WithEvents lblClientName As System.Windows.Forms.Label
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rdPerClient As System.Windows.Forms.RadioButton
    Friend WithEvents rdAllClients As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents cbSales As System.Windows.Forms.ComboBox
    Friend WithEvents lblRepID As System.Windows.Forms.Label
    Friend WithEvents rdSaleRep As System.Windows.Forms.RadioButton
    Friend WithEvents rdUnremitted As System.Windows.Forms.RadioButton
    Friend WithEvents txtotalOutstanding As System.Windows.Forms.TextBox
    Friend WithEvents txtotalProcessed As System.Windows.Forms.TextBox
    Friend WithEvents txtotalodgment As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtSearchClient As System.Windows.Forms.TextBox
    Friend WithEvents lblCount As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents DataGrid2 As System.Windows.Forms.DataGrid
    Friend WithEvents rdRemitted As System.Windows.Forms.RadioButton
End Class
