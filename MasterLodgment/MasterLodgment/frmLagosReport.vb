Imports System.IO
Imports Microsoft.Office.Interop
Public Class frmLagosReport
    Dim path_Active As String = "c:\LAGOS_SCHEDULE_ACTIVE\"
    Dim path_LGA As String = "c:\LAGOS SCHEDULE LGA\"
    Dim path_SUBEB As String = "c:\LAGOS SCHEDULE SUBEB\"
    Private Sub frmLagosReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Label3.Visible = False
        Me.cboCategory.Visible = False
        Me.btnGo.Visible = False
        Me.cboCategory.Items.Add("LAGOS SCHEDULE ACTIVE")
        Me.cboCategory.Items.Add("LAGOS SCHEDULE LGA")
        Me.cboCategory.Items.Add("LAGOS SCHEDULE SUBEB")
       
    End Sub
    Private Sub Process()
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim Dadpt As New SqlClient.SqlDataAdapter
        Dim dset As New DataSet
        Dim dtbl As New DataTable
        Dim txtClientID As String
        myCon.ConnectionString = "data Source=p-ENPOWER;Initial Catalog=Enpower;User ID=sa;Pwd=sa;Connect Timeout=90"
        myCon.Open()


        '''    myComm.CommandText = "select a.txtIDno from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID where isnull(a.txtIDno,'') <> '' and txtsarsno = '" & txtEmpCode.Text & "'"


        '''''per pin ''''
        ' myComm.CommandText = "select a.txtIDno from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID where isnull(a.txtIDno,'') <> '' and a.txtIDno in ('PEN100502884118')"
     
        ' myComm.CommandText = "select f1 from ogunpin where len(f1) = 15"



        myComm.CommandText = "select distinct a.txtIDno, c.pkiClientID from tblPeople a inner join tblMemberFundInformation b on a.pkiPersonID = b.fkiPersonID inner join tblClients c on b.fkiClientID = c.pkiClientID inner join tblaccounts d on c.pkiClientid = d.fkiClientid where isnull(a.txtIDno,'') <> '' and txtsarsno = 'PR0000659307'"










        ''sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_ACTIVE where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"



        ' myComm.CommandText = "select txtidno from lagosdata where isnull(txtidno,'')!= '' and category = 'subeb' and selfunded = 0"


        'myComm.CommandText = "select txtidno from lagosdata where isnull(txtidno,'')!= '' and selfunded = 1"






        '        Select a.txtIDNo from LagosData a, fundnunfundtable b where a.txtIDNo = b.idno        and FundStatus ='Funded'

        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        Dadpt.SelectCommand = myComm
        Dadpt.Fill(dset, ",tblMemberFundInformation,tblClients")
        dtbl = dset.Tables(",tblMemberFundInformation,tblClients")

        '  Dadpt.Fill(dset, ",LagosData,fundnunfundtable")
        '   dtbl = dset.Tables(",LagosData,fundnunfundtable")

        '   Dadpt.Fill(dset, ",lagosdata")
        '  dtbl = dset.Tables(",lagosdata")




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
            txtClientID = drow(0).Item(1)
            Dim sNWind As String, conn As New ADODB.Connection(), rs As ADODB.Recordset
            conn.Open("DSN=ENPOWER;UID=sa;PWD=sa;Connect Timeout=360")
            sNWind = "select a.pkiMemberID from tblMemberFundInformation a 	inner join tblPeople b on a.fkiPersonID = b.pkiPersonID	where  b.txtIDno = '" & v & "'"


            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            y = rs.Fields.Item("pkiMemberID").Value.ToString

            '''''new addition codes
            '          sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and month(dteAccountingDate) >= '09' and month(dteAccountingDate) <= '12'"


            '  sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' "

            'rs = New ADODB.Recordset
            'rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            'If rs.RecordCount > 0 Then
            '''''''''''''''''''''''''''''''
            'getting net remittance

            Dim NetRE As String, int_todate As Double
            int_todate = 0
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and fkiClientID = '" & txtClientID & "' and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"

            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            NetRE = rs.Fields.Item(0).Value.ToString
            'NetRE = rs.Fields.Item(0).Value

            ' getting net units
            Dim NetUnit As String
            sNWind = "select sum(isnull(numProductUnits,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (1010) and fkiDescriptionID in (8,40) and fkiClientID = '" & txtClientID & "' and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            NetUnit = rs.Fields.Item(0).Value.ToString



            ' getting total gross remitted
            Dim grossEE As String
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and fkiClientID = '" & txtClientID & "' and year(dteAccountingDate) <= '" & CDate(txtdate.Text).Year & "'"
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            grossEE = rs.Fields.Item(0).Value.ToString


            ' getting total gross remitted brought forward from previous year specified 
            Dim grossBF As String, yr As Integer, bf As String
            yr = Year(txtdate.Text) - 1
            sNWind = "select sum(isnull(numAmount,0)) from tblAccounts where fkiMemberID = '" & y & "' and fkiLedgerID in (4000, 4020) and fkiDescriptionID in (1, 32) and fkiClientID = '" & txtClientID & "' and year(dteAccountingDate) <= '" & yr & "'"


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
                sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and fkiClientID = '" & txtClientID & "' and month(dteAccountingDate) = '" & i & "' AND year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and intERPortion= 1"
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
                sNWind = "select  sum(isnull(numAmount,0)) from tblAccounts where fkiLedgerID in (4000,4020) AND fkiDescriptionID in (1,32) and fkiMemberID = '" & y & "' and fkiClientID = '" & txtClientID & "' and month(dteAccountingDate) = '" & i & "' AND year(dteAccountingDate) = '" & CDate(txtdate.Text).Year & "' and intERPortion = 0"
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
                int_todate = (txtCurrentPrice.Text * (Convert.ToDouble(NetUnit))) - NetRE

            End If

            Dim myComu As New SqlClient.SqlCommand

            '''like 'stla%') and  txtIDNo = '" & v & "' "

            ''''''''''''''''''''''''''
            ''''''correct script''''''
            ''''''''''''''''''''''''''
            '  myComu.CommandText = "INSERT INTO LagosReportFemi (Ministry ,txtMemberNo ,txtNames ,txtIDNo,[balB_F],Jan_EMPLOYER,Jan_EMPLOYEE,feb_EMPLOYER,feb_EMPLOYEE,mar_EMPLOYER,mar_EMPLOYEE,apr_EMPLOYER,apr_EMPLOYEE,may_EMPLOYER,may_EMPLOYEE,jun_EMPLOYER,jun_EMPLOYEE,jul_EMPLOYER,jul_EMPLOYEE,aug_EMPLOYER,aug_EMPLOYEE,sep_EMPLOYER,sep_EMPLOYEE,oct_EMPLOYER,oct_EMPLOYEE,nov_EMPLOYER,nov_EMPLOYEE,dec_EMPLOYER,dec_EMPLOYEE,Year,Total,Int_todate) select (select altClientName2 from tblClients where pkiClientID = b.fkiClientID), '" & oracle_number & "',(select distinct ISNULL(a.txtSurname,'')+' '+ ISNULL(a.txtFirstname,'')+' '+ ISNULL(a.txtOtherNames,'')),a.txtIDNo,'" & grossBF & "','" & monthER(1) & "','" & monthEE(1) & "','" & monthER(2) & "','" & monthEE(2) & "','" & monthER(3) & "','" & monthEE(3) & "','" & monthER(4) & "','" & monthEE(4) & "','" & monthER(5) & "','" & monthEE(5) & "','" & monthER(6) & "','" & monthEE(6) & "','" & monthER(7) & "','" & monthEE(7) & "','" & monthER(8) & "','" & monthEE(8) & "','" & monthER(9) & "','" & monthEE(9) & "','" & monthER(10) & "','" & monthEE(10) & "','" & monthER(11) & "','" & monthEE(11) & "','" & monthER(12) & "','" & monthEE(12) & "','" & Year(txtdate.Text) & "'," & totall & "," & int_todate & " from tblPeople a,tblMemberFundInformation b where(a.pkiPersonID = b.fkiPersonID) and  txtIDNo = '" & v & "' "



            ' myComu.CommandText = "INSERT INTO LagosReportFemi (Ministry ,txtMemberNo ,txtNames ,txtIDNo,[balB_F],Jan_EMPLOYER,Jan_EMPLOYEE,feb_EMPLOYER,feb_EMPLOYEE,mar_EMPLOYER,mar_EMPLOYEE,apr_EMPLOYER,apr_EMPLOYEE,may_EMPLOYER,may_EMPLOYEE,jun_EMPLOYER,jun_EMPLOYEE,jul_EMPLOYER,jul_EMPLOYEE,aug_EMPLOYER,aug_EMPLOYEE,sep_EMPLOYER,sep_EMPLOYEE,oct_EMPLOYER,oct_EMPLOYEE,nov_EMPLOYER,nov_EMPLOYEE,dec_EMPLOYER,dec_EMPLOYEE,Year,Total,Int_todate) select (select altClientName2 from tblClients where pkiClientID = b.fkiClientID), '" & oracle_number & "',(select distinct ISNULL(a.txtSurname,'')+' '+ ISNULL(a.txtFirstname,'')+' '+ ISNULL(a.txtOtherNames,'')),a.txtIDNo,'" & grossBF & "','" & monthER(1) & "','" & monthEE(1) & "','" & monthER(2) & "','" & monthEE(2) & "','" & monthER(3) & "','" & monthEE(3) & "','" & monthER(4) & "','" & monthEE(4) & "','" & monthER(5) & "','" & monthEE(5) & "','" & monthER(6) & "','" & monthEE(6) & "','" & monthER(7) & "','" & monthEE(7) & "','" & monthER(8) & "','" & monthEE(8) & "','" & monthER(9) & "','" & monthEE(9) & "','" & monthER(10) & "','" & monthEE(10) & "','" & monthER(11) & "','" & monthEE(11) & "','" & monthER(12) & "','" & monthEE(12) & "','" & Year(txtdate.Text) & "'," & totall & "," & int_todate & " from tblPeople a,tblMemberFundInformation b where(a.pkiPersonID = b.fkiPersonID) and fkiClientID in (select distinct pkiClientID from tblClients where txtsarsno = '" & txtEmpCode.Text & "') and  txtIDNo = '" & v & "' "


            '''''per pin '''''
            myComu.CommandText = "INSERT INTO LagosReportFemi (Ministry ,txtMemberNo ,txtNames ,txtIDNo,[balB_F],Jan_EMPLOYER,Jan_EMPLOYEE,feb_EMPLOYER,feb_EMPLOYEE,mar_EMPLOYER,mar_EMPLOYEE,apr_EMPLOYER,apr_EMPLOYEE,may_EMPLOYER,may_EMPLOYEE,jun_EMPLOYER,jun_EMPLOYEE,jul_EMPLOYER,jul_EMPLOYEE,aug_EMPLOYER,aug_EMPLOYEE,sep_EMPLOYER,sep_EMPLOYEE,oct_EMPLOYER,oct_EMPLOYEE,nov_EMPLOYER,nov_EMPLOYEE,dec_EMPLOYER,dec_EMPLOYEE,Year,Total,Int_todate) select (select altClientName2 from tblClients where pkiClientID = b.fkiClientID), '" & oracle_number & "',(select distinct ISNULL(a.txtSurname,'')+' '+ ISNULL(a.txtFirstname,'')+' '+ ISNULL(a.txtOtherNames,'')),a.txtIDNo,'" & grossBF & "','" & monthER(1) & "','" & monthEE(1) & "','" & monthER(2) & "','" & monthEE(2) & "','" & monthER(3) & "','" & monthEE(3) & "','" & monthER(4) & "','" & monthEE(4) & "','" & monthER(5) & "','" & monthEE(5) & "','" & monthER(6) & "','" & monthEE(6) & "','" & monthER(7) & "','" & monthEE(7) & "','" & monthER(8) & "','" & monthEE(8) & "','" & monthER(9) & "','" & monthEE(9) & "','" & monthER(10) & "','" & monthEE(10) & "','" & monthER(11) & "','" & monthEE(11) & "','" & monthER(12) & "','" & monthEE(12) & "','" & Year(txtdate.Text) & "'," & totall & "," & int_todate & " from tblPeople a,tblMemberFundInformation b, tblclients c where(a.pkiPersonID = b.fkiPersonID)   and b.fkiclientid = c.pkiclientid and c.fkiclientparentid = 2 and  txtIDNo = '" & v & "'"

            'and blnmember = 0 and blnpensioner = 1














            myComu.CommandType = CommandType.Text
            myComu.Connection = myCon
            myComu.ExecuteNonQuery()

            ''''''''''''''''''''''''''''''''''''''''''''
            ' End If
            '''''''new addition codes ends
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


        MsgBox("Completed...")

        '  LAGOS_SCHEDULE_ACTIVE()

    End Sub
    Private Sub LAGOS_SCHEDULE_ACTIVE()
        If Directory.Exists(path_Active) Then
            Directory.Delete(path_Active, True)
            Directory.CreateDirectory(path_Active)
        Else
            Directory.CreateDirectory(path_Active)
        End If
        Dim sNWind As String, i As Integer
        Dim conn As New ADODB.Connection()
        conn.Open("DSN=ENPOWER;UID=sa;PWD=sa")
        '        sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_ACTIVE where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
        sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_ACTIVE where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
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
        oBook.SaveAs(path_Active & "LAGOS_SCHEDULE_ACTIVE.xls")
        oSheet = Nothing
        oBook = Nothing
        rs.Close()
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        'Close the connection.
        conn.Close()
        LAGOS_SCHEDULE_LGA()
        'MsgBox("Data Export Successful...")
    End Sub
    Private Sub LAGOS_SCHEDULE_LGA()

        If Directory.Exists(path_LGA) Then
            Directory.Delete(path_LGA, True)
            Directory.CreateDirectory(path_LGA)
        Else
            Directory.CreateDirectory(path_LGA)
        End If
        Dim sNWind As String, i As Integer
        Dim conn As New ADODB.Connection()
        conn.Open("DSN=ENPOWER;UID=sa;PWD=sa")
        '        sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_LGA where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
        sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_LGA where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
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
        oBook.SaveAs(path_LGA & "LAGOS_SCHEDULE_LGA.xls")
        oSheet = Nothing
        oBook = Nothing
        rs.Close()
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        'Close the connection.
        conn.Close()

        'MsgBox("Data Export Successful...")
        LAGOS_SCHEDULE_SUBEB()
    End Sub
    Private Sub LAGOS_SCHEDULE_SUBEB()

        If Directory.Exists(path_SUBEB) Then
            Directory.Delete(path_SUBEB, True)
            Directory.CreateDirectory(path_SUBEB)
        Else
            Directory.CreateDirectory(path_SUBEB)
        End If
        Dim sNWind As String, i As Integer
        Dim conn As New ADODB.Connection()
        conn.Open("DSN=ENPOWER;UID=sa;PWD=sa")
        'sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_SUBEB where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
        sNWind = "select * from LagosReportFemi where(isnull(Total, 0) <> 0) and txtIDNo in ( select distinct pfa_pin from LAGOS_SCHEDULE_SUBEB where isnull(pfa_pin,'')<> '') order by txtNames, txtIDNo"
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
        oBook.SaveAs(path_SUBEB & "LAGOS_SCHEDULE_SUBEB.xls")
        oSheet = Nothing
        oBook = Nothing
        rs.Close()
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        'Close the connection.
        conn.Close()

        MsgBox("Data Export Successful...")
    End Sub
    Private Sub Export_Data()
        If Me.cboCategory.Text = "LAGOS SCHEDULE ACTIVE" Then
            LAGOS_SCHEDULE_ACTIVE()
        End If
        If Me.cboCategory.Text = "LAGOS SCHEDULE LGA" Then
            LAGOS_SCHEDULE_LGA()
        End If
        If Me.cboCategory.Text = "LAGOS SCHEDULE SUBEB" Then
            LAGOS_SCHEDULE_SUBEB()
        End If
    End Sub
    Private Sub btnProcess_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'MsgBox("Want to start now...")
    End Sub
    Private Sub delete()
        Dim myComu As New SqlClient.SqlCommand
        Dim myCon As New SqlClient.SqlConnection
        myCon.ConnectionString = "data Source=p-ENPOWER;Initial Catalog=Enpower;User ID=sa;Pwd=sa;Connect Timeout=90"
        myCon.Open()
        myComu.CommandText = "delete from LagosReportFemi"
        myComu.CommandType = CommandType.Text
        myComu.Connection = myCon
        myComu.ExecuteNonQuery()
        myCon.Close()
        Process()
    End Sub
    Private Sub btnClose_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        MsgBox("" & CDate(txtdate.Text).Year)
        Me.cboCategory.Text = ""
        Me.txtCurrentPrice.Text = ""
        Me.btnGo.Visible = False
        Me.cboCategory.Visible = False
        Me.Label3.Visible = False
    End Sub
    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        If Me.txtCurrentPrice.Text = "" Or Me.txtEmpCode.Text = "" Then
            MsgBox("Please Enter Required Information...")
            Exit Sub
        End If
        delete()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnGo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Export_Data()
    End Sub

    Private Sub txtdate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtdate.ValueChanged

    End Sub
End Class



