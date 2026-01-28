Public Class Subplan
    Dim conn As SqlClient.SqlConnection
    Dim cmdUser As New SqlClient.SqlCommand
    Dim daUser As New SqlClient.SqlDataAdapter
    Dim dsUser As New DataSet
    Dim dtUser As New DataTable
    Dim myCon As New DbConnection

    Public Sub initialDBConnection()
        myCon.ServerName = "."
        myCon.DatabaseName = "RMAS"
        myCon.UserName = "ibs"
        myCon.Password = "vaug"
        conn = myCon.con
    End Sub
    Public Sub initialDBConnectionPD()
        conn = New SqlClient.SqlConnection
        myCon = New DbConnection
        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "Enpower"
        myCon.UserName = "ibs"
        myCon.Password = "vaug"
        conn = myCon.con
    End Sub

    Public Sub updateSubplan(ByVal subplanID As String, ByVal emailStatus As Integer)

        Using conn

            conn.Open()
            Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
            cmdUser = conn.CreateCommand()
            cmdUser.Transaction = sqlTran

            Try

                cmdUser.CommandText = "update  RMAS.dbo.tblSubplan set intEmailStatus = '" & emailStatus & "' where txtSubplanID = '" & subplanID & "'"
                cmdUser.ExecuteNonQuery()

                sqlTran.Commit()
                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                MsgBox("" & ex.Message)
                Console.WriteLine(ex.Message)

                Try

                    sqlTran.Rollback()

                Catch exRollback As Exception

                    Console.WriteLine(exRollback.Message)
                End Try

            Finally
                conn.Close()

            End Try
        End Using


    End Sub

    Public Sub updateSubplan(ByVal subplanID As String, ByVal RCNumber As String)

        Using conn

            conn.Open()
            Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
            cmdUser = conn.CreateCommand()
            cmdUser.Transaction = sqlTran

            Try

                cmdUser.CommandText = "update  RMAS.dbo.tblSubplan set txtRCNumber = '" & RCNumber & "' where txtSubplanID = '" & subplanID & "'"
                cmdUser.ExecuteNonQuery()

                sqlTran.Commit()
                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                MsgBox("" & ex.Message)
                Console.WriteLine(ex.Message)

                Try

                    sqlTran.Rollback()

                Catch exRollback As Exception

                    Console.WriteLine(exRollback.Message)
                End Try

            Finally
                conn.Close()

            End Try
        End Using


    End Sub


    Public Sub updateDummy(ByVal clientID As Integer, ByVal suplanID As String, ByVal suplanName As String)

        Using conn ' As New SqlClient.SqlConnection(connectionString)

            conn.Open()
            Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
            cmdUser = conn.CreateCommand()
            cmdUser.Transaction = sqlTran

            Try

                cmdUser.CommandText = "update  moneybook_fund.dbo.tblClients set txtclientname ='" & suplanName & "', txtaltClientname = '" & suplanName & "',txtsubplanid = '" & suplanID & "',txtpaye = '" & suplanID & "', txtsarsno = '" & suplanID & "' where pkiclientID = '" & clientID & "'"
                cmdUser.ExecuteNonQuery()

                sqlTran.Commit()
                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                MsgBox("" & ex.Message)
                Console.WriteLine(ex.Message)

                Try

                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    Console.WriteLine(exRollback.Message)
                End Try

            Finally
                conn.Close()
                'cmdUser = Nothing
            End Try
        End Using


    End Sub

    Public Function getEmployerCodes(ByVal employerName) As DataSet
        Dim emp As String = "%" & employerName & "%"
        Using conn

            Try

                conn.Open()
                dtUser = New DataTable
                dsUser = New DataSet
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "select employer_code ,employer_name from Enpower.dbo.pencom_employer_codes where employer_name  like '" & emp & "'"
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "pencom_employer_codes")
                dtUser = dsUser.Tables("pencom_employer_codes")

                Return dsUser
            Catch ex As Exception
                MsgBox("" & ex.Message)
            Finally

                conn.Close()
            End Try



        End Using

    End Function



    Public Function getDummyClients() As DataSet

        Using conn

            Try

                conn.Open()
                dtUser = New DataTable
                dsUser = New DataSet
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "select (cast (0 as bit)) as BoolColumn,* from moneybook_fund.dbo.tblclients where txtclientname like '%dummy%'"
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "tblclients")
                dtUser = dsUser.Tables("tblclients")

                Return dsUser

            Catch ex As Exception
                MsgBox("" & ex.Message)
            Finally

                conn.Close()

            End Try



        End Using

    End Function


    Public Function getSuplan(ByVal status As Integer, ByVal subplanID As String) As DataSet
        Using conn
            Try

                conn.Open()
                dtUser = New DataTable
                dsUser = New DataSet

                cmdUser = conn.CreateCommand
                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getSuplan", conn)
                myCommand.CommandType = CommandType.StoredProcedure
                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
                myCommand.Parameters("@Status").Value = status

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@SubplanID", SqlDbType.VarChar))
                myCommand.Parameters("@SubplanID").Value = status

                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "Subplan")
                dtUser = dsUser.Tables("Subplan")

                Return dsUser
            Catch ex As Exception
                MsgBox("" & ex.Message)
            Finally

                conn.Close()
            End Try


        End Using
    End Function


    Public Sub updateEmployerCode(ByVal subplanID As String, ByVal employerCode As String, ByVal employerName As String)

        Using conn ' As New SqlClient.SqlConnection(connectionString)

            conn.Open()
            Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
            cmdUser = conn.CreateCommand()
            cmdUser.Transaction = sqlTran

            Try

                'If isSub = 0 Then
                cmdUser.CommandText = "update  moneybook_fund.dbo.tblclients set txtsarsno ='" & employerCode & "', txtpaye = '" & employerCode & "',txtaltclientname = '" & employerName & "' where txtsubplanid = '" & subplanID & "'"
                cmdUser.ExecuteNonQuery()



                cmdUser.CommandText = _
                  "update tblSubplan set blnEmployerCode = 1 where txtSubplanID = '" & subplanID & "'"
                cmdUser.ExecuteNonQuery()
                sqlTran.Commit()

                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                MsgBox("" & ex.Message)
                Console.WriteLine(ex.Message)

                Try

                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    Console.WriteLine(exRollback.Message)
                End Try

            Finally
                conn.Close()
                'cmdUser = Nothing
            End Try
        End Using


    End Sub
    Public Function get_LGA(ByVal symbol As String) As DataSet

        Using conn

            conn.Open()
            dsUser = New DataSet
            dtUser = New DataTable

            Try

                cmdUser = conn.CreateCommand


                cmdUser.CommandText = "SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & symbol & "' order by NAME "
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "prglga")
                dtUser = dsUser.Tables("prglga")
                
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
            Finally
                conn.Close()

            End Try

        End Using

        Return dsUser
    End Function

    Public Function get_LGA_Name(ByVal symbol As String) As String

        Using conn

            conn.Open()
            dsUser = New DataSet
            dtUser = New DataTable

            Try

                cmdUser = conn.CreateCommand

                cmdUser.CommandText = "SELECT Name FROM prglga where Name =  '" & symbol & "' order by NAME "
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "prglga")
                dtUser = dsUser.Tables("prglga")


            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
            Finally
                conn.Close()

            End Try
            Return dtUser.Rows(0).Item(0).ToString()
        End Using


    End Function

    Public Function get_state() As DataSet

        Using conn

            Try

                conn.Open()
                dtUser = New DataTable
                dsUser = New DataSet
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "SELECT Name,Symbol FROM prgstate where THE_COUNTRY_FK = '145' order by Name "
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "prgstate")
                dtUser = dsUser.Tables("prgstate")


            Catch ex As Exception

                '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally

                conn.Close()

            End Try

        End Using
        Return dsUser

    End Function



    Public Sub enterSubplan(ByVal subplanID As String, ByVal suplanName As String, ByVal groupSubplanID As String, ByVal isSub As Integer, ByVal txtUser As String, ByVal serialnum As Integer, ByVal serialID As Integer, ByVal sectorcode As String, ByVal rcNo As String, ByVal address1 As String, ByVal address2 As String, ByVal address3 As String, ByVal state As String, ByVal lga As String)

        Using conn ' As New SqlClient.SqlConnection(connectionString)

            conn.Open()
            Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
            cmdUser = conn.CreateCommand()
            cmdUser.Transaction = sqlTran

            Try

                If isSub = 0 Then
                    cmdUser.CommandText = "update  tblSectors set SerialNum ='" & serialnum & "', SerialID = '" & serialID & "' where SectorCode = '" & sectorcode & "'"
                    cmdUser.ExecuteNonQuery()
                Else

                End If

                cmdUser.CommandText = _
                  "INSERT INTO tblSubplan(txtSubplanID,txtSubplanName,dteCreated,txtGroupSubplan,blnSubgroup,CreatedUser,txtRCNumber,txtAddress1,txtAddress2,txtAddress3,txtState,txtLGA) VALUES('" & subplanID & "','" & suplanName & "','" & Now() & "','" & groupSubplanID & "','" & isSub & "','o-taiwo','" & rcNo & "','" & address1 & "','" & address2 & "','" & address3 & "','" & state & "','" & lga & "')"

                cmdUser.ExecuteNonQuery()
                sqlTran.Commit()

                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                MsgBox("" & ex.Message)
                Console.WriteLine(ex.Message)

                Try

                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    Console.WriteLine(exRollback.Message)
                End Try

            Finally
                conn.Close()
                'cmdUser = Nothing
            End Try
        End Using


    End Sub
    Public Function getCharacter(ByVal character As Integer) As Char


        Select Case character

            Case Is = 1
                Return "A"
            Case Is = 2
                Return "B"
            Case Is = 3
                Return "C"
            Case Is = 4
                Return "D"
            Case Is = 5
                Return "E"
            Case Is = 6
                Return "F"
            Case Is = 7
                Return "G"
            Case Is = 8
                Return "H"
            Case Is = 9
                Return "I"
            Case Is = 10
                Return "J"
            Case Is = 11
                Return "K"

            Case Is = 12
                Return "L"

            Case Is = 13
                Return "M"
            Case Is = 14
                Return "N"
            Case Is = 15
                Return "0"
            Case Is = 16
                Return "P"
            Case Is = 17
                Return "Q"
            Case Is = 18
                Return "R"
            Case Is = 19
                Return "S"
            Case Is = 20
                Return "T"
            Case Is = 21
                Return "U"
            Case Is = 22
                Return "V"
            Case Is = 23
                Return "W"
            Case Is = 24
                Return "X"
            Case Is = 25
                Return "Y"
            Case Is = 26
                Return "Z"
            Case Is = 27
                Return "Z"
        End Select

        'Return Nothing
    End Function

    Public Function getNextSubplan(ByVal subCode As String) As DataSet
        Using conn
            Try

                conn.Open()
                dtUser = New DataTable
                dsUser = New DataSet
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "select isnull(serialNum,0)+1 as NextSerial,isnull(SerialID,0)+1 as NextID,* from  tblSectors where sectorCode = '" & subCode & "'"
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "tblSectors")
                dtUser = dsUser.Tables("tblSectors")

                Return dsUser

                ' Return CInt(dtUser.Rows(0).Item("NextCode"))
            Catch ex As Exception
                MsgBox("" & ex.Message)
            Finally

                conn.Close()
            End Try


        End Using
        ' Return Nothing
    End Function
    Public Function getEmployers(ByVal employerName As String) As DataSet
        Dim emp As String = "%" & employerName & "%"
        dsUser = New DataSet
        Using conn

            conn.Open()
            Try
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "SELECT pkiClientID,txtClientName,txtsubplanid,(select count(*) from rmas..tblSubplan where txtGroupSubplan = a.txtsubplanid) + 1 as NextGroupID   FROM moneybook_fund.dbo.tblclients a where txtClientName like '" & emp & "'order by txtClientName"
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "tblclients")
                dtUser = dsUser.Tables("tblclients")


                Return dsUser


            Catch ex As Exception

                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
            Finally
                conn.Close()
                'cmdUser = Nothing
                'daUser = Nothing
                'dsUser = Nothing
                'dtUser = Nothing
            End Try

        End Using

    End Function

    Public Function getSector(ByVal sectorName As String) As DataSet

        Using conn



            Try

                conn.Open()
                dsUser = New DataSet
                cmdUser = conn.CreateCommand
                If sectorName <> "" Then
                    cmdUser.CommandText = "select SectorCode,SectorName,ID_Sector from tblSectors where SectorName = '" & RTrim(LTrim(sectorName)) & "'"



                ElseIf sectorName = "" Then
                    cmdUser.CommandText = "select SectorCode,SectorName,ID_Sector from tblSectors"
                End If

                cmdUser.CommandType = CommandType.Text
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "tblSectors")
                dtUser = dsUser.Tables("tblSectors")


                Return dsUser

            Catch ex As Exception


            Finally
                conn.Close()
                'cmdUser = Nothing
                'daUser = Nothing
                'dsUser = Nothing
                'dtUser = Nothing

            End Try


        End Using





    End Function


    Public Sub createSector(ByVal ID_Sector As Integer, ByVal sectorCode As String, ByVal sectorName As String, ByVal id As Integer)


        Using conn ' As New SqlClient.SqlConnection(connectionString)

            conn.Open()
            Dim sqlTran As SqlClient.SqlTransaction = conn.BeginTransaction()
            cmdUser = conn.CreateCommand()
            cmdUser.Transaction = sqlTran

            Try
                ' Execute two separate commands.
                'command.CommandText = _
                '  "INSERT INTO ScrapReason(Name) VALUES('Wrong size')"
                'command.ExecuteNonQuery()

                cmdUser.CommandText = _
                  "INSERT INTO tblSectors(ID_Sector,SectorCode,SectorName,SerialNum) VALUES('" & ID_Sector & "','" & sectorCode & "','" & sectorName & "','" & id & "')"
                cmdUser.ExecuteNonQuery()
                sqlTran.Commit()

                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                MsgBox("" & ex.Message)
                Console.WriteLine(ex.Message)

                Try

                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    Console.WriteLine(exRollback.Message)
                End Try

            Finally
                conn.Close()
                'cmdUser = Nothing
            End Try
        End Using


    End Sub

    'Property Set_a() As Integer
    '    Get
    '        Set_a = a
    '    End Get
    '    Set(ByVal Value As Integer)
    '        a = Value
    '    End Set
    'End Property
    'Property Set_b() As Integer
    '    Get
    '        Set_b = b
    '    End Get
    '    Set(ByVal Value As Integer)
    '        b = Value
    '    End Set
    'End Property

    'Property Set_b() As Integer
    '    Get
    '        Set_b = b
    '    End Get
    '    Set(ByVal Value As Integer)
    '        b = Value
    '    End Set
    'End Property


End Class
