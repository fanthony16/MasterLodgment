Public Class ReconInformation
    Dim rtotal As Double
    Property RecordTotal() As Double

        Get
            RecordTotal = rtotal
        End Get

        Set(ByVal Value As Double)

            rtotal = Value

        End Set
    End Property
    Public Function getEnpowerReconsData(ByVal valDate As Date, ByVal status As Integer) As DataTable
        Dim con As New SqlClient.SqlConnection
        Dim mydbCon As New DbConnection
        Dim myCommand As New SqlClient.SqlCommand
        Dim dtuser As New DataTable
        Dim dsUser As New DataSet
        Dim daUser As New SqlClient.SqlDataAdapter

        'mydbCon.ServerName = "p-enpower"
        'mydbCon.DatabaseName = "Moneybook_Fund"
        'mydbCon.Password = "vaug"
        'mydbCon.UserName = "ibs"
        'con = mydbCon.con
        
        con.ConnectionString = cont_string
        con.Open()

        Try

            myCommand = New SqlClient.SqlCommand("ml_sp_getEmpowerFeeVat", con)
            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@effectDate", SqlDbType.DateTime))
            myCommand.Parameters("@effectDate").Value = CDate(valDate)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            myCommand.Parameters("@Status").Value = status


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "EnpowerFeeVate")
            dtuser = dsUser.Tables("EnpowerFeeVate")



            Dim i As Integer, ttotal As Double

            If dtuser.Columns.Count = 3 Then

                Do While i < dtuser.Rows.Count
                    ttotal = ttotal + (dtuser.Rows(i).Item(2))
                    i = i + 1
                Loop
            Else

                Do While i < dtuser.Rows.Count
                    ttotal = ttotal + (dtuser.Rows(i).Item(2) + dtuser.Rows(i).Item(3))
                    i = i + 1
                Loop


            End If
            Me.rtotal = 0
            Me.rtotal = ttotal
            Return dtuser
        Catch ex As Exception
            MsgBox("" & ex.Message)

        Finally
            con.Close()
            con = Nothing
            dtuser = Nothing
            myCommand = Nothing
        End Try


    End Function
    Public Function getIBSReconsData(ByVal JournalID As Integer, ByVal status As Integer) As DataTable

        Dim con As New SqlClient.SqlConnection
        Dim mydbCon As New DbConnection
        Dim myCommand As New SqlClient.SqlCommand
        Dim dtuser As New DataTable
        Dim dsUser As New DataSet
        Dim daUser As New SqlClient.SqlDataAdapter
        'mydbCon.ServerName = "p-enpower"
        'mydbCon.DatabaseName = "Moneybook_Fund"
        'mydbCon.Password = "vaug"
        'mydbCon.UserName = "ibs"
        'con = mydbCon.con
        con.ConnectionString = cont_string
        con.Open()
        Try

            myCommand = New SqlClient.SqlCommand("ml_sp_getGLFeeRecons", con)
            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@JournalID", SqlDbType.Int))
            myCommand.Parameters("@JournalID").Value = JournalID

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@status", SqlDbType.Int))
            myCommand.Parameters("@status").Value = status

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "FeeVat")
            dtuser = dsUser.Tables("FeeVat")

            con.Close()


            Dim i As Integer, ttotal As Double



            Do While i < dtuser.Rows.Count
                ttotal = ttotal + (dtuser.Rows(i).Item(2))
                i = i + 1
            Loop

            Me.rtotal = 0
            Me.rtotal = ttotal

            Return dtuser

        Catch ex As Exception

        Finally

            con.Close()
            con = Nothing
            dtuser = Nothing
            myCommand = Nothing

        End Try


    End Function

End Class
