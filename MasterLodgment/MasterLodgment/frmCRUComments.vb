Public Class frmCRUComments
    Public LID As Integer
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click


        Try
          
            Dim myComm As New SqlClient.SqlCommand
            Dim d_ate As Date = DateTime.Now
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            myComm.CommandText = "Update ContributionControl set CRUComment= '" & txtComments.Text & "' where ID_JournalDetail = '" & ledgmentID & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()
            conn.Close()

            MsgBox("Master Lodgment Updated...")
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub frmCRUComments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim myComm As New SqlClient.SqlCommand
        Dim d_ate As Date = DateTime.Now
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Try
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select isnull(CRUComment,'') as CRUComments from ContributionControl where ID_JournalDetail = '" & ledgmentID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            txtComments.Text = dtUser.Rows(0).Item("CRUComments").ToString

        Catch ex As Exception

        Finally
            conn.Close()
        End Try

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click

        Me.Close()


    End Sub
End Class