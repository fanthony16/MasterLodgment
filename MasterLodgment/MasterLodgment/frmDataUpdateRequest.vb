Public Class frmDataUpdateRequest
    ' Public memberPIN As String
    Public UName As String
    Private Sub frmDataUpdateRequest_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.txtPIN.Text = memberPIN
        txtLoggedUser.Text = UName
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If Len(LTrim(RTrim(Me.txtDesc.Text))) = 0 Then
            MsgBox("Please Give a Description of The Request...", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_Midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            command.Connection = conn

            command.CommandText = "ml_sp_dataUpdate"
            command.CommandType = CommandType.StoredProcedure

            command.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            command.Parameters("@User").Value = UName

            command.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            command.Parameters("@StartDate").Value = Now.Date

            command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
            command.Parameters("@Status").Value = ""

            command.Parameters.Add(New SqlClient.SqlParameter("@MemberPIN", SqlDbType.VarChar))
            command.Parameters("@MemberPIN").Value = memberPIN

            command.Parameters.Add(New SqlClient.SqlParameter("@ColumnName", SqlDbType.VarChar))
            command.Parameters("@ColumnName").Value = ""

            command.Parameters.Add(New SqlClient.SqlParameter("@NewValue", SqlDbType.VarChar))
            command.Parameters("@NewValue").Value = ""

            command.Parameters.Add(New SqlClient.SqlParameter("@Reason", SqlDbType.VarChar))
            command.Parameters("@Reason").Value = Me.txtDesc.Text

            command.Parameters.Add(New SqlClient.SqlParameter("@UpdateType", SqlDbType.VarChar))
            command.Parameters("@UpdateType").Value = "R"


            command.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

        MsgBox("Data Successful Updated", MsgBoxStyle.Information)
        Me.Close()



    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        Me.txtDesc.Text = ""

    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover
        Me.ToolTip1.SetToolTip(btnClose, "Close")
    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub

    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(btnSave, "Save")
    End Sub
End Class