Imports System.Net.Mail
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text


Public Class frmClientSchedule
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
    Dim clientInfo As New ArrayList
    Dim path_Active As String = "c:\ClientSchedule\"
    Dim lPStatus As Integer = 0
    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Private Sub SendMail()
        Try
            'If lPStatus = 0 Then
            '    Directory.Delete(path_Active, True)
            '    Directory.CreateDirectory(path_Active)
            '    ' Directory.s
            'ElseIf lPStatus > 0 Then
            '    Directory.CreateDirectory(path_Active)
            'End If
            Dim sNWind As String, i As Integer
            Dim conn As New ADODB.Connection()
            conn.Open("DSN=ENPOWER;UID=ibs;Pwd=vaug")

            sNWind = "select txtClientname as EmployerName,isnull(txtsurname,'') as Surname,isnull(txtFirstname,'') as FirstName,isnull(txtOtherNames,'') as OtherNames ,txtIDNo,txtTitle,Employee_Cont = case blnAccounts when '0' then '0' else '0' end,Employer_Cont= case blnAccounts when '0' then '0' else '0' end,AVC =case blnAccounts when '0' then '0' else '0' end ,Legacy = case blnAccounts when '0' then '0' else '0' end,Cont_Total = case blnAccounts when '0' then '0' else '0' end from enpower.dbo.memberinformationview where pkiclientid ='" & clientInfo.Item(0) & "'"

            Dim rs As ADODB.Recordset
            rs = New ADODB.Recordset
            rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            i = rs.RecordCount
            Dim oExcel As Object
            Dim oBook As Object
            Dim oSheet As Object
            oExcel = CreateObject("Excel.Application")
            oBook = oExcel.Workbooks.Add
            oSheet = oBook.Worksheets(1)

            Dim n As Int32
            For n = 1 To rs.Fields.Count
                oSheet.Cells(1, n).Value = rs.Fields(n - 1).Name
            Next

            oSheet.Range("A2").CopyFromRecordset(rs)
            oBook.SaveAs(path_Active & clientInfo.Item(1) & ".xls")

            oSheet = Nothing
            oBook = Nothing
            rs.Close()
            oExcel.Quit()
            oExcel = Nothing
            GC.Collect()
            conn.Close()


            Dim sb As New StringBuilder
            sb.Append("<br></br>")
            sb.Append("<br></br>")
            sb.Append("<b>Dear Sir/Ma</b>")
            sb.Append("<br></br>")
            sb.Append("<br></br>")
            sb.Append("<b>Contribution Schedule For All Enrollee</b>")
            sb.Append("<br></br>")
            sb.Append("<br></br>")
            sb.Append("Find attached in this mail a Contribution Schedule for all enrollee in your company.")
            sb.Append("To enable a prompt processing of all contributions,complete the attached file and")
            sb.Append("forward back to the above address.")
            sb.Append("<br></br>")
            sb.Append("<br></br>")
            sb.Append("Thank you.")
            sb.Append("<br></br>")
            sb.Append("<br></br>")
            sb.Append("<b>Leadway Pensure PFA</b>")

            Dim MyMailMessage As New MailMessage()
            MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")
            MyMailMessage.To.Add("<o-taiwo@leadway-pensure.com>")
            MyMailMessage.Subject = "Contribution Schedule"
            MyMailMessage.Body = sb.ToString

            ' MyMailMessage.Attachments.Add(New Attachment(path_Active & clientInfo.Item(1) & ".xls"))


            Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString("This is my plain text content, viewable by those clients that don't support html", Nothing, "text/plain")
            Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString("<img src=cid:companylogo>" & sb.ToString, Nothing, "text/html")

            Dim logo As New LinkedResource("C:\GeneralProject\MasterLodgment\Images\logo.bmp")
            logo.ContentId = "companylogo"
            htmlView.LinkedResources.Add(logo)

            MyMailMessage.AlternateViews.Add(plainView)
            MyMailMessage.AlternateViews.Add(htmlView)

            MyMailMessage.IsBodyHtml = False
            Dim SMPT As New SmtpClient
            SMPT.Host = "172.16.0.25"
            SMPT.Port = 25
            SMPT.UseDefaultCredentials = True
            ' SMPT.Credentials = New System.Net.NetworkCredential("PENSURE-NIGERIA\o-taiwo", "fanthony16.,")
            SMPT.Send(MyMailMessage)

            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandText = "update saleaccount set lastMailSentDate ='" & Now & "' where pkiclientID ='" & clientInfo.Item(0) & "' "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()

            'MsgBox("Master Lodgement Updated Successfully", , "Master Client")

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try




    End Sub

    Private Sub btnSend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSend.Click


      


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select pkiClientID,txtClientname from enpower.dbo.tblclients where txtEMailAddress Is Not null "
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Do While i < dtUser.Rows.Count
                clientInfo.Clear()
                ' clientID = dtUser.Rows(i).Item("pkiClientID")
                clientInfo.Add(dtUser.Rows(i).Item("pkiClientID"))
                clientInfo.Add(dtUser.Rows(i).Item("txtClientname"))
                If getEnrollStatuss(dtUser.Rows(i).Item("pkiClientID")) = True Then


                    SendMail()






                Else

                End If
                i = i + 1
                lPStatus = lPStatus + 1
            Loop



            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

    End Sub
End Class