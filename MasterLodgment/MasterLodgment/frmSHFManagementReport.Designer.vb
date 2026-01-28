<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSHFManagementReport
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
Me.Panel5 = New System.Windows.Forms.Panel
Me.ListBox1 = New System.Windows.Forms.ListBox
Me.Splitter3 = New System.Windows.Forms.Splitter
Me.Panel6 = New System.Windows.Forms.Panel
Me.GroupBox2 = New System.Windows.Forms.GroupBox
Me.Button1 = New System.Windows.Forms.Button
Me.cbPages = New System.Windows.Forms.ComboBox
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.TextBox1 = New System.Windows.Forms.TextBox
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.Panel4 = New System.Windows.Forms.Panel
Me.mgtcrpViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
Me.Splitter2 = New System.Windows.Forms.Splitter
Me.Panel3 = New System.Windows.Forms.Panel
Me.GroupBox3 = New System.Windows.Forms.GroupBox
Me.btnNext = New System.Windows.Forms.Button
Me.btnPrevious = New System.Windows.Forms.Button
Me.btnViewReport = New System.Windows.Forms.Button
Me.Panel1.SuspendLayout()
Me.Panel5.SuspendLayout()
Me.Panel6.SuspendLayout()
Me.GroupBox2.SuspendLayout()
Me.GroupBox1.SuspendLayout()
Me.Panel2.SuspendLayout()
Me.Panel4.SuspendLayout()
Me.Panel3.SuspendLayout()
Me.GroupBox3.SuspendLayout()
Me.SuspendLayout()
'
'Panel1
'
Me.Panel1.Controls.Add(Me.Panel5)
Me.Panel1.Controls.Add(Me.Splitter3)
Me.Panel1.Controls.Add(Me.Panel6)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
Me.Panel1.Location = New System.Drawing.Point(0, 0)
Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(200, 559)
Me.Panel1.TabIndex = 0
'
'Panel5
'
Me.Panel5.Controls.Add(Me.ListBox1)
Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel5.Location = New System.Drawing.Point(0, 202)
Me.Panel5.Name = "Panel5"
Me.Panel5.Size = New System.Drawing.Size(200, 357)
Me.Panel5.TabIndex = 8
'
'ListBox1
'
Me.ListBox1.Dock = System.Windows.Forms.DockStyle.Fill
Me.ListBox1.FormattingEnabled = True
Me.ListBox1.ItemHeight = 16
Me.ListBox1.Location = New System.Drawing.Point(0, 0)
Me.ListBox1.Name = "ListBox1"
Me.ListBox1.Size = New System.Drawing.Size(200, 356)
Me.ListBox1.TabIndex = 0
'
'Splitter3
'
Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter3.Location = New System.Drawing.Point(0, 199)
Me.Splitter3.Name = "Splitter3"
Me.Splitter3.Size = New System.Drawing.Size(200, 3)
Me.Splitter3.TabIndex = 7
Me.Splitter3.TabStop = False
'
'Panel6
'
Me.Panel6.Controls.Add(Me.GroupBox2)
Me.Panel6.Controls.Add(Me.GroupBox1)
Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel6.Location = New System.Drawing.Point(0, 0)
Me.Panel6.Name = "Panel6"
Me.Panel6.Size = New System.Drawing.Size(200, 199)
Me.Panel6.TabIndex = 6
'
'GroupBox2
'
Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox2.Controls.Add(Me.Button1)
Me.GroupBox2.Controls.Add(Me.cbPages)
Me.GroupBox2.Location = New System.Drawing.Point(12, 94)
Me.GroupBox2.Name = "GroupBox2"
Me.GroupBox2.Size = New System.Drawing.Size(182, 89)
Me.GroupBox2.TabIndex = 5
Me.GroupBox2.TabStop = False
Me.GroupBox2.Text = "Add Pages"
'
'Button1
'
Me.Button1.Location = New System.Drawing.Point(123, 51)
Me.Button1.Name = "Button1"
Me.Button1.Size = New System.Drawing.Size(53, 23)
Me.Button1.TabIndex = 1
Me.Button1.Text = "Add"
Me.Button1.UseVisualStyleBackColor = True
'
'cbPages
'
Me.cbPages.FormattingEnabled = True
Me.cbPages.Location = New System.Drawing.Point(6, 20)
Me.cbPages.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.cbPages.Name = "cbPages"
Me.cbPages.Size = New System.Drawing.Size(170, 24)
Me.cbPages.TabIndex = 0
'
'GroupBox1
'
Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.GroupBox1.Controls.Add(Me.TextBox1)
Me.GroupBox1.Location = New System.Drawing.Point(12, 13)
Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.GroupBox1.Size = New System.Drawing.Size(182, 58)
Me.GroupBox1.TabIndex = 4
Me.GroupBox1.TabStop = False
Me.GroupBox1.Text = "Enter Post Period"
'
'TextBox1
'
Me.TextBox1.Location = New System.Drawing.Point(6, 21)
Me.TextBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.TextBox1.Name = "TextBox1"
Me.TextBox1.Size = New System.Drawing.Size(170, 20)
Me.TextBox1.TabIndex = 1
'
'Splitter1
'
Me.Splitter1.Location = New System.Drawing.Point(200, 0)
Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(3, 559)
Me.Splitter1.TabIndex = 1
Me.Splitter1.TabStop = False
'
'Panel2
'
Me.Panel2.Controls.Add(Me.Panel4)
Me.Panel2.Controls.Add(Me.Splitter2)
Me.Panel2.Controls.Add(Me.Panel3)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel2.Location = New System.Drawing.Point(203, 0)
Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(808, 559)
Me.Panel2.TabIndex = 2
'
'Panel4
'
Me.Panel4.Controls.Add(Me.mgtcrpViewer)
Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel4.Location = New System.Drawing.Point(0, 0)
Me.Panel4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel4.Name = "Panel4"
Me.Panel4.Size = New System.Drawing.Size(808, 498)
Me.Panel4.TabIndex = 3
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
Me.mgtcrpViewer.Size = New System.Drawing.Size(808, 498)
Me.mgtcrpViewer.TabIndex = 1
Me.mgtcrpViewer.ViewTimeSelectionFormula = ""
'
'Splitter2
'
Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Splitter2.Location = New System.Drawing.Point(0, 498)
Me.Splitter2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Splitter2.Name = "Splitter2"
Me.Splitter2.Size = New System.Drawing.Size(808, 4)
Me.Splitter2.TabIndex = 2
Me.Splitter2.TabStop = False
'
'Panel3
'
Me.Panel3.Controls.Add(Me.GroupBox3)
Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
Me.Panel3.Location = New System.Drawing.Point(0, 502)
Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Panel3.Name = "Panel3"
Me.Panel3.Size = New System.Drawing.Size(808, 57)
Me.Panel3.TabIndex = 1
'
'GroupBox3
'
Me.GroupBox3.Controls.Add(Me.btnNext)
Me.GroupBox3.Controls.Add(Me.btnPrevious)
Me.GroupBox3.Controls.Add(Me.btnViewReport)
Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
Me.GroupBox3.Name = "GroupBox3"
Me.GroupBox3.Size = New System.Drawing.Size(808, 57)
Me.GroupBox3.TabIndex = 0
Me.GroupBox3.TabStop = False
Me.GroupBox3.Text = "GroupBox3"
'
'btnNext
'
Me.btnNext.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnNext.Location = New System.Drawing.Point(721, 22)
Me.btnNext.Name = "btnNext"
Me.btnNext.Size = New System.Drawing.Size(75, 23)
Me.btnNext.TabIndex = 2
Me.btnNext.Text = "Next>>"
Me.btnNext.UseVisualStyleBackColor = True
'
'btnPrevious
'
Me.btnPrevious.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnPrevious.Location = New System.Drawing.Point(630, 22)
Me.btnPrevious.Name = "btnPrevious"
Me.btnPrevious.Size = New System.Drawing.Size(75, 23)
Me.btnPrevious.TabIndex = 1
Me.btnPrevious.Text = "<< Previous"
Me.btnPrevious.UseVisualStyleBackColor = True
'
'btnViewReport
'
Me.btnViewReport.Location = New System.Drawing.Point(6, 22)
Me.btnViewReport.Name = "btnViewReport"
Me.btnViewReport.Size = New System.Drawing.Size(90, 23)
Me.btnViewReport.TabIndex = 0
Me.btnViewReport.Text = "View Report"
Me.btnViewReport.UseVisualStyleBackColor = True
'
'frmSHFManagementReport
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1011, 559)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel1)
Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
Me.Name = "frmSHFManagementReport"
Me.Text = "frmSHFManagementReport"
Me.Panel1.ResumeLayout(False)
Me.Panel5.ResumeLayout(False)
Me.Panel6.ResumeLayout(False)
Me.GroupBox2.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.Panel2.ResumeLayout(False)
Me.Panel4.ResumeLayout(False)
Me.Panel3.ResumeLayout(False)
Me.GroupBox3.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents Splitter3 As System.Windows.Forms.Splitter
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents cbPages As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents btnNext As System.Windows.Forms.Button
    Friend WithEvents btnPrevious As System.Windows.Forms.Button
    Friend WithEvents btnViewReport As System.Windows.Forms.Button
    Friend WithEvents mgtcrpViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
