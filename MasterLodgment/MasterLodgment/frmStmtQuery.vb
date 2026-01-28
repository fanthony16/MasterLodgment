Imports System.IO
Imports Microsoft.Office.Interop

Public Class frmStmtQuery
   
    Dim path_Active As String = "c:\EmployerLodgment\"
    Private Sub frmStmtQuery_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.rdDate.Checked = True
        Me.rdAll.Checked = False
    End Sub
    Private Sub load_grid()
        Dim emp As String = "%" & Me.txtEmpName.Text & "%"
        Dim sql As String = ""
        Dim ttotal As Double = 0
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
            If Me.rdDate.Checked = True Then
                sql = "select  ValueDate, LocalAmount,Description,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding from ContributionControl where month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Description like  '" & emp & "' order by ValueDate "
            ElseIf Me.rdAll.Checked = True Then
                sql = "select ValueDate, LocalAmount,Description,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding from ContributionControl where Description like  '" & emp & "' order by ValueDate "
            Else
            End If
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ")
                DataGrid1.SetDataBinding(dsUser, "ContributionControl")
                Exit Sub
            Else
            End If
            DataGrid1.SetDataBinding(dsUser, "ContributionControl")
            conn.Close()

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

            Dim emp As String = "%" & Me.txtEmpName.Text & "%"

            If Me.rdDate.Checked = True Then
                sNWind = "select  LocalAmount,Description,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding,ValueDate from ContributionControl where month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Description like  '" & emp & "' "
            ElseIf Me.rdAll.Checked = True Then
                sNWind = "select ValueDate, LocalAmount,Description,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding from ContributionControl where Description like  '" & emp & "' "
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
        load_grid()
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Export_Data()
    End Sub

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub

    Private Sub txtEmpName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpName.TextChanged

    End Sub
End Class














