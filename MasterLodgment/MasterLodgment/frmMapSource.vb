Public Class frmMapSource
Dim myDt As DataTable
    Dim fund As String, FundCollection As New Hashtable, SaveData As DataTable
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog='" & fund & "';User ID=ibs;Pwd=vaug"
    Protected cont_string_v4 As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug"
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"

Private Sub frmMapSource_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            FundCollection.Add("Retirement Saving Account Fund - RSA", "Moneybook_Fund")
            FundCollection.Add("Retiree Fund - RF", "Moneybook_RSAR")
            FundCollection.Add("Transitional Contribution Fund - TCF", "Moneybook_PTF")
            For Each element As DictionaryEntry In FundCollection
                    cbFund.Items.Add(element.Key.ToString)
            Next

End Sub

Private Sub cbFund_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbFund.SelectedIndexChanged
Dim sourceID As String
fund = FundCollection(cbFund.Text)
cont_string = "data Source=p-enpower;Initial Catalog='" & fund & "';User ID=ibs;Pwd=vaug"
sourceID = cbFund.Text.Split("-")(1)





'MsgBox("" & fund)

End Sub

Private Sub getLodgment(ByVal sdate As Date, ByVal edate As Date)



End Sub

Public Sub load_grid()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0

            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string

            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
            myCommand.Parameters("@desc").Value = ""

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
            myCommand.Parameters("@lodgmentAmt").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
            myCommand.Parameters("@ClientID").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
            myCommand.Parameters("@lodgmentID").Value = 0


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
            myCommand.Parameters("@filter").Value = 1

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            SaveData = dtUser

            conn.Close()
            loadGridView(SaveData)
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

Private Sub loadGridView(ByVal dt As DataTable)

        Dim counter As Integer = 0

        'If Me.rdClient.Checked = True And Me.txtClientName.Text = "" Then
        '    MsgBox("Please Select Employer Name", MsgBoxStyle.Information)
        '    Exit Sub
        'Else
        'End If


        gridSourceLodgments.Columns.Clear()
        gridSourceLodgments.Rows.Clear()
        gridSourceLodgments.ColumnCount = 10
        gridSourceLodgments.AllowUserToAddRows = False
        gridSourceLodgments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridSourceLodgments.Columns(0).HeaderText = "Lodgment ID"

        gridSourceLodgments.Columns(1).HeaderText = "Description"
        gridSourceLodgments.Columns(1).Width = 200

        gridSourceLodgments.Columns(2).HeaderText = "Employer Name"
        gridSourceLodgments.Columns(2).Width = 150
        gridSourceLodgments.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridSourceLodgments.Columns(3).HeaderText = "Logdment Amount"
        gridSourceLodgments.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(3).DefaultCellStyle.Format = "###,0##.00"
        gridSourceLodgments.Columns(3).Width = 150

        gridSourceLodgments.Columns(4).HeaderText = "Value Date"
        gridSourceLodgments.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridSourceLodgments.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(4).Width = 100

        gridSourceLodgments.Columns(5).HeaderText = "Reversals"
        gridSourceLodgments.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(5).DefaultCellStyle.Format = "###,0##.00"
        gridSourceLodgments.Columns(5).Width = 100

        gridSourceLodgments.Columns(6).HeaderText = "Refunds"
        gridSourceLodgments.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        gridSourceLodgments.Columns(6).Width = 100

        gridSourceLodgments.Columns(7).HeaderText = "Balance"
        gridSourceLodgments.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(7).DefaultCellStyle.Format = "###,0##.00"
        gridSourceLodgments.Columns(7).Width = 100

        gridSourceLodgments.Columns(8).HeaderText = "Processed Fund"
        gridSourceLodgments.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(8).DefaultCellStyle.Format = "###,0##.00"
        gridSourceLodgments.Columns(8).Width = 150

        gridSourceLodgments.Columns(9).HeaderText = "UnProcessed Fund"
        gridSourceLodgments.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridSourceLodgments.Columns(9).DefaultCellStyle.Format = "###,0##.00"
        gridSourceLodgments.Columns(9).Width = 150

        Do While counter < dt.Rows.Count
            '     dt.Rows(counter).Item("Description")
            Dim row As Object() = New Object() {dt.Rows(counter).Item("ID_JournalDetail"), dt.Rows(counter).Item("Description"), dt.Rows(counter).Item("EmployerName"), dt.Rows(counter).Item("LocalAmount"), dt.Rows(counter).Item("ValueDate"), dt.Rows(counter).Item("Reversals"), dt.Rows(counter).Item("Refunds"), dt.Rows(counter).Item("balance"), dt.Rows(counter).Item("Processed_Fund"), dt.Rows(counter).Item("Oustanding")}

            gridSourceLodgments.Rows.Add(row)
            counter = counter + 1

        Loop

        gridSourceLodgments.ClearSelection()

    End Sub


Private Sub btnSaved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaved.Click

          Me.load_grid()

End Sub

          Private Sub gridSourceLodgments_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridSourceLodgments.CellClick
Dim amt As Double
 Me.lblID.Text = Me.gridSourceLodgments.Rows(e.RowIndex).Cells(0).Value.ToString()
amt = Me.gridSourceLodgments.Rows(e.RowIndex).Cells(3).Value
lblAmount.Text = amt.ToString("N###,0##.00")

fund = FundCollection(cbFund.Text)
sourceID = Me.cbFund.Text.Split("-")(1) & "_" & Me.lblID.Text
Me.Close()

'sourceID = cbFund.Text.Split("-")(1) & "_" & lblID.Text


          End Sub

Private Sub gridSourceLodgments_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridSourceLodgments.CellContentClick

End Sub

Private Sub btnMap_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMap.Click

End Sub
End Class