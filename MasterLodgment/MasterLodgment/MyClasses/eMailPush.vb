Imports System.Net.Mail
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class eMailPush

    ' Public Sub sendMail(ByVal amt As Double, ByVal vdate As DateTime, ByVal tdate As DateTime, ByVal clientname As String, ByVal aryAddresses As ArrayList, ByVal attachment As String)
    Public Sub sendMail(ByVal attachment As String)
        Dim sb As New StringBuilder


        sb.Append("<br></br>")
        sb.Append("<Font>Dear Sir/Madam</Font>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        'sb.Append("<b>Lodgement Acknowledgement</b>")
        sb.Append("Hello")

        'sb.Append("We are pleased to acknowledge your lodgement of value date " & vdate.ToString("<b>MMMM dd, yyyy</b>") & " for " & amt.ToString("<b>NGN###,0##.00</b>") & "  only, into our PFC account, being contribution amount for participants from your organisation " & "<b>" & clientname.ToString & "</b>"" ")

        sb.Append("Kindly find attached our employer code request.")


        'sb.Append("<br></br>")
        'sb.Append("<br></br>")
        'sb.Append("Please note that we shall upload this money into the individual member accounts shortly after we get a schedule showing the breakdown of the lodgement. If you have not already done so, please forward a correctly formatted schedule which matches the amount lodged, and the period for which the contribution is meant for, to us at contributions@leadway-pensure.com, to the PFC at e-contributionspfc@ubagroup.com or call us at 012800-800. If you have already sent us the schedule, you do not need to resend it to us")
        'sb.Append("<br></br>")
        'sb.Append("<br></br>")
        'sb.Append("If this lodgement does not belong to your organization or you feel this message is wrongly addressed to you, kindly response by e-mail or contact our customer service desk on 012800-800.")
        'sb.Append("<br></br>")
        'sb.Append("<br></br>")
        'sb.Append("<br></br>")

        '  sb.Append("Thank you for your patronage.")


        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")

        sb.Append("<b>Leadway Pensure PFA, your future our passion.</b>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")

        Dim MyMailMessage As New MailMessage()
        MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")

        MyMailMessage.To.Add("<fanthony16@yahoo.com>")

        ' MyMailMessage.To.Add("<l-idris@leadway-pensure.com>")
        'MyMailMessage.To.Add(aryAddresses.Item(0))
        ''  MyMailMessage.CC.Add("<o-taiwo@leadway-pensure.com>")
        'Dim j As Integer = 1
        'Do While j < aryAddresses.Count
        '    MyMailMessage.CC.Add(aryAddresses.Item(j))
        '    j = j + 1
        'Loop




        ' MyMailMessage.CC.Add("<owiats@yahoo.co.uk>")
        MyMailMessage.Subject = "Dellis Mamella"
        MyMailMessage.Body = sb.ToString

       ' MyMailMessage.Attachments.Add(New Attachment(path_Active & clientInfo.Item(1) & ".xls"))
        MyMailMessage.Attachments.Add(New Attachment(attachment))


        Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString("This is my plain text content, viewable by those clients that don't support html", Nothing, "text/plain")

        Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString(sb.ToString & "<img src=cid:companylogo>", Nothing, "text/html")


        Dim logo As New LinkedResource("C:\GeneralProject\MasterLodgment\Images\logo.bmp")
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
