Public Class frmSplash

    Private Sub frmSplash_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Click
        Dim i As New frmADLogon
        'Me.Close()
        i.Show()
        Me.Hide()
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Left = 300
        Me.Top = 200

    End Sub
End Class
