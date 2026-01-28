<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFADLodgmentReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFADLodgmentReport))
        Me.LodgmentViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.rdPrivateSector = New System.Windows.Forms.RadioButton
        Me.rdFullyUnProcessed = New System.Windows.Forms.RadioButton
        Me.lblClientID = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.cbEmployer = New System.Windows.Forms.ComboBox
        Me.txtSearch = New System.Windows.Forms.TextBox
        Me.rdPartialProcessed = New System.Windows.Forms.RadioButton
        Me.rdLodgmentPerClient = New System.Windows.Forms.RadioButton
        Me.rdPublicSector = New System.Windows.Forms.RadioButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.btnLoad = New System.Windows.Forms.Button
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'LodgmentViewer
        '
        Me.LodgmentViewer.ActiveViewIndex = -1
        Me.LodgmentViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LodgmentViewer.DisplayGroupTree = False
        Me.LodgmentViewer.Location = New System.Drawing.Point(2, 66)
        Me.LodgmentViewer.Margin = New System.Windows.Forms.Padding(3, 6, 3, 6)
        Me.LodgmentViewer.Name = "LodgmentViewer"
        Me.LodgmentViewer.SelectionFormula = ""
        Me.LodgmentViewer.ShowRefreshButton = False
        Me.LodgmentViewer.Size = New System.Drawing.Size(1123, 639)
        Me.LodgmentViewer.TabIndex = 59
        Me.LodgmentViewer.ViewTimeSelectionFormula = ""
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox5.Controls.Add(Me.rdPrivateSector)
        Me.GroupBox5.Controls.Add(Me.rdFullyUnProcessed)
        Me.GroupBox5.Controls.Add(Me.lblClientID)
        Me.GroupBox5.Controls.Add(Me.Label3)
        Me.GroupBox5.Controls.Add(Me.cbEmployer)
        Me.GroupBox5.Controls.Add(Me.txtSearch)
        Me.GroupBox5.Controls.Add(Me.rdPartialProcessed)
        Me.GroupBox5.Controls.Add(Me.rdLodgmentPerClient)
        Me.GroupBox5.Controls.Add(Me.rdPublicSector)
        Me.GroupBox5.Controls.Add(Me.btnLoad)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.txtStartDate)
        Me.GroupBox5.Controls.Add(Me.txtEndDate)
        Me.GroupBox5.Location = New System.Drawing.Point(2, -7)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.GroupBox5.Size = New System.Drawing.Size(1123, 67)
        Me.GroupBox5.TabIndex = 58
        Me.GroupBox5.TabStop = False
        '
        'rdPrivateSector
        '
        Me.rdPrivateSector.AutoSize = True
        Me.rdPrivateSector.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdPrivateSector.Location = New System.Drawing.Point(158, 12)
        Me.rdPrivateSector.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.rdPrivateSector.Name = "rdPrivateSector"
        Me.rdPrivateSector.Size = New System.Drawing.Size(98, 20)
        Me.rdPrivateSector.TabIndex = 23
        Me.rdPrivateSector.TabStop = True
        Me.rdPrivateSector.Text = "Private Sector"
        Me.rdPrivateSector.UseVisualStyleBackColor = True
        '
        'rdFullyUnProcessed
        '
        Me.rdFullyUnProcessed.AutoSize = True
        Me.rdFullyUnProcessed.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdFullyUnProcessed.Location = New System.Drawing.Point(462, 12)
        Me.rdFullyUnProcessed.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.rdFullyUnProcessed.Name = "rdFullyUnProcessed"
        Me.rdFullyUnProcessed.Size = New System.Drawing.Size(166, 20)
        Me.rdFullyUnProcessed.TabIndex = 22
        Me.rdFullyUnProcessed.TabStop = True
        Me.rdFullyUnProcessed.Text = "Fully UnProcessed Lodgment"
        Me.rdFullyUnProcessed.UseVisualStyleBackColor = True
        '
        'lblClientID
        '
        Me.lblClientID.AutoSize = True
        Me.lblClientID.Location = New System.Drawing.Point(348, 38)
        Me.lblClientID.Name = "lblClientID"
        Me.lblClientID.Size = New System.Drawing.Size(14, 16)
        Me.lblClientID.TabIndex = 21
        Me.lblClientID.Text = "0"
        Me.lblClientID.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(396, 38)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 16)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Search"
        Me.Label3.Visible = False
        '
        'cbEmployer
        '
        Me.cbEmployer.FormattingEnabled = True
        Me.cbEmployer.Location = New System.Drawing.Point(616, 38)
        Me.cbEmployer.Name = "cbEmployer"
        Me.cbEmployer.Size = New System.Drawing.Size(501, 24)
        Me.cbEmployer.TabIndex = 19
        Me.cbEmployer.Visible = False
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(442, 38)
        Me.txtSearch.Multiline = True
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(172, 20)
        Me.txtSearch.TabIndex = 18
        Me.txtSearch.Visible = False
        '
        'rdPartialProcessed
        '
        Me.rdPartialProcessed.AutoSize = True
        Me.rdPartialProcessed.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdPartialProcessed.Location = New System.Drawing.Point(283, 12)
        Me.rdPartialProcessed.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.rdPartialProcessed.Name = "rdPartialProcessed"
        Me.rdPartialProcessed.Size = New System.Drawing.Size(172, 20)
        Me.rdPartialProcessed.TabIndex = 17
        Me.rdPartialProcessed.TabStop = True
        Me.rdPartialProcessed.Text = "Partially Processed Lodgment"
        Me.rdPartialProcessed.UseVisualStyleBackColor = True
        '
        'rdLodgmentPerClient
        '
        Me.rdLodgmentPerClient.AutoSize = True
        Me.rdLodgmentPerClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdLodgmentPerClient.Location = New System.Drawing.Point(641, 12)
        Me.rdLodgmentPerClient.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.rdLodgmentPerClient.Name = "rdLodgmentPerClient"
        Me.rdLodgmentPerClient.Size = New System.Drawing.Size(126, 20)
        Me.rdLodgmentPerClient.TabIndex = 16
        Me.rdLodgmentPerClient.TabStop = True
        Me.rdLodgmentPerClient.Text = "Lodgment Per Client"
        Me.rdLodgmentPerClient.UseVisualStyleBackColor = True
        '
        'rdPublicSector
        '
        Me.rdPublicSector.AutoSize = True
        Me.rdPublicSector.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rdPublicSector.Location = New System.Drawing.Point(10, 12)
        Me.rdPublicSector.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.rdPublicSector.Name = "rdPublicSector"
        Me.rdPublicSector.Size = New System.Drawing.Size(142, 20)
        Me.rdPublicSector.TabIndex = 15
        Me.rdPublicSector.TabStop = True
        Me.rdPublicSector.Text = "Public Sector Lodgment"
        Me.rdPublicSector.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(948, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "End Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(771, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Start Date"
        '
        'txtStartDate
        '
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtStartDate.Location = New System.Drawing.Point(831, 12)
        Me.txtStartDate.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(78, 20)
        Me.txtStartDate.TabIndex = 7
        '
        'txtEndDate
        '
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtEndDate.Location = New System.Drawing.Point(1003, 12)
        Me.txtEndDate.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(84, 20)
        Me.txtEndDate.TabIndex = 6
        '
        'btnLoad
        '
        Me.btnLoad.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoad.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLoad.Location = New System.Drawing.Point(1091, 10)
        Me.btnLoad.Margin = New System.Windows.Forms.Padding(3, 9, 3, 9)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(26, 25)
        Me.btnLoad.TabIndex = 10
        Me.btnLoad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnLoad.UseVisualStyleBackColor = False
        '
        'frmFADLodgmentReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1127, 707)
        Me.Controls.Add(Me.LodgmentViewer)
        Me.Controls.Add(Me.GroupBox5)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmFADLodgmentReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lodgment Update Summary Report"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LodgmentViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents rdPartialProcessed As System.Windows.Forms.RadioButton
    Friend WithEvents rdLodgmentPerClient As System.Windows.Forms.RadioButton
    Friend WithEvents rdPublicSector As System.Windows.Forms.RadioButton
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbEmployer As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblClientID As System.Windows.Forms.Label
    Friend WithEvents rdFullyUnProcessed As System.Windows.Forms.RadioButton
    Friend WithEvents rdPrivateSector As System.Windows.Forms.RadioButton
End Class
