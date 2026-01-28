<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgmentReciept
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLodgmentReciept))
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkOverride = New System.Windows.Forms.CheckBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtEmployer = New System.Windows.Forms.TextBox
        Me.btnEmail = New System.Windows.Forms.Button
        Me.btnPreview = New System.Windows.Forms.Button
        Me.txtAddress3 = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtAddress2 = New System.Windows.Forms.TextBox
        Me.txtAddressee = New System.Windows.Forms.TextBox
        Me.txtAddress1 = New System.Windows.Forms.TextBox
        Me.txtAttension = New System.Windows.Forms.TextBox
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.recieptViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.Panel2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel2.MaximumSize = New System.Drawing.Size(0, 180)
        Me.Panel2.MinimumSize = New System.Drawing.Size(0, 180)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(880, 180)
        Me.Panel2.TabIndex = 13
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkOverride)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtEmployer)
        Me.GroupBox1.Controls.Add(Me.btnEmail)
        Me.GroupBox1.Controls.Add(Me.btnPreview)
        Me.GroupBox1.Controls.Add(Me.txtAddress3)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtAddress2)
        Me.GroupBox1.Controls.Add(Me.txtAddressee)
        Me.GroupBox1.Controls.Add(Me.txtAddress1)
        Me.GroupBox1.Controls.Add(Me.txtAttension)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Right
        Me.GroupBox1.Location = New System.Drawing.Point(419, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(461, 180)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        '
        'chkOverride
        '
        Me.chkOverride.AutoSize = True
        Me.chkOverride.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkOverride.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkOverride.Location = New System.Drawing.Point(302, 155)
        Me.chkOverride.Name = "chkOverride"
        Me.chkOverride.Size = New System.Drawing.Size(111, 20)
        Me.chkOverride.TabIndex = 24
        Me.chkOverride.Text = "Override Address"
        Me.chkOverride.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 16)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "Employer Name"
        '
        'txtEmployer
        '
        Me.txtEmployer.Location = New System.Drawing.Point(96, 15)
        Me.txtEmployer.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEmployer.Name = "txtEmployer"
        Me.txtEmployer.ReadOnly = True
        Me.txtEmployer.Size = New System.Drawing.Size(359, 20)
        Me.txtEmployer.TabIndex = 22
        '
        'btnEmail
        '
        Me.btnEmail.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnEmail.Image = Global.MasterLodgment.My.Resources.Resources.saveicon
        Me.btnEmail.Location = New System.Drawing.Point(9, 152)
        Me.btnEmail.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnEmail.Name = "btnEmail"
        Me.btnEmail.Size = New System.Drawing.Size(37, 26)
        Me.btnEmail.TabIndex = 21
        Me.btnEmail.UseVisualStyleBackColor = True
        '
        'btnPreview
        '
        Me.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnPreview.Image = Global.MasterLodgment.My.Resources.Resources.Preview_icon
        Me.btnPreview.Location = New System.Drawing.Point(420, 151)
        Me.btnPreview.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnPreview.Name = "btnPreview"
        Me.btnPreview.Size = New System.Drawing.Size(34, 27)
        Me.btnPreview.TabIndex = 20
        Me.btnPreview.UseVisualStyleBackColor = True
        '
        'txtAddress3
        '
        Me.txtAddress3.Location = New System.Drawing.Point(7, 130)
        Me.txtAddress3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddress3.Name = "txtAddress3"
        Me.txtAddress3.Size = New System.Drawing.Size(448, 20)
        Me.txtAddress3.TabIndex = 19
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(7, 61)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(56, 16)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Attension"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(7, 84)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 16)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Address"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 38)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 16)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Addressee"
        '
        'txtAddress2
        '
        Me.txtAddress2.Location = New System.Drawing.Point(7, 107)
        Me.txtAddress2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Size = New System.Drawing.Size(448, 20)
        Me.txtAddress2.TabIndex = 14
        '
        'txtAddressee
        '
        Me.txtAddressee.Location = New System.Drawing.Point(70, 38)
        Me.txtAddressee.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddressee.Name = "txtAddressee"
        Me.txtAddressee.Size = New System.Drawing.Size(385, 20)
        Me.txtAddressee.TabIndex = 13
        '
        'txtAddress1
        '
        Me.txtAddress1.Location = New System.Drawing.Point(70, 84)
        Me.txtAddress1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddress1.Name = "txtAddress1"
        Me.txtAddress1.Size = New System.Drawing.Size(385, 20)
        Me.txtAddress1.TabIndex = 12
        '
        'txtAttension
        '
        Me.txtAttension.Location = New System.Drawing.Point(70, 61)
        Me.txtAttension.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAttension.Name = "txtAttension"
        Me.txtAttension.Size = New System.Drawing.Size(385, 20)
        Me.txtAttension.TabIndex = 11
        '
        'Splitter1
        '
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter1.Location = New System.Drawing.Point(0, 180)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(880, 4)
        Me.Splitter1.TabIndex = 14
        Me.Splitter1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.recieptViewer)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 184)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(880, 358)
        Me.Panel1.TabIndex = 15
        '
        'recieptViewer
        '
        Me.recieptViewer.ActiveViewIndex = -1
        Me.recieptViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.recieptViewer.DisplayGroupTree = False
        Me.recieptViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.recieptViewer.Location = New System.Drawing.Point(0, 0)
        Me.recieptViewer.Name = "recieptViewer"
        Me.recieptViewer.SelectionFormula = ""
        Me.recieptViewer.Size = New System.Drawing.Size(880, 358)
        Me.recieptViewer.TabIndex = 0
        Me.recieptViewer.ViewTimeSelectionFormula = ""
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 5000
        Me.ToolTip1.InitialDelay = 200
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'frmLodgmentReciept
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(880, 542)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmLodgmentReciept"
        Me.Text = "Lodgment Reciept"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnPreview As System.Windows.Forms.Button
    Friend WithEvents txtAddress3 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtAddress2 As System.Windows.Forms.TextBox
    Friend WithEvents txtAddressee As System.Windows.Forms.TextBox
    Friend WithEvents txtAddress1 As System.Windows.Forms.TextBox
    Friend WithEvents txtAttension As System.Windows.Forms.TextBox
    Friend WithEvents btnEmail As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtEmployer As System.Windows.Forms.TextBox
    Friend WithEvents chkOverride As System.Windows.Forms.CheckBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents recieptViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
End Class
