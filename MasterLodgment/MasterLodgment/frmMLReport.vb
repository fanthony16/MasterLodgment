Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class frmMLReport
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient;Connect Timeout=720"
    Dim path_Active As String = "c:\MLReports\"
    Dim timea As String
    Dim ddate As New Date
    Dim r As New ArrayList
            
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        MLunAssignedLodgmentGT4()
        MLunAssignedLodgmentBTW2AND4()
        MLAssignedLodgmentNoSchGT4()
        MLAssignedLodgmentNoSchBTW2AND4()
        MLAssignedLodgmentSchNoCSVGT7()
        MLAssignedLodgmentSchNoCSVBTW4AND7()
        MLAssignedLodgmentSchCSVunProGT2()
        MLAssignedLodgmentSchCSVunProLT70()

    End Sub
    Private Sub MLAssignedLodgmentSchNoCSVGT7()
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLAssignedLodgmentSchNoCSVGT7", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0

            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item(0).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(1).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(2).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(3).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(4).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(5).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(6).ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLAssignedLodgmentSchNoCSVGT7_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception

            errorMsg("MLAssignedLodgmentSchNoCSVGT7", ex)

        Finally
            myConnection.Close()
            '            MLAssignedLodgmentSchNoCSVBTW4AND7()

        End Try

    End Sub
    Private Sub MLunAssignedLodgmentGT4()
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLunAssignedLodgmentGT4", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0

            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item("TotalCount").ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item("TotalLodgment").ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLunAssignedLodgmentGT4_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception
            'Dim timea As String
            'Dim errddate As New Date
            'errddate = DateTime.Now
            'timea = errddate.ToString
            'Dim stError As New StringBuilder
            'stError.AppendLine()
            'stError.Append(ex.Message.ToString & " " & timea)
            'My.Computer.FileSystem.WriteAllText("C:\temp\" & errddate.Date & "_" & "log.txt", stError.ToString, True)
            errorMsg("MLunAssignedLodgmentGT4", ex)
        Finally
            myConnection.Close()
            'MLAssignedLodgmentNoSchGT4()
        End Try
    End Sub
    Private Sub MLAssignedLodgmentNoSchGT4()

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLAssignedLodgmentNoSchGT4", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0
            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item(0).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(1).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(2).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(3).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(4).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(5).ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLAssignedLodgmentNoSchGT4_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception
            'Dim timea As String
            'Dim ddate As New Date
            'ddate = DateTime.Now
            'timea = ddate.ToString
            'Dim stError As New StringBuilder
            'stError.AppendLine()
            'stError.Append(ex.Message.ToString & " " & timea)
            'My.Computer.FileSystem.WriteAllText("C:\temp\" & ddate.Date & "_" & "log.txt", stError.ToString, True)
            errorMsg("MLAssignedLodgmentNoSchGT4", ex)
        Finally
            myConnection.Close()
            '            MLAssignedLodgmentSchNoCSVGT7()

        End Try

    End Sub
    Private Sub MLAssignedLodgmentNoSchBTW2AND4()

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLAssignedLodgmentNoSchBTW2AND4", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0
            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item(0).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(1).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(2).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(3).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(4).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(5).ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLAssignedLodgmentNoSchBTW2AND4_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception
            'Dim timea As String
            'Dim ddate As New Date
            'ddate = DateTime.Now
            'timea = ddate.ToString
            'Dim stError As New StringBuilder
            'stError.AppendLine()
            'stError.Append(ex.Message.ToString & " " & timea)
            'My.Computer.FileSystem.WriteAllText("C:\temp\" & ddate.Date & "_" & "log.txt", stError.ToString, True)
            errorMsg("MLAssignedLodgmentNoSchBTW2AND4", ex)
        Finally
            myConnection.Close()
            ' MLAssignedLodgmentSchCSVunProGT2()

        End Try

    End Sub
    Private Sub MLAssignedLodgmentSchCSVunProLT70()
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLAssignedLodgmentSchCSVunProLT70%", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0
            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item(0).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(1).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(2).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(3).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(4).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(5).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(6).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(7).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(8).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(9).ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLAssignedLodgmentSchCSVunProLT70_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception

            errorMsg("MLAssignedLodgmentSchCSVunProLT70", ex)

        Finally
            myConnection.Close()
            '     MLAssignedLodgmentNoSchBTW2AND4()
        End Try
    End Sub
    Private Sub MLAssignedLodgmentSchCSVunProGT2()
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLAssignedLodgmentSchCSVunProGT2", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0
            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item(0).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(1).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(2).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(3).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(4).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(5).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(6).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(7).ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLAssignedLodgmentSchCSVunProGT2_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception

            errorMsg("MLAssignedLodgmentSchCSVunProGT2", ex)

        Finally
            myConnection.Close()
            MLAssignedLodgmentNoSchBTW2AND4()
        End Try
    End Sub
    Private Sub MLAssignedLodgmentSchNoCSVBTW4AND7()
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLAssignedLodgmentSchNoCSVBTW4AND7", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0
            Do While i < catDS.Tables(0).Columns.Count
                str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            str.Remove(str.Length - 1, 1)
            str.AppendLine()
            i = 0
            Do While i < catDS.Tables(0).Rows.Count
                str.Append(catDS.Tables(0).Rows(i).Item(0).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(1).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(2).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(3).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(4).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(5).ToString() & ",")
                str.Append(catDS.Tables(0).Rows(i).Item(6).ToString())
                str.AppendLine()
                i = i + 1
            Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLAssignedLodgmentSchNoCSVBTW4AND7_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception

            errorMsg("MLAssignedLodgmentSchNoCSVBTW4AND7", ex)

        Finally
            myConnection.Close()
            '            MLAssignedLodgmentNoSchBTW2AND4()
        End Try
    End Sub
    Private Sub MLunAssignedLodgmentBTW2AND4()
        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Directory.CreateDirectory(path_Active)
        Try
            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("MLunAssignedLodgmentBTW2AND4", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "contributioncontrol")
            Dim str As New StringBuilder
            Dim i As Integer = 0
            Dim ttotal As Double = 0
            'Do While i < catDS.Tables(0).Columns.Count
            '    str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
            '    i = i + 1
            'Loop
            Do While i < catDS.Tables(0).Rows.Count
                ttotal = ttotal + catDS.Tables(0).Rows(i).Item(0)
                'str.Append(catDS.Tables(0).Columns(i).ColumnName & ",")
                i = i + 1
            Loop
            'str.Remove(str.Length - 1, 1)
            'str.AppendLine()
            str.Append("TotalCount", "TotalAmount")
            str.AppendLine()
            i = 0

            str.Append(catDS.Tables(0).Rows.Count & ",")
            str.Append(ttotal.ToString())
            ' str.AppendLine()

            'Do While i < catDS.Tables(0).Rows.Count
            '    str.Append(catDS.Tables(0).Rows(i).Item("TotalCount").ToString() & ",")
            '    str.Append(catDS.Tables(0).Rows(i).Item("TotalLodgment").ToString())
            '    str.AppendLine()
            '    i = i + 1
            'Loop
            ddate = DateTime.Now.Date
            My.Computer.FileSystem.WriteAllText("C:\temp\MLunAssignedLodgmentBTW2AND4_" & ddate.Date & ".csv", str.ToString, False)
        Catch ex As Exception

            errorMsg("MLunAssignedLodgmentBTW2AND4", ex)

        Finally
            myConnection.Close()

            '            MLunAssignedLodgmentGT4()
        End Try
    End Sub
    Private Sub errorMsg(ByVal msg As String, ByVal e As Exception)
        Dim timea As String
        Dim ddate As New Date
        ddate = DateTime.Now
        timea = ddate.ToString
        Dim stError As New StringBuilder
        stError.AppendLine()
        stError.Append(e.Message.ToString & " " & timea)
        My.Computer.FileSystem.WriteAllText("C:\temp\" & ddate.Date & "_" & "log.txt", stError.ToString & " " & msg, True)
    End Sub


    Private Sub frmMLReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        '   MsgBox("" & DateAdd(DateInterval.Day, 1, Date.Now))

        'Dim sql As String = ""
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'Dim i As Integer = 0
        'cmdUser = conn.CreateCommand
        'Try
        '    'select dbo.fn_IsWeekDay(convert(DATETIME,'2010-08-08'))
        '    sql = "select pkiClientID,txtClientname from Enpower_midas.dbo.tblclients where txtEMailAddress Is Not null "
        '    cmdUser.CommandText = sql
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "tblclients")
        '    dtUser = dsUser.Tables("tblclients")
        '    Do While i < dtUser.Rows.Count
        '        '  clientInfo.Clear()
        '        ' clientID = dtUser.Rows(i).Item("pkiClientID")
        '        '  clientInfo.Add(dtUser.Rows(i).Item("pkiClientID"))
        '        ' clientInfo.Add(dtUser.Rows(i).Item("txtClientname"))
        '        If getEnrollStatus(dtUser.Rows(i).Item("pkiClientID")) = True Then


        '        Else

        '        End If
        '        i = i + 1
        '        '  lPStatus = lPStatus + 1
        '    Loop



        '    conn.Close()
        'Catch ex As Exception
        '    MsgBox("" & ex.Message)
        'End Try



    End Sub
End Class