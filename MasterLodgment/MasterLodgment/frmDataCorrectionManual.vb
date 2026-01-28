Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class frmDataCorrectionManual
    Dim selected As String, errorDescription As String, partPIN As String
    Dim manualPIN As String = ""
    Dim partValidationQuestion As Integer = 0
    Dim startDate As Date
    Dim skippedPIN As New ArrayList
    Dim myexecemptionlist As String = ""
    ' Public UName As String
    Private Function getScript() As String
        Dim sb As New StringBuilder

        sb.Append("<br></br>")
        sb.Append("<Font><b>Good morning/Good Afternoon </b></Font>")
        sb.Append("<br>I am calling from Leadway Pensure PFA. Am I speaking with Mr/Mrs...</br>")
        sb.Append("<b>I am calling to update your information on our database, we would be grateful if you could provide us with the missing information But before we proceed I would like to ask you a few security questions to confirm your identity</b>")
        sb.Append("<br></br>")
        sb.Append("<br></br>")

        sb.Append("Thank for the information provided. I will now proceed with asking you for the missing information.")
        sb.Append("<br></br>")
        sb.Append("<br>May I have your...</br>")
        sb.Append("Thank you for your time. Have a pleasant day.")
        sb.Append("<br></br>")
        sb.Append("<br></br>")
        sb.Append("If this lodgement does not belong to your organization or you feel this message is wrongly addressed to you, kindly response by e-mail or contact our customer service desk on 012800-800.")
        sb.Append("<br></br>")
        sb.Append("<br></br>")

        Return sb.ToString

    End Function
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Me.Label1.Text = getScript()
        'MsgBox("" & getScript())

        '  Exit Sub



        gridquestion.Enabled = False
        DataGrid1.Enabled = False
        populateState()
        ' populateStateList()
        populateClients()
        With Me.dcSalaryStructure
            .Items.Add("CONUASS")
            .Items.Add("CONTISS")
            .Items.Add("HAPSS")
            .Items.Add("HAPOSS")
            .Items.Add("ARM/MWO")
            .Items.Add("ML/HAFFS")
            .Items.Add("NIPC")
            .Items.Add("NIC")
            .Items.Add("HAPASS")
            .Items.Add("CONPPSS")
            .Items.Add("CONPASS")
            .Items.Add("SAL2")
            .Items.Add("DMO")
            .Items.Add("CONHESS")
            .Items.Add("CONMASS")
            .Items.Add("POLSS")
            .Items.Add("UASS")
            .Items.Add("HATISS")
            .Items.Add("ARMSS")
            .Items.Add("ARM/WO")
            .Items.Add("SSGT/PO")
            .Items.Add("SGT/LS")
            .Items.Add("CPL/AB")
            .Items.Add("HPLCSS")
            .Items.Add("AWO/NWO")
            .Items.Add("HAPMSS")
            .Items.Add("HSSA")
            .Items.Add("LCPS")
            .Items.Add("POAM")
        End With

    End Sub
    Private Sub SkipRecord()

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
        skippedPIN.TrimToSize()
        command.Connection = conn

        command.CommandTimeout = 2000

        ' command.CommandText = "SELECT MEMBER_REG_NUM,COLUMN_ERROR as REQUIRED_DATA,txtNewValue as UPDATED_VALUE FROM PencomErrorDataModified where  MEMBER_REG_NUM = (SELECT top 1 MEMBER_REG_NUM FROM PencomErrorDataModified a, tblpeople b where isnull(fetchStatus,'') = '' and isnull(txtNewValue,'') = '' and a.MEMBER_REG_NUM = b.txtidno and len(isnull(b.txtcellphone,'')) > 6 and isnull(txtNewValue,'') = '' and a.MEMBER_REG_NUM not in (" & myexecemptionlist & ")) and isnull(txtNewValue,'') = '' "

        command.CommandText = "SELECT priority,MEMBER_REG_NUM,COLUMN_ERROR as REQUIRED_DATA,txtNewValue as UPDATED_VALUE FROM PencomErrorDataModified where  MEMBER_REG_NUM = (SELECT top 1 MEMBER_REG_NUM FROM PencomErrorDataModified a, tblpeople b where isnull(fetchStatus,'') = '' and a.MEMBER_REG_NUM = b.txtidno and len(isnull(b.txtcellphone,'')) > 6 and a.MEMBER_REG_NUM not in (" & myexecemptionlist & ") order by priority desc) order by 1 desc "

        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "PencomErrorDataModified")
        dtUser = dsUser.Tables("PencomErrorDataModified")



        DataGrid1.SetDataBinding(dsUser, "PencomErrorDataModified")
        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "PencomErrorDataModified"


        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "REQUIRED_DATA"
            .HeaderText = "Required Data"
            .Width = 250
            .ReadOnly = True
        End With
        With aCol1
            .MappingName = "UPDATED_VALUE"
            .HeaderText = "Updated Value"
            .Width = 250
            .ReadOnly = True

        End With

        With aGridTableStyle.GridColumnStyles
            .Add(aCol0)
            .Add(aCol1)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If DataGrid1.TableStyles.Count <= 0 Then
            aGridTableStyle.AlternatingBackColor = Color.LightGray
            DataGrid1.TableStyles.Add(aGridTableStyle)
        Else
        End If




        'command = Nothing
        'Mmmmmm
        ' conn.Open()
        command = New SqlClient.SqlCommand
        command.Connection = conn
        command.CommandText = "UPDATE PencomErrorDataModified set fetchStatus = '' where  MEMBER_REG_NUM = '" & memberPIN & "' and fetchStatus = 'L' and blnValidated = '0' and isnull(txtNewValue,'') =''  "
        command.CommandType = CommandType.Text
        command.ExecuteNonQuery()


        memberPIN = dtUser.Rows(0).Item("MEMBER_REG_NUM")


        command = New SqlClient.SqlCommand
        command.Connection = conn
        command.CommandText = "UPDATE PencomErrorDataModified set fetchStatus = 'L' where  MEMBER_REG_NUM = '" & memberPIN & "' and isnull(txtNewValue,'') = '' and blnValidated = 0"
        command.CommandType = CommandType.Text
        command.ExecuteNonQuery()

        conn.Close()

        conn.Close()

        Me.lblFullName.Text = getPartFullName(memberPIN)



    End Sub

    Private Sub fetchNext()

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
        ' before modification 11/10/2011
        ' command.CommandText = "SELECT MEMBER_REG_NUM,COLUMN_ERROR as REQUIRED_DATA,txtNewValue as UPDATED_VALUE FROM PencomErrorDataModified where  MEMBER_REG_NUM = (SELECT top 1 MEMBER_REG_NUM FROM PencomErrorDataModified a, tblpeople b where isnull(fetchStatus,'') = '' and isnull(txtNewValue,'') = '' and a.MEMBER_REG_NUM = b.txtidno and len(isnull(b.txtcellphone,'')) > 6) and isnull(txtNewValue,'') = '' "


        command.CommandText = "SELECT priority,blnMandatory,MEMBER_REG_NUM,COLUMN_ERROR as REQUIRED_DATA,txtNewValue as UPDATED_VALUE FROM PencomErrorDataModified where  MEMBER_REG_NUM = (SELECT top 1 MEMBER_REG_NUM FROM PencomErrorDataModified a, tblpeople b where isnull(fetchStatus,'') = '' and a.MEMBER_REG_NUM = b.txtidno and len(isnull(b.txtcellphone,'')) > 6 order by priority desc) order by 1 desc"


        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "PencomErrorDataModified")
        dtUser = dsUser.Tables("PencomErrorDataModified")

        memberPIN = dtUser.Rows(0).Item("MEMBER_REG_NUM")

        DataGrid1.SetDataBinding(dsUser, "PencomErrorDataModified")
        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "PencomErrorDataModified"


        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "REQUIRED_DATA"
            .HeaderText = "Required Data"
            .Width = 250
            .ReadOnly = True
        End With
        With aCol1
            .MappingName = "UPDATED_VALUE"
            .HeaderText = "Updated Value"
            .Width = 250
            .ReadOnly = True
        End With



        With aGridTableStyle.GridColumnStyles
            .Add(aCol0)
            .Add(aCol1)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If DataGrid1.TableStyles.Count <= 0 Then
            aGridTableStyle.AlternatingBackColor = Color.LightGray
            DataGrid1.TableStyles.Add(aGridTableStyle)
        Else
        End If


        command = New SqlClient.SqlCommand
        command.Connection = conn
        command.CommandText = "UPDATE PencomErrorDataModified set fetchStatus = 'L' where  MEMBER_REG_NUM = '" & memberPIN & "' and isnull(txtNewValue,'') = '' and blnValidated = 0 "
        command.CommandType = CommandType.Text
        command.ExecuteNonQuery()



        conn.Close()
        Me.lblFullName.Text = getPartFullName(memberPIN)



    End Sub

    Private Sub populateStateList()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dttUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        Me.dcState.Items.Clear()

        Try
            command = conn.CreateCommand
            command.CommandText = "SELECT SYMBOL,NAME FROM prgstate order by NAME"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dttUser = dsUser.Tables("prgstate")
            For i = 0 To dttUser.Rows.Count - 1

                dcState.DataSource = dttUser
                dcState.DisplayMember = "NAME"
                dcState.ValueMember = "SYMBOL"
                '   dcState.SelectedIndex = -1

            Next
        Catch ex As Exception
            '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()





    End Sub





    Private Sub populateClients()

        Dim i As Integer = 0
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

        Me.dcClient.Items.Clear()
        Try
            command = conn.CreateCommand
            command.CommandText = "select txtclientname,txtsubplanid from tblclients order by txtclientname"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                dcClient.DataSource = dtUser
                dcClient.DisplayMember = "txtclientname"
                dcClient.ValueMember = "txtsubplanid"
                dcClient.SelectedIndex = -1
            Next
        Catch ex As Exception
            '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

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

        Me.dcState.Items.Clear()
        Try
            command = conn.CreateCommand
            command.CommandText = "SELECT SYMBOL,NAME FROM prgstate order by NAME"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")

            'For i = 0 To dtUser.Rows.Count - 1
            '    dcState.DataSource = dtUser
            '    dcState.DisplayMember = "NAME"
            '    dcState.ValueMember = "SYMBOL"

            '    '  dcState.SelectedIndex = -1
            'Next

            For i = 0 To dtUser.Rows.Count - 1
                Me.dcState.Items.Add(dtUser.Rows(i).Item("NAME"))
            Next


        Catch ex As Exception
            '   MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()





    End Sub

    Private Sub populateLGA()





        If Me.dcState.Text = "" Then
            Exit Sub
        Else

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

            Me.dcLGA.Items.Clear()
            Try
                command = conn.CreateCommand
                command.CommandText = "SELECT LgaCode, NAME FROM prglga where stateID =  '" & (getStateID(dcState.Text)) & "' order by Name"
                daUser.SelectCommand = command
                daUser.Fill(dsUser, "prglga")
                dtUser = dsUser.Tables("prglga")
                'For i = 0 To dtUser.Rows.Count - 1
                '    dcLGA.DataSource = dtUser
                '    dcLGA.DisplayMember = "NAME"
                '    dcLGA.ValueMember = "LgaCode"
                '    dcLGA.SelectedIndex = -1
                'Next



                For i = 0 To dtUser.Rows.Count - 1
                    Me.dcLGA.Items.Add(dtUser.Rows(i).Item("NAME"))
                Next



            Catch ex As Exception
                'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
            End Try
            conn.Close()

        End If

    End Sub

    Private Function getLGACode(ByVal LGADesc As String) As String

        Try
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

            command.Connection = conn
            command.CommandText = "SELECT LgaID,LgaCode FROM prglga where Name = '" & LGADesc & "'order by NAME"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")

            Return dtUser.Rows(0).Item("LgaCode")

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

        End Try

    End Function
    Private Function getStateCode(ByVal StateDesc As String) As String

        Try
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

            command.Connection = conn
            command.CommandText = "SELECT SYMBOL FROM prgstate where Name = '" & StateDesc & "'order by NAME"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")

            Return dtUser.Rows(0).Item("SYMBOL")

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

        End Try

    End Function
    Private Sub dcState_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dcState.LostFocus
        'Me.dcLGA.Text = ""
        'dcLGA.Items.Clear()
        'populateLGA()
    End Sub



    Private Sub dcState_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dcState.SelectedIndexChanged
        Try
            Me.dcLGA.Text = ""
            dcLGA.Items.Clear()
            populateLGA()
        Catch ex As Exception

        End Try

    End Sub


    Public Function getStateID(ByVal StateDesc As String) As Integer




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



        Try
            command = conn.CreateCommand
            command.CommandText = "SELECT StateID FROM prgstate where NAME = '" & StateDesc & "'order by symbol "
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")


            Return dtUser.Rows(0).Item(0).ToString

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()




    


    End Function

    Private Sub dcState_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dcState.SelectedValueChanged

    End Sub



    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub

    Private Sub txtContribution_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtContribution.LostFocus

        Try
            If System.Char.IsNumber(Me.txtContribution.Text) = True Then

                Exit Sub
            Else
                MsgBox("Enter Numbers Only...")
                txtContribution.Text = "0"
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
            txtContribution.Text = 0
        End Try
    End Sub

    Private Sub txtContribution_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtContribution.TextChanged

    End Sub


    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        If MsgBox("Do you want to Save Record Now ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then



            If Me.txtContribution.Visible = True And Me.txtContribution.Text = "" Then

                MsgBox("Please Supply Appropriate Information", MsgBoxStyle.Information)

                Exit Sub
            End If


            If Me.txtOthers.Visible = True And Me.txtOthers.Text = "" Then

                MsgBox("Please Supply Appropriate Information", MsgBoxStyle.Information)

                Exit Sub
            End If


            Select Case selected
                Case Is = "MEMBER_LGA"


                    'Me.lblCorrectData.Text = dcLGA.SelectedValue
                    Me.lblCorrectData.Text = getLGACode(Me.dcLGA.Text)

                Case Is = "NOK_STATE"

                    'Me.lblCorrectData.Text = dcState.SelectedValue
                    Me.lblCorrectData.Text = getStateCode(Me.dcState.Text)

                Case Is = "DATE_OF_EMPLOYMENT"




                    Me.lblCorrectData.Text = Format((CDate(Me.txtdate.Text)), "dd/MM/yyyy")

                Case Is = "DATE_OF_CONFIRMATION"



                    Me.lblCorrectData.Text = Format((CDate(Me.txtdate.Text)), "dd/MM/yyyy")



                Case Is = "MEMBER_STATEOFORIGIN"

                    'Me.lblCorrectData.Text = getStateCode(Me.dcState.SelectedItem.Text)

                    '  Me.lblCorrectData.Text = dcState.SelectedValue
                    Me.lblCorrectData.Text = getStateCode(Me.dcState.Text)

                Case Is = "STATE_OF_POSTING"

                    'Me.lblCorrectData.Text = getStateCode(Me.dcState.SelectedItem.Text)

                    'Me.lblCorrectData.Text = dcState.SelectedValue
                    Me.lblCorrectData.Text = getStateCode(Me.dcState.Text)


                Case Is = "MEMBER_BASIC _SALARY"

                    Me.lblCorrectData.Text = txtContribution.Text

                Case Is = "MEMBER_EMPLOYEE_CONTRIBUTION"

                    Me.lblCorrectData.Text = txtContribution.Text

                Case Is = "MEMBER_EMPLOYER_CONTRIBUTION"

                    Me.lblCorrectData.Text = txtContribution.Text

                Case Is = "MEMBER_RENT"

                    Me.lblCorrectData.Text = txtContribution.Text

                Case Is = "MEMBER_TOTAL_CONTRIBUTION"

                    Me.lblCorrectData.Text = txtContribution.Text

                Case Is = "MEMBER_TRANSPORTATION"

                    Me.lblCorrectData.Text = txtContribution.Text

                Case Is = "MEMBERS_OTHER PENSIONABLE ALLOWANCE"

                    Me.lblCorrectData.Text = txtContribution.Text


                Case Is = "MEMBER_CONTRIBUTION"

                    Me.lblCorrectData.Text = txtContribution.Text


                Case Is = "MEMBER_EMAIL"

                    If validateEmail(Me.txtOthers.Text) = True Then
                        Me.lblCorrectData.Text = UCase(txtOthers.Text)
                    Else

                        MsgBox("Invalid E-mail Address", MsgBoxStyle.Information)


                        Exit Sub
                    End If

                Case Is = "MEMBER_PHONE_NUMBER"

                    If validatephoneno(Me.txtOthers.Text) = True Then
                        Me.lblCorrectData.Text = UCase(txtOthers.Text)
                    Else

                        MsgBox("Phone Number Cannot be More than 11 characters", MsgBoxStyle.Information)

                        Exit Sub
                    End If

                Case Is = "MEMBER_SALARY_STRUCTURE"

                    Me.lblCorrectData.Text = Me.dcSalaryStructure.Text

                Case Is = "MEMBER_EMPLOYER_CODE"

                    If Me.dcClient.SelectedIndex <> -1 Then
                        Me.lblCorrectData.Text = dcClient.SelectedValue
                    Else
                        Me.lblCorrectData.Text = UCase(txtOthers.Text)
                    End If

                Case Else

                    Me.lblCorrectData.Text = UCase(txtOthers.Text)

            End Select


            Dim updateDate As Date = Date.Now

            Try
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

                command.CommandText = "ml_sp_dataUpdate"
                command.CommandType = CommandType.StoredProcedure

                command.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
                command.Parameters("@User").Value = UName

                command.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
                command.Parameters("@StartDate").Value = startDate

                command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
                command.Parameters("@Status").Value = "P"

                command.Parameters.Add(New SqlClient.SqlParameter("@MemberPIN", SqlDbType.VarChar))
                command.Parameters("@MemberPIN").Value = manualPIN

                command.Parameters.Add(New SqlClient.SqlParameter("@ColumnName", SqlDbType.VarChar))
                command.Parameters("@ColumnName").Value = selected

                command.Parameters.Add(New SqlClient.SqlParameter("@NewValue", SqlDbType.VarChar))
                command.Parameters("@NewValue").Value = lblCorrectData.Text

                command.Parameters.Add(New SqlClient.SqlParameter("@Reason", SqlDbType.VarChar))
                command.Parameters("@Reason").Value = ""

                command.Parameters.Add(New SqlClient.SqlParameter("@UpdateType", SqlDbType.VarChar))
                command.Parameters("@UpdateType").Value = "U"


                command.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                MsgBox("" & ex.Message)
            End Try

            MsgBox("Data Successful Updated", MsgBoxStyle.Information)

            Me.pnlComponent.Visible = False
            lblErrorName.Visible = False
            getRefresh()


        Else

            Dim a As New frmDataUpdateComment
            a.txtIDno = memberPIN
            a.txtRequiredField = selected
            a.txtUser = UName
            a.startDate = startDate
            a.ShowDialog()
            Exit Sub

        End If


    End Sub


    Public Function validateEmail(ByVal email As String) As Boolean

        If email.IndexOf("@") < 0 And email.IndexOf(".") < 0 Then
            Return False
        Else
            Return True
        End If

    End Function

    Public Function validatephoneno(ByVal phone As String) As Boolean

        If phone.Length > 11 Then
            Return False
        Else
            Return True
        End If

    End Function
    Public Function getPartFullName(ByVal pin As String) As String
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

            '   command.CommandText = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN,txtUsername,txtpassword,txtIDNo,isnull(txtSurname,'')as Surname,isnull(txtFirstname,'') as FirstName,isnull(txtOtherNames,'') as OtherNames,dteDOB,txtstateoforigin,txtlga,txtcellphone FROM tblpeople where txtIDNo = '" & pin & "'"

            command.CommandText = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN,txtUsername,txtpassword,txtIDNo,isnull(txtSurname,'')as Surname,isnull(txtFirstname,'') as FirstName,isnull(txtOtherNames,'') as OtherNames,dteDOB,txtstateoforigin,txtlga,txtcellphone,txtclientname FROM MemberInformationView where txtIDNo = '" & pin & "'"


            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblpeople")
            dtUser = dsUser.Tables("tblpeople")

            chkSurname.Text = "Surname is :" & " " & dtUser.Rows(0).Item("Surname")
            chkFirstName.Text = "First Name is :" & " " & dtUser.Rows(0).Item("FirstName").ToString
            lblClientName.Text = "Employer's Name is :" & " " & dtUser.Rows(0).Item("txtclientname").ToString
            lblClientName.Visible = True
            Me.txtPhoneNo.Text = "Telephone No. : "
            Me.txtPhoneNo.Text = "Telephone No. : " & " " & dtUser.Rows(0).Item("txtcellphone").ToString
            Me.txtPIN.Text = "PENCOM Pin. : "
            Me.txtPIN.Text = "PENCOM Pin. : " & " " & dtUser.Rows(0).Item("txtIDNo").ToString
            txtPhoneNo.Visible = True
            txtPIN.Visible = True
            Dim mMonth As Integer = Month(CDate(dtUser.Rows(0).Item("dteDOB")))
            Select Case mMonth
                Case Is = "1"
                    chMonthOfBirth.Text = "Month of Birth is :" & " January"

                Case Is = "2"

                    chMonthOfBirth.Text = "Month of Birth is :" & " February"

                Case Is = "3"

                    chMonthOfBirth.Text = "Month of Birth is :" & " March"

                Case Is = "4"

                    chMonthOfBirth.Text = "Month of Birth is :" & " April"

                Case Is = "5"
                    chMonthOfBirth.Text = "Month of Birth is :" & " May"

                Case Is = "6"

                    chMonthOfBirth.Text = "Month of Birth is :" & " June"

                Case Is = "7"

                    chMonthOfBirth.Text = "Month of Birth is :" & " July"
                Case Is = "8"

                    chMonthOfBirth.Text = "Month of Birth is :" & " August"
                Case Is = "9"

                    chMonthOfBirth.Text = "Month of Birth is :" & " September"
                Case Is = "10"

                    chMonthOfBirth.Text = "Month of Birth is :" & " October"
                Case Is = "11"

                    chMonthOfBirth.Text = "Month of Birth is :" & " November"

                Case Is = "12"

                    chMonthOfBirth.Text = "Month of Birth is :" & " December"

            End Select
            chYearOfBirth.Text = "Year of Birth is :" & " " & Year(CDate(dtUser.Rows(0).Item("dteDOB")))

            Me.chkStateOrigin.Text = "State of Origin is :" & " " & (dtUser.Rows(0).Item("txtstateoforigin"))

            Me.chkLGAOrigin.Text = "LGA of Origin is :" & " " & (dtUser.Rows(0).Item("txtlga"))
            Return dtUser.Rows(0).Item(0).ToString


            conn.Close()
        Catch ex As Exception
            MsgBox("Error Occurred.." & ex.Message)
        End Try


    End Function
    Public Sub reSetData(ByVal manualPIN As String)
        Try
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
            command.CommandText = "UPDATE PencomErrorDataModified set fetchStatus = '' where  MEMBER_REG_NUM = '" & manualPIN & "' and fetchStatus = 'L'"
            command.CommandType = CommandType.Text
            command.ExecuteNonQuery()







            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Public Function getLGA(ByVal LGACode As String) As String
        Try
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
            command.CommandText = "SELECT NAME FROM prglga where lgaCode = '" & LGACode & "'"
            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")

            Return dtUser.Rows(0).Item(0).ToString



            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Function

    Public Sub getRefresh()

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
        ' before modification 11/10/2011
        '  command.CommandText = "SELECT COLUMN_ERROR as REQUIRED_DATA,txtNewValue as UPDATED_VALUE FROM PencomErrorDataModified where  MEMBER_REG_NUM = '" & manualPIN & "' and isnull(txtNewValue,'') = '' "

        command.CommandText = "SELECT priority,COLUMN_ERROR as REQUIRED_DATA,txtNewValue as UPDATED_VALUE FROM PencomErrorDataModified where  MEMBER_REG_NUM = '" & manualPIN & "' order by priority"

        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "PencomErrorDataModified")
        dtUser = dsUser.Tables("PencomErrorDataModified")


        If dtUser.Rows.Count = 0 Then
            manualPIN = ""
        Else
        End If


        DataGrid1.SetDataBinding(dsUser, "PencomErrorDataModified")

        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "PencomErrorDataModified"

        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn
        With aCol0
            .MappingName = "REQUIRED_DATA"
            .HeaderText = "Required Data"
            .Width = 250
            .ReadOnly = True
        End With
        With aCol1
            .MappingName = "UPDATED_VALUE"
            .HeaderText = "Updated Value"
            .Width = 250
            .ReadOnly = True

        End With


        With aGridTableStyle.GridColumnStyles
            .Add(aCol0)
            .Add(aCol1)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If DataGrid1.TableStyles.Count <= 0 Then
            aGridTableStyle.AlternatingBackColor = Color.LightGray
            DataGrid1.TableStyles.Add(aGridTableStyle)
        Else
        End If



        conn.Close()


    End Sub

    Private Sub txtFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)






    End Sub

    Private Sub txtPINno_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        'txtPINno.Text = UCase(LTrim(RTrim(txtPINno.Text)))
    End Sub

    Private Sub txtPINno_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
        lblFullName.Text = "."
        gridquestion.Enabled = False
        chkLGAOrigin.Checked = False
        chkStateOrigin.Checked = False
        chkSurname.Checked = False
        chkFirstName.Checked = False
        chMonthOfBirth.Checked = False
        chYearOfBirth.Checked = False
        DataGrid1.Enabled = False
        pnlComponent.Visible = False
        Me.lblErrorName.Visible = False

        myexecemptionlist = ""
        If manualPIN <> "" Then

            If MsgBox("Do you want to skip Record ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                skippedPIN.TrimToSize()
                Dim i As Integer = 0
                If skippedPIN.Contains(manualPIN) = False Then
                    skippedPIN.Add(manualPIN)
                Else
                End If


                Do While i <= skippedPIN.Count - 1
                    myexecemptionlist = myexecemptionlist & "'" & skippedPIN.Item(i) & "'"
                    If skippedPIN.Count > 1 And i < skippedPIN.Count - 1 Then
                        myexecemptionlist = myexecemptionlist & ","
                    Else
                    End If
                    i = i + 1
                Loop




                If MsgBox("Do you want pend this participant in the pool ? ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    Dim frmComment As New frmDataUpdateComment
                    frmComment.txtIDno = manualPIN
                    frmComment.txtUser = UName
                    frmComment.delay = "D"
                    frmComment.startDate = Date.Now
                    frmComment.ShowDialog()

                Else
                End If



                '   MsgBox("" & myexecemptionlist)
                'Exit Sub

                ' skippedPIN.Add(manualPIN)
                SkipRecord()
                Exit Sub

            Else
            End If

            reSetData(manualPIN)
        Else
        End If
        fetchNext()
    End Sub

    Private Sub DataGrid1_Click(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGrid1.MouseClick

        If e.Button = Windows.Forms.MouseButtons.Right Then

            Me.contextMenuothers.Show(Me, e.Location)

        End If

    End Sub

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged

        selected = ""
        lblCorrectData.Text = ""
        Me.txtContribution.Text = ""
        Me.txtOthers.Text = ""
        Me.txtdate.Text = ""
        ' lblInputError.Visible = False

        Dim row As Integer = DataGrid1.CurrentRowIndex
        If DataGrid1.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If
        errorDescription = ""
        selected = DataGrid1.Item(row, 0)




        Select Case selected

            Case Is = "DATE_OF_CONFIRMATION"

                errorDescription = "Date of Confirmation"

            Case Is = "DATE_OF_EMPLOYMENT"

                errorDescription = "Date of First Employment"

            Case Is = "EMPLOYER_ADDRESS"

                errorDescription = "Employer Address"

            Case Is = "MEMBER_ADDRESS"

                errorDescription = "Residential Address"

            Case Is = "MEMBER_BASIC _SALARY"

                errorDescription = "Annual Basic Salary"

            Case Is = "MEMBER_DESIGNATION"

                errorDescription = "Designation"

            Case Is = "MEMBER_EMAIL"

                errorDescription = "Email"

            Case Is = "MEMBER_EMPLOYEE_CONTRIBUTION"

                errorDescription = "Monthly Employee Contribution"

            Case Is = "MEMBER_EMPLOYER_CODE"

                errorDescription = "Employer Code"

            Case Is = "MEMBER_EMPLOYER_CONTRIBUTION"

                errorDescription = "Monthly Employer Contribution"

            Case Is = "MEMBER_LASTNAME"

                errorDescription = "Surname"

            Case Is = "MEMBER_LGA"

                errorDescription = "Local Government of Origin"

            Case Is = "MEMBER_RENT"

                errorDescription = "Annual Rent Allowance"

            Case Is = "MEMBER_SALARY_STRUCTURE"

                errorDescription = "Salary Structure"

            Case Is = "MEMBER_STATEOFORIGIN"

                errorDescription = "State of Origin"

            Case Is = "MEMBER_STATUS"

                errorDescription = "Marital Status"

            Case Is = "MEMBER_TITLE"

                errorDescription = "Title"

            Case Is = "MEMBER_TOTAL_CONTRIBUTION"

                errorDescription = "Total Monthly Contribution"

            Case Is = "MEMBER_TRANSPORTATION"

                errorDescription = "Annual Transport Allowance"

            Case Is = "MEMBERS_OTHER PENSIONABLE ALLOWANCE"

                errorDescription = "Other Annual Pensionable Allowance"

            Case Is = "NOK_COUNTRY"

                errorDescription = "Next of Kin Country"

            Case Is = "NOK_OTHERNAME"

                errorDescription = "Next of Kin Middlename"


            Case Is = "NOK_SEX"

                errorDescription = "Next of Kin Sex"

            Case Is = "NOK_STATE"

                errorDescription = "Next of Kin State"

            Case Is = "NOK_TITLE"

                errorDescription = "Next of Kin Title"

            Case Is = "NOK_TOWN"

                errorDescription = "Next of Kin Town"

            Case Is = "STATE_OF_POSTING"

                errorDescription = "State of Posting"

            Case Is = "MEMBER_CONTRIBUTION"

                errorDescription = "Total Monthly Contribution"

            Case Is = "MEMBER_PHONE_NUMBER"

                errorDescription = "Phone Number"


                'MEMBER_PHONE_NUMBER

        End Select

        lblErrorName.Text = "You Selected >>>:" & "        " & errorDescription & "."
        lblErrorName.Visible = True
        pnlComponent.Visible = True


        Select Case selected
            Case Is = "MEMBER_LGA"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = True
                Me.dcState.Visible = True
                ' lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "NOK_STATE"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = True
                ' lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "DATE_OF_EMPLOYMENT"
                txtOthers.Visible = False
                Me.txtdate.Visible = True
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                ' lblFormat.Visible = True
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "DATE_OF_CONFIRMATION"
                txtOthers.Visible = False
                Me.txtdate.Visible = True
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = True
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_STATEOFORIGIN"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = True
                '  lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "STATE_OF_POSTING"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = True
                '  lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_BASIC _SALARY"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                ' lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_EMPLOYEE_CONTRIBUTION"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_EMPLOYER_CONTRIBUTION"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_RENT"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_TOTAL_CONTRIBUTION"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '   lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_TRANSPORTATION"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '   lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBERS_OTHER PENSIONABLE ALLOWANCE"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '    lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_CONTRIBUTION"
                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '    lblFormat.Visible = False
                txtContribution.Visible = True
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

            Case Is = "MEMBER_SALARY_STRUCTURE"

                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = True
                Me.dcClient.Visible = False

            Case Is = "MEMBER_EMPLOYER_CODE"

                txtOthers.Visible = False
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = True

            Case Else

                txtOthers.Visible = True
                Me.txtdate.Visible = False
                Me.dcLGA.Visible = False
                Me.dcState.Visible = False
                '  lblFormat.Visible = False
                txtContribution.Visible = False
                dcSalaryStructure.Visible = False
                Me.dcClient.Visible = False

        End Select

        Me.dcLGA.SelectedIndex = -1
        Me.dcState.SelectedIndex = -1
        Me.dcSalaryStructure.SelectedIndex = -1



    End Sub

    Private Sub chkStateOrigin_Click(ByVal sender As Object, ByVal e As System.EventArgs)


        If chkStateOrigin.Checked = True Then
            partValidationQuestion = partValidationQuestion + 1

        ElseIf chkStateOrigin.Checked = False And partValidationQuestion = 0 Then
            partValidationQuestion = 0

        ElseIf chkStateOrigin.Checked = False And partValidationQuestion > 0 Then
            partValidationQuestion = partValidationQuestion - 1
        End If


        If partValidationQuestion >= 4 Then
            DataGrid1.Enabled = True
        Else
            DataGrid1.Enabled = False
            lblErrorName.Visible = False
            pnlComponent.Visible = False

        End If

    End Sub

    Private Sub chkLGAOrigin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub chkLGAOrigin_Click(ByVal sender As Object, ByVal e As System.EventArgs)


        If chkLGAOrigin.Checked = True Then
            partValidationQuestion = partValidationQuestion + 1

        ElseIf chkLGAOrigin.Checked = False And partValidationQuestion = 0 Then
            partValidationQuestion = 0

        ElseIf chkLGAOrigin.Checked = False And partValidationQuestion > 0 Then
            partValidationQuestion = partValidationQuestion - 1
        End If


        If partValidationQuestion >= 4 Then
            DataGrid1.Enabled = True
        Else
            DataGrid1.Enabled = False
            lblErrorName.Visible = False
            pnlComponent.Visible = False

        End If

    End Sub





    Private Sub chkSurname_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSurname.CheckedChanged

    End Sub

    Private Sub chkSurname_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkSurname.Click

        If chkSurname.Checked = True Then
            partValidationQuestion = partValidationQuestion + 1
        ElseIf chkSurname.Checked = False And partValidationQuestion = 0 Then
            partValidationQuestion = 0

        ElseIf chkSurname.Checked = False And partValidationQuestion > 0 Then
            partValidationQuestion = partValidationQuestion - 1
        End If

        'DataGrid1.Enabled = False

        If partValidationQuestion >= 4 Then
            DataGrid1.Enabled = True
        Else
            DataGrid1.Enabled = False
            lblErrorName.Visible = False
            pnlComponent.Visible = False

        End If
    End Sub


    Private Sub chkFirstName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkFirstName.CheckedChanged

    End Sub

    Private Sub chkFirstName_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkFirstName.Click
        If chkFirstName.Checked = True Then
            partValidationQuestion = partValidationQuestion + 1
        ElseIf chkFirstName.Checked = False And partValidationQuestion = 0 Then
            partValidationQuestion = 0

        ElseIf chkFirstName.Checked = False And partValidationQuestion > 0 Then
            partValidationQuestion = partValidationQuestion - 1
        End If

        If partValidationQuestion >= 4 Then
            DataGrid1.Enabled = True
        Else
            DataGrid1.Enabled = False
            lblErrorName.Visible = False
            pnlComponent.Visible = False

        End If
    End Sub


    Private Sub chMonthOfBirth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chMonthOfBirth.CheckedChanged

    End Sub

    Private Sub chMonthOfBirth_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chMonthOfBirth.Click

        If chMonthOfBirth.Checked = True Then
            partValidationQuestion = partValidationQuestion + 1
        ElseIf chMonthOfBirth.Checked = False And partValidationQuestion = 0 Then
            partValidationQuestion = 0

        ElseIf chMonthOfBirth.Checked = False And partValidationQuestion > 0 Then
            partValidationQuestion = partValidationQuestion - 1
        End If

        If partValidationQuestion >= 4 Then
            DataGrid1.Enabled = True
        Else
            DataGrid1.Enabled = False
            lblErrorName.Visible = False
            pnlComponent.Visible = False

        End If

    End Sub


    Private Sub chYearOfBirth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chYearOfBirth.CheckedChanged

    End Sub

    Private Sub chYearOfBirth_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chYearOfBirth.Click

        If chYearOfBirth.Checked = True Then
            partValidationQuestion = partValidationQuestion + 1

        ElseIf chYearOfBirth.Checked = False And partValidationQuestion = 0 Then
            partValidationQuestion = 0

        ElseIf chYearOfBirth.Checked = False And partValidationQuestion > 0 Then
            partValidationQuestion = partValidationQuestion - 1
        End If

        If partValidationQuestion >= 4 Then
            DataGrid1.Enabled = True
        Else
            DataGrid1.Enabled = False
            lblErrorName.Visible = False
            pnlComponent.Visible = False

        End If

    End Sub

    Private Sub chkStateOrigin_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkStateOrigin.CheckedChanged

    End Sub
    Private Sub btnCall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCall.Click
        If manualPIN = "" Then
            Exit Sub
        Else
            gridquestion.Enabled = True
            startDate = Date.Now
        End If



    End Sub

    Private Sub txtOthers_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOthers.LostFocus

        Select Case selected
            Case Is = "MEMBER_EMPLOYER_CODE"
                If Me.txtOthers.Text.Length > 0 Then
                    Me.dcClient.SelectedIndex = -1
                Else

                End If
            Case Else
        End Select

    End Sub

    Private Sub txtOthers_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOthers.TextChanged

    End Sub

    Private Sub dcClient_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles dcClient.LostFocus

        Select Case selected
            Case Is = "MEMBER_EMPLOYER_CODE"

                If Me.dcClient.SelectedIndex <> -1 Then
                    Me.txtOthers.Text = ""
                Else
                End If

            Case Else
        End Select

    End Sub

    Private Sub dcClient_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dcClient.SelectedIndexChanged
        '  Me.lblCorrectData.Text = dcClient.SelectedValue.ToString
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click

        'Try
        '    Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        '    Dim daUser As New SqlClient.SqlDataAdapter
        '    Dim dsUser As New DataSet
        '    Dim dtUser As New DataTable
        '    Dim db As New DbConnection
        '    db.DatabaseName = "Enpower_Midas"
        '    db.ServerName = "p-enpower"
        '    db.UserName = "ibs"
        '    db.Password = "vaug"
        '    conn = db.con
        '    conn.Open()

        '    command.Connection = conn
        '    command.CommandText = "update PencomErrorDataModified set fetchStatus = '' where MEMBER_REG_NUM = '" & manualPIN & "' and fetchStatus = 'L'"
        '    command.CommandType = CommandType.Text
        '    command.ExecuteNonQuery()
        '    conn.Close()
        '    Me.Close()
        'Catch ex As Exception
        '    MsgBox("" & ex.Message)
        'End Try

        Me.Close()



    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover
        Me.ToolTip1.SetToolTip(btnClose, "Close")
    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update")
    End Sub

    Private Sub btnCall_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCall.MouseHover
        Me.ToolTip1.SetToolTip(btnCall, "Call")

    End Sub

    Private Sub btnNext_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.MouseHover
        Me.ToolTip1.SetToolTip(btnNext, "Next Record")
    End Sub


    Private Sub contextMenuothers_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles contextMenuothers.Click

        Dim frm As New frmDataUpdateRequest
        frm.UName = UName
        If manualPIN = "" Then
            Exit Sub
        Else
            'frm.manualPIN = manualPIN
            frm.ShowDialog()
        End If


    End Sub

    Private Sub contextMenuothers_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles contextMenuothers.Opening

    End Sub





    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        'populateState()
        If Me.txtMemberPIN.Text = "" Then
            MsgBox("Please Enter a Member PIN Number", MsgBoxStyle.Information)
            Exit Sub
        Else

        End If
        manualPIN = RTrim(LTrim(Me.txtMemberPIN.Text))
        Me.lblFullName.Text = getPartFullName(manualPIN)
        getRefresh()
    End Sub


End Class
