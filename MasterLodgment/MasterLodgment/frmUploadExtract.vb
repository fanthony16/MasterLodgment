Imports System.Text
Public Class frmUploadExtract
    Public sdate As Date, edate As Date
    Dim startDate As Date, dtData As DataTable
    Public Function loadUpload(ByVal date1 As Date, ByVal date2 As Date) As DataTable

        Dim mycmd As New SqlClient.SqlCommand
        Dim con As New SqlClient.SqlConnection
        Dim dsUser As DataSet
        Dim dtUser As New DataTable
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        con.ConnectionString = cont_string
        con.Open()
        mycmd = con.CreateCommand
        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        MyDataAdapter = New SqlClient.SqlDataAdapter("ml_sp_uploadExtract", con)
        MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure

        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date1", _
             SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date1").Value = date1

        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date2", _
            SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date2").Value = date1

        dsUser = New DataSet()
        MyDataAdapter.Fill(dsUser, "lodgementSummary")
        dtUser = dsUser.Tables("lodgementSummary")
        dtData = dtUser
        Return dtUser

    End Function


    Public Sub loadGridView(ByVal dt As DataTable)

        Dim counter As Integer = 0

        gridUploadExtract.Columns.Clear()
        gridUploadExtract.Rows.Clear()
        gridUploadExtract.ColumnCount = 15
        gridUploadExtract.AllowUserToAddRows = False
        gridUploadExtract.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridUploadExtract.Columns(0).HeaderText = "Employer Name"
        gridUploadExtract.Columns(0).Width = 250

        gridUploadExtract.Columns(1).HeaderText = "Value Date"
        gridUploadExtract.Columns(1).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridUploadExtract.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(1).Width = 100

        gridUploadExtract.Columns(2).HeaderText = "Gross Amount"
        gridUploadExtract.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(2).DefaultCellStyle.Format = "###,0##.00"
        gridUploadExtract.Columns(2).Width = 150

        gridUploadExtract.Columns(3).HeaderText = "Net Amount"
        gridUploadExtract.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(3).DefaultCellStyle.Format = "###,0##.00"
        gridUploadExtract.Columns(3).Width = 150

        gridUploadExtract.Columns(4).HeaderText = "Vat"
        gridUploadExtract.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(4).DefaultCellStyle.Format = "###,0##.00"
        gridUploadExtract.Columns(4).Width = 150

        gridUploadExtract.Columns(5).HeaderText = "Unit Amount"
        gridUploadExtract.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(5).DefaultCellStyle.Format = "0##.0000"
        gridUploadExtract.Columns(5).Width = 150

        gridUploadExtract.Columns(6).HeaderText = "Unit Price"
        gridUploadExtract.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(6).DefaultCellStyle.Format = "#.0000"
        gridUploadExtract.Columns(6).Width = 150

        gridUploadExtract.Columns(7).HeaderText = "Process ID"
        gridUploadExtract.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridUploadExtract.Columns(7).Width = 200

        gridUploadExtract.Columns(8).HeaderText = "Fee"
        gridUploadExtract.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(8).DefaultCellStyle.Format = "###,0##.00"
        gridUploadExtract.Columns(8).Width = 150

        gridUploadExtract.Columns(9).HeaderText = "Lodgment ID"
        gridUploadExtract.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(9).Width = 150


        gridUploadExtract.Columns(10).HeaderText = "Min Processed Date"
        gridUploadExtract.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridUploadExtract.Columns(10).Width = 150


        gridUploadExtract.Columns(11).HeaderText = "Max Processed Date"
        gridUploadExtract.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridUploadExtract.Columns(11).Width = 150


        gridUploadExtract.Columns(12).HeaderText = "Initial Amount"
        gridUploadExtract.Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(12).DefaultCellStyle.Format = "###,0##.00"
        gridUploadExtract.Columns(12).Width = 150


        gridUploadExtract.Columns(13).HeaderText = "Final Amount"
        gridUploadExtract.Columns(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(13).DefaultCellStyle.Format = "###,0##.00"
        gridUploadExtract.Columns(13).Width = 150

        gridUploadExtract.Columns(14).HeaderText = "Process Status"
        gridUploadExtract.Columns(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUploadExtract.Columns(14).Width = 100




        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("employername"), dt.Rows(counter).Item("valuedate"), dt.Rows(counter).Item("grossamount"), dt.Rows(counter).Item("netamount"), dt.Rows(counter).Item("vat"), dt.Rows(counter).Item("unitvalue"), dt.Rows(counter).Item("unitprice"), dt.Rows(counter).Item("processid"), dt.Rows(counter).Item("Fee"), dt.Rows(counter).Item("LodgementID"), dt.Rows(counter).Item("MinProcessDate"), dt.Rows(counter).Item("MaxProcessDate"), dt.Rows(counter).Item("InitialAmount"), dt.Rows(counter).Item("FinalAmount"), dt.Rows(counter).Item("ProcessStatus")}

            gridUploadExtract.Rows.Add(row)


            counter = counter + 1

        Loop

        gridUploadExtract.ClearSelection()

    End Sub

    Public Sub loadExtract()
        loadGridView(Me.loadUpload(sdate, edate))
    End Sub

    Private Sub frmUploadExtract_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '  loadGridView(Me.loadUpload(sdate, edate))
    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        sdate = CDate(Me.txtStartDate.Text)
        edate = CDate(Me.txtEndDate.Text)
        'loadGridView(Me.loadUpload(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text)))
        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()


    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Dim mycmd As New SqlClient.SqlCommand
        Dim con As New SqlClient.SqlConnection
        Dim dsUser As DataSet
        Dim dtUser As New DataTable
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        con.ConnectionString = cont_string
        con.Open()
        mycmd = con.CreateCommand
        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        MyDataAdapter = New SqlClient.SqlDataAdapter("ml_sp_uploadExtract", con)
        MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure

        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date1", _
             SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date1").Value = CDate(sdate)

        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date2", _
            SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date2").Value = CDate(edate)

        dsUser = New DataSet()
        MyDataAdapter.Fill(dsUser, "UploadExtract")
        dtUser = dsUser.Tables("UploadExtract")
        e.Result = dtUser

        'Return dtUser

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted


        Dim dt As New DataTable
        dtData = e.Result
        loadGridView(e.Result)
        lblRecordCount.Text = "" & e.Result.Rows.Count & " Record(s) Fetched."
        lblRecordCount.Visible = True
        ProgressBar.Value = 100
        Timer1.Stop()


    End Sub

    Private Sub StatusStrip1_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs)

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

    Private Sub Panel3_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked

        If dtData.Rows.Count = 0 Then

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
                Dim col As Integer = dtData.Columns.Count
                'Dim dt As DataTable = dsUser.Tables(0)
                Dim dt As DataTable = dtData
                Dim myString As New StringBuilder

                myWriter.Write("Employer Name" & ",")
                myWriter.Write("Value Date" & ",")
                myWriter.Write("Gross Amount" & ",")
                myWriter.Write("Net Amount" & ",")
                myWriter.Write("Vat Amount" & ",")
                myWriter.Write("Unit Value" & ",")
                myWriter.Write("Unit Price" & ",")
                myWriter.Write("Process ID" & ",")
                myWriter.Write("Fee" & ",")
                myWriter.Write("Lodgement ID" & ",")
                myWriter.Write("Min Processed Date" & ",")
                myWriter.Write("Max Processed Date" & ",")
                myWriter.Write("Initial Amount" & ",")
                myWriter.Write("Final Amount" & ",")
                myWriter.Write("Processe Status")
                myWriter.Write(myWriter.NewLine)
                Dim j As Integer = 0
                Do While j < dt.Rows.Count
                    Do While i < col

                        If IsDBNull(dt.Rows(j).Item(i)) = False Then
                            myWriter.Write(dt.Rows(j).Item(i).ToString().Replace(",", ""))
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

          Private Sub frmUploadExtract_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.MouseLeave

          End Sub
End Class