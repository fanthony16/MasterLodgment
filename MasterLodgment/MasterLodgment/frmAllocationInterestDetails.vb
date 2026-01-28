Imports System.Text
Public Class frmAllocationInterestDetails
    Dim startDate As Date, myDt As DataTable
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click


        If Me.rdProcessed.Checked = True Then
            saveRecord()
        ElseIf Me.rdUnprocessed.Checked = True Then
            saveRecordUnprocessed()
        End If


    End Sub

    Private Sub saveRecord()

        If myDt.Rows.Count = 0 Then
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

                Dim str As New StringBuilder
                'Dim i As Integer = 0

                myWriter.Write(myDt.Columns(5).ColumnName & ",")
                myWriter.Write(myDt.Columns(4).ColumnName & ",")
                myWriter.Write(myDt.Columns(6).ColumnName & ",")

                myWriter.Write(myDt.Columns(3).ColumnName & ",")
                myWriter.Write(myDt.Columns(0).ColumnName & ",")
                myWriter.Write(myDt.Columns(1).ColumnName & ",")
                myWriter.Write(myDt.Columns(7).ColumnName & ",")
                myWriter.Write(myDt.Columns(8).ColumnName & ",")
                myWriter.Write(myDt.Columns(9).ColumnName)


               


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < myDt.Rows.Count

                    myWriter.Write(myDt.Rows(i).Item("FullName").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("PIN").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("EmployerName").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("intlodgementid").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("Contribution").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("AccruedInterest").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("MainValueDate").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("Movement Date").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("DaysInAllocation").ToString())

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


    Private Sub saveRecordUnprocessed()

        If myDt.Rows.Count = 0 Then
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

                Dim str As New StringBuilder
                'Dim i As Integer = 0

                myWriter.Write(myDt.Columns(0).ColumnName & ",")
                myWriter.Write(myDt.Columns(1).ColumnName & ",")
                myWriter.Write(myDt.Columns(2).ColumnName & ",")

                myWriter.Write(myDt.Columns(3).ColumnName & ",")
                myWriter.Write(myDt.Columns(4).ColumnName & ",")
                myWriter.Write(myDt.Columns(5).ColumnName & ",")
                myWriter.Write(myDt.Columns(6).ColumnName & ",")
                myWriter.Write(myDt.Columns(7).ColumnName & ",")
                myWriter.Write(myDt.Columns(8).ColumnName & ",")
                myWriter.Write(myDt.Columns(9).ColumnName & ",")
                myWriter.Write(myDt.Columns(10).ColumnName)





                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < myDt.Rows.Count

                    myWriter.Write(myDt.Rows(i).Item(0).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(1).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(2).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(3).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(4).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(5).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(6).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(7).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(8).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(9).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(10).ToString())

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

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        Labeltimer.Text = sTime

        If ProgressBar.Value = ProgressBar.Maximum Then
            ProgressBar.Value = 0
        End If
        ProgressBar.PerformStep()

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork


        Dim gn As New General
        gn.getIBSConnection()

        If Me.rdProcessed.Checked = True Then

            e.Result = gn.getContributionInterestDetails(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text))

        ElseIf Me.rdUnprocessed.Checked = True Then

            e.Result = gn.getContributionUnprocessedInterestDetails(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text))

        End If
        'conn.Close()

        'getContributionUnprocessedInterestDetails


    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted


        If Me.rdProcessed.Checked = True Then

            Dim dt As New DataTable, counter As Integer
            dt = e.Result
            myDt = dt
            gridInterest.DataSource = Nothing
            gridInterest.Columns.Clear()
            gridInterest.Rows.Clear()
            gridInterest.ColumnCount = 9
            gridInterest.AllowUserToAddRows = False

            gridInterest.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            gridInterest.Columns(0).HeaderText = "Full Name"
            gridInterest.Columns(0).Width = 300


            gridInterest.Columns(1).HeaderText = "PIN"
            gridInterest.Columns(1).Width = 100


            gridInterest.Columns(2).HeaderText = "Employer Name"
            gridInterest.Columns(2).Width = 300
            gridInterest.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


            gridInterest.Columns(3).HeaderText = "Logdment ID"
            gridInterest.Columns(3).Width = 100
            gridInterest.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


            gridInterest.Columns(4).HeaderText = "Contribution Amount"
            gridInterest.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
            gridInterest.Columns(4).DefaultCellStyle.Format = "###,0##.00"
            gridInterest.Columns(4).Width = 150


            gridInterest.Columns(5).HeaderText = "Interest Amount"
            gridInterest.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
            gridInterest.Columns(5).DefaultCellStyle.Format = "###,0##.00"
            gridInterest.Columns(5).Width = 150

            gridInterest.Columns(6).HeaderText = "Value Date"
            gridInterest.Columns(6).Width = 100
            gridInterest.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

            gridInterest.Columns(7).HeaderText = "Processed Date"
            gridInterest.Columns(7).Width = 100
            gridInterest.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

            gridInterest.Columns(8).HeaderText = "No Of Days in Allocation"
            gridInterest.Columns(8).Width = 200
            gridInterest.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


            Do While counter < dt.Rows.Count

                Dim row As Object() = New Object() {dt.Rows(counter).Item("FullName"), dt.Rows(counter).Item("PIN"), dt.Rows(counter).Item("EmployerName"), dt.Rows(counter).Item("intlodgementid"), dt.Rows(counter).Item("Contribution"), dt.Rows(counter).Item("AccruedInterest"), dt.Rows(counter).Item("MainValueDate"), dt.Rows(counter).Item("Movement Date"), dt.Rows(counter).Item("DaysInAllocation")}

                gridInterest.Rows.Add(row)
                counter = counter + 1

            Loop

            Dim lnk As New DataGridViewCheckBoxColumn
            lnk.FalseValue = 0
            lnk.HeaderText = "Select"
            lnk.Selected = False
            lnk.Visible = True

            gridInterest.Columns.Add(lnk)
            gridInterest.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray

            gridInterest.ClearSelection()

        ElseIf Me.rdUnprocessed.Checked = True Then


            Dim dt As New DataTable, i As Integer = 0, selAmount As Double, selInterest As Double
            dt = e.Result
            myDt = dt
            gridInterest.DataSource = Nothing
            gridInterest.Columns.Clear()
            gridInterest.Rows.Clear()
            gridInterest.DataSource = dt

            Do While i < dt.Rows.Count

                selAmount = selAmount + dt.Rows(i).Item(3)
                selInterest = selInterest + dt.Rows(i).Item(10)
                i = i + 1

            Loop

            lblAmount.Text = "Total Contribution Moved := " & selAmount.ToString("N###,0##.00") & "  : Total Accrued Interest Selected := " & selInterest.ToString("N###,0##.00") & " Of" & dt.Rows.Count & " Records"




        End If


       
        ProgressBar.Value = 100
        Timer1.Stop()


    End Sub


    Private Sub cnmGenerateCSV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmGenerateCSV.Click
        saveRecord()
    End Sub

    Private Sub gridInterest_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridInterest.CellClick


        If e.ColumnIndex = 9 Then
            If CBool(Me.gridInterest.Rows(e.RowIndex).Cells(9).Value) = False Then
                Me.gridInterest.Rows(e.RowIndex).Cells(9).Value = True
            Else
                Me.gridInterest.Rows(e.RowIndex).Cells(9).Value = False
            End If

            calSelectedItem()
        Else

        End If

    End Sub

    Private Sub gridInterest_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridInterest.CellContentClick

    End Sub

    Private Sub gridInterest_CellMouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles gridInterest.CellMouseDown

        If e.Button = Windows.Forms.MouseButtons.Right Then

            gridInterest.ContextMenuStrip = Me.gridcontextMenu

        End If


    End Sub

    Private Sub mnuTagSelected_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim selCount As Integer = 0
        ' For Each cell In Me.gridContribution.SelectedCells
        For Each row In Me.gridInterest.SelectedRows
            ' MsgBox("" & " " & cell.RowIndex & " " & cell.ColumnIndex)
            If CBool(Me.gridInterest.Rows(row.Index).Cells(9).Value) = False Then
                Me.gridInterest.Rows(row.Index).Cells(9).Value = True
            End If

            calSelectedItem()
            ' selCount = selCount + 1

        Next


    End Sub

    Private Sub calSelectedItem()
        Dim i As Integer = 0, selAmount As Double, selInterest As Double

        Do While i < myDt.Rows.Count

            '  If actionType = 0 Then

            If CBool(Me.gridInterest.Rows(i).Cells(9).Value) = True Then
                selAmount = selAmount + CDbl(Me.gridInterest.Rows(i).Cells(4).Value)
                selInterest = selInterest + CDbl(Me.gridInterest.Rows(i).Cells(5).Value)
            Else

            End If

            'ElseIf actionType = 1 Then

            'If CBool(Me.gridInterest.Rows(i).Cells(11).Value) = True Then
            '    selAmount = selAmount + CDbl(Me.gridInterest.Rows(i).Cells(5).Value)
            'Else

            'End If

            'End If

            i = i + 1

        Loop

        lblAmount.Text = "Total Contribution Selected := " & selAmount.ToString("N###,0##.00") & "  : Total Accrued Interest Selected := " & selInterest.ToString("N###,0##.00") & " Of" & myDt.Rows.Count & " Records"
        ' lblAmount.Text = selInterest.ToString("N###,0##.00") & " of " & myDt.Rows.Count & " Records"


    End Sub

    Private Sub TagAll()
        ' MsgBox("Enter Here Now")
        Dim i As Integer = 0
        Do While i < myDt.Rows.Count

            gridInterest.Rows(i).Cells(9).Value = True
            i = i + 1
        Loop
        calSelectedItem()

    End Sub

    Private Sub UnTagAll()

        Dim i As Integer = 0
        Do While i < myDt.Rows.Count

            gridInterest.Rows(i).Cells(9).Value = False
            i = i + 1
        Loop
        calSelectedItem()

    End Sub

    Private Sub cnmTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmTagAll.Click

        TagAll()

    End Sub

    Private Sub cnmUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmUnTagAll.Click

        UnTagAll()

    End Sub

    Private Sub cnmTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmTag.Click



        Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim selCount As Integer = 0
        ' For Each cell In Me.gridContribution.SelectedCells
        For Each row In Me.gridInterest.SelectedRows
            ' MsgBox("" & " " & cell.RowIndex & " " & cell.ColumnIndex)
            If CBool(Me.gridInterest.Rows(row.Index).Cells(9).Value) = False Then
                Me.gridInterest.Rows(row.Index).Cells(9).Value = True
            End If

            calSelectedItem()
            ' selCount = selCount + 1

        Next

    End Sub

    Private Sub cnmUnTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmUnTag.Click

        Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim selCount As Integer = 0
        ' For Each cell In Me.gridContribution.SelectedCells
        For Each row In Me.gridInterest.SelectedRows
            ' MsgBox("" & " " & cell.RowIndex & " " & cell.ColumnIndex)
            If CBool(Me.gridInterest.Rows(row.Index).Cells(9).Value) = True Then
                Me.gridInterest.Rows(row.Index).Cells(9).Value = False
            End If

            calSelectedItem()
            ' selCount = selCount + 1

        Next

    End Sub
End Class