Imports System.IO
Imports Microsoft.Office.Interop
Public Class frmSummaryReport
    Dim path_Active As String = "c:\MasterLodgmentSummary\"
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient"
    Private Sub generate()
        Dim DBConnection As String = cont_string_rs
        Dim sql As String
        Dim d_date As String = ""
        Dim mon As String = ""
        Dim yr As Integer = 0
        Dim mnt As Integer = 1
        yr = Year(Me.txtdate.Text)


        Try
            Do While mnt <= 12
                'sql = "select  LocalAmount,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding,Balance from ContributionControl where month(ValueDate) = '" & Month(txtdate.Text) & "' and year(ValueDate) = '" & Year(txtdate.Text) & "' "


                sql = "select  LocalAmount,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding,Balance from ContributionControl where month(ValueDate) = '" & mnt & "' and year(ValueDate) = '" & yr & "' "
                Dim Conn As New ADODB.Connection, rs As New ADODB.Recordset, daTitles As New OleDb.OleDbDataAdapter, i As Integer, tlodge As Double, tsch As Double, tcsv As Double, trev As Double, tbalance As Double, trefund As Double, tproces As Double, d As Double, toutsta As Double, rcount As Double
                tsch = 0
                tcsv = 0
                trev = 0
                tlodge = 0
                tbalance = 0
                trefund = 0
                tproces = 0
                toutsta = 0
                rcount = 0
                Dim dsTitles As New DataSet("ContributionControl")
                Conn.Open(DBConnection, "", "", -1)
                rs.Open(sql, DBConnection, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockBatchOptimistic, 1)
                'If rs.EOF Then
                If rs.RecordCount = 0 Then
                    MsgBox("No Record Available...")
                    Exit Sub
                End If
                rs.MoveFirst()
                rcount = rs.RecordCount
                i = rs.RecordCount - 1
                Do While i >= 0
                    tlodge = tlodge + rs.Fields.Item("LocalAmount").Value
                    tbalance = tbalance + rs.Fields.Item("Balance").Value
                    tsch = tsch + rs.Fields.Item("CSD_Schedule").Value
                    tcsv = tcsv + rs.Fields.Item("CSV_Verification").Value
                    trev = trev + rs.Fields.Item("Reversals").Value
                    trefund = trefund + rs.Fields.Item("Refunds").Value
                    tproces = tproces + rs.Fields.Item("Processed_Fund").Value
                    toutsta = toutsta + rs.Fields.Item("Oustanding").Value
                    i = i - 1

                    rs.MoveNext()
                Loop

                tsch = rcount - tsch
                tcsv = rcount - tcsv

                'd = Month(Me.txtdate.Text)
                d = mnt
                Select Case d
                    Case Is = "1"
                        mon = "January"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "2"
                        mon = "February"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "3"
                        mon = "March"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "4"
                        mon = "April"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "5"
                        mon = "May"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "6"
                        mon = "June"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "7"
                        mon = "July"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "8"
                        mon = "August"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "9"
                        mon = "September"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "10"
                        mon = "October"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "11"
                        mon = "November"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                    Case Is = "12"
                        mon = "December"
                        d_date = mon & " " & Year(Me.txtdate.Text)
                End Select
                Conn.Close()

                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm = myCon.CreateCommand
                myComm.CommandText = "insert into ContributionSummaryReport values ('" & d & "','" & d_date & "','" & tlodge & "','" & tsch & "','" & tcsv & "','" & trev & "','" & trefund & "','" & tbalance & "','" & tproces & "','" & toutsta & "' )"

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()
                mnt = mnt + 1
            Loop
            MsgBox("Summary Completed...", , "Master Lodgment")
        Catch ex As Exception
            'MsgBox("" & ex.Message)
            MsgBox("Summary Exist for Specified Month..", , "Master Lodgment")
        End Try

    End Sub
    Private Sub btnAnalyse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnalyse.Click
        generate()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Private Sub ex_port()
        Try
            If Directory.Exists(path_Active) Then
                Directory.Delete(path_Active, True)
                Directory.CreateDirectory(path_Active)
            Else
                Directory.CreateDirectory(path_Active)
            End If
            Dim sNWind As String, i As Integer
            Dim conn As New ADODB.Connection()
            'conn.Open("DSN=ENPOWER;UID=sa;Pwd=masterclient")
            conn.Open(cont_string_rs)
            'cont_string_rs

            sNWind = "select * from ContributionSummaryReport order by 1"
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
            oBook.SaveAs(path_Active & "MasterLodgmentSummary.xls")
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
    Private Sub btnExport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExport.Click
        ex_port()
    End Sub
    Private Sub del_ete()
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm = myCon.CreateCommand
            myComm.CommandText = "delete from dbo.ContributionSummaryReport"

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            MsgBox("Summary Deleted...", , "Master Lodgment")
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        del_ete()
    End Sub
End Class