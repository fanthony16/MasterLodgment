<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUploadReconciliation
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUploadReconciliation))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.rdFee = New System.Windows.Forms.RadioButton
        Me.rdGross = New System.Windows.Forms.RadioButton
        Me.btnShowGL = New System.Windows.Forms.Button
        Me.lblSelectedValue = New System.Windows.Forms.Label
        Me.btnFind = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtDate = New System.Windows.Forms.DateTimePicker
        Me.cbImportype = New System.Windows.Forms.ComboBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblGLTotal = New System.Windows.Forms.Label
        Me.gridGL = New System.Windows.Forms.DataGrid
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.lblEnpowerTotal = New System.Windows.Forms.Label
        Me.gridEnpower = New System.Windows.Forms.DataGrid
        Me.Label5 = New System.Windows.Forms.Label
        Me.lblDiff = New System.Windows.Forms.Label
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.gridGL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.gridEnpower, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdFee)
        Me.GroupBox1.Controls.Add(Me.rdGross)
        Me.GroupBox1.Controls.Add(Me.btnFind)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtDate)
        Me.GroupBox1.Controls.Add(Me.cbImportype)
        Me.GroupBox1.Controls.Add(Me.btnShowGL)
        Me.GroupBox1.Controls.Add(Me.lblSelectedValue)
        Me.GroupBox1.Location = New System.Drawing.Point(3, -3)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(1023, 46)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'rdFee
        '
        Me.rdFee.AutoSize = True
        Me.rdFee.Location = New System.Drawing.Point(865, 16)
        Me.rdFee.Name = "rdFee"
        Me.rdFee.Size = New System.Drawing.Size(114, 20)
        Me.rdFee.TabIndex = 50
        Me.rdFee.TabStop = True
        Me.rdFee.Text = "Enpower Fee/Vat"
        Me.rdFee.UseVisualStyleBackColor = True
        '
        'rdGross
        '
        Me.rdGross.AutoSize = True
        Me.rdGross.Location = New System.Drawing.Point(740, 15)
        Me.rdGross.Name = "rdGross"
        Me.rdGross.Size = New System.Drawing.Size(100, 20)
        Me.rdGross.TabIndex = 49
        Me.rdGross.TabStop = True
        Me.rdGross.Text = "Enpower Gross"
        Me.rdGross.UseVisualStyleBackColor = True
        '
        'btnShowGL
        '
        Me.btnShowGL.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowGL.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnShowGL.Location = New System.Drawing.Point(588, 14)
        Me.btnShowGL.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnShowGL.Name = "btnShowGL"
        Me.btnShowGL.Size = New System.Drawing.Size(30, 22)
        Me.btnShowGL.TabIndex = 48
        Me.btnShowGL.UseVisualStyleBackColor = True
        '
        'lblSelectedValue
        '
        Me.lblSelectedValue.AutoSize = True
        Me.lblSelectedValue.Location = New System.Drawing.Point(631, 16)
        Me.lblSelectedValue.Name = "lblSelectedValue"
        Me.lblSelectedValue.Size = New System.Drawing.Size(65, 16)
        Me.lblSelectedValue.TabIndex = 47
        Me.lblSelectedValue.Text = "selectValue"
        Me.lblSelectedValue.Visible = False
        '
        'btnFind
        '
        Me.btnFind.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFind.Image = Global.MasterLodgment.My.Resources.Resources.BINOCULR
        Me.btnFind.Location = New System.Drawing.Point(985, 16)
        Me.btnFind.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnFind.Name = "btnFind"
        Me.btnFind.Size = New System.Drawing.Size(30, 22)
        Me.btnFind.TabIndex = 46
        Me.btnFind.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 16)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Value Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(194, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(129, 16)
        Me.Label1.TabIndex = 44
        Me.Label1.Text = "Select Data Import Type"
        '
        'txtDate
        '
        Me.txtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txtDate.Location = New System.Drawing.Point(76, 14)
        Me.txtDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDate.Name = "txtDate"
        Me.txtDate.Size = New System.Drawing.Size(104, 20)
        Me.txtDate.TabIndex = 43
        '
        'cbImportype
        '
        Me.cbImportype.FormattingEnabled = True
        Me.cbImportype.Location = New System.Drawing.Point(329, 13)
        Me.cbImportype.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cbImportype.Name = "cbImportype"
        Me.cbImportype.Size = New System.Drawing.Size(367, 24)
        Me.cbImportype.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.lblGLTotal)
        Me.GroupBox2.Controls.Add(Me.gridGL)
        Me.GroupBox2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox2.Location = New System.Drawing.Point(3, 43)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(506, 539)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "General Ledger Import"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(3, 515)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Total >>>>"
        '
        'lblGLTotal
        '
        Me.lblGLTotal.AutoSize = True
        Me.lblGLTotal.Location = New System.Drawing.Point(95, 515)
        Me.lblGLTotal.Name = "lblGLTotal"
        Me.lblGLTotal.Size = New System.Drawing.Size(14, 16)
        Me.lblGLTotal.TabIndex = 3
        Me.lblGLTotal.Text = "0"
        '
        'gridGL
        '
        Me.gridGL.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridGL.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridGL.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridGL.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridGL.DataMember = ""
        Me.gridGL.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridGL.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridGL.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridGL.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridGL.Location = New System.Drawing.Point(6, 13)
        Me.gridGL.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridGL.Name = "gridGL"
        Me.gridGL.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridGL.Size = New System.Drawing.Size(494, 495)
        Me.gridGL.TabIndex = 2
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.lblEnpowerTotal)
        Me.GroupBox3.Controls.Add(Me.gridEnpower)
        Me.GroupBox3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox3.Location = New System.Drawing.Point(513, 43)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(512, 539)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Enpower Upload"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 515)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(62, 16)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Total >>>>"
        '
        'lblEnpowerTotal
        '
        Me.lblEnpowerTotal.AutoSize = True
        Me.lblEnpowerTotal.Location = New System.Drawing.Point(97, 515)
        Me.lblEnpowerTotal.Name = "lblEnpowerTotal"
        Me.lblEnpowerTotal.Size = New System.Drawing.Size(14, 16)
        Me.lblEnpowerTotal.TabIndex = 4
        Me.lblEnpowerTotal.Text = "0"
        '
        'gridEnpower
        '
        Me.gridEnpower.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridEnpower.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridEnpower.CaptionFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridEnpower.CaptionForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridEnpower.DataMember = ""
        Me.gridEnpower.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridEnpower.GridLineColor = System.Drawing.SystemColors.ActiveCaption
        Me.gridEnpower.HeaderFont = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gridEnpower.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.gridEnpower.Location = New System.Drawing.Point(9, 12)
        Me.gridEnpower.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gridEnpower.Name = "gridEnpower"
        Me.gridEnpower.ParentRowsBackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.gridEnpower.Size = New System.Drawing.Size(494, 497)
        Me.gridEnpower.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(397, 585)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(128, 18)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Total Difference>>>>"
        '
        'lblDiff
        '
        Me.lblDiff.AutoSize = True
        Me.lblDiff.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiff.ForeColor = System.Drawing.Color.Red
        Me.lblDiff.Location = New System.Drawing.Point(533, 585)
        Me.lblDiff.Name = "lblDiff"
        Me.lblDiff.Size = New System.Drawing.Size(16, 18)
        Me.lblDiff.TabIndex = 5
        Me.lblDiff.Text = "0"
        '
        'frmUploadReconciliation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1029, 610)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblDiff)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUploadReconciliation"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Enpower / General Ledger Import Reconciliation"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.gridGL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.gridEnpower, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cbImportype As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnFind As System.Windows.Forms.Button
    Friend WithEvents lblSelectedValue As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rdFee As System.Windows.Forms.RadioButton
    Friend WithEvents rdGross As System.Windows.Forms.RadioButton
    Friend WithEvents btnShowGL As System.Windows.Forms.Button
    Friend WithEvents gridGL As System.Windows.Forms.DataGrid
    Friend WithEvents gridEnpower As System.Windows.Forms.DataGrid
    Friend WithEvents lblGLTotal As System.Windows.Forms.Label
    Friend WithEvents lblEnpowerTotal As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblDiff As System.Windows.Forms.Label
End Class
