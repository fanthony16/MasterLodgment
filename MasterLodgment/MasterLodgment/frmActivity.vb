Public Class frmActivity
    Dim lblID As New ArrayList
    Dim dtP As New DataTable, dtF As New DataTable, dtA As New DataTable, dtAl As New DataTable
    Public Sub populatePending()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            cmdUser = conn.CreateCommand

            If riskClasslevel = 1 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'P'  and ActStatus = '1' and CreatedDept = '" & UDept & "' order by CommentID"
            ElseIf riskClasslevel = 2 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'P'  and ActStatus = '1' order by CommentID"

            ElseIf riskClasslevel = 0 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'P'  and ActStatus = '1' and CreatedDept = '" & UDept & "'  order by CommentID"
            End If




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskActivity")
            dtUser = dsUser.Tables("tblRiskActivity")
            dtP = dtUser
            gridPending.SetDataBinding(dsUser, "tblRiskActivity")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblRiskActivity"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn

            With boolCol

                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With aCol0
                .MappingName = "CommentID"
                .HeaderText = "Risk Comment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Comments"
                .HeaderText = "Risk Comments"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "RiskDate"
                .HeaderText = "Risk Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridPending.TableStyles.Count <= 0 Then
                gridPending.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Public Sub populate4Approval()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            cmdUser = conn.CreateCommand

            If riskClasslevel = 1 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'F'  and ActStatus = '1' and CreatedDept = '" & UDept & "' order by CommentID"

            ElseIf riskClasslevel = 2 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'F'  and ActStatus = '1' order by CommentID"

            ElseIf riskClasslevel = 0 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'F'  and ActStatus = '1' and CreatedDept = '" & UDept & "'  order by CommentID"
            End If




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskActivity")
            dtUser = dsUser.Tables("tblRiskActivity")
            dtF = dtUser
            grid4Approval.SetDataBinding(dsUser, "tblRiskActivity")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblRiskActivity"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn

            With boolCol

                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With aCol0
                .MappingName = "CommentID"
                .HeaderText = "Risk Comment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Comments"
                .HeaderText = "Risk Comments"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "RiskDate"
                .HeaderText = "Risk Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If grid4Approval.TableStyles.Count <= 0 Then
                grid4Approval.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)

        End Try
    End Sub
    Public Sub populateApproved()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            cmdUser = conn.CreateCommand

            If riskClasslevel = 1 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'A'  and ActStatus = '1' and CreatedDept = '" & UDept & "' order by CommentID"

            ElseIf riskClasslevel = 2 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'A'  and ActStatus = '1' order by CommentID"

            ElseIf riskClasslevel = 0 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where status = 'A'  and ActStatus = '1' and CreatedDept = '" & UDept & "'  order by CommentID"
            End If




            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskActivity")
            dtUser = dsUser.Tables("tblRiskActivity")
            dtA = dtUser
            gridApproved.SetDataBinding(dsUser, "tblRiskActivity")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblRiskActivity"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn

            With boolCol

                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With aCol0
                .MappingName = "CommentID"
                .HeaderText = "Risk Comment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Comments"
                .HeaderText = "Risk Comments"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "RiskDate"
                .HeaderText = "Risk Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridApproved.TableStyles.Count <= 0 Then
                gridApproved.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Public Sub populateAll()
        Try


            'UAccessLevel = dtUser.Rows(0).Item(5)
            'UDept = dtUser.Rows(0).Item(8)




            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            cmdUser = conn.CreateCommand

            'If UAccessLevel = 3 Then
            '    sql = "select distinct (cast (0 as bit)) as BoolColumn,ActivityID,Risk_Activity_desc,RiskDate from tblRiskActivity where ActStatus = '1' order by ActivityID "
            'ElseIf UAccessLevel < 3 Then
            '    sql = "select distinct (cast (0 as bit)) as BoolColumn, ActivityID,Risk_Activity_desc,RiskDate from tblRiskActivity where ActStatus = '1' and DeptID = '" & UDept & "' order by ActivityID "
            'End If


            'If UAccessLevel = 3 Then
            '    sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where ActStatus = '1' order by CommentID"
            'ElseIf UAccessLevel < 3 Then
            '    sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where ActStatus = '1' and CreatedDept = '" & UDept & "'  order by CommentID"
            'End If



            If riskClasslevel = 1 Then
                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where ActStatus = '1' and CreatedDept = '" & UDept & "' order by CommentID"

            ElseIf riskClasslevel = 2 Then

                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where ActStatus = '1'  order by CommentID"

            ElseIf riskClasslevel = 0 Then

                sql = "select  (cast (0 as bit)) as BoolColumn,CommentID,Comments,RiskDate from tblRiskComment where ActStatus = '1' and CreatedDept = '" & UDept & "'  order by CommentID"
            End If

           






            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskActivity")
            dtUser = dsUser.Tables("tblRiskActivity")
            dtAl = dtUser
            gridAll.SetDataBinding(dsUser, "tblRiskActivity")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblRiskActivity"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim boolCol As New DataGridBoolColumn

            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With
            With aCol0
                .MappingName = "CommentID"
                .HeaderText = "Risk Comment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Comments"
                .HeaderText = "Risk Comments"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With
            With aCol2
                .MappingName = "RiskDate"
                .HeaderText = "Risk Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridAll.TableStyles.Count <= 0 Then
                gridAll.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub frmActivity_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If riskClasslevel = 0 Then
            btnApprove.Visible = False
            btnRetrieve.Visible = False
        ElseIf riskClasslevel = 1 Then
            btnApprove.Visible = True
            btnRetrieve.Visible = True
        End If



        populatePending()
        populate4Approval()
        populateApproved()
        populateAll()
    End Sub
    

    Private Sub gridPending_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridPending.CurrentCellChanged
        Try
            Dim row As Integer = gridPending.CurrentRowIndex
            gridPending.Item(row, 0) = True
            If gridPending.Item(row, 1) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            If lblID.Contains(gridPending.Item(row, 1)) = True Then
                gridPending.Item(row, 0) = False
                Dim indx As Integer = lblID.IndexOf(gridPending.Item(row, 1))
                lblID.RemoveAt(indx)
                Exit Sub
            End If
            lblID.Add(gridPending.Item(row, 1))



            ' MsgBox("" & lblID.Count)



        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
   

   

    

    
    Public Sub updateActivity(ByVal status As String, ByVal RList As ArrayList)
        Try
            Dim i As Integer
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            '  Dim dcreate As Date
            myCon.ConnectionString = cont_string_risk
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            Do While i < RList.Count
                ' myComm.CommandText = "update tblRiskActivity set Status = '" & status & "' where ActivityID = '" & RList.Item(i) & "'"

                myComm.CommandText = "update tblRiskComment set Status = '" & status & "' where CommentID = '" & RList.Item(i) & "'"

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                i = i + 1
            Loop
            myCon.Close()

            '     MsgBox("Record Added Successfully...", , "Risk Management System")

            populatePending()
            populate4Approval()
            populateApproved()
            populateAll()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

   

    Private Sub gridPending_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridPending.Navigate

    End Sub

    

    Private Sub grid4Approval_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grid4Approval.CurrentCellChanged

        Try
            Dim row As Integer = grid4Approval.CurrentRowIndex
            grid4Approval.Item(row, 0) = True
            If grid4Approval.Item(row, 1) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            If lblID.Contains(grid4Approval.Item(row, 1)) = True Then
                grid4Approval.Item(row, 0) = False
                Dim indx As Integer = lblID.IndexOf(grid4Approval.Item(row, 1))
                lblID.RemoveAt(indx)
                Exit Sub
            End If
            lblID.Add(grid4Approval.Item(row, 1))
            ' MsgBox("" & lblID.Count)



        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub grid4Approval_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles grid4Approval.Navigate

    End Sub

  

    

    Private Sub gridApproved_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridApproved.Navigate

    End Sub

   
   

   
    Private Sub btnNewRisk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewRisk.Click
        'Dim Ver As New frmActivityEntry

        Dim Ver As New frmRiskComment
        Me.Hide()
        Ver.lblActID.Text = ""
        Ver.ShowDialog()
        Me.Show()

        populatePending()
        populate4Approval()
        populateApproved()
        populateAll()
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

    
    Private Sub btnGetApproval_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetApproval.Click

        'lblID.TrimToSize()
        'updateActivity("F", lblID)


        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()
        'lblID.TrimToSize()

        Do While i < dtP.Rows.Count
            If gridPending.Item(i, 0) = True Then
                actiD.Add(gridPending.Item(i, 1))
            Else
            End If
            i = i + 1
        Loop




        actiD.TrimToSize()
        updateActivity("F", actiD)

    End Sub

   
    Private Sub txtPEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPEdit.Click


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
            MsgBox("No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If
        'Dim Ver As New frmActivityEntry
        Dim Ver As New frmRiskComment

        Me.Hide()
        Ver.lblActID.Text = actid.Item(0).ToString
        Ver.btnSave.Enabled = True
        Ver.ShowDialog()
        Me.Show()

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
            MsgBox("No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If
        'Dim Ver As New frmActivityEntry
        Dim Ver As New frmRiskComment

        Me.Hide()
        Ver.lblActID.Text = actid.Item(0).ToString
        Ver.btnSave.Enabled = False
        Ver.ShowDialog()

        Me.Show()

    End Sub

   
    Private Sub btnRetrieve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRetrieve.Click

        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Do While i < dtF.Rows.Count
            If grid4Approval.Item(i, 0) = True Then
                actiD.Add(grid4Approval.Item(i, 1))
            End If
            i = i + 1
        Loop




        actiD.TrimToSize()
        updateActivity("P", actiD)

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

   
    Private Sub btnApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnApprove.Click


        Dim i As Integer = 0
        Dim actiD As New ArrayList
        actiD.Clear()

        Do While i < dtF.Rows.Count
            If grid4Approval.Item(i, 0) = True Then
                actiD.Add(grid4Approval.Item(i, 1))
            End If
            i = i + 1
        Loop
        actiD.TrimToSize()
        updateActivity("A", actiD)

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
        If actid.Count > 1 Or actid.Count = 0 Then
            MsgBox("No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If
        'Dim Ver As New frmActivityEntry
        Dim Ver As New frmRiskComment

        Me.Hide()
        Ver.lblActID.Text = actid.Item(0).ToString
        Ver.btnSave.Enabled = False
        Ver.ShowDialog()

        Me.Show()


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
        If actid.Count > 1 Or actid.Count = 0 Then
            MsgBox("No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If
        'Dim Ver As New frmActivityEntry
        Dim Ver As New frmRiskComment

        Me.Hide()
        Ver.lblActID.Text = actid.Item(0).ToString
        Ver.btnSave.Enabled = False
        Ver.ShowDialog()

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
        If actid.Count > 1 Or actid.Count = 0 Then
            MsgBox("No Selection or Multiple Selection is not Allowed...")
            Exit Sub
        End If
        'Dim Ver As New frmActivityEntry
        Dim Ver As New frmRiskComment



        Me.Hide()
        Ver.lblActID.Text = actid.Item(0).ToString
        Ver.btnSave.Enabled = False
        Ver.ShowDialog()

        Me.Show()


    End Sub
End Class