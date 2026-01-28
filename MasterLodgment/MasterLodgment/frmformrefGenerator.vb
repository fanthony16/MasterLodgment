Imports System.IO
Imports System.Text
Public Class frmformrefGenerator
    Dim Thread As System.Threading.Thread

    Delegate Sub SetTextCallback(ByVal [text] As String)
    Public Event GStatus(ByVal totalGenerated As Integer)
    Dim GenerateCount As Integer = 0
    Dim contt_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug"
    Private Sub frmformrefGenerator_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        getHistory()
        populatePrinters()
    End Sub

    Private Sub saveRecord()


        'If Me.ListBox1.Items.Count = 0 Then
        '    MsgBox("No Record to Save", MsgBoxStyle.Information)
        '    Exit Sub
        'Else
        'End If

        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.txt)|*.csv|All files (*.*)|*.*"
        ' saveFileDialog1.Filter = "All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)
                ' Dim col As Integer = SaveData.Columns.Count
                'Dim dt As DataTable = dsUser.Tables(0)
                'Dim dt As DataTable = SaveData
                Dim myString As New StringBuilder

                Dim j As Integer = 0
                Do While j < Me.ListBox1.Items.Count
                    ' Do While i < col

                    ' If IsDBNull(dt.Rows(j).Item(i)) = False Then
                    myWriter.Write(Me.ListBox1.Items(j))


                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("Description").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("EmployerName").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("ValueDate").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("ScheduleType").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("CSV_Verification").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("balance").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("Processed_Fund").ToString())
                    'myWriter.Write(",")
                    'myWriter.Write(dt.Rows(j).Item("Oustanding").ToString())
                    ''End If

                    'If i < col - 1 Then
                    '    myWriter.Write(",")
                    'End If
                    'i = i + 1
                    'Loop
                    myWriter.Write(myWriter.NewLine)
                    i = 0
                    j = j + 1
                Loop
                myWriter.Close()
                MsgBox("Record Saved Successfully")
                newentry()
                '  ProgressBar.Value = 100
                ' Timer1.Stop()
            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If

    End Sub


    Private Sub txtQuantity_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtQuantity.LostFocus

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(contt_string)
        myConnection.Open()
        Try

            Dim myCommand As SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            myCommand = New SqlClient.SqlCommand("select isnull(LastFormNo,0) from tblFormNo", myConnection)
            myCommand.CommandTimeout = 2000
            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "formref")
            dtUser = dsUser.Tables("formref")

            If dtUser.Rows.Count = 0 Then

                Me.txtfirstNo.Text = dtUser.Rows.Count + 1
                txtLastNo.Text = dtUser.Rows.Count + CInt(Me.txtQuantity.Text)

            Else

                Me.txtfirstNo.Text = CInt(dtUser.Rows(0).Item(0)) + 1
                txtLastNo.Text = CInt(dtUser.Rows(0).Item(0)) + CInt(Me.txtQuantity.Text)

            End If


        Catch ex As Exception

            ' errorMsg("MasterLodgement AutoUpdate", ex)

        Finally

            myConnection.Close()
            '     UpdateLodgments()

        End Try

    End Sub

    Private Sub txtQuantity_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQuantity.TextChanged

    End Sub

    Sub Status(ByVal updatedCounted As Integer)

        SetText(updatedCounted)

    End Sub

    Private Sub SetText(ByVal text As String)
        Dim txt As String
        txt = text
        'If Me.lblStatus.InvokeRequired Then
        '    Dim d As New SetTextCallback(AddressOf SetText)
        '    Me.Invoke(d, New Object() {txt})
        'Else
        '    Me.lblStatus.Text = txt
        'End If

        If Me.lblStatus.InvokeRequired Then
            Dim d As New SetTextCallback(AddressOf SetText)
            Me.Invoke(d, New Object() {txt})
        Else
            'If IsNothing(txt) = True Or txt.ToString = "0" Then
            'Else
            '    ListBox1.Items.Add(txt)
            'End If

            Me.lblStatus.Text = txt
        End If

    End Sub


    Private Sub generate()
        'Dim pgrs As New Progress
        'pgrs.totalLodgment = CInt(Me.lblCount.Text)
        'pgrs.processdate = CDate(txtProcessDate.Value)

        'AddHandler pgrs.Status, AddressOf Status

        'Thread = New System.Threading.Thread(AddressOf pgrs.PROGRESS)
        'Thread.Start()



    End Sub

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click

        Dim i As Integer = 0, j As Integer = Me.txtfirstNo.Text
        AddHandler GStatus, AddressOf Status
        Thread = New System.Threading.Thread(AddressOf getGeneratedCode)
        Thread.Start()

        Do While i < CInt(Me.txtQuantity.Text)


            GenerateCount = i
            Me.ListBox1.Items.Add(j)
            i = i + 1
            j = j + 1
            GenerateCount = j
        Loop

    End Sub

    Sub getGeneratedCode()

        RaiseEvent GStatus(GenerateCount)

    End Sub


    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked

        If Me.ListBox1.Items.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
            updatelog()
            saveRecord()
            getHistory()
        End If

       

    End Sub

    Private Sub updatelog()


      


        Dim d_ate As DateTime = Now


        Using connection As New SqlClient.SqlConnection(contt_string)
            connection.Open()

            ' Start a local transaction.
            Dim sqlTran As SqlClient.SqlTransaction = connection.BeginTransaction()

            ' Enlist a command in the current transaction.
            Dim command As SqlClient.SqlCommand = connection.CreateCommand()
            command.Transaction = sqlTran

            Try
                ' Execute two separate commands.
                command.CommandText = _
                  "update tblFormNo set LastFormNo = '" & CInt(Me.txtLastNo.Text) & "'"
                command.ExecuteNonQuery()
                command.CommandText = _
                  "INSERT INTO tblFormGeneratedHistory(GenerateDate,AmountGenerated,StartNumber,EndNumber,GeneratedBy,ID_Printer) VALUES('" & d_ate & "','" & CInt(txtQuantity.Text) & "','" & txtfirstNo.Text & "','" & txtLastNo.Text & "','o-taiwo','" & Me.cbPrinters.SelectedValue & "')"
                command.ExecuteNonQuery()

                ' Commit the transaction
                sqlTran.Commit()
                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                ' Handle the exception if the transaction fails to commit.

                MsgBox("" & ex.Message)
                Try
                    ' Attempt to roll back the transaction.
                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    'Console.WriteLine(exRollback.Message)
                    MsgBox("" & exRollback.Message)

                End Try
            End Try
        End Using


























    End Sub

    Private Sub newentry()

        Me.ListBox1.Items.Clear()

    End Sub

    Private Sub getHistory()

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(contt_string)
        myConnection.Open()
        Try

            Dim myCommand As SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            myCommand = New SqlClient.SqlCommand("select a.GenerateDate,a.AmountGenerated,a.StartNumber,a.EndNumber,a.GeneratedBy, b.txtPrinterName from tblFormGeneratedHistory a, tblFormPrinters b where b.ID_Printer = a.ID_Printer", myConnection)
            myCommand.CommandTimeout = 2000
            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblFormGeneratedHistory")
            dtUser = dsUser.Tables("tblFormGeneratedHistory")
            gridHistory.DataSource = dtUser



        Catch ex As Exception
            ' errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()
            '     UpdateLodgments()
        End Try


    End Sub

    Private Sub populatePrinters()

        Dim i As Integer = 0
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        ' cbPrinters.Items.Clear()
        Using connection As New SqlClient.SqlConnection(contt_string)

            Try

                connection.Open()
                command = connection.CreateCommand

                command.CommandText = "SELECT ID_Printer,txtPrinterName from tblFormPrinters order by txtPrinterName"
                daUser.SelectCommand = command
                daUser.Fill(dsUser, "tblFormPrinters")
                dtUser = dsUser.Tables("tblFormPrinters")


                For i = 0 To dtUser.Rows.Count - 1
                    cbPrinters.DataSource = dtUser
                    cbPrinters.DisplayMember = "txtPrinterName"
                    cbPrinters.ValueMember = "ID_Printer"
                    cbPrinters.SelectedIndex = -1
                Next



                'For i = 0 To dtUser.Rows.Count - 1
                '    Me.cbPrinters.Items.Add(dtUser.Rows(i).Item("txtPrinterName"))
                'Next






            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
            Finally
                connection.Close()
            End Try

        End Using





    End Sub


    Private Sub btnAddPrinter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddPrinter.Click
        Dim newPrinter As String


        newPrinter = InputBox("Enter Printer's Name", "", "")
        If newPrinter = "" Then
            Exit Sub
        Else
        End If
        ' MsgBox("" & visitInfo)


        '  Dim d_ate As DateTime = Now


        Using connection As New SqlClient.SqlConnection(contt_string)
            connection.Open()

            ' Start a local transaction.
            Dim sqlTran As SqlClient.SqlTransaction = connection.BeginTransaction()

            ' Enlist a command in the current transaction.
            Dim command As SqlClient.SqlCommand = connection.CreateCommand()
            command.Transaction = sqlTran


            Try
                ' Execute two separate commands.

                command.CommandText = _
                  "INSERT INTO tblFormPrinters VALUES('" & newPrinter & "')"
                command.ExecuteNonQuery()

                ' Commit the transaction
                sqlTran.Commit()
                MsgBox("Record Created Successfully", MsgBoxStyle.Information)


            Catch ex As Exception

                MsgBox("" & ex.Message)

                Try
                    ' Attempt to roll back the transaction.
                    sqlTran.Rollback()

                Catch exRollback As Exception

                    MsgBox("" & exRollback.Message)

                End Try
            End Try
        End Using
        populatePrinters()



    End Sub
End Class