<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEnrollmentCorrectionDataSync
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
        Me.Splitter1 = New System.Windows.Forms.Splitter
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Splitter2 = New System.Windows.Forms.Splitter
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.gridChangedData = New System.Windows.Forms.DataGridView
        Me.btnRefresh = New System.Windows.Forms.Button
        Me.btnSync = New System.Windows.Forms.Button
        Me.btnTagAll = New System.Windows.Forms.Button
        Me.btnUnTagAll = New System.Windows.Forms.Button
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.gridChangedData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSync)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 442)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(822, 58)
        Me.Panel1.TabIndex = 0
        '
        'Splitter1
        '
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter1.Location = New System.Drawing.Point(0, 438)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(822, 4)
        Me.Splitter1.TabIndex = 1
        Me.Splitter1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnTagAll)
        Me.Panel2.Controls.Add(Me.btnUnTagAll)
        Me.Panel2.Controls.Add(Me.btnRefresh)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(822, 55)
        Me.Panel2.TabIndex = 2
        '
        'Splitter2
        '
        Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter2.Location = New System.Drawing.Point(0, 55)
        Me.Splitter2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(822, 4)
        Me.Splitter2.TabIndex = 3
        Me.Splitter2.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.gridChangedData)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 59)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(822, 379)
        Me.Panel3.TabIndex = 4
        '
        'gridChangedData
        '
        Me.gridChangedData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridChangedData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridChangedData.Location = New System.Drawing.Point(0, 0)
        Me.gridChangedData.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridChangedData.Name = "gridChangedData"
        Me.gridChangedData.Size = New System.Drawing.Size(822, 379)
        Me.gridChangedData.TabIndex = 0
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnRefresh.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Image = Global.MasterLodgment.My.Resources.Resources.Refresh
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(715, 15)
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(0)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(75, 28)
        Me.btnRefresh.TabIndex = 0
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'btnSync
        '
        Me.btnSync.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSync.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSync.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSync.Image = Global.MasterLodgment.My.Resources.Resources._118677_matte_grey_square_icon_arrows_arrow_circle_refresh
        Me.btnSync.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSync.Location = New System.Drawing.Point(654, 15)
        Me.btnSync.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnSync.Name = "btnSync"
        Me.btnSync.Size = New System.Drawing.Size(156, 28)
        Me.btnSync.TabIndex = 1
        Me.btnSync.Text = "Sychronizes Changes"
        Me.btnSync.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSync.UseVisualStyleBackColor = True
        '
        'btnTagAll
        '
        Me.btnTagAll.BackColor = System.Drawing.SystemColors.Control
        Me.btnTagAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTagAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnTagAll.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTagAll.Image = Global.MasterLodgment.My.Resources.Resources.tagAllicon
        Me.btnTagAll.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTagAll.Location = New System.Drawing.Point(12, 15)
        Me.btnTagAll.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnTagAll.Name = "btnTagAll"
        Me.btnTagAll.Size = New System.Drawing.Size(84, 27)
        Me.btnTagAll.TabIndex = 6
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
        Me.btnUnTagAll.Location = New System.Drawing.Point(104, 15)
        Me.btnUnTagAll.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btnUnTagAll.Name = "btnUnTagAll"
        Me.btnUnTagAll.Size = New System.Drawing.Size(100, 27)
        Me.btnUnTagAll.TabIndex = 5
        Me.btnUnTagAll.Text = "&Un-Tag All"
        Me.btnUnTagAll.UseVisualStyleBackColor = False
        '
        'frmEnrollmentCorrectionDataSync
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(822, 500)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Splitter2)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Splitter1)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "frmEnrollmentCorrectionDataSync"
        Me.Text = "PSA Enrollment PIN Error Correction And Enpower 4.0 Data Sync"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.gridChangedData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Splitter1 As System.Windows.Forms.Splitter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Splitter2 As System.Windows.Forms.Splitter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents gridChangedData As System.Windows.Forms.DataGridView
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnSync As System.Windows.Forms.Button
    Friend WithEvents btnTagAll As System.Windows.Forms.Button
    Friend WithEvents btnUnTagAll As System.Windows.Forms.Button
End Class
