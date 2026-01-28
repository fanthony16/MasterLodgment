Imports System.IO
Imports Microsoft.Office.Interop
Public Class frmEnrollment
    Dim formno As String
    Dim countryID As Double, fkID As Double = 0
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower;User ID=ibs;Pwd=vaug"
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"

    Private Sub frmEnrollment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'GroupBox6.Enabled = True 'to be removed
        pnlPreview.Visible = False
        Me.pnlData.Visible = True ' the only control to be enabled
        Me.btnSearch.Enabled = False
        btnNext.Enabled = False
        Me.btnSave.Enabled = False
        lblDOE.Visible = False
        lblDOB.Visible = False
        Me.txtPFACode.Text = "0023"
        get_country()
        get_next_of_kin()
        get_stateposting()
        get_state()

        Me.cbMstatus.Items.Add("S")
        Me.cbMstatus.Items.Add("M")
        Me.cbMstatus.Items.Add("D")
        Me.cbMstatus.Items.Add("W")
        Me.CbSex.Items.Add("M")
        Me.CbSex.Items.Add("F")
        Me.cbtitle.Items.Add("MR")
        Me.cbtitle.Items.Add("MRS")
        Me.cbtitle.Items.Add("MS")
        Me.cbtitle.Items.Add("MISS")
        Me.cbtitle.Items.Add("DR")
        Me.cbtitle.Items.Add("ALHAJI")
        Me.cbtitle.Items.Add("CHIEF")
        Me.cbtitle.Items.Add("Others")

        Me.cbSex2.Items.Add("M")
        Me.cbSex2.Items.Add("F")

        Me.cbtitle2.Items.Add("MR")
        Me.cbtitle2.Items.Add("MRS")
        Me.cbtitle2.Items.Add("MS")
        Me.cbtitle2.Items.Add("MISS")
        Me.cbtitle2.Items.Add("DR")
        Me.cbtitle2.Items.Add("ALHAJI")
        Me.cbtitle2.Items.Add("CHIEF")
        Me.cbtitle2.Items.Add("Others")
        txtAnnualSal.AppendText("0")

        populateEmployer()


    End Sub
    Private Sub populateEmployer()

        'Dim i As Integer
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        '' conn = GetConnect()
        'Try
        '    cmdUser = conn.CreateCommand
        '    cmdUser.CommandText = "SELECT txtCountry  FROM tblcountries order by txtCountry"
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "tblcountries")
        '    dtUser = dsUser.Tables("tblcountries")
        '    For i = 0 To dtUser.Rows.Count - 1
        '        Me.cbNationality.Items.Add(dtUser.Rows(i).Item(0))
        '    Next
        'Catch ex As Exception
        '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        'End Try
        'conn.Close()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select txtClientname,txtsubplanid from tblclients order by txtClientname"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                cbEmployers.DataSource = dtUser
                cbEmployers.DisplayMember = "txtClientname"
                cbEmployers.ValueMember = "txtsubplanid"
                '  Me.cbDept.Items.Add(dtUser.Rows(i).Item(0))
                cbEmployers.SelectedIndex = -1
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub
    Private Sub load_data()

        Dim sql As String = "", btn As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        cmdUser = conn.CreateCommand
        cmdUser.CommandText = "select * from tmpIEMemberData_2 where txtFormID = '" & formno & "'"
        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "tmpIEMemberData_2")
        dtUser = dsUser.Tables("tmpIEMemberData_2")
        If dtUser.Rows.Count > 0 Then
            fkID = dtUser.Rows(0).Item("pkiIEMemberDataID")
            Me.txtfname.Text = dtUser.Rows(0).Item("txtFirstname").ToString
            Me.txtMname.Text = dtUser.Rows(0).Item("txtOtherNames").ToString
            Me.txtsurname.Text = dtUser.Rows(0).Item("txtSurname").ToString
            Me.txtPLname.Text = dtUser.Rows(0).Item("txtFormerSurname").ToString
            Me.cbtitle.Text = dtUser.Rows(0).Item("txtTitle").ToString
            Me.txtDOB.Text = dtUser.Rows(0).Item("dteDOB").ToString
            Me.CbSex.Text = dtUser.Rows(0).Item("txtSex").ToString

            Me.cbMstatus.Text = dtUser.Rows(0).Item("txtMaritalStatus").ToString
            Me.cbNationality.Text = dtUser.Rows(0).Item("txtNationality").ToString
            Me.txtIDNo.Text = dtUser.Rows(0).Item("txtIDNo").ToString
            Me.txtemail.Text = dtUser.Rows(0).Item("txtEMailAddress").ToString
            Me.txtophone.Text = dtUser.Rows(0).Item("txtOfficePhone").ToString
            Me.txtmphone.Text = dtUser.Rows(0).Item("txtCellPhone").ToString
            Me.txtAnnualSal.Text = dtUser.Rows(0).Item("numSalary").ToString
            Me.txtEECont.Text = dtUser.Rows(0).Item("numEEfixed").ToString
            Me.txtERCont.Text = dtUser.Rows(0).Item("numERfixed").ToString

            Me.txtaddress.Text = dtUser.Rows(0).Item("txtResidAddr1").ToString
            Me.txtaddress2.Text = dtUser.Rows(0).Item("txtResidAddr2").ToString
            Me.txtaddress3.Text = dtUser.Rows(0).Item("txtResidAddr3").ToString

            btn = dtUser.Rows(0).Item("blnMilitary")

            If btn = 0 Then
                Me.chkMilitary.Checked = False
            Else
                Me.chkMilitary.Checked = True
            End If
            Me.txtfileno.Text = dtUser.Rows(0).Item("txtmemberno").ToString
            Me.txtdesignation.Text = dtUser.Rows(0).Item("txtJobTitle").ToString
            Me.txtEmpCode.Text = dtUser.Rows(0).Item("txtERCode").ToString
            Me.txtSalStep.Text = dtUser.Rows(0).Item("txtStep").ToString
            Me.txtGrade.Text = dtUser.Rows(0).Item("txtGradeLevel").ToString
            Me.txtYrhouseallow.Text = dtUser.Rows(0).Item("numHousing").ToString
            Me.txtYrTransAllow.Text = dtUser.Rows(0).Item("numTransport").ToString


            Me.txtOrgAddress.Text = dtUser.Rows(0).Item("txtOfficeAddress1").ToString
            Me.txtOrgAddress2.Text = dtUser.Rows(0).Item("txtOfficeAddress2").ToString
            Me.txtOrgAddress3.Text = dtUser.Rows(0).Item("txtOfficeTown").ToString
            Me.txtRetireAge.Text = dtUser.Rows(0).Item("numRetirementAge").ToString
            Me.txtOtherAllow.Text = dtUser.Rows(0).Item("numOtherAllowance").ToString
            Me.txttotalCont.Text = dtUser.Rows(0).Item("numTotalContribution").ToString
            Me.txtOrg.Text = dtUser.Rows(0).Item("txtNameOfOrganisation").ToString
            Me.txtDateConfirm.Text = dtUser.Rows(0).Item("dteDateConfirmed").ToString
            Me.txtdateEmployment.Text = dtUser.Rows(0).Item("dteFirstEmployment").ToString

            'dteFirstEmployment  dteDateFirstEmployed

            ' getting state descritpions for participant rs.Fields.Item("").Value.ToString
            Me.txtStateCode.Text = dtUser.Rows(0).Item("txtPostalCode").ToString
            Me.cbstate.Text = getState(Me.txtStateCode.Text).ToString
            Me.txtLGACode.Text = dtUser.Rows(0).Item("txtPostalCity").ToString
            Me.cbLGA.Text = getLGA(Me.txtLGACode.Text).ToString
            Me.txtStateCode2.Text = dtUser.Rows(0).Item("txtResidCode").ToString
            Me.cbstate2.Text = getState(Me.txtStateCode2.Text).ToString
            Me.txtLGACode2.Text = dtUser.Rows(0).Item("txtResidCity").ToString
            Me.cbLGA2.Text = getLGA(Me.txtLGACode2.Text).ToString




            Me.txtSalScale.Text = dtUser.Rows(0).Item("txtSalaryScale").ToString

            

            Me.cbStatePosting.Text = Set_StatePosting(dtUser.Rows(0).Item("txtTaxOffice").ToString).ToString
            Me.txtsurname1.Text = dtUser.Rows(0).Item("txtDepSurname").ToString
            Me.txtfname1.Text = dtUser.Rows(0).Item("txtDepFirstname").ToString



            Me.txtMname1.Text = dtUser.Rows(0).Item("txtDepMiddleName").ToString
            Me.cbtitle2.Text = dtUser.Rows(0).Item("txtDepTitle").ToString
            Me.cbSex2.Text = dtUser.Rows(0).Item("txtDepSex").ToString
            Me.txtCaddress.Text = dtUser.Rows(0).Item("txtDepAddr1").ToString
            Me.txtCaddress1.Text = dtUser.Rows(0).Item("txtDepAddr2").ToString
            Me.txttow2.Text = dtUser.Rows(0).Item("txtDepTown").ToString
            Me.cbrelation.Text = dtUser.Rows(0).Item("txtDepType").ToString
            Me.txtemail2.Text = dtUser.Rows(0).Item("txtDepEmail").ToString
            Me.txtmphone2.Text = dtUser.Rows(0).Item("txtDepPhone").ToString
            Me.txtStateCode3.Text = dtUser.Rows(0).Item("txtDepState").ToString
            Me.cbState3.Text = getState(Me.txtStateCode3.Text)


            ''''start from here'''''



            Me.txtLGACode3.Text = dtUser.Rows(0).Item("txtDepLga").ToString
            Me.cbLGA3.Text = getLGA(Me.txtLGACode3.Text).ToString

            Me.txtStateCode4.Text = dtUser.Rows(0).Item("txtOfficeState").ToString



            Me.cbState4.Text = getState(Me.txtStateCode4.Text).ToString




            'Me.txtLGACode4.Text = rs.Fields.Item("txtOfficeLGA").Value.ToString
            Me.txtLGACode4.Text = dtUser.Rows(0).Item("txtOfficeLGA").ToString
            Me.cbLGA4.Text = getLGA(Me.txtLGACode4.Text).ToString

            'rsc = New ADODB.Recordset
            'saNWind = "SELECT NAME FROM prglga where LgaCode ='" & Me.txtLGACode4.Text & "'"
            'rsc.Open(saNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            'If Not rsc.EOF Then
            '    Me.cbLGA4.Text = rsc.Fields.Item("NAME").Value.ToString
            'Else
            'End If







            ''''    get_state_load()
            GroupBox6.Enabled = True




        Else
            MsgBox("No more record to correct")
            Exit Sub
        End If

        ' sql = "select * from tmpIEMemberData_2 where txtFormID = '" & formno & "'"


        'sNWind = "select * from tmpIEMemberData_2 where txtFormID = '" & formno & "'"
        'rs = New ADODB.Recordset
        'rs.Open(sNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If rs.EOF Then
        '    MsgBox("No more record to correct")
        '    Exit Sub
        'Else
        'End If
        'rs.MoveFirst()
        'fkID = rs.Fields.Item("pkiIEMemberDataID").Value
        'Me.txtfname.Text = rs.Fields.Item("txtFirstname").Value.ToString
        'Me.txtMname.Text = rs.Fields.Item("txtOtherNames").Value.ToString
        'Me.txtsurname.Text = rs.Fields.Item("txtSurname").Value.ToString
        'Me.txtPLname.Text = rs.Fields.Item("txtFormerSurname").Value.ToString
        'Me.cbtitle.Text = rs.Fields.Item("txtTitle").Value.ToString
        'Me.txtDOB.Text = rs.Fields.Item("dteDOB").Value.ToString
        'Me.CbSex.Text = rs.Fields.Item("txtSex").Value.ToString

        'Me.cbMstatus.Text = rs.Fields.Item("txtMaritalStatus").Value.ToString
        'Me.cbNationality.Text = rs.Fields.Item("txtNationality").Value.ToString
        'Me.txtIDNo.Text = rs.Fields.Item("txtIDNo").Value.ToString
        'Me.txtemail.Text = rs.Fields.Item("txtEMailAddress").Value.ToString
        'Me.txtophone.Text = rs.Fields.Item("txtOfficePhone").Value.ToString
        'Me.txtmphone.Text = rs.Fields.Item("txtCellPhone").Value.ToString
        'Me.txtAnnualSal.Text = rs.Fields.Item("numSalary").Value.ToString
        'Me.txtEECont.Text = rs.Fields.Item("numEERate").Value.ToString
        'Me.txtERCont.Text = rs.Fields.Item("numERRate").Value.ToString

        'Me.txtaddress.Text = rs.Fields.Item("txtResidAddr1").Value.ToString
        'Me.txtaddress2.Text = rs.Fields.Item("txtResidAddr2").Value.ToString
        'Me.txtaddress3.Text = rs.Fields.Item("txtResidAddr3").Value.ToString

        ' btn = rs.Fields.Item("blnMilitary").Value.ToString

        'If btn = 0 Then
        '    Me.chkMilitary.Checked = False
        'Else
        '    Me.chkMilitary.Checked = True
        'End If


        'Me.txtEmpCode.Text = rs.Fields.Item("txtERCode").Value.ToString
        'Me.txtSalStep.Text = rs.Fields.Item("txtStep").Value.ToString
        'Me.txtGrade.Text = rs.Fields.Item("txtGradeLevel").Value.ToString
        'Me.txtYrhouseallow.Text = rs.Fields.Item("numHousing").Value.ToString
        'Me.txtYrTransAllow.Text = rs.Fields.Item("numTransport").Value.ToString


        'Me.txtOrgAddress.Text = rs.Fields.Item("txtOfficeAddress1").Value.ToString
        'Me.txtOrgAddress2.Text = rs.Fields.Item("txtOfficeAddress2").Value.ToString
        'Me.txtOrgAddress3.Text = rs.Fields.Item("txtOfficeTown").Value.ToString
        'Me.txtRetireAge.Text = rs.Fields.Item("numRetirementAge").Value.ToString
        'Me.txtOtherAllow.Text = rs.Fields.Item("numOtherAllowance").Value.ToString

        'Me.txttotalCont.Text = rs.Fields.Item("numTotalContribution").Value.ToString
        'Me.txtOrg.Text = rs.Fields.Item("txtNameOfOrganisation").Value.ToString
        'Me.txtDateConfirm.Text = rs.Fields.Item("dteDateConfirmed").Value.ToString
        'Me.txtdateEmployment.Text = rs.Fields.Item("dteDateFirstEmployed").Value.ToString


        ' getting state descritpions for participant
        'Me.txtStateCode.Text = rs.Fields.Item("txtPostalCode").Value.ToString
        'rss = New ADODB.Recordset
        'ssNWind = "select NAME from prgstate where symbol ='" & Me.txtStateCode.Text & "'"
        'rss.Open(ssNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rss.EOF Then
        '    Me.cbstate.Text = rss.Fields.Item("NAME").Value.ToString
        'Else
        'End If

        ' getting local government descritpions for participant
        'Me.txtLGACode.Text = rs.Fields.Item("txtPostalCity").Value.ToString
        'rsc = New ADODB.Recordset
        'saNWind = "SELECT NAME FROM prglga where LgaCode ='" & Me.txtLGACode.Text & "'"
        'rsc.Open(saNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rsc.EOF Then
        '    Me.cbLGA.Text = rsc.Fields.Item("NAME").Value.ToString
        'Else
        'End If


        'Me.txtStateCode2.Text = rs.Fields.Item("txtResidCode").Value.ToString

        'rss = New ADODB.Recordset
        'ssNWind = "select NAME from prgstate where symbol ='" & Me.txtStateCode2.Text & "'"
        'rss.Open(ssNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rss.EOF Then
        '    Me.cbstate2.Text = rss.Fields.Item("NAME").Value.ToString
        'Else
        'End If


        'Me.txtLGACode2.Text = rs.Fields.Item("txtResidCity").Value.ToString

        'rsc = New ADODB.Recordset
        'saNWind = "SELECT NAME FROM prglga where LgaCode ='" & Me.txtLGACode2.Text & "'"
        'rsc.Open(saNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rsc.EOF Then
        '    Me.cbLGA2.Text = rsc.Fields.Item("NAME").Value.ToString
        'Else
        'End If


        'Me.txtSalScale.Text = rs.Fields.Item("txtSalaryScale").Value.ToString
        'Me.cbStatePosting.Text = rs.Fields.Item("txtTaxOffice").Value.ToString
        'Me.txtsurname1.Text = rs.Fields.Item("txtDepSurname").Value.ToString
        'Me.txtfname1.Text = rs.Fields.Item("txtDepFirstname").Value.ToString
        'Me.txtMname1.Text = rs.Fields.Item("txtDepMiddleName").Value.ToString
        'Me.cbtitle2.Text = rs.Fields.Item("txtDepTitle").Value.ToString
        'Me.cbSex2.Text = rs.Fields.Item("txtDepSex").Value.ToString
        'Me.txtCaddress.Text = rs.Fields.Item("txtDepAddr1").Value.ToString
        'Me.txtCaddress1.Text = rs.Fields.Item("txtDepAddr2").Value.ToString
        'Me.txttow2.Text = rs.Fields.Item("txtDepTown").Value.ToString
        'Me.cbrelation.Text = rs.Fields.Item("txtDepType").Value.ToString
        'Me.txtemail2.Text = rs.Fields.Item("txtDepEmail").Value.ToString
        'Me.txtmphone2.Text = rs.Fields.Item("txtDepPhone").Value.ToString
        'Me.txtStateCode3.Text = rs.Fields.Item("txtDepState").Value.ToString
        'rss = New ADODB.Recordset
        'ssNWind = "select NAME from prgstate where symbol ='" & Me.txtStateCode3.Text & "'"
        'rss.Open(ssNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rss.EOF Then
        '    Me.cbState3.Text = rss.Fields.Item("NAME").Value.ToString
        'Else
        'End If
        'Me.txtLGACode3.Text = rs.Fields.Item("txtDepLga").Value.ToString
        'rsc = New ADODB.Recordset
        'saNWind = "SELECT NAME FROM prglga where LgaCode ='" & Me.txtLGACode3.Text & "'"
        'rsc.Open(saNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rsc.EOF Then
        '    Me.cbLGA3.Text = rsc.Fields.Item("NAME").Value.ToString
        'Else
        'End If

        'Me.txtStateCode4.Text = rs.Fields.Item("txtOfficeState").Value.ToString

        'rss = New ADODB.Recordset
        'ssNWind = "select NAME from prgstate where symbol ='" & Me.txtStateCode4.Text & "'"
        'rss.Open(ssNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rss.EOF Then
        '    Me.cbState4.Text = rss.Fields.Item("NAME").Value.ToString
        'Else
        'End If


        'Me.txtLGACode4.Text = rs.Fields.Item("txtOfficeLGA").Value.ToString

        'rsc = New ADODB.Recordset
        'saNWind = "SELECT NAME FROM prglga where LgaCode ='" & Me.txtLGACode4.Text & "'"
        'rsc.Open(saNWind, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'If Not rsc.EOF Then
        '    Me.cbLGA4.Text = rsc.Fields.Item("NAME").Value.ToString
        'Else
        'End If

        'get_state_load()
        'GroupBox6.Enabled = True
    End Sub
    Private Sub newentry1()
        cbStatePosting.Text = ""

        cbrelation.Text = ""
        txtaddress2.Text = ""
        Me.cbtitle.SelectedIndex = -1
        txtLGACode2.Text = ""
        Me.cbNationality.Text = ""
        txttow2.Text = ""
        txtLGACode4.Text = ""
        Me.CbSex.Text = ""
        txttotalCont.Text = ""
        txtLGACode3.Text = ""
        txtYrhouseallow.Text = ""
        Me.cbSex2.Text = ""
        txtYrTransAllow.Text = ""
        cbtitle2.SelectedIndex = -1
        Me.cbMstatus.Text = ""
        txtOrgAddress2.Text = ""
        Me.cbLGA.Text = ""
        Me.cbLGA2.Text = ""
        Me.cbLGA3.Text = ""
        Me.cbLGA4.Text = ""
        Me.cbstate.Text = ""
        Me.cbstate2.Text = ""
        Me.cbState3.Text = ""
        Me.cbState4.Text = ""
        Me.txtStateCode.Text = ""
        Me.txtStateCode2.Text = ""
        Me.txtStateCode3.Text = ""
        Me.txtStateCode4.Text = ""
        Me.txtsurname.Text = ""
        Me.txtsurname1.Text = ""
        Me.txtfileno.Text = ""
        Me.txtfname.Text = ""
        Me.txtfname1.Text = ""
        Me.txtophone.Text = ""
        Me.txtMname.Text = ""
        Me.txtSalStep.Text = ""
        Me.txtSalScale.Text = ""
        Me.txtRetireAge.Text = ""
        Me.txtPLname.Text = ""

        Me.cbrelation.Text = ""
        Me.txtPayinOrg.Text = ""
        Me.txtOtherAllow.Text = ""
        Me.txtOrgAddress.Text = ""
        Me.txtOrg.Text = ""
        Me.txtophone2.Text = ""
        Me.txtmphone2.Text = ""
        Me.txtmphone.Text = ""
        Me.txtMname1.Text = ""
        Me.txtIDNo.Text = ""
        Me.txtGrade.Text = ""
        Me.txtERCont.Text = ""
        Me.txtEmpCode.Text = ""
        Me.txtemail2.Text = ""
        Me.txtemail.Text = ""
        Me.txtEECont.Text = ""
        Me.txtDOB.Text = Now
        Me.txtdateEmployment.Text = Now
        Me.txtDateConfirm.Text = Now
        Me.txtdesignation.Text = ""
        Me.txtCaddress.Text = ""
        Me.txtCaddress1.Text = ""
        Me.txtAnnualSal.Text = ""
        Me.txtAnnualSal.Text = ""
        Me.txtaddress.Text = ""
        Me.grpEmpRecords.Enabled = False
        Me.grpNextKin.Enabled = False
        Me.grpPrivate.Enabled = False
        Me.grpPublic.Enabled = False
        'If fkID > 0 Then
        'fkID = fkID - 1
        'Else
        'fkID = 0
        'End If
        load_data()
    End Sub
    Private Sub newentry()

        Me.cbEmployers.Text = ""
        Me.txtitle.Text = ""
        txtSearch.Text = ""
        txtSearch.BackColor = Color.AliceBlue
        ' Me.txtMname.BackColor = Color.White
        ' txtMname.Enabled = False
        lblDOE.Visible = False
        lblDOB.Visible = False
        btnSave.Enabled = False
        btnNext.Enabled = False
        chkConfirmAddress.Checked = False
        cbtitle2.SelectedIndex = -1
        txtaskID.Text = ""
        txtOrgAddress3.Text = ""
        txtaddress3.Text = ""
        cbrelation.SelectedIndex = -1
        txtaddress2.Text = ""
        cbtitle.SelectedIndex = -1
        txtLGACode2.Text = ""
        cbNationality.Text = ""
        txttow2.Text = ""
        txtLGACode4.Text = ""
        Me.CbSex.SelectedIndex = -1
        txttotalCont.Text = ""
        txtLGACode3.Text = ""
        txtYrhouseallow.Text = ""
        Me.cbSex2.SelectedIndex = -1
        txtYrTransAllow.Text = ""
        cbtitle2.SelectedIndex = -1
        Me.cbMstatus.SelectedIndex = -1
        txtOrgAddress2.Text = ""
        Me.cbLGA.SelectedIndex = -1
        Me.cbLGA2.SelectedIndex = -1
        Me.cbLGA3.SelectedIndex = -1
        Me.cbLGA4.SelectedIndex = -1
        Me.cbstate.SelectedIndex = -1
        Me.cbstate2.SelectedIndex = -1
        Me.cbState3.SelectedIndex = -1
        Me.cbState4.SelectedIndex = -1
        Me.txtStateCode.Text = ""
        Me.txtStateCode2.Text = ""
        Me.txtStateCode3.Text = ""
        Me.txtStateCode4.Text = ""
        Me.txtsurname.Text = ""
        Me.txtsurname1.Text = ""
        Me.txtfileno.Text = ""
        Me.txtfname.Text = ""
        Me.txtfname1.Text = ""
        Me.txtophone.Text = ""
        Me.txtMname.Text = ""
        Me.txtSalStep.Text = ""
        Me.txtSalScale.Text = ""
        Me.txtRetireAge.Text = ""
        Me.txtPLname.Text = ""

        Me.cbrelation.SelectedIndex = -1
        Me.txtPayinOrg.Text = ""
        Me.txtOtherAllow.Text = ""
        Me.txtOrgAddress.Text = ""
        Me.txtOrg.Text = ""
        Me.txtophone2.Text = ""
        Me.txtmphone2.Text = ""
        Me.txtmphone.Text = ""
        Me.txtMname1.Text = ""
        Me.txtIDNo.Text = ""
        Me.txtGrade.Text = ""
        Me.txtERCont.Text = ""
        Me.txtEmpCode.Text = ""
        Me.txtemail2.Text = ""
        Me.txtemail.Text = ""
        Me.txtEECont.Text = ""
        Me.txtDOB.Text = Now
        Me.txtdateEmployment.Text = Now
        Me.txtDateConfirm.Text = Now
        Me.txtdesignation.Text = ""
        Me.txtCaddress.Text = ""
        Me.txtCaddress1.Text = ""
        Me.txtAnnualSal.Text = ""
        Me.txtAnnualSal.Text = ""
        Me.txtaddress.Text = ""
        Me.cbStatePosting.SelectedIndex = -1
        Me.grpEmpRecords.Enabled = False
        Me.grpNextKin.Enabled = False
        Me.grpPrivate.Enabled = False
        Me.grpPublic.Enabled = False
        GroupBox6.Enabled = False
        Me.txtAgentCode.Text = ""
        Me.txtFormNo.Text = ""
        Me.txtBatchNo.Text = ""
        GroupBox2.Enabled = True
        Me.btnSave.Enabled = False
      
       
        Me.pnlData.Show()
        txtAgentCode.Focus()
        '  fkID = fkID + 1
        ' load_data()

    End Sub








    Private Sub txtMname_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        ''Dim v As New VEnrollment
        ''valstatus = 0
        ''Me.txtMname.Text = UCase(txtMname.Text)
        ''v.PAdata = Me.txtMname.Text
        ''If valstatus = 1 Then
        ''    txtMname.BackColor = Color.Red
        ''Else
        ''    txtMname.BackColor = Color.White
        ''End If

    End Sub

    Private Sub get_country()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT txtCountry,pkiCountryID  FROM tblcountries where pkiCountryID = '145' order by txtCountry"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblcountries")
            dtUser = dsUser.Tables("tblcountries")

            For i = 0 To dtUser.Rows.Count - 1
                Me.cbNationality.Items.Add(dtUser.Rows(i).Item(0))
            Next


            'For i = 0 To dtUser.Rows.Count - 1

            '    cbNationality.DataSource = dtUser
            '    cbNationality.DisplayMember = "txtCountry"
            '    cbNationality.ValueMember = "pkiCountryID"
            '    cbNationality.SelectedIndex = -1

            'Next






        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub get_state_load()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Me.cbstate.Items.Clear()
        cbstate2.Items.Clear()
        cbState3.Items.Clear()
        Me.cbLGA.Items.Clear()

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Name FROM prgstate where THE_COUNTRY_FK = (select THE_COUNTRY_FK FROM TBLCOUNTRIES WHERE txtCountry ='" & LTrim(RTrim(Me.cbNationality.Text)) & "' )"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblcountries")
            dtUser = dsUser.Tables("tblcountries")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbstate.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbstate2.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbState3.Items.Add(dtUser.Rows(i).Item(0))
                ' Me.cbStatePosting.Items.Add(dtUser.Rows(i).Item(0))

            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
        Me.cbtitle.Focus()


    End Sub

    Private Sub get_state()
       
       

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
      

        If cbstate.Items.Count > 0 Then

            Exit Sub
        Else
            Me.cbstate.Items.Clear()
            cbstate2.Items.Clear()
            cbState3.Items.Clear()
            cbState4.Items.Clear()
        End If



      
        Try
            conn.Open()
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Name,Symbol FROM prgstate where THE_COUNTRY_FK = '145' order by Name "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1

                ' cbstate.Items.Add(dtUser.Rows(i).Item("Name"))

                Me.cbstate.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbstate2.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbState3.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbState4.Items.Add(dtUser.Rows(i).Item(0))

                'cbstate.DataSource = dtUser
                'cbstate.DisplayMember = "Name"
                'cbstate.ValueMember = "Symbol"
                'cbstate.SelectedIndex = -1

                'cbstate2.DataSource = dtUser
                'cbstate2.DisplayMember = "Name"
                'cbstate2.ValueMember = "Symbol"
                'cbstate2.SelectedIndex = -1

                'cbState3.DataSource = dtUser
                'cbState3.DisplayMember = "Name"
                'cbState3.ValueMember = "Symbol"
                'cbState3.SelectedIndex = -1

                'cbState4.DataSource = dtUser
                'cbState4.DisplayMember = "Name"
                'cbState4.ValueMember = "Symbol"
                'cbState4.SelectedIndex = -1




            Next


            'For i = 0 To dtUser.Rows.Count - 1

            '    cbNationality.DataSource = dtUser
            '    cbNationality.DisplayMember = "txtCountry"
            '    cbNationality.ValueMember = "pkiCountryID"
            '    cbNationality.SelectedIndex = -1

            'Next



        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_next_of_kin()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Me.cbrelation.Items.Clear()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbrelation.Items.Clear()
        'cbLGA.Text = ""
        'Me.txtLGACode.Text = ""
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct txtBeneficiaryType FROM tblBeneficiaryTypes "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblBeneficiaryTypes")
            dtUser = dsUser.Tables("tblBeneficiaryTypes")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbrelation.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_LGA()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbLGA.Items.Clear()
        txtLGACode.Text = ""

        Try

            cmdUser = conn.CreateCommand

            '    cmdUser.CommandText = "SELECT Name FROM prglga where stateid = '" & Me.lblStateID.Text & "' order by NAME "
            cmdUser.CommandText = "SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode.Text & "' order by NAME "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1

                Me.cbLGA.Items.Add(dtUser.Rows(i).Item(0))

            Next


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        End Try
        conn.Close()
    End Sub


    Private Sub get_state2()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbstate2.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            ' cmdUser.CommandText = "SELECT Name,Symbol FROM prgstate where THE_COUNTRY_FK = '" & Me.cbNationality.SelectedValue & "' order by Name "
            cmdUser.CommandText = "SELECT Name FROM prgstate where THE_COUNTRY_FK = '" & Me.lblCountryID.Text & "' order by Name "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1

                Me.cbstate2.Items.Add(dtUser.Rows(i).Item(0))

                'cbstate2.DataSource = dtUser
                'cbstate2.DisplayMember = "Name"
                'cbstate2.ValueMember = "Symbol"
                'cbstate2.SelectedIndex = -1


            Next
        Catch ex As Exception
            '       MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub
    Private Sub get_LGA2()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbLGA2.Items.Clear()
        txtLGACode2.Text = ""

        Try
            cmdUser = conn.CreateCommand

            '   cmdUser.CommandText = "SELECT NAME FROM prglga where stateid = ( select stateID from prgstate where Name = '" & LTrim(RTrim(Me.cbstate2.Text)) & "')"

            cmdUser.CommandText = " SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode2.Text & "' order by NAME "



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLGA2.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    'Private Sub move_record2()
    '    Dim con As New SqlClient.SqlConnection
    '    con.ConnectionString = cont_string
    '    Dim myComm As New SqlClient.SqlCommand
    '    Dim de As New SqlClient.SqlDataAdapter
    '    Dim title As String = ""
    '    Dim title1 As String = ""
    '    Try

    '        Dim btn As Integer
    '        If chkMilitary.Checked = True Then
    '            btn = 1
    '        Else
    '            btn = 0
    '        End If
    '        Dim dob, doe, doc As Date
    '        dob = CDate(Format(txtDOB.Value, "M/d/yyyy"))
    '        doe = CDate(Format(txtdateEmployment.Value, "M/d/yyyy"))
    '        doc = CDate(Format(txtDateConfirm.Value, "M/d/yyyy"))

    '        If Me.cbtitle.Text <> "Others" Then
    '            title = Me.cbtitle.Text
    '        ElseIf Me.cbtitle.Text = "Others" Then
    '            title = Me.txtitle.Text
    '        End If

    '        If Me.cbtitle2.Text <> "Others" Then
    '            title1 = Me.cbtitle2.Text
    '        ElseIf Me.cbtitle2.Text = "Others" Then
    '            title1 = Me.txtitle.Text
    '        End If


    '        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_updatelodgement", con)
    '        myCommand.CommandType = CommandType.StoredProcedure

    '        myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)
    '        myCommand.Parameters("@lodgmentID").Value = CInt(txtledgmentID.Text)


    '        myCommand.Parameters.Add("@UpdateAmt", SqlDbType.Decimal)
    '        myCommand.Parameters("@UpdateAmt").Value = UploadAmt


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
    '        myCommand.Parameters("@ProcessDate").Value = CDate(txtdate.Text)


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@UStatus", SqlDbType.Int))
    '        myCommand.Parameters("@UStatus").Value = status

    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@Narration", SqlDbType.VarChar))
    '        myCommand.Parameters("@Narration").Value = LTrim(RTrim(txtdesc.Text))


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@Comment", SqlDbType.VarChar))
    '        myCommand.Parameters("@Comment").Value = LTrim(RTrim(txtRemarks.Text))


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
    '        myCommand.Parameters("@User").Value = UName

    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.VarChar))
    '        myCommand.Parameters("@ClientID").Value = Me.lblSubplan.Text

    '        con.Open()

    '        myCommand.ExecuteNonQuery()
    '    Catch ex As Exception

    '    End Try

    'End Sub



    Private Sub move_record()

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        Dim title As String = ""
        Dim title1 As String = ""
        Dim Abby_BatchNo As String = ""
        myCon.ConnectionString = cont_string
        myCon.Open()

        ' Try


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        myComm = myCon.CreateCommand
        myComm.CommandText = "select * from tmpIEMemberData_2 where txtFormID = '" & formno & "'"
        daUser.SelectCommand = myComm
        daUser.Fill(dsUser, "tmpIEMemberData_2")
        dtUser = dsUser.Tables("tmpIEMemberData_2")
        If dtUser.Rows.Count > 0 Then

            Abby_BatchNo = dtUser.Rows(0).Item("AbbyBatchNo").ToString
            Dim btn As Integer
            If chkMilitary.Checked = True Then
                btn = 1
            Else
                btn = 0
            End If
            Dim dob, doe, doc As Date
            dob = CDate(Format(txtDOB.Value, "M/d/yyyy"))
            doe = CDate(Format(txtdateEmployment.Value, "M/d/yyyy"))
            doc = CDate(Format(txtDateConfirm.Value, "M/d/yyyy"))

            If CStr(CStr(Me.cbtitle.Text)) <> "Others" Then
                title = CStr(CStr(Me.cbtitle.Text))
            ElseIf CStr(CStr(Me.cbtitle.Text)) = "Others" Then
                title = Me.txtitle.Text
            End If

            If CStr(CStr(Me.cbtitle.Text)) <> "Others" Then
                title1 = CStr(CStr(Me.cbtitle.Text))
            ElseIf CStr(CStr(Me.cbtitle.Text)) = "Others" Then
                title1 = Me.txtitle.Text
            End If

            'numERfixed,numEEfixed
            myComm.CommandText = "update tmpIEMemberData_2 set txtFirstname ='" & Me.txtfname.Text & "', txtOtherNames= '" & txtMname.Text & "', txtSurname='" & txtsurname.Text & "', txtFormerSurname ='" & txtPLname.Text & "', txtTitle ='" & title & "', dteDOB ='" & dob & "', txtSex='" & CbSex.Text & "',txtMaritalStatus ='" & cbMstatus.Text & "', txtNationality= 'Nigeria',txtIDNo='" & txtIDNo.Text & "', txtEMailAddress ='" & txtemail.Text & "', txtOfficePhone='" & txtophone.Text & "',txtCellPhone='" & txtmphone.Text & "',numSalary ='" & Convert.ToDouble(txtAnnualSal.Text) & "', numEEfixed ='" & Convert.ToDouble(txtEECont.Text) & "', numERfixed ='" & Convert.ToDouble(txtERCont.Text) & "',txtResidAddr1='" & txtaddress.Text & "',txtResidAddr2='" & Me.txtaddress2.Text & "',txtResidAddr3='" & Me.txtaddress3.Text & "',  txtERCode='" & txtEmpCode.Text & "',txtStep='" & txtSalStep.Text & "',txtGradeLevel='" & txtGrade.Text & "',numHousing ='" & txtYrhouseallow.Text & "',numTransport='" & txtYrTransAllow.Text & "',txtOfficeAddress1 ='" & txtOrgAddress.Text & "',txtOfficeAddress2 ='" & txtOrgAddress2.Text & "', txtOfficeTown='" & txtOrgAddress3.Text & "', numRetirementAge ='" & txtRetireAge.Text & "', numOtherAllowance='" & txtOtherAllow.Text & "',numTotalContribution ='" & txttotalCont.Text & "', txtNameOfOrganisation ='" & txtOrg.Text & "',dteDateConfirmed='" & doc & "', dteFirstEmployment ='" & doe & "',txtPostalCode='" & txtStateCode.Text & "',txtPostalCity='" & txtLGACode.Text & "', txtResidCode='" & txtStateCode2.Text & "',txtResidCity='" & txtLGACode2.Text & "',txtSalaryScale='" & txtSalScale.Text & "',txtTaxOffice='" & cbStatePosting.SelectedValue & "', txtDepSurname='" & txtsurname1.Text & "', txtDepFirstname='" & txtfname1.Text & "',txtDepMiddleName='" & txtMname1.Text & "', txtDepTitle='" & title1 & "',txtDepSex='" & cbSex2.Text & "',txtDepAddr1='" & txtCaddress.Text & "',txtDepAddr2='" & txtCaddress1.Text & "',txtDepTown='" & txttow2.Text & "',txtDepType='" & cbrelation.Text & "',txtDepEmail='" & txtemail2.Text & "',txtDepPhone='" & txtmphone2.Text & "', txtDepState ='" & txtStateCode3.Text & "' ,txtDepLga='" & txtLGACode3.Text & "',txtOfficeState='" & txtStateCode4.Text & "', txtOfficeLGA ='" & txtLGACode4.Text & "',blnMilitary='" & btn & "',txtJobTitle = '" & RTrim(LTrim(txtdesignation.Text)) & "', txtMemberNo = '" & txtfileno.Text & "' where pkiIEMemberDataID='" & Convert.ToDouble(fkID) & "' "

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            'moving record to temporary table 2


            '''''correcct '''''''b4 wale requested modification'''''''''''''
            'myComm.CommandText = "insert into tmpIEMemberData select * from tmpIEMemberData_2 where pkiIEMemberDataID='" & Convert.ToDouble(fkID) & "' "
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()

            '''''correcct '''''''b4 wale requested modification'''''''''''''


            myComm.CommandText = "insert into tmpIEMemberData  ([pkiIEMemberDataID],[fkiClientID],[fkiMemberID],[txtMemberNo],[txtFirstname],[txtOtherNames],[txtSurname],[txtFormerSurname],[txtTitle],[txtPaypoint],[txtCategory],[dteDOB],[dteDJF],[dteDPS],[dteFirstEmployment],[txtSex],[txtMaritalStatus],[numSalary],[numRiskSalary],[numEERate],[numEEDeemedRate],[numERRate],[numEEFixed],[numEEDeemedFixed],[numERFixed],[txtNationality],[txtIDNo],[txtTaxNo],[txtTaxOffice],[txtHomePhoneCode],[txtHomePhone],[txtOfficePhoneCode],[txtOfficePhone],[txtCellPhone],[txtFaxCode],[txtFax],[txtEMailAddress],[txtJobTitle],[txtNotes],[txtPostalAddr1],[txtPostalAddr2],[txtPostalAddr3],[txtPostalCity],[txtPostalCode],[txtPostalCountry],[txtResidAddr1],[txtResidAddr2],[txtResidAddr3],[txtResidCity],[txtResidCode],[txtResidCountry],[txtRiskPolicy1],[numChosenMultipleSalary1],[numChosenPercentageSalary1],[txtRiskPolicy2],[numChosenMultipleSalary2],[numChosenPercentageSalary2],[txtRiskPolicy3],[numChosenMultipleSalary3],[numChosenPercentageSalary3],[txtRiskPolicy4],[numChosenMultipleSalary4],[numChosenPercentageSalary4],[txtRiskPolicy5],[numChosenMultipleSalary5],[numChosenPercentageSalary5],[txtInvestmentProduct1],[numInvestmentPercentage1],[txtInvestmentProduct2],[numInvestmentPercentage2],[txtInvestmentProduct3],[numInvestmentPercentage3],[txtInvestmentProduct4],[numInvestmentPercentage4],[txtInvestmentProduct5],[numInvestmentPercentage5],[fkiRecordID],[fkiRecordID2],[numFactor],[txtAccnHolder],[txtAccnNumber],[txtAccnBranch],[txtAltID],[numNetEECon],[numNetERCon],[numAccumEE],[numAccumER],[dteLastChange],[fkiLastChangePersonID],[fkiImportedClientID],[numBasic],[numHousing],[numTransport],[txtDepSurname],[txtDepFirstname],[txtDepMiddleName],[txtDepTitle],[txtDepSex],[txtDepAddr1],[txtDepAddr2],[txtDepTown],[txtDepState],[txtDepType],[txtDepEmail],[txtDepPhone],[txtImage1],[txtImage2],[txtImage3],[txtImage4],[txtDepLga],[txtPostingLocation],[txtpostingState],[dteconfirmdate],[txtSalaryScale],[txtGradeLevel],[txtStep],[dteDepDOB],[txtERCode],[imgPictureData],[imgSignature],[imgLThumbData],[imgRThumbData],[imgSignatureData],[txtOfficeAddress1],[txtOfficeAddress2],[txtOfficeTown],[txtOfficeState],[txtOfficeLGA],[blnMilitary],[numRetirementAge],[numOtherAllowance],[blnPostal],[numTotalContribution],[txtNameOfOrganisation],[txtOfficeEmail],[dteDateConfirmed],[dteDateFirstEmployed],[txtPFACode],[txtBranchLocationPosting],[txtEmployerRCNo],[txtStatInfo],[txtStatePosting],[txtFormID])           select [pkiIEMemberDataID],[fkiClientID],[fkiMemberID],[txtMemberNo],[txtFirstname],[txtOtherNames],[txtSurname],[txtFormerSurname],[txtTitle],[txtPaypoint],[txtCategory],[dteDOB],[dteDJF],[dteDPS],[dteFirstEmployment],[txtSex],[txtMaritalStatus],[numSalary],[numRiskSalary],[numEERate],[numEEDeemedRate],[numERRate],[numEEFixed],[numEEDeemedFixed],[numERFixed],[txtNationality],[txtIDNo],[txtTaxNo],[txtTaxOffice],[txtHomePhoneCode],[txtHomePhone],[txtOfficePhoneCode],[txtOfficePhone],[txtCellPhone],[txtFaxCode],[txtFax],[txtEMailAddress],[txtJobTitle],[txtNotes],[txtPostalAddr1],[txtPostalAddr2],[txtPostalAddr3],[txtPostalCity],[txtPostalCode],[txtPostalCountry],[txtResidAddr1],[txtResidAddr2],[txtResidAddr3]      ,[txtResidCity],[txtResidCode],[txtResidCountry],[txtRiskPolicy1],[numChosenMultipleSalary1],[numChosenPercentageSalary1],[txtRiskPolicy2],[numChosenMultipleSalary2],[numChosenPercentageSalary2],[txtRiskPolicy3],[numChosenMultipleSalary3],[numChosenPercentageSalary3],[txtRiskPolicy4],[numChosenMultipleSalary4],[numChosenPercentageSalary4],[txtRiskPolicy5],[numChosenMultipleSalary5],[numChosenPercentageSalary5],[txtInvestmentProduct1],[numInvestmentPercentage1],[txtInvestmentProduct2],[numInvestmentPercentage2],[txtInvestmentProduct3],[numInvestmentPercentage3],[txtInvestmentProduct4],[numInvestmentPercentage4],[txtInvestmentProduct5],[numInvestmentPercentage5],[fkiRecordID],[fkiRecordID2],[numFactor],[txtAccnHolder],[txtAccnNumber],[txtAccnBranch],[txtAltID],[numNetEECon],[numNetERCon],[numAccumEE],[numAccumER],[dteLastChange],[fkiLastChangePersonID],[fkiImportedClientID],[numBasic],[numHousing],[numTransport],[txtDepSurname],[txtDepFirstname],[txtDepMiddleName],[txtDepTitle],[txtDepSex],[txtDepAddr1],[txtDepAddr2],[txtDepTown],[txtDepState],[txtDepType],[txtDepEmail],[txtDepPhone],[txtImage1],[txtImage2],[txtImage3],[txtImage4],[txtDepLga],[txtPostingLocation],[txtpostingState],[dteconfirmdate],[txtSalaryScale],[txtGradeLevel],[txtStep],[dteDepDOB],[txtERCode],[imgPictureData],[imgSignature],[imgLThumbData],[imgRThumbData],[imgSignatureData],[txtOfficeAddress1],[txtOfficeAddress2],[txtOfficeTown],[txtOfficeState],[txtOfficeLGA],[blnMilitary],[numRetirementAge],[numOtherAllowance],[blnPostal],[numTotalContribution],[txtNameOfOrganisation],[txtOfficeEmail],[dteDateConfirmed],[dteDateFirstEmployed],[txtPFACode],[txtBranchLocationPosting],[txtEmployerRCNo],[txtStatInfo],[txtStatePosting],[txtFormID] from tmpIEMemberData_2 where pkiIEMemberDataID = '" & Convert.ToDouble(fkID) & "' "

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            ',[AbbyBatchNo]
            'inserting records in the audit table

            ' Dim d_ate As Date = DateTime.Now


            ' deleting record from temporary table 1
            'myComm = New SqlClient.SqlCommand
            'myComm.CommandText = "delete from tmpIEMemberData_2 where pkiIEMemberDataID ='" & Convert.ToDouble(fkID) & "' "
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()



            'Abby_BatchNo


            'myComm.CommandText = "insert into EVerification_Audit (BatchNo,FormRef,taskID,U_ser,DateVerified,AbbyBatchNo) values('" & txtBatchNo.Text & "','" & formno & "','" & txtaskID.Text & "','" & UName & "','" & CDate(Format(d_ate, "hh:mm:ss M/d/yyyy")) & "','" & Abby_BatchNo & "') "

            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()
            'myCon.Close()


            'newentry()
            'Me.pnlData.Show()

        Else

            MsgBox("Record Already Verified...", MsgBoxStyle.Information)
            newentry()
            pnlPreview.SendToBack()
            pnlData.Show()
            Exit Sub

        End If



        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        myComm = myCon.CreateCommand
        myComm.CommandText = "select * from tmpIEMemberData where txtFormID = '" & formno & "'"
        daUser.SelectCommand = myComm
        daUser.Fill(dsUser, "tmpIEMemberData")
        dtUser = dsUser.Tables("tmpIEMemberData")

        If dtUser.Rows.Count > 0 Then

            Dim d_ate As Date = DateTime.Now

            'myComm = New SqlClient.SqlCommand
            'myComm.CommandText = "delete from tmpIEMemberData_2 where pkiIEMemberDataID ='" & Convert.ToDouble(fkID) & "' "
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()
            'Abby_BatchNo


            myComm.CommandText = "insert into EVerification_Audit (BatchNo,FormRef,taskID,U_ser,DateVerified,AbbyBatchNo) values('" & txtBatchNo.Text & "','" & formno & "','" & txtaskID.Text & "','" & UName & "','" & CDate(Format(d_ate, "hh:mm:ss M/d/yyyy")) & "','" & Abby_BatchNo & "') "

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()


            newentry()
            Me.pnlData.Show()


        End If

        myCon.Close()





    End Sub

    Private Sub txttow2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        get_state3()
    End Sub
    Private Function check_Address_Length(ByVal address1 As String, ByVal address2 As String, ByVal address3 As String) As Boolean

        Dim tLength As Integer = 50
        Dim iLen As Integer = 0
        iLen = address1.Length + address2.Length + address3.Length

        If iLen > tLength Then
            Return False
        Else
            Return True
        End If


    End Function

    Private Function check_state_match_LGA(ByVal stateCode As String, ByVal LGACode As String) As Boolean

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select lgaCode from prgstate a,prgLGA b where a.stateID = b.stateID and symbol = '" & stateCode & "' and lgaCode in ('" & LGACode & "') "

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgLGA")
            dtUser = dsUser.Tables("prgLGA")

            If dtUser.Rows.Count = 1 Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Function

    Private Sub get_state3()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbstate2.Items.Clear()
        Me.cbState3.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "SELECT Name,Symbol FROM prgstate where THE_COUNTRY_FK = '" & Me.cbNationality.SelectedValue & "' order by Name "

            cmdUser.CommandText = "SELECT Name FROM prgstate where THE_COUNTRY_FK = '" & Me.lblCountryID.Text & "' order by Name "

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbState3.Items.Add(dtUser.Rows(i).Item(0))


                'cbState3.DataSource = dtUser
                'cbState3.DisplayMember = "Name"
                'cbState3.ValueMember = "Symbol"
                'cbState3.SelectedIndex = -1

            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub


    Private Sub get_LGA3()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbLGA3.Items.Clear()
        txtLGACode3.Text = ""
        ' cbLGA3.Text = ""
        Try
            cmdUser = conn.CreateCommand
            ' cmdUser.CommandText = "SELECT NAME FROM prglga where stateid = ( select stateID from prgstate where Name = '" & LTrim(RTrim(Me.cbState3.Text)) & "')"

            cmdUser.CommandText = "SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode3.Text & "' order by NAME"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLGA3.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_state4()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbState4.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Name FROM prgstate where THE_COUNTRY_FK = '" & Me.lblCountryID.Text & "' order by Name "

            ' cmdUser.CommandText = "SELECT Name FROM prgstate where THE_COUNTRY_FK = '" & Me.cbNationality.SelectedValue & "' order by Name "

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbState4.Items.Add(dtUser.Rows(i).Item(0))

                'cbState4.DataSource = dtUser
                'cbState4.DisplayMember = "Name"
                'cbState4.ValueMember = "Symbol"
                'cbState4.SelectedIndex = -1


            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_LGA4()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbLGA4.Items.Clear()
        txtLGACode4.Text = ""
        Try
            cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "SELECT NAME FROM prglga where stateid = ( select stateID from prgstate where symbol = '" & LTrim(RTrim(Me.txtStateCode4.Text)) & "')"

            cmdUser.CommandText = "SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode4.Text & "' order by NAME"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLGA4.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Function Set_StatePosting(ByVal state As String) As String

        Dim sql As String = ""
        Dim contt_string As String = "data Source=p-enpower;Initial Catalog=Enpower;User ID=ibs;Pwd=vaug"
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        Dim statename As String = ""
        cmdUser = conn.CreateCommand
        Try
            sql = "select NAME from prgstate where symbol ='" & state & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            statename = dtUser.Rows(i).Item("NAME")
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
        Return statename


    End Function

    Private Sub get_stateposting()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
       
        cbStatePosting.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select NAME, symbol from prgstate where THE_COUNTRY_FK = '145' order by Name "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                ' Me.cbStatePosting.Items.Add(dtUser.Rows(i).Item(0))

                cbStatePosting.DataSource = dtUser
                cbStatePosting.DisplayMember = "NAME"
                cbStatePosting.ValueMember = "symbol"
                cbStatePosting.SelectedIndex = -1


            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub



    Private Sub Match_Status2()
        If CStr(CStr(Me.cbtitle2.Text)) = "MISS" And Me.cbSex2.Text = "M" Then

            ErrorProvider1.SetError(Me.cbSex2, "Select Correct Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbSex2, "")
        End If
        If CStr(CStr(Me.cbtitle2.Text)) = "MRS" And Me.cbSex2.Text = "M" Then
            ErrorProvider1.SetError(Me.cbSex2, "Select Correct Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbSex2, "")
        End If
        If CStr(CStr(Me.cbtitle2.Text)) = "MS" And Me.cbSex2.Text = "F" Then

            ErrorProvider1.SetError(Me.cbSex2, "Select Correct Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbSex2, "")
            'Me.btnSave.Enabled = True
        End If
        If CStr(CStr(Me.cbtitle2.Text)) = "MR" And Me.cbSex2.Text = "F" Then

            ErrorProvider1.SetError(Me.cbSex2, "Select Correct Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            'Me.btnSave.Enabled = True
            ErrorProvider1.SetError(Me.cbSex2, "")
        End If
    End Sub
    Private Sub Match_Status()
        valstatus = 0


        If Me.CbSex.Text = "" Then

            ErrorProvider1.SetError(Me.CbSex, "Select Participant's Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If

        If Me.cbMstatus.Text = "" Then

            ErrorProvider1.SetError(Me.cbMstatus, "Select Participant's Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbMstatus, "")
        End If


        If CStr(Me.cbtitle.Text) = "Others" And Me.txtitle.Text = "" Then

            ErrorProvider1.SetError(Me.txtitle, "Please Enter the Appropriate Title")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtitle, "")
        End If

        If CStr(Me.cbtitle2.Text) = "Others" And Me.txtitle1.Text = "" Then

            ErrorProvider1.SetError(Me.txtitle1, "Please Enter the Appropriate Title")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtitle1, "")
        End If


        If CStr(Me.cbtitle.Text) = "ALHAJI" And Me.CbSex.Text = "F" Then

            ErrorProvider1.SetError(Me.CbSex, "Select the correct sex for participant")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If

        If CStr(Me.cbtitle.Text) = "MR" And Me.CbSex.Text = "F" Then

            ErrorProvider1.SetError(Me.CbSex, "Select the correct sex for participant")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If
        If CStr(Me.cbtitle.Text) = "MS" And Me.CbSex.Text = "F" Then
            ErrorProvider1.SetError(Me.CbSex, "Select the correct sex for participant")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If
       
        If CStr(Me.cbtitle.Text) = "MRS" And Me.cbMstatus.Text = "S" Then
            ErrorProvider1.SetError(Me.CbSex, "Select Correct Marital Status")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If

        If CStr(CStr(Me.cbtitle.Text)) = "MRS" And Me.CbSex.Text = "M" Then
            ErrorProvider1.SetError(Me.CbSex, "Select The Correct Sex For The Participant")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If

        If CStr(CStr(Me.cbtitle.Text)) = "MISS" And Me.CbSex.Text = "M" Then
            ErrorProvider1.SetError(Me.CbSex, "Select The Correct Sex For The Participant")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If

        If CStr(CStr(Me.cbtitle.Text)) = "MISS" And Me.cbMstatus.Text = "M" Then
            ErrorProvider1.SetError(Me.CbSex, "Select Correct Marital Status")
            Me.btnSave.Enabled = False
            valstatus = 1
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If

    End Sub
    Private Sub finallcheck()
        Match_Status()
        Match_Status2()

        Dim v As New VEnrollment
        valstatusDOB = 0
        v.BDate = CDate(Me.txtDOB.Text)
        If valstatusDOB = 1 Then
            ErrorProvider1.SetError(Me.txtDOB, "Age must be positive and greater than 15")
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDOB, "")
        End If






        'If Me.txtfileno.Text = "" Then
        '    ErrorProvider1.SetError(Me.txtfileno, "Information is Required...")
        '    Me.btnNext.Enabled = False
        '    txtfileno.Focus()
        '    Exit Sub
        'Else
        '    ErrorProvider1.SetError(Me.txtfileno, "")
        'End If



        If Me.txtOrg.Text = "" Then
            ErrorProvider1.SetError(Me.txtOrg, "Information is Required...")
            Me.btnNext.Enabled = False
            txtOrg.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtOrg, "")
        End If



        If Me.txtsurname1.Text = "" Then
            ErrorProvider1.SetError(Me.txtsurname1, "Information is Required...")
            Me.btnNext.Enabled = False
            txtsurname1.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtsurname1, "")
        End If



        If Me.txtfname1.Text = "" Then
            ErrorProvider1.SetError(Me.txtfname1, "Information is Required...")
            Me.btnNext.Enabled = False
            txtfname1.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtfname1, "")
        End If


        'If Me.txtMname1.Text = "" Then
        '    ErrorProvider1.SetError(Me.txtMname1, "Information is Required...")
        '    Me.btnNext.Enabled = False
        '    txtMname1.Focus()
        '    Exit Sub
        'Else
        '    ErrorProvider1.SetError(Me.txtMname1, "")
        'End If


        If Me.cbSex2.Text = "" Then
            ErrorProvider1.SetError(Me.cbSex2, "Information is Required...")
            Me.btnNext.Enabled = False
            cbSex2.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbSex2, "")
        End If


        If Me.txtCaddress.Text = "" Then
            ErrorProvider1.SetError(Me.txtCaddress, "Information is Required...")
            Me.btnNext.Enabled = False
            txtCaddress.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtCaddress, "")
        End If


        If Me.txtCaddress1.Text = "" Then
            ErrorProvider1.SetError(Me.txtCaddress1, "Information is Required...")
            Me.btnNext.Enabled = False
            txtCaddress1.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtCaddress1, "")
        End If

        If Me.txttow2.Text = "" Then
            ErrorProvider1.SetError(Me.txttow2, "Information is Required...")
            Me.btnNext.Enabled = False
            txttow2.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txttow2, "")
        End If




        If check_Address_Length(txtCaddress.Text, txtCaddress1.Text, "") = False Then

            ErrorProvider1.SetError(Me.txtCaddress, "Information Required for the address should not be more than 50 characters...")
            btnNext.Enabled = False
            Exit Sub

        Else
            ErrorProvider1.SetError(Me.txtCaddress, "")
        End If






        If check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then
            ErrorProvider1.SetError(Me.txtOrgAddress, "Information Required for the address should not be more than 50 characters...")
            btnNext.Enabled = False
            Exit Sub

        Else
            ErrorProvider1.SetError(Me.txtOrgAddress, "")
        End If


        If check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then
            ErrorProvider1.SetError(Me.txtCaddress, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtCaddress, "")
        End If


        If check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then
            ErrorProvider1.SetError(Me.txtaddress, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtaddress, "")
        End If


        If cbrelation.Text = "" Then
            ErrorProvider1.SetError(Me.cbrelation, "Information is Required...")
            Me.btnNext.Enabled = False
            cbrelation.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbrelation, "")
        End If




        If cbEmployers.Text = "" Then
            ErrorProvider1.SetError(Me.cbEmployers, "Information is Required...")
            Me.btnNext.Enabled = False
            cbEmployers.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbEmployers, "")

        End If


        If cbStatePosting.Text = "" Then
            ErrorProvider1.SetError(Me.cbStatePosting, "Select Posting State")
            Me.btnNext.Enabled = False
            cbStatePosting.Focus()
            ' MsgBox("Select Posting State")

        Else
            ErrorProvider1.SetError(Me.cbStatePosting, "")
        End If
        'If Me.cbstate.Text = "" Or cbstate2.Text = "" Or cbState3.Text = "" Or cbState4.Text = "" Then
        '    MsgBox("Enter State Where Necessary")
        '    Me.btnNext.Enabled = False
        '    Exit Sub
        'Else
        'End If

        If Me.txtStateCode.Text = "" Or txtStateCode2.Text = "" Or txtStateCode3.Text = "" Or txtStateCode4.Text = "" Then
            MsgBox("Enter State Where Necessary")
            Me.btnNext.Enabled = False
            Exit Sub
        Else
        End If

        If LTrim(RTrim(txtStateCode.Text)).Length > 2 Or LTrim(RTrim(txtStateCode2.Text)).Length > 2 Or LTrim(RTrim(txtStateCode3.Text)).Length > 2 Or LTrim(RTrim(txtStateCode4.Text)).Length > 2 Then
            MsgBox("State Code Cannot Exit Two Characters", MsgBoxStyle.Information)
            Me.btnNext.Enabled = False
            Exit Sub
        Else
        End If

        If Me.txtLGACode.Text = "" Or txtLGACode2.Text = "" Or txtLGACode3.Text = "" Or txtLGACode4.Text = "" Then
            MsgBox("Enter Local Government Where Necessary")
            Me.btnNext.Enabled = False
            Exit Sub
        Else
        End If

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        '''''''modification on state_lga validation 19/03/2012''''''
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        If check_state_match_LGA(txtStateCode.Text, txtLGACode.Text) = False Then
            ErrorProvider1.SetError(Me.cbstate, "Select State and Correct LGA...")
            Me.btnNext.Enabled = False
            cbstate.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbstate, "")
        End If

        If check_state_match_LGA(txtStateCode2.Text, txtLGACode2.Text) = False Then
            ErrorProvider1.SetError(Me.cbstate2, "Select State and Correct LGA...")
            Me.btnNext.Enabled = False
            cbstate2.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbstate2, "")
        End If

        If check_state_match_LGA(txtStateCode3.Text, txtLGACode3.Text) = False Then
            ErrorProvider1.SetError(Me.cbState3, "Select State and Correct LGA...")
            Me.btnNext.Enabled = False
            cbState3.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbState3, "")
        End If

        If check_state_match_LGA(txtStateCode4.Text, txtLGACode4.Text) = False Then
            ErrorProvider1.SetError(Me.cbState4, "Select State and Correct LGA...")
            Me.btnNext.Enabled = False
            cbState4.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbState4, "")
        End If

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        '''''''modification on state_lga validation 19/03/2012''''''
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

      








        If Me.txttotalCont.Text = "" Then
            'MsgBox("Enter Value For Total Contribution")
            ErrorProvider1.SetError(Me.txttotalCont, "Enter Value For Total Contribution")
            Me.btnNext.Enabled = False
            txttotalCont.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txttotalCont, "")
        End If


        If Me.txtdesignation.Text = "" Then
            'MsgBox("Enter Value For Total Contribution")
            ErrorProvider1.SetError(Me.txtdesignation, "Information is Required...")
            Me.btnNext.Enabled = False
            txtdesignation.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtdesignation, "")
        End If



        If Me.txtAnnualSal.Text = "" Then
            'MsgBox("Enter Value For Annual Contribution")
            ErrorProvider1.SetError(Me.txtAnnualSal, "Enter Value For Total Contribution")
            Me.btnNext.Enabled = False
            txtAnnualSal.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtAnnualSal, "")
        End If
        If Me.txtEECont.Text = "" Then
            '  MsgBox("Enter Value For Employee Contribution")
            ErrorProvider1.SetError(Me.txtEECont, "Enter Value For Total Contribution")
            Me.btnNext.Enabled = False
            txtEECont.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtEECont, "")
        End If
        If Me.txtERCont.Text = "" Then
            '  MsgBox("Enter Value For Employer Contribution")
            ErrorProvider1.SetError(Me.txtERCont, "Enter Value For Total Contribution")
            Me.btnNext.Enabled = False
            txtERCont.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtERCont, "")
        End If





        If CDate(Me.txtdateEmployment.Value) > Now() Then
            ErrorProvider1.SetError(Me.txtdateEmployment, "Employment Date Must not be in future")
            Me.btnNext.Enabled = False
            txtdateEmployment.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtdateEmployment, "")
        End If

        If CDate(Format(txtdateEmployment.Value, "M/d/yyyy")) = CDate(Format(Now(), "M/d/yyyy")) Then
            ErrorProvider1.SetError(Me.txtdateEmployment, "Employment Date Cannot be a Current Date..")
            Me.btnNext.Enabled = False
            txtdateEmployment.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtdateEmployment, "")
        End If






        If CDate(Me.txtDateConfirm.Value) > Now() Then
            ErrorProvider1.SetError(Me.txtDateConfirm, "Confirmation Date Must not be in future")
            Me.btnNext.Enabled = False
            txtDateConfirm.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDateConfirm, "")
        End If

        If CDate(Format(txtDateConfirm.Value, "M/d/yyyy")) = CDate(Format(Now(), "M/d/yyyy")) Then
            ErrorProvider1.SetError(Me.txtDateConfirm, "Confirmation Date Cannot be a Current Date..")
            Me.btnNext.Enabled = False
            txtDateConfirm.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDateConfirm, "")
        End If



        If txtBatchNo.Text = "" Then

            ErrorProvider1.SetError(Me.txtBatchNo, "Enter Batch No For the Form...")
            Me.btnNext.Enabled = False
            txtBatchNo.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtBatchNo, "")
        End If



        If Me.txtEmpCode.Text = "" Then
            ' MsgBox("Enter Employer Code/Suplan ID For the Form...")
            ErrorProvider1.SetError(Me.txtEmpCode, "Enter Employer Code/Suplan ID For the Form...")
            Me.btnNext.Enabled = False
            txtEmpCode.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtEmpCode, "")
        End If

        If CDate(Format(Me.txtDateConfirm.Value, "M/d/yyyy")) = CDate(Format(Now(), "M/d/yyyy")) Then
            '   MsgBox("Confirmation Date Cannot be a Current Date..", , "Verification")
            ErrorProvider1.SetError(Me.txtDateConfirm, "Confirmation Date Cannot be a Current Date..")
            txtDateConfirm.Focus()
            Me.btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDateConfirm, "")
        End If

        If CDate(Me.txtDateConfirm.Value) > Now() Then
            '  MsgBox("Employment Date Must not be in future")
            ErrorProvider1.SetError(Me.txtDateConfirm, "Employment Date Must not be in future")
            txtDateConfirm.Focus()
            Me.btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDateConfirm, "")
        End If




        txtitle.Text = UCase(txtitle.Text)
        Dim title As String = (LTrim(RTrim(Me.txtitle.Text)))
        Select Case title
            Case Is = "MR"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Is = "MRS"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Is = "MS"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Is = "MISS"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Is = "DR"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Is = "ALHAJI"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Is = "CHIEF"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
                Me.btnSave.Enabled = False
                Exit Sub
            Case Else
                ErrorProvider1.SetError(Me.cbtitle, "")
        End Select




        txtitle1.Text = UCase(txtitle1.Text)
        Dim title1 As String = (LTrim(RTrim(Me.txtitle1.Text)))
        Select Case title1
            Case Is = "MR"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Is = "MRS"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Is = "MS"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Is = "MISS"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Is = "DR"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Is = "ALHAJI"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Is = "CHIEF"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
                Me.btnNext.Enabled = False
                Exit Sub
            Case Else
                ErrorProvider1.SetError(Me.cbtitle2, "")
        End Select


        If valstatus = 1 Or valstatusDOB = 1 Then
            Exit Sub
        Else
        End If
        'Me.btnSave.Enabled = True
        btnNext.Enabled = True

    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Private Sub btnNext_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        newentry()
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        newentry1()
    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub



    Private Sub txtBatchNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If System.Char.IsNumber(Me.txtBatchNo.Text) = True Then
            Exit Sub
        Else
            MsgBox("Enter Numbers Only...")
            txtBatchNo.Text = ""
        End If
    End Sub

    Private Sub txtOrgAddress2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnBack_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Me.pnlData.Visible = True
        Me.pnlPreview.Visible = False
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        Dim a As Integer = Len(LTrim(RTrim(Me.txtFormNo.Text)))
        Select Case a
            Case Is = "1"
                formno = "00000000" & Me.txtFormNo.Text
            Case Is = "2"
                formno = "0000000" & Me.txtFormNo.Text
            Case Is = "3"
                formno = "000000" & Me.txtFormNo.Text
            Case Is = "4"
                formno = "00000" & Me.txtFormNo.Text
            Case Is = "5"
                formno = "0000" & Me.txtFormNo.Text
            Case Is = "6"
                formno = "000" & Me.txtFormNo.Text
            Case Is = "7"
                formno = "00" & Me.txtFormNo.Text
            Case Is = "8"
                formno = "0" & Me.txtFormNo.Text
            Case Is = "9"
                formno = Me.txtFormNo.Text
        End Select
        formno = Me.txtPFACode.Text + Me.txtAgentCode.Text + formno

        If Me.txtBatchNo.Text = "" Or Me.txtaskID.Text = "" Then
            MsgBox("Please Enter a the Batch-No and the task ID as approapriate...")
            Exit Sub
        End If


        If checkFormRef(formno) = True Then

            MsgBox("Form Already Exist In the System...Please Escalate.", MsgBoxStyle.Information)
            Me.txtFormNo.Text = ""
            Me.txtAgentCode.Text = ""
            Me.txtaskID.Text = ""
            Me.txtBatchNo.Text = ""
            Exit Sub

        ElseIf checkFormRef2(formno) = True Then

            MsgBox("Form Already Exist In the System...Please Escalate.")
            Me.txtFormNo.Text = ""
            Me.txtAgentCode.Text = ""
            Me.txtaskID.Text = ""
            Me.txtBatchNo.Text = ""
            Exit Sub

        Else

            load_data()

        End If

        GroupBox2.Enabled = False

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        GroupBox6.Enabled = False
        newentry()
        GroupBox2.Enabled = True
    End Sub

    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click

        Dim title As String = ""
        Dim empName As String = ""
        If CStr(CStr(Me.cbtitle.Text)) <> "Others" Then
            title = CStr(CStr(Me.cbtitle.Text))
        ElseIf CStr(CStr(Me.cbtitle.Text)) = "Others" Then
            title = Me.txtitle.Text
        End If



        Me.pnlPreview.Visible = True
        Me.pnlData.Visible = False
        Me.lblName.Text = title + "  " + Me.txtsurname.Text + ",  " + Me.txtfname.Text + "  " + Me.txtMname.Text
        empName = txtOrg.Text
        Me.lblCompName.Text = empName.Replace("&", "&&")
        Me.lblCompAddy1.Text = Me.txtOrgAddress.Text
        Me.lblCompAddy2.Text = Me.txtOrgAddress2.Text
        Me.lblTown.Text = Me.txtOrgAddress3.Text
        Me.lblLGA.Text = Me.cbLGA4.Text
        Me.lblState.Text = Me.cbState4.Text

    End Sub
    Private Sub txtaskID_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtaskID.LostFocus


        Me.txtaskID.Text = UCase(txtaskID.Text)
        Dim t As String = Me.txtaskID.Text
        If t.StartsWith("T") And t.Length = 11 Then
        Else
            MsgBox("Task ID Not in the Right Syntax..", MsgBoxStyle.Information)
            Me.txtaskID.Text = ""
            Exit Sub
        End If


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=enpower;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        Try
            sql = "select * from EVerification_Audit where taskID ='" & LTrim(RTrim(Me.txtaskID.Text)) & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "EVerification_Audit")
            dtUser = dsUser.Tables("EVerification_Audit")
            If dtUser.Rows.Count > 0 Then
                MsgBox("Task ID already Exist...")
                Me.txtaskID.Text = ""
                Exit Sub
            End If
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub





    Private Sub txtaskID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtaskID.TextChanged

    End Sub

    Private Sub txtBatchNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBatchNo.LostFocus


        If Me.txtBatchNo.Text = "" Then
            Exit Sub
        Else
            Me.btnSearch.Enabled = True
        End If


    End Sub

    Private Sub cbtitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbtitle.LostFocus

        Dim v As New VEnrollment
        Me.cbtitle.Text = UCase(cbtitle.Text)
        v.PAdata = CStr(CStr(Me.cbtitle.Text))
        If CStr(cbtitle.Text) = "Others" Then
            Me.txtitle.Enabled = True
        ElseIf CStr(cbtitle.Text) = "" Then
            Me.txtitle.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle, "Please Select Title")
            Exit Sub
        Else
            Me.txtitle.Text = ""
            Me.txtitle.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle, "")
        End If




    End Sub

    Private Sub CbSex_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles CbSex.LostFocus

        Dim v As New VEnrollment
        Me.CbSex.Text = UCase(CbSex.Text)
        v.PAdata = CStr(Me.CbSex.Text)

        If Me.CbSex.Text = "" Then

            ErrorProvider1.SetError(Me.CbSex, "Select Participant's Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.CbSex, "")
        End If


        Match_Status()
    End Sub

    Private Sub cbMstatus_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbMstatus.LostFocus

        If Me.cbMstatus.Text = "" Then
            ErrorProvider1.SetError(Me.cbMstatus, "Select Participant's Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbMstatus, "")
        End If

        Match_Status()

        'If valstatus = 1 Then

        'Else
        '    cbMstatus.BackColor = Color.White
        '    CbSex.BackColor = Color.White

        'End If
    End Sub

    Private Sub txtDOB_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDOB.LostFocus

        Dim v As New VEnrollment

        valstatusDOB = 0
        v.BDate = CDate(Me.txtDOB.Text)
        If valstatusDOB = 1 Then

            ErrorProvider1.SetError(Me.txtDOB, "Age must be positive and greater than 15")

        Else

            ErrorProvider1.SetError(Me.txtDOB, "")
        End If

    End Sub
    Private Sub cbNationality_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbNationality.LostFocus
        Dim v As New VEnrollment
      
        ' Me.lblCountryID.Text = ""
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select pkiCountryID from tblcountries where txtCountry = '" & LTrim(RTrim(CStr(Me.cbNationality.SelectedItem))) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblcountries")
            dtUser = dsUser.Tables("tblcountries")
            For i = 0 To dtUser.Rows.Count - 1
                Me.lblCountryID.Text = dtUser.Rows(i).Item(0).ToString
            Next

            Me.cbNationality.Text = UCase(cbNationality.Text)
            'v.PAdata = Me.cbNationality.Text
            v.PAdata = Me.lblCountryID.Text
            If valstatus = 1 Then

                ErrorProvider1.SetError(Me.cbNationality, "Information is Required...")
                Exit Sub
            Else
                ErrorProvider1.SetError(Me.cbNationality, "")
            End If

            get_state()
            'get_state2()
            'get_state3()
        Catch ex As Exception
            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        'conn.Close()
    End Sub
    Private Sub cbNationality_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbNationality.SelectedIndexChanged
        'Me.lblStateID.Text = ""
        'Me.lblLGAid.Text = ""
        'Me.txtStateCode.Text = ""
        'Me.txtLGACode.Text = ""
        'Me.cbstate.Text = ""
    End Sub
    Private Sub cbstate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbstate.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        Me.cbstate.Text = UCase(cbstate.Text)
        'v.PAdata = Me.cbstate.Text
        v.PAdata = Me.txtStateCode.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbstate, "Information is Required...")
            Exit Sub
        Else

            ErrorProvider1.SetError(Me.cbstate, "")
        End If
        'Me.lblStateID.Text = ""
        'Me.lblLGAid.Text = ""
        'Dim i As Integer
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'Try
        '    cmdUser = conn.CreateCommand
        '    cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(Me.cbstate.Text)) & "'"
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "prgstate")
        '    dtUser = dsUser.Tables("prgstate")
        '    For i = 0 To dtUser.Rows.Count - 1
        '        Me.lblStateID.Text = dtUser.Rows(i).Item("stateID").ToString
        '        Me.txtStateCode.Text = dtUser.Rows(i).Item("symbol").ToString
        '    Next
        '    get_LGA()
        'Catch ex As Exception
        '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        'End Try
        'conn.Close()
    End Sub


    Private Sub cbstate_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbstate.SelectedIndexChanged

        Dim v As New VEnrollment
        valstatus = 0
        Me.cbstate.Text = UCase(cbstate.Text)
        v.PAdata = Me.cbstate.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbstate, "Information is Required...")
            Exit Sub
        Else

            ErrorProvider1.SetError(Me.cbstate, "")
        End If


        Me.lblStateID.Text = ""
        Me.lblLGAid.Text = ""

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbstate.SelectedItem))) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                Me.lblStateID.Text = dtUser.Rows(i).Item("stateID").ToString
                Me.txtStateCode.Text = dtUser.Rows(i).Item("symbol").ToString

            Next

            get_LGA()
        Catch ex As Exception
            'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        ' conn.Close()



    End Sub

    Private Sub cbLGA_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbLGA.LostFocus


        Dim v As New VEnrollment
        valstatus = 0
        Me.cbLGA.Text = UCase(cbLGA.Text)
        'v.PAdata = Me.cbLGA.Text
        v.PAdata = Me.txtLGACode.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbLGA, "Information is Required...")
        Else

            ErrorProvider1.SetError(Me.cbLGA, "")
        End If
        Exit Sub



    End Sub
    Private Sub cbLGA_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA.SelectedIndexChanged
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            '    cmdUser.CommandText = "select LgaID,LgaCode from prglga where NAME = '" & LTrim(RTrim(CStr(Me.cbLGA.SelectedItem))) & "'"


            cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA.Text)) & "'"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.lblLGAid.Text = dtUser.Rows(i).Item("LgaID").ToString
                Me.txtLGACode.Text = dtUser.Rows(i).Item("LgaCode").ToString
            Next

            ' Me.txtLGACode.Text = Me.cbLGA.SelectedValue

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub cbstate2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbstate2.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        'v.PAdata = Me.cbstate2.Text
        Me.cbstate2.Text = UCase(cbstate2.Text)
        'v.PAdata = Me.cbstate2.Text
        v.PAdata = Me.txtStateCode2.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbstate2, "Information is Required...")
            Exit Sub
        Else

            ErrorProvider1.SetError(Me.cbstate2, "")
        End If
        ''Me.cbLGA2.Items.Clear()
        'Dim i As Integer
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'Try
        '    cmdUser = conn.CreateCommand
        '    cmdUser.CommandText = "select stateID from prgstate where Name = '" & LTrim(RTrim(Me.cbstate2.Text)) & "'"
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "prgstate")
        '    dtUser = dsUser.Tables("prgstate")
        '    For i = 0 To dtUser.Rows.Count - 1
        '        Me.lblStateID.Text = dtUser.Rows(i).Item("stateID").ToString
        '    Next
        '    get_LGA2()

        'Catch ex As Exception
        '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        'End Try
        'conn.Close()
    End Sub


    Private Sub cbstate2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbstate2.SelectedIndexChanged



        Dim v As New VEnrollment
        valstatus = 0
        'Me.cbstate2.Text = UCase(cbstate2.Text)
        '' v.PAdata = Me.cbstate2.Text
        'v.PAdata = Me.txtStateCode2.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.cbstate2, "Information is Required...")
        '    Exit Sub
        'Else

        '    ErrorProvider1.SetError(Me.cbstate2, "")
        'End If

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbstate2.SelectedItem))) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1

                Me.txtStateCode2.Text = dtUser.Rows(i).Item("symbol").ToString
            Next

          

            get_LGA2()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub
    Private Sub cbLGA2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbLGA2.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.cbLGA2.Text = UCase(cbLGA2.Text)
        'v.PAdata = Me.cbLGA2.Text
        v.PAdata = Me.txtLGACode2.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbLGA2, "Information is Required...")
        Else

            ErrorProvider1.SetError(Me.cbLGA2, "")
        End If

    End Sub




    Private Sub cbLGA2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA2.SelectedIndexChanged




        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            'CommandText = "select LgaID,LgaCode from prglga where NAME = '" & LTrim(RTrim(Me.cbLGA2.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode2.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA2.Text)) & "'"


            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtLGACode2.Text = dtUser.Rows(i).Item("LgaCode").ToString
            Next


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()




    End Sub
    Private Sub txtmphone_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtmphone.LostFocus


    End Sub

    Private Sub txtmphone_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmphone.TextChanged

    End Sub
    Private Sub txtemail_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtemail.LostFocus
        If txtemail.Text = "" Then
            grpNextKin.Enabled = True
            Exit Sub
        ElseIf txtemail.Text.IndexOf("@") < 0 And txtemail.Text.IndexOf(".") < 0 Then
            ErrorProvider1.SetError(Me.txtemail, "E-mail address not valid...")

            txtemail.Text = ""
        Else
            ErrorProvider1.SetError(Me.txtemail, "")
        End If
        grpNextKin.Enabled = True
    End Sub



    Private Sub txtemail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtemail.TextChanged

    End Sub
    Private Sub cbtitle2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbtitle2.LostFocus

        Dim v As New VEnrollment
        Me.cbtitle2.Text = UCase(cbtitle2.Text)
        v.PAdata = CStr(CStr(Me.cbtitle2.Text))
        If CStr(cbtitle2.Text) = "Others" Then
            Me.txtitle1.Enabled = True
        ElseIf CStr(cbtitle2.Text) = "" Then
            Me.txtitle1.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle2, "Please Select Title")
            Exit Sub
        Else
            Me.txtitle1.Text = ""
            Me.txtitle1.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle2, "")
        End If



    End Sub

    Private Sub cbtitle2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbtitle2.SelectedIndexChanged

        Dim v As New VEnrollment
        Me.cbtitle2.Text = UCase(cbtitle2.Text)
        v.PAdata = CStr(CStr(Me.cbtitle2.Text))
        If CStr(cbtitle2.SelectedItem) = "Others" Then
            Me.txtitle1.Enabled = True
        ElseIf CStr(cbtitle2.SelectedItem) = "" Then
            Me.txtitle1.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle2, "Please Select Title")
            Exit Sub
        Else
            Me.txtitle1.Text = ""
            Me.txtitle1.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle2, "")
        End If



    End Sub

    Private Sub cbSex2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbSex2.LostFocus

        valstatus = 0
        Match_Status2()

        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.cbSex2, "Select Correct Sex")
        'Else

        '    ErrorProvider1.SetError(Me.cbSex2, "")
        'End If


        Dim v As New VEnrollment
        Me.cbSex2.Text = UCase(cbSex2.Text)
        v.PAdata = CStr(Me.cbSex2.Text)

        If Me.cbSex2.Text = "" Then

            ErrorProvider1.SetError(Me.cbSex2, "Select Participant's Sex")
            Me.btnSave.Enabled = False
            valstatus = 1
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.cbSex2, "")
        End If




    End Sub



    Private Sub cbSex2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbSex2.SelectedIndexChanged

    End Sub
    Private Sub cbState3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbState3.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        Me.cbState3.Text = UCase(cbState3.Text)
        v.PAdata = Me.txtStateCode3.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbState3, "Information is Required...")
            Exit Sub
        Else

            ErrorProvider1.SetError(Me.cbState3, "")
        End If
        ' get_LGA3()
    End Sub

    Private Sub cbState3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbState3.SelectedIndexChanged
        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.cbState3.Text = UCase(cbState3.Text)
        ''v.PAdata = Me.cbState3.Text
        'v.PAdata = Me.txtStateCode3.Text
        'If valstatus = 1 Then
        '    ' cbState3.BackColor = Color.Red
        '    ErrorProvider1.SetError(Me.cbState3, "Information is Required...")
        '    Exit Sub
        'Else
        '    'cbState3.BackColor = Color.White
        '    ErrorProvider1.SetError(Me.cbState3, "")
        'End If
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbState3.SelectedItem))) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                ' Me.lblStateID.Text = dtUser.Rows(i).Item("stateID").ToString
                Me.txtStateCode3.Text = dtUser.Rows(i).Item("symbol").ToString
            Next
            get_LGA3()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub txtemail2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtemail2.LostFocus

        If txtemail2.Text = "" Then
            grpEmpRecords.Enabled = True
            grpPublic.Enabled = True
            grpPrivate.Enabled = True
            Exit Sub

        ElseIf txtemail2.Text.IndexOf("@") < 0 And txtemail2.Text.IndexOf(".") < 0 Then
            'MsgBox("E-mail address not valid...")
            ErrorProvider1.SetError(Me.txtemail2, "E-mail address not valid...")
            'txtemail2.Text = ""
        Else
            ErrorProvider1.SetError(Me.txtemail2, "")
        End If
        grpEmpRecords.Enabled = True
        grpPublic.Enabled = True
        grpPrivate.Enabled = True

    End Sub

    Private Sub cbState4_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbState4.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.cbState4.Text = UCase(cbState4.Text)
        'v.PAdata = Me.cbState4.Text
        v.PAdata = Me.txtStateCode4.Text
        If valstatus = 1 Then
            'cbState4.BackColor = Color.Red
            ErrorProvider1.SetError(Me.cbState4, "Information is Required...")
            Exit Sub
        Else
            'cbState4.BackColor = Color.White
            ErrorProvider1.SetError(Me.cbState4, "")
        End If
        '  get_LGA4()

    End Sub


    Private Sub cbState4_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbState4.SelectedIndexChanged



        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.cbState4.Text = UCase(cbState4.Text)
        ''v.PAdata = Me.cbState4.Text
        'v.PAdata = Me.txtStateCode4.Text
        'If valstatus = 1 Then
        '    'cbState4.BackColor = Color.Red
        '    ErrorProvider1.SetError(Me.cbState4, "Information is Required...")
        '    Exit Sub
        'Else
        '    'cbState4.BackColor = Color.White
        '    ErrorProvider1.SetError(Me.cbState4, "")
        'End If
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbState4.SelectedItem))) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtStateCode4.Text = dtUser.Rows(i).Item("symbol").ToString
            Next
            get_LGA4()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub

    Private Sub cbLGA4_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbLGA4.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        Me.cbLGA4.Text = UCase(cbLGA4.Text)
        'v.PAdata = Me.cbLGA4.Text
        v.PAdata = Me.txtLGACode4.Text
        If valstatus = 1 Then
            'cbLGA3.BackColor = Color.Red
            ErrorProvider1.SetError(Me.cbLGA4, "Information is Required...")
        Else
            'cbLGA3.BackColor = Color.White
            ErrorProvider1.SetError(Me.cbLGA4, "")
        End If
    End Sub




    Private Sub cbLGA4_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA4.SelectedIndexChanged


        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "select LgaID,LgaCode from prglga where NAME = '" & LTrim(RTrim(Me.cbLGA4.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode4.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA4.Text)) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtLGACode4.Text = dtUser.Rows(i).Item("LgaCode").ToString
            Next

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()


    End Sub

    Private Sub txtfileno_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtfileno.LostFocus

        'Dim v As New VEnrollment
        Me.txtfileno.Text = UCase(txtfileno.Text)
        ' v.PAdata = Me.txtfileno.Text
    End Sub

    Private Sub txtRetireAge_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRetireAge.LostFocus

        'If System.Char.IsNumber(Me.txtRetireAge.Text) = True Then
        If txtRetireAge.Text = "" Or System.Char.IsNumber(Me.txtRetireAge.Text) = False Then
            txtRetireAge.Text = "0"
            'Exit Sub
        Else
        End If

    End Sub

    Private Sub txtdateEmployment_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtdateEmployment.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        v.EDate = Me.txtdateEmployment.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.txtdateEmployment, "Date Must not be in future")

        Else

            ErrorProvider1.SetError(Me.txtdateEmployment, "")

        End If
    End Sub
    Private Sub txtDateConfirm_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDateConfirm.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        v.CCDate = Me.txtDateConfirm.Text
        If valstatus = 1 Then
            ErrorProvider1.SetError(Me.txtDateConfirm, "Date Must not be in future")
        Else
            ErrorProvider1.SetError(Me.txtDateConfirm, "")
        End If
    End Sub
    Private Sub txtDateConfirm_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDateConfirm.ValueChanged

    End Sub

    Private Sub txtEECont_LocationChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEECont.LocationChanged

    End Sub
    Private Sub txtEECont_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEECont.LostFocus
        If txtEECont.Text = "" Or System.Char.IsNumber(Me.txtEECont.Text) = False Then
            txtEECont.Text = "0"
        Else
        End If
    End Sub
    Private Sub txtERCont_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtERCont.LostFocus
        If txtERCont.Text = "" Or System.Char.IsNumber(Me.txtERCont.Text) = False Then
            txtERCont.Text = "0"
        Else
        End If
    End Sub

    Private Sub txttotalCont_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txttotalCont.LostFocus

        If txttotalCont.Text = "" Or System.Char.IsNumber(Me.txttotalCont.Text) = False Then
            txttotalCont.Text = "0"
        Else
        End If

    End Sub



    Private Sub txttotalCont_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txttotalCont.TextChanged

    End Sub

    Private Sub txtAnnualSal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAnnualSal.LostFocus

        If txtAnnualSal.Text = "" Or System.Char.IsNumber(Me.txtAnnualSal.Text) = False Then
            txtAnnualSal.Text = "0"
        Else
        End If

    End Sub



    Private Sub txtAnnualSal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAnnualSal.TextChanged

    End Sub

    Private Sub txtPayinOrg_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPayinOrg.LostFocus


        '   get_stateposting()
    End Sub
    Private Sub cbStatePosting_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbStatePosting.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        v.PAdata = Me.cbStatePosting.Text
        If valstatus = 1 Then
            'cbStatePosting.BackColor = Color.Red
            ErrorProvider1.SetError(Me.cbStatePosting, "Information is Required...")
        Else
            'cbStatePosting.BackColor = Color.White
            ErrorProvider1.SetError(Me.cbStatePosting, "")
        End If
    End Sub

    Private Sub cbStatePosting_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbStatePosting.SelectedIndexChanged

    End Sub

    Private Sub txtEmpCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmpCode.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtEmpCode.Text = UCase(txtEmpCode.Text)
        v.PAdata = Me.txtEmpCode.Text
        If valstatus = 1 Then
            'txtEmpCode.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtEmpCode, "Information is Required...")
        Else
            'txtEmpCode.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtEmpCode, "")
        End If

    End Sub

    Private Sub txtYrhouseallow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrhouseallow.LostFocus

        If System.Char.IsNumber(Me.txtYrhouseallow.Text) = True Then
            ErrorProvider1.SetError(Me.txtYrhouseallow, "")
            Exit Sub
        Else

            ErrorProvider1.SetError(Me.txtYrhouseallow, "Enter Numbers Only...")
        End If

    End Sub




    Private Sub txtYrhouseallow_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYrhouseallow.TextChanged

    End Sub

    Private Sub txtYrTransAllow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrTransAllow.LostFocus

        If System.Char.IsNumber(Me.txtYrTransAllow.Text) = True Then
            ErrorProvider1.SetError(Me.txtYrTransAllow, "")
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtYrTransAllow, "Enter Numbers Only...")

        End If

    End Sub



    Private Sub txtYrTransAllow_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYrTransAllow.TextChanged

    End Sub

    Private Sub txtOtherAllow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOtherAllow.LostFocus

        If System.Char.IsNumber(Me.txtOtherAllow.Text) = True Then
            ErrorProvider1.SetError(Me.txtOtherAllow, "")
            finallcheck()
        Else
            ErrorProvider1.SetError(Me.txtYrTransAllow, "Enter Numbers Only...")
            Exit Sub
        End If


    End Sub

    Private Sub txtOrgAddress2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgAddress2.LostFocus
        Me.txtOrgAddress2.Text = UCase(txtOrgAddress2.Text)


        If txtOrgAddress2.Text.Length > 50 Or check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then

            ErrorProvider1.SetError(Me.txtOrgAddress2, "Information Required for the address should not be more than 50 characters...")
        Else

            ErrorProvider1.SetError(Me.txtOrgAddress2, "")
        End If

    End Sub

    Private Sub txtOrgAddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgAddress.LostFocus
        Me.txtOrgAddress.Text = UCase(txtOrgAddress.Text)
        Dim v As New VEnrollment
        valstatus = 0
        Me.txtOrgAddress.Text = UCase(txtOrgAddress.Text)
        v.PAdata = Me.txtOrgAddress.Text

        If valstatus = 1 Or txtOrgAddress.Text.Length > 50 Or check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then

            ErrorProvider1.SetError(Me.txtOrgAddress, "Information Required for the address should not be more than 50 characters...")
        Else

            ErrorProvider1.SetError(Me.txtOrgAddress, "")
        End If

    End Sub



    Private Sub txtOrgAddress3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgAddress3.LostFocus
        Me.txtOrgAddress3.Text = UCase(txtOrgAddress3.Text)




        If txtOrgAddress3.Text.Length > 50 Or check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then

            ErrorProvider1.SetError(Me.txtOrgAddress3, "Information Required for the address should not be more than 50 characters...")
        Else

            ErrorProvider1.SetError(Me.txtOrgAddress3, "")
        End If


        'get_state4()
    End Sub



    Private Sub txtOrgAddress3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrgAddress3.TextChanged

    End Sub

    Private Sub txtdesignation_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtdesignation.LostFocus

        Dim v As New VEnrollment
        Me.txtdesignation.Text = UCase(txtdesignation.Text)


        v.PAdata = Me.txtdesignation.Text
        If valstatus = 1 Then
            'Me.txtOrgAddress.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtdesignation, "Information is Required...")
        Else
            'Me.txtOrgAddress.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtdesignation, "")
            Me.txtdesignation.Text = UCase(txtdesignation.Text)
        End If


    End Sub




    Private Sub txtdesignation_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtdesignation.TextChanged

    End Sub

    Private Sub txtEECont_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEECont.TextChanged

    End Sub

    Private Sub txtemail2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtemail2.TextChanged

    End Sub



    Private Sub txtOtherAllow_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOtherAllow.TextChanged

    End Sub

    Private Sub cbMstatus_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbMstatus.SelectedIndexChanged

        'If txtReturn.Text = "" Or txtYrsRetirement.Text = "" Or txtPensionTenure.Text = "" Or txtPensionCont.Text = "" Then
        '    ErrorProvider1.SetError(Me.btnCalculate, "Enter Necessary Parameters...")
        '    Exit Sub



        'ElseIf return1 > 20 Or return1 < 5 Then
        '    ToolTip1.IsBalloon = True
        '    ToolTip1.Show("The Return rate Should be between 5 and 20", txtReturn)
        '    ToolTip1.UseAnimation = True
        '    txtReturn.Focus()
        '    txtReturn.Text = ""
        '    ErrorProvider1.SetError(Me.btnCalculate, "")
        '    Exit Sub
        'Else
        '    ErrorProvider1.SetError(Me.btnCalculate, "")
        'End If



    End Sub

    Private Sub txtDOB_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDOB.ValueChanged

    End Sub

    Private Sub txtfname_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtfname.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtfname.Text = UCase(txtfname.Text)
        v.PAdata = Me.txtfname.Text

        If valstatus = 1 Then
            'txtfname.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtfname, "Information is Required...")
        Else
            'txtfname.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtfname, "")
        End If


    End Sub






    Private Sub txtsurname_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtsurname.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtsurname.Text = UCase(txtsurname.Text)
        v.PAdata = Me.txtsurname.Text

        If valstatus = 1 Then
            'txtsurname.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtsurname, "Information is Required...")
        Else
            'txtsurname.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtsurname, "")
        End If

    End Sub

    Private Sub txtMname_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMname.LostFocus

    End Sub

    Private Sub txtaddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtaddress.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtaddress.Text = UCase(txtaddress.Text)
        v.PAdata = Me.txtaddress.Text

        If valstatus = 1 Or txtaddress.Text.Length > 50 Or check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then
            'txtaddress.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtaddress, "Information is Required,not More than 50 characters and Total Address not more than 80 characters...")
        Else
            'txtaddress.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtaddress, "")
        End If

    End Sub







    Private Sub txtaddress_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtaddress.TextChanged

    End Sub

    Private Sub txtaddress2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtaddress2.LostFocus

        Me.txtaddress2.Text = UCase(txtaddress2.Text)

        If txtaddress2.Text.Length > 50 Or check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then
            'txtaddress.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtaddress2, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
        Else
            'txtaddress.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtaddress2, "")
        End If







       

    End Sub



    Private Sub txtaddress2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtaddress2.TextChanged

    End Sub

    Private Sub txtsurname1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtsurname1.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtsurname1.Text = UCase(txtsurname1.Text)
        v.PAdata = Me.txtsurname1.Text
        If valstatus = 1 Then
            ' txtsurname1.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtsurname1, "Information is Required...")
        Else
            ErrorProvider1.SetError(Me.txtsurname1, "")
        End If

    End Sub




    Private Sub txtsurname1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtsurname1.TextChanged

    End Sub

    Private Sub txtfname1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtfname1.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtfname1.Text = UCase(txtfname1.Text)
        v.PAdata = Me.txtfname1.Text
        If valstatus = 1 Then
            'txtfname1.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtfname1, "Information is Required...")
        Else
            'txtfname1.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtfname1, "")
        End If

    End Sub



    Private Sub txtfname1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtfname1.TextChanged

    End Sub

    Private Sub txtMname1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMname1.LostFocus

        'Dim v As New VEnrollment
        Me.txtMname1.Text = UCase(txtMname1.Text)
        'v.PAdata = Me.txtMname1.Text

    End Sub



    Private Sub txtMname1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMname1.TextChanged

    End Sub

    Private Sub cbrelation_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbrelation.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.cbrelation.Text = UCase(cbrelation.Text)
        v.PAdata = Me.cbrelation.Text
        If valstatus = 1 Then
            'cbrelation.BackColor = Color.Red
            ErrorProvider1.SetError(Me.cbrelation, "Information is Required...")
        Else
            'cbrelation.BackColor = Color.White
            ErrorProvider1.SetError(Me.cbrelation, "")
        End If



    End Sub




    Private Sub cbrelation_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbrelation.SelectedIndexChanged

    End Sub

    Private Sub txtCaddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCaddress.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtCaddress.Text = UCase(txtCaddress.Text)
        v.PAdata = Me.txtCaddress.Text

        If valstatus = 1 Or txtCaddress.Text.Length > 50 Or check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then
            ErrorProvider1.SetError(Me.txtCaddress, "Total Address not more than 50 characters...")
        Else
            ErrorProvider1.SetError(Me.txtCaddress, "")
        End If


    End Sub



    Private Sub txtCaddress_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCaddress.TextChanged

    End Sub

    Private Sub txtCaddress1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCaddress1.LostFocus

        Me.txtCaddress1.Text = UCase(txtCaddress1.Text)


        If txtCaddress1.Text.Length > 50 Or check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then

            ErrorProvider1.SetError(Me.txtCaddress1, "Total Address not more than 50 characters...")
        Else

            ErrorProvider1.SetError(Me.txtCaddress1, "")
        End If



    End Sub



    Private Sub txtCaddress1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCaddress1.TextChanged

    End Sub


    Private Sub txtmphone2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmphone2.TextChanged

    End Sub

    Private Sub txtOrg_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrg.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtOrg.Text = UCase(txtOrg.Text)
        v.PAdata = Me.txtOrg.Text
        If valstatus = 1 Then
            'Me.txtOrg.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtOrg, "Information is Required...")
        Else
            'Me.txtOrg.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtOrg, "")
        End If

    End Sub


    Private Sub cbLGA3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbLGA3.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.cbLGA3.Text = UCase(cbLGA3.Text)
        'v.PAdata = Me.cbLGA3.Text
        v.PAdata = Me.txtLGACode3.Text
        If valstatus = 1 Then
            'cbLGA3.BackColor = Color.Red
            ErrorProvider1.SetError(Me.cbLGA3, "Information is Required...")
        Else
            'cbLGA3.BackColor = Color.White
            ErrorProvider1.SetError(Me.cbLGA3, "")
        End If

    End Sub

   

    Private Sub txtdateEmployment_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtdateEmployment.ValueChanged

    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If checkFormRef(formno) = True Then

            MsgBox("Form Already Exist In the System...Please Escalate.")
            Me.txtFormNo.Text = ""
            Me.txtAgentCode.Text = ""
            Me.txtaskID.Text = ""
            Exit Sub

        ElseIf checkFormRef2(formno) = True Then

            MsgBox("Form Already Exist In the System...Please Escalate.")
            Me.txtFormNo.Text = ""
            Me.txtAgentCode.Text = ""
            Me.txtaskID.Text = ""
            Exit Sub

        Else

            move_record()

        End If

        'checkFormRef(formno)

        '  GroupBox2.Enabled = False
    End Sub



    Private Sub chkConfirmAddress_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkConfirmAddress.Click

        If chkConfirmAddress.Checked = True Then
            btnSave.Enabled = True
        ElseIf chkConfirmAddress.Checked = False Then
            btnSave.Enabled = False
        Else
        End If

    End Sub

    Private Sub txtLGACode3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLGACode3.TextChanged

    End Sub

    Private Sub txtStateCode3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtStateCode3.TextChanged

    End Sub






    Private Sub txtPLname_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPLname.TextChanged

    End Sub

    Private Sub txtaddress3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtaddress3.LostFocus
        txtaddress3.Text = UCase(txtaddress3.Text)

        If txtaddress3.Text.Length > 50 Or check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then
            'txtaddress.BackColor = Color.Red
            ErrorProvider1.SetError(Me.txtaddress3, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
        Else
            'txtaddress.BackColor = Color.White
            ErrorProvider1.SetError(Me.txtaddress3, "")
        End If



    End Sub


    Private Sub txtaddress3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtaddress3.TextChanged

    End Sub

    Private Sub txttow2_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txttow2.LostFocus

        Me.txttow2.Text = UCase(txttow2.Text)


        If txttow2.Text.Length > 50 Or check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then

            ErrorProvider1.SetError(Me.txttow2, "Total Address not more than 50 characters...")
        Else

            ErrorProvider1.SetError(Me.txttow2, "")
        End If


    End Sub

    Private Sub txttow2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txttow2.TextChanged

    End Sub
    Private Sub txtitle_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtitle.LostFocus

        txtitle.Text = UCase(txtitle.Text)
        Dim title As String = (LTrim(RTrim(Me.txtitle.Text)))
        Select Case title
            Case Is = "MR"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Is = "MRS"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Is = "MS"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Is = "MISS"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Is = "DR"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Is = "ALHAJI"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Is = "CHIEF"
                ErrorProvider1.SetError(Me.cbtitle, "Please Select From the List")
            Case Else
                ErrorProvider1.SetError(Me.cbtitle, "")
        End Select



    End Sub

    Private Sub txtitle_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtitle.TextChanged

    End Sub


    Private Sub cbtitle_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbtitle.SelectedIndexChanged

        Dim v As New VEnrollment
        Me.cbtitle.Text = UCase(cbtitle.Text)
        v.PAdata = CStr(CStr(Me.cbtitle.Text))
        If CStr(cbtitle.SelectedItem) = "Others" Then
            Me.txtitle.Enabled = True
        ElseIf CStr(cbtitle.SelectedItem) = "" Then
            Me.txtitle.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle, "Please Select Title")
            Exit Sub
        Else
            Me.txtitle.Text = ""
            Me.txtitle.Enabled = False
            ErrorProvider1.SetError(Me.cbtitle, "")
        End If

    End Sub

    Private Sub txtitle1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtitle1.LostFocus

        txtitle1.Text = UCase(txtitle1.Text)
        Dim title1 As String = (LTrim(RTrim(Me.txtitle1.Text)))
        Select Case title1
            Case Is = "MR"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Is = "MRS"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Is = "MS"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Is = "MISS"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Is = "DR"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Is = "ALHAJI"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Is = "CHIEF"
                ErrorProvider1.SetError(Me.cbtitle2, "Please Select From the List")
            Case Else
                ErrorProvider1.SetError(Me.cbtitle2, "")
        End Select

    End Sub

    Private Sub txtitle1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtitle1.TextChanged

    End Sub

    Private Sub txtAgentCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAgentCode.LostFocus
        txtAgentCode.Text = UCase(txtAgentCode.Text)
    End Sub



    Private Sub txtAgentCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAgentCode.TextChanged

    End Sub

    Private Sub cbEmployers_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEmployers.LostFocus
        txtEmpCode.Text = cbEmployers.SelectedValue


        Dim v As New VEnrollment
        valstatus = 0
        v.PAdata = cbEmployers.Text
        If valstatus = 1 Then

            ErrorProvider1.SetError(Me.cbEmployers, "Information is Required...")
        Else

            ErrorProvider1.SetError(Me.cbEmployers, "")
        End If


    End Sub

    Private Sub cbEmployers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployers.SelectedIndexChanged

    End Sub

    Private Sub txtEmpCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpCode.TextChanged

    End Sub

   
    Private Sub cbLGA3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA3.SelectedIndexChanged







        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            '   cmdUser.CommandText = "select LgaID,LgaCode from prglga where NAME = '" & LTrim(RTrim(Me.cbLGA3.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode3.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA3.Text)) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtLGACode3.Text = dtUser.Rows(i).Item("LgaCode").ToString
            Next

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()










    End Sub

    Private Sub txtPayinOrg_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPayinOrg.TextChanged

    End Sub

    Private Sub txtOrgAddress_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrgAddress.TextChanged

    End Sub

    Private Sub txtOrgAddress2_TextChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrgAddress2.TextChanged


    End Sub

    Private Sub btnNext_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.MouseHover
        Me.ToolTip1.SetToolTip(btnNext, "Next")
    End Sub

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover
        Me.ToolTip1.SetToolTip(btnSearch, "Find")
    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub

    Private Sub btnBack_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.MouseHover
        Me.ToolTip1.SetToolTip(btnBack, "Back")
    End Sub

    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(btnSave, "Save")
    End Sub

    Private Sub txtSalStep_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSalStep.TextChanged

    End Sub

    Private Sub CbSex_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CbSex.SelectedIndexChanged

    End Sub

    Private Sub txtOrg_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrg.TextChanged

    End Sub

    Private Sub txtfileno_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtfileno.TextChanged

    End Sub
End Class