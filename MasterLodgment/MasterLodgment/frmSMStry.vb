Imports System.Net
Imports System.IO
Public Class frmSMStry

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        'Dim client As WebClient = New WebClient
        Dim client As WebClient = New WebClient
        ' Add a user agent header in case the requested URI contains a query.
        client.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR1.0.3705;)")


        client.QueryString.Add("user", username)
        client.QueryString.Add("password", password)
        client.QueryString.Add("api_id", apiID)
        client.QueryString.Add("to", "xxxx")
        client.QueryString.Add("text", "This is an example message")
        Dim baseurl As String = "http://api.clickatell.com/http/sendmsg"
        Dim data As Stream = client.OpenRead(baseurl)
        Dim reader As StreamReader = New StreamReader(data)
        Dim s As String = reader.ReadToEnd()
        data.Close()
        reader.Close()
        Return

    End Sub
End Class