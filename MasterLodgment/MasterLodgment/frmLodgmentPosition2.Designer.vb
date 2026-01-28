<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLodgmentPosition2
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
Me.GroupBox1 = New System.Windows.Forms.GroupBox
Me.btnLoad = New System.Windows.Forms.Button
Me.lblEndDate = New System.Windows.Forms.Label
Me.Label1 = New System.Windows.Forms.Label
Me.rdPart = New System.Windows.Forms.RadioButton
Me.rdFull = New System.Windows.Forms.RadioButton
Me.txtEndDate = New System.Windows.Forms.DateTimePicker
Me.txtStartDate = New System.Windows.Forms.DateTimePicker
Me.Splitter1 = New System.Windows.Forms.Splitter
Me.Panel2 = New System.Windows.Forms.Panel
Me.LodgmentPositionViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer
Me.Panel1.SuspendLayout()
Me.GroupBox1.SuspendLayout()
Me.Panel2.SuspendLayout()
Me.SuspendLayout()
'
'Panel1
'
Me.Panel1.Controls.Add(Me.GroupBox1)
Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel1.Location = New System.Drawing.Point(0, 0)
Me.Panel1.Name = "Panel1"
Me.Panel1.Size = New System.Drawing.Size(1007, 70)
Me.Panel1.TabIndex = 3
'
'GroupBox1
'
Me.GroupBox1.Controls.Add(Me.btnLoad)
Me.GroupBox1.Controls.Add(Me.lblEndDate)
Me.GroupBox1.Controls.Add(Me.Label1)
Me.GroupBox1.Controls.Add(Me.rdPart)
Me.GroupBox1.Controls.Add(Me.rdFull)
Me.GroupBox1.Controls.Add(Me.txtEndDate)
Me.GroupBox1.Controls.Add(Me.txtStartDate)
Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
Me.GroupBox1.Name = "GroupBox1"
Me.GroupBox1.Size = New System.Drawing.Size(1007, 70)
Me.GroupBox1.TabIndex = 0
Me.GroupBox1.TabStop = False
'
'btnLoad
'
Me.btnLoad.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnLoad.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
Me.btnLoad.Location = New System.Drawing.Point(965, 16)
Me.btnLoad.Name = "btnLoad"
Me.btnLoad.Size = New System.Drawing.Size(29, 23)
Me.btnLoad.TabIndex = 6
Me.btnLoad.UseVisualStyleBackColor = True
'
'lblEndDate
'
Me.lblEndDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.lblEndDate.AutoSize = True
Me.lblEndDate.Location = New System.Drawing.Point(342, 19)
Me.lblEndDate.Name = "lblEndDate"
Me.lblEndDate.Size = New System.Drawing.Size(49, 13)
Me.lblEndDate.TabIndex = 5
Me.lblEndDate.Text = "EndDate"
'
'Label1
'
Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.Label1.AutoSize = True
Me.Label1.Location = New System.Drawing.Point(81, 19)
Me.Label1.Name = "Label1"
Me.Label1.Size = New System.Drawing.Size(52, 13)
Me.Label1.TabIndex = 4
Me.Label1.Text = "StartDate"
'
'rdPart
'
Me.rdPart.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdPart.AutoSize = True
Me.rdPart.Location = New System.Drawing.Point(779, 19)
Me.rdPart.Name = "rdPart"
Me.rdPart.Size = New System.Drawing.Size(118, 17)
Me.rdPart.TabIndex = 3
Me.rdPart.TabStop = True
Me.rdPart.Text = "Partly UnProcessed"
Me.rdPart.UseVisualStyleBackColor = True
'
'rdFull
'
Me.rdFull.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.rdFull.AutoSize = True
Me.rdFull.Location = New System.Drawing.Point(606, 19)
Me.rdFull.Name = "rdFull"
Me.rdFull.Size = New System.Drawing.Size(113, 17)
Me.rdFull.TabIndex = 2
Me.rdFull.TabStop = True
Me.rdFull.Text = "Fully UnProcessed"
Me.rdFull.UseVisualStyleBackColor = True
'
'txtEndDate
'
Me.txtEndDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtEndDate.Location = New System.Drawing.Point(404, 19)
Me.txtEndDate.Name = "txtEndDate"
Me.txtEndDate.Size = New System.Drawing.Size(93, 20)
Me.txtEndDate.TabIndex = 1
'
'txtStartDate
'
Me.txtStartDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
Me.txtStartDate.Location = New System.Drawing.Point(145, 19)
Me.txtStartDate.Name = "txtStartDate"
Me.txtStartDate.Size = New System.Drawing.Size(96, 20)
Me.txtStartDate.TabIndex = 0
'
'Splitter1
'
Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
Me.Splitter1.Location = New System.Drawing.Point(0, 70)
Me.Splitter1.Name = "Splitter1"
Me.Splitter1.Size = New System.Drawing.Size(1007, 3)
Me.Splitter1.TabIndex = 4
Me.Splitter1.TabStop = False
'
'Panel2
'
Me.Panel2.Controls.Add(Me.LodgmentPositionViewer)
Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
Me.Panel2.Location = New System.Drawing.Point(0, 73)
Me.Panel2.Name = "Panel2"
Me.Panel2.Size = New System.Drawing.Size(1007, 409)
Me.Panel2.TabIndex = 5
'
'LodgmentPositionViewer
'
Me.LodgmentPositionViewer.ActiveViewIndex = -1
Me.LodgmentPositionViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
Me.LodgmentPositionViewer.DisplayGroupTree = False
Me.LodgmentPositionViewer.Dock = System.Windows.Forms.DockStyle.Fill
Me.LodgmentPositionViewer.Location = New System.Drawing.Point(0, 0)
Me.LodgmentPositionViewer.Name = "LodgmentPositionViewer"
Me.LodgmentPositionViewer.SelectionFormula = ""
Me.LodgmentPositionViewer.Size = New System.Drawing.Size(1007, 409)
Me.LodgmentPositionViewer.TabIndex = 1
Me.LodgmentPositionViewer.ViewTimeSelectionFormula = ""
'
'frmLodgmentPosition2
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(1007, 482)
Me.Controls.Add(Me.Panel2)
Me.Controls.Add(Me.Splitter1)
Me.Controls.Add(Me.Panel1)
Me.Name = "frmLodgmentPosition2"
Me.Text = "frmLodgmentPosition2"
Me.Panel1.ResumeLayout(False)
Me.GroupBox1.ResumeLayout(False)
Me.GroupBox1.PerformLayout()
Me.Panel2.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents lblEndDate As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rdPart As System.Windows.Forms.RadioButton
    Friend WithEvents rdFull As System.Windows.Forms.RadioButton
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents LodgmentPositionViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
