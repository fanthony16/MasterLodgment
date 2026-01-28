Imports System.IO
Public Class Form7

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim connectionString As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=RMAS;User ID=ibs;Pwd=vaug"
        Using connection As New SqlClient.SqlConnection(connectionString)
            connection.Open()

            ' Start a local transaction.
            Dim sqlTran As SqlClient.SqlTransaction = connection.BeginTransaction()

            ' Enlist a command in the current transaction.
            Dim command As SqlClient.SqlCommand = connection.CreateCommand()
            command.Transaction = sqlTran

            Try
                ' Execute two separate commands.
                command.CommandText = _
                  "INSERT INTO ScrapReason(Name) VALUES('Wrong size')"
                command.ExecuteNonQuery()
                command.CommandText = _
                  "INSERT INTO ScrapReason(Name) VALUES('Wrong color')"
                command.ExecuteNonQuery()

                ' Commit the transaction
                sqlTran.Commit()
                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                ' Handle the exception if the transaction fails to commit.
                Console.WriteLine(ex.Message)

                Try
                    ' Attempt to roll back the transaction.
                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    Console.WriteLine(exRollback.Message)
                End Try
            End Try
        End Using


    End Sub



    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click


        Dim i As Object
        i = "+"

        MsgBox("" & (2 & i & 2).ToString)

    End Sub

    Private Sub Form7_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'GetData("")






    End Sub


    Private Sub GetData(ByVal selectCommand As String)


        Dim sql As String = ""
        Dim ttotal As Double = 0
        ' Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        '  Dim i As Integer
        cmdUser = conn.CreateCommand
        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select top 10 id_journaldetail,balance,processed_fund,oustanding from contributioncontrol  ", conn)
        myCommand.CommandType = CommandType.Text
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "LogdeProcessedDetaill")
        dtUser = dsUser.Tables("LogdeProcessedDetaill")
        'DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")

        'Me.daUser.Fill(table)
        '  Me.BindingSource1.DataSource = dtUser
        DataGridView1.DataSource = dtUser
        ' Resize the DataGridView columns to fit the newly loaded content.
        Me.DataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader)

        Dim aCol24 As New DataGridViewButtonColumn
        Dim aCol25 As New DataGridTextBoxColumn
        DataGridView1.Columns.Add(aCol24)
        aCol24.HeaderText = "Click Data"
        aCol24.Text = "Click Here"
        ' aCol24.Name = "aCol24"
        aCol24.UseColumnTextForButtonValue = True



        'With aCol0
        '    .MappingName = "ID_JournalDetail"
        '    .HeaderText = "Logdment ID"
        'End With
        'With aCol1
        '    .MappingName = "Description"
        '    .HeaderText = "Description"
        '    .Width = 100
        '    .Alignment = HorizontalAlignment.Left
        'End With
        '   MsgBox("Enter")




    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        If e.ColumnIndex = 4 Then



            MsgBox("" & Me.DataGridView1.Rows(e.RowIndex).Cells(0).Value)

        Else

        End If

    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick




    End Sub

    Private Sub DataGridView1_CellFormatting(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting

        If e.ColumnIndex = 0 And e.RowIndex = 0 Then

            e.CellStyle.ForeColor = Color.Coral
            '            Me.DataGridView1.Rows(0).s()

        End If

    End Sub
    Private Sub test()

        DataGridView1.Rows.Clear()
        DataGridView1.ColumnCount = 3
        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Gray

        DataGridView1.Columns(0).Name = "Product ID"

        DataGridView1.Columns(1).Name = "Product Name"

        DataGridView1.Columns(2).Name = "Product_Price"
        Dim row As String() = New String() {"1", "Product 1", "1000"}

        DataGridView1.Rows.Add(row)

        row = New String() {"2", "Product 2", "2000"}

        DataGridView1.Rows.Add(row)

        row = New String() {"3", "Product 3", "3000"}

        DataGridView1.Rows.Add(row)

        row = New String() {"4", "Product 4", "4000"}

        DataGridView1.Rows.Add(row)


        Dim cmb As New DataGridViewComboBoxColumn()
        cmb.HeaderText = "Select Data"

        cmb.Name = "cmb"

        cmb.MaxDropDownItems = 4

        cmb.Items.Add("True")

        cmb.Items.Add("False")

        DataGridView1.Columns.Add(cmb)



    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        'test()

        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        Dim d_ate As DateTime = CDate("2013/02/20")
        'Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        'myConnection.Open()

        Try


            'Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            'Dim dtUser As New DataTable
            'catDA.SelectCommand = New SqlClient.SqlCommand("update tblMLUpdate set IsNotificationSent = 1 where year(dteEffectiveDate) = '" & d_ate.Year & "' and month(dteEffectiveDate) = '" & d_ate.Month & "' and day(dteEffectiveDate) = '" & d_ate.Day & "'", myConnection)
            ''catDA.SelectCommand.CommandType = CommandType.Text
            'catDA.UpdateCommand.CommandType = CommandType.Text

            'Dim catDS As DataSet = New DataSet()

            'catDA.Fill(catDS, "contributioncontrol")
            'catDA.Update(catDS)
            'myConnection.Close()


            Dim con As New SqlClient.SqlConnection
            con.ConnectionString = cont_string
            con.Open()
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_updateIsNotification", con)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add("@date", SqlDbType.DateTime)
            myCommand.Parameters("@date").Value = d_ate

            myCommand.ExecuteNonQuery()

            con.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        Dim myTime As DateTime = Now
        Dim bbString As String
        '  bbString = Mid(myTime.ToString, 1, 10) & " 23:30:00"
        bbString = Mid(myTime.ToString, 1, 10) & " 23:30:00"

        MsgBox("" & bbString)



        Dim difference As System.TimeSpan = DateTime.Now.Subtract(bbString)
        If difference.TotalSeconds > 0 And difference.TotalSeconds < 1800 Then

            MsgBox("bstring : " & bbString & "  Now :" & Now & "  " & difference.TotalSeconds)

        Else

        End If

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim myTime As DateTime = Now
        Dim bbString As String

        bbString = Mid(myTime.ToString, 1, 10) '& " 23:30:00"

        MsgBox("" & bbString)

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
      '  MsgBox("" & Me.RichTextBox1.Lines(2))

'MsgBox("" & CStr(Now.Date)).ToString.Replace("/", "")
MsgBox("" & (Now.Date).ToString("yyyy-MM-dd").Replace("-", ""))

        '        MsgBox("" & RichTextBox1.Lines.Length.ToString)
        '        RichTextBox1.SelectionStart(RichTextBox1.GetFirstCharIndexFromLine)

        'Dim i As String


        ' i = RichTextBox1.SelectionStart(1)

    End Sub

Private Sub insertPINQuarterlySMS(ByVal recordID As Integer, ByVal pin As String, ByVal msg As String)
          Try

            Dim cont_string_sms As String = "data Source=enpowertest;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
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
                command.CommandText = "update tblTempSMSLog set txtMessage =  '" & msg & "' where txtPIN = '" & pin & "' and intID = '" & recordID & "'"
                command.CommandTimeout = 3000
                command.ExecuteNonQuery()

          conn.Close()

          Catch ex As Exception

          End Try
End Sub

Private Sub getPIN()
          Try


          Dim cont_string_sms As String = "data Source=enpowertest;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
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

generateSMS(CInt(dtUser.Rows(i).Item("intID")), dtUser.Rows(i).Item("txtPIN"), dtUser.Rows(i).Item("txtPreMessage"), CDate(dtUser.Rows(i).Item("dteStartDate")), CDate(dtUser.Rows(i).Item("dteEndDate")))

i = i + 1

Loop

          conn.Close()
          Catch ex As Exception
MsgBox("" & ex.Message)


          End Try
End Sub

Private Function generateSMS(ByVal recordID As Integer, ByVal pin As String, ByVal msg As String, ByVal sdate As Date, ByVal edate As Date) As DataSet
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

               ' command.CommandText = "select Mobile,rsapin,isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) as [BroughtForward],isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) [Contribution],isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) as [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"


                command.CommandText = "select a.FundID,Mobile,rsapin,case when a.FundID = 2 then isnull((select dbo.udfGetBalanceByDate(a.RSAPIN ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0)  else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "')),0) end as [BroughtForward],case when a.FundID = 2 then isnull((select sum(gross) from Payments where Employeeid = a.EmployeeID and IsReversed = 0  and IsConfirmed = 1  and isArchived = 0  and valuedate between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) else isnull((select sum(GrossAmount) from contributions where EmployeeID = a.EmployeeID and cast(DateCreated as date) between '" & DateTime.Parse(sdate).ToString("yyyy-MM-dd") & "' and '" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "'),0) end as [Contribution],case when a.FundID = 2 then isnull((select dbo.udfGetBalanceByDate(a.RSAPIN ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) else isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'" & DateTime.Parse(edate).ToString("yyyy-MM-dd") & "')),0) end as  [ClosingBalance] from Employee a where rsapin = '" & LTrim(RTrim(pin.Replace("\r\n", ""))) & "' and isnull(Mobile,'')<>''"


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

             msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Payments within quarter: N(" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & ") CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"


                       Else

             'msg = msg & " OpenBal as at " & contPeriodStart & " : N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("BroughtForward"))) & " Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"

'for the period  1-Jul – 30 Sep: 
 msg = msg & " for the period " & contPeriodStart & " - " & contPeriodEnd & " : Contributions within quarter: N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("Contribution"))) & " CloseBal as at " & contPeriodEnd & ": N" & String.Format("{0:n}", CDbl(dtUser.Rows(0).Item("ClosingBalance"))) & "    TEL:012800850"



             End If

insertPINQuarterlySMS(recordID, pin, msg)

               ' newSNRow("txtMessage") = msg
               ' ds.Tables(0).Rows.Add(newSNRow)
                  Else

                End If

        Return ds

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Function




Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
Dim thrd As New System.Threading.Thread(AddressOf getPIN)
thrd.Start()


                    getPIN()
End Sub

  Protected Function getNewEnrollmentForm() As DataTable


        Dim myPCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection

        Dim mycon As New SqlClient.SqlConnection
        'mycon = db.getConnection("RSA_Form")

        Try

            Dim MyDataAdapter As SqlClient.SqlDataAdapter

            MyDataAdapter = New SqlClient.SqlDataAdapter("select top 1 * from pencom_standalone..Employee where  MEMBER_REG_NUM is null and Set_ID is not null and len(Set_ID) > 1 order by id desc ", mycon)
            'and NIN_Number = '26097850910'

            MyDataAdapter.SelectCommand.CommandType = CommandType.Text

            

            dsUser = New DataSet()
            MyDataAdapter.Fill(dsUser, "RSA_Forms")
            dtUser = dsUser.Tables("RSA_Forms")
            mycon.Close()



        Catch Ex As Exception
MessageBox.Show("")

         '  mgsbox("" & Ex.Message)

        Finally

        End Try
        Return dtUser
    End Function



Private Sub btnRegistrationXML_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRegistrationXML.Click

Dim contRequest As New ContributorRegistrationRequest
     Dim contRequestHeader As New ContributorRegistrationRequestHeader
     Dim contRequestContributorlst(0 To 1) As ContributorRegistrationRequestContributor
Dim contRequestContributor As New ContributorRegistrationRequestContributor
            '  ReDim contRequestContributor(0)
            Dim contRequestContributorPerson As New ContributorRegistrationRequestContributorPersonalData
            Dim contRequestContributorEmploymentRecord As New ContributorRegistrationRequestContributorEmploymentRecord
            Dim contRequestContributorNOK As New ContributorRegistrationRequestContributorNextOfKinDetail
            Dim contRequestContributorBiometric As New ContributorRegistrationRequestContributorBiometric
            Dim conRequestRequestCode As New ContributorRegistrationRequestHeaderRequestCode
            Dim aryData As New ArrayList
            Dim dtCustomer As New DataTable


 dtCustomer = getNewEnrollmentForm()



            contRequestHeader.pfaCode = "023"
            contRequestHeader.requestCode = conRequestRequestCode
            contRequest.header = contRequestHeader

            If dtCustomer.Rows.Count > 0 Then

                contRequestContributorPerson.bvn = dtCustomer.Rows(0).Item("intBVN").ToString
                contRequestContributorPerson.nin = dtCustomer.Rows(0).Item("NATIONAL_I_D_CARD_NUM").ToString
                contRequestContributorPerson.email = dtCustomer.Rows(0).Item("MEMBER_EMAIL").ToString

                contRequestContributorPerson.surname = dtCustomer.Rows(0).Item("MEMBER_LAST_NAME").ToString
                contRequestContributorPerson.firstName = dtCustomer.Rows(0).Item("MEMBER_FIRSTNAME").ToString
                contRequestContributorPerson.middleName = dtCustomer.Rows(0).Item("MEMBER_OTHER_NAMES").ToString


                If dtCustomer.Rows(0).Item("SEX").ToString = "M" Then
                    contRequestContributorPerson.gender = ContributorRegistrationRequestContributorPersonalDataGender.M
                ElseIf dtCustomer.Rows(0).Item("SEX").ToString = "F" Then
                    contRequestContributorPerson.gender = ContributorRegistrationRequestContributorPersonalDataGender.F
                End If


                contRequestContributorPerson.localGovernmentOfOriginCode = dtCustomer.Rows(0).Item("LGA").ToString()
                contRequestContributorPerson.maidenOrFormerName = ""


                If dtCustomer.Rows(0).Item("MARITAL_STAT").ToString = "MD" Then

                    contRequestContributorPerson.maritalStatus = ContributorRegistrationRequestContributorPersonalDataMaritalStatus.MD

                ElseIf dtCustomer.Rows(0).Item("MARITAL_STAT").ToString = "DV" Then

                    contRequestContributorPerson.maritalStatus = ContributorRegistrationRequestContributorPersonalDataMaritalStatus.DV

                ElseIf dtCustomer.Rows(0).Item("MARITAL_STAT").ToString = "SG" Then

                    contRequestContributorPerson.maritalStatus = ContributorRegistrationRequestContributorPersonalDataMaritalStatus.SG

                ElseIf dtCustomer.Rows(0).Item("MARITAL_STAT").ToString = "SP" Then

                    contRequestContributorPerson.maritalStatus = ContributorRegistrationRequestContributorPersonalDataMaritalStatus.SP

                ElseIf dtCustomer.Rows(0).Item("MARITAL_STAT").ToString = "WD" Then

                    contRequestContributorPerson.maritalStatus = ContributorRegistrationRequestContributorPersonalDataMaritalStatus.WD

                End If





                contRequestContributorPerson.nationality = dtCustomer.Rows(0).Item("NATIONALITY").ToString()

                If dtCustomer.Rows(0).Item("NATIONALITY").ToString() = "NG" Then
                    contRequestContributorPerson.nigeriaOrAbroad = ContributorRegistrationRequestContributorPersonalDataNigeriaOrAbroad.N
                Else
                    contRequestContributorPerson.nigeriaOrAbroad = ContributorRegistrationRequestContributorPersonalDataNigeriaOrAbroad.A
                End If

                contRequestContributorPerson.phoneNumber = dtCustomer.Rows(0).Item("mobileNo").ToString()
                contRequestContributorPerson.placeOfBirth = dtCustomer.Rows(0).Item("PLACE_OF_BIRTH").ToString()
                contRequestContributorPerson.poBox = dtCustomer.Rows(0).Item("txtPOBOX").ToString()
                contRequestContributorPerson.registrationType = ContributorRegistrationRequestContributorPersonalDataRegistrationType.N


                contRequestContributorPerson.residenceCountryCode = dtCustomer.Rows(0).Item("RESIDENT_COUNTRY_CODE").ToString()
                contRequestContributorPerson.residenceHouseNameOrNumber = dtCustomer.Rows(0).Item("ResidHouseNo").ToString()
                contRequestContributorPerson.residenceLocalGovernmentCode = dtCustomer.Rows(0).Item("RESID_LGA").ToString()
                contRequestContributorPerson.residenceStateCode = dtCustomer.Rows(0).Item("RA_State").ToString()
                contRequestContributorPerson.residenceStreetName = dtCustomer.Rows(0).Item("PRESENT_ADDRESS").ToString()
                contRequestContributorPerson.residenceTownCity = dtCustomer.Rows(0).Item("RA_Town").ToString()
                contRequestContributorPerson.residenceZipCode = dtCustomer.Rows(0).Item(" txtRESID_ZIPCODE").ToString()
                contRequestContributorPerson.stateOfOriginCode = dtCustomer.Rows(0).Item("STATE_OF_ORIGIN").ToString()
                contRequestContributorPerson.temporaryPin = ""


                If dtCustomer.Rows(0).Item("MEMBER_TITLE").ToString() = "Mr" Then
                    contRequestContributorPerson.title = ContributorRegistrationRequestContributorPersonalDataTitle.Mr
                ElseIf dtCustomer.Rows(0).Item("MEMBER_TITLE").ToString() = "Miss" Then
                    contRequestContributorPerson.title = ContributorRegistrationRequestContributorPersonalDataTitle.Miss
                ElseIf dtCustomer.Rows(0).Item("MEMBER_TITLE").ToString() = "Mrs" Then
                    contRequestContributorPerson.title = ContributorRegistrationRequestContributorPersonalDataTitle.Mrs
                ElseIf dtCustomer.Rows(0).Item("MEMBER_TITLE").ToString() = "Ms" Then
                    contRequestContributorPerson.title = ContributorRegistrationRequestContributorPersonalDataTitle.Ms
                End If





                ''''''''''''''''''''''''''''''''''''''Employer Details''''''''''''''''''''''''''''''''''''''''''''''''

                contRequestContributorEmploymentRecord.buildingNameOrNumber = dtCustomer.Rows(0).Item("PostalHouseNo").ToString()
                contRequestContributorEmploymentRecord.countryCode = dtCustomer.Rows(0).Item("txtEMPLOYERCOUNTRY").ToString()
                contRequestContributorEmploymentRecord.dateOfCurrentEmployment = "2013-01-02"
                contRequestContributorEmploymentRecord.dateOfCurrentEmploymentSpecified = True
                contRequestContributorEmploymentRecord.dateOfFirstAppointment = dtCustomer.Rows(0).Item("DateOfFirstEmployement").ToString()
                contRequestContributorEmploymentRecord.dateOfFirstAppointmentSpecified = True
                contRequestContributorEmploymentRecord.employerCode = dtCustomer.Rows(0).Item("EmployerCode ").ToString()

                'txtEMPLOYERLGA
                contRequestContributorEmploymentRecord.localGovernmentCode = dtCustomer.Rows(0).Item("txtEMPLOYERLGA ").ToString()
                contRequestContributorEmploymentRecord.natureOfBusiness = dtCustomer.Rows(0).Item("txtNatureOfBusiness ").ToString()


                If dtCustomer.Rows(0).Item("txtEMPLOYERCOUNTRY").ToString() = "NG" Then
                    contRequestContributorEmploymentRecord.nigeriaOrAbroad = ContributorRegistrationRequestContributorEmploymentRecordNigeriaOrAbroad.N
                Else
                    contRequestContributorEmploymentRecord.nigeriaOrAbroad = ContributorRegistrationRequestContributorEmploymentRecordNigeriaOrAbroad.A
                End If

                contRequestContributorEmploymentRecord.phoneNumber = dtCustomer.Rows(0).Item("txtEMPLOYER_PHONE").ToString()
                contRequestContributorEmploymentRecord.poBox = dtCustomer.Rows(0).Item("txtEMPLOYER_POBOX").ToString()
                contRequestContributorEmploymentRecord.sectorClass = dtCustomer.Rows(0).Item("txtSector").ToString()
                contRequestContributorEmploymentRecord.stateCode = dtCustomer.Rows(0).Item("StateofPosting").ToString()
                contRequestContributorEmploymentRecord.streetName = dtCustomer.Rows(0).Item("txtEMPLOYERSTREET").ToString()
                contRequestContributorEmploymentRecord.townCity = dtCustomer.Rows(0).Item("txtEMPLOYERCITY").ToString()
                contRequestContributorEmploymentRecord.zipCode = dtCustomer.Rows(0).Item("txtEMPLOYER_ZIPCODE").ToString()


                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''



                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                contRequestContributorNOK.residenceHouseNumber = dtCustomer.Rows(0).Item("NOK_HouseNo").ToString()
                contRequestContributorNOK.email = dtCustomer.Rows(0).Item("NEXT_OF_KIN_Email").ToString()
                contRequestContributorNOK.firstName = dtCustomer.Rows(0).Item("NEXT_OF_KIN_FIRST_NAME").ToString()

                If dtCustomer.Rows(0).Item("NOK_gender").ToString() = "F" Then
                    contRequestContributorNOK.gender = ContributorRegistrationRequestContributorNextOfKinDetailGender.F
                Else
                    contRequestContributorNOK.gender = ContributorRegistrationRequestContributorNextOfKinDetailGender.M
                End If

                contRequestContributorNOK.middleName = dtCustomer.Rows(0).Item("NEXT_OF_KIN_OTHER_NAMES").ToString()
                contRequestContributorNOK.nigeriaOrAbroad = ContributorRegistrationRequestContributorNextOfKinDetailNigeriaOrAbroad.N
                contRequestContributorNOK.phoneNumber = dtCustomer.Rows(0).Item("NOK_Phone").ToString()
                contRequestContributorNOK.poBox = dtCustomer.Rows(0).Item("NOK_POBOX").ToString()
                contRequestContributorNOK.relationship = dtCustomer.Rows(0).Item("NEXT_OF_KIN_RELATIONSHIP").ToString()
                contRequestContributorNOK.residenceCountryCode = dtCustomer.Rows(0).Item("NEXT_OF_KIN_COUNTRY").ToString()
                contRequestContributorNOK.residenceHouseNumber = dtCustomer.Rows(0).Item("NOK_HouseNo").ToString()
                contRequestContributorNOK.residenceLocalGovernmentCode = dtCustomer.Rows(0).Item("NOK_LGA").ToString()
                contRequestContributorNOK.residenceStateCode = dtCustomer.Rows(0).Item("NEXT_OF_KIN_STATE").ToString()
                contRequestContributorNOK.residenceStreetName = dtCustomer.Rows(0).Item("NOK_residentialaddress").ToString()
                contRequestContributorNOK.residenceTownCity = dtCustomer.Rows(0).Item("NEXT_OF_KIN_TOWN").ToString()
                contRequestContributorNOK.surname = dtCustomer.Rows(0).Item("NEXT_OF_KIN_LAST_NAME").ToString()


                If dtCustomer.Rows(0).Item("NEXT_OF_KIN_TITLE").ToString() = "Mrs" Then
                    contRequestContributorNOK.title = ContributorRegistrationRequestContributorNextOfKinDetailTitle.Mrs
                ElseIf dtCustomer.Rows(0).Item("NEXT_OF_KIN_TITLE").ToString() = "Mr" Then
                    contRequestContributorNOK.title = ContributorRegistrationRequestContributorNextOfKinDetailTitle.Mr
                ElseIf dtCustomer.Rows(0).Item("NEXT_OF_KIN_TITLE").ToString() = "Miss" Then
                    contRequestContributorNOK.title = ContributorRegistrationRequestContributorNextOfKinDetailTitle.Miss
                ElseIf dtCustomer.Rows(0).Item("NEXT_OF_KIN_TITLE").ToString() = "Ms" Then
                    contRequestContributorNOK.title = ContributorRegistrationRequestContributorNextOfKinDetailTitle.Ms
                End If



                contRequestContributorNOK.zipCode = dtCustomer.Rows(0).Item("NOK_ZipCode").ToString()

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''



                Dim filePath_Passport, filePath_Signature, filePath_Consent As String

                filePath_Passport = "\\mobileappserver\EnrolmentDocument\"


                filePath_Passport = "\\mobileappserver\EnrolmentDocument\" & dtCustomer.Rows(0).Item("FormReferenceNo").ToString() & "_Passport.jpg"
                filePath_Signature = "\\mobileappserver\EnrolmentDocument\" & dtCustomer.Rows(0).Item("FormReferenceNo").ToString() & "_Signature.jpg"
                filePath_Consent = "\\mobileappserver\EnrolmentDocument\" & dtCustomer.Rows(0).Item("FormReferenceNo").ToString() & "_Consent.jpg"


                If File.Exists(filePath_Passport) = True And File.Exists(filePath_Signature) = True And File.Exists(filePath_Consent) = True Then


                    contRequestContributorBiometric.picture = getImageToArray(filePath_Passport)
                    contRequestContributorBiometric.signature = getImageToArray(filePath_Signature)
                    contRequestContributorBiometric.consentForm = getImageToArray(filePath_Consent)

                End If








                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            Else

                End If


            contRequestContributor.formNumber = "0230002268866"
            contRequestContributor.personalData = contRequestContributorPerson
            contRequestContributor.employmentRecord = contRequestContributorEmploymentRecord
            contRequestContributor.nextOfKinDetail = contRequestContributorNOK
            contRequestContributor.biometric = contRequestContributorBiometric

            contRequestContributorlst(0) = contRequestContributor

            contRequest.body = contRequestContributorlst


            Dim _FilePath As String = Path.GetDirectoryName(Reflection.Assembly.GetExecutingAssembly().Location)
            Dim memory As New IO.MemoryStream()
            Dim ns As New Xml.Serialization.XmlSerializerNamespaces()
            ns.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance")
            ns.Add("noNamespaceSchemaLocation", "ContributorRegistrationRequest.xsd")

            Dim xmlDoc As String = _FilePath & "\ContributorRegistrationRequest_Auto.xml"

            Dim serializer As New Xml.Serialization.XmlSerializer(contRequest.GetType())

            Dim writer As New IO.StreamWriter(xmlDoc)
            serializer.Serialize(writer, contRequest, ns)
            writer.Close()



End Sub

 Protected Function getImageToArray(ByVal fileName As String) As Byte()

        Dim fi As FileInfo = New FileInfo(fileName)
        Dim numbytes As Long = fi.Length
        Dim buffer As Byte() = Nothing
        Try

            If numbytes > 0 Then

                Dim fs As FileStream = New FileStream(fileName, FileMode.Open, FileAccess.Read)
                Dim br As BinaryReader = New BinaryReader(fs)
                buffer = br.ReadBytes(numbytes)
                br.Close()
                fs.Close()

            Else

            End If

        Catch ex As Exception

        End Try

        Return buffer

    End Function



End Class