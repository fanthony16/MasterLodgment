Imports System.IO
Public Class frmEmployee
    Dim dtUser As New DataTable
    Dim gn As New General
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim eyr As New Employee, chk As Integer
    Dim img As Image, sel As Integer = -1
    

    Private Sub frmEmployee_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Try
            eyr.closeConnection()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub frmEmployee_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        eyr.getConnection()
        gn.initialPDBConnection()
        initializeStates(gn.getStates)
        populateNextOfKin()

        Me.populateEmployer(eyr.getEmployee())

    End Sub
    Private Sub populateNextOfKin()
        Me.cbNOKRelationship.DataSource = gn.get_next_of_kin
        cbNOKRelationship.DisplayMember = "txtBeneficiaryType"
        cbNOKRelationship.ValueMember = "txtBeneficiaryType"
        cbNOKRelationship.SelectedIndex = -1
    End Sub

    Private Sub initializeStates(ByVal dt As DataTable)

        Dim i As Integer = 0
        Dim dw As New DataTable
        Dim dn As New DataTable

        Do While i < dt.Rows.Count

            cbStateOrigin.Items.Add(dt.Rows(i).Item("NAME"))
            cbNOKState.Items.Add(dt.Rows(i).Item("NAME"))
            cbContactState.Items.Add(dt.Rows(i).Item("NAME"))

            i = i + 1
        Loop
        cbStateOrigin.SelectedIndex = -1
        cbNOKState.SelectedIndex = -1
        cbContactState.SelectedIndex = -1

    End Sub

    Private Sub initializeLGA(ByVal dt As DataTable, ByVal ctrl As System.Windows.Forms.ComboBox)

        Dim i As Integer = 0
        Dim dw As New DataTable
        Dim dn As New DataTable
        ctrl.Items.Clear()
        Do While i < dt.Rows.Count

            ctrl.Items.Add(dt.Rows(i).Item("NAME"))
            i = i + 1
        Loop

        ctrl.SelectedIndex = -1

    End Sub

    Private Sub cbContactState_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbContactState.SelectedIndexChanged

        initializeLGA(gn.getLGA(Me.cbContactState.Text), Me.cbContactLGA)

    End Sub

    Private Sub cbStateOrigin_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbStateOrigin.SelectedIndexChanged

        initializeLGA(gn.getLGA(Me.cbStateOrigin.Text), Me.cbLGA)

    End Sub

    Private Sub cbNOKState_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbNOKState.SelectedIndexChanged

        initializeLGA(gn.getLGA(Me.cbNOKState.Text), Me.cbNOKLGA)

    End Sub


    Private Sub cmdPicture_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPicture.Click

        Dim strFilePath As String = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        'Dim fname As String
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            lstfileName.Add(OFD.FileNames(Counter))
        Next

        If lstfileName.Count = 0 Then
            Exit Sub
        Else
            'imgBox.Image = lstfileName.Item(0)
            imgBox.Image = System.Drawing.Bitmap.FromFile(lstfileName.Item(0).ToString)

        End If

    End Sub


    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If txtStaffNo.Text = "" Then
            MsgBox("Please Enter the Staff Number to Save Record", MsgBoxStyle.Information)
            newEntry()
            Exit Sub
        Else

            Dim ms As MemoryStream = New MemoryStream()


            'imgBox.Image.Save(ms, imgBox.Image.RawFormat)
            imgBox.Image.Save(ms, imgBox.Image.RawFormat)
            'imgBox.Image.Save(ms, Imaging.ImageFormat.Jpeg)
            Dim data As Byte() = ms.GetBuffer()
            'Dim data(ms.Length - 1) As Byte
            ms.Read(data, 0, ms.Length)

            If Me.chkActive.Checked = True Then
                chk = 1
            ElseIf Me.chkActive.Checked = False Then
                chk = 0
            End If

            eyr.getConnection()


            eyr.insertEmployeeRecords(Trim(Me.txtStaffNo.Text), Me.cbSex.Text, UCase(Trim(Me.txtSurname.Text)), UCase(Trim(Me.txtFirstName.Text)), UCase(Trim(Me.txtOthernames.Text)), gn.getStateCode(Me.cbStateOrigin.Text), CDate(txtDOB.Text), gn.getLGACode(Me.cbLGA.Text), Me.txtContactAddress.Text, gn.getStateCode(Me.cbContactState.Text), gn.getLGACode(Me.cbContactLGA.Text), Me.txtPhoneNo.Text, Me.txtEmailAddress.Text, CDate(Me.txtDOE.Text), chk, Me.txtNOKSurname.Text, Me.txtNOKFirstName.Text, Me.txtNOKOtherNames.Text, Me.txtNOKContactAddress.Text, gn.getStateCode(Me.cbNOKState.Text), gn.getLGACode(Me.cbNOKLGA.Text), Me.txtNOKPhone.Text, Me.txtNOKEmail.Text, data, cbNOKRelationship.Text, Me.cbNOKSex.Text, Me.txtNOKTitle.Text)



            Dim i As Integer
            eyr.ResetProfessionalRecord(txtStaffNo.Text)

            For i = 0 To lstProffQualification.Items.Count - 1

                Dim items() As String
                items = lstProffQualification.Items(i).ToString.Split("|")
                eyr.insertQualificationRecords(items(0).ToString, items(1).ToString, Me.txtProffDate.Text, Me.txtStaffNo.Text)

            Next

            eyr.resetWorkExperienceRecord(txtStaffNo.Text)
            For i = 0 To lstWorkEperience.Items.Count - 1

                Dim items() As String
                items = lstWorkEperience.Items(i).ToString.Split("|")
                eyr.insertExperienceRecords(items(0).ToString, items(1).ToString, CDate(items(2).ToString), CDate(items(3).ToString), Me.txtStaffNo.Text)

            Next


            eyr.ResetAcademicRecord(txtStaffNo.Text)
            For i = 0 To lstAAcademics.Items.Count - 1

                Dim items() As String
                items = lstAAcademics.Items(i).ToString.Split("|")
                eyr.insertAcademiRecords(items(0).ToString, items(1).ToString, CDate(items(2).ToString), CDate(items(2).ToString).Year, Me.txtStaffNo.Text)

            Next

            newEntry()



        End If
    End Sub
    Private Sub newEntry()
        Me.imgBox.Image = Nothing
        Me.txtStaffNo.Text = ""
        Me.txtStaffNo.BackColor = Color.Yellow
        Me.txtSurname.Text = ""
        Me.txtOthernames.Text = ""
        Me.txtFirstName.Text = ""
        Me.cbSex.Text = ""
        Me.chkActive.Checked = False
        Me.cbStateOrigin.Text = ""
        Me.cbLGA.Text = ""
        Me.cbContactLGA.Text = ""
        Me.cbContactState.Text = ""
        Me.txtContactAddress.Text = ""
        Me.txtEmailAddress.Text = ""
        Me.txtPhoneNo.Text = ""
        Me.txtNOKContactAddress.Text = ""
        Me.txtNOKEmail.Text = ""
        Me.txtNOKFirstName.Text = ""
        Me.txtNOKPhone.Text = ""
        Me.txtNOKTitle.Text = ""
        Me.txtNOKOtherNames.Text = ""
        Me.txtNOKSurname.Text = ""
        Me.txtNOKContactAddress.Text = ""
        Me.cbNOKLGA.Text = ""
        Me.cbNOKState.Text = ""
        Me.txtProffBody.Text = ""
        Me.txtProffQualification.Text = ""
        Me.lstProffQualification.Items.Clear()
        Me.lstWorkEperience.Items.Clear()
        Me.txtEEmployer.Text = ""
        Me.txtEDesignation.Text = ""
        Me.txtAInstitutionName.Text = ""
        Me.cbADegree.Text = ""
        Me.lstAAcademics.Items.Clear()
        Me.txtStaffNo.Focus()

    End Sub

    Private Sub txtEmailAddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmailAddress.LostFocus
        Dim gn As New General
        If gn.EmailAddressCheck(txtEmailAddress.Text) = True Then

        Else
            MsgBox("Wrong E-mail Address Format")
            txtEmailAddress.Text = ""
            Exit Sub

        End If
    End Sub

    

    Private Sub txtEmailAddress_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmailAddress.TextChanged

    End Sub

    Private Sub txtNOKEmail_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNOKEmail.LostFocus

        Dim gn As New General
        If gn.EmailAddressCheck(txtNOKEmail.Text) = True Then

        Else
            MsgBox("Wrong E-mail Address Format")
            txtNOKEmail.Text = ""
            Exit Sub

        End If

    End Sub

    Private Sub txtNOKEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNOKEmail.TextChanged

    End Sub

    Private Sub btnProffAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProffAdd.Click

        If Me.txtProffBody.Text = "" Or Me.txtProffQualification.Text = "" Then

            Exit Sub
        Else

            If sel < 0 Then
                lstProffQualification.Items.Add(UCase((LTrim(RTrim(Me.txtProffBody.Text))).Replace("'", "")) & " | " & UCase((LTrim(RTrim(Me.txtProffQualification.Text))).Replace("'", "")) & " | " & CDate(Me.txtProffDate.Text).ToString)
            Else
                lstProffQualification.Items.RemoveAt(sel)
                lstProffQualification.Items.Add(UCase((LTrim(RTrim(Me.txtProffBody.Text))).Replace("'", "")) & " | " & UCase((LTrim(RTrim(Me.txtProffQualification.Text))).Replace("'", "")) & " | " & CDate(Me.txtProffDate.Text).ToString)

            End If

            Me.txtProffBody.Text = ""
            txtProffQualification.Text = ""
            Me.txtProffDate.Text = Now.Date
            sel = -1
        End If

    End Sub
    
    Private Sub btnProffRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProffRemove.Click

        Me.lstProffQualification.Items.Remove(lstProffQualification.SelectedItem)

    End Sub

    Private Sub btnEAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEAdd.Click

        If Me.txtEEmployer.Text = "" Or Me.txtEDesignation.Text = "" Then

            Exit Sub

        Else
            If sel < 0 Then
                lstWorkEperience.Items.Add(UCase((LTrim(RTrim(Me.txtEEmployer.Text))).Replace("'", "")) & " | " & UCase((LTrim(RTrim(Me.txtEDesignation.Text))).Replace("'", "")) & " | " & Me.txtEStartDate.Text & " | " & Me.txtEEndDate.Text)
            Else
                lstWorkEperience.Items.RemoveAt(sel)
                lstWorkEperience.Items.Add(UCase((LTrim(RTrim(Me.txtEEmployer.Text))).Replace("'", "")) & " | " & UCase((LTrim(RTrim(Me.txtEDesignation.Text))).Replace("'", "")) & " | " & Me.txtEStartDate.Text & " | " & Me.txtEEndDate.Text)
            End If


            Me.txtEEmployer.Text = ""
            Me.txtEDesignation.Text = ""
            sel = -1
        End If

    End Sub

    Private Sub btnERemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnERemove.Click

        Me.lstWorkEperience.Items.Remove(lstWorkEperience.SelectedItem)

    End Sub

    Private Sub btnAAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAAdd.Click

        If Me.txtAInstitutionName.Text = "" Or Me.cbADegree.Text = "" Then

            Exit Sub

        Else
            If sel < 0 Then
                lstAAcademics.Items.Add(UCase((LTrim(RTrim(Me.txtAInstitutionName.Text))).Replace("'", "")) & " | " & UCase((LTrim(RTrim(Me.cbADegree.Text))).Replace("'", "")) & " | " & Me.txtAStartDate.Text)
            Else
                lstAAcademics.Items.RemoveAt(sel)
                lstAAcademics.Items.Add(UCase((LTrim(RTrim(Me.txtAInstitutionName.Text))).Replace("'", "")) & " | " & UCase((LTrim(RTrim(Me.cbADegree.Text))).Replace("'", "")) & " | " & Me.txtAStartDate.Text)
            End If


            Me.txtAInstitutionName.Text = ""
            Me.cbADegree.Text = ""
            sel = -1

        End If

    End Sub
    Private Sub populateEmployer(ByVal dt As DataTable)

        Dim counter As Integer = 0

        gridEmployee.Columns.Clear()
        gridEmployee.Rows.Clear()
        gridEmployee.ColumnCount = 8
        gridEmployee.AllowUserToAddRows = False
        gridEmployee.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridEmployee.Columns(0).HeaderText = "Staff No"
        gridEmployee.Columns(0).Width = 50

        gridEmployee.Columns(1).HeaderText = "Surname"
        gridEmployee.Columns(1).Width = 100

        gridEmployee.Columns(2).HeaderText = "First Name"
        gridEmployee.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(2).Width = 200

        gridEmployee.Columns(3).HeaderText = "Other Name"
        gridEmployee.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(3).Width = 200


        gridEmployee.Columns(4).HeaderText = "Date Of Birth"
        gridEmployee.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(4).Width = 100
        gridEmployee.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"

        gridEmployee.Columns(5).HeaderText = "Email Address"
        gridEmployee.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(5).Width = 150

        gridEmployee.Columns(6).HeaderText = "Phone Number"
        gridEmployee.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(6).Width = 150

        gridEmployee.Columns(7).HeaderText = "Picture"
        gridEmployee.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(7).Width = 0



        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtStaffno"), dt.Rows(counter).Item("txtSurname"), dt.Rows(counter).Item("txtfirstname"), dt.Rows(counter).Item("txtOthernames"), dt.Rows(counter).Item("dteDOB"), dt.Rows(counter).Item("txtEmail"), dt.Rows(counter).Item("txtTelephone"), dt.Rows(counter).Item("txtPassport")}


            gridEmployee.Rows.Add(row)

            counter = counter + 1

        Loop

    End Sub

    Private Sub populateWorkExperience(ByVal dt As DataTable)

        Dim counter As Integer = 0
        gridWorkExperience.Columns.Clear()
        gridWorkExperience.Rows.Clear()
        lstWorkEperience.Items.Clear()
        gridWorkExperience.ColumnCount = 4
        gridWorkExperience.AllowUserToAddRows = False
        gridWorkExperience.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridWorkExperience.Columns(0).HeaderText = "Employer Name"
        gridWorkExperience.Columns(0).Width = 300

        gridWorkExperience.Columns(1).HeaderText = "Designation"
        gridWorkExperience.Columns(1).Width = 250

        gridWorkExperience.Columns(2).HeaderText = "Start Date"
        gridWorkExperience.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridWorkExperience.Columns(2).Width = 200
        gridWorkExperience.Columns(2).DefaultCellStyle.Format = "yyyy-MM-dd"

        gridWorkExperience.Columns(3).HeaderText = "End date"
        gridWorkExperience.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridWorkExperience.Columns(3).Width = 200
        gridWorkExperience.Columns(3).DefaultCellStyle.Format = "yyyy-MM-dd"


        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtEmployer"), dt.Rows(counter).Item("txtDesignation"), dt.Rows(counter).Item("dteStartDate"), dt.Rows(counter).Item("dteEndDate")}

            gridWorkExperience.Rows.Add(row)
            Me.lstWorkEperience.Items.Add(dt.Rows(counter).Item("txtEmployer").ToString.Trim & " | " & dt.Rows(counter).Item("txtDesignation").ToString.ToString & " | " & dt.Rows(counter).Item("dteStartDate").ToString.Trim & " | " & dt.Rows(counter).Item("dteStartDate").ToString.Trim)

            counter = counter + 1

        Loop

    End Sub

    Private Sub populateProffessionalBody(ByVal dt As DataTable)

        Dim counter As Integer = 0
        lstProffQualification.Items.Clear()
        gridProfessionalBody.Columns.Clear()
        gridProfessionalBody.Rows.Clear()
        gridProfessionalBody.ColumnCount = 2
        gridProfessionalBody.AllowUserToAddRows = False
        gridProfessionalBody.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridProfessionalBody.Columns(0).HeaderText = "Professional Body"
        gridProfessionalBody.Columns(0).Width = 250

        gridProfessionalBody.Columns(1).HeaderText = "Qualification"
        gridProfessionalBody.Columns(1).Width = 200

        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtProfessionBody"), dt.Rows(counter).Item("txtQualification")}

            gridProfessionalBody.Rows.Add(row)
            Me.lstProffQualification.Items.Add(dt.Rows(counter).Item("txtProfessionBody").ToString & " | " & dt.Rows(counter).Item("txtQualification").ToString & " | " & CDate(dt.Rows(counter).Item("dteDateObtained")).ToString)

            counter = counter + 1

        Loop

    End Sub

    Private Sub populateInstitution(ByVal dt As DataTable)

        Dim counter As Integer = 0
        ' GroupBox1.Text = "Record Count :" & dtUser.Rows.Count.ToString
        lstAAcademics.Items.Clear()
        gridAcademics.Columns.Clear()
        gridAcademics.Rows.Clear()
        gridAcademics.ColumnCount = 2
        gridAcademics.AllowUserToAddRows = False
        gridAcademics.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridAcademics.Columns(0).HeaderText = "Institution Name"
        gridAcademics.Columns(0).Width = 250

        gridAcademics.Columns(1).HeaderText = "Degree"
        gridAcademics.Columns(1).Width = 200

        'gridAcademics.Columns(4).HeaderText = "Date Of Birth"
        'gridAcademics.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        'gridAcademics.Columns(4).Width = 100
        'gridAcademics.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"

        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtInstitutionName"), dt.Rows(counter).Item("txtDegree")}

            gridAcademics.Rows.Add(row)
            Me.lstAAcademics.Items.Add(dt.Rows(counter).Item("txtInstitutionName").ToString & " | " & dt.Rows(counter).Item("txtDegree").ToString & " | " & dt.Rows(counter).Item("dteDate").ToString)

            counter = counter + 1

        Loop

    End Sub

    Private Sub gridEmployee_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellClick


        Dim imageData As Byte() = DirectCast(gridEmployee.Rows(e.RowIndex).Cells(7).Value, Byte())

        imgBox.Image = Image.FromStream(New MemoryStream(imageData))

        'If Not imageData Is Nothing Then
        '    Using ms As New MemoryStream(imageData, 0, imageData.Length)

        '        ms.Write(imageData, 0, imageData.Length)
        '        imgBox.Image = Image.FromStream(ms, True)
        '        ms.Dispose()
        '    End Using

        'End If



        Me.txtStaffNo.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtStaffno").ToString
        Me.cbSex.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtSex").ToString
        Me.txtSurname.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtSurname").ToString
        Me.txtFirstName.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtfirstname").ToString
        Me.txtOthernames.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtOthernames").ToString

        Me.txtDOB.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("dteDOB").ToString
        Me.txtContactAddress.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtAddress").ToString
        Me.txtPhoneNo.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtTelephone").ToString
        Me.txtEmailAddress.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtEmail").ToString

        If CInt(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("blnActive")) = 1 Then

            Me.chkActive.Checked = True

        ElseIf CInt(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("blnActive")) = 0 Then

            Me.chkActive.Checked = False

        End If
        ' Me..Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("dteDisengagement").ToString
        Me.txtNOKTitle.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKTitle").ToString
        Me.txtNOKSurname.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKSurname").ToString
        Me.txtNOKFirstName.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKFirstName").ToString
        Me.txtNOKOtherNames.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKOthernames").ToString
        Me.txtNOKContactAddress.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKContactAddress").ToString
        Me.txtNOKPhone.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKTelephone").ToString
        Me.txtNOKEmail.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKEmail").ToString
        Me.cbNOKRelationship.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtRelationship").ToString
        Me.cbNOKSex.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKSex").ToString

        '  Me.cbSex.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtRelationship").ToString
        Me.txtOthernames.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtOthernames").ToString
        Me.cbStateOrigin.Text = gn.getStateName(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtStateOfOrigin").ToString)
        Me.cbLGA.Text = gn.getLGAName(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtLGA").ToString)


        Me.cbContactState.Text = gn.getStateName(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtContactState").ToString)
        Me.cbContactLGA.Text = gn.getLGAName(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtContactLGA").ToString)

        Me.cbNOKState.Text = gn.getStateName(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKState").ToString)
        Me.cbNOKLGA.Text = gn.getLGAName(eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKLGA").ToString)

        Me.txtNOKTitle.Text = eyr.getEmployee(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtNOKTitle").ToString


        populateWorkExperience(eyr.getWorkExperience(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString))
        populateInstitution(eyr.getAcedemicRecords(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString))
        populateProffessionalBody(eyr.getProfessionalRecord(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString))

        'populateWorkExperience(eyr.getWorkExperience(gridEmployee.Rows(e.RowIndex).Cells(0).Value.ToString))
        'GC.Collect()
        'Dispose()

    End Sub

    Private Sub gridEmployee_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellContentClick

    End Sub

    Private Sub lstWorkEperience_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstWorkEperience.SelectedIndexChanged
        Dim str() As String ' i As Integer
        Try

            str = lstWorkEperience.SelectedItem.ToString.Split("|")
            sel = lstWorkEperience.SelectedIndex
            Me.txtEEmployer.Text = Trim(str(0))
            Me.txtEDesignation.Text = Trim(str(1))
            Me.txtEStartDate.Text = Trim(str(2))
            Me.txtEEndDate.Text = Trim(str(3))

        Catch ex As Exception

        End Try
       
        

    End Sub

    Private Sub lstProffQualification_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstProffQualification.SelectedIndexChanged

        Dim str() As String ' i As Integer
        Try

            str = lstProffQualification.SelectedItem.ToString.Split("|")
            sel = lstProffQualification.SelectedIndex

            Me.txtProffBody.Text = Trim(str(0))
            Me.txtProffQualification.Text = Trim(str(1))
            Me.txtEStartDate.Text = Trim(str(2))

        Catch ex As Exception

        End Try

    End Sub

    Private Sub lstAAcademics_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstAAcademics.SelectedIndexChanged

        Dim str() As String ' i As Integer
        Try

            str = lstAAcademics.SelectedItem.ToString.Split("|")
            sel = lstAAcademics.SelectedIndex
            Me.txtAInstitutionName.Text = Trim(str(0))
            Me.cbADegree.Text = Trim(str(1))
            Me.txtEStartDate.Text = Trim(str(2))

        Catch ex As Exception

        End Try

    End Sub

    Private Sub chkShowActive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkShowActive.Click

        If Me.chkShowActive.Checked = True Then

            Me.populateEmployer(eyr.getEmployee(1))

        ElseIf Me.chkShowActive.Checked = False Then

            Me.populateEmployer(eyr.getEmployee(0))

        End If

    End Sub

    Private Sub chkShowAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkShowAll.Click

        If Me.chkShowAll.Checked = True Then

            Me.populateEmployer(eyr.getEmployee(2))

        ElseIf Me.chkShowAll.Checked = False Then

        End If


    End Sub

End Class