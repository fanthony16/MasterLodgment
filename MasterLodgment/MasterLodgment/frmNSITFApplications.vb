Imports System.IO
Public Class frmNSITFApplications
    Dim lblAppID, lblBP, lblBF, lblBA, lblBZ, AryID, AryDesc, lblUpload As New ArrayList
    Dim dtForBatch, dtApplicationF, dtApplicationA, dtApplicationZ, dtPending, dtForApproval, dtApproved, dtFunded, dtUpload As New DataTable
    Dim partPIN As String = "", myselBatch As String
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim strFilePath As String
    Dim approvaltype As Char


    Private Sub frmNSITFApplications_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim i As Integer = 0

       

        Try

            'If aryPictures.Count > 0 Then

            '    Do While i < aryPictures.Count

            '        If File.Exists(aryPictures.Item(i).ToString) Then
            '            File.Delete(aryPictures.Item(i).ToString)
            '        Else
            '        End If

            '        i = i + 1
            '    Loop
            'Else
            'End If
            populateForBatch()
            loadGrids()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
       
    End Sub

    Private Sub showDocuments(ByVal appCode As String)


        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0
        db.DatabaseName = "Enpower_midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()


        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand(" select b.Description as DocumentType,pkiDocumentID as DocumentID from tblAppDocument a,tblDocument b where pkiDocumentID = fkiDocumentID and fkiApplicationCode = '" & appCode & "'", conn)
        myCommand.CommandType = CommandType.Text
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "tblAppDocument")
        dtUser = dsUser.Tables("tblAppDocument")




        gridDocument.SetDataBinding(dsUser, "tblAppDocument")
        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "tblAppDocument"

        Dim aCol0 As New DataGridTextBoxColumn


        With aCol0
            .MappingName = "DocumentType"
            .HeaderText = "Document Type"
            .Width = 200
            .Alignment = HorizontalAlignment.Left
            .ReadOnly = True
        End With






        With aGridTableStyle.GridColumnStyles

            .Add(aCol0)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If gridDocument.TableStyles.Count <= 0 Then
            aGridTableStyle.AlternatingBackColor = Color.LightGray
            gridDocument.TableStyles.Add(aGridTableStyle)

        Else
        End If
        conn.Close()

        AryDesc.Clear()
        AryID.Clear()

        Do While i < dtUser.Rows.Count

            AryID.Add(dtUser.Rows(i).Item("DocumentID"))
            AryDesc.Add(dtUser.Rows(i).Item("DocumentType"))
            i = i + 1

        Loop



    End Sub



    Private Function checkedDocuments(ByVal NSIFT As String, ByVal docCount As Integer) As Boolean


        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower_midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()


        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select count(*) from tblAppDocument where fkiApplicationCode = '" & NSIFT & "'", conn)
        myCommand.CommandType = CommandType.Text
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "tblAppDocument")
        dtUser = dsUser.Tables("tblAppDocument")
        conn.Close()

        If docCount > CInt(dtUser.Rows(0).Item(0)) Then
            Return False
        Else
            Return True
        End If

    End Function

    Private Sub loadGrids()

        loadBatches("P", Me.gridPending)
        loadBatches("F", Me.gridForApproval)
        loadBatches("A", Me.gridApproved)
        loadBatches("Z", Me.gridFunded)

    End Sub
    Private Sub populateForBatch()

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            '(cast (0 as bit)) as BoolColumn
            Dim bitcol As Boolean = False
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand(" select (cast (0 as bit)) as BoolColumn, * from tblApplication where txtBatchNo is null", conn)
            myCommand.CommandType = CommandType.Text

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Applications")
            dtUser = dsUser.Tables("Applications")
            dtForBatch = dtUser
            gridBatch.SetDataBinding(dsUser, "Applications")



            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Applications"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridBoolColumn
            Dim aCol8 As New DataGridTextBoxColumn

            'verif_date
            With aCol0
                .MappingName = "pkiApplicationCode"
                .HeaderText = "Application Code"
            End With
            With aCol1
                .MappingName = "txtIDno"
                .HeaderText = "PIN"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol2
                .MappingName = "txtNSIFTNo"
                .HeaderText = "NSIFT No"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol3
                .MappingName = "fkiClientID"
                .HeaderText = "Client ID"
                .Width = 100
                '.Alignment = HorizontalAlignment.Right
                '.TextBox.Enabled = True
                '.Format = ("###,0##.00")
            End With

            With aCol4
                .MappingName = "Status"
                .HeaderText = "Status"
                .Alignment = HorizontalAlignment.Center
            End With



            With aCol5
                .MappingName = "txtBatchNo"
                .HeaderText = "txtBatchNo"
                .Alignment = HorizontalAlignment.Left
                .Width = 250
            End With

            With aCol6
                .MappingName = "dteApplication"
                .HeaderText = "Application Date"
                .Format = "MM-dd-yyyy"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With

            With aCol7
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .Alignment = HorizontalAlignment.Center
                .Width = 50
                .AllowNull = True
            End With

            With aCol8
                .MappingName = "txtDocNo"
                .HeaderText = ""
                .Alignment = HorizontalAlignment.Center
                .Width = 1
                .ReadOnly = True
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol7)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol8)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridBatch.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridBatch.TableStyles.Add(aGridTableStyle)

            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub


    Private Sub loadApplication(ByVal startDate As Date, ByVal endDate As Date, ByVal PIN As String, ByVal batchNo As String, ByVal status As Char, ByVal approvalstatus As Char, ByVal mygrid As System.Windows.Forms.DataGrid)

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getApplications", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = startDate

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = endDate

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@PIN", SqlDbType.VarChar, 50))
            myCommand.Parameters("@PIN").Value = PIN


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@BatchNo", SqlDbType.VarChar, 100))
            myCommand.Parameters("@BatchNo").Value = batchNo


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
            myCommand.Parameters("@Status").Value = status

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ApprovalStatus", SqlDbType.Char, 5))
            myCommand.Parameters("@ApprovalStatus").Value = approvalstatus






            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Applications")
            dtUser = dsUser.Tables("Applications")

            If mygrid.Name = "gridForApprovalDetail" Then
                dtApplicationF = dtUser
            ElseIf mygrid.Name = "gridApprovedDetail" Then
                dtApplicationA = dtUser
            ElseIf mygrid.Name = "gridFundedDetail" Then
                dtApplicationZ = dtUser
            End If

            ' dtApplication = dtUser
            mygrid.SetDataBinding(dsUser, "Applications")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Applications"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn
            Dim aCol8 As New DataGridBoolColumn
            Dim aCol9 As New DataGridTextBoxColumn

            'verif_date
            With aCol8
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol0
                .MappingName = "pkiApplicationCode"
                .HeaderText = "Application Code"
            End With
            With aCol1
                .MappingName = "txtIDno"
                .HeaderText = "PIN"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol2
                .MappingName = "txtNSIFTNo"
                .HeaderText = "NSIFT No"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol3
                .MappingName = "fkiClientID"
                .HeaderText = "Client ID"
                .Width = 100
                '.Alignment = HorizontalAlignment.Right
                '.TextBox.Enabled = True
                '.Format = ("###,0##.00")
            End With

            With aCol4
                .MappingName = "Status"
                .HeaderText = "Status"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "txtBatchNo"
                .HeaderText = "txtBatchNo"
                .Alignment = HorizontalAlignment.Left
                .Width = 250
            End With

            With aCol6
                .MappingName = "dteApplication"
                .HeaderText = "Application Date"
                .Format = "MM-dd-yyyy"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With
            With aCol7
                .MappingName = "txtBalance"
                .HeaderText = "NSITF Balance"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With
            With aCol9
                .MappingName = "txtPencomBatch"
                .HeaderText = "Pencom Batch No."
                .Alignment = HorizontalAlignment.Left
                .Width = 250
            End With


            With aGridTableStyle.GridColumnStyles
                If mygrid.Name = "gridForApprovalDetail" Or mygrid.Name = "gridApprovedDetail" Then
                    .Add(aCol8)
                Else
                End If
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol9)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If mygrid.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                mygrid.TableStyles.Add(aGridTableStyle)

            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub editApplication(ByVal txtidno As String)

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select * from tblApplication where txtidno = '" & txtidno & "'", conn)
            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblApplication")
            dtUser = dsUser.Tables("tblApplication")

            conn.Close()

            Dim editApp As New frmNSIFTNewApplication
            editApp.txtPIN.Text = dtUser.Rows(0).Item("txtIDno")
            editApp.txtANSITFNo.Text = dtUser.Rows(0).Item("txtNSIFTNo")
            editApp.txtABalance.Text = dtUser.Rows(0).Item("txtBalance")
            editApp.txtDocumentNo.Text = dtUser.Rows(0).Item("txtDocNo")
            editApp.txtADate.Text = dtUser.Rows(0).Item("dteApplication")
            editApp.txtAAppCode.Text = dtUser.Rows(0).Item("pkiApplicationCode")
            showDocuments(CStr(dtUser.Rows(0).Item("pkiApplicationCode")))
            editApp.aryDocumentID.AddRange(Me.AryID)

            Do While i < Me.AryDesc.Count
                editApp.lstDDocument.Items.Add(Me.AryDesc.Item(i))
                i = i + 1
            Loop

            editApp.findRecord()
            editApp.ShowDialog()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try





    End Sub


    Private Sub loadBatches(ByVal status As Char, ByVal mygrid As System.Windows.Forms.DataGrid)

        Try

            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getApplicationBatch", conn)
            myCommand.CommandType = CommandType.StoredProcedure
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
            myCommand.Parameters("@Status").Value = status
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Batches")
            dtUser = dsUser.Tables("Batches")

            If status = "P" Then
                dtPending = dtUser
            ElseIf status = "F" Then
                dtForApproval = dtUser
            ElseIf status = "A" Then
                dtApproved = dtUser
            ElseIf status = "Z" Then
                dtFunded = dtUser
            End If


            ' SaveData = dtUser
            mygrid.SetDataBinding(dsUser, "Batches")


            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Batches"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridBoolColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn


            'verif_date

            With aCol0
                .MappingName = "txtBatchNo"
                .HeaderText = "Batch Code"
            End With

            With aCol1
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
            End With



            With aGridTableStyle.GridColumnStyles

                If mygrid.Name = "gridForApproval" Or mygrid.Name = "gridApproved" Or mygrid.Name = "gridFunded" Then
                    .Add(aCol0)
                Else
                    .Add(aCol1)
                    .Add(aCol0)
                End If

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If mygrid.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                mygrid.TableStyles.Add(aGridTableStyle)

            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    Private Sub btnPIN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPIN.Click
        loadApplication(Date.Now.Date, Date.Now.Date, LTrim(RTrim(Me.txtPIN.Text)), "", "P", "", gridApplications)
    End Sub

    Private Sub btnDate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDate.Click
        loadApplication(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), "", "", "D", "", gridApplications)
    End Sub

    Private Sub btnBatch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBatch.Click
        loadApplication(Date.Now.Date, Date.Now.Date, "", LTrim(RTrim(Me.txtBatchNo.Text)), "B", "", gridApplications)
    End Sub

    Private Sub gridBatch_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridBatch.CurrentCellChanged

        Try

            Dim row As Integer = gridBatch.CurrentRowIndex
            If gridBatch.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            gridBatch.Item(row, 0) = True

            'Dim docCount As Integer = gridBatch.Item(row, 8)
            'If Me.checkedDocuments(gridBatch.Item(row, 1), gridBatch.Item(row, 8)) = False Then
            '    MsgBox("Incomplete Documents. Application cannot be batched", MsgBoxStyle.Information)
            '    gridBatch.Item(row, 0) = False
            '    Exit Sub
            'Else
            'End If

            If lblAppID.Contains(gridBatch.Item(row, 1)) = True Then
                gridBatch.Item(row, 0) = False
                Dim indx As Integer = lblAppID.IndexOf(gridBatch.Item(row, 1))
                lblAppID.RemoveAt(indx)
                Exit Sub
            End If

            lblAppID.Add(gridBatch.Item(row, 1))

            '   MsgBox("" & lblAppID.Count)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridBatch_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridBatch.Navigate

    End Sub

    Private Sub btnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAll.Click

        Dim i As Integer = 0
        Me.lblAppID.Clear()
        Do While i < dtForBatch.Rows.Count
            lblAppID.Add(dtForBatch.Rows(i).Item(1))
            gridBatch.Item(i, 0) = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAll.Click

        Dim i As Integer = 0
        Me.lblAppID.Clear()
        Do While i < dtForBatch.Rows.Count
            ' lblAppID.Add(dtApplication.Rows(i).Item(1))
            gridBatch.Item(i, 0) = False
            i = i + 1
        Loop

    End Sub

    Private Sub btnNewBatch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewBatch.Click

        Try

            Dim newCode As New frmNSIFTNewApplication
            Dim batchCODE As String = newCode.getNextAppCode("B")
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            lblAppID.Clear()
            Dim j As Integer = 0
            Do While j < dtForBatch.Rows.Count
                If gridBatch.Item(j, 0) = True Then
                    lblAppID.Add(gridBatch.Item(j, 1))
                Else
                End If
                j = j + 1
            Loop



            If MsgBox("" & lblAppID.Count & "  Record(s) Selected, Do you want to Continue ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then


                conn.Open()
                Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("insert into tblBatch (txtBatchCode,Status,txtUser) values ('" & batchCODE & "','P','" & UName & "') ", conn)
                myCommand.CommandType = CommandType.Text
                myCommand.ExecuteNonQuery()
                myCommand = Nothing
                Do While i < Me.lblAppID.Count
                    myCommand = New SqlClient.SqlCommand("update tblApplication set txtBatchNo = '" & batchCODE & "',Status = 'P' where pkiApplicationCode = '" & lblAppID.Item(i) & "'", conn)
                    myCommand.CommandType = CommandType.Text
                    myCommand.ExecuteNonQuery()

                    i = i + 1
                Loop

                conn.Close()
                populateForBatch()
                Me.loadGrids()

            Else
            End If











        Catch ex As Exception
            MsgBox("" & ex.Message, MsgBoxStyle.Information)
        End Try


    End Sub






    Private Sub gridApplications_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridApplications.CurrentCellChanged

        Try

            Dim row As Integer = gridApplications.CurrentRowIndex
            If gridApplications.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
                partPIN = gridApplications.Item(row, 1)
                Me.showDocuments(gridApplications.Item(row, 0))
            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridApplications_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles gridApplications.MouseClick

        If e.Button = Windows.Forms.MouseButtons.Right Then
            Me.ContextMenuStrip1.Show(gridApplications, e.Location)
        End If

    End Sub



    Private Sub gridPending_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridPending.CurrentCellChanged

        Try
            Dim row As Integer = gridPending.CurrentRowIndex
            gridPending.Item(row, 0) = True
            If gridPending.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            If lblBP.Contains(gridPending.Item(row, 1)) = True Then
                gridPending.Item(row, 0) = False
                Dim indx As Integer = lblBP.IndexOf(gridPending.Item(row, 1))
                lblBP.RemoveAt(indx)
                Exit Sub
            End If

            lblBP.Add(gridPending.Item(row, 1))

            '   MsgBox("" & lblAppID.Count)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub


    Private Sub btnPending_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPending.Click

        Dim j As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()
        lblBP.Clear()

        Do While j < dtPending.Rows.Count
            If gridPending.Item(j, 0) = True Then
                lblBP.Add(gridPending.Item(j, 1))
            Else
            End If
            j = j + 1
        Loop




        Try

            Dim conn As New SqlClient.SqlConnection, mycommand As New SqlClient.SqlCommand, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con

            If MsgBox("" & lblBP.Count & "  Record(s) Selected, Do you want to Continue ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                conn.Open()

                Do While i < Me.lblBP.Count
                    '   MsgBox("" & lblBP.Item(i))
                    mycommand = New SqlClient.SqlCommand("update tblBatch set status = 'F' , dteApprovalSent = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "' where txtBatchCode = '" & lblBP.Item(i) & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()

'" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "'

                    command = New SqlClient.SqlCommand("update tblApplication set Status = 'F' where txtBatchNo = '" & lblBP.Item(i) & "'", conn)
                    command.CommandType = CommandType.Text
                    command.ExecuteNonQuery()


                    i = i + 1

                Loop




                conn.Close()
                loadGrids()


            Else
            End If



        Catch ex As Exception
            MsgBox("" & ex.Message, MsgBoxStyle.Information)
        End Try

    End Sub
    Private Function getBatch(ByVal PIN As String) As String

        Try

            Dim conn As New SqlClient.SqlConnection, mycommand As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            mycommand = New SqlClient.SqlCommand("select txtBatchNo from tblApplication where txtIDno = '" & PIN & "'", conn)
            mycommand.CommandType = CommandType.Text
            daUser.SelectCommand = mycommand
            daUser.Fill(dsUser, "Applications")
            dtUser = dsUser.Tables("Applications")
            conn.Close()
          
            Return dtUser.Rows(0).Item("txtBatchNo").ToString

        Catch ex As Exception
            MsgBox("Application Does not Exist For  :" & PIN & " ", MsgBoxStyle.Information)

        End Try
      

    End Function
    Private Sub btnForApproved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnForApproved.Click


        Dim pencomBatch As String = ""
        'If Me.chkMoreDoc.Checked = True Then
        pencomBatch = InputBox("Please Enter PENCOM BatchNo", "PENCOM BatchNo")
        ' Else
        ' chkMoreDoc.Checked = False
        ' End If




        If IsNothing(gridForApprovalDetail.DataSource) Then
            MsgBox("yes")
            Exit Sub
        Else
        End If


        Dim j As Integer = 0
        lblBF.Clear()

        Do While j < dtApplicationF.Rows.Count
            If gridForApprovalDetail.Item(j, 0) = True Then
                lblBF.Add(gridForApprovalDetail.Item(j, 1))
            Else
            End If
            j = j + 1
        Loop

        Try

            Dim conn As New SqlClient.SqlConnection, mycommand As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con

            If MsgBox("" & lblBF.Count & "  Record(s) Selected, Do you want to Continue ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                conn.Open()

                Do While i < Me.lblBF.Count

                    mycommand = New SqlClient.SqlCommand("update tblBatch set status = 'A' , dteApprovalRecieved = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "' where txtBatchCode = '" & myselBatch & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()



                    mycommand = New SqlClient.SqlCommand("update tblApplication set status = 'A' , dteApprovalRecieved = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "', txtPencomBatch = '" & pencomBatch & "' where pkiApplicationCode = '" & lblBF.Item(i) & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()
                    i = i + 1

                Loop

                conn.Close()
                loadGrids()
                Me.loadApplication(Date.Now.Date, Date.Now.Date, "", Me.myselBatch, "A", "F", gridForApprovalDetail)

                i = 0
                Dim totalAmount As Double = 0
                Do While i < Me.dtApplicationF.Rows.Count
                    totalAmount = totalAmount + CDbl(dtApplicationF.Rows(i).Item("txtBalance"))
                    i = i + 1
                Loop
                LabelForApprove.Text = "Total Amount is :" + Format(totalAmount, "N###,0##.00")

            Else
            End If

        Catch ex As Exception
            MsgBox("" & ex.Message, MsgBoxStyle.Information)
        End Try

    End Sub


    Private Sub btnApproved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnApproved.Click


        If IsNothing(gridApprovedDetail.DataSource) = True Then
            MsgBox("yes")
            Exit Sub
        Else
        End If

        Dim j As Integer = 0
        lblBA.Clear()

        Do While j < dtApplicationA.Rows.Count
            If gridApprovedDetail.Item(j, 0) = True Then
                lblBA.Add(gridApprovedDetail.Item(j, 1))
            Else
            End If
            j = j + 1
        Loop

        Try

            Dim conn As New SqlClient.SqlConnection, mycommand As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con

            If MsgBox("" & lblBA.Count & "  Record(s) Selected, Do you want to Continue ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                conn.Open()
                Do While i < Me.lblBA.Count

                    mycommand = New SqlClient.SqlCommand("update tblBatch set status = 'Z' , dteRecievedFromPFC = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "' where txtBatchCode = '" & myselBatch & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()


                    mycommand = New SqlClient.SqlCommand("update tblApplication set status = 'Z' , dteFunded = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "' where pkiApplicationCode = '" & lblBA.Item(i) & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()
                    i = i + 1

                Loop

                conn.Close()
                loadGrids()
                Me.loadApplication(DateTime.Parse(Date.Now.Date).ToString("yyyy-MM-dd"), DateTime.Parse(Date.Now.Date).ToString("yyyy-MM-dd"), "", Me.myselBatch, "A", "A", gridApprovedDetail)

                i = 0
                Dim totalAmount As Double = 0
                Do While i < Me.dtApplicationA.Rows.Count
                    totalAmount = totalAmount + CDbl(dtApplicationA.Rows(i).Item("txtBalance"))
                    i = i + 1
                Loop
                LabelApprove.Text = "Total Amount is :" + Format(totalAmount, "N###,0##.00")


            Else
            End If


        Catch ex As Exception
            MsgBox("" & ex.Message, MsgBoxStyle.Information)
        End Try

    End Sub

    Private Sub frmNSITFApplications_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseClick

        If e.Button = Windows.Forms.MouseButtons.Right Then

            Me.ContextMenuStrip1.Show(Me, e.Location)
        End If

    End Sub

    Private Sub ToolStripMenuNewApp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuNewApp.Click



    End Sub

    Private Sub ContextMenuStrip1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ContextMenuStrip1.Click

    End Sub

    Private Sub ContextMenuStrip1_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContextMenuStrip1.ItemClicked

        Dim i As Integer

        Try

            If ContextMenuStrip1.Items(0).Selected = True Then
                Dim newApp As New frmNSIFTNewApplication
                Me.Hide()
                newApp.ShowDialog()
                Me.Show()

                'If aryPictures.Count > 0 Then

                '    Do While i < aryPictures.Count

                '        If File.Exists(aryPictures.Item(i).ToString) Then
                '            File.Delete(aryPictures.Item(i).ToString)
                '        Else
                '        End If

                '        i = i + 1
                '    Loop

                'Else

                'End If


                populateForBatch()

            Else
            End If

            If ContextMenuStrip1.Items(1).Selected = True And partPIN <> "" Then
                editApplication(partPIN)
                'MsgBox("2")
                'If aryPictures.Count > 0 Then

                '    Do While i < aryPictures.Count

                '        If File.Exists(aryPictures.Item(i).ToString) Then
                '            File.Delete(aryPictures.Item(i).ToString)
                '        Else
                '        End If

                '        i = i + 1
                '    Loop

                'Else

                'End If

            Else
            End If

            If ContextMenuStrip1.Items(2).Selected = True Then
                Dim newApp As New frmNSITFApplicationReport
                Me.Hide()
                newApp.ShowDialog()
                Me.Show()

                'If aryPictures.Count > 0 Then

                '    Do While i < aryPictures.Count

                '        If File.Exists(aryPictures.Item(i).ToString) Then
                '            File.Delete(aryPictures.Item(i).ToString)
                '        Else
                '        End If

                '        i = i + 1
                '    Loop

                'Else

                'End If

                populateForBatch()

            Else
            End If

        Catch ex As Exception

        End Try

    End Sub



    Private Sub gridApplications_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridApplications.Navigate

    End Sub

    Private Sub EditApplicationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditApplicationToolStripMenuItem.Click

    End Sub

    Private Sub gridForApproval_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridForApproval.CurrentCellChanged

        Try
            Dim row As Integer = gridForApproval.CurrentRowIndex
            ' gridForApproval.Item(row, 0) = True
            If gridForApproval.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
                myselBatch = gridForApproval.Item(row, 0)
                Me.loadApplication(Date.Now.Date, Date.Now.Date, "", gridForApproval.Item(row, 0), "A", "F", gridForApprovalDetail)
            End If
            lblBF.Clear()

            'lblBA.Clear()
            Dim i As Integer = 0, totalAmount As Double = 0
            Do While i < Me.dtApplicationF.Rows.Count
                totalAmount = totalAmount + CDbl(dtApplicationF.Rows(i).Item("txtBalance"))
                i = i + 1
            Loop

            LabelForApprove.Text = "Total Amount is :" + Format(totalAmount, "N###,0##.00")


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try


    End Sub


    Private Sub gridForApproval_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridForApproval.Navigate

    End Sub







    Private Sub gridForApprovalDetail_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridForApprovalDetail.CurrentCellChanged

        Try
            Dim row As Integer = gridForApprovalDetail.CurrentRowIndex
            gridForApprovalDetail.Item(row, 0) = True
            If gridForApprovalDetail.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
                'Me.loadApplication(Date.Now.Date, Date.Now.Date, "", gridApproved.Item(row, 0), "B", gridApplicationApproved)
            End If

            If lblBF.Contains(gridForApprovalDetail.Item(row, 1)) = True Then
                gridForApprovalDetail.Item(row, 0) = False
                Dim indx As Integer = lblBF.IndexOf(gridForApprovalDetail.Item(row, 1))
                lblBF.RemoveAt(indx)
                Exit Sub
            End If

            lblBF.Add(gridForApprovalDetail.Item(row, 1))

            '   MsgBox("" & lblAppID.Count)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridApprovedDetail_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridApprovedDetail.CurrentCellChanged

        Try
            Dim row As Integer = gridApprovedDetail.CurrentRowIndex
            gridApprovedDetail.Item(row, 0) = True
            If gridApprovedDetail.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else

                'Me.loadApplication(Date.Now.Date, Date.Now.Date, "", gridApproved.Item(row, 0), "B", gridApprovedDetail)

            End If

            If MsgBox("Do you want update NSITF Balance ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Dim NSITFBalance As Double

                NSITFBalance = InputBox("Please Enter NSITF Balance", "NSITF Balance")
                ' MsgBox("" & NSITFBalance) Enter Additional Document

                ' If CDbl(NSITFBalance) = True Then
                insertAmount(gridApprovedDetail.Item(row, 1).ToString, NSITFBalance)
                loadGrids()
                'Else
                '  MsgBox("Please insert valid date", MsgBoxStyle.Information)
                ' End If

            Else

            End If



            If lblBA.Contains(gridApprovedDetail.Item(row, 1)) = True Then
                gridApprovedDetail.Item(row, 0) = False
                Dim indx As Integer = lblBA.IndexOf(gridApprovedDetail.Item(row, 1))
                lblBA.RemoveAt(indx)
                Exit Sub
            End If

            lblBA.Add(gridApprovedDetail.Item(row, 1))

            '   MsgBox("" & lblAppID.Count)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
    Private Sub insertAmount(ByVal ID As String, ByVal NSITFBalance As Double)

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            command.CommandText = "update tblApplication set txtBalance = '" & NSITFBalance & "' where pkiApplicationCode = '" & ID & "' "
            command.CommandType = CommandType.Text
            command.Connection = conn
            command.ExecuteNonQuery()

            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
    Private Sub gridApprovedDetail_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridApprovedDetail.Navigate

    End Sub

    Private Sub gridFunded_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridFunded.CurrentCellChanged


        Try
            Dim row As Integer = gridFunded.CurrentRowIndex
            'gridApproved.Item(row, 0) = True
            If gridFunded.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
                myselBatch = gridFunded.Item(row, 0)
                Me.loadApplication(Date.Now.Date, Date.Now.Date, "", gridFunded.Item(row, 0), "A", "Z", gridFundedDetail)
            End If
            lblBZ.Clear()
            Dim i As Integer = 0, totalAmount As Double = 0
            Do While i < Me.dtApplicationZ.Rows.Count
                totalAmount = totalAmount + CDbl(dtApplicationZ.Rows(i).Item("txtBalance"))
                i = i + 1
            Loop

            lblTotal.Text = "Total Amount is :" + Format(totalAmount, "N###,0##.00")
            ' Format(getCVSTotal(strFilePath, fileName), "###,0##.00")
            'If lblBF.Contains(gridForApproval.Item(row, 0)) = True Then
            '    gridForApproval.Item(row, 0) = False
            '    Dim indx As Integer = lblBF.IndexOf(gridForApproval.Item(row, 0))
            '    lblBF.RemoveAt(indx)
            '    Exit Sub
            'End If

            'lblBF.Add(gridForApproval.Item(row, 0))

            '   MsgBox("" & lblAppID.Count)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try


    End Sub




    Private Sub gridFunded_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridFunded.Navigate

    End Sub

    Private Sub gridApproved_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridApproved.CurrentCellChanged

        Try
            Dim row As Integer = gridApproved.CurrentRowIndex
            'gridApproved.Item(row, 0) = True
            If gridApproved.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
                myselBatch = gridApproved.Item(row, 0)
                Me.loadApplication(Date.Now.Date, Date.Now.Date, "", gridApproved.Item(row, 0), "A", "A", gridApprovedDetail)
            End If
            lblBA.Clear()
            Dim i As Integer = 0, totalAmount As Double = 0
            Do While i < Me.dtApplicationA.Rows.Count
                totalAmount = totalAmount + CDbl(dtApplicationA.Rows(i).Item("txtBalance"))
                i = i + 1
            Loop

            LabelApprove.Text = "Total Amount is :" + Format(totalAmount, "N###,0##.00")


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridApproved_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridApproved.Navigate

    End Sub

    Private Sub GroupBox11_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox11.Enter

    End Sub

    Private Sub btnTagAllBP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAllBP.Click

        Dim i As Integer = 0
        Do While i < dtPending.Rows.Count
            gridPending.Item(i, 0) = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnUnTagAllBP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAllBP.Click

        Dim i As Integer = 0
        Do While i < dtPending.Rows.Count
            gridPending.Item(i, 0) = False
            i = i + 1
        Loop

    End Sub

    Private Sub btnTagAllBF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAllBF.Click

        Dim i As Integer = 0
        Do While i < dtApplicationF.Rows.Count
            gridForApprovalDetail.Item(i, 0) = True
            i = i + 1
        Loop


    End Sub

    Private Sub btnUnTagAllBF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAllBF.Click

        Dim i As Integer = 0
        Do While i < dtApplicationF.Rows.Count
            gridForApprovalDetail.Item(i, 0) = False
            i = i + 1
        Loop

    End Sub

    Private Sub btnTagAllBA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAllBA.Click
        Dim i As Integer = 0
        Do While i < dtApplicationA.Rows.Count
            gridApprovedDetail.Item(i, 0) = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnUnTagAllBA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAllBA.Click
        Dim i As Integer = 0
        Do While i < dtApplicationA.Rows.Count
            gridApprovedDetail.Item(i, 0) = False
            i = i + 1
        Loop

    End Sub

    Private Sub ViewReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewReportToolStripMenuItem.Click

    End Sub

    Private Sub ContextMenuStrip1_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ContextMenuStrip1.Opening

    End Sub

    Private Sub getUpload()

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select (cast (0 as bit)) as BoolColumn,* from tmp_tblApprovalList", conn)
            myCommand.CommandType = CommandType.Text

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Applications")
            dtUser = dsUser.Tables("Applications")
            dtUpload = dtUser
            'If mygrid.Name = "gridForApprovalDetail" Then
            '    dtApplicationF = dtUser
            'ElseIf mygrid.Name = "gridApprovedDetail" Then
            '    dtApplicationA = dtUser
            'ElseIf mygrid.Name = "gridFundedDetail" Then
            '    dtApplicationZ = dtUser
            'End If

            ' dtApplication = dtUser
            gridApprovalUpload.SetDataBinding(dsUser, "Applications")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Applications"

            Dim aCol0 As New DataGridBoolColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn
            Dim aCol8 As New DataGridBoolColumn

            'verif_date
            With aCol0
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol1
                .MappingName = "txtSurname"
                .HeaderText = "Surname"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
            End With
            With aCol2
                .MappingName = "txtOthernames"
                .HeaderText = "Other Names"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol3
                .MappingName = "txtPIN"
                .HeaderText = "PIN"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol4
                .MappingName = "txtNSITF"
                .HeaderText = "NSITF No"
                .Width = 100
               
            End With

            With aCol5
                .MappingName = "txtEmployerName"
                .HeaderText = "ClientName"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol6
                .MappingName = "txtAmount"
                .HeaderText = "NSITF Balance"
                .Alignment = HorizontalAlignment.Left
                .Width = 250
            End With

            

            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol2)
                '  .Add(aCol1)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridApprovalUpload.TableStyles.Count <= 0 Then
                '  aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridApprovalUpload.TableStyles.Add(aGridTableStyle)

            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub lnkLoadFile_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkLoadFile.LinkClicked

        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower_midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()
        command.CommandText = "delete from tmp_tblApprovalList"

        command.CommandType = CommandType.Text
        command.Connection = conn
        command.ExecuteNonQuery()
        conn.Close()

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


        txtfileName.Text = lstfileName.Item(0)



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
        '  getCVSTotal(strFilePath, fileName)
        getPINs(strFilePath, fileName)


    End Sub

    Private Sub getPINs(ByVal path As String, ByVal myfile As String) 'As ArrayList
        Try


            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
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
                num_cols = UBound(strline)


                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 0 To num_rows

                    strline = strlines(x).Split(",")

                    Dim txtSURNAME, txtOTHER_NAMES, txtRSA_PIN, txtNSITF_REG_NO, txtEMPLOYER_NAME, txtPencomBatch As String, txtAmount As Decimal

                    txtSURNAME = LTrim(RTrim(strline(0).ToString))
                    txtOTHER_NAMES = LTrim(RTrim(strline(1)).ToString) + " " + txtSURNAME
                    txtRSA_PIN = LTrim(RTrim(strline(2)).ToString)
                    txtNSITF_REG_NO = LTrim(RTrim(strline(3)).ToString)
                    txtEMPLOYER_NAME = LTrim(RTrim(strline(4)).ToString)
                    txtAmount = strline(5)
                    txtPencomBatch = strline(6)
                    lblBatchNo.Text = txtPencomBatch

                    command.CommandText = "insert into tmp_tblApprovalList (txtSurname,txtOthernames,txtPIN,txtNSITF,txtEmployerName,txtAmount,txtPencomBatch) VALUES ('" & LTrim(RTrim(txtSURNAME)) & "','" & LTrim(RTrim(txtOTHER_NAMES)) & "','" & LTrim(RTrim(txtRSA_PIN)) & "','" & LTrim(RTrim(txtNSITF_REG_NO)) & "','" & LTrim(RTrim(txtEMPLOYER_NAME)) & "','" & txtAmount & "','" & txtPencomBatch & "')"

                    command.CommandType = CommandType.Text
                    command.Connection = conn
                    command.ExecuteNonQuery()
                   
                Next
               

                MsgBox((num_rows + 1).ToString & " Approvals Uploaded Successfully", MsgBoxStyle.Information)



              

            End If
            getUpload()
        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Sub

    Private Sub GroupBox20_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox20.Enter

    End Sub

    Private Sub gridApprovalUpload_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridApprovalUpload.CurrentCellChanged


        Try
            Dim row As Integer = gridApprovalUpload.CurrentRowIndex
            gridApprovalUpload.Item(row, 0) = True
            If gridApprovalUpload.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else

            End If

            If lblUpload.Contains(gridApprovalUpload.Item(row, 2)) = True Then
                gridApprovalUpload.Item(row, 0) = False
                Dim indx As Integer = lblUpload.IndexOf(gridApprovalUpload.Item(row, 2))
                lblUpload.RemoveAt(indx)
                Exit Sub
            End If

            lblUpload.Add(gridApprovalUpload.Item(row, 2))

            '   MsgBox("" & lblAppID.Count)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridApprovalUpload_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridApprovalUpload.Navigate

    End Sub

  
    Private Sub btnUpCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpCancel.Click

        Dim i As Integer = 0
        Do While i < dtUpload.Rows.Count
            gridApprovalUpload.Item(i, 0) = False
            i = i + 1
        Loop

    End Sub

    Private Sub btnUpCheck_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpCheck.Click

        Dim i As Integer = 0
        Do While i < dtUpload.Rows.Count
            gridApprovalUpload.Item(i, 0) = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnPApproved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPApproved.Click

        Dim j As Integer = 0
        lblUpload.Clear()

        Do While j < dtUpload.Rows.Count
            If gridApprovalUpload.Item(j, 0) = True Then
                lblUpload.Add(gridApprovalUpload.Item(j, 2))
            Else
            End If
            j = j + 1
        Loop

        If rdApproved.Checked = True Then
            approvaltype = "A"
        ElseIf rdFunded.Checked = True Then
            approvaltype = "Z"
        End If


        Try

            Dim conn As New SqlClient.SqlConnection, mycommand As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection, i As Integer = 0
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con

            If MsgBox("" & lblUpload.Count & "  Record(s) Selected, Do you want to Continue ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                conn.Open()
                'getBatch
                Do While i < Me.lblUpload.Count
                    myselBatch = getBatch(lblUpload.Item(i).ToString)
                    If myselBatch = "" Then
                        Exit Sub
                    Else
                    End If

                    mycommand = New SqlClient.SqlCommand("update tblBatch set status = '" & approvaltype & "' , dteApprovalRecieved = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "' where txtBatchCode = '" & myselBatch & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()
                    ' i = i + 1

                    mycommand = New SqlClient.SqlCommand("update tblApplication set status = '" & approvaltype & "' , dteApprovalRecieved = '" & DateTime.Parse(Date.Now).ToString("yyyy-MM-dd") & "',txtPencomBatch = '" & Me.lblBatchNo.Text & "' where txtidno = '" & lblUpload.Item(i) & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()

                    mycommand = New SqlClient.SqlCommand("delete from tmp_tblApprovalList where txtPIN = '" & lblUpload.Item(i) & "'", conn)
                    mycommand.CommandType = CommandType.Text
                    mycommand.ExecuteNonQuery()

                    i = i + 1
                    Me.loadApplication(DateTime.Parse(Date.Now.Date).ToString("yyyy-MM-dd"), DateTime.Parse(Date.Now.Date).ToString("yyyy-MM-dd"), "", myselBatch, "A", "F", gridForApprovalDetail)
                    getUpload()
                Loop

                conn.Close()
                loadGrids()
                ' Me.loadApplication(Date.Now.Date, Date.Now.Date, "", Me.myselBatch, "A", "F", gridForApprovalDetail)


               



            Else
            End If


        Catch ex As Exception
            MsgBox("" & ex.Message, MsgBoxStyle.Information)
        End Try


    End Sub

    Private Sub rdApproved_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdApproved.CheckedChanged

    End Sub

    Private Sub rdApproved_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdApproved.Click
        Me.approvaltype = "A"
    End Sub

   

    Private Sub rdFunded_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdFunded.Click
        Me.approvaltype = "Z"
    End Sub

    Private Sub gridForApprovalDetail_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridForApprovalDetail.Navigate

    End Sub
End Class