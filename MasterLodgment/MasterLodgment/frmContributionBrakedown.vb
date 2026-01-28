
'Imports Microsoft.Office.Interop

Imports System.IO
Imports System.Text

Public Class frmContributionBrakedown
    Dim dtData As New DataTable
    Dim startDate As Date
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim PINs As New ArrayList
    Dim findStatus As Integer
    Dim WithEvents recStatus As New Progress
    Delegate Sub SetTextCallback(ByVal [text] As String)

    Private Sub frmLagosReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        'Me.rdEmployer.Checked = True
        'Me.rdParticipant.Checked = False

       


    End Sub
    Private Sub processParticipants()

        Dim myCon, connn As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim Dadpt As New SqlClient.SqlDataAdapter
        Dim dset As New DataSet
        Dim dtbl As New DataTable
        Dim txtClientID As String
        myCon.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug;Connect Timeout=90"
        myCon.Open()
      
        myComm.CommandText = "select  txtidno,fkiclientid from memberinformationview where fkiclientid = '" & lblClientID.Text & "' "
        'and txtidno not in (select txtidno from lagosreportfemi where txtusername = 'o-taiwo')"
        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        Dadpt.SelectCommand = myComm
        Dadpt.Fill(dset, ",memberinformationview")
        dtbl = dset.Tables(",memberinformationview")

        Dim v, x, y As String
        Dim q, r, n, m As Integer
        'Dim drow() As DataRow
        'q = dtbl.Columns.Count
        'r = dtbl.Rows.Count

        n = 0
        m = 0
        '  drow = dtbl.Select()


        Do While n < dtbl.Rows.Count
            ' Do While n < PINs.Count
            'v = CStr(PINs.Item(n))
            v = dtbl.Rows(n).Item(0)
            'v = "PEN200229808821"
            ' txtClientID = drow(0).Item(1)
            Dim sNWind As String, conn As New ADODB.Connection(), rs As ADODB.Recordset
            conn.Open("DSN=ENPOWER;UID=ibs;PWD=vaug;Connect Timeout=2000")

            sNWind = "select a.pkiMemberID from tblMemberFundInformation a 	inner join tblPeople b on a.fkiPersonID = b.pkiPersonID	where  b.txtIDno = '" & v & "'"


            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            y = ""
            y = rs.Fields.Item("pkiMemberID").Value.ToString


            '''''''''''''''''''''''''''''''
            'getting net remittance


            Dim NetRE As String, int_todate As Double
            int_todate = 0
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40)  and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"

            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            NetRE = rs.Fields.Item(0).Value.ToString
            'NetRE = rs.Fields.Item(0).Value

            ' getting net units
            Dim NetUnit As String
            sNWind = "select sum(isnull(numProductUnits,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            NetUnit = rs.Fields.Item(0).Value.ToString



            ' getting total gross remitted
            Dim grossEE As String
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"
            'CDate(txtdate.Text).Year
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            grossEE = rs.Fields.Item(0).Value.ToString


            ' getting total gross remitted brought forward from previous year specified 
            Dim grossBF As String, yr As Integer, bf As String
            yr = Year(txtdate.Text) - 1
            ' yr = CInt(LTrim(RTrim(cbYear.Text))) - 1

            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and year(dteAccountingDate) <= '" & yr & "'"


            'sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and year(dteEffectiveDate) >= '2007' and month(dteEffectiveDate) >= '10' and day(dteEffectiveDate) >= '18' and year(dteEffectiveDate) <= '" & yr & "'"

            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            grossBF = rs.Fields.Item(0).Value.ToString
            bf = rs.Fields.Item(0).Value.ToString


            ' getting oracle number
            Dim oracle_number As String
            On Error Resume Next
            sNWind = "select oracle_number from lagosdata where txtidno ='" & v & "'"
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            oracle_number = rs.Fields.Item(0).Value.ToString






            'getting employer remittance for the year specified

            Dim monthER(12), monthEE(12), my As String, i As Integer, totallER As Double
            totallER = 0
            i = 1
            Do While i <= 12
                sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and month(dteAccountingDate) = '" & i & "' AND year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and intERPortion= 1"
                rs = New ADODB.Recordset
                rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                If rs.Fields.Item(0).Value.ToString = "" Then
                    totallER = totallER
                Else
                    totallER = totallER + rs.Fields.Item(0).Value
                End If

                monthER(i) = rs.Fields.Item(0).Value.ToString
                my = monthER(i)
                i = i + 1
            Loop

            'getting employee remittance for the year specified
            Dim totallEE, totall As Double
            totallEE = 0
            i = 1
            Do While i <= 12
                sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and month(dteAccountingDate) = '" & i & "' AND year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and intERPortion = 0"
                rs = New ADODB.Recordset
                rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                x = rs.Fields.Item(0).Value.ToString
                If rs.Fields.Item(0).Value.ToString = "" Then
                    totallEE = totallEE
                Else
                    totallEE = totallEE + rs.Fields.Item(0).Value
                End If
                monthEE(i) = rs.Fields.Item(0).Value.ToString
                my = monthEE(i)

                i = i + 1
            Loop

            If bf = "" Then
                totall = totallER + totallEE
            Else
                totall = totallER + totallEE + (Convert.ToDouble(bf))
            End If

            If NetRE = "" Then
                int_todate = int_todate
            Else
                'int_todate = (txtCurrentPrice.Text * (Convert.ToDouble(NetUnit))) - totall
                int_todate = (1.5602 * (Convert.ToDouble(NetUnit))) - Convert.ToDouble(NetRE)

            End If

            Dim myComu As New SqlClient.SqlCommand






            '''''per pin '''''
            myComu.CommandText = "INSERT INTO lagosreportfemi (Ministry ,txtMemberNo ,txtNames ,txtIDNo,[balB_F],Jan_EMPLOYER,Jan_EMPLOYEE,feb_EMPLOYER,feb_EMPLOYEE,mar_EMPLOYER,mar_EMPLOYEE,apr_EMPLOYER,apr_EMPLOYEE,may_EMPLOYER,may_EMPLOYEE,jun_EMPLOYER,jun_EMPLOYEE,jul_EMPLOYER,jul_EMPLOYEE,aug_EMPLOYER,aug_EMPLOYEE,sep_EMPLOYER,sep_EMPLOYEE,oct_EMPLOYER,oct_EMPLOYEE,nov_EMPLOYER,nov_EMPLOYEE,dec_EMPLOYER,dec_EMPLOYEE,Year,Total,Int_todate,txtUserName) select (select altClientName2 from tblClients where pkiClientID = b.fkiClientID), '" & oracle_number & "',(select distinct ISNULL(a.txtSurname,'')+' '+ ISNULL(a.txtFirstname,'')+' '+ ISNULL(a.txtOtherNames,'')),a.txtIDNo,'" & grossBF & "','" & monthER(1) & "','" & monthEE(1) & "','" & monthER(2) & "','" & monthEE(2) & "','" & monthER(3) & "','" & monthEE(3) & "','" & monthER(4) & "','" & monthEE(4) & "','" & monthER(5) & "','" & monthEE(5) & "','" & monthER(6) & "','" & monthEE(6) & "','" & monthER(7) & "','" & monthEE(7) & "','" & monthER(8) & "','" & monthEE(8) & "','" & monthER(9) & "','" & monthEE(9) & "','" & monthER(10) & "','" & monthEE(10) & "','" & monthER(11) & "','" & monthEE(11) & "','" & monthER(12) & "','" & monthEE(12) & "','" & CDate(txtdate.Text).Year & "'," & totall & "," & int_todate & ",'" & UName & "' from tblPeople a,tblMemberFundInformation b, tblclients c where(a.pkiPersonID = b.fkiPersonID)   and b.fkiclientid = c.pkiclientid and c.fkiclientparentid = 2 and  txtIDNo = '" & v & "'"

            'and blnmember = 0 and blnpensioner = 1

            myComu.CommandType = CommandType.Text
            myComu.Connection = myCon
            myComu.ExecuteNonQuery()


            n = n + 1
        Loop
        myCon.Close()
        '   connn.Close()

    End Sub

    Private Sub Process()
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim Dadpt As New SqlClient.SqlDataAdapter
        Dim dset As New DataSet
        Dim dtbl As New DataTable
        Dim txtClientID As String
        myCon.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug;Connect Timeout=1000"
        myCon.Open()

        '   myComm.CommandText = "select distinct a.txtIDno, c.pkiClientID from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID inner join tblaccounts d on c.pkiClientid = d.fkiClientid where isnull(a.txtIDno,'') <> '' and txtsarsno = '" & Me.lblEmployerCode.Text & "'"

        '  myComm.CommandText = "select  txtidno,fkiclientid from memberinformationview where txtsarsno = 'PR0000242552"

        myComm.CommandText = "select distinct a.txtIDno, c.pkiClientID from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID inner join tblaccounts d on c.pkiClientid = d.fkiClientid where isnull(a.txtIDno,'') <> '' and txtsarsno = 'PR0000605490'"

        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        myComm.CommandTimeout = 2000
        Dadpt.SelectCommand = myComm
        'Dadpt.Fill(dset, ",tblMemberFundInformation,tblClients")
        'dtbl = dset.Tables(",tblMemberFundInformation,tblClients")

        Dadpt.Fill(dset, ",memberinformationview")
        dtbl = dset.Tables(",memberinformationview")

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
            txtClientID = drow(n).Item(1)
            Dim sNWind As String, conn As New ADODB.Connection(), rs As ADODB.Recordset
            conn.Open("DSN=ENPOWER;UID=ibs;PWD=vaug;Connect Timeout=1000")
            sNWind = "select a.pkiMemberID from tblMemberFundInformation a 	inner join tblPeople b on a.fkiPersonID = b.pkiPersonID	where  b.txtIDno = '" & v & "'"


            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            y = rs.Fields.Item("pkiMemberID").Value.ToString


            '''''''''''''''''''''''''''''''
            'getting net remittance


            Dim NetRE As String, int_todate As Double
            int_todate = 0
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and fkiClientID = '" & Me.lblClientID.Text & "' and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"

            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            NetRE = rs.Fields.Item(0).Value.ToString
            'NetRE = rs.Fields.Item(0).Value

            ' getting net units
            Dim NetUnit As String
            sNWind = "select sum(isnull(numProductUnits,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and fkiClientID = '" & Me.lblClientID.Text & "' and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            NetUnit = rs.Fields.Item(0).Value.ToString



            ' getting total gross remitted
            Dim grossEE As String
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and fkiClientID = '" & Me.lblClientID.Text & "' and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"
            'CDate(txtdate.Text).Year
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            grossEE = rs.Fields.Item(0).Value.ToString


            ' getting total gross remitted brought forward from previous year specified 
            Dim grossBF As String, yr As Integer, bf As String
            yr = Year(txtdate.Text) - 1
            ' yr = CInt(LTrim(RTrim(cbYear.Text))) - 1

            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and fkiClientID = '" & Me.lblClientID.Text & "' and year(dteAccountingDate) <= '" & yr & "'"


            'sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and year(dteEffectiveDate) >= '2007' and month(dteEffectiveDate) >= '10' and day(dteEffectiveDate) >= '18' and year(dteEffectiveDate) <= '" & yr & "'"

            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            grossBF = rs.Fields.Item(0).Value.ToString
            bf = rs.Fields.Item(0).Value.ToString


            ' getting oracle number
            Dim oracle_number As String
            On Error Resume Next
            sNWind = "select oracle_number from lagosdata where txtidno ='" & v & "'"
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            oracle_number = rs.Fields.Item(0).Value.ToString






            'getting employer remittance for the year specified

            Dim monthER(12), monthEE(12), my As String, i As Integer, totallER As Double
            totallER = 0
            i = 1
            Do While i <= 12
                sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and fkiClientID = '" & Me.lblClientID.Text & "' and month(dteAccountingDate) = '" & i & "' AND year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and intERPortion= 1"
                rs = New ADODB.Recordset
                rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                If rs.Fields.Item(0).Value.ToString = "" Then
                    totallER = totallER
                Else
                    totallER = totallER + rs.Fields.Item(0).Value
                End If

                monthER(i) = rs.Fields.Item(0).Value.ToString
                my = monthER(i)
                i = i + 1
            Loop

            'getting employee remittance for the year specified
            Dim totallEE, totall As Double
            totallEE = 0
            i = 1
            Do While i <= 12
                sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and fkiClientID = '" & Me.lblClientID.Text & "' and month(dteAccountingDate) = '" & i & "' AND year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and intERPortion = 0"
                rs = New ADODB.Recordset
                rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                x = rs.Fields.Item(0).Value.ToString
                If rs.Fields.Item(0).Value.ToString = "" Then
                    totallEE = totallEE
                Else
                    totallEE = totallEE + rs.Fields.Item(0).Value
                End If
                monthEE(i) = rs.Fields.Item(0).Value.ToString
                my = monthEE(i)

                i = i + 1
            Loop

            If bf = "" Then
                totall = totallER + totallEE
            Else
                totall = totallER + totallEE + (Convert.ToDouble(bf))
            End If

            If NetRE = "" Then
                int_todate = int_todate
            Else
                'int_todate = (txtCurrentPrice.Text * (Convert.ToDouble(NetUnit))) - totall
                '  int_todate = (txtCurrentPrice.Text * (Convert.ToDouble(NetUnit))) - NetRE

            End If

            Dim myComu As New SqlClient.SqlCommand

            '''like 'stla%') and  txtIDNo = '" & v & "' "

            ''''''''''''''''''''''''''
            ''''''correct script''''''
            ''''''''''''''''''''''''''

            myComu.CommandText = "INSERT INTO LagosReportFemi (Ministry ,txtMemberNo ,txtNames ,txtIDNo,[balB_F],Jan_EMPLOYER,Jan_EMPLOYEE,feb_EMPLOYER,feb_EMPLOYEE,mar_EMPLOYER,mar_EMPLOYEE,apr_EMPLOYER,apr_EMPLOYEE,may_EMPLOYER,may_EMPLOYEE,jun_EMPLOYER,jun_EMPLOYEE,jul_EMPLOYER,jul_EMPLOYEE,aug_EMPLOYER,aug_EMPLOYEE,sep_EMPLOYER,sep_EMPLOYEE,oct_EMPLOYER,oct_EMPLOYEE,nov_EMPLOYER,nov_EMPLOYEE,dec_EMPLOYER,dec_EMPLOYEE,Year,Total,Int_todate) select (select altClientName2 from tblClients where pkiClientID = b.fkiClientID), '" & oracle_number & "',(select distinct ISNULL(a.txtSurname,'')+' '+ ISNULL(a.txtFirstname,'')+' '+ ISNULL(a.txtOtherNames,'')),a.txtIDNo,'" & grossBF & "','" & monthER(1) & "','" & monthEE(1) & "','" & monthER(2) & "','" & monthEE(2) & "','" & monthER(3) & "','" & monthEE(3) & "','" & monthER(4) & "','" & monthEE(4) & "','" & monthER(5) & "','" & monthEE(5) & "','" & monthER(6) & "','" & monthEE(6) & "','" & monthER(7) & "','" & monthEE(7) & "','" & monthER(8) & "','" & monthEE(8) & "','" & monthER(9) & "','" & monthEE(9) & "','" & monthER(10) & "','" & monthEE(10) & "','" & monthER(11) & "','" & monthEE(11) & "','" & monthER(12) & "','" & monthEE(12) & "','" & CDate(txtdate.Text).Year & "'," & totall & "," & int_todate & " from tblPeople a,tblMemberFundInformation b where(a.pkiPersonID = b.fkiPersonID) and  txtIDNo = '" & v & "' "





            '''''per pin '''''
            '   myComu.CommandText = "INSERT INTO LagosReportFemi (Ministry ,txtMemberNo ,txtNames ,txtIDNo,[balB_F],Jan_EMPLOYER,Jan_EMPLOYEE,feb_EMPLOYER,feb_EMPLOYEE,mar_EMPLOYER,mar_EMPLOYEE,apr_EMPLOYER,apr_EMPLOYEE,may_EMPLOYER,may_EMPLOYEE,jun_EMPLOYER,jun_EMPLOYEE,jul_EMPLOYER,jul_EMPLOYEE,aug_EMPLOYER,aug_EMPLOYEE,sep_EMPLOYER,sep_EMPLOYEE,oct_EMPLOYER,oct_EMPLOYEE,nov_EMPLOYER,nov_EMPLOYEE,dec_EMPLOYER,dec_EMPLOYEE,Year,Total,Int_todate) select (select altClientName2 from tblClients where pkiClientID = b.fkiClientID), '" & oracle_number & "',(select distinct ISNULL(a.txtSurname,'')+' '+ ISNULL(a.txtFirstname,'')+' '+ ISNULL(a.txtOtherNames,'')),a.txtIDNo,'" & grossBF & "','" & monthER(1) & "','" & monthEE(1) & "','" & monthER(2) & "','" & monthEE(2) & "','" & monthER(3) & "','" & monthEE(3) & "','" & monthER(4) & "','" & monthEE(4) & "','" & monthER(5) & "','" & monthEE(5) & "','" & monthER(6) & "','" & monthEE(6) & "','" & monthER(7) & "','" & monthEE(7) & "','" & monthER(8) & "','" & monthEE(8) & "','" & monthER(9) & "','" & monthEE(9) & "','" & monthER(10) & "','" & monthEE(10) & "','" & monthER(11) & "','" & monthEE(11) & "','" & monthER(12) & "','" & monthEE(12) & "','" & CDate(txtdate.Text).Year & "'," & totall & "," & int_todate & " from tblPeople a,tblMemberFundInformation b, tblclients c where(a.pkiPersonID = b.fkiPersonID)   and b.fkiclientid = c.pkiclientid and c.fkiclientparentid = 2 and  txtIDNo = '" & v & "'"

            'and blnmember = 0 and blnpensioner = 1

            myComu.CommandType = CommandType.Text
            myComu.Connection = myCon
            myComu.ExecuteNonQuery()
            n = n + 1
        Loop
        myCon.Close()

    End Sub

    Private Sub delete()

        Dim myComu As New SqlClient.SqlCommand
        Dim conn As New SqlClient.SqlConnection
        ' conn.ConnectionString = "data Source=t-ENPOWER;Initial Catalog=Moneybook_Fund;User ID=ibs;Pwd=vaug;Connect Timeout=1000"

        Try


            conn.ConnectionString = cont_string

            conn.Open()


            'myComu.CommandText = "delete from LagosReportFemi where txtUserName = '" & UName & "'"
            'myComu.CommandType = CommandType.Text
            'myComu.Connection = myCon
            'myComu.ExecuteNonQuery()
            'myCon.Close()
            'If findStatus = 0 Then
            '   processParticipants()
            'ElseIf findStatus = 1 Then
            '  Process()
            '  processParticipants()
            '  End If





            ' conn.ConnectionString = cont_string

            'conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getContributionBreakDown", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Cliendid", SqlDbType.Int))
            myCommand.Parameters("@Cliendid").Value = CInt(lblClientID.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UserName", SqlDbType.VarChar))
            myCommand.Parameters("@UserName").Value = UName

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ConDate", SqlDbType.DateTime))
            myCommand.Parameters("@ConDate").Value = Me.txtdate.Value
            myCommand.ExecuteNonQuery()

            'recStatus.loopCount = 0
            'MsgBox("Your files occupy " & Me.recStatus.getBrakeDownGenerated(CInt(Me.lblClientID.Text)) & " bytes on the drive")
            'Me.recStatus.getBrakeDownGenerated(CInt(Me.lblClientID.Text))
            'daUser.SelectCommand = myCommand
            'daUser.Fill(dsUser, "ContributionControl")
            'dtUser = dsUser.Tables("ContributionControl")
            'SaveData = dtUser
            'DataGrid1.SetDataBinding(dsUser, "ContributionControl")

        Catch ex As Exception

        End Try

    End Sub
    Private Sub btnClose_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        MsgBox("" & CDate(txtdate.Text).Year)
        'Me.cboCategory.Text = ""
        'Me.txtCurrentPrice.Text = ""
        ' Me.btnGo.Visible = False
        ' Me.cboCategory.Visible = False
        '   Me.Label3.Visible = False
    End Sub


    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub btnGo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '  Export_Data()
    End Sub

    Private Sub txtdate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork


        'If Me.txtCurrentPrice.Text = "" Or Me.txtEmpCode.Text = "" Then
        '    MsgBox("Please Enter Required Information...")
        '    Exit Sub
        'End If
        '  delete()

        Dim conn As New SqlClient.SqlConnection
        '  cont_string = "data Source=t-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getContributionBreakDown", conn)
        myCommand.CommandType = CommandType.StoredProcedure
        myCommand.CommandTimeout = 3000


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@Cliendid", SqlDbType.Int))
        myCommand.Parameters("@Cliendid").Value = CInt(lblClientID.Text)

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@UserName", SqlDbType.VarChar))
        myCommand.Parameters("@UserName").Value = UName

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@ConDate", SqlDbType.DateTime))
        myCommand.Parameters("@ConDate").Value = Me.txtdate.Value

        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "lagosreportfemi")
        dtUser = dsUser.Tables("lagosreportfemi")
        e.Result = dtUser
        conn.Close()


        'Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getContributionBreakDown", conn)
        'myCommand.CommandTimeout = 1000
        'myCommand.CommandType = CommandType.StoredProcedure
        'daUser.SelectCommand = myCommand
        'daUser.Fill(dsUser, "lagosreportfemi")
        'dtUser = dsUser.Tables("lagosreportfemi")
        'e.Result = dtUser
        'conn.Close()



    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Dim counter As Integer
        Dim dt As New DataTable
        dt = e.Result
        dtData = dt

        'SELECT [Ministry] as [Employer Name],[txtNames] as [Full Names],[txtIDNo] as PIN,isnull([balB_F],0) as [B/F],isnull([Jan_EMPLOYER],0) as Jan_EMPLOYER,isnull([Jan_EMPLOYEE],0) as Jan_EMPLOYEE,isnull([feb_EMPLOYER],0) as feb_EMPLOYER,isnull([feb_EMPLOYEE],0) as feb_EMPLOYEE,isnull([mar_EMPLOYER],0) as mar_EMPLOYER,isnull([mar_EMPLOYEE],0) as mar_EMPLOYEE,isnull([apr_EMPLOYER],0) as apr_EMPLOYER,isnull([apr_EMPLOYEE],0) as apr_EMPLOYEE,isnull([may_EMPLOYER],0) as may_EMPLOYER,isnull([may_EMPLOYEE],0) as may_EMPLOYEE,isnull([jun_EMPLOYER],0) as jun_EMPLOYER,isnull([jun_EMPLOYEE],0) as jun_EMPLOYEE,isnull([jul_EMPLOYER],0) as jul_EMPLOYER,isnull([jul_EMPLOYEE],0) as jul_EMPLOYEE,isnull([aug_EMPLOYER],0) as aug_EMPLOYER,isnull([aug_EMPLOYEE],0) as aug_EMPLOYEE,isnull([sep_EMPLOYER],0) as sep_EMPLOYER,isnull([sep_EMPLOYEE],0) as sep_EMPLOYEE,isnull([oct_EMPLOYER],0) as oct_EMPLOYER,isnull([oct_EMPLOYEE],0) as oct_EMPLOYEE,isnull([nov_EMPLOYER],0) as nov_EMPLOYER,isnull([nov_EMPLOYEE],0) as nov_EMPLOYEE,isnull([dec_EMPLOYER],0) as dec_EMPLOYER,isnull([dec_EMPLOYEE],0) as dec_EMPLOYEE,isnull([Total],0) as [Total Contribution] FROM [Enpower_midas].[dbo].[LagosReportFemi] where txtUserName = '" & UName & "' order by [txtNames]

        gridContribution.Columns.Clear()
        gridContribution.Rows.Clear()
        gridContribution.ColumnCount = 29
        gridContribution.AllowUserToAddRows = False
        gridContribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridContribution.Columns(0).HeaderText = "Employer Name"
        gridContribution.Columns(0).Width = 200

        gridContribution.Columns(1).HeaderText = "Full Name"
        gridContribution.Columns(1).Width = 200

        gridContribution.Columns(2).HeaderText = "PIN"
        gridContribution.Columns(2).Width = 150
        gridContribution.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(3).HeaderText = "B/F"
        gridContribution.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(3).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(3).Width = 150

        gridContribution.Columns(4).HeaderText = "Jan_EMPLOYER"
        gridContribution.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(4).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(4).Width = 150

        gridContribution.Columns(5).HeaderText = "Jan_EMPLOYEE"
        gridContribution.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(5).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(5).Width = 150

        gridContribution.Columns(6).HeaderText = "Feb_EMPLOYER"
        gridContribution.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(6).Width = 150

        gridContribution.Columns(7).HeaderText = "Feb_EMPLOYEE"
        gridContribution.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(7).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(7).Width = 150

        gridContribution.Columns(8).HeaderText = "Mar_EMPLOYER"
        gridContribution.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(8).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(8).Width = 150

        gridContribution.Columns(9).HeaderText = "Mar_EMPLOYEE"
        gridContribution.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(9).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(9).Width = 150

        gridContribution.Columns(10).HeaderText = "Apr_EMPLOYER"
        gridContribution.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(10).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(10).Width = 150

        gridContribution.Columns(11).HeaderText = "Apr_EMPLOYEE"
        gridContribution.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(11).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(11).Width = 150

        gridContribution.Columns(12).HeaderText = "May_EMPLOYER"
        gridContribution.Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(12).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(12).Width = 150

        gridContribution.Columns(13).HeaderText = "May_EMPLOYEE"
        gridContribution.Columns(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(13).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(13).Width = 150

        gridContribution.Columns(14).HeaderText = "Jun_EMPLOYER"
        gridContribution.Columns(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(14).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(14).Width = 150

        gridContribution.Columns(15).HeaderText = "Jun_EMPLOYEE"
        gridContribution.Columns(15).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(15).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(15).Width = 150

        gridContribution.Columns(16).HeaderText = "Jul_EMPLOYER"
        gridContribution.Columns(16).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(16).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(16).Width = 150

        gridContribution.Columns(17).HeaderText = "Jul_EMPLOYEE"
        gridContribution.Columns(17).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(17).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(17).Width = 150

        gridContribution.Columns(18).HeaderText = "Aug_EMPLOYER"
        gridContribution.Columns(18).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(18).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(18).Width = 150

        gridContribution.Columns(19).HeaderText = "Aug_EMPLOYEE"
        gridContribution.Columns(19).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(19).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(19).Width = 150

        gridContribution.Columns(20).HeaderText = "Sep_EMPLOYER"
        gridContribution.Columns(20).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(20).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(20).Width = 150

        gridContribution.Columns(21).HeaderText = "Sep_EMPLOYEE"
        gridContribution.Columns(21).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(21).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(21).Width = 150

        gridContribution.Columns(22).HeaderText = "Oct_EMPLOYER"
        gridContribution.Columns(22).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(22).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(22).Width = 150

        gridContribution.Columns(23).HeaderText = "Oct_EMPLOYEE"
        gridContribution.Columns(23).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(23).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(23).Width = 150

        gridContribution.Columns(24).HeaderText = "Nov_EMPLOYER"
        gridContribution.Columns(24).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(24).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(24).Width = 150

        gridContribution.Columns(25).HeaderText = "Nov_EMPLOYEE"
        gridContribution.Columns(25).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(25).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(25).Width = 150

        gridContribution.Columns(26).HeaderText = "Dec_EMPLOYER"
        gridContribution.Columns(26).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(26).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(26).Width = 150

        gridContribution.Columns(27).HeaderText = "Dec_EMPLOYEE"
        gridContribution.Columns(27).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(27).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(27).Width = 150

        gridContribution.Columns(28).HeaderText = "Total"
        gridContribution.Columns(28).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(28).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(28).Width = 150


        Do While counter < dt.Rows.Count
            '     dt.Rows(counter).Item("Description")
            Dim row As Object() = New Object() {dt.Rows(counter).Item("Employer Name"), dt.Rows(counter).Item("Full Names"), dt.Rows(counter).Item("PIN"), dt.Rows(counter).Item("B/F"), dt.Rows(counter).Item("Jan_EMPLOYER"), dt.Rows(counter).Item("Jan_EMPLOYEE"), dt.Rows(counter).Item("feb_EMPLOYER"), dt.Rows(counter).Item("feb_EMPLOYEE"), dt.Rows(counter).Item("mar_EMPLOYER"), dt.Rows(counter).Item("mar_EMPLOYEE"), dt.Rows(counter).Item("apr_EMPLOYER"), dt.Rows(counter).Item("apr_EMPLOYEE"), dt.Rows(counter).Item("may_EMPLOYER"), dt.Rows(counter).Item("may_EMPLOYEE"), dt.Rows(counter).Item("jun_EMPLOYER"), dt.Rows(counter).Item("jun_EMPLOYEE"), dt.Rows(counter).Item("jul_EMPLOYER"), dt.Rows(counter).Item("jul_EMPLOYEE"), dt.Rows(counter).Item("aug_EMPLOYER"), dt.Rows(counter).Item("aug_EMPLOYEE"), dt.Rows(counter).Item("sep_EMPLOYER"), dt.Rows(counter).Item("sep_EMPLOYEE"), dt.Rows(counter).Item("oct_EMPLOYER"), dt.Rows(counter).Item("oct_EMPLOYEE"), dt.Rows(counter).Item("nov_EMPLOYER"), dt.Rows(counter).Item("nov_EMPLOYEE"), dt.Rows(counter).Item("dec_EMPLOYER"), dt.Rows(counter).Item("dec_EMPLOYEE"), dt.Rows(counter).Item("Total Contribution")}


            'SELECT [Ministry] as [Employer Name],[txtNames] as [Full Names],[txtIDNo] as PIN,isnull([balB_F],0) as [B/F],isnull([Jan_EMPLOYER],0) as Jan_EMPLOYER,isnull([Jan_EMPLOYEE],0) as Jan_EMPLOYEE,isnull([feb_EMPLOYER],0) as feb_EMPLOYER,isnull([feb_EMPLOYEE],0) as feb_EMPLOYEE,isnull([mar_EMPLOYER],0) as mar_EMPLOYER,isnull([mar_EMPLOYEE],0) as mar_EMPLOYEE,isnull([apr_EMPLOYER],0) as apr_EMPLOYER,isnull([apr_EMPLOYEE],0) as apr_EMPLOYEE,isnull([may_EMPLOYER],0) as may_EMPLOYER,isnull([may_EMPLOYEE],0) as may_EMPLOYEE,isnull([jun_EMPLOYER],0) as jun_EMPLOYER,isnull([jun_EMPLOYEE],0) as jun_EMPLOYEE,isnull([jul_EMPLOYER],0) as jul_EMPLOYER,isnull([jul_EMPLOYEE],0) as jul_EMPLOYEE,isnull([aug_EMPLOYER],0) as aug_EMPLOYER,isnull([aug_EMPLOYEE],0) as aug_EMPLOYEE,isnull([sep_EMPLOYER],0) as sep_EMPLOYER,isnull([sep_EMPLOYEE],0) as sep_EMPLOYEE,isnull([oct_EMPLOYER],0) as oct_EMPLOYER,isnull([oct_EMPLOYEE],0) as oct_EMPLOYEE,isnull([nov_EMPLOYER],0) as nov_EMPLOYER,isnull([nov_EMPLOYEE],0) as nov_EMPLOYEE,isnull([dec_EMPLOYER],0) as dec_EMPLOYER,isnull([dec_EMPLOYEE],0) as dec_EMPLOYEE,isnull([Total],0) as [Total Contribution] FROM [Enpower_midas].[dbo].[LagosReportFemi] where txtUserName = '" & UName & "' order by [txtNames]


            gridContribution.Rows.Add(row)

            If CDbl(dt.Rows(counter).Item("Total Contribution")) = 0 Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            End If


            counter = counter + 1

        Loop

        gridContribution.ClearSelection()
        lblRecordCount.Text = "" & dtData.Rows.Count & " Record(s) Fetched."
        lblRecordCount.Visible = True
        ProgressBar.Value = 100
        Timer1.Stop()



    End Sub









    Private Sub cbEmployer_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim conn As New SqlClient.SqlConnection
        'cont_string = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'cmdUser.Connection = conn
        'cmdUser.CommandText = "select txtsarsno from tblclients where pkiclientid = '" & Me.cbEmployer.SelectedValue & "'"
        ''Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select txtsarsno from tblclients where pkiclientid = '" & Me.cbEmployer.SelectedValue & "'", conn)

        'cmdUser.CommandTimeout = 1000
        'cmdUser.CommandType = CommandType.Text
        'daUser.SelectCommand = cmdUser
        'daUser.Fill(dsUser, "tblclients")
        'dtUser = dsUser.Tables("tblclients")

        'Me.lblEmployerCode.Text = dtUser.Rows(0).Item(0)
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


    Private Sub saveRecord()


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

    Private Sub Label5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub lnkLoadFile_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

        loadFile()

    End Sub


    Private Sub loadFile()

        Dim strFilePath As String = ""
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

        PINs.Clear()
        PINs = getPINs(strFilePath, fileName)
        ' MsgBox("" & PINs.Count)

    End Sub
    Private Function getPINs(ByVal path As String, ByVal myfile As String) As ArrayList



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
                        Return pinarray
                    Else
                    End If

                    strarray(x, y) = strline(y)
                Next
            Next
            x = 0
            Do While x < num_rows
                pinarray.Add(strarray(x, 0))
                x = x + 1
            Loop

         

            Return pinarray


        End If

    End Function
  
    

    Private Sub recStatus_ContributionBrakeDownStatus(ByVal recordGenerateCount As Integer) Handles recStatus.ContributionBrakeDownStatus

        Me.Text = "Records Generated: " & recordGenerateCount.ToString
        SetText(recordGenerateCount.ToString)
    End Sub

    'Sub Status(ByVal updatedCounted As Integer)

    '    SetText(updatedCounted)

    'End Sub
    Private Sub SetText(ByVal text As String)
        'Dim txt As String
        'txt = text
        'If Me.lblUpdateStatus.InvokeRequired Then
        '    Dim d As New SetTextCallback(AddressOf SetText)
        '    Me.Invoke(d, New Object() {txt})
        'Else
        '    Me.lblUpdateStatus.Text = txt
        'End If
    End Sub


    
    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub txtSearch_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearch.LostFocus

        Dim emp As String = "%" & UCase(LTrim(RTrim(Me.txtSearch.Text))) & "%"
        Me.cbEmployer.Items.Clear()

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT pkiClientid,txtClientName  FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")

            For i = 0 To dtUser.Rows.Count - 1
                Me.cbEmployer.Items.Add(dtUser.Rows(i).Item("txtClientName"))
            Next


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub





    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged

        Dim conn As New SqlClient.SqlConnection
        Dim en_cont_string = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = en_cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select top 1 pkiClientID,txtsarsno from Enpower_midas.dbo.tblclients where txtClientname = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'", conn)
        myCommand.CommandTimeout = 1000
        myCommand.CommandType = CommandType.Text
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "tblclients")
        dtUser = dsUser.Tables("tblclients")

        Me.lblClientID.Text = dtUser.Rows(0).Item(0)
        Me.lblEmployerCode.Text = dtUser.Rows(0).Item(1)


    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        saveRecord()
    End Sub
End Class



