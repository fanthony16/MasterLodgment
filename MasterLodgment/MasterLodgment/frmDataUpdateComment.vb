Public Class frmDataUpdateComment
    Public txtIDno As String
    Public txtUser As String
    Public txtRequiredField As String
    Public startDate As Date
    Public delay As String


    Private Sub frmDataUpdateComment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Len(LTrim(RTrim(Me.txtComment.Text))) = 0 Then
            MsgBox("Please Give a Reason For not Updating Record...", MsgBoxStyle.Information)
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
            command.Parameters("@User").Value = txtUser

            command.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            command.Parameters("@StartDate").Value = startDate



            If delay = "D" Then
                command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
                command.Parameters("@Status").Value = "D"
            Else
                command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
                command.Parameters("@Status").Value = "X"
            End If


            

            command.Parameters.Add(New SqlClient.SqlParameter("@MemberPIN", SqlDbType.VarChar))
            command.Parameters("@MemberPIN").Value = memberPIN

            If delay = "D" Then
                command.Parameters.Add(New SqlClient.SqlParameter("@ColumnName", SqlDbType.VarChar))
                command.Parameters("@ColumnName").Value = ""
            Else
                command.Parameters.Add(New SqlClient.SqlParameter("@ColumnName", SqlDbType.VarChar))
                command.Parameters("@ColumnName").Value = txtRequiredField
            End If

           

            command.Parameters.Add(New SqlClient.SqlParameter("@NewValue", SqlDbType.VarChar))
            command.Parameters("@NewValue").Value = ""

            command.Parameters.Add(New SqlClient.SqlParameter("@Reason", SqlDbType.VarChar))
            command.Parameters("@Reason").Value = Me.txtComment.Text


            If delay = "D" Then
                command.Parameters.Add(New SqlClient.SqlParameter("@UpdateType", SqlDbType.VarChar))
                command.Parameters("@UpdateType").Value = "D"
            Else
                command.Parameters.Add(New SqlClient.SqlParameter("@UpdateType", SqlDbType.VarChar))
                command.Parameters("@UpdateType").Value = "X"
            End If

           


            command.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

        MsgBox("Data Successful Updated", MsgBoxStyle.Information)
        Me.Close()



    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Me.Close()
    End Sub

    Private Sub cmdClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdClose.MouseHover
        Me.ToolTip1.SetToolTip(cmdClose, "Close")
    End Sub

    Private Sub cmdSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdSave.MouseHover
        Me.ToolTip1.SetToolTip(cmdSave, "Save Record")
    End Sub
End Class