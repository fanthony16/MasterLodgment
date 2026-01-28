Imports System.IO
Imports Microsoft.Office.Interop
Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmPaymentOrderPrinter
    Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient"
    Dim fileName As String, strFilePath As String, sn As String, fullName As String, PIN As String, Amount As Double, bankName As String, accNumber As String
    Public LedgerID As Integer = 0
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Private Sub frmPaymentOrderPrinter_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

   
    Private Sub getCVSTotal(ByVal path As String, ByVal file As String)
        Dim CSVtotal As Double
        Dim sConnectionString As String
        Try

            'sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
            '                   "Data Source=" & path & ";" & _
            '                   "Extended Properties=""text;HDR=NO;FMT=Delimited""")

            sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
                                           "Data Source=" & path & ";" & _
                                           "Extended Properties=""text;HDR=NO;FMT=Delimited(|)""")

            Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
            objConn.Open()
            Dim t As String = Me.txtfileName.Text
            Dim u As String = File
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
                    sn = dr(n).Item(0)
                    fullName = dr(n).Item(1)
                    PIN = dr(n).Item(2)
                    Amount = dr(n).Item(3)
                    bankName = dr(n).Item(4)
                    accNumber = dr(n).Item(5)
                    
                    ' CSVtotal = CSVtotal + dr(n).Item(21 - m)
                    m = m + q
                Loop
                m = 0
                n = n + 1
            Loop
            '  Me.lblCSVEmpName.Text = dr(0).Item(7)
            objConn.Close()
            'Return CSVtotal
        Catch Ex As Exception
            MsgBox("" & Ex.Message)

        Finally

        End Try

    End Sub

    Private Function getUnitPrice(ByVal unitDate As Date) As Double
        Dim unitPrice As Double
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()
        command.CommandText = "select numBidPrice from tblUnitPrices where day(dtedate) = '" & CDate(Me.txtStartDate.Text).Day & "' and month(dtedate) = '" & CDate(Me.txtStartDate.Text).Month & "' and year(dtedate) = '" & CDate(Me.txtStartDate.Text).Year & "'"

        command.CommandType = CommandType.Text
        command.Connection = conn
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "tblUnitPrices")
        dtUser = dsUser.Tables("tblUnitPrices")
        unitPrice = dtUser.Rows(0).Item("numBidPrice")
        conn.Close()
        Return unitPrice

    End Function
    Private Function getUnitBalance(ByVal pin As String) As Double
        Dim netPIN As Double
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()
        command.CommandText = "select sum(isnull(numProductUnits,0)) as NetPIN from tblAccounts,  memberinformationview b where fkiMemberID = pkimemberid and fkiLedgerID in (1010,2000) and fkiDescriptionID in (8,40,43,240) and b.fkiclientparentid = 27 and txtidno = '" & pin & "'"
        command.CommandType = CommandType.Text
        command.Connection = conn
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "MemberInformationView")
        dtUser = dsUser.Tables("MemberInformationView")
        netPIN = dtUser.Rows(0).Item("NetPIN")
        conn.Close()
        Return netPIN

    End Function

    Private Sub getPINs(ByVal path As String, ByVal myfile As String) 'As ArrayList

        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "LAG_LPC_IT_06"
        db.UserName = "sa"
        db.Password = "fanthony16.."
        conn = db.con
        conn.Open()

        Dim monthName As String = "", i As Integer = 1
        Dim monthyear As New ArrayList
        monthyear.Clear()
        Dim month As Integer = CDate(Me.txtStartDate.Text).Date.Month
        Dim year As String = (CDate(Me.txtStartDate.Text).Date.Year.ToString).Substring(2, 2)

        Do While i <= 12


            Select Case month
                Case Is = "1"
                    monthName = "Jan " & year
                    monthyear.Add(monthName)
                Case Is = "2"
                    monthName = "Feb " & year
                    monthyear.Add(monthName)
                Case Is = "3"
                    monthName = "Mar " & year
                    monthyear.Add(monthName)
                Case Is = "4"
                    monthName = "Apr " & year
                    monthyear.Add(monthName)
                Case Is = "5"
                    monthName = "May " & year
                    monthyear.Add(monthName)
                Case Is = "6"
                    monthName = "Jun " & year
                    monthyear.Add(monthName)
                Case Is = "7"
                    monthName = "Jul " & year
                    monthyear.Add(monthName)
                Case Is = "8"
                    monthName = "Aug " & year
                    monthyear.Add(monthName)
                Case Is = "9"
                    monthName = "Sep " & year
                    monthyear.Add(monthName)
                Case Is = "10"
                    monthName = "Oct " & year
                    monthyear.Add(monthName)
                Case Is = "11"
                    monthName = "Nov " & year
                    monthyear.Add(monthName)
                Case Is = "12"
                    monthName = "Dec " & year
                    monthyear.Add(monthName)
            End Select



            If month = 12 Then
                month = 1
                year = (CInt(year) + 1).ToString
            Else
                month = month + 1
            End If



            i = i + 1
        Loop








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
            strline = strlines(0).Split("|")
            num_cols = UBound(strline)
            ReDim strarray(num_rows, num_cols)

            ' Copy the data into the array.
            For x = 0 To num_rows
                strline = strlines(x).Split("|")


                For y = 0 To num_cols

                    If strline.Length = y Then
                        MsgBox("CSV File is not well formatted", MsgBoxStyle.Information)
                        pinarray.Clear()
                        ' Return pinarray
                    Else
                    End If
                    strarray(x, y) = strline(y)

                    If y = num_cols Then





                        Dim balance As Double
                        sn = strline(0)
                        fullName = strline(1)
                        PIN = strline(2)
                        Amount = strline(3)
                        bankName = strline(4)
                        accNumber = strline(5)

                        balance = Me.getUnitBalance(PIN) * Me.getUnitPrice(CDate(Me.txtStartDate.Text))
                        command.CommandText = "insert into tmp_Standing_Order (FullName,PIN,Amount,BankName,BankAccountNo,Month1,Month2,Month3,Month4,Month5,Month6,Month7,Month8,Month9,Month10,Month11,Month12,Balance,dteDate) VALUES ('" & fullName & "','" & PIN & "','" & Amount & "','" & bankName & "','" & accNumber & "','" & monthyear.Item(0) & "','" & monthyear.Item(1) & "','" & monthyear.Item(2) & "','" & monthyear.Item(3) & "','" & monthyear.Item(4) & "','" & monthyear.Item(5) & "','" & monthyear.Item(6) & "','" & monthyear.Item(7) & "','" & monthyear.Item(8) & "','" & monthyear.Item(9) & "','" & monthyear.Item(10) & "','" & monthyear.Item(11) & "','" & balance & "', '" & CDate(Me.txtStartDate.Text) & "')"



                        command.CommandType = CommandType.Text
                        command.Connection = conn
                        command.ExecuteNonQuery()
                        MsgBox("Inserted..." & sn & " " & fullName & " " & PIN)




                    Else
                    End If




                Next
            Next
            x = 0
            Do While x < num_rows
                pinarray.Add(strarray(x, 0))
                x = x + 1
            Loop



            '  Return pinarray


        End If

    End Sub


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim monthName As String = "", i As Integer = 1
        Dim monthyear As New ArrayList
        monthyear.Clear()
        Dim month As Integer = CDate(Me.txtStartDate.Text).Date.Month
        Dim year As String = (CDate(Me.txtStartDate.Text).Date.Year.ToString).Substring(2, 2)

        Do While i <= 12


            Select Case month
                Case Is = "1"
                    monthName = "Jan '" & year
                    monthyear.Add(monthName)
                Case Is = "2"
                    monthName = "Feb '" & year
                    monthyear.Add(monthName)
                Case Is = "3"
                    monthName = "Mar '" & year
                    monthyear.Add(monthName)
                Case Is = "4"
                    monthName = "Apr '" & year
                    monthyear.Add(monthName)
                Case Is = "5"
                    monthName = "May '" & year
                    monthyear.Add(monthName)
                Case Is = "6"
                    monthName = "Jun '" & year
                    monthyear.Add(monthName)
                Case Is = "7"
                    monthName = "Jul '" & year
                    monthyear.Add(monthName)
                Case Is = "8"
                    monthName = "Aug '" & year
                    monthyear.Add(monthName)
                Case Is = "9"
                    monthName = "Sep '" & year
                    monthyear.Add(monthName)
                Case Is = "10"
                    monthName = "Oct '" & year
                    monthyear.Add(monthName)
                Case Is = "11"
                    monthName = "Nov '" & year
                    monthyear.Add(monthName)
                Case Is = "12"
                    monthName = "Dec '" & year
                    monthyear.Add(monthName)
            End Select



            If month = 12 Then
                month = 1
                year = (CInt(year) + 1).ToString
            Else
                month = month + 1
            End If

            ' MsgBox("" & monthName)

            i = i + 1
        Loop

        i = 0
        Do While i < monthyear.Count

            MsgBox("" & monthyear(i))

            i = i + 1
        Loop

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
        '  getCVSTotal(strFilePath, fileName)
        getPINs(strFilePath, fileName)

    End Sub

    Private Sub btn2Printer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn2Printer.Click

        Dim unitPrice As Double
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0
        db.DatabaseName = "RiskCo"
        db.ServerName = "LAG_LPC_IT_06"
        db.UserName = "sa"
        db.Password = "fanthony16.."
        conn = db.con
        conn.Open()
        command.CommandText = "select SN,FullName from tmp_Standing_Order"

        command.CommandType = CommandType.Text
        command.Connection = conn
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "tmp_Standing_Order")
        dtUser = dsUser.Tables("tmp_Standing_Order")
        unitPrice = dtUser.Rows(0).Item("SN")
        conn.Close()

        Do While i < dtUser.Rows.Count

            fileToPrint(dtUser.Rows(i).Item("SN"), dtUser.Rows(i).Item("FullName"))

            i = i + 1
        Loop

        ''''''''''''''''''''''''''''''''''
        '''''auto sending to printer''''''
        ''''''''''''''''''''''''''''''''''

        'Dim ireport As New StandingOrder
        'ireport.SetDatabaseLogon("sa", "fanthony16..")
        'Dim crParameterDiscreteValue As New ParameterDiscreteValue
        'Dim crParameterFieldDefinitions As ParameterFieldDefinitions
        'Dim crParameterFieldLocation As ParameterFieldDefinition
        'Dim crParameterValues As New ParameterValues
        'ireport.Refresh()
        'crParameterFieldDefinitions = ireport.DataDefinition.ParameterFields
        'crParameterFieldLocation = crParameterFieldDefinitions.Item("@SerialNumber")
        'crParameterValues = crParameterFieldLocation.CurrentValues
        'crParameterDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
        'crParameterDiscreteValue.Value = 1
        'crParameterValues.Add(crParameterDiscreteValue)
        'crParameterFieldLocation.ApplyCurrentValues(crParameterValues)

        ''''''''''''''''''''''''''''''''''''''''''''''
        ''''''exporting report to PDF Document''''''''
        ''''''''''''''''''''''''''''''''''''''''''''''

        ' ireport.ExportToDisk(ExportFormatType.PortableDocFormat, "c:\tryyy.pdf")



        '' '' ''ireport.PrintOptions.PrinterName = ""
        '' '' ''ireport.PrintToPrinter(1, False, 0, 0)



    End Sub

    Private Sub fileToPrint(ByVal id As Integer, ByVal filename As String)

        Dim ireport As New StandingOrder
        ireport.SetDatabaseLogon("sa", "fanthony16..")
        Dim crParameterDiscreteValue As New ParameterDiscreteValue
        Dim crParameterFieldDefinitions As ParameterFieldDefinitions
        Dim crParameterFieldLocation As ParameterFieldDefinition
        Dim crParameterValues As New ParameterValues
        ireport.Refresh()

        crParameterFieldDefinitions = ireport.DataDefinition.ParameterFields
        crParameterFieldLocation = crParameterFieldDefinitions.Item("@SerialNumber")
        crParameterValues = crParameterFieldLocation.CurrentValues
        crParameterDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
        crParameterDiscreteValue.Value = id
        crParameterValues.Add(crParameterDiscreteValue)
        crParameterFieldLocation.ApplyCurrentValues(crParameterValues)


        ''''''''''''''''''''''''''''''''''''''''''''''
        ''''''exporting report to PDF Document''''''''
        ''''''''''''''''''''''''''''''''''''''''''''''

        ireport.ExportToDisk(ExportFormatType.PortableDocFormat, "c:\" & filename & ".pdf")




    End Sub
End Class