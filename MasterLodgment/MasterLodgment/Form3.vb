Imports System
Imports System.IO
Imports System.Collections
Imports System.Text


Public Class Form3

    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim startDate As DateTime = DateTime.Now

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        ' MsgBox("current thread is :" & System.Threading.Thread.CurrentThread.ManagedThreadId)
        Dim LabelProgress As New Windows.Forms.Label
        Dim lblRowCount As New Windows.Forms.Label
        LabelProgress.Text = "Loading ...Thanks for your patience"
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient"
        conn.ConnectionString = cont_string


        Dim DS As DataSet
        ' Dim MyConnection As SqlClient.SqlConnection
        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        Dim dtUser As New DataTable
        'Create a connection to the SQL Server.
        ' MyConnection = New SqlConnection("server=(local);database=pubs;Trusted_Connection=yes")

        'Create a DataAdapter, and then provide the name of the stored procedure.
        MyDataAdapter = New SqlClient.SqlDataAdapter("tryReturnRecord", conn)

        'Set the command type as StoredProcedure.
        MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure

        'Create and add a parameter to Parameters collection for the stored procedure.
        ' MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@au_lname", _
        'SqlDbType.VarChar, 40))

        'Assign the search value to the parameter.
        'MyDataAdapter.SelectCommand.Parameters("@au_lname").Value = Trim(txtLastName.Text)

        'Create and add an output parameter to Parameters collection. 
        'MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@RowCount", _
        'SqlDbType.Int, 4))

        'Set the direction for the parameter. This parameter returns the Rows returned.
        'MyDataAdapter.SelectCommand.Parameters("@RowCount").Direction = ParameterDirection.Output

        DS = New DataSet() 'Create a new DataSet to hold the records.
        MyDataAdapter.Fill(DS, "LogdementDetail") 'Fill the DataSet with the rows returned.

        'Get the number of rows returned, and then assign it to the Label control.

        MsgBox("" & DS.Tables(0).Rows.Count().ToString() & " Rows Found!")
        'lblRowCount.Text = DS.Tables(0).Rows.Count().ToString() & " Rows Found!"
        ' lblRowCount.Text = MyDataAdapter.SelectCommand.Parameters(1).Value & " Rows Found!"





        dtUser = DS.Tables("LogdementDetail")

        'Set the data source for the DataGrid as the DataSet that holds the rows.
        '  Grdauthors.DataSource = DS.Tables("AuthorsByLastName").DefaultView

        'Bind the DataSet to the DataGrid. 
        'NOTE: If you do not call this method, the DataGrid is not displayed!
        '  Grdauthors.DataBind()

        MyDataAdapter.Dispose() 'Dispose of the DataAdapter.
        conn.Close() 'Close the connection.

        e.Result = dtUser




        ''conn.Open()
        ''Dim cmdUser As New SqlClient.SqlCommand
        ''Dim daUser As New SqlClient.SqlDataAdapter
        ''Dim dsUser As New DataSet
        ''Dim dtUser As New DataTable
        ''Dim i As Integer = 0
        ''cmdUser = conn.CreateCommand
        '' Try
        ''    sql = "select * from ContributionControl"
        ''    Dim rs As New ADODB.Recordset, daTitles As New OleDb.OleDbDataAdapter
        ''    cmdUser.CommandText = sql
        ''    cmdUser.CommandType = CommandType.Text
        ''    daUser.SelectCommand = cmdUser
        ''    daUser.Fill(dsUser, "ContributionControl")
        ''    dtUser = dsUser.Tables("ContributionControl")


        ''    LabelProgress.Text = "Please, wait ..."
        ''    e.Result = dtUser
        ''    conn.Close()
        '' Catch ex As Exception
        ''MsgBox("" & ex.Message)
        '' End Try
    End Sub

    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load





        'MsgBox("current thread is :" & System.Threading.Thread.CurrentThread.ManagedThreadId)
        'BackgroundWorker1.RunWorkerAsync()
    End Sub
    Private Sub BackgroundWorker1_ProgressChanged(ByVal sender As Object, ByVal e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged

        If e.ProgressPercentage = 25 Then
            LabelProgress.Text = "Working!"
        Else
            LabelProgress.Text = "Complete!"
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        Labeltimer.Text = sTime
        If ProgressBar1.Value = ProgressBar1.Maximum Then
            ProgressBar1.Value = 0
        End If
        ProgressBar1.PerformStep()

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Dim a As New DataTable
        a = e.Result
        ProgressBar1.Value = 100
        DataGrid1.DataSource = e.Result
        Me.lblRowCount.Text = a.Rows.Count


        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.DataGrid = DataGrid1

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
        Dim aCol12 As New DataGridTextBoxColumn
        Dim aCol13 As New DataGridTextBoxColumn
        Dim aCol14 As New DataGridTextBoxColumn
        Dim aCol15 As New DataGridTextBoxColumn
        Dim aCol16 As New DataGridTextBoxColumn
        Dim aCol17 As New DataGridTextBoxColumn
        Dim aCol18 As New DataGridTextBoxColumn
        Dim aCol19 As New DataGridTextBoxColumn
        Dim aCol20 As New DataGridTextBoxColumn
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

        With aCol4
            .MappingName = "TransactionDate"
            .HeaderText = "Transaction Date"
            .Alignment = HorizontalAlignment.Center
        End With

        With aCol5
            .MappingName = "CSD_Schedule"
            .HeaderText = "Schedule Status"
            .Alignment = HorizontalAlignment.Center
        End With

        With aCol6
            .MappingName = "CSD_Part_No"
            .HeaderText = "No of Participants"
            .Alignment = HorizontalAlignment.Center
        End With

        With aCol7
            .MappingName = "CSD_Recieved_Date"
            .HeaderText = "Date Recieved"
            .Alignment = HorizontalAlignment.Center
        End With

        With aCol8
            .MappingName = "CSD_Remarks"
            .HeaderText = "CSD_Remarks"
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol9
            .MappingName = "CSV_Verification"
            .HeaderText = "CSV Status"
            .Alignment = HorizontalAlignment.Center
        End With
        With aCol10
            .MappingName = "Verif_Remarks"
            .HeaderText = "Verif_Remarks"
            .Alignment = HorizontalAlignment.Right
        End With

        With aCol11
            .MappingName = "Reversals"
            .HeaderText = "Reversals"
            .Width = 100
            .Format = ("###,0##.00")
            .Alignment = HorizontalAlignment.Right
        End With

        With aCol12
            .MappingName = "Refunds"
            .HeaderText = "Refunds"
            .Width = 100
            .Format = ("###,0##.00")
            .Alignment = HorizontalAlignment.Right
        End With

        With aCol13
            .MappingName = "ACC_Remarks"
            .HeaderText = "Finance's Remarks"
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol14
            .MappingName = "balance"
            .HeaderText = "Balance"
            .Width = 100
            .Format = ("###,0##.00")
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol15
            .MappingName = "Processed_Fund"
            .HeaderText = "Processed Fund"
            .Width = 100
            .Format = ("###,0##.00")
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol16
            .MappingName = "Oustanding"
            .HeaderText = "UnProcced Fund"
            .Width = 100
            .Format = ("###,0##.00")
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol17
            .MappingName = "FAD_Remarks"
            .HeaderText = "FAD's Remarks"
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol18
            .MappingName = "Contribution_Month_Year"
            .HeaderText = "Contribution Month"
            .Alignment = HorizontalAlignment.Right
        End With
        With aCol19
            .MappingName = "Schedule_Location"
            .HeaderText = "Schedule Location"
            .Alignment = HorizontalAlignment.Right
        End With

        With aCol20
            .MappingName = "Employer_Code"
            .HeaderText = "Client ID"
            .Alignment = HorizontalAlignment.Right
        End With



        With aGridTableStyle.GridColumnStyles
            .Add(aCol0)
            .Add(aCol1)
            .Add(aCol2)
            .Add(aCol3)
            .Add(aCol4)
            .Add(aCol5)
            .Add(aCol6)
            .Add(aCol7)
            .Add(aCol8)
            .Add(aCol9)
            .Add(aCol10)
            .Add(aCol11)
            .Add(aCol12)
            .Add(aCol13)
            .Add(aCol14)
            .Add(aCol15)
            .Add(aCol16)
            .Add(aCol17)
            .Add(aCol18)
            .Add(aCol19)
            .Add(aCol20)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If DataGrid1.TableStyles.Count <= 0 Then
            DataGrid1.TableStyles.Add(aGridTableStyle)
        Else
        End If


        LabelProgress.Text = "Completed.."
        ProgressBar1.Value = 0
        Timer1.Stop()
        LabelProgress.Text = "Completed.."


    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '        MsgBox("" & Now())

        '       strFilePath = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String, data As String
        Dim fund As Integer
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            'lstfileName.Add(OFD.FileNames(Counter))
            If Me.rdRetiree.Checked = True Then
                fund = 1
            ElseIf Me.rdWap.Checked = True Then
                fund = 0
            ElseIf Me.rdCBN.Checked = True Then
                fund = 2

            ElseIf Me.rdLTF.Checked = True Then
                fund = 3
            ElseIf Me.rdTCF.Checked = True Then
                fund = 4
            ElseIf Me.rdRSA.Checked = True Then
                fund = 5
            ElseIf Me.rdNNPC.Checked = True Then
                fund = 6
            End If
            data = GetFileText(OFD.FileNames(Counter).ToString, fund)
            fname = OFD.FileNames(Counter).ToString
            Dim aryfile As Array = fname.Split("\")
            Array.Reverse(aryfile)
            fileName = aryfile(0)
            i = aryfile.Length - 1

            '      My.Computer.FileSystem.WriteAllText("C:\temp\MLunAssignedLodgmentBTW2AND4_" & ddate.Date & ".csv", Str.ToString, False)

            My.Computer.FileSystem.DeleteFile(fname)
            My.Computer.FileSystem.WriteAllText(fname, data.ToString, False)


        Next

        MsgBox("Files Edited Successfully..", , "Master Lodgement")


    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

Dim reqSubmission As New ng.gov.pencom.ecrs.RequestSubmissionWS
Dim iis As New ng.gov.pencom.ecrs.pfaRequest
'Dim iiss As New ng.gov.pencom.ecrs.



Dim contRegReqHeader As New ng.gov.pencom.ecrs.pfaRequestHeader
Dim contRegReq As New ng.gov.pencom.ecrs.registrationRequestContributorRegistrationRequestDetail
Dim contRegReqPerson() As ng.gov.pencom.ecrs.registrationRequestContributorRegistrationRequestDetailContributor
Dim contRegReqPersonBiometrics As New ng.gov.pencom.ecrs.registrationRequestContributorRegistrationRequestDetailContributorBiometric
Dim contRegReqPersonEmploymentDetails As ng.gov.pencom.ecrs.registrationRequestContributorRegistrationRequestDetailContributorEmploymentRecord
Dim contRegReqPersonNOKDetails As ng.gov.pencom.ecrs.registrationRequestContributorRegistrationRequestDetailContributorNextOfKinDetail
Dim contRegReqPersonPersonalDetails As ng.gov.pencom.ecrs.registrationRequestContributorRegistrationRequestDetailContributorPersonalData

contRegReqHeader.pfaCode = "0023"
contRegReqHeader.requestCode = ""

contRegReqPersonBiometrics.consentForm = Nothing
contRegReqPersonBiometrics.picture = Nothing
contRegReqPersonBiometrics.signature = Nothing

contRegReqPersonEmploymentDetails.buildingNameOrNumber = ""
contRegReqPersonEmploymentDetails.countryCode = ""
contRegReqPersonEmploymentDetails.dateOfCurrentEmployment = Now.Date

contRegReqPersonNOKDetails.email = ""
contRegReqPersonNOKDetails.firstName = ""
contRegReqPersonNOKDetails.relationship = ""

contRegReqPersonPersonalDetails.bvn = ""
contRegReqPersonPersonalDetails.dateOfBirth = ""
contRegReqPersonPersonalDetails.email = ""
contRegReqPersonPersonalDetails.firstName = ""


contRegReqPerson(0).biometric = contRegReqPersonBiometrics
contRegReqPerson(0).employmentRecord = contRegReqPersonEmploymentDetails
contRegReqPerson(0).formNumber = ""
contRegReqPerson(0).nextOfKinDetail = contRegReqPersonNOKDetails
contRegReqPerson(0).personalData = contRegReqPersonPersonalDetails


contRegReq.header = contRegReqHeader
contRegReq.body = contRegReqPerson

reqSubmission.registrationRequest("", "", contRegReq)









        'Dim all As New Almightyformula
        'all.Set_a = 1
        'all.Set_b = 4
        'all.Set_c = 2
        'all.calculateRoot(False)
        'Dim dd As Date
        'Dim d_ate As Date = DateTime.Now
        'dd = Format(d_ate, "M/d/yyyy")
        'MsgBox("" & dd)
        'Dim OFD As New System.Windows.Forms.OpenFileDialog
        'Dim files As String()
        'OFD.ShowDialog()
        'Dim path As String
        'path = OFD.FileNames(0)
        ' ff()
        Dim objReader As New StreamReader("c:\DFR101.xml")
        Dim sLine As String = ""
        Dim arrText As New ArrayList()
        Dim i As Integer = 0
        Do
            'VBCRLF
            ' If i >= 4 Then
            sLine = objReader.ReadLine()
            i = i + 1
            If Not sLine Is Nothing And i >= 4 Then
                arrText.Add(sLine)
            End If
            ' Else
            '  End If
            '  i = i + 1
        Loop Until sLine Is Nothing
        objReader.Close()
        For Each sLine In arrText
            Console.WriteLine(sLine)
            MsgBox("" & "  " & sLine)
        Next
        ' Console.ReadLine()
        ' IO.Directory.GetDirectories(path)
        ' files = IO.Directory.GetFiles(TextBox1.Text, "*.cbr")
        'files = IO.Directory.GetDirectories(path)
        'MsgBox("" + files(0).ToString)
        'Dim filepath_new As String
        'For Each filepath As String In files
        '    filepath_new = filepath.Replace(".cbr", ".rar")
        '    System.IO.File.Move(filepath, filepath_new)
        'Next
    End Sub
    Private Sub ff()
        Dim startFolder = "C:\testFileReading"
        Dim dir As New System.IO.DirectoryInfo(startFolder)
        Dim fileList() = dir.GetFiles("*.*", System.IO.SearchOption.AllDirectories)
        Dim file As System.IO.FileInfo
        Dim filecontent As String
        Console.WriteLine("The term " & "&" & " was found in:")
        For Each file In dir.GetFiles("*.CSV", System.IO.SearchOption.AllDirectories)
            Dim fname As String = ""
            Dim filename As String = ""
            fname = (Mid(file.Name, 1, Len(file.Name) - 4))
            filecontent = GetFileText(file.FullName, 0)
            filecontent = filecontent.Replace("""", "")
            Dim oWrite As System.IO.StreamWriter
            oWrite = IO.File.CreateText("C:\testFileReading\" & fname & ".TSV")
            oWrite.Write(filecontent)
            oWrite.Flush()
            oWrite.Close()
            filename = file.FullName
            filename = filename.Replace(".csv", ".rar")
            filename = filename.Replace(".CSV", ".RAR")
            System.IO.File.Move(file.FullName, filename)
        Next
        'Dim files As String()
        'files = IO.Directory.GetFiles(startFolder, "*.csv")
        'Dim filepath_new As String
        'For Each filepath As String In files
        '    filepath_new = filepath.Replace(".csv", ".rar")
        '    filepath_new = filepath_new.Replace(".CSV", ".RAR")
        '    System.IO.File.Move(filepath, filepath_new)
        'Nextx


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
                '  MsgBox("""")

                strFirst = EntireFile.Replace("<SCHEME_CODE>RF</SCHEME_CODE>", "<SCHEME_CODE>300</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>LEADWAY PENSURE PFA LTD</SCHEME_NAME>", "<SCHEME_NAME>Retiree Fund</SCHEME_NAME>")

                'strFirst = EntireFile.Replace("<returns xmlns:xsi=""""http://www.w3.org/2001/XMLSchema-instance"""" xmlns:xsd=""""http://www.w3.org/2001/XMLSchema"""">", "<SCHEME_CODE>300</SCHEME_CODE>")
                'strSecond = strFirst.Replace("<SCHEME_NAME>LEADWAY PENSURE PFA LTD</SCHEME_NAME>", "<SCHEME_NAME>Retiree Fund</SCHEME_NAME>")


            ElseIf fund = 0 Then


                strFirst = EntireFile.Replace("<SCHEME_CODE>BNR</SCHEME_CODE>", "<SCHEME_CODE>149</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>Leadway Pensure PFA</SCHEME_NAME>", "<SCHEME_NAME>First Bank of Nigeria Plc Staff Pension Scheme</SCHEME_NAME>")
            ElseIf fund = 2 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>CBN</SCHEME_CODE>", "<SCHEME_CODE>106</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>Central Bank Fund</SCHEME_NAME>", "<SCHEME_NAME>Central Bank of Nigeria Staff Pension Fund</SCHEME_NAME>")

            ElseIf fund = 3 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>GF</SCHEME_CODE>", "<SCHEME_CODE>143</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>LEADWAY PENSURE PFA LTD</SCHEME_NAME>", "<SCHEME_NAME>Guinness Nigeria Plc Staff Gratuity Scheme</SCHEME_NAME>")

            ElseIf fund = 4 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>TF</SCHEME_CODE>", "<SCHEME_CODE>350</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>LEADWAY PENSURE PFA LTD</SCHEME_NAME>", "<SCHEME_NAME>Transitional Contributions Fund</SCHEME_NAME>")

            ElseIf fund = 5 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>SF</SCHEME_CODE>", "<SCHEME_CODE>023</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>Retirement Saving Account Scheme</SCHEME_NAME>", "<SCHEME_NAME>Retirement Saving Account Scheme</SCHEME_NAME>")

            ElseIf fund = 6 Then

                strFirst = EntireFile.Replace("<SCHEME_CODE>NPC</SCHEME_CODE>", "<SCHEME_CODE>104</SCHEME_CODE>")
                strSecond = strFirst.Replace("<SCHEME_NAME>NNPC STAFF PENSION FUND</SCHEME_NAME>", "<SCHEME_NAME>NNPC Staff Pension Scheme</SCHEME_NAME>")

            End If
            oRead.Dispose()
            oRead.Close()
        End If

        Return strSecond

    End Function





    Private Sub rdCBN_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCBN.CheckedChanged

    End Sub
End Class