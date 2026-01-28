'Imports Microsoft.Office.Interop.Excel
Imports System.IO
Imports System.Text

Public Class frmUploadOthers
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim strFilePath As String


    Private Sub btnUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'If Me.rdOther.Checked = True Then
        '    load_other()
        'ElseIf Me.rdAllocation.Checked = True Then
        '    load_uncleared()
        'ElseIf Me.rdOthers.Checked = True Then
        '    load_other2()
        'End If

    End Sub
    Private Sub load_uncleared()

        'If fileName = "" Then
        '    MsgBox("Please select a CSV file to upload")
        '    Exit Sub
        'End If
        'If MsgBox("Are You Sure of The Upload Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        '    Dim sConnectionString, strFilePath As String
        '    Try
        '        'strFilePath = "C:\"
        '        strFilePath = "C:\Federal Ministry"
        '        sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
        '                           "Data Source=" & strFilePath & ";" & _
        '                           "Extended Properties=""text;HDR=NO;FMT=Delimited""")
        '        Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
        '        objConn.Open()
        '        Dim t As String = Me.lblFileRName.Text
        '        ' Dim u As String = Me.txtfilename.Text
        '        Dim u As String = fileName
        '        Dim s As String = "select * from " + u
        '        Dim da As New System.Data.OleDb.OleDbDataAdapter(s, objConn)
        '        Dim ds As New DataSet(t)
        '        da.Fill(ds, u)
        '        Dim dt As DataTable
        '        Dim v As String, w As Double, x As Date, y As Date
        '        Dim q, r, n, m As Integer
        '        Dim dr() As DataRow
        '        dt = ds.Tables(u)
        '        q = dt.Columns.Count
        '        r = dt.Rows.Count
        '        n = 0
        '        m = 0
        '        dr = dt.Select()
        '        Do While n < dt.Rows.Count
        '            Do While m < dt.Columns.Count
        '                v = dr(n).Item(m)
        '                w = dr(n).Item(1 - m)
        '                x = CDate(dr(n).Item(2 - m)).Date
        '                y = CDate(dr(n).Item(3 - m)).Date
        '                Dim myCon As New SqlClient.SqlConnection
        '                Dim myComm As New SqlClient.SqlCommand
        '                Dim de As New SqlClient.SqlDataAdapter
        '                myCon.ConnectionString = cont_string
        '                myCon.Open()
        '                myComm.CommandText = "insert into ContributionUncleared (Description,Amount,Transaction_Date,Value_Date) values ( '" & v & "','" & w & "','" & x & "','" & y & "'); "
        '                myComm.CommandType = CommandType.Text
        '                myComm.Connection = myCon
        '                myComm.ExecuteNonQuery()
        '                myCon.Close()
        '                m = m + q
        '            Loop
        '            m = 0
        '            n = n + 1
        '        Loop
        '        MsgBox("Upload Completed..." & " With a total of " & " " & r & " " & "Records" & " " & "Loaded")
        '        fileName = ""
        '        Exit Sub
        '    Catch exception As Exception
        '        MsgBox(exception.Message)
        '        ' rollback()
        '        fileName = ""
        '        Exit Sub
        '    End Try
        'Else
        '    Exit Sub
        'End If


    End Sub


    Private Sub load_other()
        'If fileName = "" Then
        '    MsgBox("Please select a CSV file to upload")
        '    Exit Sub
        'End If
        'If MsgBox("Are You Sure of The Upload Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        '    Dim sConnectionString, strFilePath As String
        '    Try
        '        'strFilePath = "C:\"
        '        strFilePath = "C:\Federal Ministry"
        '        sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
        '                           "Data Source=" & strFilePath & ";" & _
        '                           "Extended Properties=""text;HDR=NO;FMT=Delimited""")
        '        Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
        '        objConn.Open()
        '        Dim t As String = Me.lblFileRName.Text
        '        ' Dim u As String = Me.txtfilename.Text
        '        Dim u As String = fileName
        '        Dim s As String = "select * from " + u
        '        Dim da As New System.Data.OleDb.OleDbDataAdapter(s, objConn)
        '        Dim ds As New DataSet(t)
        '        da.Fill(ds, u)
        '        Dim dt As DataTable
        '        Dim v As String, w As Double, x As Date
        '        Dim q, r, n, m As Integer
        '        Dim dr() As DataRow
        '        dt = ds.Tables(u)
        '        q = dt.Columns.Count
        '        r = dt.Rows.Count
        '        n = 0
        '        m = 0
        '        dr = dt.Select()
        '        Do While n < dt.Rows.Count
        '            Do While m < dt.Columns.Count
        '                v = dr(n).Item(m)
        '                w = dr(n).Item(1 - m)
        '                x = CDate(dr(n).Item(2 - m)).Date
        '                'Processed = CDbl(dr(n).Item(3 - m))
        '                'outstanding = CDbl(dr(n).Item(4 - m))
        '                Dim myCon As New SqlClient.SqlConnection
        '                Dim myComm As New SqlClient.SqlCommand
        '                Dim de As New SqlClient.SqlDataAdapter
        '                myCon.ConnectionString = cont_string
        '                myCon.Open()
        '                myComm.CommandText = "insert into Other_Logde_Upload (Description,LocalAmount,ValueDate) values ( '" & v & "','" & w & "','" & x & "'); "
        '                myComm.CommandType = CommandType.Text
        '                myComm.Connection = myCon
        '                myComm.ExecuteNonQuery()
        '                myCon.Close()
        '                m = m + q
        '            Loop
        '            m = 0
        '            n = n + 1
        '        Loop
        '        MsgBox("Upload Completed..." & " With a total of " & " " & r & " " & "Records" & " " & "Loaded")
        '        fileName = ""
        '        Exit Sub
        '    Catch exception As Exception
        '        MsgBox(exception.Message)
        '        rollback()
        '        fileName = ""
        '        Exit Sub
        '    End Try
        'Else
        '    Exit Sub
        'End If
    End Sub

    Private Sub load_other2()
        'Dim d_ate As Date
        'd_ate = Now.Date
        'If fileName = "" Then
        '    MsgBox("Please select a CSV file to upload")
        '    Exit Sub
        'End If
        'If MsgBox("Are You Sure of The Upload Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        '    Dim sConnectionString, strFilePath As String
        '    Try
        '        'strFilePath = "C:\"
        '        strFilePath = "C:\Federal Ministry"
        '        sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
        '                           "Data Source=" & strFilePath & ";" & _
        '                           "Extended Properties=""text;HDR=NO;FMT=Delimited""")
        '        Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
        '        objConn.Open()
        '        Dim t As String = Me.lblFileRName.Text
        '        ' Dim u As String = Me.txtfilename.Text
        '        Dim u As String = fileName
        '        Dim s As String = "select * from " + u
        '        Dim da As New System.Data.OleDb.OleDbDataAdapter(s, objConn)
        '        Dim ds As New DataSet(t)
        '        da.Fill(ds, u)
        '        Dim dt As DataTable
        '        Dim v As String, w As Double, x As Date, Processed As Double, outstanding As Double, transDate As Date, prosDate As Date, refundAmt As Double
        '        Dim q, r, n, m As Integer
        '        Dim dr() As DataRow
        '        dt = ds.Tables(u)
        '        q = dt.Columns.Count
        '        r = dt.Rows.Count
        '        n = 0
        '        m = 0
        '        dt.Select()

        '        dr = dt.Select()
        '        Do While n < dt.Rows.Count
        '            Do While m < dt.Columns.Count
        '                v = dr(n).Item(m)
        '                w = dr(n).Item(1 - m)
        '                x = CDate(dr(n).Item(2 - m)).Date
        '                Processed = CDbl(dr(n).Item(3 - m))
        '                outstanding = CDbl(dr(n).Item(4 - m))
        '                '   transDate = CDate(dr(n).Item(5 - m)).Date
        '                prosDate = CDate(dr(n).Item(5 - m)).Date
        '                refundAmt = CDbl(dr(n).Item(6 - m))
        '                Dim myCon As New SqlClient.SqlConnection
        '                Dim myComm As New SqlClient.SqlCommand
        '                Dim de As New SqlClient.SqlDataAdapter
        '                myCon.ConnectionString = cont_string
        '                myCon.Open()

        '                '" & transDate & "'
        '                v = v.Replace("'", "")

        '                myComm.CommandText = "insert into Other_Logde_Upload (Description,LocalAmount,ValueDate,Processed,outstanding,uploadDate,processDate,Refund) values ( '" & v & "','" & w & "','" & x & "','" & Processed & "','" & outstanding & "','" & d_ate & "','" & prosDate & "','" & refundAmt & "'); "
        '                myComm.CommandType = CommandType.Text
        '                myComm.Connection = myCon
        '                myComm.ExecuteNonQuery()
        '                myCon.Close()
        '                m = m + q
        '            Loop
        '            m = 0
        '            n = n + 1
        '        Loop
        '        MsgBox("Upload Completed..." & " With a total of " & " " & r & " " & "Records" & " " & "Loaded")
        '        fileName = ""
        '        Exit Sub
        '    Catch exception As Exception
        '        MsgBox(exception.Message)
        '        rollback()
        '        fileName = ""
        '        Exit Sub
        '    End Try
        'Else
        '    Exit Sub
        'End If
    End Sub

    Private Sub rollback()
        If MsgBox("Are You Sure of The Deletion Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then


            Dim myCon As New SqlClient.SqlConnection
            Dim myComm, myComn As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComn.CommandText = "Delete From Other_Logde_Upload where day(ValueDate) >= '" & CDate(txtdatefrom.Text).Day & "' and month(ValueDate) >= '" & CDate(txtdatefrom.Text).Month & "' and year(ValueDate) >= '" & CDate(txtdatefrom.Text).Year & "' and day(ValueDate) <= '" & CDate(txtdateto.Text).Day & "'  and month(ValueDate) <= '" & CDate(txtdateto.Text).Month & "' and year(ValueDate) <= '" & CDate(txtdateto.Text).Year & "' "
            myComn.CommandType = CommandType.Text
            myComn.Connection = myCon
            myComn.ExecuteNonQuery()
            myCon.Close()
            'MsgBox("Upload Deleted Successfully...")

        Else
            Exit Sub
        End If


    End Sub
    Private Sub btnUpdate1()


        Try

            If MsgBox("Are You Ready To Update List Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myCon.ConnectionString = cont_string
                myCon.Open()

                myComm.CommandText = "update Other_Logde_Upload set UpdateStatus = 1 where ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate,Processed_Fund,Oustanding,LodgmentType)select ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate,processed,outstanding,LodgmentType from Other_Logde_Upload where ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                myComm.CommandText = "update ContributionControl set CSD_Schedule ='0',CSV_Verification='0',Reversals='0',Refunds='0',Balance=LocalAmount,intMasterLodgmentID = ID_JournalDetail where Balance Is null"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()

            Else
                Exit Sub
            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

        MsgBox("MasterLodgement Update Completed Successfully...")

    End Sub

    Private Sub btnUpdate2()
        Try

            If MsgBox("Are You Ready To Update List Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myCon.ConnectionString = cont_string
                myCon.Open()

                Dim cmdUser As New SqlClient.SqlCommand
                Dim daUser As New SqlClient.SqlDataAdapter
                Dim dsUser As DataSet
                Dim dtUser As DataTable
                Dim Sql As String
                Dim i As Integer = 0
                Dim sysdate As Date = Now.Date

                cmdUser = myCon.CreateCommand

                Sql = "select ID_JournalDetail,Description,LocalAmount,ValueDate,Processed,outstanding,TransactionDate,processDate from Other_Logde_Upload where ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
                cmdUser.CommandText = Sql
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "BackLogLodgment")
                dtUser = dsUser.Tables("BackLogLodgment")

                Do While i < dtUser.Rows.Count


                    myComm.CommandText = "insert into LogdeProcessedDetaillLive (ID,Naration,Amount,Description,D_ate,U_ser,User_PostDate) values('" & dtUser.Rows(i).Item("ID_JournalDetail") & "','" & dtUser.Rows(i).Item("Description") & "','" & dtUser.Rows(i).Item("Processed") & "','BackLog','" & dtUser.Rows(i).Item("processDate") & "','IT','" & sysdate & "')"

                    myComm.CommandType = CommandType.Text
                    myComm.Connection = myCon
                    myComm.ExecuteNonQuery()



                    i = i + 1
                Loop



                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,Processed_Fund,Oustanding,TransactionDate)select ID_JournalDetail,Description,LocalAmount,ValueDate,Processed,outstanding,TransactionDate from Other_Logde_Upload where ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                myComm.CommandText = "update ContributionControl set CSV_Verification='0',Reversals='0',Refunds='0',Balance = LocalAmount,intMasterLodgmentID = ID_JournalDetail, blngrouplodgment = '0'   where Balance Is null"

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                'myCon.Close()

                myCon.Close()



                MsgBox("MasterLodgement Update Completed Successfully...")


                '--insert into LogdeProcessedDetaill 
                '--select ID_JournalDetail,Description,Processed_fund,'backLog Upload','2007-12-30 12:06:03.557','o-taiwo','','','',getdate()
                '--from contributioncontrol where id_journaldetail in 
                '--(select id_journaldetail from Other_Logde_Upload where uploadDate = '2011-01-19') and Processed_fund > 0



            Else

                Exit Sub

            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub



    Private Sub show_uncleared()
        Dim sql As String = ""
        Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As DataSet
        Dim dtUser As DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "select  ID_JournalDetail, Description,Amount,Transaction_Date from ContributionUncleared where day(Transaction_Date) >= '" & CDate(txtdatefrom.Text).Day & "' and month(Transaction_Date) >= '" & CDate(txtdatefrom.Text).Month & "' and year(Transaction_Date) >= '" & CDate(txtdatefrom.Text).Year & "' and day(Transaction_Date) <= '" & CDate(txtdateto.Text).Day & "'  and month(Transaction_Date) <= '" & CDate(txtdateto.Text).Month & "' and year(Transaction_Date) <= '" & CDate(txtdateto.Text).Year & "' order by Transaction_Date "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionUncleared")
            dtUser = dsUser.Tables("ContributionUncleared")
            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ")
                DataGrid1.SetDataBinding(dsUser, "ContributionUncleared")
                Me.txttotal.Text = ""
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            DataGrid1.SetDataBinding(dsUser, "ContributionUncleared")
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub show_other()
        Dim sql As String = ""
        Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As DataSet
        Dim dtUser As DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try



            sql = "select  ID_JournalDetail, Description,LocalAmount,ValueDate from Other_Logde_Upload where day(ValueDate) >= '" & CDate(txtdatefrom.Text).Day & "' and month(ValueDate) >= '" & CDate(txtdatefrom.Text).Month & "' and year(ValueDate) >= '" & CDate(txtdatefrom.Text).Year & "' and day(ValueDate) <= '" & CDate(txtdateto.Text).Day & "'  and month(ValueDate) <= '" & CDate(txtdateto.Text).Month & "' and year(ValueDate) <= '" & CDate(txtdateto.Text).Year & "' order by ValueDate "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Other_Logde_Upload")
            dtUser = dsUser.Tables("Other_Logde_Upload")
            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ")
                DataGrid1.SetDataBinding(dsUser, "Other_Logde_Upload")
                Me.txttotal.Text = ""
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            DataGrid1.SetDataBinding(dsUser, "Other_Logde_Upload")
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub btnbrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbrowse.Click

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



        txtfilename.Text = lstfileName.Item(0)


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

        getPINs(strFilePath, fileName)




    End Sub

    Private Sub getPINs(ByVal path As String, ByVal myfile As String)
        Try


            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable



            conn.ConnectionString = cont_string
            conn.Open()

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String
            Dim pinarray As New ArrayList

            ' Load the file.
            strfilename = path & "\" & myfile


            'Check if file exist
            If File.Exists(strfilename) Then
                Dim tmpstream As StreamReader = File.OpenText(strfilename)
                Dim strlines() As String
                Dim strline() As String
                'Load content of file to strLines array

                strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)

                'Do While tmpstream.Peek() >= 0
                '    MsgBox("Testing :" & tmpstream.ReadLine())
                'Loop
                ' Redimension the array.
                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")
                'strline = strlines(0).Split(vbTab)
                num_cols = UBound(strline)

                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 0 To num_rows

                    strline = strlines(x).Split(",")
                    Dim Description As String, LocalAmount As Double, ValueDate As Date, TransDate As Date, Processed As Double, outstanding As Double
                    Description = LTrim(RTrim(strline(0).ToString))
                    LocalAmount = CDbl(LTrim(RTrim(strline(1)).ToString))
                    ValueDate = CDate(LTrim(RTrim(strline(2)).ToString))
                    TransDate = CDate(LTrim(RTrim(strline(3)).ToString))
                    Processed = CDbl(LTrim(RTrim(strline(4)).ToString))
                    outstanding = CDbl(LTrim(RTrim(strline(5)).ToString))


                   'If Me.rdAllocation.Checked = True Then

                       ' command.CommandText = "insert into Other_Logde_Upload (Description,LocalAmount,ValueDate,TransactionDate,Processed,outstanding,txtUserName,UpdateStatus,LodgmentType) values ('" & Description & "','" & LocalAmount & "','" & ValueDate & "','" & TransDate & "','" & Processed & "','" & outstanding & "','" & UName & "',0,'A') "

'command.CommandText = "insert into Other_Logde_Upload (Description,LocalAmount,ValueDate,TransactionDate,Processed,outstanding,txtUserName,UpdateStatus,LodgmentType) values (@Description,@LocalAmount,@ValueDate,@TransactionDate,@Processed,@outstanding,@txtUserName,@UpdateStatus,@LodgmentType)"

                  '  ElseIf Me.rdOthers.Checked = True Then

                        'command.CommandText = "insert into Other_Logde_Upload (Description,LocalAmount,ValueDate,TransactionDate,Processed,outstanding,txtUserName,UpdateStatus,LodgmentType) values ('" & Description & "','" & LocalAmount & "','" & ValueDate & "','" & TransDate & "','" & Processed & "','" & outstanding & "','" & UName & "',0,'O') "

command.CommandText = "insert into Other_Logde_Upload (Description,LocalAmount,ValueDate,TransactionDate,Processed,outstanding,txtUserName,UpdateStatus,LodgmentType) values (@Description,@LocalAmount,@ValueDate,@TransactionDate,@Processed,@outstanding,@txtUserName,@UpdateStatus,@LodgmentType)"

                   ' End If

        command.CommandType = CommandType.Text
        command.Parameters.Add(New SqlClient.SqlParameter("@Description", SqlDbType.VarChar))
        command.Parameters("@Description").Value = Description

        command.Parameters.Add(New SqlClient.SqlParameter("@LocalAmount", SqlDbType.Decimal))
        command.Parameters("@LocalAmount").Value = LocalAmount

        command.Parameters.Add(New SqlClient.SqlParameter("@ValueDate", SqlDbType.DateTime))
        command.Parameters("@ValueDate").Value = ValueDate

        command.Parameters.Add(New SqlClient.SqlParameter("@TransactionDate", SqlDbType.DateTime))
        command.Parameters("@TransactionDate").Value = TransDate

        command.Parameters.Add(New SqlClient.SqlParameter("@Processed", SqlDbType.Decimal))
        command.Parameters("@Processed").Value = Processed

        command.Parameters.Add(New SqlClient.SqlParameter("@outstanding", SqlDbType.Decimal))
        command.Parameters("@outstanding").Value = outstanding

        command.Parameters.Add(New SqlClient.SqlParameter("@txtUserName", SqlDbType.VarChar))
        command.Parameters("@txtUserName").Value = UName

        command.Parameters.Add(New SqlClient.SqlParameter("@UpdateStatus", SqlDbType.Int))
        command.Parameters("@UpdateStatus").Value = 0

        If Me.rdAllocation.Checked = True Then

        command.Parameters.Add(New SqlClient.SqlParameter("@LodgmentType", SqlDbType.Char))
        command.Parameters("@LodgmentType").Value = "A"

        ElseIf Me.rdOthers.Checked = True Then

        command.Parameters.Add(New SqlClient.SqlParameter("@LodgmentType", SqlDbType.Char))
        command.Parameters("@LodgmentType").Value = "O"

        End If


'               command.Connection = conn
'               command.ExecuteNonQuery()

                command.CommandType = CommandType.Text
                command.Connection = conn
                command.ExecuteNonQuery()

        Next

                command = conn.CreateCommand
                command.CommandText = "select  ID_JournalDetail, Description,LocalAmount,ValueDate from Other_Logde_Upload where UpdateStatus = '0' order by ValueDate "
                daUser.SelectCommand = command
                daUser.Fill(dsUser, "Other_Upload")
                dtUser = dsUser.Tables("Other_Upload")

                If dtUser.Rows.Count = 0 Then
                    MsgBox(" No Records Found ")
                    DataGrid1.SetDataBinding(dsUser, "Other_Upload")
                    Me.txttotal.Text = ""
                    Exit Sub
                Else

                End If
                Dim i As Integer = 0, ttotal As Double
                For i = 0 To dtUser.Rows.Count - 1
                    ttotal = ttotal + (dtUser.Rows(i).Item("LocalAmount"))
                    Me.txttotal.Text = ttotal.ToString("N###,0##.00")
                Next
                DataGrid1.SetDataBinding(dsUser, "Other_Upload")
                conn.Close()
                MsgBox((num_rows + 1).ToString & " Approvals Uploaded Successfully", MsgBoxStyle.Information)





            End If
            ' getUpload()
        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        fileName = ""
        Me.Close()
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        rollback()
    End Sub

    Private Sub frmUploadOthers_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Me.Top = 200
        'Me.Left = 350
        'Me.rdAllocation.Checked = True
        'Me.rdOther.Checked = False
    End Sub













    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        'If Me.rdBackLogs.Checked = True Then
        '    btnUpdate2()
        'Else
        btnUpdate1()
        '  End If

    End Sub

Private Sub txtfilename_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtfilename.TextChanged

End Sub
End Class





























