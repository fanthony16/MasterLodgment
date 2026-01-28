Imports System.IO
Imports Microsoft.Office.Interop

Public Class frmStateRemitance
    Dim path_Active As String = "c:\PencomReport"
    Dim ssubplan As String
    Dim startDate As DateTime = DateTime.Now
    Dim myCon As New SqlClient.SqlConnection
    Private Sub frmStateRemitance_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        With Me.cbState

            cbState.Items.Add("Niger State")
            cbState.Items.Add("Abia State")
            cbState.Items.Add("Abuja State")
            cbState.Items.Add("Bayelsa State")
            cbState.Items.Add("Imo State")
            cbState.Items.Add("Kaduna State")
            cbState.Items.Add("Kebbi State")
            cbState.Items.Add("Kogi State")
            cbState.Items.Add("Kwara State")
            cbState.Items.Add("Lagos State")
            cbState.Items.Add("Ogun State")
            cbState.Items.Add("Ondo State")
            cbState.Items.Add("Oyo State")
            cbState.Items.Add("Rivers State")
            cbState.Items.Add("Zamfara State")

        End With


    End Sub
    Private Sub cbState_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbState.SelectedIndexChanged

        ssubplan = Me.cbState.Text
        Select Case Me.cbState.Text
            Case Is = "Niger State"
                ssubplan = "800"
            Case Is = "Abia State"
                ssubplan = "801"
            Case Is = "Abuja State"
                ssubplan = "802"
            Case Is = "Bayelsa State"
                ssubplan = "807"
            Case Is = "Imo State"
                ssubplan = "817"
            Case Is = "Kaduna State"
                ssubplan = "819"
            Case Is = "Kebbi State"
                ssubplan = "822"
            Case Is = "Kogi State"
                ssubplan = "823"
            Case Is = "Kwara State"
                ssubplan = "824"
            Case Is = "Lagos State"
                ssubplan = "825"
            Case Is = "Ogun State"
                ssubplan = "828"
            Case Is = "Ondo State"
                ssubplan = "829"
            Case Is = "Oyo State"
                ssubplan = "831"
            Case Is = "River State"
                ssubplan = "833"
            Case Is = "Zamfara State"
                ssubplan = "837"
        End Select




    End Sub
    Private Sub process()

        Dim sql As String = ""
        'Dim conn As New SqlClient.SqlConnection

        Dim myComm As New SqlClient.SqlCommand
        Dim Dadpt As New SqlClient.SqlDataAdapter
        Dim dset As New DataSet
        Dim dtbl As New DataTable

        myCon.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=masterclient;Connect Timeout=360"
        myCon.Open()

        'myComm.CommandText = "select a.txtIDno from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID where isnull(a.txtIDno,'') <> '' and substring(txtsubplanid,1,3)='" & ssubplan & "'"


        myComm.CommandText = "select txtIDno from stateReport where txtIDno not in (select pin from femii)"

        '  myComm.CommandText = "select distinct a.txtIDno from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID inner join FundNUnfundTable d on d.IDNo = a.txtIDno inner join tblaccounts e on e.fkimemberid = b.pkimemberid where isnull(a.txtIDno,'') <> '' and d.FundStatus ='Funded' and substring(txtsubplanid,1,3)='" & ssubplan & "' and month(e.dteAccountingDate) = month('" & txtDate.Value & "') and year(e.dteAccountingDate) = year('" & txtDate.Value & "')  and a.txtidno not in (select pin from femii)"

        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        Dadpt.SelectCommand = myComm
        ' Dadpt.Fill(dset, ",tblMemberFundInformation,tblClients")
        'dtbl = dset.Tables(",tblMemberFundInformation,tblClients")

        Dadpt.Fill(dset, ",stateReport")
        dtbl = dset.Tables(",stateReport")


        Dim v, x, y As String

        Dim q, r, n, m As Integer
        Dim drow() As DataRow
        q = dtbl.Columns.Count
        r = dtbl.Rows.Count

        n = 0
        m = 0
        drow = dtbl.Select()
        Do While n < dtbl.Rows.Count
            v = drow(n).Item(m)
            'v = "PEN200229808821"


            '' ''Dim sNWind As String, conn As New ADODB.Connection(), rs As ADODB.Recordset
            '' ''conn.Open("DSN=ENPOWER;UID=sa;Pwd=masterclient;Connect Timeout=360")
            '' ''sNWind = "select a.pkiMemberID from tblMemberFundInformation a 	inner join tblPeople b on a.fkiPersonID = b.pkiPersonID	where  b.txtIDno = '" & v & "'"
            '' ''rs = New ADODB.Recordset
            '' ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ' '' ''y = rs.Fields.Item(0).Value.ToString
            '' ''y = rs.Fields.Item("pkiMemberID").Value.ToString







            Dim sNWind As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=masterclient"
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            sNWind = "select a.pkiMemberID from tblMemberFundInformation a 	inner join tblPeople b on a.fkiPersonID = b.pkiPersonID	where  b.txtIDno = '" & v & "'"
            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblMemberFundInformation")
            dtUser = dsUser.Tables("tblMemberFundInformation")

            y = dtUser.Rows(0).Item(0).ToString



            'y = rs.Fields.Item("pkiMemberID").Value.ToString







            'getting net remittance
            Dim NetRE As String, int_todate As Double
            int_todate = 0
            cmdUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            cmdUser = conn.CreateCommand
            'sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8  , 40)  and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "')"
            'rs = New ADODB.Recordset
            'rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            'NetRE = rs.Fields.Item(0).Value.ToString

            sNWind = ""
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8  , 40)  and month(dteAccountingDate) = month('" & txtDate.Value & "') and year(dteAccountingDate) = year('" & txtDate.Value & "')"
            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblAccounts")
            dtUser = dsUser.Tables("tblAccounts")
            'NetRE = rs.Fields.Item(0).Value.ToString
            NetRE = dtUser.Rows(0).Item(0).ToString





            '' '' '' '' getting net units
            ' '' '' ''Dim NetUnit As String
            ' '' '' ''sNWind = "select sum(isnull(numProductUnits,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8  , 40) and year(dteAccountingDate) <= year('" & txtdate.Text & "')"
            ' '' '' ''rs = New ADODB.Recordset
            ' '' '' ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ' '' '' ''NetUnit = rs.Fields.Item(0).Value.ToString


            ' getting total gross remitted
            Dim grossEE As Double
            cmdUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            cmdUser = conn.CreateCommand
            ' ''sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "')"
            ' ''rs = New ADODB.Recordset
            ' ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ' ''grossEE = rs.Fields.Item(0).Value.ToString



            sNWind = ""
            'sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "')"

            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and  year(dteAccountingDate) <= year('" & txtDate.Text & "')"


            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblAccounts")
            dtUser = dsUser.Tables("tblAccounts")
            If dtUser.Rows(0).Item(0).Equals(DBNull.Value) Then
                grossEE = 0
            Else
                grossEE = dtUser.Rows(0).Item(0)
            End If





            ''''''' getting total gross remitted brought forward from previous year specified 

            ' getting total remitted for a particular month
            Dim grossBF As String, yr As Integer, bf As String
            yr = Year(txtDate.Text) - 1
            ''sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "')"

            ''rs = New ADODB.Recordset
            ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ''grossBF = rs.Fields.Item(0).Value.ToString
            ''bf = rs.Fields.Item(0).Value.ToString



            cmdUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            cmdUser = conn.CreateCommand
            sNWind = ""
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "')"
            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblAccounts")
            dtUser = dsUser.Tables("tblAccounts")
            grossBF = dtUser.Rows(0).Item(0).ToString
            bf = dtUser.Rows(0).Item(0).ToString







            Dim monthER(12), monthEE(12), my As String, i As Integer, totallER As Double, cumER As Double


            ' ''sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "'  and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "') and intERPortion= 1"
            ' ''rs = New ADODB.Recordset
            ' ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ' ''If rs.Fields.Item(0).Value.ToString = "" Then
            ' ''    cumER = totallER
            ' ''Else

            ' ''    cumER = totallER + rs.Fields.Item(0).Value
            ' ''End If

            cmdUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            cmdUser = conn.CreateCommand
            sNWind = ""

            sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "'  and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "') and intERPortion= 1"

            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblAccounts")
            dtUser = dsUser.Tables("tblAccounts")


            If dtUser.Rows(0).Item(0).ToString = "" Then
                cumER = totallER
            Else
                cumER = totallER + dtUser.Rows(0).Item(0)
            End If







            'getting employee remittance for the year specified
            Dim totallEE, totall As Double, cumEE As Double


            ' ''sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "') and intERPortion = 0"

            ' ''rs = New ADODB.Recordset
            ' ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ' ''x = rs.Fields.Item(0).Value.ToString
            ' ''If rs.Fields.Item(0).Value.ToString = "" Then
            ' ''    cumEE = totallEE
            ' ''Else

            ' ''    cumEE = totallEE + rs.Fields.Item(0).Value
            ' ''End If
            cmdUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            cmdUser = conn.CreateCommand
            sNWind = ""
            sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "') and intERPortion = 0"

            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblAccounts")
            dtUser = dsUser.Tables("tblAccounts")
            x = dtUser.Rows(0).Item(0).ToString

            If dtUser.Rows(0).Item(0).ToString = "" Then
                cumEE = totallEE
            Else
                cumEE = totallEE + dtUser.Rows(0).Item(0)
            End If








            'getting total number of accounting mounths
            Dim no_of_months As Integer = 0

            ' ''sNWind = "select  count(distinct dteAccountingDate) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "') "
            ' ''rs = New ADODB.Recordset
            ' ''rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ' ''no_of_months = rs.Fields.Item(0).Value.ToString

            cmdUser = New SqlClient.SqlCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            cmdUser = conn.CreateCommand
            sNWind = ""
            sNWind = "select  count(distinct dteAccountingDate) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and month(dteAccountingDate) = month('" & txtDate.Text & "') and year(dteAccountingDate) = year('" & txtDate.Text & "') "

            cmdUser.CommandText = sNWind
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblAccounts")
            dtUser = dsUser.Tables("tblAccounts")
            If dtUser.Rows(0).Item(0).Equals(DBNull.Value) Then
                no_of_months = 0
            Else
                no_of_months = dtUser.Rows(0).Item(0)
            End If
            'no_of_months = dtUser.Rows(0).Item(0).Value







            Dim cumm As String
            'totall = cumEE + cumER
            totall = grossEE
            'grossBF
            'getting employer remittance for the year specified
            grossEE = grossEE - (cumER + cumEE)
            cumm = grossEE.ToString
            Dim myComu As New SqlClient.SqlCommand

            myComu.CommandText = "INSERT INTO Femi (Name ,PIN ,Cummulative ,No_of_Months,Employer,Employee,Total,Credited,Remarks) select (select distinct isnull(a.txtSurname,'')+' '+ isnull(a.txtFirstname,'')+' '+ isnull(a.txtOtherNames,'')),a.txtIDNo,'" & cumm & "','" & no_of_months & "','" & cumER & "','" & cumEE & "','" & totall & "','" & grossEE & "','OK' from tblPeople a,tblMemberFundInformation b where(a.pkiPersonID = b.fkiPersonID) and fkiClientID in (select distinct pkiClientID from tblClients where substring(txtsubplanid,1,3)='" & ssubplan & "') and  txtIDNo = '" & v & "' "



            myComu.CommandType = CommandType.Text
            myComu.Connection = myCon
            myComu.ExecuteNonQuery()



            n = n + 1

        Loop
        myCon.Close()

        '       If MsgBox("Record Generation Successful.Do you want to Export per Sub Groups ?..", vbYesNo + vbInformation, "Pensure") = vbYes Then
        ' cboCategory.Visible = True
        ' Label3.Visible = True
        ' btnGo.Visible = True
        ' Exit Sub
        ' Else
        ' Exit Sub
        ' End If
        '   MsgBox("Completed...")








    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        lbltimer.Text = sTime
        If ProgressBar1.Value = ProgressBar1.Maximum Then
            ProgressBar1.Value = 0
        End If
        ProgressBar1.PerformStep()

    End Sub
    Private Sub btngenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btngenerate.Click
        Dim myComu As New SqlClient.SqlCommand
        myCon.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=masterclient;Connect Timeout=360"
        myCon.Open()

        myComu.CommandText = "delete from femi"
        myComu.CommandType = CommandType.Text
        myComu.Connection = myCon
        myComu.ExecuteNonQuery()
        myCon.Close()
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim lblProgress As New Windows.Forms.Label
        Dim lbltimer As New Windows.Forms.Label
        Dim cbState As New Windows.Forms.ComboBox
        process()

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        ProgressBar1.Value = 0
        lblProgress.Text = "Completed...."
        ProgressBar1.Value = 0
        Timer1.Stop()


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        save_extract()
    End Sub
    Private Sub save_extract()
        'If Directory.Exists(path_Active) Then
        'Directory.Delete(path_Active, True)
        'Directory.CreateDirectory(path_Active)
        'Else
        'Directory.CreateDirectory(path_Active)
        'End If
        Dim sNWind As String, i As Integer
        Dim conn As New ADODB.Connection()
        conn.Open("DSN=ENPOWER;UID=sa;Pwd=masterclient")
        '        sNWind = "select * from LagosReportFemi2 where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_ACTIVE where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
        sNWind = "select * from femi"
        Dim rs As ADODB.Recordset
        rs = New ADODB.Recordset
        rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        i = rs.RecordCount
        'Create a new workbook in Excel.
        Dim oExcel As Object
        Dim oBook As Object
        Dim oSheet As Object
        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add
        oSheet = oBook.Worksheets(1)
        'Transfer the field names to Row 1 of the worksheet:
        'Note: CopyFromRecordset copies only the data and not the field
        '      names, so you can transfer the fieldnames by traversing the
        '      fields collection.
        Dim n As Int32
        For n = 1 To rs.Fields.Count
            oSheet.Cells(1, n).Value = rs.Fields(n - 1).Name
        Next

        'Transfer the data to Excel.
        oSheet.Range("A2").CopyFromRecordset(rs)
        'Save the workbook and quit Excel.
        'oBook.SaveAs(path_Active & "LAGOS_SCHEDULE_ACTIVE.xls")

        oBook.SaveAs(path_Active & Me.cbState.Text & ".xls")

        oSheet = Nothing
        oBook = Nothing
        rs.Close()
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        'Close the connection.
        conn.Close()
        MsgBox("Data Extracted Successfully...")
    End Sub
End Class