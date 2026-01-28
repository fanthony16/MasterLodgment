Imports System.Text
Imports System.IO
Public Class frmRefundform2
    Dim row As Integer
    Dim lblRundID As New ArrayList
    Dim strFilePath As String
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim mycon As New General
    Dim myMcon As New General
    Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
    Dim dtP As New DataTable, dtF As New DataTable, dtA As New DataTable, dtAl As New DataTable

    Private Sub btnNewRefund_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
        'Dim Ver As New frmActivityEntry
        Dim newRef As New frmRefundform
        Me.Hide()
        newRef.lblSelID.Text = "0"
        newRef.ShowDialog()
        Me.Show()
        populatePending()
        populate4Approval()
        populateApproved()
        populateAll()
    End Sub
    Private Sub populatePending()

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

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_populateRefunds", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
            myCommand.Parameters("@Status").Value = "P"


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
            myCommand.Parameters("@RefundID").Value = "-1"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@who", SqlDbType.VarChar))
            myCommand.Parameters("@who").Value = UDept




            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "RefundAuthorisation")
            dtUser = dsUser.Tables("RefundAuthorisation")
            gridPending.SetDataBinding(dsUser, "RefundAuthorisation")
            dtP = dtUser


            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "RefundAuthorisation"
            Dim cmdbtn As New Button
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn
            Dim aCol5 As New DataGridTextBoxColumn




            Dim Commentcol As New DataGridTextBoxColumn

            cmdbtn.Text = "Comments"
            Commentcol.TextBox.Controls.Add(cmdbtn)
            With boolCol

                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With Commentcol

                .MappingName = "Comments"
                .HeaderText = "Comment"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True

            End With
            With aCol0
                .MappingName = "pkiRefundID"
                .HeaderText = "Refund ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "fkiClientID"
                .HeaderText = "Employer Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "dtePosted"
                .HeaderText = "Request Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol3
                .MappingName = "AmountRecieved"
                .HeaderText = "Amount Recieved"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With
            With aCol4
                .MappingName = "AmountRefunded"
                .HeaderText = "Amount Refunded"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With

            With aCol5
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Lodgment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(Commentcol)
                .Add(aCol5)


            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridPending.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridPending.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()

            Dim j As Integer = 0, pcount As Integer = 0
            Do While j < dtP.Rows.Count
                pcount = pcount + 1
                j = j + 1
            Loop
            Me.lbltotalPending.Text = "Total Count : " & pcount.ToString & " Records"

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub populate4Approval()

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
                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_populateRefunds", conn)
                myCommand.CommandType = CommandType.StoredProcedure

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
                myCommand.Parameters("@Status").Value = "F"


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
            myCommand.Parameters("@RefundID").Value = "-1"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@who", SqlDbType.VarChar))
            myCommand.Parameters("@who").Value = UDept
            'myCommand.Parameters("@who").Value = "IT"

                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "RefundAuthorisation")
                dtUser = dsUser.Tables("RefundAuthorisation")
                grid4Approval.SetDataBinding(dsUser, "RefundAuthorisation")
                dtF = dtUser
                Dim aGridTableStyle As New DataGridTableStyle
                aGridTableStyle.MappingName = "RefundAuthorisation"

                Dim aCol0 As New DataGridTextBoxColumn
                Dim aCol1 As New DataGridTextBoxColumn
                Dim aCol2 As New DataGridTextBoxColumn
                Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
                Dim boolCol As New DataGridBoolColumn

                With boolCol

                    .MappingName = "BoolColumn"
                    .HeaderText = "Select"
                    .AllowNull = True
                    .Width = 50
                End With
                With aCol0
                    .MappingName = "pkiRefundID"
                    .HeaderText = "Refund ID"
                    .Width = 100
                    .Alignment = HorizontalAlignment.Left
                End With
                With aCol1
                    .MappingName = "fkiClientID"
                    .HeaderText = "Employer Name"
                    .Width = 300
                    .Alignment = HorizontalAlignment.Left
                    .TextBox.ReadOnly = True
                End With
                With aCol2
                    .MappingName = "dtePosted"
                    .HeaderText = "Request Date"
                    .Alignment = HorizontalAlignment.Center
                    .Format = "yyyy/MM/dd"
                End With
                With aCol3
                    .MappingName = "AmountRecieved"
                    .HeaderText = "Amount Recieved"
                    .Alignment = HorizontalAlignment.Right
                    .TextBox.Enabled = False
                    .Format = ("###,0##.00")
                End With
                With aCol4
                    .MappingName = "AmountRefunded"
                    .HeaderText = "Amount Refunded"
                    .Alignment = HorizontalAlignment.Right
                    .TextBox.Enabled = False
                    .Format = ("###,0##.00")
            End With

            With aCol5
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Lodgment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

                With aGridTableStyle.GridColumnStyles
                    .Add(boolCol)
                    .Add(aCol0)
                    .Add(aCol1)
                    .Add(aCol2)
                    .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                End With
                '
                ' Add the GridColumnStyles to the aGridTableStyle.
                '
                If grid4Approval.TableStyles.Count <= 0 Then
                    aGridTableStyle.AlternatingBackColor = Color.LightGray
                    grid4Approval.TableStyles.Add(aGridTableStyle)
                Else
                End If
                conn.Close()

                Dim j As Integer = 0, pcount As Integer = 0
                Do While j < dtF.Rows.Count
                    pcount = pcount + 1
                    j = j + 1
                Loop
                Me.lbltotalForApproval.Text = "Total Count : " & pcount.ToString & " Records"

            Catch ex As Exception
                MsgBox("" & ex.Message)
            End Try





    End Sub

    Private Sub populateApproved()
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
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_populateRefunds", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
            myCommand.Parameters("@Status").Value = "A"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
            myCommand.Parameters("@RefundID").Value = "-1"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@who", SqlDbType.VarChar))
            'myCommand.Parameters("@who").Value = UDept
            myCommand.Parameters("@who").Value = "IT"


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "RefundAuthorisation")
            dtUser = dsUser.Tables("RefundAuthorisation")
            gridApproved.SetDataBinding(dsUser, "RefundAuthorisation")
            dtA = Nothing
            dtA = dtUser
            ' MsgBox("" & dtA.Rows.Count)
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "RefundAuthorisation"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn

            With boolCol

                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With aCol0
                .MappingName = "pkiRefundID"
                .HeaderText = "Refund ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "fkiClientID"
                .HeaderText = "Employer Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "dtePosted"
                .HeaderText = "Request Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol3
                .MappingName = "AmountRecieved"
                .HeaderText = "Amount Recieved"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With
            With aCol4
                .MappingName = "AmountRefunded"
                .HeaderText = "Amount Refunded"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With
            With aCol5
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Lodgment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridApproved.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridApproved.TableStyles.Add(aGridTableStyle)
            Else
            End If

            conn.Close()

            Dim j As Integer = 0, pcount As Integer = 0
            Do While j < dtA.Rows.Count
                pcount = pcount + 1
                j = j + 1
            Loop
            Me.lbltotalApproved.Text = "Total Count : " & pcount.ToString & " Records"

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try





    End Sub
    Private Sub populateAll()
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
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_populateRefunds", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
            myCommand.Parameters("@Status").Value = ""


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
            myCommand.Parameters("@RefundID").Value = "-1"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@who", SqlDbType.VarChar))
            'myCommand.Parameters("@who").Value = UDept
            myCommand.Parameters("@who").Value = "IT"


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "RefundAuthorisation")
            dtUser = dsUser.Tables("RefundAuthorisation")
            gridAll.SetDataBinding(dsUser, "RefundAuthorisation")
            dtAl = dtUser
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "RefundAuthorisation"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn

            With boolCol

                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With aCol0
                .MappingName = "pkiRefundID"
                .HeaderText = "Refund ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "fkiClientID"
                .HeaderText = "Employer Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "dtePosted"
                .HeaderText = "Request Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol3
                .MappingName = "AmountRecieved"
                .HeaderText = "Amount Recieved"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With
            With aCol4
                .MappingName = "AmountRefunded"
                .HeaderText = "Amount Refunded"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With
            With aCol5
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Lodgment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridAll.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridAll.TableStyles.Add(aGridTableStyle)
            Else
            End If

            conn.Close()

            Dim j As Integer = 0, pcount As Integer = 0
            Do While j < dtAl.Rows.Count
                pcount = pcount + 1
                j = j + 1
            Loop
            Me.lbltotalAll.Text = "Total Count : " & pcount.ToString & " Records"


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try





    End Sub

    Private Sub txtPEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPEdit.Click

        Dim i As Integer
        Dim actid As New ArrayList
        actid.Clear()

        Do While i < dtP.Rows.Count
            If gridPending.Item(i, 0) = True Then
                actid.Add(gridPending.Item(i, 1))
            Else
            End If
            i = i + 1
        Loop

        actid.TrimToSize()
        If actid.Count > 1 Or actid.Count = 0 Then
            MsgBox("Error r200 : No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If
        'Dim Ver As New frmActivityEntry
        Dim frmRef As New frmRefundform

        Me.Hide()
        frmRef.lblSelID.Text = actid.Item(0).ToString
        frmRef.cmdSave.Visible = True

        frmRef.ShowDialog()
        Me.Show()

    End Sub

    Private Sub frmRefundform2_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        'myMcon
        mycon.CloseConnection()
        myMcon.CloseMConnection()
        
    End Sub

    Private Sub frmRefundform2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



       ' updateMerger("18298", "A")


        myMcon.initialDBConnection()
        mycon.initialPDBConnection()

        populatePending()
        populate4Approval()
        populateApproved()
        populateAll()


     

        If UDept = "IT" And accessLevel = 1 And RefundMod = 1 Then

            Me.btnCSOApprove.Visible = True
            Me.btnRSKApprove.Visible = False
            Me.btnFINApprove.Visible = False
            Me.btnFADApprove.Visible = False

        ElseIf UDept = "IC" And accessLevel = 1 And RefundMod = 1 Then

            Me.btnRSKApprove.Visible = True
            Me.btnCSOApprove.Visible = False
            Me.btnFINApprove.Visible = False
            Me.btnFADApprove.Visible = False

        ElseIf UDept = "FIN" And accessLevel = 1 And RefundMod = 1 Then

            Me.btnFINApprove.Visible = True
            Me.btnCSOApprove.Visible = False
            Me.btnRSKApprove.Visible = False
            Me.btnFADApprove.Visible = False

        ElseIf UDept = "FAD" And accessLevel = 1 And RefundMod = 1 Then
            Me.btnFADApprove.Visible = True
            Me.btnCSOApprove.Visible = False
            Me.btnRSKApprove.Visible = False
            Me.btnFINApprove.Visible = False

        ElseIf accessLevel = 0 And RefundMod = 1 Then

            Me.btnFADApprove.Visible = False
            Me.btnCSOApprove.Visible = False
            Me.btnRSKApprove.Visible = False
            Me.btnFINApprove.Visible = False

        ElseIf UDept = "" Then

            Me.btnCSOApprove.Visible = False
            Me.btnRSKApprove.Visible = False
            Me.btnFINApprove.Visible = False
            Me.btnFADApprove.Visible = False

            Exit Sub
        End If


    End Sub

    Private Sub btnGetApproval_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetApproval.Click

        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Try

            Do While i < dtP.Rows.Count
                If gridPending.Item(i, 0) = True Then
                    actiD.Add(gridPending.Item(i, 1))
                Else
                End If
                i = i + 1
            Loop

            actiD.TrimToSize()
            updateActivity("F", actiD, "")

        Catch ex As Exception
            MsgBox("Error !!! : Improper Item Selection. Ensure that all Selected Rows are Enabled.")
        End Try

       
    End Sub

    Public Sub updateActivity(ByVal status As String, ByVal RList As ArrayList, ByVal who As String)
        Try
            Dim i As Integer
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim dApproved As Date = Date.Now
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim retn As Integer

            myCon.ConnectionString = cont_string
            myCon.Open()
            ' myComm.CommandType = CommandType.Text
            ' myComm.Connection = myCon
            Do While i < RList.Count

                ' If who = "FAD" Then

                '    myComm.CommandText = "update tblRefundAuthorisation set FADApproval =  '1',FADApprovalDate = '" & dApproved & "' where pkiRefundID = '" & RList.Item(i) & "'"

                'ElseIf who = "RSK" Then
                '    myComm.CommandText = "update tblRefundAuthorisation set RSKApproval =  '1',RSKApprovalDate = '" & dApproved & "' where pkiRefundID = '" & RList.Item(i) & "'"

                'ElseIf who = "FIN" Then
                '    myComm.CommandText = "update tblRefundAuthorisation set FINApproval =  '1',FINApprovalDate = '" & dApproved & "' where pkiRefundID = '" & RList.Item(i) & "'"

                'ElseIf who = "COO" Then
                '    myComm.CommandText = "update tblRefundAuthorisation set COOApproval =  '1', COOApprovalDate = '" & dApproved & "' where pkiRefundID = '" & RList.Item(i) & "'"
                'Else
                If who = "" Then
                    myComm.CommandText = "update tblRefundAuthorisation set Status = '" & status & "' where pkiRefundID = '" & RList.Item(i) & "'"
                    myComm.CommandType = CommandType.Text
                    myComm.Connection = myCon
                    myComm.ExecuteNonQuery()
                End If

               
                i = i + 1
            Loop
            i = 0


            Do While i < RList.Count

                myComm = New SqlClient.SqlCommand("ml_sp_upDateRefunds", myCon)
                myComm.CommandType = CommandType.StoredProcedure
                myComm.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
                myComm.Parameters("@RefundID").Value = CInt(RList.Item(i))

                myComm.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
                myComm.Parameters("@Status").Value = "A"

                myComm.Parameters.Add(New SqlClient.SqlParameter("@ApprovedBy", SqlDbType.VarChar, 100))
                myComm.Parameters("@ApprovedBy").Value = who

                myComm.Parameters.Add(New SqlClient.SqlParameter("@ProxyUser", SqlDbType.VarChar, 100))
                myComm.Parameters("@ProxyUser").Value = UName


                daUser.SelectCommand = myComm
                daUser.Fill(dsUser, "RefundAuthorisation")
                dtUser = dsUser.Tables("RefundAuthorisation")




                If dtUser.Rows(0).Item(0).ToString = "" Then
                    retn = 5
                Else
                    retn = CInt(dtUser.Rows(0).Item(0))
                End If

                If retn = 0 Then
                    MsgBox("Error r100: Error on Refund ID " & CInt(RList.Item(i)).ToString & ", Outstanding Fund is less than Amount to Refund", MsgBoxStyle.Information)
                    populatePending()
                    populate4Approval()
                    populateApproved()
                    populateAll()
                    Exit Sub
                ElseIf retn = 3 Then

                    updateMerger(CInt(RList.Item(i)), "A")

                End If


                i = i + 1

            Loop

            myCon.Close()
            populatePending()
            populate4Approval()
            populateApproved()
            populateAll()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub updateMerger(ByVal refundID As Integer, ByVal status As Char)

        Dim cont As String = ""

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()

        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser, daaUser As New SqlClient.SqlDataAdapter
            Dim dsUser, dssUser As New DataSet
            Dim dtUser, dttUser As New DataTable
            Dim i As Integer = 0, uploadAmt As Decimal = 0
            myComm.CommandTimeout = 1000
            myCon.ConnectionString = cont_string

            myCon.Open()
            myComm.Connection = myCon

            'myComm.CommandText = "update  tblRefundAuthorisation set status = @Status where pkiRefundID = '" & refundID & "'"
            'myComm.CommandType = CommandType.Text
            'myComm.ExecuteNonQuery()


            myComm.CommandText = "select AmountRefunded,ID_JournalDetail from tblRefundAuthorisation where pkiRefundID = '" & refundID & "' and status = 'F'"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblRefundAuthorisation")
            dtUser = dsUser.Tables("tblRefundAuthorisation")

            Do While i < dtUser.Rows.Count

                uploadAmt = dtUser.Rows(i).Item("AmountRefunded")

                Dim j As Integer = 0
                dttUser = New DataTable
                dssUser = New DataSet
                daaUser = New SqlClient.SqlDataAdapter
                cmdUser.Connection = myCon

               ' cmdUser.CommandText = "select id_journaldetail,refunds,oustanding,description from contributioncontrol where intMasterLodgmentID = '" & dtUser.Rows(i).Item("ID_JournalDetail") & "' order by oustanding desc"


cmdUser.CommandText = "select id_journaldetail,refunds,((localamount - ( PanaltyPaid + numTCFMovement + (select isnull(sum(amount),0) from dbo.LogdeRefundDetaill where id = a.id_journaldetail) + (select isnull(sum(amount),0) from dbo.LogdeReversalDetaill where id = a.id_journaldetail))) - (select isnull(sum(amount),0) from LogdeprocessedDetaill where id = a.id_journaldetail and isPenalty = 0)) as CalOutStanding from contributioncontrol a where intMasterLodgmentID = '9809107' order by 3 desc"



                cmdUser.CommandType = CommandType.Text
                daaUser.SelectCommand = cmdUser
                daaUser.Fill(dssUser, "contributioncontrol")
                dttUser = dssUser.Tables("contributioncontrol")

                Do While j < dttUser.Rows.Count


                    If uploadAmt > dttUser.Rows(j).Item("oustanding") And uploadAmt > 0 Then


                        cmdUser = New SqlClient.SqlCommand
                        cmdUser.Connection = myCon
                        cmdUser.CommandText = "update moneybook_fund.dbo.contributioncontrol set refunds = isnull(refunds,0) + '" & dttUser.Rows(j).Item("oustanding") & "',Oustanding = Oustanding - '" & dttUser.Rows(j).Item("oustanding") & "',Balance = isnull(Balance,0) - '" & dttUser.Rows(j).Item("oustanding") & "' where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"
                        cmdUser.CommandType = CommandType.Text
                        cmdUser.ExecuteNonQuery()



                        cmdUser = New SqlClient.SqlCommand
                        cmdUser.Connection = myCon
                        cmdUser.CommandText = "insert into LogdeRefundDetaill (ID,Naration,Amount,Description,D_ate,fkiRefundID) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & dttUser.Rows(j).Item("description") & "','" & dttUser.Rows(j).Item("oustanding") & "','System Refund','" & DateTime.Parse(Now).ToString("yyyy-MM-dd") & "','" & refundID & "')"
                        cmdUser.CommandType = CommandType.Text
                        cmdUser.ExecuteNonQuery()



                        cmdUser = New SqlClient.SqlCommand
                        cmdUser.Connection = myCon
                        cmdUser.CommandText = "update  tblRefundAuthorisation set status = '" & status & "' where pkiRefundID = '" & refundID & "'"
                        cmdUser.CommandType = CommandType.Text
                        cmdUser.ExecuteNonQuery()


                    ElseIf dttUser.Rows(j).Item("oustanding") - uploadAmt > -100 And uploadAmt > 0 Then


                        cmdUser = New SqlClient.SqlCommand
                        cmdUser.Connection = myCon
                      '  cmdUser.CommandText = "update moneybook_fund.dbo.contributioncontrol set processed_fund = isnull(processed_fund,0) + '" & uploadAmt & "',Oustanding = Oustanding - '" & uploadAmt & "' where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"

cmdUser.CommandText = "update moneybook_fund.dbo.contributioncontrol set refunds = isnull(refunds,0) + '" & uploadAmt & "',Oustanding = Oustanding - '" & uploadAmt & "',Balance = isnull(Balance,0) - '" & uploadAmt & "' where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"

                        cmdUser.CommandType = CommandType.Text
                        cmdUser.ExecuteNonQuery()



                        cmdUser = New SqlClient.SqlCommand
                        cmdUser.Connection = myCon

cmdUser.CommandText = "insert into LogdeRefundDetaill (ID,Naration,Amount,Description,D_ate,fkiRefundID) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & dttUser.Rows(j).Item("description") & "','" & uploadAmt & "','System Refund','" & DateTime.Parse(Now).ToString("yyyy-MM-dd") & "','" & refundID & "')"

                        cmdUser.CommandType = CommandType.Text
                        cmdUser.ExecuteNonQuery()



                        cmdUser = New SqlClient.SqlCommand
                        cmdUser.Connection = myCon

cmdUser.CommandText = "update  tblRefundAuthorisation set status = '" & status & "' where pkiRefundID = '" & refundID & "'"

                        cmdUser.CommandType = CommandType.Text
                        cmdUser.ExecuteNonQuery()

                        uploadAmt = uploadAmt - uploadAmt


                    End If

                    uploadAmt = uploadAmt - dttUser.Rows(j).Item("oustanding")

                    j = j + 1
                Loop

                i = i + 1

            Loop

            myCon.Close()




        Catch ex As Exception
          MsgBox("" & ex.Message)
           '  getUpdateSummary(processDate)
           ' errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()
        End Try

    End Sub

    Private Sub btnRetrieve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRetrieve.Click
        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Try

            Do While i < dtF.Rows.Count
                If grid4Approval.Item(i, 0) = True Then
                    actiD.Add(grid4Approval.Item(i, 1))
                Else
                End If
                i = i + 1
            Loop
            actiD.TrimToSize()
            If actiD.Count > 1 Then

                MsgBox("Multiple selection is not supported", MsgBoxStyle.Information)
                Exit Sub
            End If

            If MsgBox("Do you want to Retrieve ?. Please state Reason for Retrieval !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                Dim Comment As New frmRefundComment
                ledgmentID = actiD.Item(0)
                Comment.ShowDialog()
                'Comment.frmRefundComment(actiD)

                If UnClearCID <> 0 Then



                    'Do While i < dtF.Rows.Count
                    '    If grid4Approval.Item(i, 0) = True Then
                    '        actiD.Add(grid4Approval.Item(i, 1))
                    '    Else
                    '    End If
                    '    i = i + 1
                    'Loop

                    actiD.TrimToSize()
                    updateActivity("P", actiD, "")

                Else

                End If

            Else

            End If


        Catch ex As Exception
            MsgBox("Error !!! : Improper Item Selection. Ensure all Selected Rows are Enabled")
        End Try

    End Sub

    Private Sub btnPTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPTagAll.Click

        Dim i As Integer = 0
        Do While i < dtP.Rows.Count
            gridPending.Item(i, 0) = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnPUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPUnTagAll.Click
        Dim i As Integer = 0
        Do While i < dtP.Rows.Count
            gridPending.Item(i, 0) = False
            i = i + 1
        Loop
    End Sub

    Private Sub btnFTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFTagAll.Click


        Dim i As Integer = 0
        Do While i < dtF.Rows.Count
            grid4Approval.Item(i, 0) = True
            i = i + 1

        Loop

    End Sub

    Private Sub btnFUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFUnTagAll.Click

        Dim i As Integer = 0
        Do While i < dtF.Rows.Count
            grid4Approval.Item(i, 0) = False
            i = i + 1

        Loop

    End Sub

    Private Sub txtPView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPView.Click

        Dim i As Integer
        Dim actid As New ArrayList
        actid.Clear()

        Do While i < dtP.Rows.Count
            If gridPending.Item(i, 0) = True Then
                actid.Add(gridPending.Item(i, 1))
            Else
            End If
            i = i + 1
        Loop

        actid.TrimToSize()
        If actid.Count > 1 Or actid.Count = 0 Then
            MsgBox("Error r200 : No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If

        Dim frmRef As New frmRefundform

        Me.Hide()
        frmRef.lblSelID.Text = actid.Item(0).ToString
        frmRef.cmdSave.Visible = False
        frmRef.ShowDialog()
        Me.Show()
    End Sub

    Private Sub btnFView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFView.Click

        Dim i As Integer
        Dim actid As New ArrayList
        actid.Clear()

        Do While i < dtF.Rows.Count
            If grid4Approval.Item(i, 0) = True Then
                actid.Add(grid4Approval.Item(i, 1))
            Else
            End If
            i = i + 1
        Loop

        actid.TrimToSize()
        'If actid.Count > 1 Or actid.Count = 0 Then
        '    MsgBox("Error r200 : No Selection or Multiple Selection is not Allowed...")
        '    Exit Sub
        'End If

        If actid.Count = 0 Then
            MsgBox("Error r200 : No Selection is not Allowed...")
            Exit Sub
        End If

        Dim frmRef As New frmRefundform

        Me.Hide()
        frmRef.lblSelID.Text = actid.Item(0).ToString
        frmRef.cmdSave.Visible = False
        frmRef.aryID = actid
        frmRef.ShowDialog()
        Me.Show()
        populatePending()
        populate4Approval()
        populateApproved()
        populateAll()

    End Sub

    Private Sub btnAView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAView.Click
        Dim i As Integer
        Dim actid As New ArrayList
        actid.Clear()
        Do While i < dtA.Rows.Count
            If gridApproved.Item(i, 0) = True Then
                actid.Add(gridApproved.Item(i, 1))
            Else
            End If
            i = i + 1
        Loop

        actid.TrimToSize()
        If actid.Count = 0 Then
            MsgBox("Error r200 : No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If

        'If actid.Count > 1 Or actid.Count = 0 Then
        '    MsgBox("Error r200 : No Selection or Multiple Selection is not Allowed...")
        '    Exit Sub
        'End If

        Dim frmRef As New frmRefundform

        Me.Hide()
        frmRef.lblSelID.Text = actid.Item(0).ToString
        frmRef.aryID = actid
        frmRef.cmdSave.Visible = False
        frmRef.ShowDialog()
        Me.Show()
    End Sub

    Private Sub btnAlView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAlView.Click

        Dim i As Integer
        Dim actid As New ArrayList
        actid.Clear()



        Do While i < dtAl.Rows.Count
            If gridAll.Item(i, 0) = True Then
                actid.Add(gridAll.Item(i, 1))
            Else
            End If
            i = i + 1
        Loop

        actid.TrimToSize()

        If actid.Count = 0 Then
            MsgBox("Error r200 : No Entry is Selected...")
            Exit Sub
        End If

        'If actid.Count > 1 Or actid.Count = 0 Then
        '    MsgBox("Error r200 : No Selection or Multiple Selection is not Allowed...")
        '    Exit Sub
        'End If

        Dim frmRef As New frmRefundform

        Me.Hide()
        frmRef.lblSelID.Text = actid.Item(0).ToString
        frmRef.aryID = actid
        frmRef.cmdSave.Visible = False
        frmRef.ShowDialog()
        Me.Show()

    End Sub

    Private Sub btnFADApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFADApprove.Click


        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Try

            Do While i < dtF.Rows.Count
                If grid4Approval.Item(i, 0) = True Then
                    actiD.Add(grid4Approval.Item(i, 1))
                Else
                End If
                i = i + 1
            Loop

            actiD.TrimToSize()


            If MsgBox("Do You Want to Approve the Selected" & " " & actiD.Count & " " & "Refund Entries...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                If actiD.Count <= 0 Then
                    Exit Sub
                End If

            Else
                If lblRundID.Count <= 0 Then
                    Exit Sub
                End If

                Exit Sub
            End If


            updateActivity("A", actiD, "FAD")


        Catch ex As Exception

            MsgBox("Error ! Improper Item Selection. Ensure that all Selected Row(s) are Enabled")

        End Try
       
    End Sub

    Private Sub grid4Approval_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles grid4Approval.Click
        calSelectedItem()
    End Sub

    Private Sub grid4Approval_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grid4Approval.CurrentCellChanged


        Dim row As Integer = grid4Approval.CurrentRowIndex
        grid4Approval.Item(row, 0) = True
        If grid4Approval.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If


        If lblRundID.Contains(grid4Approval.Item(row, 1)) = True Then
            grid4Approval.Item(row, 0) = False
            Dim indx As Integer = lblRundID.IndexOf(grid4Approval.Item(row, 1))
            lblRundID.RemoveAt(indx)
            Exit Sub
        End If

        'lblID.Capacity = 30

        lblRundID.Add(grid4Approval.Item(row, 1))

        calSelectedItem()




    End Sub

    Private Sub grid4Approval_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grid4Approval.Navigate

    End Sub

    Private Sub btnRSKApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRSKApprove.Click

        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Try

            Do While i < dtF.Rows.Count
                If grid4Approval.Item(i, 0) = True Then
                    actiD.Add(grid4Approval.Item(i, 1))
                Else
                End If
                i = i + 1
            Loop

            actiD.TrimToSize()


            If MsgBox("Do You Want to Approve the Selected" & " " & actiD.Count & " " & "Refund Entries...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                If actiD.Count <= 0 Then
                    Exit Sub
                End If

            Else
                If lblRundID.Count <= 0 Then
                    Exit Sub
                End If

                Exit Sub
            End If


            updateActivity("A", actiD, "RSK")


        Catch ex As Exception

            MsgBox("Error ! Improper Item Selection. Ensure that all Selected Row(s) are Enabled")

        End Try

       

    End Sub

    Private Sub btnFINApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFINApprove.Click

        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Try

            Do While i < dtF.Rows.Count
                If grid4Approval.Item(i, 0) = True Then
                    actiD.Add(grid4Approval.Item(i, 1))
                Else
                End If
                i = i + 1
            Loop

            actiD.TrimToSize()


            If MsgBox("Do You Want to Approve the Selected" & " " & actiD.Count & " " & "Refund Entries...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                If actiD.Count <= 0 Then
                    Exit Sub
                End If

            Else
                If lblRundID.Count <= 0 Then
                    Exit Sub
                End If

                Exit Sub
            End If


            updateActivity("A", actiD, "FIN")


        Catch ex As Exception

            MsgBox("Error ! Improper Item Selection. Ensure that all Selected Row(s) are Enabled")

        End Try

        


    End Sub

    Private Sub btnCSOApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCSOApprove.Click

        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()
        Try

            Do While i < dtF.Rows.Count
                If grid4Approval.Item(i, 0) = True Then
                    actiD.Add(grid4Approval.Item(i, 1))
                Else
                End If
                i = i + 1
            Loop

            actiD.TrimToSize()


            If MsgBox("Do You Want to Approve the Selected" & " " & actiD.Count & " " & "Refund Entries...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                If actiD.Count <= 0 Then
                    Exit Sub
                End If

            Else
                If lblRundID.Count <= 0 Then
                    Exit Sub
                End If

                Exit Sub
            End If


            updateActivity("A", actiD, "COO")

        Catch ex As Exception
            MsgBox("Error ! Improper Item Selection. Ensure that all Selected Row(s) are Enabled")
        End Try
       

    End Sub

    Private Sub btnNew_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.MouseHover
        Me.ToolTip1.SetToolTip(btnNew, "New Refund")
    End Sub

    Private Sub btnGetApproval_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGetApproval.MouseHover
        Me.ToolTip1.SetToolTip(btnGetApproval, "Get Approval")
    End Sub

    Private Sub cmdPEdit_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdPEdit.MouseHover
        Me.ToolTip1.SetToolTip(cmdPEdit, "Edit")
    End Sub

    Private Sub txtPView_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPView.MouseHover
        Me.ToolTip1.SetToolTip(txtPView, "View")
    End Sub

    Private Sub btnPTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPTagAll.MouseHover
        Me.ToolTip1.SetToolTip(btnPTagAll, "Tag All")
    End Sub

    Private Sub btnPUnTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPUnTagAll.MouseHover
        Me.ToolTip1.SetToolTip(btnPUnTagAll, "Un-Tag All")
    End Sub

    Private Sub btnRetrieve_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRetrieve.MouseHover
        Me.ToolTip1.SetToolTip(btnRetrieve, "Retrieve")
    End Sub

    Private Sub btnFTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFTagAll.MouseHover
        Me.ToolTip1.SetToolTip(btnFTagAll, "Tag All")
    End Sub

    Private Sub btnFUnTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFUnTagAll.MouseHover
        Me.ToolTip1.SetToolTip(btnFUnTagAll, "Un-Tag All")
    End Sub

    Private Sub btnFADApprove_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFADApprove.MouseHover
        Me.ToolTip1.SetToolTip(btnFADApprove, "Head Of FAD's Approval")
    End Sub

    Private Sub btnRSKApprove_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRSKApprove.MouseHover
        Me.ToolTip1.SetToolTip(btnRSKApprove, "Head Of Internal Control's Approval")
    End Sub

    Private Sub btnFINApprove_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFINApprove.MouseHover
        Me.ToolTip1.SetToolTip(btnFINApprove, "Head Of Finance's Approval")
    End Sub

    Private Sub btnCSOApprove_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCSOApprove.MouseHover
        Me.ToolTip1.SetToolTip(btnCSOApprove, "COO's Approval")
    End Sub

    Private Sub btnFView_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFView.MouseHover
        Me.ToolTip1.SetToolTip(btnFView, "View")
    End Sub

    Private Sub btnAView_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAView.MouseHover
        Me.ToolTip1.SetToolTip(btnAView, "View")

    End Sub

    Private Sub btnAlView_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAlView.MouseHover
        Me.ToolTip1.SetToolTip(btnAlView, "View")
    End Sub



    Private Sub calSelectedItem()
        Dim i As Integer = 0, selAmount As Double
        selAmount = 0
        Do While i < dtF.Rows.Count



            If grid4Approval.Item(i, 0) = True Then
                selAmount = selAmount + CDbl(grid4Approval.Item(i, 5).ToString.Replace(",", ""))
            Else

            End If


            i = i + 1

        Loop

        lblAmount.Text = selAmount.ToString("N###,0##.00") & " of " & dtF.Rows.Count & " Records"


    End Sub




    Private Sub gridPending_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridPending.CurrentCellChanged

        'row = gridPending.CurrentRowIndex
        'If gridPending.Item(row, 0) Is DBNull.Value Then
        '    Exit Sub
        'Else
        'End If

        row = gridPending.CurrentRowIndex
       


        If gridPending.Item(row, 0) = True Then
            gridPending.Item(row, 0) = False
        ElseIf gridPending.Item(row, 0) = False Then
            gridPending.Item(row, 0) = True
        ElseIf gridPending.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        End If

        

        Dim sb As New StringBuilder
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim cmts As New ArrayList, i As Integer = 0
        myCon.ConnectionString = cont_string
        myCon.Open()

        Try

            myComm = New SqlClient.SqlCommand("select * from tblRefundComment where fkiRefundID = '" & CInt(gridPending.Item(row, 1)) & "'", myCon)
            myComm.CommandType = CommandType.Text
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblRefundComment")
            dtUser = dsUser.Tables("tblRefundComment")
            cmts.Clear()
            Do While i < dtUser.Rows.Count
                sb.Append(dtUser.Rows(i).Item("CommentBy") & ":  " & dtUser.Rows(i).Item("Comment"))
                'sb.Append("<br></br>")
                sb.AppendLine()
                'cmts.Add(dtUser.Rows(i).Item("Comment"))
                i = i + 1
            Loop

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally
            myCon.Close()

        End Try

        Me.ToolTip2.SetToolTip(Me.gridPending, sb.ToString)

        getRefund(CInt(gridPending.Item(row, 1)))

    End Sub

    Private Sub getRefund(ByVal rID As Integer)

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


        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_populateRefunds", conn)
        myCommand.CommandType = CommandType.StoredProcedure

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
        myCommand.Parameters("@Status").Value = ""

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
        myCommand.Parameters("@RefundID").Value = rID

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@who", SqlDbType.VarChar))
        'myCommand.Parameters("@who").Value = UDept
        myCommand.Parameters("@who").Value = "IT"


        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "RefundAuthorisation")
        dtUser = dsUser.Tables("RefundAuthorisation")


    End Sub

    Private Function checkComments(ByVal refundID As Integer) As ArrayList

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim cmts As New ArrayList, i As Integer = 0
        myCon.ConnectionString = cont_string
        myCon.Open()

        Try

            myComm = New SqlClient.SqlCommand("select * from tblRefundComment where fkiRefundID = '" & CInt(refundID) & "'", myCon)
            myComm.CommandType = CommandType.Text
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblRefundComment")
            dtUser = dsUser.Tables("tblRefundComment")

            cmts.Clear()
            Do While i < dtUser.Rows.Count
                cmts.Add(dtUser.Rows(i).Item("Comment"))
                i = i + 1
            Loop
            cmts.TrimToSize()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally
            myCon.Close()

        End Try

        Return cmts

    End Function

    Private Sub gridPending_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridPending.Navigate

    End Sub

    Private Sub btnComments_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnComments.Click

    End Sub
   

    Private Sub gridApproved_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridApproved.CurrentCellChanged


        Dim rows As Integer = gridApproved.CurrentRowIndex
        'gridApproved.Item(rows, 0) = True
        'If gridApproved.Item(rows, 0) Is DBNull.Value Then
        '    Exit Sub
        'Else
        'End If


        If gridApproved.Item(rows, 0) = True Then
            gridApproved.Item(rows, 0) = False
        ElseIf gridApproved.Item(rows, 0) = False Then
            gridApproved.Item(rows, 0) = True
        ElseIf gridApproved.Item(rows, 0) Is DBNull.Value Then
            Exit Sub
        End If


    End Sub

    Private Sub gridApproved_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridApproved.Navigate

    End Sub

    Private Sub gridAll_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridAll.CurrentCellChanged

        Dim rows As Integer = gridAll.CurrentRowIndex

        If gridAll.Item(rows, 0) = True Then
            gridAll.Item(rows, 0) = False
        ElseIf gridAll.Item(rows, 0) = False Then
            gridAll.Item(rows, 0) = True
        ElseIf gridAll.Item(rows, 0) Is DBNull.Value Then
            Exit Sub
        End If

        

    End Sub

    Private Sub gridAll_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridAll.Navigate

    End Sub

    Private Sub btnImport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImport.Click

        strFilePath = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            lstfileName.Add(OFD.FileNames(Counter))
        Next

        If lstfileName.Count = 0 Then
            Exit Sub
        Else
        End If

        txtfilename.Text = lstfileName.Item(0)

        fname = lstfileName.Item(0)
        Dim aryfile As Array = fname.Split("\")
        Array.Reverse(aryfile)
        fileName = aryfile(0)
        i = aryfile.Length - 1

        Do While i > 0
            If i = aryfile.Length - 1 Then
                strFilePath = strFilePath + aryfile(i)
            Else
                strFilePath = strFilePath + "\" + aryfile(i)
            End If
            i = i - 1
        Loop

        getPINs(strFilePath, fileName)

    End Sub

    Private Sub getPINs(ByVal path As String, ByVal myfile As String) 'As ArrayList
        Try

            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            
            conn.ConnectionString = cont_string
            conn.Open()

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String
            Dim pinarray As New ArrayList

            ' Load the file.
            strfilename = path & "\" & myfile

            'Check if file exist
            If File.Exists(strfilename) Then
                Dim tmpstream As StreamReader = File.OpenText(strfilename)
                Dim strlines() As String
                Dim strline() As String
                'Load content of file to strLines array

                strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)
                'Do While tmpstream.Peek() >= 0
                '    MsgBox("Testing :" & tmpstream.ReadLine())
                'Loop


                ' Redimension the array.
                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")

                If strline.Length < 9 Then
                    MsgBox("Numbers of Columns is less than Expected", MsgBoxStyle.Information)
                    Exit Sub
                Else
                End If

                num_cols = UBound(strline)
                Dim streamArrayList As ArrayList = New ArrayList(strlines)
                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                loopStream(streamArrayList)

            End If

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Sub

    Private Sub loopStream(ByVal dataArray As ArrayList)

        Dim x As Integer = 0
        Dim strline() As String
        Dim tDone As Integer
        Try


            Do While x < dataArray.Count

                strline = dataArray(x).ToString.Split(",")
                '  Dim mycon As New General
                Dim dt As New DataTable

                '  mycon.initialDBConnection()

                Dim RefundDate As Date, lodgmentID As Integer, ClientID As Integer, refundAmount As Double, Reasons As String, ParticipantNo As Integer, OriginDept As String, ReqOfficer As String, ICOfficer As String, Comments As String, balance As Double

                ' RefundDate = CDate(LTrim(RTrim(strline(0)).ToString))

                RefundDate = Now.Date

                lodgmentID = CInt(LTrim(RTrim(strline(1)).ToString))
                ' dt = mycon.getContribution(CInt(LTrim(RTrim(strline(1)).ToString)))
                dt = myMcon.getContribution(lodgmentID)

                ClientID = dt.Rows(0).Item("Employer_Code")
                balance = dt.Rows(0).Item("balance")
                refundAmount = CDbl(LTrim(RTrim(strline(2)).ToString))
                Reasons = LTrim(RTrim(strline(3)).ToString)
                ParticipantNo = CInt(LTrim(RTrim(strline(4)).ToString))
                OriginDept = frmRefundform.getDepartment(LTrim(RTrim(strline(5)).ToString)).Rows(0).Item(0).ToString
                ReqOfficer = LTrim(RTrim(strline(6)).ToString)
                ICOfficer = LTrim(RTrim(strline(7)).ToString)
                Comments = LTrim(RTrim(strline(8)).ToString)

                If ClientID > 0 And OriginDept <> "" And Comments <> "" And ICOfficer <> "" And ReqOfficer <> "" Then
                    insertData(RefundDate, lodgmentID, ClientID, refundAmount, Reasons, ParticipantNo, OriginDept, ReqOfficer, ICOfficer, Comments, balance, 0)

                    Dim newAlert As New eMailPushRefund
                    Dim gn As New General

                    gn.initialPDBConnection()
                    '   newAlert.sendMail(balance, refundAmount, dt.Rows(0).Item("ValueDate"), gn.getClientByID(ClientID).Rows(0).Item("txtClientName").ToString)

                    tDone = tDone + 1
                    gn = Nothing
                Else
                End If


                dataArray.RemoveAt(x)
                dataArray.TrimToSize()

                '  x = x + 1
                dt = Nothing

            Loop

            MsgBox(tDone.ToString & " Lodgments ID Uploaded Successfully", MsgBoxStyle.Information)

            populatePending()
            populate4Approval()
            populateApproved()
            populateAll()

        Catch ex As Exception
            MsgBox("Error ! : " & ex.Message)

            errorMsg("", ex, dataArray, x)
        End Try

    End Sub
    
    Private Sub errorMsg(ByVal msg As String, ByVal e As Exception, ByVal dataArray As ArrayList, ByVal id As Integer)

        Dim timea As String
        Dim ddate As New Date
        ddate = DateTime.Now
        timea = ddate.ToString
        Dim stError As New StringBuilder
        Try
            ' pinarray = ary
            dataArray.RemoveAt(id)
            dataArray.TrimToSize()
            loopStream(dataArray)

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Public Sub insertData(ByVal RefundDate As Date, ByVal lodgmentID As Integer, ByVal ClientID As Integer, ByVal refundAmount As Double, ByVal Reasons As String, ByVal ParticipantNo As Integer, ByVal OriginDept As String, ByVal ReqOfficer As String, ByVal ICOfficer As String, ByVal Comments As String, ByVal balance As Double, ByVal rowID As Integer)



        Dim myCon As New SqlClient.SqlConnection
        Dim de As New SqlClient.SqlDataAdapter
        Dim dcreate As Date

        dcreate = Date.Now
        dcreate = dcreate.AddDays(30)

        Try


            myCon.ConnectionString = cont_string
            myCon.Open()



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_addNewRefund", myCon)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
            myCommand.Parameters("@RefundID").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lblClientID", SqlDbType.Int))
            myCommand.Parameters("@lblClientID").Value = ClientID

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtAmtRecieved", SqlDbType.Decimal))
            myCommand.Parameters("@txtAmtRecieved").Value = balance

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtAmtRefunded", SqlDbType.Decimal))
            myCommand.Parameters("@txtAmtRefunded").Value = refundAmount

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtReasons", SqlDbType.VarChar))
            myCommand.Parameters("@txtReasons").Value = Reasons

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtPartCount", SqlDbType.Int))
            myCommand.Parameters("@txtPartCount").Value = ParticipantNo

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@cbDepartment", SqlDbType.VarChar))
            myCommand.Parameters("@cbDepartment").Value = OriginDept

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtReqOfficer", SqlDbType.VarChar))
            myCommand.Parameters("@txtReqOfficer").Value = ReqOfficer

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtIntOfficer", SqlDbType.VarChar))
            myCommand.Parameters("@txtIntOfficer").Value = ICOfficer

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtOtherComments", SqlDbType.VarChar))
            myCommand.Parameters("@txtOtherComments").Value = Comments

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dcreate", SqlDbType.DateTime))
            myCommand.Parameters("@dcreate").Value = Date.Now.Date

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtDate", SqlDbType.DateTime))
            myCommand.Parameters("@txtDate").Value = RefundDate


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtLodgmentID", SqlDbType.Int))
            myCommand.Parameters("@txtLodgmentID").Value = lodgmentID

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UName", SqlDbType.VarChar))
            myCommand.Parameters("@UName").Value = "o-taiwo"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@RowID", SqlDbType.VarChar))
            myCommand.Parameters("@RowID").Value = rowID


            'If Me.lblSelID.Text = "0" Then

            '    myComm.CommandText = "insert into tblRefundAuthorisation (fkiClientID,AmountRecieved,AmountRefunded,Reason,partCount,ReqDepartment,ReqOfficer,IntConOfficer,OtherComments,CreatedDate,dtePosted,ID_JournalDetail,Status,FADApproval,RSKApproval,FINApproval,COOApproval,CreatedBy) values ('" & Me.lblClientID.Text & "', '" & Me.txtAmtRecieved.Text & "','" & Me.txtAmtRefunded.Text & "','" & Me.txtReasons.Text & "','" & Me.txtPartCount.Text & "', '" & Me.cbDepartment.SelectedValue & "','" & Me.txtReqOfficer.Text & "','" & Me.txtIntOfficer.Text & "','" & Me.txtOtherComments.Text & "','" & dcreate & "','" & txtDate.Text & "','" & Me.txtLodgmentID.Text & "','P','0','0','0','0','" & UName & "') "

            'Else
            '    myComm.CommandText = "update tblRefundAuthorisation set fkiClientID = '" & Me.lblClientID.Text & "', AmountRecieved = '" & Me.txtAmtRecieved.Text & "', AmountRefunded = '" & Me.txtAmtRefunded.Text & "', Reason = '" & Me.txtReasons.Text & "', partCount = '" & Me.txtPartCount.Text & "',ReqDepartment = '" & Me.cbDepartment.SelectedValue & "', ReqOfficer =  '" & Me.txtReqOfficer.Text & "',IntConOfficer = '" & Me.txtIntOfficer.Text & "',OtherComments = '" & Me.txtOtherComments.Text & "',CreatedDate = '" & dcreate & "',dtePosted = '" & txtDate.Text & "', ID_JournalDetail = '" & Me.txtLodgmentID.Text & "' where pkiRefundID = '" & Me.lblSelID.Text & "' "


            'End If

            myCommand.ExecuteNonQuery()
            myCon.Close()


            ' populateEntries(0)
            'sendNotification()
            'newentry()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



        'Try
        '    Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        '    Dim daUser As New SqlClient.SqlDataAdapter
        '    Dim dsUser As New DataSet
        '    Dim dtUser As New DataTable
        '    Dim db As New DbConnection
        '    Dim i As Integer = 0
        '    db.DatabaseName = "Moneybook_Fund"
        '    db.ServerName = "p-enpower"
        '    db.UserName = "ibs"
        '    db.Password = "vaug"
        '    conn = db.con
        '    conn.Open()


        ' pinarray = aryPIN
        'pinarray.TrimToSize()
        ' Do While i < pinarray.Count
        'pinLocation = i
        'command.CommandText = "insert into tblLodgmentForChase (fkiClientID,AmountRecieved,AmountRefunded,Reason,partCount,dtePosted,ReqDepartment,ReqOfficer,IntConOfficer,OtherComments,CreatedBy,) VALUES ('" & CInt(pinarray.Item(i)) & "',0)"
        'command.CommandType = CommandType.Text
        'command.Connection = conn
        'command.ExecuteNonQuery()
        ''   tDone = tDone + 1
        ''  pinarray.RemoveAt(i)
        '' pinarray.TrimToSize()
        'i = 0
        ' Loop

        '   conn.Close()
        'MsgBox(tDone.ToString & " Lodgments ID Uploaded Successfully", MsgBoxStyle.Information)
        'Catch ex As Exception

        ' errorMsg("", ex, pinarray, pinLocation)

        ' End Try

    End Sub

Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        If MsgBox("Are You Sure You Want to Delete Select Reocrd(s)", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    Try

                      Do While i < dtP.Rows.Count
                          If gridPending.Item(i, 0) = True Then
                              actiD.Add(gridPending.Item(i, 1))
                          Else
                          End If
                          i = i + 1
                      Loop

                      actiD.TrimToSize()
                      removeApplications(actiD)

                  Catch ex As Exception
                      MsgBox("Error !!! : Improper Item Selection. Ensure that all Selected Rows are Enabled.")
                  End Try
        Else

        End If

        

End Sub

Private Sub removeApplications(ByVal recordList As ArrayList)

Try

            Dim i As Integer = 0
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim retn As Integer

            myCon.ConnectionString = cont_string
            myCon.Open()
            ' myComm.CommandType = CommandType.Text
            ' myComm.Connection = myCon

            Do While i < recordList.Count


                    myComm.CommandText = "update tblRefundAuthorisation set isActive = 'D', txtUserDeleted = '" & UName & "' where pkiRefundID = '" & recordList.Item(i) & "' and Status = 'P'"
                    myComm.CommandType = CommandType.Text
                    myComm.Connection = myCon
                    myComm.ExecuteNonQuery()

                i = i + 1

            Loop
populatePending()
Catch ex As Exception


End Try



End Sub

          Private Sub btnDelete_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.MouseHover
                    Me.ToolTip1.SetToolTip(btnDelete, "Get Approval")
          End Sub
End Class