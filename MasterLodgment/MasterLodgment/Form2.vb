Imports System.Net.Mail
Public Class Form2

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim MyMailMessage As New MailMessage()
        MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")

        'MyMailMessage.From = New MailAddress("info@leadway-pensure.com", "Taiwo Oluwafemi")

        MyMailMessage.To.Add("<fanthony16@yahoo.com>")
        '  MyMailMessage.CC.Add("<o-taiwo@leadway-pensure.com>")



        ' MyMailMessage.CC.Add("o-taiwo@leadway-pensure.com")
        MyMailMessage.Subject = "testing"
        MyMailMessage.Body = "hi"

        MyMailMessage.Attachments.Add(New Attachment("c:\InstallationInfo.txt"))

        MyMailMessage.IsBodyHtml = True
        Dim SMPT As New SmtpClient
        SMPT.Host = "172.16.0.49"
        'SMPT.Port = CInt("25")

        SMPT.Port = 25
        SMPT.UseDefaultCredentials = True
        'SMPT.EnableSsl = True
        ' SMPT.Credentials = New System.Net.NetworkCredential("PENSURE-NIGERIA\o-taiwo", "fanthony16.,")
        SMPT.Send(MyMailMessage)
        MsgBox("Good")
    End Sub
End Class