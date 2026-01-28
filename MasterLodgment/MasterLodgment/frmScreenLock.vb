Public Class frmScreenLock
Dim pass As String = "ok"
Dim mayClose As Boolean = True
Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

If UPwd = Trim(txtPassword.Text) Then
          Me.Close()
          Else
          lblError.Text = "Error !... Bad Password"
End If

End Sub


Private Sub frmScreenLock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

Me.TopMost = True


End Sub
End Class