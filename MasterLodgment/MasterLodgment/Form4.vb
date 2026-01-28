'Imports System.IO
Imports System.Text

Imports System.Xml.Serialization
Imports System.Xml
Imports System.IO
Public Class Form4
    Dim Path As String = "C:\20121031.jpeg"
    Dim OFD As New System.Windows.Forms.OpenFileDialog

    Private WithEvents SFD As New System.Windows.Forms.SaveFileDialog
    Private Sub Form4_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '   ToolTip1.SetToolTip(TextBox1, "Do not leave this blank")
        'Dim i As New ArrayList
        'i.RemoveAt(0)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        'If TextBox1.Text = "" Then

        '    ToolTip1.IsBalloon = True
        '    ToolTip1.Show("Do not leave this blank", TextBox1)
        '    ToolTip1.UseAnimation = True
        '    Exit Sub
        'Else
        'End If




        Dim CreatedOn As Date
        Dim dt As String = "2012-11-12 9:10AM"
        CreatedOn = CDate(dt)
        'Directory.SetLastWriteTime("C:\20121031.jpeg", CreatedOn)






        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()
        ' If UBound(OFD.FileNames) < 0 Then

        '        Else

        For Counter = 0 To UBound(OFD.FileNames)
            lstfileName.Add(OFD.FileNames(Counter))
        Next
        '       End If
        '  MsgBox("" & lstfileName.Count)
        '  MsgBox("" & lstfileName.Item(0))
        txtfileName.Text = lstfileName.Item(0)
        fname = lstfileName.Item(0)

        'Dim aryfile As Array = fname.Split("\")
        'Array.Reverse(aryfile)
        'fileName = aryfile(0)
        'i = aryfile.Length - 1


        'Dim CreatedOn As Date
        'Dim dt As String = "2010-07-12 5:37 PM"
        'CreatedOn = CDate(dt)

        Do While i < lstfileName.Count
            Dim Path As String = lstfileName.Item(i)

           
            Directory.SetCreationTime(Path, CreatedOn)
            Directory.SetLastWriteTime(Path, CreatedOn)


            'If i = aryfile.Length - 1 Then
            '    strFilePath = strFilePath + aryfile(i)
            'Else
            '    strFilePath = strFilePath + "\" + aryfile(i)
            'End If
            i = i + 1
        Loop
        'Directory.SetLastWriteTime("C:\20100630", CreatedOn)
        MsgBox("Successful...")
        'Dim DI As New DirectoryInfo("C:\Work Files\Assignments")
        'DI.LastAccessTime = dt

        'lblAmount.Text = Format(getCVSTotal(strFilePath, fileName), "###,0##.00")

    End Sub

    Private Sub processed()
       
        Dim CreatedOn As Date
        Dim dt As String = "2010-07-12 3:30 PM"
        CreatedOn = CDate(dt)
        Directory.SetCreationTime(Path, CreatedOn)
        Directory.SetLastWriteTime(Path, CreatedOn)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        'Dim CreatedOn As Date
        'Dim dt As String = "2010-01-10 3:30 PM"
        'CreatedOn = CDate(dt)
        'Directory.SetLastWriteTime("C:\QAR100.xml", CreatedOn)



        '   Dim Counter As Integer
        Dim lstfileName As New ArrayList
        ' Dim fname As String, data As String

        Dim i As Integer = 0
        lstfileName.Clear()
        SFD.CheckFileExists = True
        SFD.Title = "Select file(s) to attach"
        SFD.CheckPathExists = True
        SFD.AddExtension = True
        SFD.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        SFD.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        SFD.FileName = "try"
        SFD.ShowDialog()

        'fname = SFD.FileName

        System.IO.File.WriteAllText(SFD.FileName, "testing")

        'MsgBox("" & fname)


        'My.Computer.FileSystem.DeleteFile(fname)
        'My.Computer.FileSystem.WriteAllText(fname, data.ToString, False)








    End Sub

    Private Sub TextBox1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.LostFocus

        'ToolTip1.SetToolTip(TextBox1, "Do not leave this blank")
        'ToolTip1.IsBalloon = True
        'ToolTip1.Show("Do not leave this blank", TextBox1)
        'ToolTip1.UseAnimation = True
        'If TextBox1.Text = "" Then
        '    ErrorProvider1.SetError(TextBox1, "Cannot leave textbox blank")
        'Else
        '    ErrorProvider1.SetError(TextBox1, "")
        'End If


        Dim empName As String = ""
        empName = TextBox1.Text
        Me.Label1.Text = empName.Replace("&", "&&")
        ' empName = empName.Replace("&", "&amp;")

    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click



        Dim strDOB As String

        strDOB = InputBox("Enter Student's Date of Birth", _
                 "Red Oak High School - Student Registration", _
                 "MM/DD/YYYY")

        If IsDate(strDOB) Then
            MsgBox("The student was born on " & CDate(strDOB).ToString("D"), _
                   MsgBoxStyle.OkOnly Or MsgBoxStyle.Information, _
                   "Red Oak High School - Student Registration")
        Else
            MsgBox("You provided an invalid value", _
                   MsgBoxStyle.OkOnly Or MsgBoxStyle.Information, _
                   "Red Oak High School - Student Registration")
        End If











        'Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        '' conn = GetConnect()

        'Try


        '    cmdUser = conn.CreateCommand
        '    cmdUser.CommandText = "select top 10 * from IControl_Users "
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "IControl_Users")
        '    dtUser = dsUser.Tables("IControl_Users")
        '    ExportDatasetToCsv(dsUser)

        'Catch ex As Exception

        '    MsgBox("" & ex.Message)

        'End Try

        '  ReadCSVFileToArray()

    End Sub

    Private Sub ExportDatasetToCsv(ByVal MyDataSet As DataSet)
        Dim myWriterr As New System.IO.StreamWriter("C:\MyTestCSV.csv")
        SFD.CheckFileExists = True
        SFD.Title = "Select file(s) to attach"
        'SFD.CheckPathExists = True
        SFD.AddExtension = True
        SFD.FileName = "MyTestCSV"
        SFD.Filter = "txt files (*.csv)|*.txt|All files (*.*)|*.*"

        If (SFD.ShowDialog = Windows.Forms.DialogResult.OK) Then
            MsgBox("Good")

        End If


        ' SFD.ShowDialog()




        Dim i As Integer = 0
        Dim col As Integer = MyDataSet.Tables(0).Columns.Count
        Dim dt As DataTable = MyDataSet.Tables(0)

        Dim myString As New StringBuilder
        Dim bFirstRecord As Boolean = True

        Dim myWriter As New System.IO.StreamWriter(SFD.FileName & "." & "csv")


        Try
            ' For Each dt In MyDataSet.Tables
            ' Dim dr As New DataRowt
            ' MsgBox("" & dt.Rows.Count)
            Dim j As Integer = 0

            ' For Each dr As DataRow In dt.Rows
            Do While j < dt.Rows.Count
                Do While i < col
                    'If IsDBNull(dr(i)) = False Then
                    If IsDBNull(dt.Rows(j).Item(i)) = False Then

                        ' myWriter.Write(dr(i).ToString)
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
            ' Next
            myWriter.Close()

            '  Next

        Catch ex As Exception

        End Try






    End Sub
    Private Sub ReadCSVFileToArray()
        Dim strfilename As String
        Dim num_rows As Long
        Dim num_cols As Long
        Dim x As Integer
        Dim y As Integer
        Dim strarray(1, 1) As String
        Dim pinarray As New ArrayList

        ' Load the file.
        strfilename = "C:\Federal Ministry\pins.csv"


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
                        Exit Sub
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

            'For x = 0 To num_rows

            '    pinarray.Clear()
            '    pinarray.Add(strarray(x, 0))

            'Next

            ' Display the data in textbox
            For x = 0 To num_rows
                For y = 0 To num_cols
                    TextBox1.Text = TextBox1.Text & strarray(x, y) & ","
                Next
                TextBox1.Text = TextBox1.Text & Environment.NewLine
            Next


            MsgBox("" & pinarray.Count)








        End If

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim strFilePath As String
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
        'getPINs(strFilePath, fileName)






        ' Dim path As String = "c:\temp\MyTest.txt"
        Dim path As String = strFilePath & "\" & fileName

        Try
            'If File.Exists(path) Then
            '    File.Delete(path)
            'End If

            'Dim sw As StreamWriter = New StreamWriter(path)
            'sw.WriteLine("This")
            'sw.WriteLine("is some text")
            'sw.WriteLine("to test")
            'sw.WriteLine("Reading")
            'sw.Close()

            Dim sr As StreamReader = New StreamReader(path)
            Dim j As Integer = 0
            Do While sr.Peek() >= 0
                '   Console.WriteLine(sr.ReadLine())

                ' MsgBox("" & sr.ReadLine())
                j = j + 1
            Loop
            MsgBox("" & j.ToString)
            sr.Close()
        Catch ex As Exception
            Console.WriteLine("The process failed: {0}", ex.ToString())
        End Try


    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click

        ' Dim cmdSelect As New SqlClient.SqlCommand
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "pencom_standalone"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()
        Dim cmdSelect = New SqlClient.SqlCommand("select PICTURE_DATA from Employee where member_reg_num ='" & Me.TextBox2.Text & "'", conn)
        'cmdSelect.Parameters.Add("@ID", SqlDbType.Int, 4)
        'cmdSelect.Parameters["@ID"].Value=this.editID.Text;


        ' dim barrImg as byte() =(byte()) cmdSelect.ExecuteScalar()
        Dim barrImg As Byte() = cmdSelect.ExecuteScalar()
        Dim strfn As String = Convert.ToString(DateTime.Now.ToFileTime())
        Dim fs As FileStream = New FileStream(strfn, FileMode.CreateNew, FileAccess.Write)
        fs.Write(barrImg, 0, barrImg.Length)
        fs.Flush()
        fs.Close()
        PictureBox1.Image = Image.FromFile(strfn)


    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click


        If Year(Me.contDateStart.Value) > Year(Me.contDateEnd.Value) Then
            Exit Sub
        ElseIf Year(Me.contDateStart.Value) = Year(Me.contDateEnd.Value) And Month(Me.contDateStart.Value) > Month(Me.contDateEnd.Value) Then
            Exit Sub
        End If

        If Month(Me.contDateStart.Value) = Month(Me.contDateEnd.Value) And Year(Me.contDateStart.Value) = Year(Me.contDateEnd.Value) Then


            Dim conDate As String = ""
            Dim month As Integer = CDate(Me.contDateStart.Text).Date.Month



            Select Case month
                Case Is = "1"
                    conDate = "Jan - " & Year(contDateStart.Value).ToString

                Case Is = "2"
                    conDate = "Feb - " & Year(contDateStart.Value).ToString

                Case Is = "3"
                    conDate = "Mar - " & Year(contDateStart.Value).ToString

                Case Is = "4"
                    conDate = "Apr - " & Year(contDateStart.Value).ToString

                Case Is = "5"
                    conDate = "May - " & Year(contDateStart.Value).ToString

                Case Is = "6"
                    conDate = "Jun - " & Year(contDateStart.Value).ToString

                Case Is = "7"
                    conDate = "Jul - " & Year(contDateStart.Value).ToString

                Case Is = "8"
                    conDate = "Aug - " & Year(contDateStart.Value).ToString

                Case Is = "9"
                    conDate = "Sep - " & Year(contDateStart.Value).ToString

                Case Is = "10"
                    conDate = "Oct - " & Year(contDateStart.Value).ToString

                Case Is = "11"
                    conDate = "Nov - " & Year(contDateStart.Value).ToString

                Case Is = "12"
                    conDate = "Dec - " & Year(contDateStart.Value).ToString

            End Select





            Me.ListBox1.Items.Add(conDate)
        ElseIf Month(Me.contDateStart.Value) > Month(Me.contDateEnd.Value) Or Year(Me.contDateStart.Value) <= Year(Me.contDateEnd.Value) Then

            ListBox1.Items.Add(getMonthName(Month(contDateStart.Value)) & " - " & Year(contDateStart.Value).ToString & " : " & getMonthName(Month(contDateEnd.Value)) & " - " & Year(contDateEnd.Value).ToString)

        End If

    End Sub

    Private Function getMonthName(ByVal m As Integer) As String
        Dim conDate As String = ""
        Select Case m
            Case Is = "1"
                conDate = "Jan"

            Case Is = "2"
                conDate = "Feb"

            Case Is = "3"
                conDate = "Mar"

            Case Is = "4"
                conDate = "Apr"

            Case Is = "5"
                conDate = "May"

            Case Is = "6"
                conDate = "Jun"

            Case Is = "7"
                conDate = "Jul"

            Case Is = "8"
                conDate = "Aug"

            Case Is = "9"
                conDate = "Sep"

            Case Is = "10"
                conDate = "Oct"

            Case Is = "11"
                conDate = "Nov"

            Case Is = "12"
                conDate = "Dec"

        End Select

        Return conDate
    End Function

    Protected Sub sweep()
        Dim cont_string As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug;Connect Timeout= 720"


        'data Source=p-enpower;Initial Catalog=pencom_standalone;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()

        Try

            Dim command As New SqlClient.SqlCommand
            'Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            'Dim dtUser As New DataTable

            command.Connection = myConnection
            command.CommandText = "insert into BankPayments (lodgementid,BankID,EmployerCode,Amount,LodgementCode,Date,CreatedByID,DateCreated,chequeRef)select id_journaldetail,18,(select txtsarsno from [p-enpower].Enpower_midas.dbo.tblclients where pkiclientid = employer_code ),balance,intMasterLodgmentID,valuedate,'52',getdate(),[description] from [p-enpower].moneybook_fund.dbo.contributioncontrol where isnull(employer_code,'') <> '' and balance > 0 and not exists (select * from  BankPayments where lodgementid  = id_journaldetail) "
            command.CommandType = CommandType.Text
            command.CommandTimeout = 2000
            command.ExecuteNonQuery()


            command = New SqlClient.SqlCommand
            command.Connection = myConnection
            command.CommandText = "update a set LodgementCode = intmasterlodgmentid from BankPayments a,[p-enpower].moneybook_fund.dbo.contributioncontrol b where(LodgementID = id_journaldetail) and intmasterlodgmentid != LodgementCode"
            command.CommandType = CommandType.Text
            command.CommandTimeout = 2000
            command.ExecuteNonQuery()


        Catch ex As Exception
            MsgBox("" & ex.Message)
            'errorMsg("Enpower V4 Lodgment Sweep", ex)

        Finally

            myConnection.Close()

        End Try

    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click

        sweep()





        'Dim o As New Gateway
        'o.Name = "Test Name"
        'o.Age = 18

        'Dim serializer As New XmlSerializer(GetType(Gateway))
        'Dim memory As New IO.MemoryStream()
        'Try
        '    serializer.Serialize(memory, o)
        '    memory.Position = 0
        '    Dim doc As New XmlDocument
        '    doc.Load(memory)

        '    'Add Attribute
        '    Dim attribute As XmlAttribute
        '    attribute = doc.CreateAttribute("xsi", "noNamespaceSchemaLocation", "http://www.w3.org/2001/XMLSchema-instance")
        '    attribute.Value = "/apps/export.xsd"

        '    'Remove an attribute
        '    doc.DocumentElement.RemoveAttribute("xmlns:xsd")
        '    doc.DocumentElement.SetAttributeNode(attribute)
        '    doc.Save(txtSourceDIR.Text & "\" & .ReferenceNo & ".xml")
        '    MessageBox.Show("Convertion was successfully completed!")
        'Catch ex As Exception
        '    MessageBox.Show("Error in convertion : " & ex.Message)
        'End Try
        'memory.Close()




    End Sub
End Class