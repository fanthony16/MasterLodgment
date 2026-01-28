Imports System.IO
Imports System.Text
Imports Microsoft.Office.Interop
Public Class frmScheduleChaseBoard
    Dim dtChase As New DataTable
    Public agentCode As Integer, strFilePath As String
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim pinarray As New ArrayList
    Dim pinLocation As Integer, tDone As Integer = 0
    Private Sub frmScheduleChaseBoard_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If scheduleUpdate = 1 And accessLevel = 0 Then
            lnkLodgments.Enabled = False
        Else
        End If

        getLodgment2Chase()

    End Sub

    Private Sub getLodgment2Chase()


        Try
            Dim sql As String = ""
            Dim ttotal As Double = 0
            Dim r As Integer, tRecieved As Integer, tOutstanding As Integer, tRecievedAmount As Double, tOutstandingAmount As Double, tLodgmentAmount As Double
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string

            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Chase", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "chaseLodgment")
            dtUser = dsUser.Tables("chaseLodgment")
            dtChase = dtUser
            DataGrid1.SetDataBinding(dsUser, "chaseLodgment")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "chaseLodgment"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn
            Dim aCol8 As New DataGridTextBoxColumn
            Dim aCol9 As New DataGridTextBoxColumn
            Dim aCol10 As New DataGridTextBoxColumn
            Dim aCol11 As New DataGridTextBoxColumn
            Dim aCol33 As New DataGridTextBoxColumn

            Dim boolCol As New DataGridBoolColumn


            With boolCol
                .MappingName = "Sch_Stat"
                .HeaderText = "Update Status"
                .Width = 50
                .ReadOnly = True
            End With

            With aCol9
                .MappingName = "team_head"
                .HeaderText = "Assigned To"
                .ReadOnly = True
            End With


            With aCol0
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Logdment ID"
            End With

            With aCol1
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With

            With aCol3
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol10
                .MappingName = "TransactionDate"
                .HeaderText = "TransactionDate"
                .Alignment = HorizontalAlignment.Center
            End With

            'With aCol4
            '    .MappingName = "Schedule_Status"
            '    .HeaderText = "Schedule Status"
            '    .Alignment = HorizontalAlignment.Left
            '    .Width = 250
            'End With

            With aCol4
                .MappingName = "EmployerName"
                .HeaderText = "Employer Name"
                .Alignment = HorizontalAlignment.Left
                .Width = 300
            End With

            With aCol5
                .MappingName = "Recieved_Date"
                .HeaderText = ""
                .Format = "MM-dd-yyyy"
                .Width = 0
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol6
                .MappingName = "balance"
                .HeaderText = "Balance"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol7
                .MappingName = "Processed_Fund"
                .HeaderText = "Processed Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol8
                .MappingName = "Oustanding"
                .HeaderText = "UnProcced Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol11
                .MappingName = "Verif_Remarks"
                .HeaderText = "CSV's Comment"
                .Width = 200
                .Alignment = HorizontalAlignment.Right
            End With

            With aCol33
                .MappingName = "ScheduleType"
                .HeaderText = "Schedule Type"
                .Width = 200
                .Alignment = HorizontalAlignment.Right
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(boolCol)
                .Add(aCol9)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol10)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol8)
                .Add(aCol11)
                .Add(aCol33)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid1.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                DataGrid1.TableStyles.Add(aGridTableStyle)
                ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

                '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

            Else

            End If
            ttotal = dtChase.Rows.Count

            For r = 0 To dtChase.Rows.Count - 1

                ' MsgBox("" & dtChase.Rows(r).Item("Sch_Stat"))

                If dtChase.Rows(r).Item("Sch_Stat") = True Then
                    tRecieved = tRecieved + 1
                    tRecievedAmount = tRecievedAmount + CDbl(dtChase.Rows(r).Item("balance"))
                Else
                    tOutstanding = tOutstanding + 1
                    tOutstandingAmount = tOutstandingAmount + CDbl(dtChase.Rows(r).Item("balance"))
                End If
                tLodgmentAmount = tLodgmentAmount + CDbl(dtChase.Rows(r).Item("balance"))
            Next

            conn.Close()

            Me.lblCountUpdated.Text = "Updated Count is : " & tRecieved.ToString & " | N" & tRecievedAmount.ToString("#,###.00")
            Me.lblRecordCount.Text = " Lodgment Count is : " & ttotal.ToString & " | N" & tLodgmentAmount.ToString("#,###.00")
            Me.lblOutStanding.Text = " Outstanding Count is : " & tOutstanding.ToString & " | N: " & tOutstandingAmount.ToString("#,###.00")


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        getLodgment2Chase()
    End Sub

    Private Sub DataGrid1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.DoubleClick
        Try



            Dim frmPicker As New frmAgentPicker
            frmPicker.ShowDialog()
            agentCode = frmPicker.agentCCode
            Dim lodgID As Integer = 0
            Dim row As Integer = DataGrid1.CurrentRowIndex
            If DataGrid1.Item(row, 2) Is DBNull.Value Then
                Exit Sub
            Else
                lodgID = DataGrid1.Item(row, 2)
            End If


            If agentCode = 0 Then
                Exit Sub
            Else
                Dim conn As New SqlClient.SqlConnection
                conn.ConnectionString = cont_string
                conn.Open()
                Dim cmdUser As New SqlClient.SqlCommand
                Dim daUser As New SqlClient.SqlDataAdapter
                Dim dsUser As New DataSet
                Dim dtUser As New DataTable
                cmdUser = conn.CreateCommand

                cmdUser.CommandText = "update tblLodgmentForChase set AgentCode = '" & agentCode & "' where id_journaldetail = '" & lodgID & "'"
                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()
                conn.Close()
                conn = Nothing
            End If



        Catch ex As Exception
            MsgBox("Error Occurred !!!  " & ex.Message)


        End Try

    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblRecordCount.Click

    End Sub

    Private Sub getPINs(ByVal path As String, ByVal myfile As String) 'As ArrayList
        Try

       
          

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String


            ' Load the file.
            strfilename = path & "\" & myfile


            'Check if file exist

            If File.Exists(strfilename) Then
                Dim tmpstream As StreamReader = File.OpenText(strfilename)
                Dim strlines() As String
                Dim strline() As String
                'Load content of file to strLines array



                strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)
                Do While tmpstream.Peek() >= 0
                    MsgBox("Testing :" & tmpstream.ReadLine())
                Loop


                ' Redimension the array.
                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")
                num_cols = UBound(strline)


                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 0 To num_rows
                    strline = strlines(x).Split(",")


                    For y = 0 To num_cols

                        If strline.Length = y Then
                            MsgBox("CSV File is not well formatted", MsgBoxStyle.Information)
                            pinarray.Clear()
                            ' Return pinarray
                        Else
                        End If

                        strarray(x, y) = strline(y)
                        If y = num_cols Then

                            Dim lodgedmentID As Integer
                            pinarray.Add(strline(0))
                            lodgedmentID = strline(0)

                        Else
                        End If

                    Next
                Next

                insertData(pinarray)
             

            End If

        Catch ex As Exception
            'getLodgment2Chase()

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Sub
    Private Sub insertData(ByVal aryPIN As ArrayList)

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0
            db.DatabaseName = "Moneybook_Fund"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            pinarray = aryPIN
            pinarray.TrimToSize()
            Do While i < pinarray.Count
                pinLocation = i
                command.CommandText = "insert into tblLodgmentForChase (Id_journaldetail,Schedule_Status) VALUES ('" & CInt(pinarray.Item(i)) & "',0)"
                command.CommandType = CommandType.Text
                command.Connection = conn
                command.ExecuteNonQuery()
                tDone = tDone + 1
                pinarray.RemoveAt(i)
                pinarray.TrimToSize()
                i = 0
            Loop

            conn.Close()
            MsgBox(tDone.ToString & " Lodgments ID Uploaded Successfully", MsgBoxStyle.Information)
        Catch ex As Exception

            errorMsg("", ex, pinarray, pinLocation)

        End Try

    End Sub
    Private Sub errorMsg(ByVal msg As String, ByVal e As Exception, ByVal ary As ArrayList, ByVal id As Integer)

        Dim timea As String
        Dim ddate As New Date
        ddate = DateTime.Now
        timea = ddate.ToString
        Dim stError As New StringBuilder
        Try
            pinarray = ary
            pinarray.RemoveAt(id)
            pinarray.TrimToSize()
            insertData(pinarray)

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
      

    End Sub

    Private Sub lnkLodgments_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkLodgments.LinkClicked

        tDone = 0
        strFilePath = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            lstfileName.Add(OFD.FileNames(Counter))
        Next


        If lstfileName.Count = 0 Then
            Exit Sub
        Else
        End If


        txtfileName.Text = lstfileName.Item(0)

        fname = lstfileName.Item(0)
        Dim aryfile As Array = fname.Split("\")
        Array.Reverse(aryfile)
        fileName = aryfile(0)
        i = aryfile.Length - 1


        Do While i > 0
            If i = aryfile.Length - 1 Then
                strFilePath = strFilePath + aryfile(i)
            Else
                strFilePath = strFilePath + "\" + aryfile(i)
            End If
            i = i - 1
        Loop
        '  getCVSTotal(strFilePath, fileName)
        getPINs(strFilePath, fileName)



    End Sub
End Class