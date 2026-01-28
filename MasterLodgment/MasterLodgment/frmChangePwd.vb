Public Class frmChangePwd
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
    Private Sub txtNPwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNPwd.LostFocus
        checkpwd()
    End Sub
    Private Sub checkpwd()
        Try
            Dim i As Integer, ch As Char
            Dim valid As Boolean = False
            If Me.txtNPwd.Text.Length < 6 Then
                'If Value.IndexOf("@") < 0 And Value.IndexOf(".") < 0 Then
                MsgBox("Password cannot be less than Six characters...")
                Me.txtNPwd.Text = ""
                Exit Sub
            End If
            While Not valid
                For i = 0 To Me.txtNPwd.Text.Length - 1
                    ch = Me.txtNPwd.Text.Chars(i)
                    If Not System.Char.IsLetterOrDigit(ch) Then
                        valid = True
                        Exit For
                    End If
                Next
                If valid Then
                    '  MsgBox("You new password will be activated immediately!")
                Else
                    MsgBox("Your password must contain at least one special symbol!")
                    Me.txtNPwd.Text = ""
                    Exit Sub
                End If
            End While
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Me.txtUserName.Text = "" Or Me.txtCPwd.Text = "" Or Me.txtOPwd.Text = "" Or Me.txtNPwd.Text = "" Or Me.txtCPwd.Text = "" Then
            MsgBox("Please Enter Required information before Saving Record...")
            Exit Sub
        End If
        checkpwd()

        Dim npwdate As Date = Date.Today
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        myCon.ConnectionString = cont_string
        myCon.Open()

        npwdate = npwdate.AddDays(30)
        myComm.CommandText = "update IControl_Users set Passwd = '" & txtNPwd.Text & "', PWD_Date_Created='" & npwdate & "',PWD_Status='U' where Passwd ='" & UPwd & "' and UserName ='" & Me.txtUserName.Text & "'"

        ' myComm.CommandText = "update IControl_Users set Passwd = '" & txtNPwd.Text & "',PWD_Status='U' where Passwd ='" & UPwd & "' and UserName ='" & Me.txtUserName.Text & "'"

        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        myComm.ExecuteNonQuery()
        myCon.Close()
        Me.Close()


    End Sub
    Private Sub frmChangePwd_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.txtUserName.Text = UName
        Me.txtOPwd.Text = UPwd
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.txtNPwd.Text = ""
        Me.txtCPwd.Text = ""

    End Sub

    Private Sub txtCPwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCPwd.LostFocus
        If Me.txtCPwd.Text <> Me.txtNPwd.Text Then
            MsgBox("Enter Same Password")
            txtCPwd.Text = ""
            Exit Sub
        Else
        End If
    End Sub

    Private Sub txtCPwd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCPwd.TextChanged

    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Save")
    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover
        Me.ToolTip1.SetToolTip(btnClose, "Close")
    End Sub
End Class