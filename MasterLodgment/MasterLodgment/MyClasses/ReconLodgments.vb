Public Class ReconLodgments
    Private cont_string As String
    Dim conn As New SqlClient.SqlConnection
    Dim dsUser As New DataSet
    Dim cmdUser As New SqlClient.SqlCommand
    Dim daUser As New SqlClient.SqlDataAdapter
    'Dim dsUser As New DataSet
    Dim dtUser As New DataTable

    Public Function getClientID(ByVal cont_string As String, ByVal clientName As String) As Integer

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select pkiClientID,txtsubplanid from Enpower_midas.dbo.tblclients where txtClientName = '" & clientName & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Return CInt(dtUser.Rows(0).Item(0))
            conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


        Return Nothing
    End Function


    Public Sub calCulateInterest(ByVal calDate As Date, ByVal cont_string As String)


        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            cmdUser = conn.CreateCommand


            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_calculateInterate", conn)
            myCommand.CommandType = CommandType.StoredProcedure



            myCommand.Parameters.Add(New SqlClient.SqlParameter("@InterestRunDate", SqlDbType.Date))
            myCommand.Parameters("@InterestRunDate").Value = calDate


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Adhoc", SqlDbType.Bit))
            myCommand.Parameters("@Adhoc").Value = 1

            myCommand.ExecuteNonQuery()


          

        Catch ex As Exception

        Finally

            cmdUser = Nothing
            daUser = Nothing
            dsUser = Nothing
            dtUser = Nothing

        End Try


    End Sub




    Public Function getLodgmentInterest(ByVal cont_string As String, ByVal ClientID As Integer, ByVal startdate As Date, ByVal enddate As Date, ByVal AccountType As Char, ByVal rtype As Integer) As DataSet


        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            cmdUser = conn.CreateCommand


            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getInterest", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
            myCommand.Parameters("@ClientID").Value = ClientID


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            myCommand.Parameters("@StartDate").Value = CDate(startdate)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
            myCommand.Parameters("@EndDate").Value = CDate(enddate)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@AccountType", SqlDbType.Char))
            myCommand.Parameters("@AccountType").Value = AccountType

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
            myCommand.Parameters("@rtype").Value = rtype

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionInterest")
            dtUser = dsUser.Tables("ContributionInterest")
            ' SaveData = dtUser
            Return dsUser

        Catch ex As Exception

        Finally

            cmdUser = Nothing
            daUser = Nothing
            dsUser = Nothing
            dtUser = Nothing

        End Try
        Return Nothing

    End Function

    Public Function getInterestDetail(ByVal cont_string As String, ByVal ID As Integer) As DataSet

        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            cmdUser = conn.CreateCommand

            ' Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("with tab as (select csvrowid, sum(interestPerPerson)TotalInterest from tblContributionInterest c, tblcsvrows d where id_journaldetail = '" & ID & "' and csvrowid = pkicsvrowid and d.dteUploadInAccounts is null group by csvrowid)select * ,(select txtemployeeName from tblcsvrows where pkicsvrowid = a.csvrowid ) as name,(select numTotalContribution from tblcsvrows where pkicsvrowid = a.csvrowid ) as TotalCont,(select txRSAPin from tblcsvrows where pkicsvrowid = a.csvrowid ) as PIN from tab a", conn)

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select txtEmployeeName as FullName,txRSAPin as PIN,(isnull(numTotalContribution,0)) as Contribution from enpower_midas.dbo.tblcsvrows where intLodgmentID ='" & ID & "' and dteUploadInAccounts is null", conn)


            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblContributionInterest")
            dtUser = dsUser.Tables("tblContributionInterest")







            Return dsUser



        Catch ex As Exception

        Finally

            cmdUser = Nothing
            daUser = Nothing
            dsUser = Nothing
            dtUser = Nothing

        End Try


        Return Nothing
    End Function


    Public Sub saveRate(ByVal rateID As Integer, ByVal amount As Double, ByVal dteDate As Date, ByVal SDate As Date, ByVal EDate As Date, ByVal userName As String, ByVal Status As Integer, ByVal curStatus As Integer)

        Dim dsUser As New DataSet
        dsUser = getRates(rateID)


        conn = New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
        cmdUser = conn.CreateCommand
        cmdUser.Transaction = sqlTran

        Try


            If dsUser.Tables(0).Rows.Count > 0 Then


                cmdUser.CommandText = "update tblContributionInterestSetup set Status = 1 where ID_Interest = '" & rateID & "'"
                cmdUser.ExecuteNonQuery()

            Else

                If curStatus = 1 Then

                    cmdUser.CommandText = "insert into tblContributionInterestSetup  values ('" & amount & "', '" & dteDate & "', '" & SDate & "', null ,'" & userName & "','" & Status & "')"

                ElseIf curStatus = 0 Then

                    cmdUser.CommandText = "insert into tblContributionInterestSetup  values ('" & amount & "', '" & dteDate & "', '" & SDate & "', '" & EDate & "','" & userName & "','" & Status & "')"

                End If


            End If

            cmdUser.CommandType = CommandType.Text
            cmdUser.Connection = conn
            cmdUser.ExecuteNonQuery()
            sqlTran.Commit()
            conn.Close()

        Catch ex As Exception

            Console.WriteLine(ex.Message)

            Try

                sqlTran.Rollback()

            Catch exRollback As Exception

                Console.WriteLine(exRollback.Message)

            Finally

            End Try
        Finally

            ' getEntry()
            conn = Nothing
            cmdUser = Nothing
            sqlTran = Nothing

        End Try



    End Sub
    Public Function getRates(ByVal ID As Integer) As DataSet
        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select * from tblContributionInterestSetup where ID_Interest = '" & ID & "'", conn)
            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblContributionInterestSetup")
            dtUser = dsUser.Tables("tblContributionInterestSetup")

            conn.Close()
            Return dsUser

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

            cmdUser = Nothing
            daUser = Nothing
            dsUser = Nothing
            dtUser = Nothing

        End Try
    End Function

    Public Function getRates() As DataSet
        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        conn = New SqlClient.SqlConnection
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select * from tblContributionInterestSetup", conn)
            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblContributionInterestSetup")
            dtUser = dsUser.Tables("tblContributionInterestSetup")

            conn.Close()
            Return dsUser



        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

            cmdUser = Nothing
            daUser = Nothing
            dsUser = Nothing
            dtUser = Nothing

        End Try
    End Function

    Public Function getLodgments(ByVal conts As String, ByVal sdate As Date, ByVal edate As Date, ByVal clientID As Integer) As DataSet

        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable

        Try

            cont_string = conts
            conn.ConnectionString = cont_string
            conn.Open()

            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getReconslodgement", conn)
            myCommand.CommandType = CommandType.StoredProcedure



            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(sdate)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(edate)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
            myCommand.Parameters("@ClientID").Value = clientID


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@type", SqlDbType.Char))
            myCommand.Parameters("@type").Value = "A"


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            ' SaveData = dtUser
            Return dsUser

        Catch ex As Exception

        Finally
            cmdUser = Nothing
            daUser = Nothing
            dsUser = Nothing
            dtUser = Nothing
        End Try

    End Function

    Property connectString() As String
        Get
            connectString = cont_string
        End Get
        Set(ByVal Value As String)
            cont_string = Value
        End Set
    End Property

End Class
