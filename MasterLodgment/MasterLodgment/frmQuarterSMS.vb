Imports System.IO
Imports System.Text
Public Class frmQuarterSMS
Dim strFilePath As String
Dim OFD As New System.Windows.Forms.OpenFileDialog
Dim startDate As Date
Dim lstQrts As New List(Of Default_.quartelyMonths), Qrt As New Default_.quartelyMonths
Dim myData As New DataTable
Dim isView As Boolean, isBackEnd As Boolean = False
'Dim trdGenerateSMS As New System.Threading.Thread(AddressOf getPINBack)

Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

'Dim d As New Default_.quartelyMonths, lstQrts As New List(Of Default_.quartelyMonths), i As Integer = 0, sdate As Date, edate As Date
'lstQrts = d.populateQtrs

           myData = New DataTable
           If Me.chkContribution.Checked = False And Qrt.qrtType = "" And Me.chkBackEnd.Checked = False Then
                   MsgBox("Please Select A Quarter", MsgBoxStyle.Information)
                   Exit Sub
           ElseIf Me.txtfilename.Text = "" And Me.chkBackEnd.Checked = False Then
                  MsgBox("Enter Pin Or Pick File Containing PIN(s)", MsgBoxStyle.Information)
                   Exit Sub
           End If

        isView = True
        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

End Sub

Private Function LoadStatementPIN(ByVal fundID As String) As DataTable

          Dim i As Integer, sdate As Date, edate As Date, msg As String = ""
 strFilePath = ""
          lstQrts = Qrt.populateQtrs
          If Qrt.qrtType = "" Then
                   MsgBox("Please Select A Quarter", MsgBoxStyle.Information)
                   Return Nothing
                    Exit Function
          Else

                    Do While i < lstQrts.Count
                    If lstQrts(i).qrtName = Qrt.qrtType Then

                    sdate = DateTime.Parse(Qrt.dYear & "-" & lstQrts(i).qrtStart)
                    edate = DateTime.Parse(Qrt.dYear & "-" & lstQrts(i).qrtEnd)

                    Select Case Qrt.qrtType

                              Case Is = "First"
                              msg = "RSA Q1-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Second"
                              msg = "RSA Q2-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Third"
                              msg = "RSA Q3-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Fourth"
                              msg = "RSA Q4-" & Qrt.dYear & " Mini-Stmt."

                  '  End

                    End Select

                              Else

                    End If
                    i = i + 1
                    Loop
'Exit Sub
          End If


          Dim j As Integer, ssql As String
'Dim cont_string_sms As String = "data Source=p-enpower;Initial Catalog=Enpower_Midas;User ID=ibs;Pwd=vaug"
Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpowerv4;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            conn.ConnectionString = cont_string_sms
            conn.Open()

          If fundID = "RSA" Then

                    ssql = "delete from surepay..tbltempsmslog;insert into surepay..tbltempsmslog(txtpin,txtTelephone,txtPreMessage,dteStartDate,dteEndDate) select distinct rsapin, mobile,'" & msg & "','" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "','" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' from employee e join contributions c on e.employeeid = c.employeeid where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and isarchived = 0 and isnull(rsapin, '') like 'PEN____________' and isnull(mobile, '') like '0__________' and e.fundid in (1,9,10) and rsapin not in ('PEN100000687686','PEN100035199729','PEN100036495363','PEN100048222313','PEN200068746555','PEN200200153311','PEN100449479719','PEN100642023713','PEN200648950921','PEN200118117993','PEN100053437514','PEN200192285439','PEN100192248525','PEN100296074611','PEN100241367936','PEN100007405402','PEN100026892803','PEN100038587831','PEN100650212211','PEN100336801132','PEN200488102615','PEN100650578412','PEN100560808516','PEN100822210506','PEN100631314010','PEN100019620722','PEN100019736636','PEN100472328516','PEN100529187414','PEN100738581615','PEN100668653215','PEN100057770615','PEN100604667919','PEN100636603620','PEN100144101462','PEN100119396994','PEN100585883221','PEN100606037011','PEN200031583202','PEN100015936011','PEN100018349328','PEN100127457929','PEN100126277314','PEN200101205794','PEN100056087511','PEN100137692494','PEN100168773719','PEN100077137514','PEN100094105015','PEN100118159918','PEN100118344614','PEN100134356213','PEN100421020501','PEN100438487316') and not exists (select txtidno from [p-enpower].[Enpower_Midas].[dbo].[tblUnSubscribeInfo_Sources] where txtidno = rsapin and smsContributionNotify = 1) group by rsapin, mobile having(sum(grossamount) > 0.0);select * from surepay..tbltempsmslog"





'e.rsapin in ('PEN100785713824','PEN100787441817','PEN200862821317','PEN100849415313','PEN100887160115')

          ElseIf fundID = "RF" Then

                  '  ssql = "delete from surepay..tbltempsmslog; insert into surepay..tbltempsmslog(txtpin,txtTelephone,txtPreMessage,dteStartDate,dteEndDate) select distinct rsapin, mobile, '" & msg & "','" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "','" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' from employee e join payments c on e.employeeid = c.employeeid where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and isarchived = 0 and isnull(rsapin, '') like 'PEN____________' and isnull(mobile, '') like '0__________' and PaymentTypeID = 3 group by rsapin, mobile having sum(gross) > 0.00;select * from surepay..tbltempsmslog"

ssql = "select a.employeeid into #aa from (select employeeid from payments c where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and PaymentTypeID = 3 and isArchived=0) a Join (select employeeid from payments c where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and PaymentTypeID = 6 and isArchived=0 ) b on a.employeeid = b.employeeid; delete from surepay..tbltempsmslog; insert into surepay..tbltempsmslog(txtpin,txtTelephone,txtPreMessage,dteStartDate,dteEndDate)select  distinct rsapin, mobile,'" & msg & "','" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "','" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'  from employee e join payments c on e.employeeid = c.employeeid where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and isarchived = 0 and isnull(rsapin, '') like 'PEN____________' and isnull(mobile, '') like '0__________' and PaymentTypeID = 3 and rsapin not in ('PEN100000687686','PEN100035199729','PEN100036495363','PEN100048222313','PEN200068746555','PEN200200153311','PEN100449479719','PEN100642023713','PEN200648950921','PEN200118117993','PEN100053437514','PEN200192285439','PEN100192248525','PEN100296074611','PEN100241367936','PEN100007405402','PEN100026892803','PEN100038587831','PEN100650212211','PEN100336801132','PEN200488102615','PEN100650578412','PEN100560808516','PEN100822210506','PEN100631314010','PEN100019620722','PEN100019736636','PEN100472328516','PEN100529187414','PEN100738581615','PEN100668653215','PEN100057770615','PEN100604667919','PEN100636603620','PEN100144101462','PEN100119396994','PEN100585883221','PEN100606037011','PEN200031583202','PEN100015936011','PEN100018349328','PEN100127457929','PEN100126277314','PEN200101205794','PEN100056087511','PEN100137692494','PEN100168773719','PEN100077137514','PEN100094105015','PEN100118159918','PEN100118344614','PEN100134356213','PEN100421020501','PEN100438487316') and isnull((select total from [dbo].[udfGetBalanceBySource](e.EmployeeID ,e.FundID  , '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) > 1000 and not exists (select * from #aa d where c.employeeid = d.employeeid) and not exists (select txtidno from [p-enpower].[Enpower_Midas].[dbo].[tblUnSubscribeInfo_Sources] where txtidno = rsapin and smsContributionNotify = 1) group by rsapin, mobile having sum(gross) > 0.00;select * from surepay..tbltempsmslog"

'and isnull((select total from [dbo].[udfGetBalanceBySource](e.EmployeeID ,1  , '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) < 1000

'[dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'2019-03-31')),0)
          End If


           'ssql = "delete from surepay..tbltempsmslog;insert into surepay..tbltempsmslog(txtpin,txtTelephone,txtPreMessage,dteStartDate,dteEndDate) select distinct rsapin, mobile,'" & msg & "','" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "','" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' from employee e join contributions c on e.employeeid = c.employeeid where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and isarchived = 0 and isnull(rsapin, '') like 'PEN____________' and isnull(mobile, '') like '0__________' group by rsapin, mobile having(sum(grossamount) > 0.0); insert into surepay..tbltempsmslog(txtpin,txtTelephone,txtPreMessage,dteStartDate,dteEndDate) select distinct rsapin, mobile, '" & msg & "','" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "','" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' from employee e join payments c on e.employeeid = c.employeeid where c.datecreated between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isreversed = 0 and isconfirmed = 1 and isarchived = 0 and isnull(rsapin, '') like 'PEN____________' and isnull(mobile, '') like '0__________' and PaymentTypeID = 3 group by rsapin, mobile having sum(gross) > 0.00;select * from surepay..tbltempsmslog"
                                                                                                                                                                command = New SqlClient.SqlCommand
                                                                                                                                                                command.Connection = conn
                                                                                                                                                                command.CommandTimeout = 3000
                                                                                                                                                                command.CommandText = ssql
                                                                                                                                                                command.CommandType = CommandType.Text
                                                                                                                                                               ' command.ExecuteNonQuery()



                daUser.SelectCommand = command
                daUser.Fill(dsUser, "quarterlySMS")
                dtUser = dsUser.Tables("quarterlySMS")
                Return dtUser

'MsgBox("" & dtUser.Rows.Count)


End Function


Private Sub btnbrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbrowse.Click



        strFilePath = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String = "", i As Integer
        i = 0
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

'Me.cbQrtType.Enabled = True

        'startDate = DateTime.Now
        'BackgroundWorker1.RunWorkerAsync()
        'Timer1.Start()
        'getFiles(Me.cbQrtType.Text)

End Sub

Private Function getPINSMSBackEnd() As DataTable

          Dim i As Integer, sdate As Date, edate As Date, msg As String = "", csPIN As String

Dim cont_string_sms As String = "data Source=enpowertest;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable
           ' Dim smsMsg As String = msg
            conn.ConnectionString = cont_string_sms
            conn.Open()

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String
            Dim pinarray As New ArrayList


                Dim ds As New dsQuarterlySMS


                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand


                command.CommandText = "select txtPIN, txtTelephone Mobile,getdate() as dteQtr ,txtMessage from surepay..tbltempsmslog where isnull(txtMessage,'') <> ''"

                daUser.SelectCommand = command
                daUser.Fill(dsUser, "contributionSMS")
                dtUser = dsUser.Tables("contributionSMS")
                conn.Close()
                'newSNRow("txtPIN") = dtUser.Rows(j).Item("rsapin")
                'newSNRow("Mobile") = dtUser.Rows(j).Item("Mobile")
                'newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")
                'newSNRow("txtMessage") = msg

Return dtUser
'Return getPINsContribution(csPIN, sdate, edate).Tables(0)

End Function


Private Function getPINSMSContribution() As DataTable

          Dim i As Integer, sdate As Date, edate As Date, msg As String = "", csPIN As String

          lstQrts = Qrt.populateQtrs
          If Qrt.qrtType = "" And Me.chkContribution.Checked = False Then
                   MsgBox("Please Select A Quarter", MsgBoxStyle.Information)
                   Return Nothing
                    Exit Function
          Else

                    csPIN = Qrt.PIN
                    sdate = Qrt.ContributionMonth
                    edate = Qrt.ContributionMonthEnd

                    'Do While i < lstQrts.Count
                    'If lstQrts(i).qrtName = Qrt.qrtType Then

                    'sdate = DateTime.Parse(Now.Date.Year & "-" & lstQrts(i).qrtStart)
                    'edate = DateTime.Parse(Now.Date.Year & "-" & lstQrts(i).qrtEnd)

                    'Select Case Qrt.qrtType

                    '          Case Is = "First"
                    '          msg = "RSA Q1-" & Now.Date.Year & " Mini-Stmt."
                    '          Case Is = "Second"
                    '          msg = "RSA Q2-" & Now.Date.Year & " Mini-Stmt."
                    '          Case Is = "Third"
                    '          msg = "RSA Q3-" & Now.Date.Year & " Mini-Stmt."
                    '          Case Is = "Fourth"
                    '          msg = "RSA Q4-" & Now.Date.Year & " Mini-Stmt."

                    'End

                    'End Select


                    '          Else

                    'End If
                    'i = i + 1
                    'Loop

          End If


Return getPINsContribution(csPIN, sdate, edate).Tables(0)

End Function




Private Function getPINSMS() As DataTable

          Dim i As Integer, sdate As Date, edate As Date, msg As String = "", csPIN As String

          lstQrts = Qrt.populateQtrs
          If Qrt.qrtType = "" Then
                   MsgBox("Please Select A Quarter", MsgBoxStyle.Information)
                   Return Nothing
                    Exit Function
          Else
                    csPIN = Qrt.PIN
                    Do While i < lstQrts.Count
                    If lstQrts(i).qrtName = Qrt.qrtType Then

                    sdate = DateTime.Parse(Qrt.dYear & "-" & lstQrts(i).qrtStart)
                    edate = DateTime.Parse(Qrt.dYear & "-" & lstQrts(i).qrtEnd)

                    Select Case Qrt.qrtType

                              Case Is = "First"
                              msg = "RSA Q1-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Second"
                              msg = "RSA Q2-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Third"
                              msg = "RSA Q3-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Fourth"
                              msg = "RSA Q4-" & Qrt.dYear & " Mini-Stmt."

                   ' End

                    End Select


                              Else

                    End If
                    i = i + 1
                    Loop

          End If
  msg = msg.Split("-")(0).ToString().Split(" ")(1)

Return getPINs(csPIN, msg, sdate, edate, msg, 0).Tables(0)

End Function


Private Function getFilesContributions() As DataTable

          Dim i As Integer, sdate As Date, edate As Date, msg As String = ""
          strFilePath = ""
          lstQrts = Qrt.populateQtrs

'          sdate = CDate(Year(Qrt.ContributionMonth) & "-" & Month(Qrt.ContributionMonth) & "-" & "01")

sdate = CDate(Qrt.ContributionMonth)
edate = CDate(Qrt.ContributionMonthEnd)


          If IsNothing(Qrt.ContributionMonth) = True Then
                   MsgBox("Please Select A Contribution Month", MsgBoxStyle.Information)
                   Return Nothing
                    Exit Function
          Else

          End If



        'strFilePath = ""
        'Dim Counter As Integer
        'Dim lstfileName As New ArrayList
        Dim fname As String
        i = 0
        'lstfileName.Clear()
        'OFD.CheckFileExists = True
        'OFD.Title = "Select file(s) to attach"
        'OFD.Multiselect = True
        'OFD.ShowDialog()

        'For Counter = 0 To UBound(OFD.FileNames)
        '    lstfileName.Add(OFD.FileNames(Counter))
        'Next

        'If lstfileName.Count = 0 Then
        '    Exit Function
        'Else
        'End If



       ' txtfilename.Text = lstfileName.Item(0)


        fname = Qrt.FileLocation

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


'loadGridView(getPINs(strFilePath, fileName, sdate, edate, msg).Tables(0))

Return getPINsContribution(strFilePath, fileName, sdate, edate).Tables(0)


End Function


Private Function getFiles() As DataTable

          Dim i As Integer, sdate As Date, edate As Date, msg As String = ""
 strFilePath = ""
          lstQrts = Qrt.populateQtrs
          If Qrt.qrtType = "" Then
                   MsgBox("Please Select A Quarter", MsgBoxStyle.Information)
                   Return Nothing
                    Exit Function
          Else

                    Do While i < lstQrts.Count
                    If lstQrts(i).qrtName = Qrt.qrtType Then

                   ' sdate = DateTime.Parse(Now.Date.Year & "-" & lstQrts(i).qrtStart)
                   'edate = DateTime.Parse(Now.Date.Year & "-" & lstQrts(i).qrtEnd)

                    sdate = DateTime.Parse(Qrt.dYear & "-" & lstQrts(i).qrtStart)
                    edate = DateTime.Parse(Qrt.dYear & "-" & lstQrts(i).qrtEnd)

                    Select Case Qrt.qrtType

                              Case Is = "First"
                              msg = "RSA Q1-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Second"
                              msg = "RSA Q2-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Third"
                              msg = "RSA Q3-" & Qrt.dYear & " Mini-Stmt."
                              Case Is = "Fourth"
                              msg = "RSA Q4-" & Qrt.dYear & " Mini-Stmt."

                    End

                    End Select


                              Else

                    End If
                    i = i + 1
                    Loop
'Exit Sub
          End If



        'strFilePath = ""
        'Dim Counter As Integer
        'Dim lstfileName As New ArrayList
        Dim fname As String
        i = 0
        'lstfileName.Clear()
        'OFD.CheckFileExists = True
        'OFD.Title = "Select file(s) to attach"
        'OFD.Multiselect = True
        'OFD.ShowDialog()

        'For Counter = 0 To UBound(OFD.FileNames)
        '    lstfileName.Add(OFD.FileNames(Counter))
        'Next

        'If lstfileName.Count = 0 Then
        '    Exit Function
        'Else
        'End If



       ' txtfilename.Text = lstfileName.Item(0)


        fname = Qrt.FileLocation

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


'loadGridView(getPINs(strFilePath, fileName, sdate, edate, msg).Tables(0))

Return getPINs(strFilePath, fileName, sdate, edate, msg).Tables(0)


End Function


  Private Sub loadGridView(ByVal dt As DataTable)

        Dim counter As Integer = 0


        Me.gridSMS.Columns.Clear()
        gridSMS.Rows.Clear()
        'gridContribution.ColumnCount = 32
        gridSMS.ColumnCount = 4
        gridSMS.AllowUserToAddRows = False
        gridSMS.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridSMS.Columns(0).HeaderText = "PIN"
        gridSMS.Columns(0).Width = 150

        gridSMS.Columns(1).HeaderText = "Telephone"
        gridSMS.Columns(1).Width = 150
'mobile
        gridSMS.Columns(2).HeaderText = "Message"
        gridSMS.Columns(2).Width = 1200

        gridSMS.Columns(3).HeaderText = "Period For"
        gridSMS.Columns(3).Width = 100


        Do While counter < dt.Rows.Count

'MsgBox("" & dt.Rows(counter).Item("txtPIN").ToString)

            '     dt.Rows(counter).Item("Description")
            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtPIN"), dt.Rows(counter).Item("Mobile"), dt.Rows(counter).Item("txtMessage"), dt.Rows(counter).Item("dteQtr")}
            ', dt.Rows(counter).Item("txtsourceid")

            Me.gridSMS.Rows.Add(row)



            counter = counter + 1

        Loop


        Me.gridSMS.ClearSelection()

If dt.Columns.Count = 6 And dt.Rows.Count > 0 Then
'lblRecordCount.Text = dt.Rows.Count & " quarterly SMS" & " generated of : " & dt.Rows(0).Item(4)

'If trdGenerateSMS.IsAlive = True Then
          lblRecordCount.Text = dt.Rows(0).Item("generatedSMS").ToString & ": of :" & dt.Rows(0).Item(4) & " quarterly SMS generated."
'          Else
'         lblRecordCount.Text = dt.Rows(0).Item("generatedSMS").ToString & ": of :" & dt.Rows(0).Item(4) & " quarterly SMS generated Completely."
'End If


          Else
        lblRecordCount.Text = dt.Rows.Count & " quarterly SMS" & " generated"
End If


        lblRecordCount.Visible = True


    End Sub


Private Function getPINs(ByVal pin As String, ByVal msg As String, ByVal sdate As Date, ByVal edate As Date, ByVal QtyName As String, ByVal _i As Integer) As DataSet
        Try
            Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpowerv4;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable
            Dim smsMsg As String = msg
            Dim ds As New dsQuarterlySMS
            conn.ConnectionString = cont_string_sms
            conn.Open()

                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand


'                command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and paymenttypeid <> 7),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID not in (8,9) and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) end as [Contribution],case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"



           '     command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and paymenttypeid <> 7),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID not in (8,9) and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0 and IsInvested = 1 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) end as [Contribution],case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>'' union select 10,mobile,rsapin,isnull((select Total from [dbo].[udfGetBalanceBySource](a.EmployeeID ,10,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) [BroughtForward],isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID in (1) and IsReversed = 0  and IsConfirmed = 1 and IsInvested = 1 and isArchived = 0 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and fundid = 10),0), isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,10 ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) as  [ClosingBalance]  from Employee a  where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "'"


command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and paymenttypeid <> 7),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID not in (8,9) and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0 and IsInvested = 1),0) end as [Contribution],case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance],case when a.FundID = 2 then isnull((select sum(NetAmount)  from Contributions where  EmployeeID= a.EmployeeID and ContributionTypeID = 9 and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0)  else 0 end as [Movement] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>'' union select 10,mobile,rsapin,isnull((select Total from [dbo].[udfGetBalanceBySource](a.EmployeeID ,10,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) [BroughtForward],isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1 and IsInvested = 1 and isArchived = 0 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and fundid = 10),0), isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,10 ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) as  [ClosingBalance],0 [Movement]  from Employee a  where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "'"



                daUser.SelectCommand = command
                daUser.Fill(dsUser, "quarterlySMS")
                dtUser = dsUser.Tables("quarterlySMS")

                If dtUser.Rows.Count > 0 Then


                Dim newSNRow As DataRow, contPeriodStart As String = 0, contPeriodEnd As String = 0

                newSNRow = ds.Tables(0).NewRow
                newSNRow("txtPIN") = dtUser.Rows(0).Item("rsapin")
                newSNRow("Mobile") = dtUser.Rows(0).Item("Mobile")
                newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")



              Select Case CDate(DateTime.Parse(sdate).ToString("yyyy-MM-dd")).Month

                                                                                                                                                         Case Is = 1
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jan"
                                                                                                                                                         Case Is = 2
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Feb"
                                                                                                                                                         Case Is = 3
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Mar"
                                                                                                                                                         Case Is = 4
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Apr"
                                                                                                                                                         Case Is = 5
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-May"
                                                                                                                                                         Case Is = 6
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jun"
                                                                                                                                                         Case Is = 7
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jul"
                                                                                                                                                         Case Is = 8
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Aug"
                                                                                                                                                         Case Is = 9
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Sep"
                                                                                                                                                         Case Is = 10
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Oct"
                                                                                                                                                         Case Is = 11
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Nov"
                                                                                                                                                         Case Is = 12
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Dec"
                                                                                                                                                         Case Else

                                                                                                                                                         End Select



              Select Case CDate(DateTime.Parse(edate).ToString("yyyy-MM-dd")).Month

                                                                                                                                                         Case Is = 1
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jan"
                                                                                                                                                         Case Is = 2
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Feb"
                                                                                                                                                         Case Is = 3
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Mar"
                                                                                                                                                         Case Is = 4
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Apr"
                                                                                                                                                         Case Is = 5
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-May"
                                                                                                                                                         Case Is = 6
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jun"
                                                                                                                                                         Case Is = 7
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jul"
                                                                                                                                                         Case Is = 8
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Aug"
                                                                                                                                                         Case Is = 9
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Sep"
                                                                                                                                                         Case Is = 10
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Oct"
                                                                                                                                                         Case Is = 11
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Nov"
                                                                                                                                                         Case Is = 12
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Dec"
                                                                                                                                                         Case Else

                                                                                                                                                         End Select

             If dtUser.Rows(0).Item("FundID").ToString = "2" Then

            ' msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Payments within quarter: N(" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & ") CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"

msg = msg & " OpenBal " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Active Fund BF: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Movement"))) & " PMT within " & QtyName & ": N(" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & ") CloseBal " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & " TEL:012800850"

                       Else

 msg = msg & " for the period " & contPeriodStart & " - " & contPeriodEnd & " : Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"



             End If



                newSNRow("txtMessage") = msg
                ds.Tables(0).Rows.Add(newSNRow)


''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
''''adding av contribution sms for retirees'''''''''''''''''
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


If dtUser.Rows.Count > 1 Then


          If (dtUser.Rows(1).Item("BroughtForward") + dtUser.Rows(1).Item("Contribution") + dtUser.Rows(1).Item("ClosingBalance")) > 100 And dtUser.Rows(1).Item("ClosingBalance") > 0 Then

                msg = smsMsg

              '  msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("BroughtForward"))) & " Contributions within quarter: N(" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("Contribution"))) & ") CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("ClosingBalance"))) & "    TEL:012800850"


msg = msg & " for the period " & contPeriodStart & " - " & contPeriodEnd & " : Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("ClosingBalance"))) & "    TEL:012800850"



                newSNRow = ds.Tables(0).NewRow
                newSNRow("txtPIN") = dtUser.Rows(1).Item("rsapin")
                newSNRow("Mobile") = dtUser.Rows(1).Item("Mobile")
                newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")
                newSNRow("txtMessage") = msg
                ds.Tables(0).Rows.Add(newSNRow)

          Else

          End If


End If



''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


                  Else

                End If

        Return ds

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Function


Private Function getPINsContribution(ByVal pin As String, ByVal sdate As Date, ByVal edate As Date) As DataSet
        Try
            Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpowerv4;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable
           ' Dim smsMsg As String = msg
            conn.ConnectionString = cont_string_sms
            conn.Open()

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String
            Dim pinarray As New ArrayList


                Dim ds As New dsQuarterlySMS


                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand


command.CommandText = "select a.ContributionID,a.StartPeriod,a.EndPeriod,b.rsapin,b.FundID,a.EmployeeID ,b.lastname,b.Mobile,(GrossAmount) as TotalUploaded,isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,b.FundID,(select max(valuedate) from UnitPrice where FundID = b.FundID))),0) as Balance,(select Value from Titles where TitleID = b.TitleID) Title,(select max(valuedate) from UnitPrice where FundID = b.FundID) balAsAt from contributions a, Employee b where b.EmployeeID = a.EmployeeID and cast(a.endPeriod as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isnull(isconfirmed,0)=1 and isnull(isinvested,0)=1 and isnull(isarchived,0)=0 and isnull(IsReversed,0)=0 and contributiontypeid in (1,2,3,5,11,16,22,23,31,32,51,54,55,56,57,59,60,62,63,71,74,34,41,75) and OriginalContributionsID is null and a.fundid in (1,9,10) and isnull(b.Mobile,'') <> '' and ValueDate = cast(a.DateCreated as date) and b.RSAPIN = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and not exists (select txtidno from [Enpower_Midas].[dbo].[tblUnSubscribeInfo_Sources] where txtidno = b.RSAPIN and smsContributionNotify = 1)"



                daUser.SelectCommand = command
                daUser.Fill(dsUser, "contributionSMS")
                dtUser = dsUser.Tables("contributionSMS")

Dim j As Integer, contPeriod As String = "", contPeriodStart As String = ""


j = 0

Do While j < dtUser.Rows.Count
          Select Case CDate(dtUser.Rows(j).Item("EndPeriod")).Month
                                                                                                                                                       Case Is = 1

               contPeriod = "Jan-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 2
                                                                                                                                                       contPeriod = "Feb-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 3
                                                                                                                                                       contPeriod = "Mar-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 4
                                                                                                                                                       contPeriod = "Apr-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 5
                                                                                                                                                       contPeriod = "May-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 6
                                                                                                                                                       contPeriod = "Jun-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 7
                                                                                                                                                       contPeriod = "Jul-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 8
                                                                                                                                                       contPeriod = "Aug-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 9
                                                                                                                                                       contPeriod = "Sep-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 10
                                                                                                                                                       contPeriod = "Oct-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 11
                                                                                                                                                       contPeriod = "Nov-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 12
                                                                                                                                                       contPeriod = "Dec-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Else

                                                                                                                                                       End Select


                                                                                                                                                       Select Case CDate(dtUser.Rows(j).Item("StartPeriod")).Month

                                                                                                                                                       Case Is = 1
                                                                                                                                                       contPeriodStart = "Jan-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 2
                                                                                                                                                       contPeriodStart = "Feb-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 3
                                                                                                                                                       contPeriodStart = "Mar-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 4
                                                                                                                                                       contPeriodStart = "Apr-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 5
                                                                                                                                                       contPeriodStart = "May-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 6
                                                                                                                                                       contPeriodStart = "Jun-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 7
                                                                                                                                                       contPeriodStart = "Jul-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 8
                                                                                                                                                       contPeriodStart = "Aug-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 9
                                                                                                                                                       contPeriodStart = "Sep-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 10
                                                                                                                                                       contPeriodStart = "Oct-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 11
                                                                                                                                                       contPeriodStart = "Nov-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 12
                                                                                                                                                       contPeriodStart = "Dec-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Else

                                                                                                                                                       End Select


                                                                                                                                                       If (contPeriodStart = contPeriod) = True Then
                                                                                                                                                            contPeriod = contPeriod
                                                                                                                                                       Else
                                                                                                                                                            contPeriod = contPeriodStart & "_" & contPeriod
                                                                                                                                                            contPeriod = contPeriod.Replace("-", "")
                                                                                                                                                            contPeriod = contPeriod.Replace("_", "-")
                                                                                                                                                       End If

                                                                                                                                                                Dim msg As String


                                                                                                                                                                msg = "Dear " & dtUser.Rows(j).Item("Title").ToString & ". " & dtUser.Rows(j).Item("lastname").ToString.Replace("'", "''") & ", your RSA has been credited with N" & String.Format("{0:n}", CDbl(dtUser.Rows(j).Item("TotalUploaded"))) & " for " & contPeriod & ". Your Future...Our Passion."

                                                                                                                                                              


                                                                                                                                                              


                Dim newSNRow As DataRow
                newSNRow = ds.Tables(0).NewRow
                newSNRow("txtPIN") = dtUser.Rows(j).Item("rsapin")
                newSNRow("Mobile") = dtUser.Rows(j).Item("Mobile")
                newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")
                newSNRow("txtMessage") = msg
                ds.Tables(0).Rows.Add(newSNRow)

                                                                                                                                                                j = j + 1
Loop
'Next
Return ds


 '           End If

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Function


Private Function getPINsContribution(ByVal path As String, ByVal myfile As String, ByVal sdate As Date, ByVal edate As Date) As DataSet
        Try
            Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpowerv4;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable
           ' Dim smsMsg As String = msg
            conn.ConnectionString = cont_string_sms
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
                'strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)
                strlines = tmpstream.ReadToEnd().Split(New String() {"PEN"}, StringSplitOptions.None)

                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")

                num_cols = UBound(strline)

                ReDim strarray(num_rows, num_cols)

                Dim ds As New dsQuarterlySMS


                For x = 0 To num_rows

                    'msg = ""
                    'msg = smsMsg

                    strline = strlines(x).Split(",")
                    Dim PIN As String = ""
                    PIN = LTrim(RTrim(strline(0).ToString)).Replace("\r\n", "")
                    PIN = "PEN" & Replace(PIN, vbNewLine, "", , , vbTextCompare)


                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand

                'command.CommandText = "select Mobile,rsapin,isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) as [BroughtForward],isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) [Contribution],isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) as [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(PIN.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"


command.CommandText = "select a.ContributionID,a.StartPeriod,a.EndPeriod,b.rsapin,b.FundID,a.EmployeeID ,b.lastname,b.Mobile,(GrossAmount) as TotalUploaded,isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,b.FundID,(select max(valuedate) from UnitPrice where FundID = b.FundID))),0) as Balance,(select Value from Titles where TitleID = b.TitleID) Title,(select max(valuedate) from UnitPrice where FundID = b.FundID) balAsAt from contributions a, Employee b where b.EmployeeID = a.EmployeeID and cast(a.endPeriod as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and isnull(isconfirmed,0)=1 and isnull(isinvested,0)=1 and isnull(isarchived,0)=0 and isnull(IsReversed,0)=0 and contributiontypeid in (1,2,3,5,11,16,22,23,31,32,51,54,55,56,57,59,60,62,63,71,74,34,41,75) and OriginalContributionsID is null and a.fundid in (1,9,10) and isnull(b.Mobile,'') <> '' and ValueDate = cast(a.DateCreated as date) and b.RSAPIN = '" & LTrim(RTrim(PIN.Replace("\r\n", ""))) & "' and not exists (select txtidno from [p-enpower].[Enpower_Midas].[dbo].[tblUnSubscribeInfo_Sources] where txtidno = b.RSAPIN and smsContributionNotify = 1)"

'1,2,3,5,11,16,22,23,31,32,51,54,55,56,57,59,60,62,63,71,74,34,41,75

                daUser.SelectCommand = command
                daUser.Fill(dsUser, "contributionSMS")
                dtUser = dsUser.Tables("contributionSMS")

Dim j As Integer, contPeriod As String = "", contPeriodStart As String = ""


j = 0

Do While j < dtUser.Rows.Count
          Select Case CDate(dtUser.Rows(j).Item("EndPeriod")).Month
                                                                                                                                                       Case Is = 1

               contPeriod = "Jan-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 2
                                                                                                                                                       contPeriod = "Feb-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 3
                                                                                                                                                       contPeriod = "Mar-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 4
                                                                                                                                                       contPeriod = "Apr-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 5
                                                                                                                                                       contPeriod = "May-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 6
                                                                                                                                                       contPeriod = "Jun-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 7
                                                                                                                                                       contPeriod = "Jul-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 8
                                                                                                                                                       contPeriod = "Aug-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 9
                                                                                                                                                       contPeriod = "Sep-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 10
                                                                                                                                                       contPeriod = "Oct-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 11
                                                                                                                                                       contPeriod = "Nov-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 12
                                                                                                                                                       contPeriod = "Dec-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("EndPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Else

                                                                                                                                                       End Select


                                                                                                                                                       Select Case CDate(dtUser.Rows(j).Item("StartPeriod")).Month

                                                                                                                                                       Case Is = 1
                                                                                                                                                       contPeriodStart = "Jan-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 2
                                                                                                                                                       contPeriodStart = "Feb-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 3
                                                                                                                                                       contPeriodStart = "Mar-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 4
                                                                                                                                                       contPeriodStart = "Apr-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 5
                                                                                                                                                       contPeriodStart = "May-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 6
                                                                                                                                                       contPeriodStart = "Jun-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 7
                                                                                                                                                       contPeriodStart = "Jul-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 8
                                                                                                                                                       contPeriodStart = "Aug-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 9
                                                                                                                                                       contPeriodStart = "Sep-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 10
                                                                                                                                                       contPeriodStart = "Oct-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 11
                                                                                                                                                       contPeriodStart = "Nov-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Is = 12
                                                                                                                                                       contPeriodStart = "Dec-" & Microsoft.VisualBasic.Right(CDate(dtUser.Rows(j).Item("StartPeriod")).Year.ToString, 2)
                                                                                                                                                       Case Else

                                                                                                                                                       End Select


                                                                                                                                                       If (contPeriodStart = contPeriod) = True Then
                                                                                                                                                            contPeriod = contPeriod
                                                                                                                                                       Else
                                                                                                                                                            contPeriod = contPeriodStart & "_" & contPeriod
                                                                                                                                                            contPeriod = contPeriod.Replace("-", "")
                                                                                                                                                            contPeriod = contPeriod.Replace("_", "-")
                                                                                                                                                       End If



                                                                                                                                                                Dim msg As String


                                                                                                                                                                'If blnAddBalance = True Then

                                                                                                                                                                '                                        msg = "Dear " & dtUser.Rows(j).Item("Title").ToString & ". " & dtUser.Rows(j).Item("lastname").ToString.Replace("'", "''") & " , your RSA has been credited with N" & String.Format("{0:n}", CDbl(dtUser.Rows(j).Item("TotalUploaded"))) & " for " & contPeriod & ". Your current balance is N" & String.Format("{0:n}", CDbl(dtUser.Rows(j).Item("Balance"))) & ". Your Future...Our Passion."

                                                                                                                                                                'Else

                                                                                                                                                                msg = "Dear " & dtUser.Rows(j).Item("Title").ToString & ". " & dtUser.Rows(j).Item("lastname").ToString.Replace("'", "''") & ", your RSA has been credited with N" & String.Format("{0:n}", CDbl(dtUser.Rows(j).Item("TotalUploaded"))) & " for " & contPeriod & ". Your Future...Our Passion."

                                                                                                                                                              '  End If

                                                                                                                                                                'If j = 0 Then

                                                                                                                                                                '                                        ssql = "insert tblSMSLog (txtIdno, txtDestination, txtMessage, txtTag, messageSent, intMessageID, dteSubmittedTime, txtOwnerName,dteProcessedFor) values ('" & CStr(dtUser.Rows(j).Item("rsapin")) & "', '" & CStr(dtUser.Rows(j).Item("Mobile")) & "','" & msg & "','CONTRIBUTION_Adhoc', 0,0, CONVERT(VARCHAR(24),GETDATE(),113), 'PENSURE','" & DateTime.Parse(uploadDate).ToString("yyyy-MM-dd") & "'); "


                                                                                                                                                                'ElseIf j > 0 Then

                                                                                                                                                                '                                        ssql = ssql & "insert tblSMSLog (txtIdno, txtDestination, txtMessage, txtTag, messageSent, intMessageID, dteSubmittedTime, txtOwnerName,dteProcessedFor) values ('" & CStr(dtUser.Rows(j).Item("rsapin")) & "', '" & CStr(dtUser.Rows(j).Item("Mobile")) & "','" & msg & "','CONTRIBUTION_Adhoc', 0,0, CONVERT(VARCHAR(24),GETDATE(),113), 'PENSURE','" & DateTime.Parse(uploadDate).ToString("yyyy-MM-dd") & "');"

                                                                                                                                                                'End If

                                                                                                                                                                'Else

                                                                                                                                                                'End If
                                                                                                                                                                'pins.Add(dtUser.Rows(j).Item("rsapin").ToString)


                Dim newSNRow As DataRow
                newSNRow = ds.Tables(0).NewRow
                newSNRow("txtPIN") = dtUser.Rows(j).Item("rsapin")
                newSNRow("Mobile") = dtUser.Rows(j).Item("Mobile")
                newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")
                newSNRow("txtMessage") = msg
                ds.Tables(0).Rows.Add(newSNRow)

                                                                                                                                                                j = j + 1
Loop
Next
Return ds


            End If

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Function



Private Function getPINs(ByVal path As String, ByVal myfile As String, ByVal sdate As Date, ByVal edate As Date, ByVal msg As String) As DataSet
        Try
            Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpowerv4;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable
            Dim smsMsg As String = msg
            conn.ConnectionString = cont_string_sms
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
                'strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)
                strlines = tmpstream.ReadToEnd().Split(New String() {"PEN"}, StringSplitOptions.None)

                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")

                num_cols = UBound(strline)

                ReDim strarray(num_rows, num_cols)

                Dim ds As New dsQuarterlySMS


                For x = 0 To num_rows

                    msg = ""
                    msg = smsMsg

                    strline = strlines(x).Split(",")
                    Dim PIN As String = ""
                    PIN = LTrim(RTrim(strline(0).ToString)).Replace("\r\n", "")
                    PIN = "PEN" & Replace(PIN, vbNewLine, "", , , vbTextCompare)


                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand

 'command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID not in (8,9) and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) end as [Contribution],case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(PIN.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"


  command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and paymenttypeid <> 7),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID not in (8,9) and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0 and IsInvested = 1 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) end as [Contribution],case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(PIN.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>'' union select 10,mobile,rsapin,isnull((select Total from [dbo].[udfGetBalanceBySource](a.EmployeeID ,10,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) [BroughtForward],isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID in (1) and IsReversed = 0  and IsConfirmed = 1 and IsInvested = 1 and isArchived = 0 and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and fundid = 10),0), isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,10 ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) as  [ClosingBalance]  from Employee a  where rsapin = '" & LTrim(RTrim(PIN.Replace("\r\n", ""))) & "'"





                daUser.SelectCommand = command
                daUser.Fill(dsUser, "quarterlySMS")
                dtUser = dsUser.Tables("quarterlySMS")

                If dtUser.Rows.Count > 0 Then


                Dim newSNRow As DataRow, contPeriodStart As String = 0, contPeriodEnd As String = 0
                newSNRow = ds.Tables(0).NewRow
                newSNRow("txtPIN") = dtUser.Rows(0).Item("rsapin")
                newSNRow("Mobile") = dtUser.Rows(0).Item("Mobile")
                newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")



              Select Case CDate(DateTime.Parse(sdate).ToString("yyyy-MM-dd")).Month

                                                                                                                                                         Case Is = 1
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jan"
                                                                                                                                                         Case Is = 2
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Feb"
                                                                                                                                                         Case Is = 3
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Mar"
                                                                                                                                                         Case Is = 4
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Apr"
                                                                                                                                                         Case Is = 5
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-May"
                                                                                                                                                         Case Is = 6
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jun"
                                                                                                                                                         Case Is = 7
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jul"
                                                                                                                                                         Case Is = 8
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Aug"
                                                                                                                                                         Case Is = 9
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Sep"
                                                                                                                                                         Case Is = 10
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Oct"
                                                                                                                                                         Case Is = 11
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Nov"
                                                                                                                                                         Case Is = 12
                                                                                                                                                         contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Dec"
                                                                                                                                                         Case Else

                                                                                                                                                         End Select



              Select Case CDate(DateTime.Parse(edate).ToString("yyyy-MM-dd")).Month

                                                                                                                                                         Case Is = 1
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jan"
                                                                                                                                                         Case Is = 2
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Feb"
                                                                                                                                                         Case Is = 3
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Mar"
                                                                                                                                                         Case Is = 4
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Apr"
                                                                                                                                                         Case Is = 5
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-May"
                                                                                                                                                         Case Is = 6
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jun"
                                                                                                                                                         Case Is = 7
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jul"
                                                                                                                                                         Case Is = 8
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Aug"
                                                                                                                                                         Case Is = 9
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Sep"
                                                                                                                                                         Case Is = 10
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Oct"
                                                                                                                                                         Case Is = 11
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Nov"
                                                                                                                                                         Case Is = 12
                                                                                                                                                         contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Dec"
                                                                                                                                                         Case Else

                                                                                                                                                         End Select



             ' Dim msg As String




           '  msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"


 If dtUser.Rows(0).Item("FundID").ToString = "2" Then

             msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Payments within quarter: N(" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & ") CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"


                       Else

msg = msg & " for the period " & contPeriodStart & " - " & contPeriodEnd & " : Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"

End If








                newSNRow("txtMessage") = msg
                ds.Tables(0).Rows.Add(newSNRow)






''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
''''adding av contribution sms for retirees'''''''''''''''''
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

If dtUser.Rows.Count > 1 Then


          If (dtUser.Rows(1).Item("BroughtForward") + dtUser.Rows(1).Item("Contribution") + dtUser.Rows(1).Item("ClosingBalance")) > 0 Then

                msg = smsMsg
                msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("BroughtForward"))) & " Contributions within quarter: N(" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("Contribution"))) & ") CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(1).Item("ClosingBalance"))) & "    TEL:012800850"

                newSNRow = ds.Tables(0).NewRow
                newSNRow("txtPIN") = dtUser.Rows(1).Item("rsapin")
                newSNRow("Mobile") = dtUser.Rows(1).Item("Mobile")
                newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")
                newSNRow("txtMessage") = msg
                ds.Tables(0).Rows.Add(newSNRow)

          Else

          End If


End If



''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''














                  Else

                End If


        Next


Return ds
                'command = conn.CreateCommand
                'command.CommandText = "select isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'2018-01-01')),0) as [BroughtForward],(select sum(GrossAmount) from contributions where EmployeeID = '1964656' and cast(DateCreated as date) between '2018-01-01' and '2018-02-28') [Contribution],isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'2018-03-31')),0) as [ClosingBalance] from Employee  awhere rsapin = 'PEN200845447715'"
                'daUser.SelectCommand = command
                'daUser.Fill(dsUser, "quarterlySMS")
                'dtUser = dsUser.Tables("quarterlySMS")







                'If dtUser.Rows.Count = 0 Then
                '    MsgBox(" No Records Found ")
                '    DataGrid1.SetDataBinding(dsUser, "Other_Upload")
                '    Me.txttotal.Text = ""
                '    Exit Sub
                'Else

                'End If
                'Dim i As Integer = 0, ttotal As Double
                'For i = 0 To dtUser.Rows.Count - 1
                '    ttotal = ttotal + (dtUser.Rows(i).Item("LocalAmount"))
                '    Me.txttotal.Text = ttotal.ToString("N###,0##.00")
                'Next
                'DataGrid1.SetDataBinding(dsUser, "Other_Upload")
                'conn.Close()
                'MsgBox((num_rows + 1).ToString & " Approvals Uploaded Successfully", MsgBoxStyle.Information)





            End If
            ' getUpload()
        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Function

Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")

       ' Labeltimer.Text = "Generating " & getSMSStatus().ToString & " of " & Qrt.dYear.ToString & " SMS"

        Labeltimer.Text = sTime

        If ProgressBar.Value = ProgressBar.Maximum Then
            ProgressBar.Value = 0
        End If
        ProgressBar.PerformStep()

End Sub

          Private Sub BackgroundWorker1_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

          If isView = True And Me.chkBackEnd.Checked = True Then

           e.Result = LoadStatementPIN(Qrt.FundID)

          ElseIf isView = False And Me.chkBackEnd.Checked = True Then

           e.Result = getPIN()

          Else


          If isView = True And Me.rdSingle.Checked = True And Me.chkContribution.Checked = False Then
                  '  Qrt = New Default_.quartelyMonths
                    Qrt.PIN = LTrim(RTrim(Me.txtfilename.Text))

                    e.Result = getPINSMS()

          ElseIf isView = True And Me.rdMultiple.Checked = True And Me.chkContribution.Checked = False Then

                    e.Result = getFiles()

          ElseIf isView = True And Me.rdMultiple.Checked = True And Me.chkContribution.Checked = True Then

                    e.Result = getFilesContributions()

          ElseIf isView = True And Me.rdSingle.Checked = True And Me.chkContribution.Checked = True Then

                    e.Result = getPINSMSContribution()

          ElseIf isView = False And IsNothing(myData) = False Then

                    InsertQrtSMS(myData)
                    'Me.gridSMS.Rows.Clear()

          End If

End If
'getFiles(Me.cbQrtType.Text)

          End Sub

Private Sub cbQrtType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbQrtType.SelectedIndexChanged
                    'Dim qrt As New Default_.quartelyMonths
                    Qrt.qrtType = Me.cbQrtType.Text
                    Qrt.FileLocation = Me.txtfilename.Text

                    Qrt.dYear = CInt(txtYear.Text)

                    If Me.rdSingle.Checked = True Then
                    Qrt.PIN = LTrim(RTrim(Me.txtfilename.Text))
                              Else
                    End If
                    lstQrts = Qrt.populateQtrs


End Sub

          Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

If isView = True And isBackEnd = False Then

        myData = e.Result
        loadGridView(myData)

ElseIf isView = False And isBackEnd = True Then

        myData = e.Result
        loadGridView(myData)

ElseIf isView = True And isBackEnd = True Then


ElseIf isView = False And isBackEnd = False Then

Me.gridSMS.Rows.Clear()

'trdGenerateSMS.Start()

End If

        ProgressBar.Value = 100
        Timer1.Stop()

End Sub

Private Sub btnSendSMS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSendSMS.Click



If Me.chkBackEnd.Checked = True And IsNothing(myData) = False Then

InsertQrtSMS()
Me.gridSMS.Rows.Clear()
lblRecordCount.Text = "."
Exit Sub

Else

End If


        isView = False
        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

End Sub

Private Sub InsertQrtSMS()

Dim j As Integer, ssql As String
'Dim cont_string_sms As String = "data Source=p-enpower;Initial Catalog=Enpower_Midas;User ID=ibs;Pwd=vaug"
Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim _smsTag As String
             conn.ConnectionString = cont_string_sms
             Try


            conn.Open()


If Me.cbFund.Text = "RF" Then
_smsTag = "QUARTERLY_RF"
          ElseIf Me.cbFund.Text = "RSA" Then
_smsTag = "QUARTERLY_RSA"
Else
End If

                                    ssql = "insert into enpower_midas.dbo.tblsmslog (txtIdno, txtDestination, txtMessage, txtTag, messageSent, intMessageID, dteSubmittedTime, txtOwnerName,dteProcessedFor) select txtPIN,	txtTelephone,txtMessage,'" & _smsTag & "',0,0,CONVERT(VARCHAR(24),GETDATE(),113), 'PENSURE',dteEndDate  from surepay..tbltempsmslog where isnull(txtMessage,'' ) <> ''; delete from surepay..tbltempsmslog"





'and txtpin not in ('PEN100000687686','PEN100035199729','PEN100036495363','PEN100048222313','PEN200068746555','PEN200200153311','PEN100449479719','PEN100642023713','PEN200648950921','PEN200118117993','PEN100053437514','PEN200192285439','PEN100192248525','PEN100296074611','PEN100241367936','PEN100007405402','PEN100026892803','PEN100038587831','PEN100650212211','PEN100336801132','PEN200488102615','PEN100650578412','PEN100560808516','PEN100822210506','PEN100631314010','PEN100019620722','PEN100019736636','PEN100472328516','PEN100529187414','PEN100738581615','PEN100668653215','PEN100057770615','PEN100604667919','PEN100636603620','PEN100144101462','PEN100119396994','PEN100585883221','PEN100606037011','PEN200031583202','PEN100015936011','PEN100018349328','PEN100127457929','PEN100126277314','PEN200101205794','PEN100056087511','PEN100137692494','PEN100168773719','PEN100077137514','PEN100094105015','PEN100118159918','PEN100118344614','PEN100134356213','PEN100421020501','PEN100438487316')

                                                                                                                                                                command = New SqlClient.SqlCommand
                                                                                                                                                                command.Connection = conn
                                                                                                                                                                command.CommandTimeout = 3000
                                                                                                                                                                'inserting the documentation sms one after the other into sms log table on midas
                                                                                                                                                                command.CommandText = ssql
                                                                                                                                                                command.CommandType = CommandType.Text
                                                                                                                                                                command.ExecuteNonQuery()

                              Me.gridSMS.Rows.Clear()
                              MsgBox("SMS Sent Successfull")
Catch ex As Exception

MsgBox("" & ex.Message)

             End Try


End Sub




Private Sub InsertQrtSMS(ByVal dt As DataTable)

Dim j As Integer, ssql As String
'Dim cont_string_sms As String = "data Source=p-enpower;Initial Catalog=Enpower_Midas;User ID=ibs;Pwd=vaug"

Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpower_Midas;User ID=ibs;Pwd=vaug"

'Dim cont_string_sms As String = "data Source=enpowertest;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet

Try


             conn.ConnectionString = cont_string_sms
            conn.Open()


Do While j < dt.Rows.Count
          If j = 0 Then
'txtMessage
                                    ssql = "insert into tblSMSLog (txtIdno, txtDestination, txtMessage, txtTag, messageSent, intMessageID, dteSubmittedTime, txtOwnerName,dteProcessedFor) values ('" & CStr(dt.Rows(j).Item("txtPIN")) & "', '" & CStr(dt.Rows(j).Item("Mobile")) & "','" & dt.Rows(j).Item("txtMessage").ToString & "','CONTRIBUTION_Adhoc', 0,0, CONVERT(VARCHAR(24),GETDATE(),113), 'PENSURE','" & DateTime.Parse(dt.Rows(j).Item("dteQtr")).ToString("yyyy-MM-dd") & "'); "


                                                                                                                                                                ElseIf j > 0 Then

                                                                                                                                                                                                        ssql = ssql & "insert into tblSMSLog (txtIdno, txtDestination, txtMessage, txtTag, messageSent, intMessageID, dteSubmittedTime, txtOwnerName,dteProcessedFor) values ('" & CStr(dt.Rows(j).Item("txtPIN")) & "', '" & CStr(dt.Rows(j).Item("Mobile")) & "','" & dt.Rows(j).Item("txtMessage").ToString & "','CONTRIBUTION_Adhoc', 0,0, CONVERT(VARCHAR(24),GETDATE(),113), 'PENSURE','" & DateTime.Parse(dt.Rows(j).Item("dteQtr")).ToString("yyyy-MM-dd") & "'); "

                                                                                                                                                                End If
          j = j + 1
Loop

          If (ssql = "") = True Then


                    Else

                                                                                                                                                                command = New SqlClient.SqlCommand
                                                                                                                                                                command.Connection = conn
                                                                                                                                                                command.CommandTimeout = 3000
                                                                                                                                                                'inserting the documentation sms one after the other into sms log table on midas
                                                                                                                                                                command.CommandText = ssql
                                                                                                                                                                command.CommandType = CommandType.Text
                                                                                                                                                                command.ExecuteNonQuery()
          End If

Catch ex As Exception

MsgBox("" & ex.Message)

End Try

End Sub

Private Sub rdSingle_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdSingle.CheckedChanged

                    Me.txtfilename.Text = ""
                    If Me.rdSingle.Checked = True Then

                              Me.txtfilename.Enabled = True
                              Me.chkBackEnd.Checked = False
                              Me.cbFund.Text = ""
                              Else

                    End If
End Sub

Private Sub rdMultiple_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdMultiple.CheckedChanged

        Me.txtfilename.Text = ""
                    If Me.rdMultiple.Checked = True Then
                              Me.txtfilename.Enabled = False
                              Me.chkBackEnd.Checked = False
                              Me.cbFund.Text = ""
                    End If
End Sub

          Private Sub txtfilename_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtfilename.LostFocus
                    Me.cbQrtType.Enabled = True
          End Sub

Private Sub txtfilename_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtfilename.TextChanged

End Sub

Private Sub chkContribution_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkContribution.CheckedChanged




                    'If Me.chkContribution.Checked = True Then
                    'Me.dteContributionPeriod.Enabled = True
                    '          Else
                    'Me.dteContributionPeriod.Enabled = False
                    'End If


                    Qrt.qrtType = Me.cbQrtType.Text
                    Qrt.FileLocation = Me.txtfilename.Text

                    If Me.rdSingle.Checked = True Then
                    Qrt.PIN = LTrim(RTrim(Me.txtfilename.Text))
                              Else
                    End If


                    If Me.chkContribution.Checked = True Then
                    Qrt.ContributionMonth = CDate(Me.dteContributionPeriod.Text)
                    Qrt.ContributionMonthEnd = CDate(Me.dteContributionPeriodEnd.Text)
                              Else
                    End If

                    lstQrts = Qrt.populateQtrs




End Sub

Private Sub dteContributionPeriod_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dteContributionPeriod.ValueChanged


                    'Qrt.qrtType = Me.cbQrtType.Text
                    'Qrt.FileLocation = Me.txtfilename.Text

                    'If Me.rdSingle.Checked = True Then
                    'Qrt.PIN = LTrim(RTrim(Me.txtfilename.Text))
                    '          Else
                    'End If


                    'If Me.chkContribution.Checked = True Then
                    'Qrt.ContributionMonth = CDate(Me.dteContributionPeriod.Text)
                    '          Else
                    'End If

                    'lstQrts = Qrt.populateQtrs

End Sub

          Private Sub dteContributionPeriodEnd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dteContributionPeriodEnd.LostFocus
                    Me.chkContribution.Enabled = True
                    Me.chkContribution.Checked = False
          End Sub

Private Sub btnSaveToFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveToFile.Click

saveRecord(myData)


End Sub

   Private Sub saveRecord(ByVal saveData As DataTable)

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
        'saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.Filter = "EOB files (*.eob)|*.eob"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()

            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New StringBuilder
                'Dim i As Integer = 0

                myWriter.Write(saveData.Columns(0).ColumnName & ",")
                myWriter.Write(saveData.Columns(1).ColumnName & ",")
                myWriter.Write(saveData.Columns(2).ColumnName)


               


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < SaveData.Rows.Count

                    myWriter.Write(saveData.Rows(i).Item(0).ToString() & ",")
                    myWriter.Write(saveData.Rows(i).Item(1).ToString().Replace(",", "") & ",")
                    myWriter.Write(saveData.Rows(i).Item(2).ToString())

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

              Private Sub txtYear_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYear.LostFocus

                     If Me.txtYear.Text.Length > 0 Then

                              Me.cbQrtType.Enabled = True

                    Else

                    End If

          End Sub


Private Sub txtYear_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYear.TextChanged

                   
End Sub

Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
Dim myData As New DataTable
                            loadGridView(myData)
End Sub

Private Sub dteContributionPeriodEnd_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dteContributionPeriodEnd.ValueChanged

End Sub

Private Sub btnLoadPIN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoadPIN.Click

        Dim dt As New DataTable ', qrt As New Default_.quartelyMonths
       ' dt = LoadStatementPIN(Me.dteStartDate.Text, Me.dteEndDate.Text)
       ' Qrt.dYear = dt.Rows.Count
       ' Me.ProgressBar.Visible = False


        'MsgBox("PIN Loaded Successfully", MsgBoxStyle.Information)
        isView = True
        startDate = DateTime.Now
      '  BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

       'Dim T As New System.Threading.Thread(AddressOf getSMSStatus)
       ' T.IsBackground = False
       ' T.Start()

        'Dim TR As New System.Threading.Thread(AddressOf CheckState)
        'TR.IsBackground = False
        'TR.Start()
        'CheckState() is now in Form1, not in Core (the module). This way it worked!

        'If My.Settings.Enabled Then
        '    Me.Invoke(Sub() Me.Label1.Text = "Enabled")
        'Else
        '    Me.Invoke(Sub() Me.Label1.Text = "Disabled")
        'End If

End Sub

Private Function getSMSStatus() As Integer


            Dim cont_string_sms As String = "data Source=enpowertest;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable
            Try

            
            conn.ConnectionString = cont_string_sms
            conn.Open()

                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand
                command.CommandTimeout = 3000
                command.CommandText = "select count(*) from  surepay..tbltempsmslog where txtmessage is not null"
                daUser.SelectCommand = command
                daUser.Fill(dsUser, "quarterlySMSStatus")
                dtUser = dsUser.Tables("quarterlySMSStatus")
conn.Close()
               Return dtUser.Rows(0).Item(0)

Catch ex As Exception

            End Try

End Function

Private Sub chkBackEnd_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkBackEnd.CheckedChanged

If Me.chkBackEnd.Checked = True Then
Me.btnLoadPIN.Enabled = True
isBackEnd = True
          Else
Me.btnLoadPIN.Enabled = False
isBackEnd = False
End If

End Sub

Private Sub btnViewBackEnd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnViewBackEnd.Click

          'myData = New DataTable
          'myData = getPIN()
          'loadGridView(myData)



        isView = False
        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

End Sub

Private Function getPIN() As DataTable
          Try


          Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable, i As Integer
            conn.ConnectionString = cont_string_sms
            conn.Open()

                dtUser = New DataTable
                dsUser = New DataSet
                daUser = New SqlClient.SqlDataAdapter
                command = conn.CreateCommand
                'command.CommandText = "select txtPIN , txtMessage,txtTelephone as Mobile,dteEndDate as dteQtr,(select count(*) from tblTempSMSLog) as total       from tblTempSMSLog where isnull(txtMessage,'') <> '' "

command.CommandText = "select txtPIN , txtMessage,txtTelephone as Mobile,dteEndDate as dteQtr,(select count(*) from tblTempSMSLog) as total,(select count(*) from tblTempSMSLog where isnull(txtmessage,'')<>'') as generatedSMS       from tblTempSMSLog "

                daUser.SelectCommand = command
                daUser.Fill(dsUser, "TempSMS")
                dtUser = dsUser.Tables("TempSMS")

                Return dtUser

          conn.Close()
          Catch ex As Exception
MsgBox("" & ex.Message)


          End Try
End Function

Private Sub cbFund_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbFund.SelectedIndexChanged

                    Qrt.FundID = Me.cbFund.Text

End Sub








Private Sub insertPINQuarterlySMSBack(ByVal recordID As Integer, ByVal pin As String, ByVal msg As String)
                                                                                Try

                                                                                                                        Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
                                                                                                                        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
                                                                                                                        Dim daUser As New SqlClient.SqlDataAdapter
                                                                                                                        Dim dsUser As New DataSet
                                                                                                                        Dim dtUser As New DataTable, i As Integer
                                                                                                                        conn.ConnectionString = cont_string_sms
conn.Open()
dtUser = New DataTable
dsUser = New DataSet
daUser = New SqlClient.SqlDataAdapter
command = conn.CreateCommand
If msg = "Customer Exited" Then
          command.CommandText = "delete from tblTempSMSLog where txtPIN = '" & pin & "' and intID = '" & recordID & "'"
          Else
          command.CommandText = "update tblTempSMSLog set txtMessage =  '" & msg & "' where txtPIN = '" & pin & "' and intID = '" & recordID & "'"
End If

command.CommandTimeout = 3000
command.ExecuteNonQuery()
conn.Close()

                                                                                Catch ex As Exception

                                                                                End Try
                                        End Sub

Private Function isRecordDelete(ByVal recordID As String) As Boolean
                                                                                Try


                                                                                                                        Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
                                                                                                                        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
                                                                                                                        Dim daUser As New SqlClient.SqlDataAdapter
                                                                                                                        Dim dsUser As New DataSet
                                                                                                                        'Dim dtUser As DataTable
                                                                                                                        Dim dtUser As New DataTable, i As Integer
                                                                                                                        conn.ConnectionString = cont_string_sms
                                                                                                                        conn.Open()

                                                                                                                        dtUser = New DataTable
                                                                                                                        dsUser = New DataSet
                                                                                                                        daUser = New SqlClient.SqlDataAdapter
                                                                                                                        command = conn.CreateCommand
                                                                                                                        command.CommandText = "select * from tblTempSMSLog where intid = '" & recordID & "' "
                                                                                                                        daUser.SelectCommand = command
                                                                                                                        daUser.Fill(dsUser, "TempSMS")
                                                                                                                        dtUser = dsUser.Tables("TempSMS")

                                                                                                                        If dtUser.Rows.Count = 0 Then

                                                                                                                                                                Return True

                                                                                                                        Else

                                                                                                                                                                Return False

                                                                                                                        End If

                                                                                                                        conn.Close()
                                                                                Catch ex As Exception
                                                                                                                        MsgBox("" & ex.Message)


                                                                                End Try
                                        End Function

Private Sub getPINBack()
                                                                                Try


                                                                                                                        Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
                                                                                                                        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
                                                                                                                        Dim daUser As New SqlClient.SqlDataAdapter
                                                                                                                        Dim dsUser As New DataSet
                                                                                                                        'Dim dtUser As DataTable
                                                                                                                        Dim dtUser As New DataTable, i As Integer
                                                                                                                        conn.ConnectionString = cont_string_sms
                                                                                                                        conn.Open()

                                                                                                                        dtUser = New DataTable
                                                                                                                        dsUser = New DataSet
                                                                                                                        daUser = New SqlClient.SqlDataAdapter
                                                                                                                        command = conn.CreateCommand
                                                                                                                        command.CommandText = "select * from tblTempSMSLog where isnull(txtMessage,'') = '' "
                                                                                                                        daUser.SelectCommand = command
                                                                                                                        daUser.Fill(dsUser, "TempSMS")
                                                                                                                        dtUser = dsUser.Tables("TempSMS")

                                                                                                                        Do While i < dtUser.Rows.Count


                                                                                                                                                                If isRecordDelete(dtUser.Rows(i).Item("intID").ToString) = True Then

                                                                                                                                                                                                        End

                                                                                                                                                                Else

                                                                                                                                                                                                        generateSMSBack(CInt(dtUser.Rows(i).Item("intID")), dtUser.Rows(i).Item("txtPIN"), dtUser.Rows(i).Item("txtPreMessage"), CDate(dtUser.Rows(i).Item("dteStartDate")), CDate(dtUser.Rows(i).Item("dteEndDate")))

                                                                                                                                                                End If



                                                                                                                                                                i = i + 1

                                                                                                                        Loop

                                                                                                                        conn.Close()
                                                                                Catch ex As Exception
                                                                                                                        MsgBox("" & ex.Message)


                                                                                End Try
                                        End Sub

Private Sub generateSMSBack(ByVal recordID As Integer, ByVal pin As String, ByVal msg As String, ByVal sdate As Date, ByVal edate As Date)
                                                                                Try
                                                                                                                        Dim cont_string_sms As String = "data Source=enpower40db;Initial Catalog=Enpowerv4;User ID=ibs;Pwd=vaug"
                                                                                                                        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
                                                                                                                        Dim daUser As New SqlClient.SqlDataAdapter
                                                                                                                        Dim dsUser As New DataSet
                                                                                                                        'Dim dtUser As DataTable
                                                                                                                        Dim dtUser As New DataTable
                                                                                                                        Dim smsMsg As String = msg
                                                                                                                        '   Dim ds As New dsQuarterlySMS
                                                                                                                        conn.ConnectionString = cont_string_sms
                                                                                                                        conn.Open()

                                                                                                                        dtUser = New DataTable
                                                                                                                        dsUser = New DataSet
                                                                                                                        daUser = New SqlClient.SqlDataAdapter
                                                                                                                        command = conn.CreateCommand

                                                                                                                        ' command.CommandText = "select Mobile,rsapin,isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) as [BroughtForward],isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) [Contribution],isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) as [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"


                                                                                                                        'command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select dbo.udfGetBalanceByDate(a.RSAPIN ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) end as [Contribution],case when a.FundID = 2 then isnull((select dbo.udfGetBalanceByDate(a.RSAPIN ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"


 command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and ContributionTypeID not in (8,9) and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "' and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0 and IsInvested = 1),0) end as [Contribution],case when a.FundID = 2 then isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"








                                                                                                                        daUser.SelectCommand = command
                                                                                                                        daUser.Fill(dsUser, "quarterlySMS")
                                                                                                                        dtUser = dsUser.Tables("quarterlySMS")

                                                                                                                        If dtUser.Rows.Count > 0 Then


                                                                                                                                                                Dim newSNRow As DataRow, contPeriodStart As String = 0, contPeriodEnd As String = 0
                                                                                                                                                                '  newSNRow = ds.Tables(0).NewRow
                                                                                                                                                                '  newSNRow("txtPIN") = dtUser.Rows(0).Item("rsapin")
                                                                                                                                                                '  newSNRow("Mobile") = dtUser.Rows(0).Item("Mobile")
                                                                                                                                                                '  newSNRow("dteQtr") = DateTime.Parse(edate).ToString("yyyy-MM-dd")



                                                                                                                                                                Select Case CDate(DateTime.Parse(sdate).ToString("yyyy-MM-dd")).Month

                                                                                                                                                                                                        Case Is = 1
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jan"
                                                                                                                                                                                                        Case Is = 2
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Feb"
                                                                                                                                                                                                        Case Is = 3
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Mar"
                                                                                                                                                                                                        Case Is = 4
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Apr"
                                                                                                                                                                                                        Case Is = 5
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-May"
                                                                                                                                                                                                        Case Is = 6
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jun"
                                                                                                                                                                                                        Case Is = 7
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Jul"
                                                                                                                                                                                                        Case Is = 8
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Aug"
                                                                                                                                                                                                        Case Is = 9
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Sep"
                                                                                                                                                                                                        Case Is = 10
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Oct"
                                                                                                                                                                                                        Case Is = 11
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Nov"
                                                                                                                                                                                                        Case Is = 12
                                                                                                                                                                                                                                                contPeriodStart = Microsoft.VisualBasic.Right(CDate(sdate).Day.ToString, 2) & "-Dec"
                                                                                                                                                                                                        Case Else

                                                                                                                                                                End Select



                                                                                                                                                                Select Case CDate(DateTime.Parse(edate).ToString("yyyy-MM-dd")).Month

                                                                                                                                                                                                        Case Is = 1
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jan"
                                                                                                                                                                                                        Case Is = 2
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Feb"
                                                                                                                                                                                                        Case Is = 3
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Mar"
                                                                                                                                                                                                        Case Is = 4
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Apr"
                                                                                                                                                                                                        Case Is = 5
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-May"
                                                                                                                                                                                                        Case Is = 6
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jun"
                                                                                                                                                                                                        Case Is = 7
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Jul"
                                                                                                                                                                                                        Case Is = 8
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Aug"
                                                                                                                                                                                                        Case Is = 9
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Sep"
                                                                                                                                                                                                        Case Is = 10
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Oct"
                                                                                                                                                                                                        Case Is = 11
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Nov"
                                                                                                                                                                                                        Case Is = 12
                                                                                                                                                                                                                                                contPeriodEnd = Microsoft.VisualBasic.Right(CDate(edate).Day.ToString, 2) & "-Dec"
                                                                                                                                                                                                        Case Else

                                                                                                                                                                End Select

                                                                                                                                                                If dtUser.Rows(0).Item("FundID").ToString = "2" Then

                                                                                                                                                                                                        msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Payments within quarter: N(" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & ") CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"


                                                                                                                                                                Else

                                                                                                                                                                                                        msg = msg & " for the period " & contPeriodStart & " - " & contPeriodEnd & " : Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"



                                                                                                                                                                End If

                                 If CDbl(dtUser.Rows(0).Item("ClosingBalance")) < 100 Then
                                        msg = "Customer Exited"
                                        insertPINQuarterlySMSBack(recordID, pin, msg)
                                           Else
                                        insertPINQuarterlySMSBack(recordID, pin, msg)
                                 End If


                                                                                                                        Else

                                                                                                                        End If

                                                                                                                        'Return ds
                                                                                                                        conn.Close()
                                                                                Catch ex As Exception

                                                                                                                        MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

                                                                                End Try

                                        End Sub










Private Sub frmQuarterSMS_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
                    If UDept = "CSD" Then

                              Me.btnSendSMS.Enabled = True

                    End If
End Sub
End Class