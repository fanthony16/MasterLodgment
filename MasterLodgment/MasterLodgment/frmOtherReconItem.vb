Public Class frmOtherReconItem

    Private Sub froOtherReconItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        txtReconID.Text = getCode(cont_string)

    End Sub

    Private Function getCode(ByVal conts As String) As Integer
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cont_string = conts
            conn.ConnectionString = cont_string
            conn.Open()

            cmdUser = conn.CreateCommand
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getAppCode", conn)
            myCommand.CommandType = CommandType.StoredProcedure
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@apptype", SqlDbType.Char))
            myCommand.Parameters("@apptype").Value = "recons"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "reConsControl")
            dtUser = dsUser.Tables("reConsControl")
            Return CInt(dtUser.Rows(0).Item(0))
            conn.Close()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Function

End Class