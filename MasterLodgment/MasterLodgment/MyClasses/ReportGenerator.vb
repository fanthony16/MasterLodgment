
Public Class ReportGenerator


    Dim myreturnData As DataTable, contString As String, con As New SqlClient.SqlConnection, myComm As New SqlClient.SqlCommand, daUser As New SqlClient.SqlDataAdapter, dsUser As New DataSet, dtUser As New DataTable

    ReadOnly Property ReturnData() As DataTable

        Get
            ReturnData = myreturnData
        End Get

        'Set(ByVal Value As Double)

        '    rtotal = Value

        'End Set

    End Property

    Public Sub DeleteRecord(ByVal contstring As String, ByVal Id As Integer, ByVal itemCode As String, ByVal rtype As Char)

        con = Nothing
        con = New SqlClient.SqlConnection
        con.ConnectionString = contstring
        'Me.contString = constring
        con.Open()
        Dim sqlTran As SqlClient.SqlTransaction = con.BeginTransaction()
        myComm = con.CreateCommand
        myComm.Transaction = sqlTran

        Try

            If rtype = "M" Then
                myComm.CommandText = "delete from RiskCo.dbo.tblReportMaster where  ID_ReportMaster = '" & Id & "'"
            ElseIf rtype = "D" Then
                myComm.CommandText = "delete from RiskCo.dbo.tblReportDetails where itemCode = '" & itemCode & "' and ID_ReportMaster = '" & Id & "'"
            End If


            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()
            sqlTran.Commit()
            Console.WriteLine("Both records were written to database.")

        Catch ex As Exception

            MsgBox("Update Item ----" & ex.Message)
            Console.WriteLine(ex.Message)

            Try

                sqlTran.Rollback()

            Catch exRollback As Exception

                Console.WriteLine(exRollback.Message)

            Finally
                con.Close()
            End Try
        Finally

            con = Nothing
            myComm = Nothing
            sqlTran = Nothing

        End Try

    End Sub

    Public Sub populateItems(ByVal test As String)

        MsgBox("" & test)

    End Sub

    Public Sub updateItem(ByVal constring As String, ByVal masterID As Integer, ByVal itemCode As Integer, ByVal ItemAmount As Double, ByVal Period As Integer, ByVal updateColumn As Char)

        '   MsgBox("my Test")
        con = Nothing
        con = New SqlClient.SqlConnection
        con.ConnectionString = constring
        'Me.contString = constring
        con.Open()
        Dim sqlTran As SqlClient.SqlTransaction = con.BeginTransaction()
        myComm = con.CreateCommand
        myComm.Transaction = sqlTran

        Try

            If updateColumn = "C" Then
                myComm.CommandText = "update RiskCo.dbo.tblReportDetails set itemAmount = '" & ItemAmount & "', itemPeriod = '" & Period & "' where itemCode = '" & itemCode & "' and ID_ReportMaster = '" & masterID & "'"
            ElseIf updateColumn = "P" Then
                myComm.CommandText = "update RiskCo.dbo.tblReportDetails set itemAmountPrevMonth = '" & ItemAmount & "', itemPeriod = '" & Period & "' where itemCode = '" & itemCode & "' and ID_ReportMaster = '" & masterID & "'"
            End If
            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()
            sqlTran.Commit()
            Console.WriteLine("Both records were written to database.")

        Catch ex As Exception

            MsgBox("Update Item ----" & ex.Message)
            Console.WriteLine(ex.Message)

            Try

                sqlTran.Rollback()

            Catch exRollback As Exception

                Console.WriteLine(exRollback.Message)

            Finally
                con.Close()
            End Try
        Finally

            con = Nothing
            myComm = Nothing
            sqlTran = Nothing

        End Try

    End Sub
    Public Function getBalancePeriodBF(ByVal period As Integer) As Double


        Return "0.00"
    End Function


    Public Function generatePeriodBefore(ByVal conString As String, ByVal MasterID As Integer, ByVal period As Integer, ByVal updateColumn As Char) As String

        ' Dim rPeriod As Integer





        Try
            Dim procName As String = ""
            Dim accNos As Array
            Dim rCount As Integer, accCount As Integer, itemAmount As Double, itemCode As Integer, mydtUser As New DataTable
            con = New SqlClient.SqlConnection
            con.ConnectionString = conString
            con.Open()
            myComm = con.CreateCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable

            myComm.CommandText = "select itemFormular,*  from RiskCo.dbo.tblReportDetails where ID_ReportMaster = '" & MasterID & "' "

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "ItemFormular")
            dtUser = dsUser.Tables("ItemFormular")
            ' myreturnData = Nothing
            mydtUser = dtUser
            con.Close()
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            '''''updating report item with GL Account numbers''''''''''''''
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            Do While rCount < mydtUser.Rows.Count

                If mydtUser.Rows(rCount).Item("itemFormulaType") = 1 Then
                    itemAmount = 0
                    accNos = mydtUser.Rows(rCount).Item("itemFormular").ToString.Split(",")
                    itemCode = mydtUser.Rows(rCount).Item("itemCode")

                    Do While accCount < accNos.Length

                        'intFrequency

                        'If mydtUser.Rows(rCount).Item("intFrequency") = 0 And mydtUser.Rows(rCount).Item("intPeriod") = 0 Then

                        '    itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, CInt(accNos(accCount)), period, 0))

                        'ElseIf mydtUser.Rows(rCount).Item("intFrequency") = 0 And mydtUser.Rows(rCount).Item("intPeriod") = 1 Then

                        '    itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, CInt(accNos(accCount)), period - 1))

                        'Else

                        itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, CInt(accNos(accCount)), period))

                        '                        End If

                        accCount = accCount + 1

                    Loop
                    accCount = 0
                    updateItem(conString, MasterID, itemCode, itemAmount, period, updateColumn)

                Else
                End If

                rCount = rCount + 1

            Loop
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            '''''''''''updating items with procedure formular''''''''''''''
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            rCount = 0
            itemAmount = 0

            Do While rCount < mydtUser.Rows.Count

                If mydtUser.Rows(rCount).Item("itemFormulaType") = 2 Then
                    itemAmount = 0
                    procName = mydtUser.Rows(rCount).Item("itemFormular")
                    ' accNos = mydtUser.Rows(rCount).Item("itemFormular").ToString.Split(",")
                    itemCode = mydtUser.Rows(rCount).Item("itemCode")

                    '  Do While accCount < accNos.Length
                    itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, procName, period))
                    '  accCount = accCount + 1
                    'Loop
                    'accCount = 0
                    updateItem(conString, MasterID, itemCode, itemAmount, period, updateColumn)

                Else
                End If

                rCount = rCount + 1

            Loop


            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            rCount = 0
            itemAmount = 0
            Dim i As Integer = 0
            Dim aryToAdd As New ArrayList
            Do While rCount < mydtUser.Rows.Count 'And mydtUser.Rows(rCount).Item("itemFormulaType") = 0

                itemAmount = 0
                If mydtUser.Rows(rCount).Item("itemFormulaType") = 0 Then


                    accNos = mydtUser.Rows(rCount).Item("itemFormular").ToString.Split("+")
                    aryToAdd.Clear()
                    Do While i < accNos.Length
                        If accNos.GetValue(i).ToString.Contains("-") = False Then

                            aryToAdd.Add(accNos.GetValue(i))
                        Else
                        End If

                        i = i + 1
                    Loop
                    aryToAdd.TrimToSize()
                    'If aryToAdd.Count > 0 Then
                    i = 0
                    Do While i < aryToAdd.Count

                        itemAmount = itemAmount + getItemBalance(conString, MasterID, CInt(aryToAdd.Item(i)), period, updateColumn)
                        i = i + 1

                    Loop
                    i = 0
                    Dim j As Integer = 0
                    aryToAdd.Clear()


                    Dim aryMinus As Array
                    Do While i < accNos.Length
                        If accNos.GetValue(i).ToString.Contains("-") = True Then

                            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                            'To be continue. Splitting -ve formular items''''''''''''''''''''''''''
                            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                            aryMinus = accNos.GetValue(i).ToString.Split("-")

                            Do While j < aryMinus.Length
                                aryToAdd.Add(aryMinus.GetValue(j))
                                j = j + 1
                            Loop

                            'aryToAdd.Add(accNos.GetValue(i))
                        Else
                        End If

                        i = i + 1
                    Loop
                    aryToAdd.TrimToSize()

                    i = 0
                    If aryToAdd.Count > 0 Then
                        itemAmount = itemAmount + getItemBalance(conString, MasterID, CInt(aryToAdd.Item(0)), period, updateColumn)
                        i = i + 1
                    Else
                    End If

                    Do While i < aryToAdd.Count

                        itemAmount = itemAmount - getItemBalance(conString, MasterID, CInt(aryToAdd.Item(i)), period, updateColumn)
                        i = i + 1

                    Loop
                    itemCode = mydtUser.Rows(rCount).Item("itemCode")
                    updateItem(conString, MasterID, itemCode, itemAmount, period, updateColumn)
                    If MasterID = "16" And itemCode = "16" Then
                        Return itemAmount.ToString
                    Else
                    End If
                    rCount = rCount + 1

                Else
                    rCount = rCount + 1

                End If


            Loop

        Catch ex As Exception
            MsgBox(" Generate Report ---" & ex.Message)
        Finally
            'con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try



    End Function

    Public Function generateReport(ByVal conString As String, ByVal MasterID As Integer, ByVal period As Integer, ByVal updateColumn As Char) As String

        Try
            Dim procName As String = ""
            Dim accNos As Array
            Dim rCount As Integer, accCount As Integer, itemAmount As Double, itemCode As Integer, mydtUser As New DataTable, itemAmount2 As Double

            con = New SqlClient.SqlConnection
            con.ConnectionString = conString
            con.Open()
            myComm = con.CreateCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable

            myComm.CommandText = "select itemFormular,*  from RiskCo.dbo.tblReportDetails where ID_ReportMaster = '" & MasterID & "' "

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "ItemFormular")
            dtUser = dsUser.Tables("ItemFormular")
            ' myreturnData = Nothing
            mydtUser = dtUser
            con.Close()
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            '''''updating report item with GL Account numbers''''''''''''''
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            Do While rCount < mydtUser.Rows.Count

                If mydtUser.Rows(rCount).Item("itemFormulaType") = 1 Then
                    itemAmount = 0
                    accNos = mydtUser.Rows(rCount).Item("itemFormular").ToString.Split(",")
                    itemCode = mydtUser.Rows(rCount).Item("itemCode")

                    Do While accCount < accNos.Length


                        If mydtUser.Rows(rCount).Item("intFrequency") = 0 And mydtUser.Rows(rCount).Item("intPeriod") = 0 Then
                            itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, CInt(accNos(accCount)), period, 0))
                        ElseIf mydtUser.Rows(rCount).Item("intFrequency") = 0 And mydtUser.Rows(rCount).Item("intPeriod") = 1 Then
                            itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, CInt(accNos(accCount)), period - 1))
                        Else
                            If mydtUser.Rows(rCount).Item("isPositive") = 1 Then
                                itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, CInt(accNos(accCount)), period))
                            Else
                                itemAmount = itemAmount + (getAccountBalance(conString, CInt(accNos(accCount)), period))
                            End If
                        End If
                        accCount = accCount + 1
                    Loop
                    accCount = 0
                    updateItem(conString, MasterID, itemCode, Math.Abs(itemAmount), period, updateColumn)
                Else
                End If

                rCount = rCount + 1

            Loop















            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            '''''''''''updating items with procedure formular''''''''''''''
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            rCount = 0
            itemAmount = 0

            Do While rCount < mydtUser.Rows.Count

                If mydtUser.Rows(rCount).Item("itemFormulaType") = 2 Then
                    itemAmount = 0
                    procName = mydtUser.Rows(rCount).Item("itemFormular")

                    itemCode = mydtUser.Rows(rCount).Item("itemCode")
                    If mydtUser.Rows(rCount).Item("isPositive") = 1 Then
                        itemAmount = itemAmount + Math.Abs(getAccountBalance(conString, procName, period))
                    Else
                        itemAmount = itemAmount + (getAccountBalance(conString, procName, period))
                    End If



                    updateItem(conString, MasterID, itemCode, itemAmount, period, updateColumn)

                Else
                End If

                rCount = rCount + 1

            Loop


            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            rCount = 0
            itemAmount = 0
            Dim i As Integer = 0
            Dim aryToAdd As New ArrayList
            Do While rCount < mydtUser.Rows.Count

                itemAmount = 0
                If mydtUser.Rows(rCount).Item("itemFormulaType") = 0 Then


                    accNos = mydtUser.Rows(rCount).Item("itemFormular").ToString.Split("+")
                    aryToAdd.Clear()
                    i = 0
                    Do While i < accNos.Length
                        If accNos.GetValue(i).ToString.Contains("-") = False Then

                            aryToAdd.Add(accNos.GetValue(i))
                        Else
                        End If

                        i = i + 1
                    Loop
                    aryToAdd.TrimToSize()
                    'If aryToAdd.Count > 0 Then
                    i = 0
                    Do While i < aryToAdd.Count

                        itemAmount = itemAmount + getItemBalance(conString, MasterID, CInt(aryToAdd.Item(i)), period, updateColumn)
                        i = i + 1

                    Loop
                    i = 0
                    Dim j As Integer = 0
                    aryToAdd.Clear()


                    Dim aryMinus As Array
                    Do While i < accNos.Length
                        If accNos.GetValue(i).ToString.Contains("-") = True Then

                            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                            'To be continue. Splitting -ve formular items''''''''''''''''''''''''''
                            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                            aryMinus = accNos.GetValue(i).ToString.Split("-")

                            Do While j < aryMinus.Length
                                aryToAdd.Add(aryMinus.GetValue(j))
                                j = j + 1
                            Loop

                            'aryToAdd.Add(accNos.GetValue(i))
                        Else
                        End If

                        i = i + 1
                    Loop
                    aryToAdd.TrimToSize()

                    i = 0
                    '''before modification'''
                    If aryToAdd.Count > 0 Then
                        itemAmount = itemAmount + getItemBalance(conString, MasterID, CInt(aryToAdd.Item(0)), period, updateColumn)
                        i = i + 1
                    Else
                    End If

                    Do While i < aryToAdd.Count

                        itemAmount = itemAmount - getItemBalance(conString, MasterID, CInt(aryToAdd.Item(i)), period, updateColumn)
                        i = i + 1

                    Loop
                    ' itemAmount = itemAmount + itemAmount2
                    itemCode = mydtUser.Rows(rCount).Item("itemCode")






                    If MasterID = "16" And itemCode = "16" Then
                        updateItem(conString, MasterID, itemCode, CDbl(bf), period, updateColumn)
                    Else
                        updateItem(conString, MasterID, itemCode, itemAmount, period, updateColumn)
                    End If

                    rCount = rCount + 1

                Else
                    rCount = rCount + 1

                End If


            Loop

        Catch ex As Exception
            MsgBox(" Generate Report ---" & ex.Message)
        Finally
            'con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try



    End Function


    Public Function getAccountBalance(ByVal conString As String, ByVal procName As String, ByVal accPeriod As Integer) As Double

        Try

            conString = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
            con = New SqlClient.SqlConnection
            con.ConnectionString = conString
            con.Open()

            myComm = con.CreateCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable

            myComm.CommandText = procName

            myComm.CommandType = CommandType.StoredProcedure

            myComm.Parameters.Add(New SqlClient.SqlParameter("@postPeriod", SqlDbType.VarChar, 6))
            myComm.Parameters("@postPeriod").Value = accPeriod

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "AccBalance")
            dtUser = dsUser.Tables("AccBalance")
            myreturnData = dtUser

            If dtUser.Rows.Count = 0 Then

                Return 0

            ElseIf dtUser.Rows.Count > 0 Then

                If dtUser.Rows(0).Item(0) Is DBNull.Value Then

                    Return 0

                Else

                    Return CDbl(dtUser.Rows(0).Item(0))

                End If

            End If




        Catch ex As Exception
            MsgBox("Get Balance Error ---" & ex.Message)
        Finally
            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try



    End Function

    Public Function getAccountBalance(ByVal conString As String, ByVal accountNo As Integer, ByVal accPeriod As Integer, ByVal M As Integer) As Double

        Try
            'serverName = "."

            '  conString = "data Source=p-enpower;Initial Catalog=Moneybook_PFA;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"

            'con = getConnection("Moneybook_PFA")
            con = New SqlClient.SqlConnection
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            myComm = New SqlClient.SqlCommand
            con.ConnectionString = conString
            con.Open()
            myComm = con.CreateCommand


            myComm.CommandText = "select sum(isnull(amount,0)) from Moneybook_PFA.dbo.ibs_glentry where AccountNo = '" & accountNo & "' and PostPeriod = '" & accPeriod & "'"

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "AccBalance")
            dtUser = dsUser.Tables("AccBalance")
            myreturnData = dtUser

            If dtUser.Rows.Count = 0 Then

                Return 0

            ElseIf dtUser.Rows.Count > 0 Then

                If dtUser.Rows(0).Item(0) Is DBNull.Value Then
                    Return 0
                Else
                    Return CDbl(dtUser.Rows(0).Item(0))
                End If



            End If



        Catch ex As Exception
            MsgBox("Get Balance Error ---" & ex.Message)
        Finally
            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try



    End Function



    Public Function getAccountBalance(ByVal conString As String, ByVal accountNo As Integer, ByVal accPeriod As Integer) As Double

        Try

            '    conString = "data Source=p-enpower;Initial Catalog=Moneybook_PFA;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"

            'con = getConnection("Moneybook_PFA")
            con = New SqlClient.SqlConnection
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            myComm = New SqlClient.SqlCommand
            con.ConnectionString = conString
            con.Open()
            myComm = con.CreateCommand

            myComm.CommandText = "select isnull(CloseBalance,0) from Moneybook_PFA.dbo.GLOpen where AccountNo = '" & accountNo & "' and PostPeriod = '" & accPeriod & "'"

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "AccBalance")
            dtUser = dsUser.Tables("AccBalance")
            myreturnData = dtUser

            If dtUser.Rows.Count = 0 Then

                Return 0

            ElseIf dtUser.Rows.Count > 0 Then

                If dtUser.Rows(0).Item(0) Is DBNull.Value Then
                    Return 0
                Else
                    Return CDbl(dtUser.Rows(0).Item(0))
                End If



            End If




        Catch ex As Exception
            MsgBox("Get Balance Error ---" & ex.Message)
        Finally
            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try

    End Function

    Public Function getItemBalance(ByVal conString As String, ByVal masterID As Integer, ByVal itemCode As Integer, ByVal accPeriod As Integer, ByVal updateColumn As Char) As Double

        Try
            ' serverName = "p-enpower"

            con = getConnection("RiskCo", "p-enpower", "ibs", "vaug")
            con.Open()
            myComm = con.CreateCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            Dim itemTotal As Double

            If updateColumn = "P" Then

                myComm.CommandText = "select isnull(itemAmountPrevMonth,0) from RiskCo.dbo.tblReportDetails where itemCode = '" & itemCode & "'"
            Else
                myComm.CommandText = "select isnull(itemAmount,0) from RiskCo.dbo.tblReportDetails where itemCode = '" & itemCode & "'"

            End If



            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "ItemBalance")
            dtUser = dsUser.Tables("ItemBalance")
            myreturnData = dtUser

            If dtUser.Rows.Count = 0 Then

                ' Return 0
                itemTotal = 0

            ElseIf dtUser.Rows.Count > 0 Then

                'Return CDbl(dtUser.Rows(0).Item(0))
                itemTotal = CDbl(dtUser.Rows(0).Item(0))

            End If


            myComm = New SqlClient.SqlCommand
            myComm = con.CreateCommand
            daUser = New SqlClient.SqlDataAdapter
            dsUser = New DataSet
            dtUser = New DataTable
            myComm.CommandText = "select isnull(CloseBalance,0) from moneybook_pfa.dbo.GLOpen where AccountNo = '" & itemCode & "' and PostPeriod = '" & accPeriod & "'"

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "ItemBalance")
            dtUser = dsUser.Tables("ItemBalance")

            If dtUser.Rows.Count = 0 Then

                itemTotal = itemTotal + 0

            ElseIf dtUser.Rows.Count > 0 Then

                itemTotal = itemTotal + CDbl(dtUser.Rows(0).Item(0))

            End If
            Return itemTotal

        Catch ex As Exception
            MsgBox("Get Balance Error ---" & ex.Message)
        Finally
            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try



    End Function


    Public Function getAccountChart(ByVal conString As String) As DataSet

        Try

            con = Nothing
            con = New SqlClient.SqlConnection
            con.ConnectionString = contString
            'serverName = "."
            'con = getConnection("Moneybook_PFA")
            con.Open()

            myComm = con.CreateCommand
            myComm.CommandText = "select id_subcategory,subcategory from moneybook_pfa.dbo.IBS_SubCategory order by 1 asc"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "AccChart")
            dtUser = dsUser.Tables("AccChart")
            myreturnData = dtUser
            ' MsgBox("" & dtUser.Rows.Count)
            Return dsUser
        Catch ex As Exception

        Finally
            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try



    End Function

    Public Sub SaveRecord(ByVal conString As String, ByVal reportName As String, ByVal ID_Master As Integer, ByVal ItemCode As Integer, ByVal ItemDesc As String, ByVal FormularType As Integer, ByVal intBold As Integer, ByVal intLine As Integer)
        con = New SqlClient.SqlConnection

        con.ConnectionString = conString
        Me.contString = conString
        con.Open()
        Dim sqlTran As SqlClient.SqlTransaction = con.BeginTransaction()
        myComm = con.CreateCommand
        myComm.Transaction = sqlTran

        Try

            myComm.CommandText = "insert into RiskCo.dbo.tblReportDetails values ('" & ID_Master & "','" & ItemCode & "','" & ItemDesc & "','" & FormularType & "')"
            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()

            '     getEntry()


            sqlTran.Commit()
            '  getEntry()
            Console.WriteLine("Both records were written to database.")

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
            con = Nothing
            myComm = Nothing
            sqlTran = Nothing

        End Try


    End Sub

    Public Sub SaveRecord(ByVal conString As String, ByVal masterID As Integer, ByVal itemCode As String, ByVal itemDesc As String, ByVal formularType As Integer, ByVal formular As String, ByVal intBold As Integer, ByVal intLine As Integer, ByVal intFrequency As Integer, ByVal intPeriod As Integer, ByVal isPositive As Integer)

        con = New SqlClient.SqlConnection
        con.ConnectionString = conString
        daUser = New SqlClient.SqlDataAdapter
        dtUser = New DataTable
        Me.contString = conString
        con.Open()
        Dim sqlTran As SqlClient.SqlTransaction = con.BeginTransaction()
        myComm = con.CreateCommand
        myComm.Transaction = sqlTran

        Try


            myComm.CommandText = "select * from RiskCo.dbo.tblReportDetails where ID_ReportMaster = '" & masterID & "' and itemCode = '" & itemCode & "'"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "ReportDetail")
            dtUser = dsUser.Tables("ReportDetail")

            If dtUser.Rows.Count > 0 Then
                myComm.CommandText = "update RiskCo.dbo.tblReportDetails set itemDescription = '" & itemDesc & "',itemFormulaType =  '" & formularType & "', itemFormular = '" & formular & "',intBold = '" & intBold & "',intUnderLine = '" & intLine & "',intFrequency = '" & intFrequency & "',intPeriod = '" & intPeriod & "',isPositive = '" & isPositive & "' where ID_ReportMaster = '" & masterID & "' and itemCode = '" & itemCode & "'"
            Else
                myComm.CommandText = "insert into RiskCo.dbo.tblReportDetails ([ID_ReportMaster],[itemCode],[itemDescription],[itemFormulaType],[itemFormular],[intBold],[intUnderLine],[intFrequency],[intPeriod],[isPositive]) values ('" & masterID & "','" & itemCode & "','" & itemDesc & "','" & formularType & "','" & formular & "','" & intBold & "','" & intLine & "','" & intFrequency & "','" & intPeriod & "','" & isPositive & "')"
            End If


            'myComm.CommandText = "insert into RiskCo.dbo.tblReportDetails ([ID_ReportMaster],[itemCode],[itemDescription],[itemFormulaType],[itemFormular]) values ('" & masterID & "','" & itemCode & "','" & itemDesc & "','" & formularType & "','" & formular & "')"

            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()
            sqlTran.Commit()
            '  getEntry()
            Console.WriteLine("Both records were written to database.")

        Catch ex As Exception

            MsgBox("" & ex.Message)
            Console.WriteLine(ex.Message)

            Try

                sqlTran.Rollback()

            Catch exRollback As Exception

                Console.WriteLine(exRollback.Message)

            Finally

            End Try
        Finally

            ' getEntry()
            con = Nothing
            myComm = Nothing
            sqlTran = Nothing

        End Try


    End Sub



    Public Sub SaveRecord(ByVal conString As String, ByVal reportName As String, ByVal reportSN As Integer, ByVal masterID As Integer)

        con = New SqlClient.SqlConnection
        con.ConnectionString = conString
        Me.contString = conString
        con.Open()
        Dim sqlTran As SqlClient.SqlTransaction = con.BeginTransaction()
        myComm = con.CreateCommand
        myComm.Transaction = sqlTran

        Try
            If masterID = 0 Then
                myComm.CommandText = "insert into RiskCo.dbo.tblReportMaster (ReportSN,ReportName) values ('" & reportSN & "','" & reportName & "')"
            ElseIf masterID > 0 Then

                myComm.CommandText = "update RiskCo.dbo.tblReportMaster set ReportSN = '" & reportSN & "',ReportName ='" & reportName & "' where ID_ReportMaster = '" & masterID & "' "
            End If

            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()
            sqlTran.Commit()
            '  getEntry()
            Console.WriteLine("Both records were written to database.")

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
            con = Nothing
            myComm = Nothing
            sqlTran = Nothing

        End Try


    End Sub

    Public Function getMaster(ByVal cnString As String, ByVal tbl As String, ByVal ID As Integer) As DataSet

        Dim sql As String = ""
        Try
            daUser = New SqlClient.SqlDataAdapter
            dtUser = New DataTable
            dsUser = New DataSet

            If ID <> 0 And tbl <> "" Then

                sql = "select itemCode,itemDescription,itemFormular,itemFormulaType as FormularSource,intBold as Bold,intUnderLine as UnderLine from " & tbl & " where ID_ReportMaster = '" & ID & "'"

            ElseIf ID = 0 And tbl <> "" Then

                sql = "select * from " & tbl

            End If
            con = New SqlClient.SqlConnection
            con.ConnectionString = cnString
            con.Open()
            myComm = con.CreateCommand
            myComm.CommandText = sql
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "TableResult")
            dtUser = dsUser.Tables("TableResult")
            myreturnData = dtUser

            Return dsUser

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try

    End Function
    Public Sub clearPreviousData(ByVal cnString As String, ByVal masterID As Integer)
        Try

            myComm = New SqlClient.SqlCommand
            con = New SqlClient.SqlConnection
            con.ConnectionString = cnString
            con.Open()
            myComm.CommandText = "update RiskCo.dbo.tblReportDetails set itemAmount = 0 where ID_ReportMaster = '" & masterID & "' "
            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()

        Catch ex As Exception

        Finally
            con.Close()
            myComm = Nothing
        End Try
    End Sub

    Public Function getDetails(ByVal cnString As String, ByVal ID As Integer) As DataSet
        Dim sql As String = ""
        Try
            con = New SqlClient.SqlConnection
            daUser = New SqlClient.SqlDataAdapter
            dtUser = New DataTable
            dsUser = New DataSet

            '  If ID <> 0 And tbl <> "" Then

            sql = "select itemCode,itemDescription,itemAmount from RiskCo.dbo.tblReportDetails where ID_ReportMaster = '" & ID & "'"
            con.ConnectionString = cnString
            con.Open()
            myComm = con.CreateCommand
            'myComm.CommandText = "select  * from RiskCo.dbo.tblReportMaster"
            myComm.CommandText = sql
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "TableResult")
            dtUser = dsUser.Tables("TableResult")
            myreturnData = dtUser

            Return dsUser

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing



        End Try


    End Function

    Public Function getMaster(ByVal cnString As String, ByVal ID As Integer) As DataSet
        Dim sql As String = ""
        Try
            con = New SqlClient.SqlConnection
            daUser = New SqlClient.SqlDataAdapter
            dtUser = New DataTable
            dsUser = New DataSet

            '  If ID <> 0 And tbl <> "" Then

            sql = "select ReportSN,ReportName from RiskCo.dbo.tblReportMaster where ID_ReportMaster = '" & ID & "'"
            con.ConnectionString = cnString
            con.Open()
            myComm = con.CreateCommand
            myComm.CommandText = sql
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblReportMaster")
            dtUser = dsUser.Tables("tblReportMaster")
            myreturnData = dtUser

            Return dsUser

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

            con.Close()
            myComm = Nothing
            dtUser = Nothing
            dtUser = Nothing
            daUser = Nothing



        End Try


    End Function





End Class
