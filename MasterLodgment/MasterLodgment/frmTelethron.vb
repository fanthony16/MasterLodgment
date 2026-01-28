Imports System.IO
Imports System.Text
Public Class frmTelethron
    Dim dtDataUpdate As New DataTable, dtComplaints As New DataTable
    Public aryFields As New ArrayList
    Public aryValues As New ArrayList
    Public aryOtherRequests As New ArrayList
    Dim CallID As Integer, visitInfo As String, aryVisitInfo As New ArrayList
    Dim startDate As DateTime

    Private Sub TextBox5_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSurname.TextChanged

    End Sub

    

    Private Sub TextBox13_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchID.TextChanged

    End Sub
    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click

        pickNextRecord()
        startDate = Date.Now

    End Sub

    Private Sub pickNextRecord()
        Me.btnNext.Enabled = False
        Try
            clear()
            getNextData()
            If txtPIN.Text = "" Then
                Me.imgPicture.Image = Nothing
                Exit Sub
            Else
                LoadPicture(Me.txtPIN.Text)
            End If

        Catch ex As Exception

            MsgBox("" & ex.Message, MsgBoxStyle.Information, "Telethron")

        End Try
    End Sub

    Private Sub LoadPicture(ByVal PIN As String)


        Try


            ' Dim cmdSelect As New SqlClient.SqlCommand
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "pencom_standalone"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            Dim cmdSelect = New SqlClient.SqlCommand("select PICTURE_DATA from Employee where member_reg_num ='" & PIN & "'", conn)

            Dim barrImg As Byte() = cmdSelect.ExecuteScalar()
            Dim strfn As String = Convert.ToString(DateTime.Now.ToFileTime())
            Dim fs As IO.FileStream = New IO.FileStream(strfn, FileMode.CreateNew, FileAccess.Write)
            fs.Write(barrImg, 0, barrImg.Length)
            fs.Flush()
            fs.Close()
            imgPicture.Image = Image.FromFile(strfn)



        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Function getCurrentBalance(ByVal PIN As String) As DataTable
        Try

            Dim updateDate As Date = Date.Now
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            command.Connection = conn

            '   command.CommandText = "SELECT top 1 * from MemberInformationView txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN,txtUsername,txtpassword,txtIDNo,isnull(txtSurname,'')as Surname,isnull(txtFirstname,'') as FirstName,isnull(txtOtherNames,'') as OtherNames,dteDOB,txtstateoforigin,txtlga,txtcellphone,txtclientname FROM MemberInformationView where txtIDNo = '" & pin & "'"


            command.CommandText = "select (select dbo.fn_ReturnValue((select  pkimemberID from enpower.dbo.memberinformationview where txtidno = '" & PIN & "' and fkiclientparentid = 2), (select  max(dteDate) from tblunitprices))) as CurrentValue,(select  max(dteDate) from tblunitprices) as LastPriceDate"


            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "CurrentValue")
            dtUser = dsUser.Tables("CurrentValue")

            ' Me.txtBalance.Text = dtUser.Rows(0).Item("CurrentValue")

            conn.Close()
            Return dtUser
        Catch ex As Exception
            MsgBox("Error Occurred.." & ex.Message)


        Finally


        End Try

    End Function
    Public Sub getNextData()
        Try

            Dim updateDate As Date = Date.Now
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_Midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            command.Connection = conn
            '  Dim tr As SqlClient.SqlTransaction = conn.BeginTransaction(IsolationLevel.RepeatableRead, "test")


            command.CommandText = "SELECT top 1 b.txtidno ,txtsurname,txtfirstname,txtothernames,txtresidaddr1,txtresidaddr2,txtresidaddr3,txtcellphone,txtlga,txtstateoforigin,txtsex,txttitle,txtclientname,txtpostaladdr1,txtpostaladdr2,txtpostaladdr3,dtefirstemployment as [Date of Employment],txtemailaddress,dtedob,txtResidCity,txtResidCode,txtPostalCity,txtPostalCode,b.txtExtension from MemberInformationView a ,RiskCo.dbo.tblpins b where a.txtIDNo = b.txtIDNo and isnull(b.Status,0) not in (4,6,7) and isnull(DelayRecord,0) = 0 "


            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "MemberInformationView")
            dtUser = dsUser.Tables("MemberInformationView")


            lockRecord(dtUser.Rows(0).Item("txtidno"), 7)


            Me.txtPIN.Text = dtUser.Rows(0).Item("txtidno").ToString
            Me.txtSurname.Text = dtUser.Rows(0).Item("txtsurname").ToString
            Me.txtfirstName.Text = dtUser.Rows(0).Item("txtfirstname").ToString
            Me.txtOtherNames.Text = dtUser.Rows(0).Item("txtothernames").ToString
            Me.txtHomeAddress1.Text = dtUser.Rows(0).Item("txtresidaddr1").ToString
            Me.txtHomeAddress2.Text = dtUser.Rows(0).Item("txtresidaddr2").ToString
            Me.txtHomeAddress3.Text = dtUser.Rows(0).Item("txtresidaddr3").ToString

            Me.txtLGAHome.Text = getLGA(dtUser.Rows(0).Item("txtResidCity").ToString)
            Me.txtStateHome.Text = getState(dtUser.Rows(0).Item("txtResidCode").ToString)

            txtTelephone.Text = dtUser.Rows(0).Item("txtcellphone").ToString
            'txtTelephone.Text = dtUser.Rows(0).Item("txtExtension").ToString


            Me.txtLGA.Text = getLGA(dtUser.Rows(0).Item("txtlga").ToString)
            Me.txtState.Text = getState(dtUser.Rows(0).Item("txtstateoforigin").ToString)



            Me.txtSex.Text = dtUser.Rows(0).Item("txtsex").ToString
            Me.txtTitle.Text = dtUser.Rows(0).Item("txttitle").ToString
            Me.txtEmpName.Text = dtUser.Rows(0).Item("txtclientname").ToString
            Me.txtEmailAddress.Text = dtUser.Rows(0).Item("txtemailaddress").ToString
            Me.txtEmpAddress1.Text = dtUser.Rows(0).Item("txtpostaladdr1").ToString
            Me.txtEmpAddress2.Text = dtUser.Rows(0).Item("txtpostaladdr2").ToString
            Me.txtEmpAddress3.Text = dtUser.Rows(0).Item("txtpostaladdr3").ToString
            Me.txtLGAEmp.Text = getLGA(dtUser.Rows(0).Item("txtPostalCity").ToString)
            Me.txtStateEmp.Text = getState(dtUser.Rows(0).Item("txtPostalCode").ToString)



            Me.txtdteDOE.Text = dtUser.Rows(0).Item("Date of Employment").ToString
            Me.txtdteDOB.Text = dtUser.Rows(0).Item("dtedob").ToString

            Me.txtBalance.Text = getCurrentBalance(Me.txtPIN.Text).Rows(0).Item("CurrentValue").ToString

            '  tr.Commit()
            conn.Close()

            lblFullName.Text = dtUser.Rows(0).Item("txttitle").ToString & "." & dtUser.Rows(0).Item("txtsurname").ToString

            lblFullName2.Text = dtUser.Rows(0).Item("txttitle").ToString & "." & dtUser.Rows(0).Item("txtsurname").ToString

            Me.lblAgent.Text = UFullName

            Me.txtBalance.Text = getCurrentBalance(Me.txtPIN.Text).Rows(0).Item("CurrentValue").ToString




        Catch ex As Exception
            MsgBox("Error Occurred.." & ex.Message)
            Exit Sub

        Finally


        End Try

    End Sub
    Private Sub clear()

        aryVisitInfo.Clear()
        getCallBackList()
        Me.cbLocationState.SelectedIndex = -1
        Me.chkDelay.Checked = False
        Me.cbComplaints.Text = ""
        Me.cbComplaints.SelectedIndex = -1
        Me.chkDelay.Checked = False
        Me.rdDrop.Checked = False
        Me.rdInvalid.Checked = False
        Me.rdOff.Checked = False
        Me.rdOut.Checked = False
        Me.rdValid.Checked = False
        Me.rdBusy.Checked = False

        txtBalance.Text = ""
        lblFullName.Text = ""
        lblFullName2.Text = ""
        Me.cbOtherComments.SelectedIndex = -1
        txtEmpAddress2.Text = ""
        Me.txtPIN.Text = ""
        Me.txtSurname.Text = ""
        Me.txtfirstName.Text = ""
        Me.txtOtherNames.Text = ""
        Me.txtHomeAddress1.Text = ""

        txtTelephone.Text = ""

        Me.txtLGA.Text = ""
        Me.txtState.Text = ""
        Me.txtSex.Text = ""
        Me.txtTitle.Text = ""
        Me.txtEmpName.Text = ""
        Me.txtEmailAddress.Text = ""
        Me.txtEmpAddress1.Text = ""

        Me.txtdteDOE.Text = Now.Date
        Me.txtdteDOB.Text = Now.Date
        Me.imgPicture.Image = Nothing
        Me.chkVisitMe.Checked = False
        Me.chkSearchID.Checked = False
        Me.chkDataUpdate.Checked = False
        Me.chkCallBack.Checked = False
        Me.rdDrop.Checked = False
        Me.rdInvalid.Checked = False
        Me.rdOff.Checked = False
        Me.rdOut.Checked = False
        Me.rdValid.Checked = False
        cbOtherComments.Text = ""
        Me.lstComments.Items.Clear()
        Me.lstComplaints.Items.Clear()
        Me.aryFields.Clear()
        Me.aryValues.Clear()
        Me.aryOtherRequests.Clear()


    End Sub
    Private Sub lockRecord(ByVal PIN As String, ByVal status As Integer)

        Try


            Dim updateDate As Date = Date.Now
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "RiskCo"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            ' Dim trr As SqlClient.SqlTransaction = conn.BeginTransaction(IsolationLevel.RepeatableRead, "test")

            Dim myComu As New SqlClient.SqlCommand

            myComu.CommandText = "update RiskCo.dbo.tblpins set status = '" & status & "' where txtIDno = '" & PIN & "'"
            myComu.CommandType = CommandType.Text
            myComu.Connection = conn
            myComu.ExecuteNonQuery()
            'trr.Commit()
            conn.Close()

        Catch ex As Exception

        End Try


    End Sub

    Private Sub sendEmail(ByVal CallID As Integer, ByVal visitMe As ArrayList)
        Dim sb As New StringBuilder
        Dim updateDate As Date = Date.Now
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        command.Connection = conn

        command.CommandText = "select a.FieldRequest,a.FieldData ,Address1 ,Address2 ,Address3 ,LGA ,State ,AgentName, b.txtidno  from RiskCo.dbo.tblCallDataUpdateRequest a, RiskCo.dbo.tblCallHistory b where Call_ID = fkiCallID and fkiCallID =  '" & CallID & "' and DataUpdate = 1 "


        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "DataUpdate")
        dtUser = dsUser.Tables("DataUpdate")




        dtDataUpdate = dtUser
        dtUser = Nothing

        command.CommandText = "select a.*,AgentName  from RiskCo.dbo.tblComplaints a, RiskCo.dbo.tblCallHistory b where Call_ID = fkiCallID and fkiCallID = '" & CallID & "'"
        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "Complaints")
        dtUser = dsUser.Tables("Complaints")


        conn.Close()


        Me.dtComplaints = dtUser

        If dtComplaints.Rows.Count > 0 Or dtDataUpdate.Rows.Count > 0 Or visitMe.Count > 0 Or aryOtherRequests.Count > 0 Then

            Dim pushmail As New eMailPushTelethon
            pushmail.sendMail(dtComplaints, dtDataUpdate, aryOtherRequests, visitMe, Me.lblUserName.Text, Me.txtPIN.Text)


        Else

            Exit Sub

        End If





    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            Dim updateDate As Date = Date.Now
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command.Connection = conn
            command.CommandText = "SELECT top 1 b.txtidno ,txtsurname,txtfirstname,txtothernames,txtresidaddr1,txtresidaddr2,txtresidaddr3,txtcellphone,txtlga,txtstateoforigin,txtsex,txttitle,txtclientname,txtpostaladdr1,txtpostaladdr2,txtpostaladdr3,dtefirstemployment as [Date of Employment],txtemailaddress,dtedob from MemberInformationView a ,RiskCo.dbo.tblpins b where a.txtIDNo = b.txtIDNo and  b.txtIDNo = '" & Me.txtSearchID.Text.Trim & "'"


            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "MemberInformationView")
            dtUser = dsUser.Tables("MemberInformationView")

            Me.txtPIN.Text = dtUser.Rows(0).Item("txtidno").ToString
            Me.txtSurname.Text = dtUser.Rows(0).Item("txtsurname").ToString
            Me.txtfirstName.Text = dtUser.Rows(0).Item("txtfirstname").ToString
            Me.txtOtherNames.Text = dtUser.Rows(0).Item("txtothernames").ToString
            Me.txtHomeAddress1.Text = dtUser.Rows(0).Item("txtresidaddr1").ToString & " " & dtUser.Rows(0).Item("txtresidaddr2").ToString & "" & dtUser.Rows(0).Item("txtresidaddr3").ToString

            txtTelephone.Text = dtUser.Rows(0).Item("txtcellphone").ToString

            Me.txtLGA.Text = dtUser.Rows(0).Item("txtlga").ToString
            Me.txtState.Text = dtUser.Rows(0).Item("txtstateoforigin").ToString
            Me.txtSex.Text = dtUser.Rows(0).Item("txtsex").ToString
            Me.txtTitle.Text = dtUser.Rows(0).Item("txttitle").ToString
            Me.txtEmpName.Text = dtUser.Rows(0).Item("txtclientname").ToString
            Me.txtEmailAddress.Text = dtUser.Rows(0).Item("txtemailaddress").ToString
            Me.txtEmpAddress1.Text = dtUser.Rows(0).Item("txtpostaladdr1").ToString & " " & dtUser.Rows(0).Item("txtpostaladdr2").ToString & "" & dtUser.Rows(0).Item("txtpostaladdr3").ToString

            Me.txtdteDOE.Text = dtUser.Rows(0).Item("Date of Employment").ToString
            Me.txtdteDOB.Text = dtUser.Rows(0).Item("dtedob").ToString

            Me.txtBalance.Text = getCurrentBalance(Me.txtPIN.Text).Rows(0).Item("CurrentValue").ToString

            conn.Close()

            lockRecord(dtUser.Rows(0).Item("txtidno"), 7)


        Catch ex As Exception
            MsgBox("Error Occurred.." & ex.Message)
            Exit Sub

        Finally


        End Try


        LoadPicture(Me.txtSearchID.Text)

    End Sub

    Private Sub btnComplaintAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnComplaintAdd.Click

        If txtComplaints.Text = "" And Me.cbComplaints.Text = "" Then
            Exit Sub


        ElseIf txtComplaints.Text <> "" Then
            Me.lstComplaints.Items.Add(UCase((LTrim(RTrim(Me.txtComplaints.Text))).Replace("'", "")))
            Me.txtComplaints.Text = ""
            Me.cbComplaints.Text = ""

        ElseIf Me.cbComplaints.Text <> "" And Me.cbComplaints.Text <> "Others" Then
            Me.lstComplaints.Items.Add(UCase((LTrim(RTrim(Me.cbComplaints.Text))).Replace("'", "")))
            Me.cbComplaints.Text = ""
            Me.txtComplaints.Text = ""

        End If

    End Sub

    Private Sub btnCommentAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentAdd.Click



        If txtComments.Text = "" Then
            Exit Sub
        Else
            Me.lstComments.Items.Add(UCase((LTrim(RTrim(Me.txtComments.Text))).Replace("'", "")))
            Me.txtComments.Text = ""
        End If

    End Sub

    Private Sub btnComplaintRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnComplaintRemove.Click

        Me.lstComplaints.Items.Remove(lstComplaints.SelectedItem)

    End Sub


    Private Sub btnCommentRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCommentRemove.Click

        Me.lstComments.Items.Remove(lstComments.SelectedItem)

    End Sub

    Private Sub btnProcessed_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcessed.Click

        ' MsgBox("" & Me.aryFields.Count & " : " & Me.aryValues.Count)
        Dim calStatus As Integer = 0, cCallBack As Integer = 0, cVistMe As Integer = 0, cDataUpdate As Integer = 0, cDelay As Integer = 0

        If Me.txtPIN.Text = "" Then

            MsgBox("No Record to Process", MsgBoxStyle.Information, "Telethron")
            Exit Sub

        Else

        End If

        If Me.rdDrop.Checked = False And Me.rdInvalid.Checked = False And Me.rdOff.Checked = False And Me.rdOut.Checked = False And Me.rdBusy.Checked = False And Me.rdValid.Checked = False Then

            MsgBox("Please select a Call Status", MsgBoxStyle.Information, "Telethron")
            Exit Sub
        ElseIf Me.cbOtherComments.Text = "" Then

            MsgBox("One of other comments is required", MsgBoxStyle.Information, "Telethron")
            Exit Sub

        End If



       


        If Me.cbOtherComments.Text <> "" And Me.rdDrop.Checked = True Or Me.rdInvalid.Checked = True Or Me.rdOff.Checked = True Or Me.rdOut.Checked = True Or Me.rdBusy.Checked = True Then


            If Me.rdDrop.Checked = True Then
                calStatus = 1
            ElseIf Me.rdOut.Checked = True Then
                calStatus = 2

            ElseIf Me.rdOff.Checked = True Then
                calStatus = 3

            ElseIf Me.rdInvalid.Checked = True Then
                calStatus = 4
            ElseIf Me.rdBusy.Checked = True Then
                calStatus = 5
            ElseIf Me.rdValid.Checked = True Then
                calStatus = 6
            End If

            If Me.chkCallBack.Checked = True Then
                cCallBack = 1
            End If

            If Me.chkDataUpdate.Checked = True Then
                cDataUpdate = 1
            End If

            If Me.chkVisitMe.Checked Then
                cVistMe = 1
            End If

            If Me.chkDelay.Checked Then
                cDelay = 1
            End If



            process(calStatus, Me.txtPIN.Text, cCallBack, cVistMe, cDataUpdate, Me.cbOtherComments.Text, "", cDelay)
            '   MsgBox("Please insert either comment or complaints from the customer", MsgBoxStyle.Information, "Telethon")
            Exit Sub
        Else
        End If














        If Me.lstComplaints.Items.Count > 0 Or Me.lstComments.Items.Count > 0 And Me.rdValid.Checked = True Then


            If Me.cbLocationState.Text = "" Then
                MsgBox("Please Select the Location Of the Customer", MsgBoxStyle.Information, "Telethon")
                Exit Sub
            Else
            End If



            If MsgBox("Are you sure of the complaints or comments from the customer ?", vbYesNo + vbInformation, "Pensure") = vbYes Then


                If Me.rdDrop.Checked = True Then
                    calStatus = 1
                ElseIf Me.rdOut.Checked = True Then
                    calStatus = 2

                ElseIf Me.rdOff.Checked = True Then
                    calStatus = 3

                ElseIf Me.rdInvalid.Checked = True Then
                    calStatus = 4
                ElseIf Me.rdBusy.Checked = True Then
                    calStatus = 5
                ElseIf Me.rdValid.Checked = True Then
                    calStatus = 6
                End If

                If Me.chkCallBack.Checked = True Then
                    cCallBack = 1
                End If

                If Me.chkDataUpdate.Checked = True Then
                    cDataUpdate = 1
                End If

                If Me.chkVisitMe.Checked Then
                    cVistMe = 1
                End If

                If Me.chkDelay.Checked Then
                    cDelay = 1
                End If

                process(calStatus, Me.txtPIN.Text, cCallBack, cVistMe, cDataUpdate, Me.cbOtherComments.Text, Me.cbLocationState.Text, cDelay)

            Else

            End If


        Else
            MsgBox("Please insert either comment or complaints from the customer", MsgBoxStyle.Information, "Telethon")
            Exit Sub

        End If




    End Sub
    Private Function getNextID() As Integer

        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim txt As String = ""
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()
        command.Connection = conn
        command.CommandText = "getNextCallID"
        command.CommandType = CommandType.StoredProcedure
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "CallID")
        dtUser = dsUser.Tables("CallID")

        Return dtUser.Rows(0).Item(0)

    End Function

    Private Sub process(ByVal cStatus As Integer, ByVal cPIN As String, ByVal CallBack As Integer, ByVal visitMe As Integer, ByVal UData As Integer, ByVal cComments As String, ByVal cLocation As String, ByVal cDelay As Integer)


        ' CallID = getNextID()
        Dim updateDate As Date = Date.Now

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim txt As String = ""
            db.DatabaseName = "RiskCo"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command.Connection = conn



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("tele_Process_call", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            myCommand.Parameters("@Status").Value = cStatus


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@CallBack", SqlDbType.Int))
            myCommand.Parameters("@CallBack").Value = CallBack

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@VisitMe", SqlDbType.Int))
            myCommand.Parameters("@VisitMe").Value = visitMe


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtIDno", SqlDbType.VarChar, 250))
            myCommand.Parameters("@txtIDno").Value = cPIN

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UDate", SqlDbType.Int))
            myCommand.Parameters("@UDate").Value = UData

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar, 250))
            myCommand.Parameters("@User").Value = lblUserName.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Location", SqlDbType.VarChar, 250))
            myCommand.Parameters("@Location").Value = cLocation

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Delay", SqlDbType.Int))
            myCommand.Parameters("@Delay").Value = cDelay

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@OtherComments", SqlDbType.VarChar, 250))
            myCommand.Parameters("@OtherComments").Value = cComments

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Startime", SqlDbType.DateTime))
            myCommand.Parameters("@Startime").Value = startDate



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "newCall")
            dtUser = dsUser.Tables("newCall")
            ''SaveData = dtUser

            Me.lblCallID.Text = dtUser.Rows(0).Item(0)

            'txt = "update RiskCo.dbo.tblPINs set Status = '" & cStatus & "' , CallMeBack = '" & CallBack & "',VisitMe ='" & visitMe & "',DataUpdate ='" & UData & "' where txtIDNo = '" & cPIN & "'"

            'command.CommandText = txt
            'command.CommandType = CommandType.Text
            'command.ExecuteNonQuery()


            'txt = " INSERT INTO [RiskCo].[dbo].[tblCallHistory] ([AgentName],[CallDate],[CallStatus],[CallMeBack],[VisitMe],[DataUpdate],[txtIDno],[Comments],[Location])            VALUES('" & UName & "','" & updateDate & "' ,'" & cStatus & "','" & CallBack & "','" & visitMe & "','" & UData & "','" & cPIN & "','" & cComments & "','" & cLocation & "')"
            'command.CommandText = txt
            'command.CommandType = CommandType.Text
            'command.ExecuteNonQuery()






            Dim i As Integer = 0
            Dim complaints As String
            Do While i < Me.lstComplaints.Items.Count

                ' Dim conseCode As Integer = getNextConsequenceCode()
                complaints = Me.lstComplaints.Items(i).ToString
                complaints = complaints.Replace("'", "")
                command.CommandText = "insert into [RiskCo].[dbo].tblComplaints (txtIDno,Description,fkiCallID) values ('" & cPIN & "','" & complaints & "','" & lblCallID.Text & "') "

                command.CommandType = CommandType.Text
                command.Connection = conn
                command.ExecuteNonQuery()
                i = i + 1

            Loop



            i = 0
            Dim comments As String
            Do While i < Me.lstComments.Items.Count


                comments = Me.lstComments.Items(i).ToString
                comments = comments.Replace("'", "")
                command.CommandText = "insert into [RiskCo].[dbo].tblComments (txtIDno,Description,fkiCallID) values ('" & cPIN & "','" & comments & "','" & lblCallID.Text & "') "
                command.CommandType = CommandType.Text
                command.Connection = conn
                command.ExecuteNonQuery()
                i = i + 1

            Loop


            i = 0
            Dim field As String = ""
            Dim value As String = ""
            Dim val() As String


            ''''inserting data change request

            Do While i < Me.aryFields.Count


                field = Me.aryFields(i).ToString
                value = Me.aryValues(i).ToString

                If value.Contains("|") = True Then
                    val = value.Split("|")

                    command.CommandText = "insert into [RiskCo].[dbo].tblCallDataUpdateRequest (txtIDno,FieldRequest,fkiCallID,Address1,Address2,Address3,LGA,State) values ('" & cPIN & "','" & field & "','" & lblCallID.Text & "','" & val(0) & "','" & val(1) & "','" & val(2) & "','" & val(3) & "','" & val(4) & "') "

                ElseIf value.Contains("|") = False Then

                    command.CommandText = "insert into [RiskCo].[dbo].tblCallDataUpdateRequest (txtIDno,FieldRequest,FieldData,fkiCallID) values ('" & cPIN & "','" & field & "','" & value & "','" & lblCallID.Text & "') "

                End If


                command.CommandType = CommandType.Text
                command.Connection = conn
                command.ExecuteNonQuery()
                i = i + 1

            Loop







            i = 0
            Dim requests As String = ""
            Do While i < Me.aryOtherRequests.Count

                requests = Me.aryOtherRequests(i).ToString
                requests = requests.Replace("'", "")
                command.CommandText = "insert into [RiskCo].[dbo].tblRequests (txtIDno,Description,fkiCallID) values ('" & cPIN & "','" & requests & "','" & lblCallID.Text & "') "
                command.CommandType = CommandType.Text
                command.Connection = conn
                command.ExecuteNonQuery()
                i = i + 1

            Loop








            conn.Close()
            If Me.chkVisitMe.Checked = True Then
                aryVisitInfo.Clear()
                aryVisitInfo.Add(visitInfo)
                'visitInfo As String

            End If

            sendEmail(lblCallID.Text, aryVisitInfo)

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

        MsgBox("Call Processed Successful", MsgBoxStyle.Information)

        clear()

        Me.btnNext.Enabled = True



    End Sub


    Private Sub getCallBackList()

        Dim conn As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        Try
            cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "select AgentName,txtIDno,CallDate ,* from  dbo.tblCallHistory a where CallMeBack = 1 and (select COUNT(*) from tblCallHistory b, tblPINs a where b.txtIDno = a.txtIDno and CallMeBack = 0 and CallStatus = 6 ) = 0"


            cmdUser.CommandText = "select AgentName as [Agent Name],b.txtIDno as PencomPIN,CallDate as [Call Date]  from  dbo.tblCallHistory a, tblpins b where a.txtidno = b.txtidno and b.CallMeBack = 1 and a.AgentName = '" & Me.lblUserName.Text & "'"

            cmdUser.CommandType = CommandType.Text

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "teleCallBack")
            dtUser = dsUser.Tables("teleCallBack")
            ' Me.lblComplaints.Text = dtUser.Rows(0).Item(2)
            gridCallBack.SetDataBinding(dsUser, "teleCallBack")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "telethonReport"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "AgentName"
                .HeaderText = "Agent Name"
                .Width = 100
            End With

            With aCol1
                .MappingName = "txtIDno"
                .HeaderText = "Pencom PIN"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "CallDate"
                .HeaderText = "Call Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridCallBack.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridCallBack.TableStyles.Add(aGridTableStyle)


            Else

            End If




        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub


    Private Sub frmTelethron_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        populateState()
        Me.lblUserName.Text = UName

       
    End Sub

    
    
    Private Sub chkDataUpdate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDataUpdate.CheckedChanged

        If Me.chkDataUpdate.Checked = True And Me.txtPIN.Text <> "" Then

            Dim data As New frmTelethronDataCapture
            data.ShowDialog()
            Me.Show()

            Me.aryFields = data.aryFields
            Me.aryValues = data.aryValues
            Me.aryOtherRequests = data.aryOtherRequests

        Else

        End If

    End Sub
    Private Sub populateState()


      

        Dim i As Integer = 0
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower_Midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()



        Me.cbLocationState.Items.Clear()
        Try
            command = conn.CreateCommand

            command.CommandText = "SELECT SYMBOL,NAME FROM prgstate order by NAME"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")


            'For i = 0 To dtUser.Rows.Count - 1
            '    dcLGA.DataSource = dtUser
            '    dcLGA.DisplayMember = "NAME"
            '    dcLGA.ValueMember = "LgaCode"
            '    dcLGA.SelectedIndex = -1
            'Next



            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLocationState.Items.Add(dtUser.Rows(i).Item("NAME"))
            Next



        Catch ex As Exception
            'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub btnSkip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSkip.Click
        Dim curPIN As String = RTrim(LTrim(Me.txtPIN.Text))

        pickNextRecord()
        startDate = Date.Now
        lockRecord(RTrim(LTrim(curPIN)), 0)


    End Sub

   
    Private Sub cbComplaints_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbComplaints.SelectedIndexChanged

        If cbComplaints.Text = "Others" Then

            Me.txtComplaints.Enabled = True

        Else
            Me.txtComplaints.Text = ""
            Me.txtComplaints.Enabled = False

        End If

    End Sub

   

    Private Sub Label33_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label33.Click

    End Sub

    Private Sub Label32_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label32.Click

    End Sub

    Private Sub chkVisitMe_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkVisitMe.CheckedChanged

        If Me.chkVisitMe.Checked = True Then

            visitInfo = InputBox("Enter Batch Ref", "Reversal Data Generator", "")
            MsgBox("" & visitInfo)

        ElseIf Me.chkVisitMe.Checked = False Then
            visitInfo = ""

            Exit Sub
        End If

    End Sub

    Private Sub chkDelay_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDelay.CheckedChanged

    End Sub
End Class