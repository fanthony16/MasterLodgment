Public Class frmPayOutypes
    Dim rowID As Integer = 0
    
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        ' Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            If MsgBox("Do You Want to Enter New Payout Type?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                conn.Open()
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "insert into tblLodgmentPaymentTypes values ('" & UCase(Me.txtDescription.Text) & "','" & Date.Now & "')"
                cmdUser.CommandType = CommandType.Text
                cmdUser.ExecuteNonQuery()
                conn.Close()
                loadGridView()

            Else

            End If


        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

        End Try

    End Sub
    Private Sub loadGridView()

        ' Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try

            conn.Open()
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from tblLodgmentPaymentTypes"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblLodgmentPaymentTypes")
            dtUser = dsUser.Tables("tblLodgmentPaymentTypes")
            conn.Close()



            Dim counter As Integer = 0
            gridTypes.Columns.Clear()
            gridTypes.Rows.Clear()
            gridTypes.ColumnCount = 2
            gridTypes.AllowUserToAddRows = False
            gridTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            gridTypes.Columns(0).HeaderText = "Lodgment ID"

            gridTypes.Columns(1).HeaderText = "Description"
            gridTypes.Columns(1).Width = 200

            Do While counter < dtUser.Rows.Count
                '     dt.Rows(counter).Item("Description")
                Dim row As Object() = New Object() {dtUser.Rows(counter).Item("pkiPaymentTypeID"), dtUser.Rows(counter).Item("txtDescription")}

                gridTypes.Rows.Add(row)

                counter = counter + 1

            Loop

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

        End Try

    End Sub


    Private Sub frmPayOutypes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        loadGridView()

    End Sub


    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click


        ' Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=sa;Pwd=fanthony16.."

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            If MsgBox("Do You Want to Delete Payout Type?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                conn.Open()
                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "delete from tblLodgmentPaymentTypes  where pkiPaymentTypeID = '" & rowID & "'"
                cmdUser.CommandType = CommandType.Text
                cmdUser.ExecuteNonQuery()
                conn.Close()
                loadGridView()
                MsgBox("Record Deleted Successfully")

            Else

            End If


        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

        End Try



    End Sub

    Private Sub gridTypes_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridTypes.CellClick




        rowID = CInt(gridTypes.Rows(e.RowIndex).Cells(0).Value.ToString())


            





    End Sub

    Private Sub gridTypes_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridTypes.CellContentClick

    End Sub
End Class