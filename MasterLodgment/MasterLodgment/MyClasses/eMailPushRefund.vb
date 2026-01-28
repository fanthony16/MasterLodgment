Imports System.Net.Mail
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class eMailPushRefund

    Public Sub sendMail(ByVal amt As Double, ByVal amtoRefund As Double, ByVal vdate As DateTime, ByVal clientname As String)
        Dim sb As New StringBuilder

        sb.Append("Dear Sir/Madam")
        sb.Append("<br></br>")

        sb.Append("This is a notification for a new pending Lodgment refund request of " & amtoRefund.ToString("NGN###,0##.00") & " for " & clientname.ToString & ", from " & amt.ToString("NGN###,0##.00") & " Lodgment on " & vdate.ToString("MMMM dd, yyyy") & ". Your approval in the system (MasterLodgment.) is of great value.")


        sb.Append("<br></br>")
        sb.Append("Regards")
        sb.Append("<br></br>")

        
        'sb.Append("<b>Leadway Pensure PFA, your future our passion.</b>")
        sb.Append("Leadway Pensure PFA, your future our passion.")
        sb.Append("<br></br>")



        Dim MyMailMessage As New MailMessage()
        MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")

        MyMailMessage.To.Add("<l-idris@leadway-pensure.com>")
        MyMailMessage.To.Add("<a-akadiri@leadway-pensure.com>")
        MyMailMessage.To.Add("<a-adesope@leadway-pensure.com>")
        MyMailMessage.To.Add("<c-okwor@leadway-pensure.com>")
        MyMailMessage.Bcc.Add("<o-taiwo@leadway-pensure.com>")
        MyMailMessage.Bcc.Add("<j-adunola@leadway-pensure.com>")
        MyMailMessage.Bcc.Add("<p-abiola@leadway-pensure.com>")

        'MyMailMessage.To.Add("<o-oladosu@leadway-pensure.com>")
        'MyMailMessage.CC.Add("<o-oladosu@leadway-pensure.com>")
        'MyMailMessage.CC.Add("<a-adesope@leadway-pensure.com>")
        'MyMailMessage.CC.Add("<a-akadiri@leadway-pensure.com>")
        'Dim j As Integer = 1
        'Do While j < aryAddresses.Count
        '    MyMailMessage.CC.Add(aryAddresses.Item(j))
        '    j = j + 1
        'Loop




        ' MyMailMessage.CC.Add("<owiats@yahoo.co.uk>")
        MyMailMessage.Subject = "New Request - Lodgment Refund"
        MyMailMessage.Body = sb.ToString

        ' MyMailMessage.Attachments.Add(New Attachment(path_Active & clientInfo.Item(1) & ".xls"))


        Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString("This is my plain text content, viewable by those clients that don't support html", Nothing, "text/plain")
        'Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString("<img src=cid:companylogo>" & sb.ToString, Nothing, "text/html")
        Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString(sb.ToString & "<img src=cid:companylogo>", Nothing, "text/html")


        Dim logo As New LinkedResource("\\p-midas2\MLive\logo.bmp")
        logo.ContentId = "companylogo"
        htmlView.LinkedResources.Add(logo)


        MyMailMessage.AlternateViews.Add(htmlView)
        MyMailMessage.AlternateViews.Add(plainView)

        MyMailMessage.IsBodyHtml = False
        Dim SMPT As New SmtpClient
        SMPT.Host = "172.16.0.25"
        SMPT.Port = 25
        SMPT.UseDefaultCredentials = True
        SMPT.Send(MyMailMessage)


    End Sub
End Class
