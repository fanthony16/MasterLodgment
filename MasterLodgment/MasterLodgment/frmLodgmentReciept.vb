Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Imports System.IO
Imports System.Text
Imports System.Net.Mail
Imports Microsoft.Office.Interop
Public Class frmLodgmentReciept
    Public id As Integer
    Public empName As String
    Public address1 As String
    Public address2 As String
    Public address3 As String
    Public city As String
    Public state As String
    Private cryRpt As New ReportDocument

    Public Sub ini(ByVal selID As Integer, ByVal myempName As String, ByVal myaddress1 As String, ByVal myaddress2 As String, ByVal myaddress3 As String, ByVal mycity As String, ByVal mystate As String)

        id = selID
        Me.empName = myempName
        Me.address1 = myaddress1
        Me.address2 = myaddress2
        Me.address3 = myaddress3
        Me.city = mycity
        Me.state = mystate

    End Sub

    Private Sub ExportToFile(ByVal cryRpt1 As ReportDocument, ByVal fileName As String)

        'Dim pFields As New ParameterFields()
        'Dim sID As New ParameterField()
        'Dim sValID As New ParameterDiscreteValue()

        'Dim sAddressee As New ParameterField()
        'Dim sValAddressee As New ParameterDiscreteValue()

        'Dim sAttension As New ParameterField()
        'Dim sValattension As New ParameterDiscreteValue()

        'Dim sAddress1 As New ParameterField()
        'Dim sValaddress1 As New ParameterDiscreteValue()

        'Dim sAddress2 As New ParameterField()
        'Dim sValaddress2 As New ParameterDiscreteValue()

        'Dim sAddress3 As New ParameterField()
        'Dim sValaddress3 As New ParameterDiscreteValue()


        'Dim rVal As New ParameterRangeValue()

        'Dim ireport As New LodgmentReciept

        'ireport.SetDatabaseLogon("ibs", "vaug")
        'recieptViewer.ReportSource = ireport

        'sID.ParameterFieldName = "@ID_JournalDetail"
        'sValID.Value = id
        'sID.CurrentValues.Add(sValID)
        'pFields.Add(sID)

        'sAddressee.ParameterFieldName = "@Addressee"
        'sValAddressee.Value = addressee
        'sAddressee.CurrentValues.Add(sValAddressee)
        'pFields.Add(sAddressee)

        'sAttension.ParameterFieldName = "@Attension"
        'sValattension.Value = attension
        'sAttension.CurrentValues.Add(sValattension)
        'pFields.Add(sAttension)

        'sAddress1.ParameterFieldName = "@Address1"
        'sValaddress1.Value = address1
        'sAddress1.CurrentValues.Add(sValaddress1)
        'pFields.Add(sAddress1)

        'sAddress2.ParameterFieldName = "@Address2"
        'sValaddress2.Value = address2
        'sAddress2.CurrentValues.Add(sValaddress2)
        'pFields.Add(sAddress2)

        'sAddress3.ParameterFieldName = "@Address3"
        'sValaddress3.Value = address3
        'sAddress3.CurrentValues.Add(sValaddress3)
        'pFields.Add(sAddress3)

        'recieptViewer.ParameterFieldInfo = pFields
        'recieptViewer.ExportReport()
        '  ireport.ExportToDisk(ExportFormatType.PortableDocFormat, "c:\Reciept.pdf")






        Try
            Dim CrExportOptions As ExportOptions
            Dim CrDiskFileDestinationOptions As New _
            DiskFileDestinationOptions()
            Dim CrFormatTypeOptions As New PdfRtfWordFormatOptions()
            'CrDiskFileDestinationOptions.DiskFileName = "C:\LodgmentReciept\" & Me.txtEmployer.Text & ".pdf"
            CrDiskFileDestinationOptions.DiskFileName = fileName
            CrExportOptions = cryRpt.ExportOptions
            With CrExportOptions
                .ExportDestinationType = ExportDestinationType.DiskFile
                .ExportFormatType = ExportFormatType.PortableDocFormat
                .DestinationOptions = CrDiskFileDestinationOptions
                .FormatOptions = CrFormatTypeOptions
            End With
            cryRpt1.Export()
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try










        ''''''''''''''''''''''''''''''''''
        '''''auto sending to printer''''''
        ''''''''''''''''''''''''''''''''''

        'Dim ireport As New LodgmentReciept
        'ireport.SetDatabaseLogon("ibs", "vaug")

        'Dim crParameterDiscreteValue As New ParameterDiscreteValue
        'Dim crParameterFieldDefinitions As ParameterFieldDefinitions
        'Dim crParameterFieldLocation As ParameterFieldDefinition
        'Dim crParameterValues As New ParameterValues
        'ireport.Refresh()

        'crParameterFieldDefinitions = ireport.DataDefinition.ParameterFields
        'crParameterFieldLocation = crParameterFieldDefinitions.Item("@RefundID")
        'crParameterValues = crParameterFieldLocation.CurrentValues
        'crParameterDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue

        'crParameterDiscreteValue.Value = dbtype
        'crParameterValues.Add(crParameterDiscreteValue)
        'crParameterFieldLocation.ApplyCurrentValues(crParameterValues)

        ''''''''''''''''''''''''''''''''''''''''''''''
        ''''''exporting report to PDF Document''''''''
        ''''''''''''''''''''''''''''''''''''''''''''''

        '  ireport.ExportToDisk(ExportFormatType.PortableDocFormat, "c:\tryy.pdf")



        '' '' ''ireport.PrintOptions.PrinterName = ""
        '' '' ''ireport.PrintToPrinter(1, False, 0, 0)




    End Sub

    Private Sub showreport(ByVal id As Integer, ByVal addressee As String, ByVal attension As String, ByVal address1 As String, ByVal address2 As String, ByVal address3 As String)
        Dim pFields As New ParameterFields()

        Dim sID As New ParameterField()
        Dim sValID As New ParameterDiscreteValue()

        Dim sAddressee As New ParameterField()
        Dim sValAddressee As New ParameterDiscreteValue()

        Dim sAttension As New ParameterField()
        Dim sValattension As New ParameterDiscreteValue()

        Dim sAddress1 As New ParameterField()
        Dim sValaddress1 As New ParameterDiscreteValue()

        Dim sAddress2 As New ParameterField()
        Dim sValaddress2 As New ParameterDiscreteValue()

        Dim sAddress3 As New ParameterField()
        Dim sValaddress3 As New ParameterDiscreteValue()


        Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentReciept

        ireport.SetDatabaseLogon("ibs", "vaug")
        recieptViewer.ReportSource = ireport

        sID.ParameterFieldName = "@ID_JournalDetail"
        sValID.Value = id
        sID.CurrentValues.Add(sValID)
        pFields.Add(sID)

        sAddressee.ParameterFieldName = "@Addressee"
        sValAddressee.Value = addressee
        sAddressee.CurrentValues.Add(sValAddressee)
        pFields.Add(sAddressee)

        sAttension.ParameterFieldName = "@Attension"
        sValattension.Value = attension
        sAttension.CurrentValues.Add(sValattension)
        pFields.Add(sAttension)

        sAddress1.ParameterFieldName = "@Address1"
        sValaddress1.Value = address1
        sAddress1.CurrentValues.Add(sValaddress1)
        pFields.Add(sAddress1)

        sAddress2.ParameterFieldName = "@Address2"
        sValaddress2.Value = address2
        sAddress2.CurrentValues.Add(sValaddress2)
        pFields.Add(sAddress2)

        sAddress3.ParameterFieldName = "@Address3"
        sValaddress3.Value = address3
        sAddress3.CurrentValues.Add(sValaddress3)
        pFields.Add(sAddress3)

        recieptViewer.ParameterFieldInfo = pFields

        cryRpt = recieptViewer.ReportSource


    End Sub

    Private Sub frmLodgmentReciept_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.txtEmployer.Text = empName
        Me.txtAddress1.Text = address1
        Me.txtAddress2.Text = address2
        Me.txtAddress3.Text = LTrim(RTrim(address3 & " " & city & " " & state))
        showreport(id, Me.txtAddressee.Text, Me.txtAttension.Text, Me.txtAddress1.Text, Me.txtAddress2.Text, Me.txtAddress3.Text)

    End Sub

    Private Sub btnPreview_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPreview.Click
        If Me.chkOverride.Checked = True Then

            showreport(id, Me.txtAddressee.Text, Me.txtAttension.Text, Me.txtAddress1.Text, Me.txtAddress2.Text, Me.txtAddress3.Text)
        Else
            showreport(id, txtAddressee.Text, Me.txtAttension.Text, address1, address2, address3 & " " & city & " " & state)

        End If



    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmail.Click



        Dim saveFILE As New SaveFileDialog
        saveFILE.InitialDirectory = "c:\"
        saveFILE.Filter = "PDF (*.PDF)|*.PDF"
        saveFILE.FilterIndex = 2
        saveFILE.Title = "Save a Lodgment Reciept File"
        saveFILE.RestoreDirectory = True
        saveFILE.CheckFileExists = False
        saveFILE.ShowDialog()


        ' saveFILE.FileName = Me.txtEmployer.Text & "." & "PDF"
        'MsgBox("" & saveFILE.FileName)
        'MsgBox("" & saveFILE.Filter)

        If saveFILE.FileName <> "" Then
            Dim aryfile As Array = saveFILE.FileName.Split("\")
            Dim i As Integer = 0, strFilePath As String = ""
            Array.Reverse(aryfile)
            fileName = aryfile(0)
            i = aryfile.Length - 1

            Do While i > 0
                If i = aryfile.Length - 1 Then
                    strFilePath = strFilePath + aryfile(i)
                Else
                    strFilePath = strFilePath + "\" + aryfile(i)
                End If
                i = i - 1
            Loop

            fileName = strFilePath & "\" & Me.txtEmployer.Text & ".PDF"

            'Exit Sub

            ExportToFile(cryRpt, fileName)


        End If

        'If saveFILE.ShowDialog() = Windows.Forms.DialogResult.OK Then
        '    TextBox1.Text = OPENFILE.FileName
        'End If





        'Try


        '    Dim txtEmailAddy As String
        '    Dim ary As Array, aryAdd As New ArrayList

        '  ExportToFile(cryRpt)
        '    txtEmailAddy = InputBox("Please Enter Recipients Email Address(es)...", "Lodgment Reciept")
        '    ary = txtEmailAddy.Split(",")

        '    Dim i As Integer = 0
        '    'ary.Length
        '    aryAdd.Clear()

        '    Do While i < ary.Length
        '        aryAdd.Add(ary(i))
        '        i = i + 1
        '    Loop
        '    aryAdd.TrimToSize()
        '    sendMail(aryAdd, LTrim(RTrim(Me.txtEmployer.Text)))
        'Catch ex As Exception
        'End Try


    End Sub

    Public Sub sendMail(ByVal aryAddresses As ArrayList, ByVal fileName As String)
        Dim sb As New StringBuilder
        Try

       
            sb.Append("Dear Sir/Madam")
            sb.Append("<br></br>")

            ' sb.Append("This is a notification for a new pending Lodgment refund request of " & amtoRefund.ToString("NGN###,0##.00") & " for " & clientname.ToString & ", from " & amt.ToString("NGN###,0##.00") & " Lodgment on " & vdate.ToString("MMMM dd, yyyy") & ". Your approval in the system (MasterLodgment.) is of great value.")


            sb.Append("Testing")



            sb.Append("<br></br>")
            sb.Append("Regards")
            sb.Append("<br></br>")


            'sb.Append("<b>Leadway Pensure PFA, your future our passion.</b>")
            sb.Append("Leadway Pensure PFA, your future our passion.")
            sb.Append("<br></br>")



            Dim MyMailMessage As New MailMessage()
            MyMailMessage.From = New MailAddress("<info@leadway-pensure.com>", "Leadway Pensure PFA")

            'MyMailMessage.To.Add("<l-idris@leadway-pensure.com>")
            'MyMailMessage.To.Add("<a-akadiri@leadway-pensure.com>")
            'MyMailMessage.To.Add("<a-adesope@leadway-pensure.com>")
            'MyMailMessage.To.Add("<c-okwor@leadway-pensure.com>")
            'MyMailMessage.Bcc.Add("<o-taiwo@leadway-pensure.com>")
            'MyMailMessage.Bcc.Add("<j-adunola@leadway-pensure.com>")
            'MyMailMessage.Bcc.Add("<p-abiola@leadway-pensure.com>")

            'MyMailMessage.To.Add("<o-oladosu@leadway-pensure.com>")
            'MyMailMessage.CC.Add("<o-oladosu@leadway-pensure.com>")
            'MyMailMessage.CC.Add("<a-adesope@leadway-pensure.com>")
            'MyMailMessage.CC.Add("<a-akadiri@leadway-pensure.com>")
            Dim j As Integer = 0
            Do While j < aryAddresses.Count
                MyMailMessage.To.Add(aryAddresses.Item(j))
                j = j + 1
            Loop




            ' MyMailMessage.CC.Add("<owiats@yahoo.co.uk>")
            MyMailMessage.Subject = "Lodgment Reciept"
            MyMailMessage.Body = sb.ToString
            Dim attachment As String = "c:\LodgmentReciept\" & fileName & ".pdf"
            MyMailMessage.Attachments.Add(New Attachment(attachment))


            'Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString("This is my plain text content, viewable by those clients that don't support html", Nothing, "text/plain")
            'Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString("<img src=cid:companylogo>" & sb.ToString, Nothing, "text/html")
            Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString(sb.ToString & "<img src=cid:companylogo>", Nothing, "text/html")


            Dim logo As New LinkedResource("\\p-midas2\MLive\logo.bmp")
            logo.ContentId = "companylogo"
            htmlView.LinkedResources.Add(logo)


            MyMailMessage.AlternateViews.Add(htmlView)
            ' MyMailMessage.AlternateViews.Add(plainView)

            MyMailMessage.IsBodyHtml = False
            Dim SMPT As New SmtpClient
            SMPT.Host = "172.16.0.25"
            SMPT.Port = 25
            SMPT.UseDefaultCredentials = True
            SMPT.Send(MyMailMessage)
            MsgBox("Sent Successfully")
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub


    Private Sub btnEmail_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEmail.MouseHover

        Me.ToolTip1.SetToolTip(btnEmail, "Save To File")

    End Sub

    Private Sub btnPreview_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPreview.MouseHover

        Me.ToolTip1.SetToolTip(btnPreview, "Save To File")

    End Sub
End Class