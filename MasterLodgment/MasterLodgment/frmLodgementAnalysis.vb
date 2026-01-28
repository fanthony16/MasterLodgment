Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text

Public Class frmLodgementAnalysis
    Dim startDate As DateTime = DateTime.Now
    Dim SFD As New System.Windows.Forms.SaveFileDialog
    Dim SaveData As New DataTable
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork


        Dim conn As New SqlClient.SqlConnection

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_LodgmentAnalysis", conn)
            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.StoredProcedure

            If Me.rdFull.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
                myCommand.Parameters("@Status").Value = 1

            ElseIf Me.rdPart.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
                myCommand.Parameters("@Status").Value = 0

            ElseIf Me.rdIdFull.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
                myCommand.Parameters("@Status").Value = 2

            ElseIf Me.rdIdPart.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
                myCommand.Parameters("@Status").Value = 3



            Else
            End If

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "LodgmentAnalysis")
            dtUser = dsUser.Tables("LodgmentAnalysis")
            e.Result = dtUser

        Catch ex As Exception

            '  MsgBox("" & ex.Message)

        End Try

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Dim i As Integer
        Dim a As New DataTable
        a = e.Result
        SaveData = a

        DataGrid1.DataSource = a
        DataGrid1.AlternatingBackColor = Color.LightGray


        If a.Rows.Count = 0 Then
            MsgBox("No Records Found ", MsgBoxStyle.Information)
            DataGrid1.DataSource = a

        Else
        End If
        Dim lodgement As Double
        Dim Processed As Double
        Dim UnProcessed As Double

        Do While i < a.Rows.Count
            lodgement = lodgement + (a.Rows(i).Item("Balance"))
            Processed = Processed + (a.Rows(i).Item("Processed_Fund"))
            UnProcessed = UnProcessed + (a.Rows(i).Item("Outstanding_Fund"))
            i = i + 1
        Loop
        'For i = 0 To a.Rows.Count - 1
        '    lodgement = lodgement + (a.Rows(i).Item("Balance"))
        '    Processed = Processed + (a.Rows(i).Item("Processed_Fund"))
        '    UnProcessed = UnProcessed + (a.Rows(i).Item("Outstanding_Fund"))
        'Next
        Me.txttotal.Text = lodgement.ToString("N###,0##.00")
        Me.txtProcessed.Text = Processed.ToString("N###,0##.00")
        Me.txtUnProcessed.Text = UnProcessed.ToString("N###,0##.00")
        lblRow.Visible = True
        lblRowCount1.Visible = True
        lblRowCount1.Text = "Total Lodgement Fetech is " & " " & a.Rows.Count.ToString

      



        ProgressBar.Value = 100
        Timer1.Stop()


    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'Dim sTime As String
        'Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        'sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        'Labeltimer.Text = sTime
        If ProgressBar.Value = ProgressBar.Maximum Then
            ProgressBar.Value = 0
        End If
        ProgressBar.PerformStep()
    End Sub

    Private Sub frmLodgementAnalysis_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblRowCount1.Visible = False
        lblRow.Visible = False
        LabelProgress.Visible = False
    End Sub

    Private Sub btnLoad_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoad.MouseHover
        Me.ToolTip1.SetToolTip(btnLoad, "Search")
    End Sub
    Private Sub txtSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSave.Click

        saveRecord()

        'BackgroundWorker1.RunWorkerAsync()
        'Timer1.Start()
    End Sub
    Private Sub saveRecord()


        If SaveData.Rows.Count = 0 Then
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
                Dim col As Integer = SaveData.Columns.Count
                'Dim dt As DataTable = dsUser.Tables(0)
                Dim dt As DataTable = SaveData
                Dim myString As New StringBuilder

                Dim j As Integer = 0
                Do While j < dt.Rows.Count
                    Do While i < col

                        If IsDBNull(dt.Rows(j).Item(i)) = False Then
                            myWriter.Write(dt.Rows(j).Item(i).ToString())
                        End If

                        If i < col - 1 Then
                            myWriter.Write(",")
                        End If
                        i = i + 1
                    Loop
                    myWriter.Write(myWriter.NewLine)
                    i = 0
                    j = j + 1
                Loop
                myWriter.Close()
                MsgBox("Record Exported Successfully")
                ProgressBar.Value = 100
                Timer1.Stop()
            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If

    End Sub
















    Private Sub ExportDatasetToCsv(ByVal MyDataSet As DataSet)
        Dim i As Integer = 0
        Dim col As Integer = MyDataSet.Tables(0).Columns.Count
        '  Declaration of Variables
        Dim dt As DataTable = MyDataSet.Tables(0)

        Dim myString As New StringBuilder
        Dim bFirstRecord As Boolean = True
        Dim myWriter As New System.IO.StreamWriter("C:\MyTestCSV.csv")

        Try
            ' For Each dt In MyDataSet.Tables
            ' Dim dr As New DataRow
            For Each dr As DataRow In dt.Rows
                Do While i < col

                    If IsDBNull(dr(i)) = False Then

                        myWriter.Write(dr(i).ToString)

                    End If

                    If i < col - 1 Then

                        myWriter.Write(",")

                    End If

                    i = i + 1
                Loop
                myWriter.Write(myWriter.NewLine)

            Next
            myWriter.Close()

            '  Next

        Catch ex As Exception

        End Try








        ' bFirstRecord = True        For Each field As Object In dr.ItemArray          If Not bFirstRecord Then             myString.AppendText(",")          End If              myString.AppendText(field.ToString)             bFirstRecord = False       Next      'New Line to differentiate next row       myString.AppendText(Environment.NewLine)    Next  NextCatch ex As Exception    MsgBox (ex.Message)End Try'Write the String to the Csv FilemyWriter.WriteLine(myString)'Clean upmyWriter.Close()


    End Sub













End Class