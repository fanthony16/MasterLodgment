Imports System.Text.RegularExpressions
Public Class General

    'Private cont_string As String
    Dim conn As New SqlClient.SqlConnection
    Dim mconn As New SqlClient.SqlConnection
    Dim pconn As New SqlClient.SqlConnection
    Dim dsUser As New DataSet
    Dim cmdUser As New SqlClient.SqlCommand
    Dim daUser As New SqlClient.SqlDataAdapter
    Dim dtUser As New DataTable
    Dim myCon As New DbConnection
    'Dim con_string As String = "data Source=" & server & ";Initial Catalog=" & Dbase & ";Connection Timeout=2000;User ID=ibs;Pwd=vaug"



    Function EmailAddressCheck(ByVal emailAddress As String) As Boolean
        Dim pattern As String = "^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"
        Dim emailAddressMatch As Match = Regex.Match(emailAddress, pattern)
        If emailAddressMatch.Success Then
            EmailAddressCheck = True

        Else
            EmailAddressCheck = False

        End If
    End Function

    Public Function getConnection() As SqlClient.SqlConnection

        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "Enpower"
        myCon.UserName = "ibs"
        myCon.Password = "vaug"
        mconn = myCon.con
        mconn.Open()
        Return mconn

    End Function
    Public Function getIBSConnection() As SqlClient.SqlConnection
        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "Moneybook_Fund"
        myCon.UserName = "ibs"
        myCon.Password = "vaug"
        mconn = myCon.con
        mconn.Open()
        Return mconn
    End Function

    Public Function getPSAConnection() As SqlClient.SqlConnection
        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "pencom_standalone"
        myCon.UserName = "enpoweruser"
        myCon.Password = "lppfabeta"
        pconn = myCon.con
        pconn.Open()
        Return pconn
    End Function

    Public Sub initialDBConnection()
        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "Moneybook_Fund"
        myCon.UserName = "ibs"
        myCon.Password = "vaug"
        mconn = myCon.con
        mconn.Open()
    End Sub
    Public Sub initialPDBConnection()
        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "Enpower_midas"
        myCon.UserName = "ibs"
        myCon.Password = "vaug"
        conn = myCon.con
        conn.Open()
    End Sub
    Public Sub initialPSAConnection()
        myCon.ServerName = "p-enpower"
        myCon.DatabaseName = "Pencomstandalone"
        myCon.UserName = "enpoweruser"
        myCon.Password = "lppfabeta"
        pconn = myCon.con
        pconn.Open()
    End Sub
    Public Sub CloseConnection()
        Try

        Catch ex As Exception

        Finally
            conn.Close()
        End Try


    End Sub
    Public Sub CloseMConnection()
        Try

        Catch ex As Exception

        Finally
            mconn.Close()
        End Try


    End Sub

    Public Sub ClosePConnection()
        Try

        Catch ex As Exception

        Finally
            pconn.Close()
        End Try


    End Sub

    Public Sub insertPayout(ByVal dtePayoutDate As Date, ByVal dteAccountingDate As Date, ByVal dteAccountingDateEnd As Date, ByVal txtIDno As String, ByVal intMemberID As Integer, ByVal numPV As Double, ByVal intDescriptionID As Integer, ByVal txtSurname As String, ByVal txtOthername As String, ByVal txtbatchref As String, ByVal intlodgmentID As Integer, ByVal numGross As Double)
        ' Using mconn


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand
        'mconn.Open()
        Try
            myCommand.Connection = mconn
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblPayoutDetails] ([dtePayoutDate],[dteAccountingDate],[dteAccountingDateEnd],[txtIDno],[intMemberID],[numPV],[intDescriptionID],[txtSurname],[txtOthername],[txtbatchref],[intlodgmentID],[numGross]) VALUES('" & dtePayoutDate & "','" & dteAccountingDate & "','" & dteAccountingDateEnd & "','" & txtIDno & "','" & intMemberID & "','" & numPV & "','" & intDescriptionID & "','" & txtSurname & "','" & txtOthername & "','" & txtbatchref & "','" & intlodgmentID & "','" & numGross & "')"



            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

            ' mconn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
        ' End Using

    End Sub

    Public Function getStates() As DataTable


        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Name,StateID FROM prgstate where THE_COUNTRY_FK = '145' order by Name "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            Return dtUser


        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        'conn.Close()

    End Function
    Public Function getLGACode(ByVal Name As String) As String

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from prgLGA where name = '" & Name & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            Return dtUser.Rows(0).Item("LgaCode").ToString

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try



    End Function

    Public Function getStateName(ByVal code As String) As String

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from prgstate where SYMBOL = '" & code & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")

            Return dtUser.Rows(0).Item("Name").ToString

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try



    End Function

    Public Function getStateCode(ByVal Name As String) As String

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from prgstate where name = '" & Name & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")

            Return dtUser.Rows(0).Item("SYMBOL").ToString

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try



    End Function
    Public Function getLGAName(ByVal code As String) As String

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from prglga where LgaCode = '" & code & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")

            Return dtUser.Rows(0).Item("Name")

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        ' conn.Close()


    End Function
    Public Function getLGA(ByVal Name As String) As DataTable

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from prglga where stateid = (select stateid from prgstate where name ='" & Name & "') order by NAME asc"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")

            Return dtUser

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        ' conn.Close()


    End Function

    Public Function get_next_of_kin() As DataTable

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct txtBeneficiaryType FROM tblBeneficiaryTypes"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblBeneficiaryTypes")
            dtUser = dsUser.Tables("tblBeneficiaryTypes")

            Return dtUser

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try

    End Function


    Public Sub mergedlodgmentUploadReversal(ByVal intlodgmentID As Integer, ByVal amt As Double, ByVal batchRef As String, ByVal memberID As Integer, ByVal uName As String)

        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser, daaUser As New SqlClient.SqlDataAdapter
            Dim dsUser, dssUser As New DataSet
            Dim dtUser, dttUser As New DataTable
            Dim i As Integer = 0, uploadAmt As Decimal = 0

            uploadAmt = amt

            Dim j As Integer = 0
            dttUser = New DataTable
            dssUser = New DataSet
            daaUser = New SqlClient.SqlDataAdapter
            cmdUser.Connection = mconn
            cmdUser.CommandText = "select id_journaldetail,Processed_Fund,description,balance,oustanding from ContributionControl where intMasterLodgmentID = '" & intlodgmentID & "' order by Processed_Fund desc"
            cmdUser.CommandType = CommandType.Text
            daaUser.SelectCommand = cmdUser
            daaUser.Fill(dssUser, "contributioncontrol")
            dttUser = dssUser.Tables("contributioncontrol")

            Do While j < dttUser.Rows.Count


                If dttUser.Rows(j).Item("Processed_Fund") > uploadAmt And uploadAmt > 0 Then

                    cmdUser = New SqlClient.SqlCommand
                    cmdUser.Connection = mconn
                    cmdUser.CommandText = "update moneybook_fund.dbo.ContributionControl set processed_fund = isnull(processed_fund,0) - '" & uploadAmt & "',Oustanding = Oustanding + '" & uploadAmt & "' where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"
                    cmdUser.CommandType = CommandType.Text
                    cmdUser.ExecuteNonQuery()


                    Dim mUploadAmt As Double = 0 - uploadAmt
                    cmdUser = New SqlClient.SqlCommand
                    cmdUser.Connection = mconn
                    cmdUser.CommandText = "insert into LogdeProcessedDetaill (ID,Naration,Amount,Description,D_ate,U_ser,User_PostDate) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & dttUser.Rows(j).Item("description") & "','" & mUploadAmt & "','Auto Reversal Update','" & Now.Date & "','" & uName & "' ,'" & Now & "')"
                    cmdUser.CommandType = CommandType.Text
                    cmdUser.ExecuteNonQuery()


                    cmdUser = New SqlClient.SqlCommand
                    cmdUser.Connection = mconn
                    cmdUser.CommandText = "update moneybook_fund.dbo.tblPayoutDetails set blnUpdate = 1, txtUser ='" & uName & "',dteMLUpdated = '" & Now.Date & "' where intlodgmentID = '" & intlodgmentID & "' and txtbatchref = '" & batchRef & "' and intMemberID = '" & memberID & "'"

                    cmdUser.CommandType = CommandType.Text
                    cmdUser.ExecuteNonQuery()

                    uploadAmt = uploadAmt - uploadAmt

                ElseIf uploadAmt - dttUser.Rows(j).Item("Processed_Fund") > 0 And uploadAmt > 0 Then


                    cmdUser = New SqlClient.SqlCommand
                    cmdUser.Connection = mconn
                    cmdUser.CommandText = "update moneybook_fund.dbo.ContributionControl set processed_fund = 0,Oustanding = balance  where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"
                    cmdUser.CommandType = CommandType.Text
                    cmdUser.ExecuteNonQuery()


                    Dim myUploadAmt As Double = 0 - dttUser.Rows(j).Item("processed_fund")
                    cmdUser = New SqlClient.SqlCommand
                    cmdUser.Connection = mconn
                    cmdUser.CommandText = "insert into LogdeProcessedDetaill (ID,Naration,Amount,Description,D_ate,U_ser,User_PostDate) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & dttUser.Rows(j).Item("description") & "','" & myUploadAmt & "','Auto Reversal Update','" & Now.Date & "','" & uName & "' ,'" & Now & "')"
                    cmdUser.CommandType = CommandType.Text
                    cmdUser.ExecuteNonQuery()



                    cmdUser = New SqlClient.SqlCommand
                    cmdUser.Connection = mconn
                    cmdUser.CommandText = "update moneybook_fund.dbo.tblPayoutDetails set blnUpdate = 1, txtUser ='" & uName & "',dteMLUpdated = '" & Now.Date & "' where intlodgmentID = '" & intlodgmentID & "' and txtbatchref = '" & batchRef & "' and intMemberID = '" & memberID & "'"
                    cmdUser.CommandType = CommandType.Text
                    cmdUser.ExecuteNonQuery()


                    uploadAmt = uploadAmt - dttUser.Rows(j).Item("processed_fund")


                End If

                j = j + 1
            Loop



        Catch ex As Exception
            MsgBox("" & ex.Message)
            '  getUpdateSummary(processDate)
            '  errorMsg("MasterLodgement AutoUpdate", ex)
        Finally

        End Try



    End Sub

    Public Function getPINfromfile(ByVal strFilePath As String, ByVal fileName As String) As ArrayList

        Dim ary As New ArrayList

        ' Reader to read from the file
        'Dim sr As New System.IO.StreamReader("LocalFile.csv" Or "Localfile.txt")
        Dim strfilename As String = strFilePath & "\" & fileName
        '  Me.txtfileName.Text = strfilename
        Dim sr As New System.IO.StreamReader(strfilename)
        Do While sr.Peek <> -1 ' Is -1 when no data exists on the next line of the CSV file

            ary.Add(sr.ReadLine)

        Loop

        ' NOTE: If you wish to parse the data inside the array,
        ' loop through all elements, use the String.Split() method
        ' delimited by a comma (for CSV).

        ary.TrimToSize()
        ' MsgBox("PIN Size    " & ary.Count)
        ' PINs.Clear()
        Return ary


    End Function

    Public Sub lodgmentUploadReversal(ByVal intlodgment As Integer, ByVal amt As Double, ByVal status As Integer, ByVal uName As String)

        Try

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_updatelodgementLive", mconn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)

            myCommand.Parameters("@lodgmentID").Value = intlodgment


            myCommand.Parameters.Add("@UpdateAmt", SqlDbType.Decimal)
            myCommand.Parameters("@UpdateAmt").Value = amt


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
            myCommand.Parameters("@ProcessDate").Value = Date.Now.Date


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UStatus", SqlDbType.Int))
            myCommand.Parameters("@UStatus").Value = status


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Narration", SqlDbType.VarChar))
            myCommand.Parameters("@Narration").Value = ""


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Comment", SqlDbType.VarChar))
            myCommand.Parameters("@Comment").Value = "Automated Upload Reversal"


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            myCommand.Parameters("@User").Value = uName


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.VarChar))
            myCommand.Parameters("@ClientID").Value = ""


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@batchRef", SqlDbType.VarChar))
            myCommand.Parameters("@batchRef").Value = ""



            myCommand.Parameters.Add(New SqlClient.SqlParameter("@updateType", SqlDbType.Bit))
            myCommand.Parameters("@updateType").Value = 1

            myCommand.ExecuteNonQuery()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub


    Public Function getBatchForUpdate(ByVal view As Integer) As DataTable


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        initialPDBConnection()
        initialDBConnection()
        Try
            If view = 0 Then

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select top 100 txtbatchref,intlodgmentid,numGross,intMemberID from tblPayoutDetails where blnupdate = 0 ", mconn)
                myCommand.CommandType = CommandType.Text
                myCommand.CommandTimeout = "2000"
                daUser.SelectCommand = myCommand

            ElseIf view = 1 Then

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select txtbatchref,intlodgmentid,numGross,intMemberID from tblPayoutDetails where blnupdate = 0 ", mconn)
                myCommand.CommandType = CommandType.Text
                myCommand.CommandTimeout = "2000"
                daUser.SelectCommand = myCommand
            End If
            daUser.Fill(dsUser, "PayoutDetails")
            dtUser = dsUser.Tables("PayoutDetails")

            Return dtUser
            'conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            'conn.Close()
        End Try


        '    Return Nothing


        ' End Using

    End Function


    Public Function getCSVForUpdate(ByVal batchref As String) As DataTable


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select dtePayoutDate as Payoutdate,dteAccountingDate as dteAccountingDate,dteAccountingDateEnd as dteAccountingDateEnd,txtIDno as PIN,intMemberID as fkimemberID,numPV as Unit, 1 as UnitPrice, intDescriptionID as DescriptionID,txtSurname as Surname,txtOthername as FirstName, intlodgmentID,numGross,txtbatchref from tblPayoutDetails where blnUpdate = 0 and txtbatchref = @batchref ", mconn)
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Batchref", SqlDbType.VarChar))
            myCommand.Parameters("@Batchref").Value = batchref

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "PayoutDetails")
            dtUser = dsUser.Tables("PayoutDetails")

            Return dtUser
            'conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            'conn.Close()
        End Try


        '    Return Nothing


        ' End Using

    End Function



    Public Sub updatePayoutMLUpdate(ByVal intlodgmentID As Integer, ByVal txtbatchref As String, ByVal intMemberID As Integer, ByVal uName As String)


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("update tblPayoutDetails set blnUpdate = 1,dteMLUpdated = '" & Date.Now & "' where txtbatchref = '" & txtbatchref & "' and blnUpdate = 0 and intlodgmentID = '" & intlodgmentID & "' and intMemberID = '" & intMemberID & "' and txtUser ='" & uName & "' ", mconn)
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

        End Try


    End Sub
    Public Sub resetTemptbl()
        Try
            Me.initialDBConnection()
            'mconn.Open()
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("delete from tmpPayout", mconn)
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()
            ' mconn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try

    End Sub
    Public Function getContributionUpload(ByVal batchref As String, ByVal payOutDate As Date, ByVal narrationID As Integer, ByVal effectiveDate As Date, ByVal retrievalType As Integer) As DataTable
        Using conn

            'conn.Open()
            ' MsgBox("Enters General")
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_generatePayout", mconn)
                myCommand.CommandType = CommandType.StoredProcedure
                myCommand.CommandTimeout = "2000"
                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Batchref", SqlDbType.VarChar))
                myCommand.Parameters("@Batchref").Value = batchref

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
                myCommand.Parameters("@ProcessDate").Value = CDate(payOutDate)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@NarrationID", SqlDbType.Int))
                myCommand.Parameters("@NarrationID").Value = narrationID

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@MemberIDs", SqlDbType.Int))
                myCommand.Parameters("@MemberIDs").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteEffectivedate", SqlDbType.DateTime))
                myCommand.Parameters("@dteEffectivedate").Value = effectiveDate

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@RetrievalType", SqlDbType.Int))
                myCommand.Parameters("@RetrievalType").Value = retrievalType

                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "PayOut")
                dtUser = dsUser.Tables("PayOut")

                Return dtUser
                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing


        End Using

    End Function

    Public Function getPayOutPins() As DataTable

        Using conn

            'conn.Open()

            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select * from tmpPayout", mconn)
                myCommand.CommandType = CommandType.Text
                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "PayOut")
                dtUser = dsUser.Tables("PayOut")

                Return dtUser
                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing


        End Using

    End Function

    Public Function getContributionUnprocessedInterestDetails(ByVal startDate As Date, ByVal endDate As Date) As DataTable

        Using mconn

            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getReconslodgement", mconn)
                myCommand.CommandType = CommandType.StoredProcedure
                myCommand.CommandTimeout = "2000"

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.VarChar))
                myCommand.Parameters("@StartDate").Value = startDate

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
                myCommand.Parameters("@EndDate").Value = endDate

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@type", SqlDbType.Char))
                myCommand.Parameters("@type").Value = "F"



                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "AccruedInterest")
                dtUser = dsUser.Tables("AccruedInterest")

                Return dtUser
                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing


        End Using

    End Function


    Public Function getContributionInterestDetails(ByVal startDate As Date, ByVal endDate As Date) As DataTable

        Using mconn

            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getAllocationInterestDetails", mconn)
                myCommand.CommandType = CommandType.StoredProcedure
                myCommand.CommandTimeout = "2000"
                myCommand.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.VarChar))
                myCommand.Parameters("@StartDate").Value = startDate

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
                myCommand.Parameters("@EndDate").Value = endDate




                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "AccruedInterest")
                dtUser = dsUser.Tables("AccruedInterest")

                Return dtUser
                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing


        End Using

    End Function


    Public Function getContributionUpload(ByVal batchref As String, ByVal payOutDate As Date, ByVal narrationID As Integer, ByVal memberids As Integer, ByVal effectivedate As Date, ByVal retrievalType As Integer) As DataTable

        Using conn

            'conn.Open()

            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_generatePayout", mconn)
                myCommand.CommandType = CommandType.StoredProcedure
                myCommand.CommandTimeout = "2000"
                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Batchref", SqlDbType.VarChar))
                myCommand.Parameters("@Batchref").Value = batchref

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
                myCommand.Parameters("@ProcessDate").Value = CDate(payOutDate)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@NarrationID", SqlDbType.Int))
                myCommand.Parameters("@NarrationID").Value = narrationID

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@MemberIDs", SqlDbType.Int))
                myCommand.Parameters("@MemberIDs").Value = memberids

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteEffectivedate", SqlDbType.DateTime))
                myCommand.Parameters("@dteEffectivedate").Value = effectivedate

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@RetrievalType", SqlDbType.Int))
                myCommand.Parameters("@RetrievalType").Value = retrievalType
                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "PayOut")
                dtUser = dsUser.Tables("PayOut")

                Return dtUser
                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing


        End Using

    End Function

    Public Function getMemberID(ByVal PIN As String) As Integer
        initialPDBConnection()
        Using conn

            'conn.Open()

            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try

                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select pkiMemberID from enpower_midas.dbo.memberinformationview where txtidno = '" & PIN & "' and fkiclientparentid = 2", conn)
                myCommand.CommandType = CommandType.Text
                myCommand.CommandTimeout = "2000"


                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "memberinformationview")
                dtUser = dsUser.Tables("memberinformationview")
                If dtUser.Rows.Count = 0 Then
                    Return 0
                ElseIf dtUser.Rows.Count > 0 Then
                    Return dtUser.Rows(0).Item(0)
                End If



                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing

        End Using

    End Function

    Public Function getPaymentTypes() As DataTable

        Using conn

            'conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try
                cmdUser = conn.CreateCommand
                cmdUser.CommandTimeout = 2000
                cmdUser.CommandText = "select pkiMemberPaymentsTypeID,txtDescription from dbo.tblMemberPaymentsTypes where txtdescription is not null"
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "MemberPayment")
                dtUser = dsUser.Tables("MemberPayment")
                Return dtUser
                'conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                'conn.Close()
            End Try


            Return Nothing


        End Using



    End Function

    Public Function isMergered(ByVal lodgmentID As Integer) As Boolean

        ' Using mconn


        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = mconn.CreateCommand
            cmdUser.CommandText = "select id_journaldetail from moneybook_fund.dbo.ContributionControl where intMasterLodgmentID  = '" & lodgmentID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "contributioncontrol")
            dtUser = dsUser.Tables("contributioncontrol")

            If dtUser.Rows.Count > 1 Then
                Return True
            ElseIf dtUser.Rows.Count = 0 Then
                Return False
            End If



        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

        End Try

        '  End Using


    End Function


    Public Function getContribution(ByVal lodgmentID As Integer) As DataTable

        ' Using mconn

        'conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            cmdUser = mconn.CreateCommand
            cmdUser.CommandText = "select * from moneybook_fund.dbo.ContributionControl where id_journaldetail = '" & lodgmentID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "contributioncontrol")
            dtUser = dsUser.Tables("contributioncontrol")
            Return dtUser

            'conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            'conn.Close()
        End Try


        Return Nothing






    End Function
    Public Function getClientByID(ByVal clientID As Integer) As DataTable

        '  Using conn

        ' conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = mconn.CreateCommand
            cmdUser.CommandText = "select top 1 pkiClientID,txtsubplanid,txtClientName from Enpower_midas.dbo.tblclients where pkiclientid = '" & clientID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Return dtUser
            'conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            'conn.Close()
        End Try


        Return Nothing


        '  End Using



    End Function

    Public Function getClientID(ByVal clientName As String) As DataTable

        Using conn

            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            Try
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "select top 1 pkiClientID,txtsubplanid from Enpower_midas.dbo.tblclients where txtClientName = '" & clientName & "'"
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "tblclients")
                dtUser = dsUser.Tables("tblclients")
                Return dtUser
                conn.Close()
            Catch ex As Exception
                MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

            Finally
                conn.Close()
            End Try


            Return Nothing


        End Using



    End Function
    Public Function getPenaltyReversals(ByVal status As String) As DataTable
        ' Using conn
        conn.ConnectionString = cont_string
        conn.Open()
        ' Dim emp As String = "%" & employerName & "%"
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            If status = "Z" Then
                cmdUser.CommandText = "select pkiReversalID,fkiId_journalDetail, (select description from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as Narration,(select valuedate from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as Valuedate,(select PanaltyPaid from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as PenaltyPaid ,(select dbo.getClientName(employer_code) from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as ClientName,numReversal ,txtComment from tblPenaltyReversal b "
            Else
                cmdUser.CommandText = "select pkiReversalID,fkiId_journalDetail, (select description from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as Narration,(select valuedate from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as Valuedate,(select PanaltyPaid from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as PenaltyPaid ,(select dbo.getClientName(employer_code) from ContributionControl where id_journaldetail = b.fkiId_journaldetail) as ClientName,numReversal ,txtComment from tblPenaltyReversal b where txtStatus = '" & status & "'"
            End If


            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")


            Return dtUser


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            conn.Close()
        End Try

        Return Nothing

        '  End Using

    End Function

    Public Function get_employers(ByVal employerName As String, ByVal con As SqlClient.SqlConnection) As DataTable



        Dim emp As String = "%" & employerName & "%"
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "SELECT pkiClientID,txtClientName FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")


            Return dtUser


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            con.Close()
        End Try

        Return Nothing



    End Function

    Public Function getAwaitingPIN(ByVal subplanID As Integer, ByVal con As SqlClient.SqlConnection) As DataTable


        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "SELECT SEX,MEMBER_OTHER_NAMES,MEMBER_FIRSTNAME,MEMBER_LAST_NAME,MEMBER_TITLE,MEMBER_PHONE,MEMBER_EMAIL,NameofOrganisation,Designation,MEMBER_REG_NUM,RecordStatus,uploadCount FROM pencom_standalone.dbo.employee where EmployerCode = '" & subplanID & "'  order by MEMBER_LAST_NAME"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Employee")
            dtUser = dsUser.Tables("Employee")

            Return dtUser

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            con.Close()
        End Try

        Return Nothing



    End Function


    Public Function get_employers(ByVal employerName As String, ByVal con As SqlClient.SqlConnection, ByVal status As Integer) As DataTable



        Dim emp As String = "%" & employerName & "%"
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            'cmdUser.CommandText = "SELECT txtsarsno,txtClientName,txtaltClientName FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "' and txtsarsno = txtsubplanid order by txtClientName"

            cmdUser.CommandText = "SELECT txtsarsno,txtClientName,txtaltClientName FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "' and txtsarsno = txtsubplanid order by txtClientName"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")


            Return dtUser


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            con.Close()
        End Try

        Return Nothing



    End Function

    Public Sub updateEmployerCode(ByVal employerCode As String, ByVal employerName As String, ByVal subplan As Integer, ByVal con As SqlClient.SqlConnection)




        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_updateEmployercode", con)
            myCommand.CommandType = CommandType.StoredProcedure
            myCommand.CommandTimeout = "2000"
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@employerCode", SqlDbType.VarChar))
            myCommand.Parameters("@employerCode").Value = employerCode

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@employerName", SqlDbType.VarChar))
            myCommand.Parameters("@employerName").Value = employerName

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@subplanID", SqlDbType.Int))
            myCommand.Parameters("@subplanID").Value = subplan

            myCommand.ExecuteNonQuery()

            'daUser.SelectCommand = myCommand
            'daUser.Fill(dsUser, "PayOut")
            'dtUser = dsUser.Tables("PayOut")

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

        End Try


    End Sub

    Public Function get_employerCode(ByVal employerName As String, ByVal con As SqlClient.SqlConnection) As DataTable

        Dim emp As String = "%" & employerName & "%"
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "SELECT employer_code,employer_name  FROM enpower.dbo.pencom_employer_codes where employer_name like '" & emp & "'order by employer_name"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "pencom_employer_codes")
            dtUser = dsUser.Tables("pencom_employer_codes")


            Return dtUser


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            con.Close()
        End Try

        Return Nothing

    End Function

    Public Sub insertPenaltyReversal(ByVal ID As Integer, ByVal amt As Double, ByVal comment As String, ByVal UName As String)
        'Using conn

        conn.ConnectionString = cont_string
        conn.Open()
        'Dim emp As String = "%" & employerName & "%"
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            'cmdUser = conn.CreateCommand
            cmdUser.CommandText = "insert into tblPenaltyReversal (fkiId_journalDetail,numReversal,txtComment,txtUsers) values ('" & ID & "','" & amt & "','" & comment & "','" & UName & "')"

            cmdUser.CommandType = CommandType.Text
            cmdUser.Connection = conn
            cmdUser.ExecuteNonQuery()
            'conn.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            conn.Close()
        End Try

        '        End Using

    End Sub


End Class


