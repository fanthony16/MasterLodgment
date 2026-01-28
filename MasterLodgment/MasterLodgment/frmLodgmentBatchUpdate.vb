Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Imports System
Imports System.Threading


Public Class frmLodgmentBatchUpdate
    Dim startDate As DateTime
    Dim Thread As System.Threading.Thread
    Dim buttonClick As Integer = 0
    Dim dtExp As New DataTable
    Delegate Sub SetTextCallback(ByVal [text] As String)
    ' Public cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug;Connect Timeout=1000"
    Dim path_Active As String = "c:\MasterLodgementLog\"
    Dim timea As String
    Dim ddate As New Date
    Private Sub frmLodgmentBatchUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.gridException.ContextMenuStrip = Me.ContextMenuStrip1
        Try
            getUploads(0)
            Me.lblUpperCount.Visible = False
            Me.Label5.Visible = False
            Me.lblUpdateStatus.Visible = False
            Me.lblException.Visible = False
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub


    Public Sub getUploads(ByVal status As Integer)
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try

            Dim myCommand As New SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            If status = 1 Then

                myCommand = New SqlClient.SqlCommand("select  *  from tblmlupdate where status = '0' order by txtbatchref ", myConnection)
            ElseIf status = 0 Then

                myCommand = New SqlClient.SqlCommand("select top 20 *  from tblmlupdate where status = '0' order by txtbatchref ", myConnection)

            End If




            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.Text



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "UnUpdatable")
            dtUser = dsUser.Tables("UnUpdatable")
            dtExp = dtUser
            ' gridException.DataSource = dtUser


            gridException.SetDataBinding(dsUser, "UnUpdatable")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "UnUpdatable"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            'Dim aCol3 As New DataGridTextBoxColumn
            'Dim aCol4 As New DataGridTextBoxColumn
            'Dim aCol5 As New DataGridTextBoxColumn
            'Dim aCol6 As New DataGridTextBoxColumn
            'Dim aCol7 As New DataGridTextBoxColumn
            With aCol0
                .MappingName = "intLodgementID"
                .HeaderText = "Logdment ID"
                .ReadOnly = True
                .Width = 70
            End With
            With aCol1
                .MappingName = "txtbatchref"
                .HeaderText = "Batch Ref"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .ReadOnly = True
            End With
            With aCol2
                .MappingName = "UploadedAmount"
                .HeaderText = "Uploaded Amount"
                .Alignment = HorizontalAlignment.Right
                .ReadOnly = True
                .Width = 100
                .Format = ("###,0##.00")
            End With



            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridException.TableStyles.Count <= 0 Then
                'aGridTableStyle.AlternatingBackColor = Color.LightPink
                gridException.TableStyles.Add(aGridTableStyle)
            Else
            End If




        Catch ex As Exception
            errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()

        End Try
    End Sub
    Private Sub notUpdatableLodgment()



        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        ' Dim prosDate As Date = CDate(txtProcessDate.Text)

        Try

            Dim myCommand As SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            myCommand = New SqlClient.SqlCommand("ml_sp_getUnUpdatable", myConnection)
            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessedDate", SqlDbType.DateTime))
            myCommand.Parameters("@ProcessedDate").Value = CDate(txtProcessDate.Text)

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "UnUpdatable")
            dtUser = dsUser.Tables("UnUpdatable")

            '  MsgBox("" & dtUser.Rows.Count)



            gridUnUpdated.SetDataBinding(dsUser, "UnUpdatable")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "UnUpdatable"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn
            With aCol0
                .MappingName = "LodgementID"
                .HeaderText = "Logdment ID"
                .ReadOnly = True
                .Width = 100
            End With
            With aCol1
                .MappingName = "Lodgement_Narration"
                .HeaderText = "Lodgement Narration"
                .Width = 350
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With

            With aCol5
                .MappingName = "Valuedate"
                .HeaderText = "Valuedate"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
                .ReadOnly = True
            End With

            With aCol6
                .MappingName = "Lodgement_Amount"
                .HeaderText = "Lodgement Amount"
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
                .Width = 150
                .Format = ("###,0##.00")
            End With

            With aCol7
                .MappingName = "UnProcessed_Amount"
                .HeaderText = "UnProcessed Amount"
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
                .Width = 150
                .Format = ("###,0##.00")
            End With

            With aCol2
                .MappingName = "BatchRef"
                .HeaderText = "Batch Ref"
                .Width = 150
                .Alignment = HorizontalAlignment.Center
                .ReadOnly = True
            End With
            With aCol3
                .MappingName = "UploadedAmount"
                .HeaderText = "Uploaded Amount"
                .Alignment = HorizontalAlignment.Left
                .Width = 150
                .Format = ("###,0##.00")
            End With
            With aCol4
                .MappingName = "dteEffectiveDate"
                .HeaderText = "Process Date"
                .Alignment = HorizontalAlignment.Left
                .Width = 100
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridUnUpdated.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightPink
                gridUnUpdated.TableStyles.Add(aGridTableStyle)
            Else
            End If
            Dim j As Integer = 0
            Dim totalFetched As Double
            Do While j < dtUser.Rows.Count
                totalFetched = totalFetched + CDbl(dtUser.Rows(j).Item("UploadedAmount"))
                j = j + 1
            Loop
            Dim comment As String = ""
            comment = "Total Count of " & dtUser.Rows.Count & " Upload(s) of " & Format(totalFetched, "N###,0##.00").ToString & " " & "Are to be Manually Updated."

            Me.lblException.Text = comment
            Me.lblException.Visible = True

            'txtTotalAmount.Text = Format(totalFetched, "N###,0##.00")
            'Me.lblCount.Text = dtUser.Rows.Count


        Catch ex As Exception
            errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()
            '     UpdateLodgments()
        End Try


    End Sub
    Private Sub UpdateLodgments()

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            myComm.CommandTimeout = 1000
            myCon.ConnectionString = cont_string

            myCon.Open()
            'myComm.CommandText = "ml_sp_updateMasterLodgment"
            myComm.CommandText = "ml_sp_entrypoint"
            myComm.CommandType = CommandType.StoredProcedure

            myComm.Parameters.Add(New SqlClient.SqlParameter("@EffectiveDate", SqlDbType.DateTime))
            myComm.Parameters("@EffectiveDate").Value = CDate(txtProcessDate.Text)


            myComm.Parameters.Add(New SqlClient.SqlParameter("@PostedBy", SqlDbType.VarChar))
            myComm.Parameters("@PostedBy").Value = UName

            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            myCon.Close()
            Dim timea As String
            Dim ddate As New Date
            ddate = DateTime.Now
            timea = ddate.ToString
            Dim stError As New StringBuilder
            stError.AppendLine()
            stError.Append("Master Logdement Successfully Updated..." & " " & timea)

            Using streamWriter As StreamWriter = File.AppendText(path_Active & "myText.txt")
                streamWriter.WriteLine(stError.ToString)
            End Using
            Dim updateReport As New frmUpdateReport
            updateReport.showreport(CDate(Me.txtProcessDate.Text), 1)
            updateReport.ShowDialog()



        Catch ex As Exception
            errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()
        End Try
    End Sub


    Private Sub errorMsg(ByVal msg As String, ByVal e As Exception)
        Dim timea As String
        Dim ddate As New Date
        ddate = DateTime.Now
        timea = ddate.ToString
        Dim stError As New StringBuilder
        stError.AppendLine()
        stError.Append(e.Message.ToString & " " & timea)
        'Dim streamWriter As StreamWriter = File.AppendText(path_Active & "myText.txt")
        'streamWriter.WriteLine(stError.ToString)

        Using streamWriter As StreamWriter = File.AppendText(path_Active & "myText.txt")
            streamWriter.WriteLine(stError.ToString)
        End Using


    End Sub

    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click

        startDate = DateTime.Now
        buttonClick = 0
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork


        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try

            Dim myCommand As SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            If buttonClick = 0 Then

                myCommand = New SqlClient.SqlCommand("ml_sp_getNewContUpload", myConnection)
                myCommand.CommandTimeout = 2000
                myCommand.CommandType = CommandType.StoredProcedure

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessedDate", SqlDbType.DateTime))
                myCommand.Parameters("@ProcessedDate").Value = CDate(txtProcessDate.Text)


                'myCommand.Parameters.Add(New SqlClient.SqlParameter("@PostedBy", SqlDbType.VarChar))
                'myCommand.Parameters("@PostedBy").Value = UName


                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "BatchUpdate")
                dtUser = dsUser.Tables("BatchUpdate")

                e.Result = dtUser

            ElseIf buttonClick = 1 Then

                UpdateLodgments()
                myCommand = New SqlClient.SqlCommand("ml_sp_getNewContUpload", myConnection)
                myCommand.CommandTimeout = 2000
                myCommand.CommandType = CommandType.StoredProcedure

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessedDate", SqlDbType.DateTime))
                myCommand.Parameters("@ProcessedDate").Value = CDate(txtProcessDate.Text)

                'myCommand.Parameters.Add(New SqlClient.SqlParameter("@PostedBy", SqlDbType.VarChar))
                'myCommand.Parameters("@PostedBy").Value = UName

                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "BatchUpdate")
                dtUser = dsUser.Tables("BatchUpdate")

                e.Result = dtUser



            End If






            'gridBatchUpdate.SetDataBinding(dsUser, "BatchUpdate")
            'Dim aGridTableStyle As New DataGridTableStyle
            'aGridTableStyle.MappingName = "BatchUpdate"
            'Dim aCol0 As New DataGridTextBoxColumn
            'Dim aCol1 As New DataGridTextBoxColumn
            'Dim aCol2 As New DataGridTextBoxColumn
            'Dim aCol3 As New DataGridTextBoxColumn
            'Dim aCol4 As New DataGridTextBoxColumn
            'With aCol0
            '    .MappingName = "LodgementID"
           
           

        Catch ex As Exception
            errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()
            '     UpdateLodgments()
        End Try




    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Try


            Dim a As New DataTable
            a = e.Result
            ProgressBar1.Value = 100
            gridBatchUpdate.DataSource = e.Result

            MsgBox("" & a.Rows.Count)

            'gridBatchUpdate.SetDataBinding(dsUser, "BatchUpdate")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "BatchUpdate"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "LodgementID"
                .HeaderText = "Logdment ID"
                .ReadOnly = True
                .Width = 100
            End With
            With aCol1
                .MappingName = "Lodgement_Narration"
                .HeaderText = "Lodgement Narration"
                .Width = 350
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With

            With aCol5
                .MappingName = "Valuedate"
                .HeaderText = "Valuedate"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
                .ReadOnly = True
            End With

            With aCol6
                .MappingName = "Lodgement_Amount"
                .HeaderText = "Lodgement Amount"
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
                .Width = 150
                .Format = ("###,0##.00")
            End With

            With aCol7
                .MappingName = "UnProcessed_Amount"
                .HeaderText = "UnProcessed Amount"
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
                .Width = 150
                .Format = ("###,0##.00")
            End With

            With aCol2
                .MappingName = "BatchRef"
                .HeaderText = "Batch Ref"
                .Width = 150
                .Alignment = HorizontalAlignment.Center
                .ReadOnly = True
            End With

            With aCol3
                .MappingName = "UploadedAmount"
                .HeaderText = "Uploaded Amount"
                .Alignment = HorizontalAlignment.Left
                .Width = 150
                .Format = ("###,0##.00")
            End With
            With aCol4
                .MappingName = "dteEffectiveDate"
                .HeaderText = "Process Date"
                .Alignment = HorizontalAlignment.Left
                .Width = 100
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridBatchUpdate.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridBatchUpdate.TableStyles.Add(aGridTableStyle)
            Else
            End If
            Dim j As Integer = 0
            Dim totalFetched As Double
            Do While j < a.Rows.Count
                totalFetched = totalFetched + CDbl(a.Rows(j).Item("UploadedAmount"))
                j = j + 1
            Loop
            txtTotalAmount.Text = Format(totalFetched, "N###,0##.00")
            Me.lblCount.Text = a.Rows.Count

            ProgressBar1.Value = 0
            ProgressBar1.Value = 100
            Timer1.Stop()
            ' ProgressBar1.s()
            getUploads(0)
            notUpdatableLodgment()

        Catch ex As Exception

        End Try

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        lblTimer.Text = sTime
        If ProgressBar1.Value = ProgressBar1.Maximum Then
            ProgressBar1.Value = 0
        End If
        ProgressBar1.PerformStep()

    End Sub
    Sub Status(ByVal updatedCounted As Integer)

        SetText(updatedCounted)

    End Sub
    Private Sub SetText(ByVal text As String)
        Dim txt As String
        txt = text
        If Me.lblUpdateStatus.InvokeRequired Then
            Dim d As New SetTextCallback(AddressOf SetText)
            Me.Invoke(d, New Object() {txt})
        Else
            Me.lblUpdateStatus.Text = txt
        End If
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        '  Me.Timer2.Start()
        startDate = DateTime.Now
        Me.lblUpperCount.Visible = True
        Me.Label5.Visible = True
        Me.lblUpdateStatus.Visible = True
        '  Me.lblException.Visible = False

        lblUpperCount.Text = "Of " & Me.lblCount.Text

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Dim myCommand As SqlClient.SqlCommand
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable


        myCommand = New SqlClient.SqlCommand("ml_sp_autoUpdateReportException", myConnection)
        myCommand.CommandTimeout = 2000
        myCommand.CommandType = CommandType.StoredProcedure

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@EffectiveDate", SqlDbType.DateTime))
        myCommand.Parameters("@EffectiveDate").Value = CDate(txtProcessDate.Value)
        daUser.SelectCommand = myCommand
        processDate = Me.txtProcessDate.Text

        Dim UnUpdateReport As New frmNonUpdatable
        UnUpdateReport.showReport(CDate(Me.txtProcessDate.Text))
        UnUpdateReport.ShowDialog()

        Dim pgrs As New Progress
        pgrs.totalLodgment = CInt(Me.lblCount.Text)
        pgrs.processdate = CDate(txtProcessDate.Value)

        AddHandler pgrs.Status, AddressOf Status

        Thread = New System.Threading.Thread(AddressOf pgrs.PROGRESS)
        Thread.Start()


        buttonClick = 1
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()


    End Sub

    Private Sub gridBatchUpdate_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub





    Private Sub gridException_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridException.CurrentCellChanged

        Dim row As Integer = gridException.CurrentRowIndex

        ledgmentID = CInt(gridException.Item(row, 0))
        'lodgmentAmt = dtExp.Rows(row).Item("UploadedAmount")
        lodgmentAmt = gridException.Item(row, 2)
        '   UploadedAmount()
        processDate = CDate(Me.txtProcessDate.Text)
        batchRef = CStr(gridException.Item(row, 1))





    End Sub


    Private Sub gridException_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles gridException.MouseClick

        If e.Button = Windows.Forms.MouseButtons.Right Then

            Me.ContextMenuStrip1.Show(Me, e.Location)

        End If

    End Sub

    Private Sub ContextMenuStrip1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ContextMenuStrip1.MouseClick

        ' MsgBox("" & ContextMenuStrip1.Items(0).ToString())

        Dim frm As New frmAutoException
        frm.ShowDialog()
       
        getUploads(1)



    End Sub



    Private Sub gridException_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridException.Navigate

    End Sub



    Private Sub link_twenty_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles link_twenty.LinkClicked
        getUploads(0)
    End Sub

    Private Sub link_All_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles link_All.LinkClicked
        getUploads(1)
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick

    End Sub

    Private Sub UpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem.Click

    End Sub
End Class