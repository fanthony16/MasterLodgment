
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class frmLogdProcessDetail
    Dim path_Active As String = "c:\LodgmentDetails\"
    Public status As Boolean, LID As String
    Private Sub frmStmtQuery_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.rdDate.Checked = True
        Me.rdAll.Checked = False
        If status = True Then
            load_gridd(LID)
        Else
            '  showMessage()
        End If
    End Sub
    Private Sub showMessage()

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        cmdUser = conn.CreateCommand
        Try

            Dim sb As New StringBuilder
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_unpdatedlodgments", conn)
            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.StoredProcedure



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "UnUpDated")
            dtUser = dsUser.Tables("UnUpDated")

            If dtUser.Rows.Count > 0 Then

                'Do While dtUser.Rows.Count > i
                '    sb.Append(dtUser.Rows(i).Item("ID_JournalDetail").ToString + " " + dtUser.Rows(i).Item("Description").ToString + " " + dtUser.Rows(i).Item("ValueDate").ToString + " " + dtUser.Rows(i).Item("Balance").ToString + " " + dtUser.Rows(i).Item("Processed_Fund").ToString + " " + dtUser.Rows(i).Item("Oustanding").ToString + " " + "<br/>")
                '    i = 1 + i
                'Loop

                'MsgBox("" & sb.ToString, , "Un-Updated Lodgement")

                'Dim a As New frmUpdateReportManual
                'a.UNUpdated(dsUser)
                'a.ShowDialog()
            Else

            End If




            '   DataGrid1.SetDataBinding(dsUser, "UnUpDated")





        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try


    End Sub

    Private Sub load_grid()
        Dim sql As String = ""
        Dim ttotal As Double = 0
        ' Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
        Dim emp As String = Me.txtLogdementID.Text
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getUploadDetails", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            If Me.rdDate.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
                myCommand.Parameters("@lodgementID").Value = txtLogdementID.Text


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
                myCommand.Parameters("@All").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
                myCommand.Parameters("@Dialy").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
                myCommand.Parameters("@ByDate").Value = 1

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
                myCommand.Parameters("@rtype").Value = 1


                'sql = "select  ID,Naration, Amount,D_ate as ProcessDate from LogdeProcessedDetaill where day(D_ate) >= '" & CDate(Me.txtStartDate.Text).Day & "' and month(D_ate) >= '" & CDate(Me.txtStartDate.Text).Month & "' and year(D_ate) >= '" & CDate(Me.txtStartDate.Text).Year & "' and  day(D_ate) <= '" & CDate(Me.txtEndDate.Text).Day & "' and month(D_ate) <= '" & CDate(Me.txtEndDate.Text).Month & "' and year(D_ate) <= '" & CDate(Me.txtEndDate.Text).Year & "' and ID = '" & emp & "' order by D_ate "

            ElseIf Me.rdAll.Checked = True Then

                'sql = "select ID,Naration, Amount,D_ate as ProcessDate from LogdeProcessedDetaill where ID =  '" & emp & "' order by D_ate "




                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
                myCommand.Parameters("@lodgementID").Value = txtLogdementID.Text


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
                myCommand.Parameters("@All").Value = 1


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
                myCommand.Parameters("@Dialy").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
                myCommand.Parameters("@ByDate").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
                myCommand.Parameters("@rtype").Value = 1




            ElseIf Me.rdDaily.Checked = True Then


                'sql = "select ID,Naration, Amount,D_ate from LogdeProcessedDetaill where day(D_ate) >= '" & CDate(Me.txtStartDate.Text).Day & "' and month(D_ate) >= '" & CDate(Me.txtStartDate.Text).Month & "' and year(D_ate) >= '" & CDate(Me.txtStartDate.Text).Year & "' and  day(D_ate) <= '" & CDate(Me.txtEndDate.Text).Day & "' and month(D_ate) <= '" & CDate(Me.txtEndDate.Text).Month & "' and year(D_ate) <= '" & CDate(Me.txtEndDate.Text).Year & "' order by D_ate "




                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
                myCommand.Parameters("@lodgementID").Value = ""


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
                myCommand.Parameters("@All").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
                myCommand.Parameters("@Dialy").Value = 1


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
                myCommand.Parameters("@ByDate").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
                myCommand.Parameters("@rtype").Value = 1






            Else
            End If

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "LogdeProcessedDetaill")
            dtUser = dsUser.Tables("LogdeProcessedDetaill")
            DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")

            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ", MsgBoxStyle.Information)
                DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            DataGrid1.AlternatingBackColor = Color.LightGray
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Public Sub load_gridd(ByVal lodgementID As String)

        Dim sql As String = ""
        Dim ttotal As Double = 0
      
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "select ID,Naration, Amount,D_ate as ProcessDate from LogdeProcessedDetaill where ID =  '" & lodgementID & "' order by D_ate "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "LogdeProcessedDetaill")
            dtUser = dsUser.Tables("LogdeProcessedDetaill")
            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ")
                Me.Close()
                DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            conn.Close()
            Me.txtLogdementID.Text = lodgementID
            Me.txtLogdementID.ReadOnly = True
            Me.txtLogdementID.BackColor = Color.White

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        load_grid()
    End Sub
    Private Sub Export_Data()
        Try
            If Directory.Exists(path_Active) Then
                Directory.Delete(path_Active, True)
                Directory.CreateDirectory(path_Active)
            Else
                Directory.CreateDirectory(path_Active)
            End If
            Dim sNWind As String = ""
            Dim i As Integer
            Dim conn As New ADODB.Connection()
            'conn.Open("DSN=ENPOWER;UID=sa;Pwd=masterclient")
            conn.Open(cont_string_rs)
            'cont_string_rs

            'Dim emp As String = "%" & Me.txtEmpName.Text & "%"
            Dim emp As String = Me.txtLogdementID.Text

            If Me.rdDate.Checked = True Then
                sNWind = "select  Naration, Amount,Description,D_ate from LogdeProcessedDetail where month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and ID =  '" & emp & "' "
            ElseIf Me.rdAll.Checked = True Then
                sNWind = "select Naration, Amount,Description,D_ate from LogdeProcessedDetail where ID =  '" & emp & "' "
            Else
            End If
            '            sNWind = "select * from ContributionSummaryReport order by 1"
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
            oBook.SaveAs(path_Active & "EmployerLodgment.xls")
            oSheet = Nothing
            oBook = Nothing
            rs.Close()
            oExcel.Quit()
            oExcel = Nothing
            GC.Collect()
            'Close the connection.
            conn.Close()
            ' LAGOS_SCHEDULE_LGA()
            MsgBox("Data Export Successful...")

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub btnLoad_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        'if me.rdDate me.rdAll 
        If rdDate.Checked = True And Me.txtLogdementID.Text = "" Then
            MsgBox("Please Enter Logdment ID", MsgBoxStyle.Information)
            Exit Sub
        ElseIf rdAll.Checked = True And Me.txtLogdementID.Text = "" Then
            MsgBox("Please Enter Logdment ID", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If
        load_grid()
    End Sub
    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Export_Data()
    End Sub



    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub

    Private Sub txtEndDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEndDate.ValueChanged

    End Sub

    Private Sub btnLoad_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoad.MouseHover
        Me.ToolTip1.SetToolTip(btnLoad, "Search")
    End Sub

    Private Sub rdDate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdDate.CheckedChanged

    End Sub
End Class














