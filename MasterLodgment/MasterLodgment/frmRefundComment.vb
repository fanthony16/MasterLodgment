Public Class frmRefundComment
    


    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Me.txtComment.Text = "" Then
            MsgBox("Please Enter Your Comments", MsgBoxStyle.Information)
            Exit Sub
        End If

        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim dcreate As Date
            dcreate = Date.Now
            dcreate = dcreate.AddDays(30)
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.CommandText = "insert into tblRefundComment (fkiRefundID,Comment,CommentBy,CommentDate) values ('" & Me.txtRefundID.Text & "','" & Me.txtComment.Text & "', '" & UName & "','" & DateTime.Parse(dcreate).ToString("yyyy-MM-dd") & "') "

            myComm.ExecuteNonQuery()
            myCon.Close()

'" & DateTime.Parse(dcreate).ToString("yyyy-MM-dd") & "'

            UnClearCID = 1
            Me.Close()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try


    End Sub
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()
        UnClearCID = 0

    End Sub
    Private Sub frmRefundComment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.txtRefundID.Text = ledgmentID
        ledgmentID = 0

    End Sub
End Class