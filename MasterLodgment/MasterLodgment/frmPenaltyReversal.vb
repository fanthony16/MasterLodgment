Public Class frmPenaltyReversal
    Dim arySelect As New ArrayList
    Private Sub txtLodgmentID_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtLodgmentID.LostFocus

        Dim dtUser As New DataTable
        Dim g As New General
        Dim i As New frmInternalControl

        If i.doubleChecker(txtLodgmentID.Text) = False Then
            txtLodgmentID.Text = ""
            Exit Sub
        Else
        End If

        g.initialDBConnection()

        dtUser = g.getContribution(CInt(Me.txtLodgmentID.Text))

        If dtUser.Rows.Count > 0 Then

            txtDescription.Text = dtUser.Rows(0).Item("Description")
            txtPenalty.Text = dtUser.Rows(0).Item("PanaltyPaid")
            txtNetPenalty.Text = dtUser.Rows(0).Item("NetPenalty")

        Else
        End If

    End Sub

    Private Sub txtReversalAmount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReversalAmount.LostFocus

        Dim i As New frmInternalControl
        If i.doubleChecker(txtReversalAmount.Text) = False Then
            txtReversalAmount.Text = ""
            'MsgBox("Incorrect Input Date", , MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

    End Sub

    
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim i As New General

        If Me.txtLodgmentID.Text = "" Then
            MsgBox("Please Insert Lodgment ID")
            Exit Sub
        End If

        If Me.txtPenalty.Text = "" Or Me.txtPenalty.Text = 0 Then
            MsgBox("No Panelty Interest on the Lodgment", MsgBoxStyle.Information)
            Exit Sub
        Else

        End If

        i.initialDBConnection()
        Try
            i.insertPenaltyReversal(Me.txtLodgmentID.Text, Me.txtReversalAmount.Text, Me.txtComments.Text, UName)
            newentry()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Private Sub newentry()

        txtLodgmentID.Text = ""
        txtReversalAmount.Text = ""
        txtComments.Text = ""
        txtDescription.Text = ""
        txtComments.Text = ""
        Me.grpNewEntry.Enabled = False

    End Sub
    Private Sub loadGridView(ByVal dt As DataTable, ByVal grid As System.Windows.Forms.DataGridView)

        Dim counter As Integer = 0

        'If Me.rdClient.Checked = True And Me.txtClientName.Text = "" Then
        '    MsgBox("Please Select Employer Name", MsgBoxStyle.Information)
        '    Exit Sub
        'Else
        'End If



        ' dt = search_lodgment()
        grid.Columns.Clear()
        grid.Rows.Clear()
        grid.ColumnCount = 8
        grid.AllowUserToAddRows = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        grid.Columns(0).HeaderText = "Reversal ID"

        grid.Columns(1).HeaderText = "Lodgment ID"

        grid.Columns(2).HeaderText = "Description"
        grid.Columns(2).Width = 200

        grid.Columns(3).HeaderText = "Employer Name"
        grid.Columns(3).Width = 150
        grid.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

       

        grid.Columns(4).HeaderText = "Value Date"
        grid.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"
        grid.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(4).Width = 100

       
        grid.Columns(5).HeaderText = "Penalty Paid"
        grid.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(5).DefaultCellStyle.Format = "###,0##.00"
        grid.Columns(5).Width = 150


        grid.Columns(6).HeaderText = "Reversal Amount"
        grid.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        grid.Columns(6).Width = 150


        grid.Columns(7).HeaderText = "Comments"
        grid.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(7).Width = 100

      
        Do While counter < dt.Rows.Count

            '     dt.Rows(counter).Item("Description")
            Dim row As Object() = New Object() {dt.Rows(counter).Item("pkiReversalID"), dt.Rows(counter).Item("fkiId_journalDetail"), dt.Rows(counter).Item("Narration"), dt.Rows(counter).Item("ClientName"), dt.Rows(counter).Item("Valuedate"), dt.Rows(counter).Item("PenaltyPaid"), dt.Rows(counter).Item("numReversal"), dt.Rows(counter).Item("txtComment")}

            grid.Rows.Add(row)

            counter = counter + 1

        Loop

        'Dim lnk As New DataGridViewButtonColumn
        'lnk.UseColumnTextForButtonValue = True
        'lnk.Name = "vwSchedule"
        'lnk.Text = "Filter Penalty"
        'lnk.HeaderText = "Filter Penalty"

        Dim lnk2 As New DataGridViewCheckBoxColumn
        lnk2.FalseValue = 0
        lnk2.HeaderText = "Select"
        lnk2.Selected = False
        lnk2.Visible = True

        grid.Columns.Add(lnk2)
        grid.ClearSelection()

    End Sub
    
    Public Sub updateActivity(ByVal status As String, ByVal RList As ArrayList, ByVal who As String)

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
        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        Do While i < RList.Count

            '  reversePenalty(CInt(RList.Item(i)))

            If who = "" Then
                myComm.CommandText = "update tblPenaltyReversal set txtStatus = '" & status & "' where pkiReversalID = '" & RList.Item(i) & "'"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
            End If


            i = i + 1
        Loop


    End Sub

    Private Sub frmPenaltyReversal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Dim dtPending As DataTable
        loadData()
        Me.grpNewEntry.Enabled = False
        If accessLevel = 0 Then
            Me.btnApproved.Visible = False
        End If

    End Sub

    Private Sub loadData()
        Dim i As New General
        Try

            i.initialDBConnection()
            loadGridView(i.getPenaltyReversals("P"), gridPending)

            i.initialDBConnection()
            loadGridView(i.getPenaltyReversals("F"), gridForApproval)

            i.initialDBConnection()
            loadGridView(i.getPenaltyReversals("A"), Me.gridApproved)

            i.initialDBConnection()
            loadGridView(i.getPenaltyReversals("Z"), Me.gridAll)

        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        arySelect.Clear()
        Dim i As Integer = 0
        Dim rCount As Integer = Me.gridPending.RowCount

        Do While i < rCount
            gridPending.Item(8, i).Value = True
            arySelect.Add(gridPending.Item(1, i).Value)
            i = i + 1
        Loop
        arySelect.TrimToSize()
    End Sub

    
    Private Sub btnDeSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeSelect.Click

        Dim i As Integer = 0
        Dim rCount As Integer = Me.gridPending.RowCount

        Do While i < rCount
            gridPending.Item(8, i).Value = False
            i = i + 1
        Loop

    End Sub

    Private Sub gridPending_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridPending.CellClick

        'If e.ColumnIndex = 6 And gridPending.Item(7, e.RowIndex).Value = False Then

        '    If Me.arySelect.Contains(gridPending.Item(1, e.RowIndex).Value) = True Then
        '        arySelect.RemoveAt(arySelect.IndexOf(gridPending.Item(1, e.RowIndex).Value))
        '    Else
        '    End If

        'ElseIf e.ColumnIndex = 6 And gridPending.Item(7, e.RowIndex).Value = True Then

        '    If Me.arySelect.Contains(gridPending.Item(1, e.RowIndex).Value) = False Then
        '        arySelect.Add(gridPending.Item(1, e.RowIndex).Value)
        '    Else

        '    End If

        'End If

        'arySelect.TrimToSize()


    End Sub

    Private Sub gridPending_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridPending.CellContentClick

    End Sub

   
   
    Private Sub btnGetApproval_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetApproval.Click

        arySelect.Clear()
        Dim i As Integer = 0

        Do While i < Me.gridPending.RowCount
            If gridPending.Item(8, i).Value = True Then
                arySelect.Add(gridPending.Item(0, i).Value)

            End If
            i = i + 1
        Loop
        MsgBox("" & arySelect.Count)
        Me.updateActivity("F", arySelect, "")
        loadData()

    End Sub

    Private Sub btnApproved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnApproved.Click

        arySelect.Clear()
        Dim i As Integer = 0
        Do While i < Me.gridForApproval.RowCount
            If gridForApproval.Item(8, i).Value = True Then
                arySelect.Add(gridForApproval.Item(0, i).Value)

            End If
            i = i + 1
        Loop
        ' MsgBox("" & arySelect.Count)

        If MsgBox("Do You Want to Approve the Selected" & " " & arySelect.Count & " " & "Refund Entries...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            i = 0
            Do While i < arySelect.Count

                reversePenalty(arySelect.Item(i))
                i = i + 1

            Loop
            loadData()

        Else
        End If

       
        'Me.updateActivity("A", arySelect, "")
       

    End Sub

   

    Private Sub reversePenalty(ByVal id As Integer)


        Using connection As New SqlClient.SqlConnection(cont_string)
            connection.Open()

            ' Start a local transaction.
            Dim sqlTran As SqlClient.SqlTransaction = connection.BeginTransaction()

            ' Enlist a command in the current transaction.
            Dim command As SqlClient.SqlCommand = connection.CreateCommand()
            command.Transaction = sqlTran

            Try
                ' Execute two separate commands.
                command.CommandText = _
                  "update a set a.balance = a.balance + b.numReversal, a.oustanding = a.oustanding + b.numReversal, a.PanaltyPaid = a.PanaltyPaid - b.numReversal,a.NetPenalty = a.NetPenalty -  b.numReversal,PenaltyOutstanding = PenaltyOutstanding -b.numReversal  from contributioncontrol a, tblPenaltyReversal b where id_journaldetail = fkiId_journalDetail and pkiReversalID  = '" & id & "'"

                command.ExecuteNonQuery()
                command.CommandText = _
                  "update tblPenaltyReversal set txtStatus ='A' , dteApproved = '" & DateTime.Parse(Now).ToString("yyyy-MM-dd") & "' where pkiReversalID = '" & id & "' "
                command.ExecuteNonQuery()


                ' Commit the transaction
                sqlTran.Commit()
                connection.Close()
                Console.WriteLine("Both records were written to database.")

            Catch ex As Exception
                ' Handle the exception if the transaction fails to commit.
                ' Console.WriteLine(ex.Message)
                MsgBox("" & ex.Message)

                Try
                    ' Attempt to roll back the transaction.
                    sqlTran.Rollback()

                Catch exRollback As Exception
                    ' Throws an InvalidOperationException if the connection 
                    ' is closed or the transaction has already been rolled 
                    ' back on the server.
                    MsgBox("" & exRollback.Message)

                    Console.WriteLine(exRollback.Message)
                End Try
            End Try
        End Using


    End Sub

    Private Sub btnFSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFSelect.Click

        arySelect.Clear()
        Dim i As Integer = 0
        Dim rCount As Integer = Me.gridForApproval.RowCount

        Do While i < rCount
            gridForApproval.Item(8, i).Value = True
            arySelect.Add(gridForApproval.Item(1, i).Value)
            i = i + 1
        Loop
        arySelect.TrimToSize()

    End Sub

    Private Sub btnFDeSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFDeSelect.Click

        Dim i As Integer = 0
        Dim rCount As Integer = Me.gridForApproval.RowCount

        Do While i < rCount
            gridForApproval.Item(8, i).Value = False
            i = i + 1
        Loop


    End Sub

    
    Private Sub btnRetrieve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRetrieve.Click

        arySelect.Clear()
        Dim i As Integer = 0


        Do While i < Me.gridForApproval.RowCount
            If gridForApproval.Item(8, i).Value = True Then
                arySelect.Add(gridForApproval.Item(0, i).Value)

            End If
            i = i + 1
        Loop
        MsgBox("" & arySelect.Count)
        Me.updateActivity("P", arySelect, "")
        loadData()

    End Sub

   
    Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
        grpNewEntry.Enabled = True
    End Sub

Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

End Sub

Private Sub txtLodgmentID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLodgmentID.TextChanged

End Sub

Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click

End Sub
End Class