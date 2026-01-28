Public Class frmInterestModule
    Dim dtUser As New DataTable
    Dim startDate As DateTime
    

    

    Private Sub chkSearch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If Me.chkSearch.Checked = True Then

            Me.txtClientName.Enabled = True

        Else

            Me.txtClientName.Enabled = False

        End If

    End Sub

   

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    

    


    Private Sub saveRecord()


        If dtUser.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New System.Text.StringBuilder
                'Dim i As Integer = 0

                Do While i < dtUser.Columns.Count

                    If i = dtUser.Columns.Count - 1 Then
                        myWriter.Write(dtUser.Columns(i).ColumnName)
                    Else
                        myWriter.Write(dtUser.Columns(i).ColumnName & ",")
                    End If

                    i = i + 1
                Loop


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < dtUser.Rows.Count

                    myWriter.Write(dtUser.Rows(i).Item("id_journaldetail").ToString() & ",")
                    myWriter.Write(dtUser.Rows(i).Item("valuedate").ToString() & ",")
                    myWriter.Write(dtUser.Rows(i).Item("transactiondate").ToString() & ",")
                    myWriter.Write(dtUser.Rows(i).Item("balance").ToString() & ",")
                    myWriter.Write(dtUser.Rows(i).Item("processed_fund").ToString() & ",")
                    myWriter.Write(dtUser.Rows(i).Item("oustanding").ToString() & ",")
                    myWriter.Write(dtUser.Rows(i).Item("EmployerName").ToString())
                   

                    myWriter.Write(myWriter.NewLine)

                    i = i + 1
                Loop

                myWriter.Close()
                MsgBox("Record Exported Successfully")

            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If
    End Sub

   

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        saveRecord()

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Dim dsUser As New DataSet
        Dim lodgmentInterest As New ReconLodgments
        Dim acType As Char, rtype As Integer
        Dim AccountType As String = Me.cbDisplay.Text
        AccountType = "A"
        Select Case AccountType

            Case Is = "Allocation"

                acType = "A"

            Case Is = "Reconciliation"

                acType = "R"

            Case Is = "ALL"

                acType = "L"

        End Select

        If Me.chkSearch.Checked = True Then
        Else
            Me.lblClientID.Text = 0
        End If
        dsUser = lodgmentInterest.getLodgmentInterest(cont_string, CInt(Me.lblClientID.Text), CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), acType, 0)
        dtUser = dsUser.Tables("ContributionInterest")
        'gridViewLodgments.DataSource = dtUser
        e.Result = dtUser

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Dim myData As New DataTable
        myData = e.Result
        gridViewLodgments.DataSource = dtUser

        'dtData = myData
        'DataGrid1.DataSource = myData
        'DataGrid1.AlternatingBackColor = Color.LightGray
        ' DataGrid1.Anchor.Top()

        ProgressBar.Value = 100
        Timer1.Stop()

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")

        lblTimer.Text = sTime

       
        If ProgressBar.Value = ProgressBar.Maximum Then
            ProgressBar.Value = 0
        End If
        ProgressBar.PerformStep()

    End Sub

    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(btnSave, "Save To File")
    End Sub

    Private Sub btnFind_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ToolTip1.SetToolTip(btnFind, "Find Lodgments")
    End Sub

   
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        Me.lblTimer.Visible = True
        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub txtClientName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClientName.LostFocus

        Dim employers As New frmInternalControl
        Dim i As Integer
        If Me.txtClientName.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtClientName.Text = UCase(txtClientName.Text)
        Me.cbClients.Items.Clear()

        For i = 0 To employers.get_employers(Me.txtClientName.Text).Rows.Count - 1
            Me.cbClients.Items.Add(employers.get_employers(Me.txtClientName.Text).Rows(i).Item(1))
        Next

    End Sub

    Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbClients.SelectedIndexChanged

        Try

            Dim interest As New ReconLodgments
            Me.lblClientID.Text = interest.getClientID(cont_string, Me.cbClients.Text).ToString

        Catch ex As Exception

        End Try
       


    End Sub

    Private Sub btnCalculate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculate.Click
        Try

            Dim interest As New ReconLodgments
            interest.calCulateInterest(CDate(txtDateCalculate.Text), cont_string)
            MsgBox("Completed", MsgBoxStyle.Information)

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub gridViewLodgments_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridViewLodgments.CellClick
        Dim dsUser As New DataSet
        Dim lodgmentCore As New ReconLodgments
        Dim i As New frmContributionInterestDetails

        'If (Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString) <> "" Then
        If e.ColumnIndex = 0 And (Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString) <> "" Then

            dsUser = lodgmentCore.getInterestDetail(cont_string, (CInt(Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value)))
            i.dsUser = dsUser
            i.Show()

            ' MsgBox("" & lodgmentID)
            '   MsgBox("" & Me.DataGridView1.Rows(e.RowIndex).Cells(0).Value)

        Else
            Exit Sub
        End If

    End Sub

    Private Sub gridViewLodgments_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridViewLodgments.CellContentClick

    End Sub

    Private Sub frmInterestModule_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class