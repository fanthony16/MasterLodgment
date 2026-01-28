Imports System.Net.Mail
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class eMailPushTelethon

    Public Sub sendMail(ByVal dtComplaints As DataTable, ByVal dtDUpdate As DataTable, ByVal otherRequest As ArrayList, ByVal visitme As ArrayList, ByVal AgentName As String, ByVal PIN As String)
        Dim sb As New StringBuilder

        Try

            sb.Append("<br></br>")
            sb.Append("Agent Code : " & AgentName)
            sb.Append("<br></br>")
            sb.Append("Customer's PencomPIN : " & PIN)
            sb.Append("<br></br>")
            sb.Append("<br></br>")


            If visitme.Count > 0 Then
                sb.Append("<font face=Trebuchet MS color=Black><b><u>Visit Me Request :</u></b></font> ")
                sb.Append("<br></br>")
                sb.Append("<br></br>")
                sb.Append("<br>" & UCase(visitme.Item(0).ToString) & "</br>")
                sb.Append("<br></br>")
                sb.Append("<br></br>")

            Else

            End If



            If dtDUpdate.Rows.Count > 0 Then
                sb.Append("<font face=Trebuchet MS color=Black><b><u>Data Update Request :</u></b></font> ")
                sb.Append("<br></br>")
                sb.Append("<br></br>")

            Else
            End If
            Dim i As Integer = 0, j As Integer = 0
            Do While i < dtDUpdate.Rows.Count


                If dtDUpdate.Rows(i).Item("Address1").ToString = "" Then
                    sb.Append("" & (j + 1) & " .  " & dtDUpdate.Rows(i).Item("FieldRequest") & " : " & dtDUpdate.Rows(i).Item("FieldData"))
                Else
                    sb.Append("" & (j + 1) & " .  " & dtDUpdate.Rows(i).Item("FieldRequest") & " : " & dtDUpdate.Rows(i).Item("Address1") & " | " & dtDUpdate.Rows(i).Item("Address2") & " | " & dtDUpdate.Rows(i).Item("Address3") & " | " & (dtDUpdate.Rows(i).Item("LGA")) & " | " & (dtDUpdate.Rows(i).Item("State")))

                End If

                sb.Append("<br></br>")
                i = i + 1
                j = j + 1

            Loop



            i = 0
            j = 0


            If otherRequest.Count > 0 Then
                sb.Append("<font face=Trebuchet MS color=Black><b><u>Other Request(s) :</u></b></font> ")
                sb.Append("<br></br>")
                sb.Append("<br></br>")

            Else
            End If

            Do While i < otherRequest.Count

                sb.Append("" & (j + 1) & " .  " & otherRequest.Item(i))
                sb.Append("<br></br>")
                i = i + 1
                j = j + 1

            Loop


            i = 0
            j = 0

            If dtComplaints.Rows.Count > 0 Then
                sb.Append("<br></br>")

                sb.Append("<font face=Trebuchet MS color=Black><b><u>Customer Complaints :</u></b></font> ")
                sb.Append("<br></br>")
                sb.Append("<br></br>")
            Else
            End If
            Do While i < dtComplaints.Rows.Count


                sb.Append("" & (j + 1) & " :  " & dtComplaints.Rows(i).Item("Description"))

                sb.Append("<br></br>")
                i = i + 1
                j = j + 1


                '  MsgBox("" & sb.ToString)
            Loop



        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try




        sb.Append("<br></br>")
        sb.Append("Regards")
        sb.Append("<br></br>")
        sb.Append("<br></br>")



        sb.Append("Leadway Pensure PFA, your future our passion.")
        sb.Append("<br></br>")



        Dim MyMailMessage As New MailMessage()
        MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")

        '  MyMailMessage.To.Add("<Complaints>")
        'MyMailMessage.To.Add("<a-akadiri@leadway-pensure.com>")
        'MyMailMessage.To.Add("<a-adesope@leadway-pensure.com>")
        'MyMailMessage.To.Add("<c-okwor@leadway-pensure.com>")
        MyMailMessage.Bcc.Add("<o-taiwo@leadway-pensure.com>")
        '        MyMailMessage.To.Add("<o-taiwo@leadway-pensure.com>")
        'MyMailMessage.To.Add("<c-adeyemi@leadway-pensure.com>")
        ' MyMailMessage.Bcc.Add("<f-oluwasunhan@leadway-pensure.com>")
        'MyMailMessage.Bcc.Add("<p-abiola@leadway-pensure.com>")



        MyMailMessage.Subject = "New Telethon Complaint"
        MyMailMessage.Body = sb.ToString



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
