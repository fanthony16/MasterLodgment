Imports System.Net.Mail
Imports System.IO
Imports System.Text
Imports System.Data.SqlClient
Public Class eFleetMaster

    'Public Sub sendMail(ByVal mySummary As DataSet, ByVal processDate As Date)
    Dim conn As New SqlClient.SqlConnection
    Dim dt As New DataTable
    Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=FleetMaster;User ID=sa;Pwd=fanthony16.."
    Private Function getVehicles() As DataTable
        Dim dtUser As New DataTable
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim conn As New SqlClient.SqlConnection
        Dim MyCommand As SqlCommand = New SqlCommand()
        Dim aryVehicle As New ArrayList, i As Integer = 0
        
        conn.ConnectionString = cont_string
        conn.Open()
        MyCommand.CommandText = "select m.txtRegno, m.dtePurchasedate,isnull([dbo].[fn_fm_getServiceDue](m.txtRegno),0) as DueMileage from tblVehicleMaster m where txtStatus ='A' and isnull([dbo].[fn_fm_getServiceDue](m.txtRegno),0) < 0 "

        MyCommand.CommandType = CommandType.Text
        MyCommand.Connection = conn
        daUser.SelectCommand = MyCommand
        daUser.Fill(dsUser)
        dtUser = dsUser.Tables(0)

        Return dtUser
    End Function

    Public Sub sendMail()
        Dim sb As New StringBuilder, i As Integer = 0
        dt = getVehicles()

        If dt.Rows.Count = 0 Then
            Exit Sub
        ElseIf dt.Rows.Count > 0 Then
        End If


        sb.Append("<br></br>")
        sb.Append("<head>")
        sb.Append("<meta http-equiv='Content-Type' content='text/html; charset=iso-8859-1' />")
        sb.Append("<title>Auto Update Summary</title>")
        sb.Append("<style type='text/css'>")

        sb.Append("body {")
        sb.Append("background: #FFFFFF;")
        sb.Append("font-family: 'Helvetica Neue', 'Lucida Grande', 'Segoe UI', Arial, Helvetica, Verdana, sans-serif;")
        sb.Append("margin: 0px;")
        sb.Append("padding: 0px;")
        sb.Append("color: #696969;")
        sb.Append("font-size: x-small;")
        sb.Append("font-weight: normal;")
        sb.Append("}")

        sb.Append("h1 {")
        sb.Append("color: #FFFFFF;")
        sb.Append("font-variant: small-caps;")
        sb.Append("text-transform: none;")
        sb.Append("font-weight: 900;")
        sb.Append("margin-bottom: 0px;")
        sb.Append("font-size: 1.6em;")
        sb.Append("padding-bottom: 0px;")
        sb.Append("margin-bottom: 0px;")
        sb.Append("}")


        sb.Append(".lable {")
        sb.Append("color: #FFFFFF;")
        'sb.Append("font-variant: small-caps;")
        sb.Append("text-transform: none;")
        sb.Append("font-weight: 100;")
        sb.Append("margin-bottom: 0px;")
        sb.Append("font-size: 1.3em;")
        sb.Append("padding-bottom: 0px;")
        sb.Append("margin-bottom: 0px;")
        sb.Append("}")


        sb.Append(".vehicle {")
        sb.Append("color: #FF0000;")
        sb.Append("font-weight: 900;")
        sb.Append("font-style: italic;")
        sb.Append("font-size: medium;")
        sb.Append("}")
        sb.Append(".style1 {")
        sb.Append("width: 54px;")
        sb.Append("}")
        sb.Append("</style>")
        sb.Append("</head>")

        sb.Append("<table width='500' border= '1' align='left' cellpadding='5' cellspacing='0' >")
        sb.Append(" <tr>")
        sb.Append("<th colspan='2' scope='col'><div style='float: left; text-align: left; padding: 5px; width: 98%; background-color: #4b6c9e;-moz-border-radius: 10px 0px 0px 10px;      -webkit-border-radius: 0px 10px 10px 0px;'><h1>ROUTINE VEHICLE SERVICE REMINDER</h1> </div></th>")
        sb.Append("</tr>")


        sb.Append("<tr>")
        sb.Append("<td colspan='2'><div align='left'>This is to remind you that the following vehicle(s) are due for service; </div></td>")
        sb.Append(" </tr>")



        Do While i < dt.Rows.Count

            sb.Append("<tr>")
            sb.Append("<td class='style1'><div align='left'>" & i + 1 & "</div></td>")
            sb.Append("<td width='346'><div align='left' class='vehicle'>" & dt.Rows(i).Item(0).ToString & "</div></td>")
            sb.Append(" </tr>")
            i = i + 1

        Loop

        sb.Append("<tr>")
        sb.Append("<td class='style1'>&nbsp;</td>")
        sb.Append("<td>&nbsp;</td>")
        sb.Append("</tr>")

        'sb.Append("<tr>")
        'sb.Append("<td class='style1'><div align='left'>Regards.</div></td>")
        'sb.Append("<td>&nbsp;</td>")
        'sb.Append("</tr>")


        sb.Append(" <tr>")
        sb.Append("<th colspan='2' scope='col'><div class='lable' style='float: left; text-align: left; padding: 5px; width: 98%; background-color: #4b6c9e;-moz-border-radius: 10px 0px 0px 10px;      -webkit-border-radius: 0px 10px 10px 0px;'><i>Note : This is an auto-generated e-mail and not to be replied</i> </div></th>")
        sb.Append("</tr>")


        'sb.Append("<tr>")
        'sb.Append("<td class='style1'><div align='left'>Fleet Master </div></td>")
        'sb.Append("<td>&nbsp;</td>")
        'sb.Append("</tr>")
        sb.Append("</table>")
        sb.Append("</div>")
        sb.Append("</body>")
        sb.Append("</html>")

       
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("<b><i>Fleet Master</i></b>")
        sb.Append("<br></br>")

        'sb.Append("<i><br>Note : This is an auto-generated e-mail and not to be replied</br></i>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")

        'sb.Append("Regards")

    

        Dim MyMailMessage As New MailMessage()
        MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")


        MyMailMessage.Bcc.Add("<o-taiwo@leadway-pensure.com>")


        Dim j As Integer = 1

        MyMailMessage.Subject = "Fleet Master Service Notification"

        MyMailMessage.IsBodyHtml = True
        MyMailMessage.Body = sb.ToString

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
