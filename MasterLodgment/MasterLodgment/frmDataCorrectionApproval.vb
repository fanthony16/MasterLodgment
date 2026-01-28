Public Class frmDataCorrectionApproval
    Dim selected, selectedDescription, memberPIN, errorDescription, updatedValue, statedesc, LocalGovt As String

    Private Sub frmDataCorrectionApproval_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        fetchNext()

    End Sub

    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
        fetchNext()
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

    Public Function getState(ByVal StateCode As String) As String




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
            command.CommandText = "SELECT Name FROM prgstate where symbol = '" & StateCode & "'order by Name"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")


            Return dtUser.Rows(0).Item(0).ToString

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Function
    Private Sub fetchNext()

        Try

            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower"
            db.ServerName = "b-enpower"
            db.UserName = "sa"
            db.Password = "sa"
            conn = db.con
            conn.Open()

            command.Connection = conn
            command.CommandText = "select top 50 ID_DataUpdate,txtIDno,txtRequiredField,txtNewValue from tblDataUpdate a, PencomErrorDataModified b where  txtidno = member_reg_num and COLUMN_ERROR = txtRequiredField and updateStatus = 'P'"

            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblDataUpdate")
            dtUser = dsUser.Tables("tblDataUpdate")

            memberPIN = dtUser.Rows(0).Item("txtIDno")

            DataGrid1.SetDataBinding(dsUser, "tblDataUpdate")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblDataUpdate"


            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "txtIDno"
                .HeaderText = "Pencom PIN"
                .Width = 150
                .ReadOnly = True
            End With

            With aCol1
                .MappingName = "txtRequiredField"
                .HeaderText = "Expected Field"
                .Width = 250
                .ReadOnly = True

            End With

            With aCol2
                .MappingName = "txtNewValue"
                .HeaderText = "Updated Value"
                .Width = 250
                .ReadOnly = True

            End With
            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid1.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If


        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try
    End Sub
    Private Sub getEnpowerData(ByVal partPIN As String, ByVal mField As String)

        Try

            Dim updateDate As Date = Date.Now
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim sql As String
            db.DatabaseName = "Enpower"
            db.ServerName = "b-enpower"
            db.UserName = "sa"
            db.Password = "sa"
            conn = db.con
            conn.Open()

            command.Connection = conn

            Select Case selected

                Case Is = "MEMBER_BASIC _SALARY"

                    sql = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN," & mField & " as RequiredField from tblmembersalaries a, memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & partPIN & "'"

              
                Case Is = "MEMBER_RENT" '' 

                    sql = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN," & mField & " as RequiredField from tblmembersalaries a, memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & partPIN & "'"


                Case Is = "MEMBER_SALARY_STRUCTURE"  ''

                    sql = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN," & mField & " as RequiredField from tblmembersalaries a, memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & partPIN & "'"


                Case Is = "MEMBER_TRANSPORTATION"

                    sql = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN," & mField & " as RequiredField from tblmembersalaries a, memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & partPIN & "'"


                Case Else

                    sql = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN," & mField & " as RequiredField FROM MemberInformationView where txtIDNo = '" & partPIN & "'"

            End Select


            command.CommandText = sql





            ' command.CommandText = "SELECT txtTitle +' . '+' '+ txtSurname +' '+ txtFirstname +' '+ txtOtherNames as FullName,txtIDno as PIN,txtUsername,txtpassword,txtIDNo,isnull(txtSurname,'')as Surname,isnull(txtFirstname,'') as FirstName,isnull(txtOtherNames,'') as OtherNames,dteDOB,txtstateoforigin,txtlga,txtcellphone,txtclientname FROM MemberInformationView where txtIDNo = '" & partPIN & "'"


            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "MemberInformationView")
            dtUser = dsUser.Tables("MemberInformationView")


           
            Me.lblPIN.Text = "PENCOM Pin. : "
            Me.lblPIN.Text = "PENCOM Pin. : " & " " & dtUser.Rows(0).Item("PIN").ToString
            lblFullName.Text = dtUser.Rows(0).Item("FullName")

            Me.lblFullName.Visible = True
            lblFullName.Visible = True
            'Dim mMonth As Integer = Month(CDate(dtUser.Rows(0).Item("dteDOB")))
            'Select Case mMonth
            '    Case Is = "1"
            '        chMonthOfBirth.Text = "Month of Birth is :" & " January"

            '    Case Is = "2"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " February"

            '    Case Is = "3"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " March"

            '    Case Is = "4"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " April"

            '    Case Is = "5"
            '        chMonthOfBirth.Text = "Month of Birth is :" & " May"

            '    Case Is = "6"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " June"

            '    Case Is = "7"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " July"
            '    Case Is = "8"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " August"
            '    Case Is = "9"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " September"
            '    Case Is = "10"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " October"
            '    Case Is = "11"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " November"

            '    Case Is = "12"

            '        chMonthOfBirth.Text = "Month of Birth is :" & " December"

            'End Select


            conn.Close()
            If LocalGovt <> "" Then
                Me.txtPenconData.Text = LocalGovt
            ElseIf statedesc <> "" Then
                Me.txtPenconData.Text = updatedValue
            ElseIf LocalGovt = "" And statedesc = "" Then
                Me.txtPenconData.Text = updatedValue
            End If

            'If statedesc <> "" Then
            '    Me.txtPenconData.Text = statedesc
            'Else
            '    Me.txtPenconData.Text = updatedValue
            'End If


            Me.txtPenconData.Visible = True
            Me.txtEnpower.Text = dtUser.Rows(0).Item("RequiredField").ToString
            txtEnpower.Visible = True
            Me.pnlComponent.Visible = True

        Catch ex As Exception
            MsgBox("Error Occurred.." & ex.Message)
        End Try



    End Sub

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged

        memberPIN = ""
        selected = ""
        'lblCorrectData.Text = ""
        'Me.txtContribution.Text = ""
        'Me.txtOthers.Text = ""
        'Me.txtdate.Text = ""
        ' lblInputError.Visible = False

        Dim row As Integer = DataGrid1.CurrentRowIndex
        If DataGrid1.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If

        selected = DataGrid1.Item(row, 1)
        selectedDescription = DataGrid1.Item(row, 1)
        memberPIN = DataGrid1.Item(row, 0)
        updatedValue = DataGrid1.Item(row, 2)
        LocalGovt = ""
        statedesc = ""
        If selected = "MEMBER_LGA" Then
            LocalGovt = getLGA(updatedValue)
        ElseIf selected = "MEMBER_STATEOFORIGIN" Then
            statedesc = getState(updatedValue)
        End If


        Select Case selected

            Case Is = "DATE_OF_CONFIRMATION"

                errorDescription = "dteDateConfirmdate"

            Case Is = "DATE_OF_EMPLOYMENT"

                errorDescription = "DteDJC"

            Case Is = "EMPLOYER_ADDRESS"

                errorDescription = "TXTPOSTALADDR1"

            Case Is = "MEMBER_ADDRESS"

                errorDescription = "TXTRESIDADDR1"

            Case Is = "MEMBER_BASIC _SALARY"

                errorDescription = "NUMBASIC"

            Case Is = "MEMBER_DESIGNATION"  '' txtjobtitle

                errorDescription = "TXTJOBTITLE"

            Case Is = "MEMBER_EMAIL"   '' txtemailaddress

                errorDescription = "TXTEMAILADDRESS"

            Case Is = "MEMBER_EMPLOYEE_CONTRIBUTION"

                'errorDescription = "NUMEEFIXED"
                errorDescription = ""

            Case Is = "MEMBER_EMPLOYER_CODE"

                errorDescription = "txtpayee"  ''txtpayee

            Case Is = "MEMBER_EMPLOYER_CONTRIBUTION"

                'errorDescription = "NUMERFIXED"
                errorDescription = ""
                Exit Sub

            Case Is = "MEMBER_LASTNAME"

                errorDescription = "TXTSURNAME"

            Case Is = "MEMBER_LGA"

                errorDescription = "TXTLGA"

            Case Is = "MEMBER_RENT" '' 

                errorDescription = "numHousing"

            Case Is = "MEMBER_SALARY_STRUCTURE"  ''

                errorDescription = "txtsalaryscale"

            Case Is = "MEMBER_STATEOFORIGIN"

                errorDescription = "txtStateofOrigin"

            Case Is = "MEMBER_STATUS"

                errorDescription = "fkiMaritalStatusID"

            Case Is = "MEMBER_TITLE"

                errorDescription = "txtTitle"

            Case Is = "MEMBER_TOTAL_CONTRIBUTION"

                errorDescription = "numTotalContribution"

            Case Is = "MEMBER_TRANSPORTATION"

                errorDescription = "numTransport"

            Case Is = "MEMBERS_OTHER PENSIONABLE ALLOWANCE"

                'errorDescription = "Other Annual Pensionable Allowance"
                errorDescription = ""
                Exit Sub

            Case Is = "NOK_COUNTRY"

                errorDescription = "Next of Kin Country"

            Case Is = "NOK_OTHERNAME"

                errorDescription = "txtDepMiddleName"


            Case Is = "NOK_SEX"

                errorDescription = "txtDepSex"

            Case Is = "NOK_STATE"

                errorDescription = "txtDepState"

            Case Is = "NOK_TITLE"

                errorDescription = "txtDepTitle"

            Case Is = "NOK_TOWN"

                errorDescription = "txtDepTown"

            Case Is = "STATE_OF_POSTING"

                errorDescription = "txtTaxOffice"

            Case Is = "MEMBER_CONTRIBUTION"

                'errorDescription = "Total Monthly Contribution"
                errorDescription = ""
                Exit Sub

            Case Is = "MEMBER_PHONE_NUMBER"

                errorDescription = "txtCellPhone"

        End Select


        Dim selectedLabel As String = ""
        Select Case selectedDescription

            Case Is = "DATE_OF_CONFIRMATION"

                selectedLabel = "Date of Confirmation"

            Case Is = "DATE_OF_EMPLOYMENT"

                selectedLabel = "Date of First Employment"

            Case Is = "EMPLOYER_ADDRESS"

                selectedLabel = "Employer Address"

            Case Is = "MEMBER_ADDRESS"

                selectedLabel = "Residential Address"

            Case Is = "MEMBER_BASIC _SALARY"

                selectedLabel = "Annual Basic Salary"

            Case Is = "MEMBER_DESIGNATION"

                selectedLabel = "Designation"

            Case Is = "MEMBER_EMAIL"

                selectedLabel = "Email"

            Case Is = "MEMBER_EMPLOYEE_CONTRIBUTION"

                selectedLabel = "Monthly Employee Contribution"

            Case Is = "MEMBER_EMPLOYER_CODE"

                selectedLabel = "Employer Code"

            Case Is = "MEMBER_EMPLOYER_CONTRIBUTION"

                selectedLabel = "Monthly Employer Contribution"

            Case Is = "MEMBER_LASTNAME"

                selectedLabel = "Surname"

            Case Is = "MEMBER_LGA"

                selectedLabel = "Local Government of Origin"

            Case Is = "MEMBER_RENT"

                selectedLabel = "Annual Rent Allowance"

            Case Is = "MEMBER_SALARY_STRUCTURE"

                selectedLabel = "Salary Structure"

            Case Is = "MEMBER_STATEOFORIGIN"

                selectedLabel = "State of Origin"

            Case Is = "MEMBER_STATUS"

                selectedLabel = "Marital Status"

            Case Is = "MEMBER_TITLE"

                selectedLabel = "Title"

            Case Is = "MEMBER_TOTAL_CONTRIBUTION"

                selectedLabel = "Total Monthly Contribution"

            Case Is = "MEMBER_TRANSPORTATION"

                selectedLabel = "Annual Transport Allowance"

            Case Is = "MEMBERS_OTHER PENSIONABLE ALLOWANCE"

                selectedLabel = "Other Annual Pensionable Allowance"

            Case Is = "NOK_COUNTRY"

                selectedLabel = "Next of Kin Country"

            Case Is = "NOK_OTHERNAME"

                selectedLabel = "Next of Kin Middlename"


            Case Is = "NOK_SEX"

                selectedLabel = "Next of Kin Sex"

            Case Is = "NOK_STATE"

                selectedLabel = "Next of Kin State"

            Case Is = "NOK_TITLE"

                selectedLabel = "Next of Kin Title"

            Case Is = "NOK_TOWN"

                selectedLabel = "Next of Kin Town"

            Case Is = "STATE_OF_POSTING"

                selectedLabel = "State of Posting"

            Case Is = "MEMBER_CONTRIBUTION"

                selectedLabel = "Total Monthly Contribution"

            Case Is = "MEMBER_PHONE_NUMBER"

                selectedLabel = "Phone Number"

        End Select

        lblErrorName.Text = "You Selected >>>:" & "        " & selectedLabel & "."
        lblErrorName.Visible = True
        pnlComponent.Visible = True





        getEnpowerData(memberPIN, errorDescription)
    End Sub


    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower"
        db.ServerName = "b-enpower"
        db.UserName = "sa"
        db.Password = "sa"
        conn = db.con
        conn.Open()



        Select Case selected

            Case Is = "DATE_OF_CONFIRMATION"



            Case Is = "DATE_OF_EMPLOYMENT"



            Case Is = "EMPLOYER_ADDRESS"



            Case Is = "MEMBER_ADDRESS"



            Case Is = "MEMBER_BASIC _SALARY"


                command.CommandText = "update a set a.numbasic = '" & updatedValue & "' from tblmembersalaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_DESIGNATION"  '' txtjobtitle



                command.CommandText = "update tblpeople set txtjobtitle = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_EMAIL"   '' txtemailaddress


                command.CommandText = "update tblpeople set TXTEMAILADDRESS = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"


            Case Is = "MEMBER_EMPLOYEE_CONTRIBUTION"




            Case Is = "MEMBER_EMPLOYER_CODE"



            Case Is = "MEMBER_EMPLOYER_CONTRIBUTION"

               

            Case Is = "MEMBER_LASTNAME"


                command.CommandText = "update tblpeople set TXTSURNAME = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"


            Case Is = "MEMBER_LGA"


                command.CommandText = "update tblpeople set TXTLGA = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_RENT" '' 


                command.CommandText = "update a set a.numHousing = '" & updatedValue & "' from tblmembersalaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and txtidno = '" & memberPIN & "'"


            Case Is = "MEMBER_SALARY_STRUCTURE"  ''


                command.CommandText = "update a set a.txtsalaryscale = '" & updatedValue & "' from tblmembersalaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and txtidno = '" & memberPIN & "'"


            Case Is = "MEMBER_STATEOFORIGIN"


                command.CommandText = "update tblpeople set txtStateofOrigin = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_STATUS"


                command.CommandText = "update tblpeople set fkiMaritalStatusID = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_TITLE"


                command.CommandText = "update tblpeople set txtTitle = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_TOTAL_CONTRIBUTION"



            Case Is = "MEMBER_TRANSPORTATION"


                command.CommandText = "update a set a.numTransport = '" & updatedValue & "' from tblmembersalaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and txtidno = '" & memberPIN & "'"


            Case Is = "MEMBERS_OTHER PENSIONABLE ALLOWANCE"


            Case Is = "NOK_COUNTRY"



            Case Is = "NOK_OTHERNAME"


                command.CommandText = "update a set a.txtDepMiddleName = '" & updatedValue & "' from tblmemberbeneficiaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & memberPIN & "'"


            Case Is = "NOK_SEX"


                command.CommandText = "update a set a.txtDepSex = '" & updatedValue & "' from tblmemberbeneficiaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & memberPIN & "'"


            Case Is = "NOK_STATE"


                command.CommandText = "update a set a.txtDepState = '" & updatedValue & "' from tblmemberbeneficiaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & memberPIN & "'"


            Case Is = "NOK_TITLE"


                command.CommandText = "update a set a.txtDepTitle = '" & updatedValue & "' from tblmemberbeneficiaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & memberPIN & "'"


            Case Is = "NOK_TOWN"


                command.CommandText = "update a set a.txtDepTown = '" & updatedValue & "' from tblmemberbeneficiaries a,  memberinformationview b where a.fkimemberid = b.pkimemberid and b.txtidno = '" & memberPIN & "'"



            Case Is = "STATE_OF_POSTING"



                command.CommandText = "update tblpeople set txtTaxOffice = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

            Case Is = "MEMBER_CONTRIBUTION"

                

            Case Is = "MEMBER_PHONE_NUMBER"


                command.CommandText = "update tblpeople set txtCellPhone = '" & updatedValue & "' where txtidno = '" & memberPIN & "'"

        End Select


        command.CommandType = CommandType.Text
        command.Connection = conn
        command.ExecuteNonQuery()




        command = New SqlClient.SqlCommand
        command.CommandText = "update PencomErrorDataModified set fetchStatus = 'A', txtApprovedBy = '" & UName & "', dteApproved = '" & Now() & "' where member_reg_num = '" & memberPIN & "' and column_error = '" & selected & "'"
        command.CommandType = CommandType.Text
        command.Connection = conn
        command.ExecuteNonQuery()




        command = New SqlClient.SqlCommand
        command.CommandText = "update tblDataUpdate set updateStatus = 'A' where txtidno = '" & memberPIN & "' and column_error = '" & selected & "'"
        command.CommandType = CommandType.Text
        command.Connection = conn
        command.ExecuteNonQuery()






        conn.Close()
        Me.txtEnpower.Text = ""
        Me.txtPenconData.Text = ""

        MsgBox("Record Updated Successfull", MsgBoxStyle.Information)

        fetchNext()




    End Sub
End Class