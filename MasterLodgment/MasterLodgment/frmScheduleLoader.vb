Imports System
Imports System.IO
Imports System.Collections
Imports System.Text
Public Class frmScheduleLoader
    dim schedulePath as String 
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=sa;Pwd=fanthony16.."


    Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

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
        gridFiles.Rows.Clear()
        gridFiles.Columns.Clear()

        gridFiles.ColumnCount = 1
        gridFiles.AllowUserToAddRows = False
        gridFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        For Counter = 0 To UBound(OFD.FileNames)

            '   gridFiles.Rows.Clear()
            ' gridFiles.ColumnCount = 2
            gridFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            Dim row As Object() = New Object() {OFD.FileNames(Counter).ToString}
            ' i = i + 1
            gridFiles.Rows.Add(row)

        Next

        Dim cmb As New DataGridViewCheckBoxColumn

        cmb.Name = "Sel"
        cmb.HeaderText = "Select"
        gridFiles.Columns.Add(cmb)

        MsgBox("Files Edited Successfully..", , "Master Lodgement")



    End Sub

    Private Sub createdDir()

        Dim destination As String = "c:\test\test1"
        Dim path As String = "c:\test"
        If Not Directory.Exists(path) = True Then
            ' Label5.Text = "Directory does not exist..Application will create one now.."
            Directory.CreateDirectory(path)

        Else

            ' Label5.Text = "Direcotory already exists.."


        End If

    End Sub
    Private Sub moveDir()
        Dim destination As String = "c:\test\test1"
        Dim path As String = "c:\test"

        If Directory.Exists(destination) Then
            ' Label5.Text = "Directory alraeady exits"
        ElseIf Directory.Exists(path) Then
            Directory.Move(path, destination)
            '  Label5.Text = "Directory moved"
        Else
            ' Label5.Text = "Directory already exist in the location specified.."
        End If
    End Sub
    Private Sub deleteDIR()
        Dim path As String = "c:\test"
        If Directory.Exists(path) Then
            Directory.Delete(path)
            ' Label5.Text = "File Deleted Successfully..."
        Else
            ' Label5.Text = "Directory Not Found"
        End If
    End Sub

    Private Sub renameDIR()

        Dim old As String = "c:\test\test1"
        Dim neww As String = "c:\test\test2"

        If Directory.Exists(old) And Not Directory.Exists(neww) Then
            Directory.Move(old, neww)
            '  Label5.Text = "Renaming Successful..."
            'ElseIf Directory.Exists(Path) Then
            '    Directory.Move(Path, destination)
            '    Label5.Text = "Directory moved"
        Else
            ' Label5.Text = "Folder already exist with same name..."
        End If

    End Sub

    Private Sub createFile()

        Dim fileToCreate As String = "c:\test\test.txt"
        Dim path As String = "c:\test"
        If Not File.Exists(fileToCreate) Then
            File.Create(fileToCreate)
            '   Label5.Text = "File Created successfully..."
            Directory.CreateDirectory(path)

        Else

            '   Label5.Text = "File Already exists"

        End If

    End Sub

    Private Sub copyFile()
        Dim path As String = "c:\test\test.txt"
        Dim destination As String = "c:\test\test1\test.txt"
        If File.Exists(path) And Directory.Exists("c:\test\test1") And Not File.Exists(destination) Then
            File.Copy(path, destination)
            '  Label5.Text = "File Copied Successfully..."
        Else
            '   Label5.Text = "File Already exist..."
        End If

    End Sub

    Private Sub gridFiles_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridFiles.CellClick

        Try

            If e.ColumnIndex = 11 Then
                Dim j As New General, dt As New DataTable
                j.initialDBConnection()
                dt = j.getContribution(CInt(Me.gridFiles.Rows(e.RowIndex).Cells(0).Value.ToString))
                ledgmentID = dt.Rows(0).Item("ID_JournalDetail")
                desc = dt.Rows(0).Item("Description")
                balance = dt.Rows(0).Item("balance")
                lodgmentValDate = dt.Rows(0).Item("valuedate")
                lodgmentAmt = dt.Rows(0).Item("LocalAmount")
               
                Dim csd As New frmCSDControl
                csd.parentype = "S"
                csd.ShowDialog()


            ElseIf e.ColumnIndex = 12 Then

                Dim j As New General, dt As New DataTable
                j.initialDBConnection()
                dt = j.getContribution(CInt(Me.gridFiles.Rows(e.RowIndex).Cells(0).Value.ToString))
                schedulePath = dt.Rows(0).Item("SchedulePath")

                Try

                    Dim FI As FileInfo, fileExt As String
                    FI = New FileInfo(schedulePath)
                    fileExt = FI.Extension

                    Select Case fileExt

                        Case Is = ".xls"
                            Process.Start("EXCEL", schedulePath)
                        Case Is = ".xlsx"
                            Process.Start("EXCEL", schedulePath)
                        Case Is = ".csv"
                            Process.Start("EXCEL", schedulePath)
                        Case Is = ".pdf"
                            Process.Start("ACRORD32", schedulePath)
                        Case Is = ".doc"
                            Process.Start("WINWORD", schedulePath)

                        Case Is = ".docx"
                            Process.Start("WINWORD", schedulePath)
                        Case Is = ".jpg"
                            Process.Start("EXPLORER", schedulePath)


                    End Select

                Catch ex As Exception
                    MsgBox("Error opening schedule.." & ex.Message, MsgBoxStyle.Information)
                End Try
                


            End If
        Catch ex As Exception
            Exit Sub
        End Try


    End Sub



    'Private Sub txtSearchBy_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Dim ic As New General, dtEmployer As New DataTable
    '    Dim i As Integer
    '    If Me.txtSearchBy.Text = "" Then
    '        MsgBox("Info. is required...")
    '        Exit Sub
    '    End If
    '    ic.initialDBConnection()
    '    Me.txtSearchBy.Text = UCase(txtSearchBy.Text)
    '    dtEmployer = ic.get_employers(Me.txtSearchBy.Text)

    '    For i = 0 To dtEmployer.Rows.Count - 1
    '        Me.cbClients.Items.Add(dtEmployer.Rows(i).Item(1))
    '    Next

    'End Sub



    ' Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    'Dim ic As New General, dtEmployer As New DataTable
    'Dim i As Integer
    'If Me.txtSearchBy.Text = "" Then
    '    MsgBox("Info. is required...")
    '    Exit Sub
    'End If
    'ic.initialDBConnection()
    'Me.txtSearchBy.Text = UCase(txtSearchBy.Text)
    'dtEmployer = ic.getClientID(Me.cbClients.Text)

    'MsgBox("" & dtEmployer.Rows(0).Item(1).ToString)

    'For i = 0 To dtEmployer.Rows.Count - 1
    '    Me.cbClients.Items.Add(dtEmployer.Rows(i).Item(1))
    'Next

    ' End Sub


    Private Sub gridFiles_CellValueChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridFiles.CellValueChanged

        'Try

        '    If Me.gridFiles.Rows(e.RowIndex).Cells(1).Value = True Then
        '        MsgBox("Selected...")
        '        Exit Sub
        '    Else
        '        MsgBox("De-Selected...")
        '    End If
        'Catch ex As Exception
        '    Exit Sub
        'End Try


    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim rCount As Integer = 0, i As Integer = 0, selRow As Integer = 0
        rCount = Me.gridFiles.Rows.Count


        Do While i < rCount

            If gridFiles.Rows(i).Cells(1).Value = True Then
                selRow = selRow + 1
            Else
            End If


            i = i + 1
        Loop

        MsgBox("" & selRow.ToString & " Selected")

        '  Me.gridFiles.Rows(e.RowIndex).Cells(1).Value()


    End Sub


    Private Function getPeriod() As String

        If Year(Me.txtStartDate.Value) > Year(Me.txtEndDate.Value) Then
            Exit Function
        ElseIf Year(Me.txtStartDate.Value) = Year(Me.txtEndDate.Value) And Month(Me.txtStartDate.Value) > Month(Me.txtEndDate.Value) Then
            Exit Function
        End If

        If Month(Me.txtStartDate.Value) = Month(Me.txtEndDate.Value) And Year(Me.txtStartDate.Value) = Year(Me.txtEndDate.Value) Then


            Dim conDate As String = ""
            Dim month As Integer = CDate(Me.txtStartDate.Text).Date.Month



            Select Case month
                Case Is = "1"
                    conDate = "Jan" & Year(txtStartDate.Value).ToString

                Case Is = "2"
                    conDate = "Feb" & Year(txtStartDate.Value).ToString

                Case Is = "3"
                    conDate = "Mar" & Year(txtStartDate.Value).ToString

                Case Is = "4"
                    conDate = "Apr" & Year(txtStartDate.Value).ToString

                Case Is = "5"
                    conDate = "May" & Year(txtStartDate.Value).ToString

                Case Is = "6"
                    conDate = "Jun" & Year(txtStartDate.Value).ToString

                Case Is = "7"
                    conDate = "Jul" & Year(txtStartDate.Value).ToString

                Case Is = "8"
                    conDate = "Aug" & Year(txtStartDate.Value).ToString

                Case Is = "9"
                    conDate = "Sep" & Year(txtStartDate.Value).ToString

                Case Is = "10"
                    conDate = "Oct" & Year(txtStartDate.Value).ToString

                Case Is = "11"
                    conDate = "Nov" & Year(txtStartDate.Value).ToString

                Case Is = "12"
                    conDate = "Dec" & Year(txtStartDate.Value).ToString

            End Select


            ' Me.lstContDate.Items.Add(conDate)
            'addContDate(conDate)

            Return conDate


        ElseIf Month(Me.txtStartDate.Value) > Month(Me.txtEndDate.Value) Or Year(Me.txtStartDate.Value) <= Year(Me.txtEndDate.Value) Then

            ' addContDate(getMonthName(Month(txtStartDate.Value)) & Year(txtStartDate.Value).ToString & "-" & getMonthName(Month(txtEndDate.Value)) & Year(txtEndDate.Value).ToString)

            Return getMonthName(Month(txtStartDate.Value)) & Year(txtStartDate.Value).ToString & "-" & getMonthName(Month(txtEndDate.Value)) & Year(txtEndDate.Value).ToString

        End If



    End Function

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

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        Dim dt As New DataTable, counter As Integer = 0
        If Me.rdClient.Checked = True And Me.txtClientName.Text = "" Then
            MsgBox("Please Select Employer Name", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        dt = search_lodgment()
        gridFiles.Columns.Clear()
        gridFiles.Rows.Clear()
        gridFiles.ColumnCount = 11
        gridFiles.AllowUserToAddRows = False
        gridFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridFiles.Columns(0).HeaderText = "Lodgment ID"
        gridFiles.Columns(1).HeaderText = "Employer Name"
        gridFiles.Columns(1).Width = 200
        gridFiles.Columns(2).HeaderText = "Narration"
        gridFiles.Columns(2).Width = 200
        gridFiles.Columns(3).HeaderText = "Value Date"
        gridFiles.Columns(3).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridFiles.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        'DataGridViewCellStyle()
        gridFiles.Columns(4).HeaderText = "Transaction Date"
        gridFiles.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridFiles.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridFiles.Columns(5).HeaderText = "Schedule Type"
        gridFiles.Columns(6).HeaderText = "Schedule's Remark"
        gridFiles.Columns(7).HeaderText = "Contribution Period"
        gridFiles.Columns(8).HeaderText = "Lodgment Amount"
        gridFiles.Columns(8).DefaultCellStyle.Format = "###,0##.00"

        gridFiles.Columns(9).HeaderText = "Processed Amount"
        gridFiles.Columns(9).DefaultCellStyle.Format = "###,0##.00"

        gridFiles.Columns(10).HeaderText = "UnProcessed Amount"
        gridFiles.Columns(10).DefaultCellStyle.Format = "###,0##.00"

        ' For counter = 0 To dt.Rows.Count

        Do While counter < dt.Rows.Count
            '     dt.Rows(counter).Item("Description")
            Dim row As Object() = New Object() {dt.Rows(counter).Item("ID_JournalDetail"), dt.Rows(counter).Item("EmployerName"), dt.Rows(counter).Item("Description"), dt.Rows(counter).Item("ValueDate"), dt.Rows(counter).Item("TransactionDate"), dt.Rows(counter).Item("ScheduleType"), dt.Rows(counter).Item("CSD_Remarks"), dt.Rows(counter).Item("Contribution_Month_Year"), dt.Rows(counter).Item("Balance"), dt.Rows(counter).Item("Processed_Fund"), dt.Rows(counter).Item("Oustanding")}
            gridFiles.Rows.Add(row)

            If dt.Rows(counter).Item("EmployerName") Is DBNull.Value Then
                gridFiles.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            End If

            If dt.Rows(counter).Item("SchedulePath") Is DBNull.Value = False Then
                gridFiles.Rows(counter).DefaultCellStyle.ForeColor = Color.Green
            End If

            counter = counter + 1

        Loop

        ' Next

        Dim cmb As New DataGridViewButtonColumn
        '  cmb.Selected = False
        cmb.UseColumnTextForButtonValue = True
        cmb.Name = "Sel"
        cmb.Text = "Update For Schedule"
        cmb.HeaderText = "Update For Schedule"
        gridFiles.Columns.Add(cmb)


        Dim lnk As New DataGridViewButtonColumn
        lnk.UseColumnTextForButtonValue = True
        lnk.Name = "vwSchedule"
        lnk.Text = "View Schedule"
        lnk.HeaderText = "View Schedule"

        gridFiles.Columns.Add(lnk)


    End Sub

    Private Function search_lodgment() As DataTable


        Dim sql As String = ""
        Dim emp As String = "%" & Me.txtEmpName.Text & "%"
        Dim ttotal As Double = 0

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update", conn)
        myCommand.CommandType = CommandType.StoredProcedure


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
        myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
        myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

        Try



            If Me.rdEmpName.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = txtEmpName.Text

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0

            ElseIf Me.rdAmt.Checked = True Then



                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = CDbl(txtAmount.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0


            ElseIf Me.rdClient.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = CInt(lblClientID.Text)
            Else

                'myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                'myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                'myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                'myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 1


            End If



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

        Return Nothing

    End Function

    Private Sub txtClientName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClientName.LostFocus

        Dim ic As New General, dtEmployer As New DataTable
        Dim i As Integer
        If Me.txtClientName.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        ic.initialDBConnection()
        Me.txtClientName.Text = UCase(txtClientName.Text)
        dtEmployer = ic.get_employers(Me.txtClientName.Text, ic.getConnection)

        For i = 0 To dtEmployer.Rows.Count - 1
            Me.cbClients.Items.Add(dtEmployer.Rows(i).Item(1))
        Next

    End Sub

    Private Sub txtClientName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClientName.TextChanged

    End Sub


    Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbClients.SelectedIndexChanged

        Dim ic As New General, dtEmployer As New DataTable
        Dim i As Integer
        If Me.txtClientName.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        ic.initialDBConnection()
        Me.txtClientName.Text = UCase(txtClientName.Text)
        dtEmployer = ic.getClientID(Me.cbClients.Text)

        Me.lblClientID.Text = dtEmployer.Rows(0).Item(0).ToString

        For i = 0 To dtEmployer.Rows.Count - 1
            Me.cbClients.Items.Add(dtEmployer.Rows(i).Item(1))
        Next

    End Sub


    Private Sub gridFiles_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridFiles.CellContentClick



    End Sub

    Private Sub txtAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmount.LostFocus

        Try
            Dim amt As Double
            Me.txtAmount.Text = txtAmount.Text.Replace(",", "")
            amt = CDbl(txtAmount.Text)
        Catch ex As Exception
            txtAmount.Text = 0
        End Try

    End Sub

    Private Sub txtAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAmount.TextChanged

    End Sub

    Private Sub rdAmt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAmt.CheckedChanged

        If Me.rdAmt.Checked = True Then

            txtAmount.Enabled = True
            txtEmpName.Enabled = False
            txtClientName.Enabled = False
            cbClients.Enabled = False


        Else

            txtAmount.Enabled = False

        End If

    End Sub

    Private Sub rdEmpName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdEmpName.CheckedChanged

        If Me.rdEmpName.Checked = True Then

            txtEmpName.Enabled = True
            txtClientName.Enabled = False
            cbClients.Enabled = False


        Else

            txtEmpName.Enabled = False
            ' txtClientName.Enabled = False
            'cbClients.Enabled = False

        End If

    End Sub

    Private Sub rdClient_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdClient.CheckedChanged

        If Me.rdClient.Checked = True Then

            txtClientName.Enabled = True
            cbClients.Enabled = True

        Else


            txtClientName.Enabled = False
            cbClients.Enabled = False

        End If

    End Sub

    Private Sub frmScheduleLoader_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.txtAmount.Enabled = False
        Me.txtEmpName.Enabled = False
        Me.txtClientName.Enabled = False
        Me.cbClients.Enabled = False
        Me.rdAll.Checked = True

    End Sub
End Class