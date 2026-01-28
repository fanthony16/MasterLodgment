Public Class frmUpdateReconciliation
    Dim con As New SqlClient.SqlConnection
    Public cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
    Private Sub frmUpdateReconciliation_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub getUploadedDetails(ByVal lodgmentID As Integer)

        Dim mydbCon As New DbConnection
        Dim myCommand As New SqlClient.SqlCommand
        Dim dtuser As New DataTable
        Dim dsUser As New DataSet
        Dim daUser As New SqlClient.SqlDataAdapter
        con.ConnectionString = cont_string

        Try

            myCommand = New SqlClient.SqlCommand("select id_LogdeProcessedDetaill,id ,description ,Amount ,d_ate  from LogdeProcessedDetaill where id = @lodgmentID and isActive = 1", con)

            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
            myCommand.Parameters("@lodgmentID").Value = lodgmentID

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "LogdeProcessedDetaill")
            dtuser = dsUser.Tables("LogdeProcessedDetaill")


            Dim counter As Integer = 0
            gridDetails.Columns.Clear()
            gridDetails.Rows.Clear()
            gridDetails.ColumnCount = 5
            gridDetails.AllowUserToAddRows = False
            gridDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            gridDetails.Columns(0).HeaderText = "Row ID"

            gridDetails.Columns(1).HeaderText = "Lodgment ID"

            gridDetails.Columns(2).HeaderText = "Description"
            gridDetails.Columns(2).Width = 200

            gridDetails.Columns(3).HeaderText = "Updated Amount"
            gridDetails.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
            gridDetails.Columns(3).DefaultCellStyle.Format = "###,0##.00"
            gridDetails.Columns(3).Width = 150

            gridDetails.Columns(4).HeaderText = "Value Date"
            gridDetails.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"
            gridDetails.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
            gridDetails.Columns(4).Width = 100


            Dim totalAmount As Decimal = 0
            Do While counter < dtuser.Rows.Count

                Dim row As Object() = New Object() {dtuser.Rows(counter).Item("id_LogdeProcessedDetaill"), dtuser.Rows(counter).Item("id"), dtuser.Rows(counter).Item("description"), dtuser.Rows(counter).Item("Amount"), dtuser.Rows(counter).Item("d_ate")}

                gridDetails.Rows.Add(row)
                totalAmount = totalAmount + CDbl(dtuser.Rows(counter).Item("Amount"))
                counter = counter + 1

            Loop


            If UploadUpdate = 1 Then

                Dim lnk3 As New DataGridViewButtonColumn
                lnk3.UseColumnTextForButtonValue = True
                lnk3.Name = "Reverse"
                lnk3.Text = "Reverse"
                lnk3.HeaderText = "Reverse"
                gridDetails.Columns.Add(lnk3)

            Else
                ' mnuUpdateReconciliation.Visible = False
            End If

            

            Me.GroupBox6.Text = totalAmount.ToString("N###,0##.00")

            


        Catch ex As Exception

        End Try

    End Sub



    Private Function getUnploaded(ByVal lodgmentID As Integer, ByVal procDate1 As Date, ByVal procDate2 As Date) As DataSet

        Dim mydbCon As New DbConnection
        Dim myCommand As New SqlClient.SqlCommand
        Dim dtuser As New DataTable
        Dim dsUser As New DataSet
        Dim daUser As New SqlClient.SqlDataAdapter
        con.ConnectionString = cont_string

        Try


            myCommand = New SqlClient.SqlCommand("select pkiMLUpdate as RowID,intLodgementID as LodgmentID,txtbatchref as BatchRef,(select case when [status] = 1 then 'Updated' when [status] = 0 then 'Not Updated' end) as UpdateStatus, UploadedAmount as UploadedAmount,dteEffectiveDate as ValueDate,BalanceAfterUpdate from tblmlupdate where intLodgementID = @lodgmentID and dteEffectiveDate between @procDate1 and @procDate2", con)


            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
            myCommand.Parameters("@lodgmentID").Value = lodgmentID

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@procDate1", SqlDbType.DateTime))
            myCommand.Parameters("@procDate1").Value = procDate1

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@procDate2", SqlDbType.DateTime))
            myCommand.Parameters("@procDate2").Value = procDate2

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblmlupdate")
            dtuser = dsUser.Tables("tblmlupdate")

            con.Close()

            Return dsUser

        Catch ex As Exception

        End Try

    End Function


    Private Function getUnploaded(ByVal procDate1 As Date, ByVal procDate2 As Date) As DataSet

        Dim mydbCon As New DbConnection
        Dim myCommand As New SqlClient.SqlCommand
        Dim dtuser As New DataTable
        Dim dsUser As New DataSet
        Dim daUser As New SqlClient.SqlDataAdapter
        con.ConnectionString = cont_string
        'con.Open()
        Try

        
            myCommand = New SqlClient.SqlCommand("select pkiMLUpdate as RowID,intLodgementID as LodgmentID,txtbatchref as BatchRef,(select case when [status] = 1 then 'Updated' when [status] = 0 then 'Not Updated' end) as UpdateStatus, UploadedAmount as UploadedAmount,dteEffectiveDate as ValueDate,BalanceAfterUpdate from tblmlupdate where dteeffectivedate between @procDate1 and @procDate2 and status = 0", con)

            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@procDate1", SqlDbType.DateTime))
            myCommand.Parameters("@procDate1").Value = procDate1

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@procDate2", SqlDbType.DateTime))
            myCommand.Parameters("@procDate2").Value = procDate2

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblmlupdate")
            dtuser = dsUser.Tables("tblmlupdate")

            con.Close()

            Return dsUser

        Catch ex As Exception

        End Try

    End Function


    Private Sub getUnreconciled(ByVal procDate1 As Date, ByVal procDate2 As Date)

        Dim mydbCon As New DbConnection
        Dim myCommand As New SqlClient.SqlCommand
        Dim dtuser As New DataTable
        Dim dsUser As New DataSet
        Dim daUser As New SqlClient.SqlDataAdapter
        con.ConnectionString = cont_string
        'con.Open()

        myCommand = New SqlClient.SqlCommand("with tab as (select id,isActive, sum(amount) UploadAmount,(select (sum(amount)) from LogdeProcessedDetaill where isActive = 1 and id = a.id) TotalProcessed,(select balance from contributioncontrol where id_journaldetail = a.id)balance,(select processed_fund from contributioncontrol where id_journaldetail = a.id) processed_fund,(select oustanding from contributioncontrol where id_journaldetail = a.id) oustanding from dbo.LogdeProcessedDetaill a where d_ate between @procDate1 and @procDate2 and a.isActive = 1 group by id,isActive) select *, (TotalProcessed - processed_fund) diff from tab where (TotalProcessed - processed_fund) > 100 or (TotalProcessed - processed_fund) < -100", con)
        myCommand.CommandTimeout = 1000
        myCommand.CommandType = CommandType.Text

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@procDate1", SqlDbType.DateTime))
        myCommand.Parameters("@procDate1").Value = procDate1

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@procDate2", SqlDbType.DateTime))
        myCommand.Parameters("@procDate2").Value = procDate2

        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "tblmlupdate")
        dtuser = dsUser.Tables("tblmlupdate")

        ' con.Close()

        Dim counter As Integer = 0
        gridUnreconciled.Columns.Clear()
        gridUnreconciled.Rows.Clear()
        gridUnreconciled.ColumnCount = 7
        gridUnreconciled.AllowUserToAddRows = False
        gridUnreconciled.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridUnreconciled.Columns(0).HeaderText = "Lodgment ID"

        gridUnreconciled.Columns(1).HeaderText = "CSV Amount Processed "
        gridUnreconciled.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUnreconciled.Columns(1).DefaultCellStyle.Format = "###,0##.00"
        gridUnreconciled.Columns(1).Width = 150

        gridUnreconciled.Columns(2).HeaderText = "Lodgment Amount"
        gridUnreconciled.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUnreconciled.Columns(2).DefaultCellStyle.Format = "###,0##.00"
        gridUnreconciled.Columns(2).Width = 150

        gridUnreconciled.Columns(3).HeaderText = "Total Amount Updated"
        gridUnreconciled.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUnreconciled.Columns(3).DefaultCellStyle.Format = "###,0##.00"
        gridUnreconciled.Columns(3).Width = 150

        gridUnreconciled.Columns(4).HeaderText = "Total CSV Amount Processed"
        gridUnreconciled.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUnreconciled.Columns(4).DefaultCellStyle.Format = "###,0##.00"
        gridUnreconciled.Columns(4).Width = 150


        gridUnreconciled.Columns(5).HeaderText = "Outstanding Amount"
        gridUnreconciled.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUnreconciled.Columns(5).DefaultCellStyle.Format = "###,0##.00"
        gridUnreconciled.Columns(5).Width = 150


        gridUnreconciled.Columns(6).HeaderText = "Difference"
        gridUnreconciled.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUnreconciled.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        gridUnreconciled.Columns(6).Width = 150



        Dim totalAmount As Decimal = 0
        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("id"), dtuser.Rows(counter).Item("UploadAmount"), dtuser.Rows(counter).Item("balance"), dtuser.Rows(counter).Item("processed_fund"), dtuser.Rows(counter).Item("TotalProcessed"), dtuser.Rows(counter).Item("oustanding"), dtuser.Rows(counter).Item("diff")}

            gridUnreconciled.Rows.Add(row)

            ' totalAmount = totalAmount + CDbl(dtuser.Rows(counter).Item("Amount"))
            counter = counter + 1

        Loop


        'Dim lnk3 As New DataGridViewButtonColumn
        'lnk3.UseColumnTextForButtonValue = True
        'lnk3.Name = "Reverse"
        'lnk3.Text = "Reverse"
        'lnk3.HeaderText = "Reverse"
        'gridDetails.Columns.Add(lnk3)

        'Me.GroupBox6.Text = totalAmount.ToString("N###,0##.00")


        'Return dsUser


    End Sub

    Private Sub getData()
        Try
            loadGridUpdated(Me.getUnploaded(CDate(txtsDate.Text), CDate(Me.txteDate.Text)).Tables(0), gridUpdated)
            getUnreconciled(CDate(txtsDate.Text), CDate(Me.txteDate.Text))
        Catch ex As Exception
            MsgBox("Error occur....." & ex.Message)
        End Try

    End Sub


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        
        getData()


    End Sub
    Private Sub loadGridUpdated(ByVal dt As DataTable, ByVal grid As System.Windows.Forms.DataGridView)
        Dim counter As Integer = 0
        grid.Columns.Clear()
        grid.Rows.Clear()
        grid.ColumnCount = 7
        grid.AllowUserToAddRows = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.Columns(0).HeaderText = "Row ID"

        grid.Columns(1).HeaderText = "Lodgment ID"
        grid.Columns(1).Width = 200

        grid.Columns(2).HeaderText = "Batch Ref"
        grid.Columns(2).Width = 150
        grid.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        grid.Columns(3).HeaderText = "Update Status"
        grid.Columns(3).Width = 100
        grid.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


        grid.Columns(4).HeaderText = "Uploaded Amount"
        grid.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(4).DefaultCellStyle.Format = "###,0##.00"
        grid.Columns(4).Width = 150

        grid.Columns(5).HeaderText = "Value Date"
        grid.Columns(5).DefaultCellStyle.Format = "yyyy-MM-dd"
        grid.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(5).Width = 100

        grid.Columns(6).HeaderText = "Expected Balance After Update"
        grid.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        grid.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        grid.Columns(6).Width = 150



        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("RowID"), dt.Rows(counter).Item("LodgmentID"), dt.Rows(counter).Item("BatchRef"), dt.Rows(counter).Item("UpdateStatus"), dt.Rows(counter).Item("UploadedAmount"), dt.Rows(counter).Item("ValueDate"), dt.Rows(counter).Item("BalanceAfterUpdate")}
            grid.Rows.Add(row)

            counter = counter + 1

        Loop

        '

        If grid.Name = "gridUpdatedDetails" Then
            Dim lnk2 As New DataGridViewCheckBoxColumn
            lnk2.FalseValue = 0
            lnk2.HeaderText = "Select"
            lnk2.Selected = False
            lnk2.Visible = True
            grid.Columns.Add(lnk2)


            Dim lnk3 As New DataGridViewButtonColumn
            lnk3.UseColumnTextForButtonValue = True
            lnk3.Name = "Update Lodgement"
            lnk3.Text = "Update Lodgment"
            lnk3.HeaderText = "Update Lodgment"
            grid.Columns.Add(lnk3)

        ElseIf grid.Name = "gridUpdated" Then

        End If




    End Sub

    Private Sub gridUpdated_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridUpdated.CellClick


        Dim j As New General, dt As New DataTable
        j.initialDBConnection()

        loadGridUpdated(getUnploaded(CInt(Me.gridUpdated.Rows(e.RowIndex).Cells(1).Value.ToString), CDate(Me.txtsDate.Text), CDate(Me.txteDate.Text)).Tables(0), gridUpdatedDetails)


    End Sub

    
    Private Sub gridUpdated_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridUpdated.CellContentClick

    End Sub

    Private Sub gridUnreconciled_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridUnreconciled.CellClick

        Me.getUploadedDetails(CInt(Me.gridUnreconciled.Rows(e.RowIndex).Cells(0).Value.ToString))

        ' loadGridUpdated(getUnploaded(CInt(Me.gridUpdated.Rows(e.RowIndex).Cells(1).Value.ToString), CDate(Me.txtsDate.Text), CDate(Me.txteDate.Text)).Tables(0), gridUpdatedDetails)

    End Sub

    Private Sub gridUnreconciled_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridUnreconciled.CellContentClick

    End Sub

    Private Sub gridDetails_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridDetails.CellClick

        If e.ColumnIndex = 5 Then

            If MsgBox("Do You Which to Continue?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                Dim mydbCon As New DbConnection
                Dim myCommand As New SqlClient.SqlCommand
                Dim dtuser As New DataTable
                Dim dsUser As New DataSet
                Dim daUser As New SqlClient.SqlDataAdapter
                con.ConnectionString = cont_string
                con.Open()
                myCommand = New SqlClient.SqlCommand("update LogdeProcessedDetaill set isActive = 0 where id_LogdeProcessedDetaill ='" & CInt(gridDetails.Rows(e.RowIndex).Cells(0).Value) & "'", con)
                myCommand.CommandTimeout = 1000
                myCommand.CommandType = CommandType.Text
                myCommand.ExecuteNonQuery()
                con.Close()

                Me.getUploadedDetails(CInt(Me.gridUnreconciled.Rows(e.RowIndex).Cells(1).Value.ToString))
                getData()

            Else

            End If

        End If


    End Sub

    Private Sub gridDetails_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridDetails.CellContentClick

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click


        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        'Directory.CreateDirectory(path_Active)
        Try

            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            myComm.CommandTimeout = 1000
            myCon.ConnectionString = cont_string

            myCon.Open()
            myComm.CommandText = "ml_sp_entrypoint"
            myComm.CommandType = CommandType.StoredProcedure

            myComm.Parameters.Add(New SqlClient.SqlParameter("@EffectiveDate", SqlDbType.DateTime))
            myComm.Parameters("@EffectiveDate").Value = CDate(Me.txteDate.Text)


            myComm.Parameters.Add(New SqlClient.SqlParameter("@PostedBy", SqlDbType.VarChar))
            myComm.Parameters("@PostedBy").Value = "SystemUpdate"

            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            myCon.Close()

            MsgBox("Updated Completed Successfully", MsgBoxStyle.Information)
        Catch ex As Exception

            MsgBox("" & ex.Message)

        Finally
            myConnection.Close()
        End Try



    End Sub
End Class