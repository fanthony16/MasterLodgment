Imports System.IO
Imports Microsoft.Office.Interop
Public Class frmLoadCSV
    Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient"
    Dim fileName As String, strFilePath As String
    Public LedgerID As Integer = 0
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Private Sub frmInternalControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Left = 150
            Me.Top = 100

            Me.rdEmpName.Checked = True
            Me.txtEmpName.Enabled = True
            'If g = 1 Then
            '    '    Me.btnCSD.Visible = False
            '    '   Me.btnVerification.Visible = False
            '    '  Me.btnAccount.Visible = False
            '    ' Me.btnFAD.Visible = False
            'Else
            'End If
            'If a = 1 Then
            '    'Me.btnCSD.Enabled = True
            '    'Me.btnCSD.Visible = True
            'Else
            '    ' Me.btnCSD.Enabled = True
            '    'Me.btnCSD.Visible = False
            'End If

            'If b = 1 Then
            '    '                Me.btnVerification.Enabled = True
            '    'Me.btnVerification.Visible = True
            'Else
            '    'Me.btnVerification.Visible = False
            'End If
            'If c = 1 Then
            '    'Me.btnAccount.Visible = True
            '    'Me.btnUploadCSV.Visible = True
            'Else
            '    'Me.btnAccount.Visible = False
            '    'Me.btnUploadCSV.Visible = False
            'End If
            'If d = 1 Then
            '    ' Me.btnFAD.Visible = True
            'Else
            '    ' Me.btnFAD.Visible = False
            'End If
            '''''' '  update_table()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub update_table()
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            myCon.ConnectionString = cont_string
            myCon.Open()
            If dbtype = 1 Then
                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select ID_JournalDetail,Description,LocalAmount,TransactionDate,ValueDate from JournalDetail where GLActNo ='11100002' and DrCr ='-1' and ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
            ElseIf dbtype = 0 Then
                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select ID_JournalDetail,Description,LocalAmount,TransactionDate,ValueDate from JournalDetail where GLActNo ='11100003' and DrCr ='-1' and ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"

            Else
            End If
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()


            myComm.CommandText = "update ContributionControl set CSD_Schedule ='0',CSV_Verification='0',Reversals='0',Refunds='0',Balance=LocalAmount,Processed_Fund='0',Oustanding = LocalAmount where Balance Is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            '   myCon.Close()


            myComm.CommandText = "update ContributionUncleared set Update_Status ='M'where Description in (select distinct Description from ContributionUncleared group by Description,Amount,Transaction_Date,Value_Date,Update_Status having count(1) > 1 and Update_Status is null)"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            '  myCon.Close()

            myComm.CommandText = "update a  set a.ID_JournalDetail = b.ID_JournalDetail from ContributionUncleared a , ContributionControl b where  a.Description = b.Description and a.Amount = b.LocalAmount and a.Transaction_Date = b.TransactionDate and a.Value_Date = b.ValueDate and Update_Status is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            ' myCon.Close()


            myComm.CommandText = "update b  set b.Employer_Code = a.Employer_Code from ContributionUncleared a , ContributionControl b where  a.Description = b.Description and a.Amount = b.LocalAmount and a.Transaction_Date = b.TransactionDate and a.Value_Date = b.ValueDate and Update_Status is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            ' myCon.Close()




            myComm.CommandText = " insert into moneybook_fund.dbo.saleaccount (pkiClientID,txtclientName)select pkiClientID,txtclientName from Enpower_midas.dbo.tblclients where pkiClientID not in (select pkiClientID from moneybook_fund.dbo.saleaccount where pkiClientID is not null) "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            ' myCon.Close()




            myComm.CommandText = "select pkiClientid from moneybook_fund.dbo.saleaccount where isEnrolled is null"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "saleaccount")
            dtUser = dsUser.Tables("saleaccount")

            Dim i As Integer = 0
            Dim partcount As Integer = 0
            Dim EmpAdd As String
            Dim clientinf As New ArrayList

            Do While i < dtUser.Rows.Count
                clientinf.Clear()

                ' MsgBox("" & dtUser.Rows(i).Item("pkiClientid"))

                partcount = getEnrollStatus(dtUser.Rows(i).Item("pkiClientid"))

                If getEnrollStatus(dtUser.Rows(i).Item("pkiClientid")) = 0 Then
                    partcount = 0
                ElseIf getEnrollStatus(dtUser.Rows(i).Item("pkiClientid")) > 0 Then
                    partcount = 1
                Else
                End If

                clientinf = getClientInfo(dtUser.Rows(i).Item("pkiClientid"))
                EmpAdd = clientinf.Item(3)
                EmpAdd = EmpAdd.Replace("'", "")
                myComm.CommandText = " update moneybook_fund.dbo.saleaccount set txtAddress = '" & EmpAdd & "',txtEMailAddress = '" & clientinf.Item(4) & "',isEnrolled='" & partcount & "' where pkiclientid ='" & dtUser.Rows(i).Item("pkiClientid") & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()





                i = i + 1
            Loop
            myCon.Close()




            MsgBox("Master Lodgement Updated Successfully", , "Master Client")

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Public Sub load_grid()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            Dim dteDJF As Date
            dteDJF = Me.txtStartDate.Value
            dteDJF = Format(dteDJF, "yyy/M/dd")

            If MsgBox("Do you want to Reset the table", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                cmdUser.CommandText = "delete from LogdementCSV where  day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "'"
                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()



                cmdUser.CommandText = " insert into dbo.LogdementCSV (employer_code,LocalAmount,CSD_Part_No,ValueDate) select employer_code, sum(LocalAmount) as totalAmount,sum(isnull(CSD_Part_No,0)) as totalPart,'" & dteDJF & "' from ContributionControl where  day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and employer_code is not null and CSD_Part_No is not null  and balance > 0 group by employer_code order by employer_code "
                'and CSV_Verification = 1

                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()



            ElseIf MsgBox("Do you want to insert for select date...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                cmdUser.CommandText = " insert into dbo.LogdementCSV (employer_code,LocalAmount,CSD_Part_No,ValueDate) select employer_code, sum(LocalAmount) as totalAmount,sum(isnull(CSD_Part_No,0)) as totalPart,'" & dteDJF & "' from ContributionControl where  day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and employer_code is not null and CSD_Part_No is not null and CSV_Verification = 1 group by employer_code order by employer_code "

                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()
            Else


            End If























            cmdUser = conn.CreateCommand

            '            sql = "select distinct top 600 employer_code, sum(LocalAmount) as totalAmount,sum(isnull(CSD_Part_No,0)) as totalPart from LogdementCSV where  day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and employer_code is not null and CSD_Part_No is not null and CSV_Verification = 1 group by employer_code order by employer_code"



            sql = "select employer_code, LocalAmount, CSD_Part_No ,ValueDate,UniqueID,CSVLoaded,CSVLocation from LogdementCSV where  day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' "





            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "LogdementCSV")
            dtUser = dsUser.Tables("LogdementCSV")
            DataGrid1.SetDataBinding(dsUser, "LogdementCSV")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "LogdementCSV"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "CSVLoaded"
                .HeaderText = "CSV Loaded"
                .Alignment = HorizontalAlignment.Center
            End With
            With aCol1
                .MappingName = "employer_code"
                .HeaderText = "Client ID"
            End With
            With aCol2
                .MappingName = "LocalAmount"
                .HeaderText = "Total Lodgment"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With
            With aCol3
                .MappingName = "CSD_Part_No"
                .HeaderText = "Total Participants"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol4
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "UniqueID"
                .HeaderText = "Unique ID"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol6
                .MappingName = "CSVLocation"
                .HeaderText = "CSV Location"
                .Alignment = HorizontalAlignment.Left
            End With









            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)


            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid1.TableStyles.Count <= 0 Then
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub clear_grid()

    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        '  Me.txtbalance.Text = 0
        Me.txtdesc.Text = ""
        Me.txtLodgementAmt.Text = 0
        '  Me.txtOustanding.Text = 0
        '  Me.txtProcessed.Text = 0
        '  Me.txtRefund.Text = 0
        Me.txtUniqueID.Text = 0
        balance = 0
        Reversal = 0
        Refund = 0
        Oustanding = 0
        Processed = 0
        schedule = 0
        ledgmentID = "0"
        desc = ""
        lodgmentAmt = 0
        CSV = 0

        load_grid()

    End Sub
    Private Sub btnFAD_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim Ver As New frmFundAdmin
        Ver.ShowDialog(Me)
    End Sub

    Private Sub btnAccount_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim Ver As New frmRevRef
        'Ver.ShowDialog(Me)
        Ver.Show()

    End Sub

    Private Sub btnVerification_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim Ver As New frmVerification
        Ver.ShowDialog(Me)
    End Sub

    Private Sub btnCSD_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim CSD As New frmCSDControl()
        CSD.ShowDialog(Me)
    End Sub

    Private Sub DataGrid1_CurrentCellChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged
        Dim clientinfo As New ArrayList
        Try
            Dim row As Integer = DataGrid1.CurrentRowIndex
            If DataGrid1.Item(row, 1) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            clientinfo = getClientInfo(DataGrid1.Item(row, 1))
            lblClientID.Text = DataGrid1.Item(row, 1)
            Dim ldamt As Double = DataGrid1.Item(row, 2)
            txtLodgementAmt.Text = ldamt.ToString("N###,0##.00")
            txtdesc.Text = clientinfo.Item(6)
            desc = clientinfo.Item(6)
            lodgmentAmt = DataGrid1.Item(row, 1)


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Function getCVSTotal(ByVal path As String, ByVal file As String) As Double
        Dim CSVtotal As Double
        Dim sConnectionString As String
        Try
            '  strFilePath = "C:\CSVs"
            'sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
            '                   "Data Source=" & path & ";" & _
            '                   "Extended Properties=""text;HDR=NO;FMT=Delimited""")

            sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
                               "Data Source=" & path & ";" & _
                               "Extended Properties=""text;HDR=NO;FMT=Delimited(;)""")
            Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
            objConn.Open()
            Dim t As String = Me.txtfileName.Text
            Dim u As String = file
            Dim s As String = "select * from " + u
            Dim da As New System.Data.OleDb.OleDbDataAdapter(s, objConn)
            Dim ds As New DataSet(t)
            da.Fill(ds, u)
            Dim dt As DataTable
            Dim q, r, n, m As Integer
            Dim dr() As DataRow
            dt = ds.Tables(u)
            q = dt.Columns.Count
            r = dt.Rows.Count
            n = 0
            m = 0
            dr = dt.Select()
            Do While n < dt.Rows.Count
                Do While m < dt.Columns.Count
                    'fulname = dr(n).Item(11 - m)
                    'pin = dr(n).Item(12 - m)
                    CSVtotal = CSVtotal + dr(n).Item(21 - m)
                    m = m + q
                Loop
                m = 0
                n = n + 1
            Loop
            Me.lblCSVEmpName.Text = dr(0).Item(7)
            objConn.Close()
            Return CSVtotal
        Catch Ex As Exception
            MsgBox("" & Ex.Message)

        Finally

        End Try

    End Function
    Private Sub load_uncleared()

        If fileName = "" Then
            MsgBox("Please select a CSV file to upload")
            Exit Sub
        End If
        If MsgBox("Are You Sure of The Upload Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim sConnectionString As String
            Try

                strFilePath = "C:\Federal Ministry"
                sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
                                   "Data Source=" & strFilePath & ";" & _
                                   "Extended Properties=""text;HDR=NO;FMT=Delimited""")
                Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
                objConn.Open()
                'Dim t As String = Me.txtfileName.Text '  Try
                Dim t As String = "Try.csv"
                Dim u As String = fileName
                Dim s As String = "select * from " + u
                Dim da As New System.Data.OleDb.OleDbDataAdapter(s, objConn)
                Dim ds As New DataSet(t)
                Dim rowCount As Integer
                da.Fill(ds, u)
                Dim dt As DataTable
                Dim fulname As String, pin As String, amt As Double, x As Date, y As Date
                Dim q, r, n, m As Integer
                Dim dr() As DataRow
                dt = ds.Tables(u)
                q = dt.Columns.Count
                r = dt.Rows.Count
                n = 0
                m = 0
                dr = dt.Select()
                rowCount = dt.Rows.Count
                Do While n < dt.Rows.Count
                    Do While m < dt.Columns.Count
                        fulname = dr(n).Item(11 - m)
                        pin = dr(n).Item(12 - m)
                        amt = dr(n).Item(21 - m)
                        ' x = CDate(dr(n).Item(2 - m)).Date
                        ' y = CDate(dr(n).Item(3 - m)).Date
                        Dim myCon As New SqlClient.SqlConnection
                        Dim myComm As New SqlClient.SqlCommand
                        Dim de As New SqlClient.SqlDataAdapter
                        myCon.ConnectionString = cont_string
                        myCon.Open()
                        myComm.CommandText = "insert into LogdementCSVDetails (UniqueID,employer_code,FullName,PenPIN,Amount) values ( '" & Me.txtUniqueID.Text & "','" & lblClientID.Text & "','" & fulname & "','" & pin & "','" & amt & "'); "
                        myComm.CommandType = CommandType.Text
                        myComm.Connection = myCon
                        myComm.ExecuteNonQuery()
                        myCon.Close()
                        m = m + q
                    Loop
                    m = 0
                    n = n + 1
                Loop
                MsgBox("Upload Completed..." & " With a total of " & " " & r & " " & "Records" & " " & "Loaded")
                fileName = ""



                Dim conn As New SqlClient.SqlConnection
                conn.ConnectionString = cont_string
                conn.Open()
                Dim cmdUser As New SqlClient.SqlCommand
                Dim daUser As New SqlClient.SqlDataAdapter
                Dim dsUser As New DataSet
                Dim dtUser As New DataTable
                Dim i As Integer = 1
                Dim dteDJF As Date
                dteDJF = Me.txtStartDate.Value
                dteDJF = Format(dteDJF, "yyy/M/dd")



                Dim sql As String = ""

                cmdUser = conn.CreateCommand


                sql = "select CSD_Part_No,csvlocation from LogdementCSV where employer_code ='" & lblClientID.Text & "' and day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "'"
                cmdUser.CommandText = sql
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "LogdementCSV")
                dtUser = dsUser.Tables("LogdementCSV")
                If dtUser.Rows(0).Item("csvlocation") Is DBNull.Value Then
                    rowCount = rowCount
                Else
                    rowCount = rowCount + dtUser.Rows(0).Item("CSD_Part_No")
                End If


                cmdUser.CommandText = "update LogdementCSV set UniqueID ='" & Me.txtUniqueID.Text & "',CSVLoaded ='" & i & "',CSD_Part_No='" & rowCount & "', CSVLocation ='" & Me.txtfileName.Text & "' where employer_code = '" & Me.lblClientID.Text & "'"
                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()

                conn.Close()


                Exit Sub
            Catch exception As Exception
                MsgBox(exception.Message)
                ' rollback()
                fileName = ""
                Exit Sub
            End Try
        Else
            Exit Sub
        End If


    End Sub


    Private Sub btnUploadCSV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        update_table()
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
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
        lblAmount.Text = Format(getCVSTotal(strFilePath, fileName), "###,0##.00")
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        load_uncleared()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim sql As String = ""
        Dim Cteam As New ArrayList
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        Cteam.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        Dim uniqueID As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "select fkiclientid from mfr500 where fkiclientid is not null"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr500")
            dtUser = dsUser.Tables("mfr500")
            Do While i < dtUser.Rows.Count
                uniqueID = dtUser.Rows(i).Item("fkiclientid")


                'cmdUser.CommandText = "update LogdementCSV set UniqueID = '" & uniqueID & "',CSVLoaded ='" & i & "',CSD_Part_No='" & uniqueID & "', CSVLocation ='" & Me.txtfileName.Text & "' where employer_code = '" & Me.lblClientID.Text & "'"

                cmdUser.CommandText = "update mfr500 set partCount = (select count(txtidno) from mfr501 where fkiclientid ='" & uniqueID & "') where fkiclientid ='" & uniqueID & "' "

                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()

                i = i + 1
            Loop
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub
End Class








