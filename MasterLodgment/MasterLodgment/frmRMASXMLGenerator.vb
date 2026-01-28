Imports System.Xml
Imports System.Text
Imports System.IO
Public Class frmRMASXMLGenerator

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click

        Dim pReport As New returns
        Dim rheader As New returnHeader
        Dim rBody As New returnBody
        Dim rBodyScheme As New returnBodyScheme
        Dim rbodyDataItems As New returnBodySchemeData

        Dim aryData As New ArrayList
        Dim myy As New ArrayList
        Dim myComm As New SqlClient.SqlCommand
        Dim d_ate As Date = DateTime.Now
        Dim conn As New SqlClient.SqlConnection

        ' Try

        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=RMAS;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        Dim rtotalTemolument, rtotalAright, rtotalMwithdrawal, rtotalLumpSum, rtotalRSAbalance As Double
        cmdUser = conn.CreateCommand

        cmdUser.CommandText = "select * from tblRetirement "
        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "tblRetirement")
        dtUser = dsUser.Tables("tblRetirement")

        Do While i < dtUser.Rows.Count
            rbodyDataItems = New returnBodySchemeData
            rbodyDataItems.serialno = i + 1
            rbodyDataItems.pin = dtUser.Rows(i).Item("PIN").ToString
            rbodyDataItems.employercode = dtUser.Rows(i).Item("EmployerCode").ToString
            rbodyDataItems.gender = dtUser.Rows(i).Item("Gender").ToString
            rbodyDataItems.accruedright = dtUser.Rows(i).Item("Aright")
            rbodyDataItems.annualtotalemolument = dtUser.Rows(i).Item("Temolument")
            rbodyDataItems.birthdate = dtUser.Rows(i).Item("DOB")
            rbodyDataItems.monthlyprogrameddrawndown = dtUser.Rows(i).Item("Mwithdrawal")
            rbodyDataItems.recommendedlumpsum = dtUser.Rows(i).Item("LumpSum").ToString
            rbodyDataItems.retirementage = dtUser.Rows(i).Item("Age").ToString
            rbodyDataItems.retirementdate = dtUser.Rows(i).Item("dteRetire")
            rbodyDataItems.retirementground = dtUser.Rows(i).Item("Rground")
            rbodyDataItems.rsabalance = dtUser.Rows(i).Item("RSAbalance")
            rtotalRSAbalance = rtotalRSAbalance + dtUser.Rows(i).Item("RSAbalance")
            rtotalTemolument = rtotalTemolument + dtUser.Rows(i).Item("Temolument")
            rtotalAright = rtotalAright + dtUser.Rows(i).Item("Aright")
            rtotalMwithdrawal = rtotalMwithdrawal + dtUser.Rows(i).Item("Mwithdrawal")
            rtotalLumpSum = rtotalLumpSum + dtUser.Rows(i).Item("LumpSum")

            If i = dtUser.Rows.Count Then

                rbodyDataItems = New returnBodySchemeData
                rbodyDataItems.serialno = "T9999"
                rbodyDataItems.pin = dtUser.Rows(i).Item("PIN").ToString
                rbodyDataItems.employercode = dtUser.Rows(i).Item("EmployerCode").ToString
                rbodyDataItems.gender = dtUser.Rows(i).Item("Gender").ToString
                rbodyDataItems.birthdate = dtUser.Rows(i).Item("DOB")
                rbodyDataItems.retirementage = dtUser.Rows(i).Item("Age").ToString
                rbodyDataItems.retirementdate = dtUser.Rows(i).Item("dteRetire")
                rbodyDataItems.retirementground = dtUser.Rows(i).Item("Rground")

                rbodyDataItems.rsabalance = rtotalRSAbalance
                rbodyDataItems.annualtotalemolument = rtotalTemolument
                rbodyDataItems.accruedright = rtotalAright
                rbodyDataItems.monthlyprogrameddrawndown = rtotalMwithdrawal
                rbodyDataItems.recommendedlumpsum = rtotalLumpSum


            End If
            aryData.Add(rbodyDataItems)
            i = i + 1

            '  rbodyData(rbodyDataItems)

        Loop

        rbodyDataItems = New returnBodySchemeData
        rbodyDataItems.serialno = "T9999"
        rbodyDataItems.pin = dtUser.Rows(i - 1).Item("PIN").ToString
        rbodyDataItems.employercode = dtUser.Rows(i - 1).Item("EmployerCode").ToString
        rbodyDataItems.gender = dtUser.Rows(i - 1).Item("Gender").ToString
        rbodyDataItems.birthdate = dtUser.Rows(i - 1).Item("DOB")
        rbodyDataItems.retirementage = dtUser.Rows(i - 1).Item("Age").ToString
        rbodyDataItems.retirementdate = dtUser.Rows(i - 1).Item("dteRetire")
        rbodyDataItems.retirementground = dtUser.Rows(i - 1).Item("Rground")

        rbodyDataItems.rsabalance = rtotalRSAbalance
        rbodyDataItems.annualtotalemolument = rtotalTemolument
        rbodyDataItems.accruedright = rtotalAright
        rbodyDataItems.monthlyprogrameddrawndown = rtotalMwithdrawal
        rbodyDataItems.recommendedlumpsum = rtotalLumpSum

        aryData.Add(rbodyDataItems)



        conn.Close()

        Dim rbodyData(0 To aryData.Count - 1) As returnBodySchemeData

        i = 0

        Do While i < aryData.Count
            rbodyData(i) = aryData(i)
            i = i + 1
        Loop

        rBodyScheme.code = "023"
        rBodyScheme.data = rbodyData


        Dim myrbodyScheme() As returnBodyScheme
        ReDim myrbodyScheme(0)
        myrbodyScheme(0) = rBodyScheme




        rBody.scheme = myrbodyScheme





        rheader.asatdate = "2012-05-06"
        rheader.operatorcode = "023"
        rheader.returncode = "PFAAWBR100"
        rheader.returndesc = "Request for Approval to Access Retirement Benefits"

        '''''''''''''''''''''''''''
        '''''Working Code''''''''''
        '''''''''''''''''''''''''''

        'Dim myrheader(0) As returnHeader
        'Dim myrbody(0) As returnBody
        'myrheader(0) = rheader
        'myrbody(0) = rBody
        'pReport.rheader = myrheader
        'pReport.rbody = myrbody

        '''''''''''''''''''''''''''
        '''''''''''''''''''''''''''
        '''''''''''''''''''''''''''



        Dim myritem(0 To 1) As Object
        myritem(0) = rheader
        myritem(1) = rBody
        pReport.Items = myritem



        Dim serializer As Xml.Serialization.XmlSerializer = New Xml.Serialization.XmlSerializer(GetType(returns))
        'Dim serializer As New Xml.Serialization.XmlSerializer(GetType(returns), New Type() {GetType(returnBodyScheme)})
        'Dim file As String = Environment.CurrentDirectory & "\Invoice.xml"
        Dim file As String = "C:\Data\PFAAWBR100.xml"
        Dim writer As New IO.StreamWriter(file)
        serializer.Serialize(writer, pReport)
        writer.Close()

        'Dim data As String = "", fname As String = ""
        'data = GetFileText("C:\Data\PFAAWBR100.xml", 0)
        'fname = "C:\Data\PFAAWBR100.xml"
        'Dim aryfile As Array = fname.Split("\")
        'Array.Reverse(aryfile)
        'fileName = aryfile(0)
        'i = aryfile.Length - 1

        '      My.Computer.FileSystem.WriteAllText("C:\temp\MLunAssignedLodgmentBTW2AND4_" & ddate.Date & ".csv", Str.ToString, False)

        'My.Computer.FileSystem.DeleteFile(fname)
        'My.Computer.FileSystem.WriteAllText(fname, data.ToString, False)


        MessageBox.Show("Serialized invoice to: " & file)





        'Catch ex As Exception
        '    MsgBox("" & ex.InnerException.Message)
        'End Try

    End Sub


    Function GetFileText(ByVal name As String, ByVal fund As Integer) As String
        Dim a As New StringBuilder
        Dim strFirst As String = ""
        Dim strSecond As String = ""
        Dim EntireFile As String
        '  Dim oFile As System.IO.File
        Dim oRead As System.IO.StreamReader
        If System.IO.File.Exists(name) Then
            oRead = File.OpenText(name)
            EntireFile = oRead.ReadToEnd()
            If fund = 1 Then

                strFirst = EntireFile.Replace("<returns xmlns:xsi=""""http://www.w3.org/2001/XMLSchema-instance"""" xmlns:xsd=""""http://www.w3.org/2001/XMLSchema"""">", "<SCHEME_CODE>300</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>LEADWAY PENSURE PFA LTD</SCHEME_NAME>", "<SCHEME_NAME>Retirees Fund</SCHEME_NAME>")
            ElseIf fund = 0 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>023</SCHEME_CODE>", "<SCHEME_CODE>409</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>WEST AFRICA POST. (WAP)</SCHEME_NAME>", "<SCHEME_NAME>West African Postgraduate College</SCHEME_NAME>")
            ElseIf fund = 2 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>023</SCHEME_CODE>", "<SCHEME_CODE>106</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>Central Bank Fund</SCHEME_NAME>", "<SCHEME_NAME>Central Bank of Nigeria Staff Pension Fund</SCHEME_NAME>")

            ElseIf fund = 3 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>023</SCHEME_CODE>", "<SCHEME_CODE>350</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>LEADWAY PENSURE PFA LTD</SCHEME_NAME>", "<SCHEME_NAME>TRANSITIONAL RETIREMENT SAVINGS ACCOUNT</SCHEME_NAME>")

            End If
            oRead.Dispose()
            oRead.Close()
        End If

        Return strSecond

    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        '    Dim pReport As New returns
        '    Dim rheader As New returnHeader
        '    Dim rBody As New returnBody
        '    Dim rBodyScheme As New returnBodyScheme
        '    Dim rbodyDataItems As New returnBodySchemeData

        '    rheader.operatorcode1 = "023"
        '    rheader.asatdate1 = CDate(Now.Date)
        '    rheader.operatorcode1 = "023"
        '    rheader.returncode1 = "PFAAWBR200"
        '    rheader.returndesc1 = "Request for Payment of NSITF Contribution to Existing Retirees"

        '    Dim aryData As New ArrayList
        '    Dim myy As New ArrayList
        '    Dim myComm As New SqlClient.SqlCommand
        '    Dim d_ate As Date = DateTime.Now
        '    Dim conn As New SqlClient.SqlConnection

        '    Try

        '        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=RMAS;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        '        conn.Open()
        '        Dim cmdUser As New SqlClient.SqlCommand
        '        Dim daUser As New SqlClient.SqlDataAdapter
        '        Dim dsUser As New DataSet
        '        Dim dtUser As New DataTable
        '        Dim i As Integer = 0
        '        Dim rtotalTemolument, rtotalAright, rtotalunderpra, rtotaltorsa, rtotalfromrsa As Double
        '        cmdUser = conn.CreateCommand

        '        cmdUser.CommandText = "select * from tblPFAAWBR200"
        '        daUser.SelectCommand = cmdUser
        '        daUser.Fill(dsUser, "PFAAWBR200")
        '        dtUser = dsUser.Tables("PFAAWBR200")

        '        Do While i < dtUser.Rows.Count
        '            rbodyDataItems = New returnBodySchemeData
        '            rbodyDataItems.serialno1 = i + 1
        '            rbodyDataItems.pin1 = dtUser.Rows(i).Item("PIN").ToString
        '            rbodyDataItems.employercode1 = dtUser.Rows(i).Item("EmployerCode").ToString
        '            rbodyDataItems.retirementdate1 = dtUser.Rows(i).Item("DOB")
        '            rbodyDataItems.initialamountpaidunderpra = dtUser.Rows(i).Item("DOB")
        '            rbodyDataItems.amountrecievednsitftorsa = dtUser.Rows(i).Item("DOB")
        '            rbodyDataItems.amountrequestedundernsitffromrsa = dtUser.Rows(i).Item("DOB")



        '            rtotalunderpra = rtotalunderpra + dtUser.Rows(i).Item("RSAbalance")
        '            rtotaltorsa = rtotaltorsa + dtUser.Rows(i).Item("Temolument")
        '            rtotalfromrsa = rtotalfromrsa + dtUser.Rows(i).Item("Aright")


        '            If i = dtUser.Rows.Count Then

        '                rbodyDataItems = New returnBodySchemeData
        '                rbodyDataItems.serialno = "T9999"
        '                rbodyDataItems.pin = dtUser.Rows(i).Item("PIN").ToString
        '                rbodyDataItems.employercode = dtUser.Rows(i).Item("EmployerCode").ToString
        '                rbodyDataItems.gender = dtUser.Rows(i).Item("Gender").ToString
        '                rbodyDataItems.birthdate = dtUser.Rows(i).Item("DOB")
        '                rbodyDataItems.retirementage = dtUser.Rows(i).Item("Age").ToString
        '                rbodyDataItems.retirementdate = dtUser.Rows(i).Item("dteRetire")
        '                rbodyDataItems.retirementground = dtUser.Rows(i).Item("Rground")

        '                rbodyDataItems.rsabalance = rtotalRSAbalance
        '                rbodyDataItems.annualtotalemolument = rtotalTemolument
        '                rbodyDataItems.accruedright = rtotalAright
        '                rbodyDataItems.monthlyprogrameddrawndown = rtotalMwithdrawal
        '                rbodyDataItems.recommendedlumpsum = rtotalLumpSum


        '            End If
        '            aryData.Add(rbodyDataItems)
        '            i = i + 1

        '            '  rbodyData(rbodyDataItems)

        '        Loop






    End Sub
End Class