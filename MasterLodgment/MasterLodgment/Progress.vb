Public Class Progress

    Public totalLodgment As Integer
    Public processdate As Date
    Public Event Status(ByVal updatedCounted As Integer)
    Public Event FinishedCounting(ByVal NumberOfUpdated As Integer)
    Public Event ReversalStatus(ByVal recordGenerateCount As Integer)
    Public Event ContributionBrakeDownStatus(ByVal recordGenerateCount As Integer)
    Public loopCount As Integer
    Dim updating As Integer = 0

    Sub PROGRESS()

        Try
            'Dim i As Integer = 0
            Do While getUpdated(processdate) <= totalLodgment
                '   MsgBox("" & getUpdated(processdate))
                updating = getUpdated(processdate)
                RaiseEvent Status(updating)
            Loop
            'Catch eof As IO.EndOfStreamException
            '    ' No action is necessary, the end of the stream has been reached.
        Catch ex As Exception
            ' Some kind of error occurred.
            ' MsgBox("Trying..." & ex.Message)
        Finally
            'mystream.Close() ' Close the file.
        End Try
        RaiseEvent FinishedCounting(updating)

    End Sub

    Function getUpdated(ByVal prosDate As Date) As Integer



        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Dim myCommand As SqlClient.SqlCommand
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable


        myCommand = New SqlClient.SqlCommand("ml_sp_updatingStatus", myConnection)
        myCommand.CommandTimeout = 1000
        myCommand.CommandType = CommandType.StoredProcedure

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))

        '  MsgBox("" & CDate(prosDate))

        myCommand.Parameters("@ProcessDate").Value = CDate(prosDate)

        ' MsgBox("" & CDate(txtProcessDate.Value).Date)


        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "updateStatus")
        dtUser = dsUser.Tables("updateStatus")
        '      MsgBox("" & (dtUser.Rows(0).Item(0)))
        Return dtUser.Rows(0).Item(0)
        ' processDate = Me.txtProcessDate.Text





    End Function
    Function getBrakeDownGenerated(ByVal clientID As Integer) As Integer

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection("data Source=t-ENPOWER;Initial Catalog=enpower;User ID=ibs;Pwd=vaug;Connect Timeout=1000")
        myConnection.Open()
        Dim myCommand As SqlClient.SqlCommand
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable





        myCommand = New SqlClient.SqlCommand("select (select count(*) from lagosreportfemi where txtusername = '" & UName & "') as Generated,(select count(*) txtidno from memberinformationview where pkiclientid = '" & clientID & "') as TotalRecord", myConnection)


        ' myCommand = New SqlClient.SqlCommand("select count(*) from LagosReportFemi where txtUserName = '" & UName & "'", myConnection)
        myCommand.CommandTimeout = 1000
        myCommand.CommandType = CommandType.Text
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "LagosReportFemi")
        dtUser = dsUser.Tables("LagosReportFemi")
        loopCount = dtUser.Rows(0).Item(0)
        Do While loopCount < dtUser.Rows(0).Item(1)
            'loopCount = loopCount + 1
            RaiseEvent ContributionBrakeDownStatus(dtUser.Rows(0).Item(0))
            getBrakeDownGenerated(clientID)

        Loop


        'If dtUser.Rows(0).Item(0) < dtUser.Rows(0).Item(1) Then
        '    RaiseEvent ContributionBrakeDownStatus(dtUser.Rows(0).Item(0))
        'Else
        'End If


        Return dtUser.Rows(0).Item(0)

        myConnection.Close()

    End Function


End Class
