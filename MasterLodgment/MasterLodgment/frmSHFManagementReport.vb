Public Class frmSHFManagementReport


    Dim contString As String = "data Source=.;Initial Catalog=FMR;User ID=sa;Pwd=fanthony16; Connection Timeout=360;Max Pool "
    Private Sub frmSHFManagementReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        getPages()

    End Sub


    Private Sub getPages()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = contString
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select pkiPageID, txtDescription from tblPages"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblPages")
            dtUser = dsUser.Tables("tblPages")
            For i = 0 To dtUser.Rows.Count - 1

                cbPages.DataSource = dtUser
                cbPages.DisplayMember = "txtDescription"
                cbPages.ValueMember = "pkiPageID"
                cbPages.SelectedIndex = -1


            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub
End Class