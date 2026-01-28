Module PenModule
    Public scheduleUpdate, CSVUpdate, MLImports, UploadUpdate, SysAdmin, riskSystem, riskClasslevel, RefundMod, uAutoUpdate, reverseMod, dataUpdateMod, telethonMod, accessLevel, secondLevelMOD, NSITFMod, Recons As Integer
    Public sourceID As String
    Public aryPictures As New ArrayList
    Public ledgmentID As Double
    Public lodgmentAmt As Double
    Public desc As String
    Public Id As Integer
    Public lodgmentValDate As Date
    Public Reversal As Double
    Public Refund As Double
    Public balance As Double
    Public Oustanding As Double
    Public Processed As Double

    Public Intbalance As Double
    Public IntOustanding As Double
    Public IntProcessed As Double
    Public IntlodgmentAmt As Double

    Public schedule As Double
    Public batchRef As String
    Public CSV As Double
    Public UName As String
    Public UFullName As String
    Public UPwd As String
    Public ConnectedDbase As String
    Public memberPIN As String
    Public pwdstatus As String
    Public pwdexpire As Double
    Public pwdcreated As Date
    Public cont_string_rs As String
    Public cont_string As String
    Public dbtype As Integer
    Public processDate As Date
    Public fileName As String
    Public UnClearCID As Integer
    Public partExpectedCont As New ArrayList
    Public partName As New ArrayList
    Public partPIN As New ArrayList
    Public partOfficeAddress As New ArrayList
    Public partPostalAddress As New ArrayList
    Public partAmount As New ArrayList
    Public username = "ibs"
    Public password = "vaug"
    Public apiID = "OTL359"
    Public valstatus As Integer = 0
    Public serverName As String = "P-ENPOWER"
    Public valstatusDOB As Integer = 0
    Public cont_string_risk As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug"
    Public bf As String

    Public Function getConnection(ByVal dbase As String, ByVal server As String, ByVal userName As String, ByVal pwd As String) As SqlClient.SqlConnection

        Dim myconnection As New DbConnection
        myconnection.ServerName = serverName
        myconnection.Password = password
        myconnection.UserName = userName
        myconnection.DatabaseName = dbase
        Return myconnection.con()

    End Function


    Public Function getEnrollStatus(ByVal ClientID As Integer) As Integer

        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        cmdUser.CommandTimeout = 1000
        Try
            'sql = "select count(pkipersonid) as totalPart from enpower_midas.dbo.memberinformationview where pkiclientid ='" & ClientID & "' "

            'sql = "select count(pin) as totalPart from mfr501 where pkilcientid ='" & ClientID & "' "
            sql = "select count(txtidno) as totalPart from moneybook_fund.dbo.mfr501 where fkiClientid ='" & ClientID & "' "

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr551")
            dtUser = dsUser.Tables("mfr551")

            Return dtUser.Rows(0).Item("totalPart")

            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function
    Public Function getEnrollStatuss(ByVal ClientID As Integer) As Boolean
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        cmdUser.CommandTimeout = 1000
        Try
            sql = "select count(pkipersonid) as totalPart from enpower_midas.dbo.memberinformationview where pkiclientid ='" & ClientID & "' "


            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr500")
            dtUser = dsUser.Tables("mfr500")
            If dtUser.Rows(0).Item("totalPart") > 0 Then
                Return True
            Else
                Return False
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function
    Public Function getLGA(ByVal LGAID As String) As String
    Dim cont_string_v4 As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug"
        Dim contt_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        Dim sql As String = "", lgaDesc As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "SELECT lgaNAME FROM lga where Code ='" & LGAID & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "lga")
            dtUser = dsUser.Tables("lga")

        Catch ex As Exception
            '  MsgBox("" & ex.Message)
        Finally
            conn.Close()

        End Try
        If dtUser.Rows.Count = 0 Then
            Return lgaDesc
        Else
            Return dtUser.Rows(i).Item("lgaNAME").ToString
        End If



    End Function
    Public Function getState(ByVal StateID As String) As String
        Dim sql As String = ""
        ' Dim contt_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        Dim contt_string_v4 As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug"
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = contt_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim name As String = ""
        cmdUser = conn.CreateCommand
        Try
            sql = "select stateNAME from state where code ='" & StateID & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            name = dtUser.Rows(0).Item("stateNAME").ToString


        Catch ex As Exception

        Finally
            conn.Close()
        End Try
        Return name
    End Function
    Public Function checkFormRef(ByVal formno As String) As Boolean


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=pencom_standalone;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        Try
            sql = "select pensure_form_no from pensure_form_nos where pensure_form_no ='" & formno & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "pensure_form_nos")
            dtUser = dsUser.Tables("pensure_form_nos")
            If dtUser.Rows.Count > 0 Then


                Return True
            Else
                Return False
            End If
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Function


    Public Function checkFormRef2(ByVal formno As String) As Boolean


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog = Enpower;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        Try
            sql = "select formref from EVerification_Audit where formref ='" & formno & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "EVerification_Audit")
            dtUser = dsUser.Tables("EVerification_Audit")
            If dtUser.Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Function

    Public Function geteamID(ByVal teamName As String) As Integer
        Dim sql As String = ""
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
            sql = "select Team_Code from moneybook_fund.dbo.SaleTeam where Team_head ='" & teamName & "' "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "SaleTeam")
            dtUser = dsUser.Tables("SaleTeam")
            Return dtUser.Rows(i).Item("Team_Code")
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function
    Public Function getTeamhead() As ArrayList
        Dim sql As String = ""
        Dim Cteam As New ArrayList
        Dim conn As New SqlClient.SqlConnection

        Cteam.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select Team_head from moneybook_fund.dbo.SaleTeam  "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "SaleTeam")
            dtUser = dsUser.Tables("SaleTeam")
            Do While i < dtUser.Rows.Count
                Cteam.Add(dtUser.Rows(i).Item("Team_head"))
                i = i + 1
            Loop
            Cteam.TrimToSize()
            Return Cteam
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function
    Public Function getClientInfo(ByVal clientID As Integer) As ArrayList
        Dim sql As String = ""
        Dim Cinf As New ArrayList
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"

        Cinf.Clear()
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        'Dim i As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "select isnull(txtaltClientName,'') as txtaltClientName,pkiClientID,txtsarsno,isnull(txtaddress1,'') +''+isnull(txtaddress2,'')+''+isnull(txtaddress3,'') as address,isnull(txtemailaddress,'') as txtemailaddress,txtsubplanid,isnull(txtClientName,'') as txtClientName from Enpower_midas.dbo.tblclients where pkiClientID ='" & clientID & "' "
            cmdUser.CommandTimeout = 2000
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Cinf.Add(dtUser.Rows(0).Item("txtaltClientName"))
            Cinf.Add(dtUser.Rows(0).Item("pkiClientID"))
            Cinf.Add(dtUser.Rows(0).Item("txtsarsno"))
            Cinf.Add(dtUser.Rows(0).Item("address"))
            Cinf.Add(dtUser.Rows(0).Item("txtemailaddress"))
            Cinf.Add(dtUser.Rows(0).Item("txtsubplanid"))
            Cinf.Add(dtUser.Rows(0).Item("txtClientName"))
            Cinf.TrimToSize()
            Return Cinf
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function

    Public Function getPartInfoBackup1(ByVal clientID As ArrayList)
        Dim sql As String = ""
        Dim Cinf As New ArrayList
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        partName.Clear()
        partPIN.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim n As Integer = 0
        cmdUser = conn.CreateCommand
        Try
            Do While n < clientID.Count
                sql = "select isnull(txtsurname,'')+' '+ isnull(txtFirstname,'')+' '+isnull(txtOtherNames,'') as FullName ,txtIDNo from enpower_midas.dbo.memberinformationview where pkiclientid ='" & clientID.Item(n) & "'"
                cmdUser.CommandText = sql
                daUser.SelectCommand = cmdUser
                daUser.Fill(dsUser, "memberinformationview")
                dtUser = dsUser.Tables("memberinformationview")
                Dim i As Integer = 0
                Do While i < dtUser.Rows.Count
                    partName.Add(dtUser.Rows(i).Item("FullName"))
                    partPIN.Add(dtUser.Rows(i).Item("txtIDNo"))
                    i = i + 1
                Loop
                n = n + 1
            Loop
            partName.TrimToSize()
            partPIN.TrimToSize()
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function



    Public Function get551(ByVal clientID As Integer)
        Dim sql As String = "", dcQuery As String = ""
        Dim Cinf As New ArrayList
        Dim conn, connDC As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        Dim cont_string_dc As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        partName.Clear()
        partPIN.Clear()
        partExpectedCont.Clear()
        partExpectedCont.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        'connDC.ConnectionString = cont_string_dc
        'connDC.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        cmdUser.CommandTimeout = 1000
        Try


            sql = "select name as FullName ,pin as txtIDNo, amount from moneybook_fund.dbo.mfr551 where pkilcientid ='" & clientID & "'"

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr551")
            dtUser = dsUser.Tables("mfr551")
            'Dim i As Integer = 0
            'Do While i < dtUser.Rows.Count


            '    Dim pin As String = dtUser.Rows(i).Item("txtIDNo").ToString
            '    Dim countCount As Integer = partExpectedCont.Count
            '    Dim DCmdUser As New SqlClient.SqlCommand
            '    Dim DCdaUser As New SqlClient.SqlDataAdapter
            '    Dim DCdsUser As New DataSet
            '    Dim DCdtUser As New DataTable

            '    DCmdUser = connDC.CreateCommand
            '    DCmdUser.CommandTimeout = 1000
            '    dcQuery = "select isnull(txtNewValue,0) as ExpectedCont from PencomErrorDataModified where column_error = 'MEMBER_CONTRIBUTION' and member_reg_num = '" & pin & "'"

            '    DCmdUser.CommandText = dcQuery
            '    DCdaUser.SelectCommand = DCmdUser
            '    DCdaUser.Fill(DCdsUser, "PencomErrorDataModified")
            '    DCdtUser = DCdsUser.Tables("PencomErrorDataModified")
            '    partName.Add(dtUser.Rows(i).Item("FullName"))
            '    partPIN.Add(dtUser.Rows(i).Item("txtIDNo"))
            '    '                partExpectedCont.Add(DCdtUser.Rows(0).Item(0))
            '    If DCdtUser.Rows.Count = 0 Then
            '        partExpectedCont.Add("1000")
            '    ElseIf CDbl(DCdtUser.Rows(0).Item("ExpectedCont")) <> 0 Then
            '        partExpectedCont.Add(DCdtUser.Rows(0).Item("ExpectedCont"))
            '    Else
            '        partExpectedCont.Add("1000")
            '    End If
            '    i = i + 1
            ' connDC.Close()
            '           Loop
            conn.Close()
            Return dtUser
            'partName.TrimToSize()
            'partPIN.TrimToSize()
            'partExpectedCont.TrimToSize()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function








    Public Function getPartInfoBackupAdd(ByVal clientID As Integer)
        Dim sql As String = "", dcQuery As String = ""
        Dim Cinf As New ArrayList
        Dim conn, connDC As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        Dim cont_string_dc As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        partName.Clear()
        partPIN.Clear()
        partExpectedCont.Clear()
        partExpectedCont.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        connDC.ConnectionString = cont_string_dc
        connDC.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        cmdUser.CommandTimeout = 1000
        Try


            sql = "select name as FullName ,pin as txtIDNo from enpower_midas.dbo.mfr551 where pkilcientid ='" & clientID & "'"

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr551")
            dtUser = dsUser.Tables("mfr551")
            Dim i As Integer = 0
            Do While i < dtUser.Rows.Count


                Dim pin As String = dtUser.Rows(i).Item("txtIDNo").ToString
                Dim countCount As Integer = partExpectedCont.Count
                Dim DCmdUser As New SqlClient.SqlCommand
                Dim DCdaUser As New SqlClient.SqlDataAdapter
                Dim DCdsUser As New DataSet
                Dim DCdtUser As New DataTable

                DCmdUser = connDC.CreateCommand
                DCmdUser.CommandTimeout = 1000
                dcQuery = "select isnull(txtNewValue,0) as ExpectedCont from PencomErrorDataModified where column_error = 'MEMBER_CONTRIBUTION' and member_reg_num = '" & pin & "'"

                DCmdUser.CommandText = dcQuery
                DCdaUser.SelectCommand = DCmdUser
                DCdaUser.Fill(DCdsUser, "PencomErrorDataModified")
                DCdtUser = DCdsUser.Tables("PencomErrorDataModified")






                partName.Add(dtUser.Rows(i).Item("FullName"))
                partPIN.Add(dtUser.Rows(i).Item("txtIDNo"))
                '                partExpectedCont.Add(DCdtUser.Rows(0).Item(0))


                If DCdtUser.Rows.Count = 0 Then
                    partExpectedCont.Add("1000")



                ElseIf CDbl(DCdtUser.Rows(0).Item("ExpectedCont")) <> 0 Then



                    partExpectedCont.Add(DCdtUser.Rows(0).Item("ExpectedCont"))


                Else
                    partExpectedCont.Add("1000")
                End If




                i = i + 1
                connDC.Close()
            Loop
            conn.Close()

            partName.TrimToSize()
            partPIN.TrimToSize()
            partExpectedCont.TrimToSize()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function

    Public Function getPartInfoBackup(ByVal clientID As Integer)
        Dim sql As String = "", dcQuery As String = ""
        Dim Cinf As New ArrayList
        Dim conn, connDC As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        Dim cont_string_dc As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=720;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        partName.Clear()
        partPIN.Clear()
        partOfficeAddress.Clear()
        partPostalAddress.Clear()
        partExpectedCont.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser, DCmdUser As New SqlClient.SqlCommand
        Dim daUser, DCdaUser As New SqlClient.SqlDataAdapter
        Dim dsUser, DCdsUser As New DataSet
        Dim dtUser, DCdtUser As New DataTable
        'Dim i As Integer = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select top 1 isnull(txtsurname,'')+' '+ isnull(txtFirstname,'')+' '+isnull(txtOtherNames,'') as FullName ,txtIDNo,isnull(txtofficeaddress1,'')+' '+ isnull(txtofficeaddress2,'') as PartOfficeAddress,isnull(txtPostalAddr1,'')+' '+ isnull(txtPostalAddr2,'')+' '+ isnull(txtPostalAddr3,'')+' '+ isnull(txtPostalCity,'')+' '+ isnull(txtPostalCode,'') as PartPostalAddress  from enpower_midas.dbo.memberinformationview where pkiclientid ='" & clientID & "' and isnull(txtPostalAddr1,'') != '' and txtPostalAddr1 is not null"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "memberinformationview")
            dtUser = dsUser.Tables("memberinformationview")
            Dim i As Integer = 0
            Do While i < dtUser.Rows.Count

                'Dim pin As String = dtUser.Rows(i).Item("txtIDNo").ToString
                'connDC.ConnectionString = cont_string_dc
                'connDC.Open()
                'DCmdUser = connDC.CreateCommand
                'dcQuery = "select isnull(txtNewValue,0) as ExpectedCont from PencomErrorDataModified where column_error = 'MEMBER_CONTRIBUTION' and member_reg_num = '" & pin & "'"

                'DCmdUser.CommandText = dcQuery
                'DCdaUser.SelectCommand = DCmdUser
                'DCdaUser.Fill(DCdsUser, "PencomErrorDataModified")
                'DCdtUser = DCdsUser.Tables("PencomErrorDataModified")

                '  Dim expCount As Integer = partExpectedCont.Count

                partName.Add(dtUser.Rows(i).Item("FullName"))
                partPIN.Add(dtUser.Rows(i).Item("txtIDNo"))
                partOfficeAddress.Add(dtUser.Rows(i).Item("PartOfficeAddress"))
                partPostalAddress.Add(dtUser.Rows(i).Item("PartPostalAddress"))

                'If DCdtUser.Rows.Count = 0 Then
                '    partExpectedCont.Add("1000")
                'ElseIf CDbl(DCdtUser.Rows(0).Item("ExpectedCont")) = 0 Then
                '    partExpectedCont.Add("1000")
                'Else
                '    partExpectedCont.Add(DCdtUser.Rows(0).Item("ExpectedCont"))
                'End If



                i = i + 1
            Loop

            partName.TrimToSize()
            partPIN.TrimToSize()
            partOfficeAddress.TrimToSize()
            partPostalAddress.TrimToSize()
            '  partExpectedCont.TrimToSize()

            conn.Close()
            connDC.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function

    Public Function getPartInfo1(ByVal clientID As Integer)
        Dim sql As String = ""
        Dim Cinf As New ArrayList
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        partName.Clear()
        partPIN.Clear()
        partAmount.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        'Dim i As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "select isnull(txtsurname,'') +' '+isnull(txtfirstname,'')+' '+isnull(txtothernames,'') as FullName,txtidno as penpin,gross as amount from moneybook_fund.dbo.mfr501 where fkiclientid ='" & clientID & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "mfr501")
            dtUser = dsUser.Tables("mfr501")
            Dim i As Integer = 0
            Do While i < dtUser.Rows.Count
                partName.Add(dtUser.Rows(i).Item("FullName"))
                partPIN.Add(dtUser.Rows(i).Item("penpin"))
                partAmount.Add(dtUser.Rows(i).Item("amount"))
                partName.TrimToSize()
                partPIN.TrimToSize()
                partAmount.TrimToSize()
                i = i + 1
            Loop
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function


    Public Function getPartInfo(ByVal clientID As Integer, ByVal uniqueid As Integer)
        Dim sql As String = ""
        Dim Cinf As New ArrayList
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        partName.Clear()
        partPIN.Clear()
        partAmount.Clear()
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        'Dim i As Integer
        cmdUser = conn.CreateCommand
        Try
            sql = "select fullname,penpin,amount from LogdementCSVDetails where employer_code ='" & clientID & "' and UniqueId ='" & uniqueid & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "LogdementCSVDetails")
            dtUser = dsUser.Tables("LogdementCSVDetails")
            Dim i As Integer = 0
            Do While i < dtUser.Rows.Count
                partName.Add(dtUser.Rows(i).Item("fullname"))
                partPIN.Add(dtUser.Rows(i).Item("penpin"))
                partAmount.Add(dtUser.Rows(i).Item("amount"))
                partName.TrimToSize()
                partPIN.TrimToSize()
                partAmount.TrimToSize()
                i = i + 1
            Loop
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Function

End Module



