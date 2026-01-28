Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class frmEnrollmentCorrection
    Dim bcbMstatus As String, btxtfname As String, btxtMname As String, btxtsurname As String, bcbtitle As String, btxtDateOfBirth As String, bCbSex As String, btxtemail As String, btxtmphone As String, btxtEECont As String, btxtERCont As String, btxtaddress As String, btxtfileno As String, btxtdesignation As String, btxtEmpCode As String, btxtSalStep As String, btxtGrade As String, btxtOrgAddress As String, btxtOrg As String, btxtDOE As String, btxtStateCode As String, btxtLGACode As String, btxtSalScale As String, bcbStatePosting As String, btxtsurname1 As String, btxtfname1 As String, btxtMname1 As String, bcbtitle2 As String, bcbSex2 As String, btxtCaddress As String, bcbrelation As String, btxtStateCode4 As String, btxtOrgAddress3 As String, btxtStateCode3 As String, btxttow2 As String, bcbState3 As String, btxtPresentAddress As String



    Dim formno As String
    Dim myDt As DataTable
    Dim countryID As Double, fkID As Double = 0
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
    Protected cont_string_v4 As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug"
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"
    Private Sub loadGrid(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
        GroupBox5.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridEmployee.Columns.Clear()
        gridEmployee.Rows.Clear()
        gridEmployee.ColumnCount = 13
        gridEmployee.AllowUserToAddRows = False
        gridEmployee.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridEmployee.Columns(0).HeaderText = "Title"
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


        gridEmployee.Columns(5).HeaderText = "SEX"
        gridEmployee.Columns(5).Width = 30

        gridEmployee.Columns(6).HeaderText = "Email Address"
        gridEmployee.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(6).Width = 150

        gridEmployee.Columns(7).HeaderText = "Phone Number"
        gridEmployee.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(7).Width = 150

        gridEmployee.Columns(8).HeaderText = "Employer Name"
        gridEmployee.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(8).Width = 250

        gridEmployee.Columns(9).HeaderText = "Employer Code"
        gridEmployee.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(9).Width = 100

        gridEmployee.Columns(10).HeaderText = "Form Ref"
        gridEmployee.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(10).Width = 100

        gridEmployee.Columns(11).HeaderText = "Error Code(s)"
        gridEmployee.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(11).Width = 100

        gridEmployee.Columns(12).HeaderText = ""
        gridEmployee.Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(12).Width = 2


        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("MEMBER_TITLE"), dtuser.Rows(counter).Item("MEMBER_LAST_NAME"), dtuser.Rows(counter).Item("MEMBER_FIRSTNAME"), dtuser.Rows(counter).Item("MEMBER_OTHER_NAMES"), dtuser.Rows(counter).Item("DATE_OF_BIRTH"), dtuser.Rows(counter).Item("SEX"), dtuser.Rows(counter).Item("MEMBER_EMAIL"), dtuser.Rows(counter).Item("MEMBER_PHONE"), dtuser.Rows(counter).Item("NameofOrganisation"), dtuser.Rows(counter).Item("EmployerCode"), dtuser.Rows(counter).Item("FormReferenceNo"), dtuser.Rows(counter).Item("comment"), dtuser.Rows(counter).Item("UploadStatus")}





            gridEmployee.Rows.Add(row)



            ' If (CDbl(dtUser.Rows(counter).Item("Processed_Fund")) - CDbl(dtUser.Rows(counter).Item("Reversal_Amount"))) < -100 Then
            ' gridEmployee.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            'End If

            counter = counter + 1

        Loop


    End Sub
    Private Sub populateErrorList(ByVal str As String)

        Dim ary As Array = str.Split(";")
        Dim arCount As Integer = ary.Length, i As Integer = 0
        lstErrors.Items.Clear()
        Do While i < arCount

            If ary(i).ToString <> "" Then

                If ary(i).ToString.StartsWith("PEN") = True Then
                    Me.lstErrors.Items.Add(UCase(getErrorDescription(ary(i).ToString)))
                Else
                    Me.lstErrors.Items.Add(UCase(ary(i).ToString))
                End If

            Else
            End If

            i = i + 1
        Loop
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub frmEnrollmentCorrection_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Me.lblLedgmentID.Text = Me.gridContribution.Rows(e.RowIndex).Cells(0).Value.ToString()
        ' populateErrorCodes()
        '  loadGrid(populateEmployee(0))

        grpNextKin.Enabled = True
        grpEmpRecords.Enabled = True
        grpPrivate.Enabled = True
        grpPublic.Enabled = True

        'GroupBox6.Enabled = True 'to be removed
        pnlPreview.Visible = False
        Me.pnlData.Visible = True ' the only control to be enabled
        Me.btnSearch.Enabled = False
        btnNext.Enabled = False
        Me.btnSave.Enabled = False
        lblDOE.Visible = False
        lblDOB.Visible = False
        Me.txtPFACode.Text = "0023"

    End Sub

    Public Sub ini()

        get_country()

        ' MsgBox("Got Countries")

        get_next_of_kin()

        '  MsgBox("Got nok")
        get_stateposting()

        ' MsgBox("Got Posting State")
        get_state()

        'MsgBox("Got States")

        Me.cbMstatus.Items.Add("Single") ' SG
        Me.cbMstatus.Items.Add("Married") ' MD
        Me.cbMstatus.Items.Add("Seperated") 'SP
        Me.cbMstatus.Items.Add("Divorce") 'DV
        Me.cbMstatus.Items.Add("Widower") 'WD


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
        txtEmployerPhone.AppendText("0")
        populateEmployer()
        ' MsgBox("Got Employer")


    End Sub
    Private Function getErrorDescription(ByVal errCode As String) As String

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select distinct ERRORDATA from pencom_standalone.dbo.PENCOM_ERROR_CODES where ERRORCODE = '" & errCode & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            If dtUser.Rows.Count = 0 Then
                Return "CODE NOT DEFINED"
            Else
            End If


        Catch ex As Exception

            ' MsgBox("Error: getErrDecsription " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

            conn.Close()

        End Try

        Return dtUser.Rows(0).Item(0).ToString

    End Function
    Private Sub populateErrorCodes()

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select distinct ERRORCODE,ERRORDATA from pencom_standalone.dbo.PENCOM_ERROR_CODES "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            cbErrors.DataSource = dtUser

            cbErrors.DisplayMember = "ERRORDATA"
            cbErrors.ValueMember = "ERRORCODE"
            cbErrors.SelectedIndex = -1

        Catch ex As Exception

            '   MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


    End Sub
    Private Function populateEmployee(ByVal txtErrorCode As String, ByVal str As String) As DataTable

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim errortype As String = "%" & txtErrorCode & "%"
        ' Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from pencom_standalone.dbo.employee where UploadStatus not in (1,0) and comment like '" & errortype & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser
        Catch ex As Exception

            '   MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function

    Private Function populateEmployee(ByVal date1 As Date, ByVal date2 As Date) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select b.* from enpower.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0)"

            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@date1", SqlDbType.DateTime))
            cmdUser.Parameters("@date1").Value = date1

            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@date2", SqlDbType.DateTime))
            cmdUser.Parameters("@date2").Value = date2

            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser

        Catch ex As Exception

            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function




    Private Function populateEmployee(ByVal txtbatchRef As String) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from pencom_standalone.dbo.employee where UploadStatus not in (1,0) and FormReferenceNo= '" & txtbatchRef & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser
        Catch ex As Exception

            '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function

 Private Function isNINExist(ByVal NIN As String, ByVal formRef As String) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        '  Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand

                cmdUser.CommandText = "select NATIONAL_I_D_CARD_NUM from pencom_standalone.dbo.employee where NATIONAL_I_D_CARD_NUM = '" & LTrim(RTrim(NIN)) & "' and  FormReferenceNo != '" & formRef.Trim.ToString & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser
            Return dtUser
        Catch ex As Exception

            '     MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


    End Function


  Private Function isSetIDExist(ByVal setID As String) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        '  Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand

                cmdUser.CommandText = "select  * from pencom_standalone.dbo.employee where set_id = '" & LTrim(RTrim(setID)) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser
            Return dtUser
        Catch ex As Exception

            '     MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


    End Function




    Private Function populateEmployee(ByVal rows As Integer) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        '  Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            'select * from pencom_standalone.dbo.employee


            If rows = 0 Then
                cmdUser.CommandText = "select top 200 * from pencom_standalone.dbo.employee where UploadStatus not in (1,0)"
            ElseIf rows = 1 Then
                cmdUser.CommandText = "select  * from pencom_standalone.dbo.employee where UploadStatus not in (1,0)"
            End If
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser
            Return dtUser
        Catch ex As Exception

            '     MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


    End Function

    Private Sub populateEmployer()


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
            '   MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub
    Private Function numberChecker(ByVal str As String) As Boolean

        Try
            Dim i As Double
            i = CDbl(str)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Private Sub load_data(ByVal str As String)

        Dim sql As String = "", btn As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        cmdUser = conn.CreateCommand
        cmdUser.CommandText = "select * from pencom_standalone.dbo.employee where FormReferenceNo  = '" & str & "'"
        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "Employee")
        dtUser = dsUser.Tables("Employee")
        If dtUser.Rows.Count > 0 Then


Me.txtNewSetID.Text = dtUser.Rows(0).Item("Set_ID").ToString
txtNOKZipCode.Text = dtUser.Rows(0).Item("NOK_ZipCode").ToString
txtEmployerPhone.Text = dtUser.Rows(0).Item("txtEMPLOYER_PHONE").ToString
            Dim ms As String = dtUser.Rows(0).Item("MARITAL_STAT").ToString
            bcbMstatus = dtUser.Rows(0).Item("MARITAL_STAT").ToString & " | MARITAL_STATUS"
            btxtfname = dtUser.Rows(0).Item("MEMBER_FIRSTNAME").ToString & " | MEMBER_FIRSTNAME"
            btxtMname = dtUser.Rows(0).Item("MEMBER_OTHER_NAMES").ToString & " | MEMBER_OTHER_NAMES"
            btxtsurname = dtUser.Rows(0).Item("MEMBER_LAST_NAME").ToString & " | MEMBER_LAST_NAME"
            bcbtitle = dtUser.Rows(0).Item("MEMBER_TITLE").ToString & " | MEMBER_TITLE"

            lblDOB.Text = dtUser.Rows(0).Item("DATE_OF_BIRTH").ToString

            btxtDateOfBirth = dtUser.Rows(0).Item("DATE_OF_BIRTH").ToString & " | DATE_OF_BIRTH"
            bCbSex = dtUser.Rows(0).Item("SEX").ToString & " | SEX"
            ' bcbNationality  = get_country(dtUser.Rows(0).Item("NATIONALITY").ToString) & " | MARITAL_STATUS"
            'txtIDNo.Text = dtUser.Rows(0).Item("MEMBER_REG_NUM").ToString
            btxtemail = dtUser.Rows(0).Item("MEMBER_EMAIL").ToString & " | MEMBER_EMAIL"
            btxtmphone = dtUser.Rows(0).Item("mobileNo").ToString & " | MEMBER_PHONE"
           ' btxtEECont = dtUser.Rows(0).Item("EmployeeContribution").ToString & " | EmployeeContribution"
            'btxtERCont = dtUser.Rows(0).Item("EmployerContribution").ToString & " | EmployerContribution"
           ' btxtaddress = dtUser.Rows(0).Item("PERMANENT_HOME_ADDRESS").ToString & " | PERMANENT_HOME_ADDRESS"
            btxtPresentAddress = dtUser.Rows(0).Item("PRESENT_ADDRESS").ToString & " | PRESENT_ADDRESS"

'PRESENT_ADDRESS ='" & Me.txtPresentAddress.Text & "'
          '  btxtfileno = dtUser.Rows(0).Item("FileNo").ToString & " | FileNo"
           ' btxtdesignation = dtUser.Rows(0).Item("Designation").ToString & " | Designation"
            'btxtEmpCode = dtUser.Rows(0).Item("EmployerCode").ToString & " | EmployerCode"
            'btxtSalStep = dtUser.Rows(0).Item("Grade_step").ToString & " | Grade_step"
            'btxtGrade = dtUser.Rows(0).Item("Grade_level").ToString & " | Grade_level"
            'btxtOrgAddress = dtUser.Rows(0).Item("OfficeAddress").ToString & " | OfficeAddress"
            'btxtOrg = dtUser.Rows(0).Item("NameofOrganisation").ToString & " | NameofOrganisation"
            'btxtDOE = dtUser.Rows(0).Item("DateOfFirstEmployement").ToString & " | DateOfFirstEmployement"
            'btxtStateCode = dtUser.Rows(0).Item("STATE_OF_ORIGIN").ToString & " | STATE_OF_ORIGIN"
            ' bcbstate  = Me.txtStateCode.Text.ToString & " | MARITAL_STATUS"
            'btxtLGACode = dtUser.Rows(0).Item("LGA").ToString & " | LGA"
            '' bcbLGA  = Me.txtLGACode.Text.ToString & " | MARITAL_STATUS"
            'btxtSalScale = dtUser.Rows(0).Item("Salary_structure").ToString & " | Salary_structure"
            'bcbStatePosting = Set_StatePosting(dtUser.Rows(0).Item("StateofPosting").ToString).ToString & " | StateofPosting"
            'btxtsurname1 = dtUser.Rows(0).Item("NEXT_OF_KIN_LAST_NAME").ToString & " | NEXT_OF_KIN_LAST_NAME"
            'btxtfname1 = dtUser.Rows(0).Item("NEXT_OF_KIN_FIRST_NAME").ToString & " | NEXT_OF_KIN_FIRST_NAME"
            'btxtMname1 = dtUser.Rows(0).Item("NEXT_OF_KIN_OTHER_NAMES").ToString & " | NEXT_OF_KIN_OTHER_NAMES"
            'bcbtitle2 = dtUser.Rows(0).Item("NEXT_OF_KIN_TITLE").ToString & " | NEXT_OF_KIN_TITLE"
            'bcbSex2 = dtUser.Rows(0).Item("NEXT_OF_KIN_SEX").ToString & " | NEXT_OF_KIN_SEX"
            'btxtCaddress = dtUser.Rows(0).Item("NEXT_OF_KIN_ADDRESS").ToString & " | NEXT_OF_KIN_ADDRESS"
            'bcbrelation = dtUser.Rows(0).Item("NEXT_OF_KIN_RELATIONSHIP").ToString & " | NEXT_OF_KIN_RELATIONSHIP"
            'btxtStateCode4 = dtUser.Rows(0).Item("State").ToString & " | State"
            '' bcbState4  = getState(Me.txtStateCode4.Text).ToString & " | MARITAL_STATUS"
            'btxtOrgAddress3 = dtUser.Rows(0).Item("Town").ToString & " | Town"
            'btxtStateCode3 = dtUser.Rows(0).Item("NEXT_OF_KIN_STATE").ToString & " | NEXT_OF_KIN_STATE"
            'btxttow2 = dtUser.Rows(0).Item("NEXT_OF_KIN_TOWN").ToString & " | NEXT_OF_KIN_TOWN"
            'bcbState3 = dtUser.Rows(0).Item("NEXT_OF_KIN_STATE").ToString & " | NEXT_OF_KIN_STATE"










            Select Case ms

                Case Is = "SG"
                    Me.cbMstatus.Text = "Single"
                Case Is = "MD"
                    Me.cbMstatus.Text = "Married"
                Case Is = "SP"
                    Me.cbMstatus.Text = "Seperated"
                Case Is = "DV"
                    Me.cbMstatus.Text = "Divorce"
                Case Is = "WD"
                    Me.cbMstatus.Text = "Widower"

            End Select



            lblNIN.Text = dtUser.Rows(0).Item("NATIONAL_I_D_CARD_NUM").ToString
            txtNIN.Text = dtUser.Rows(0).Item("NATIONAL_I_D_CARD_NUM").ToString
            Me.txtformRef.Text = str

            txtfname.Text = dtUser.Rows(0).Item("MEMBER_FIRSTNAME").ToString
            txtMname.Text = dtUser.Rows(0).Item("MEMBER_OTHER_NAMES").ToString
            txtsurname.Text = dtUser.Rows(0).Item("MEMBER_LAST_NAME").ToString
            cbtitle.Text = dtUser.Rows(0).Item("MEMBER_TITLE").ToString
            txtDateOfBirth.Text = dtUser.Rows(0).Item("DATE_OF_BIRTH").ToString
            CbSex.Text = dtUser.Rows(0).Item("SEX").ToString


            'If numberChecker(dtUser.Rows(0).Item("NATIONALITY").ToString) = True Then
            '    cbNationality.Text = get_country(dtUser.Rows(0).Item("NATIONALITY").ToString)
            'ElseIf numberChecker(dtUser.Rows(0).Item("NATIONALITY").ToString) = False Then
            'End If


            If dtUser.Rows(0).Item("NATIONALITY").ToString = "NG" Then
                cbNationality.Text = "NIGERIA"
            Else
            End If

'NG

            txtIDNo.Text = dtUser.Rows(0).Item("MEMBER_REG_NUM").ToString
            txtemail.Text = dtUser.Rows(0).Item("MEMBER_EMAIL").ToString
            txtmphone.Text = dtUser.Rows(0).Item("mobileNo").ToString
          '  txtEECont.Text = dtUser.Rows(0).Item("EmployeeContribution").ToString
           ' txtERCont.Text = dtUser.Rows(0).Item("EmployerContribution").ToString
            txtHouseNo.Text = dtUser.Rows(0).Item("ResidHouseNo").ToString
            txtPresentAddress.Text = dtUser.Rows(0).Item("PRESENT_ADDRESS").ToString
            txtTown.Text = dtUser.Rows(0).Item("RA_Town").ToString
            txtPOBox.Text = dtUser.Rows(0).Item("txtPOBOX").ToString

            'txtdesignation.Text = dtUser.Rows(0).Item("Designation").ToString
            txtEmpCode.Text = dtUser.Rows(0).Item("EmployerCode").ToString
           ' txtSalStep.Text = dtUser.Rows(0).Item("Grade_step").ToString
           ' txtGrade.Text = dtUser.Rows(0).Item("Grade_level").ToString
           'txtSector
           txtSector.Text = dtUser.Rows(0).Item("txtSector").ToString
            txtOrg.Text = dtUser.Rows(0).Item("NameofOrganisation").ToString

            txtOrgAddress.Text = dtUser.Rows(0).Item("txtEMPLOYERSTREET").ToString
            'txtEMPLOYERCITY
            txtOrgTown.Text = dtUser.Rows(0).Item("txtEMPLOYERCITY").ToString

            txtEmployerHouseNo.Text = dtUser.Rows(0).Item("PostalHouseNo").ToString

            txtNatureOfBusiness.Text = dtUser.Rows(0).Item("txtNatureOfBusiness").ToString

         '   txtDOE.Text = DateTime.Parse(dtUser.Rows(0).Item("DateOfFirstEmployement")).ToString("yyyy-MM-dd")


            txtStateCode.Text = dtUser.Rows(0).Item("STATE_OF_ORIGIN").ToString
            cbstate.Text = getState(Me.txtStateCode.Text).ToString
            txtLGACode.Text = dtUser.Rows(0).Item("LGA").ToString
            cbLGA.Text = getLGA(Me.txtLGACode.Text).ToString


            txtStateCode2.Text = dtUser.Rows(0).Item("RA_State").ToString
            cbstate2.Text = getState(Me.txtStateCode2.Text).ToString

            txtLGACode2.Text = dtUser.Rows(0).Item("RESID_LGA").ToString
            cbLGA2.Text = getLGA(Me.txtLGACode2.Text).ToString


            txtSalScale.Text = dtUser.Rows(0).Item("Salary_structure").ToString
           ' cbStatePosting.Text = Set_StatePosting(dtUser.Rows(0).Item("StateofPosting").ToString).ToString

            txtsurname1.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_LAST_NAME").ToString
            txtfname1.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_FIRST_NAME").ToString
            txtMname1.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_OTHER_NAMES").ToString
            cbtitle2.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_TITLE").ToString
            cbSex2.Text = dtUser.Rows(0).Item("NOK_gender").ToString
            txtCaddress.Text = dtUser.Rows(0).Item("NOK_residentialaddress").ToString

            txttow2.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_TOWN").ToString
            cbrelation.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_RELATIONSHIP").ToString

            txtmphone2.Text = dtUser.Rows(0).Item("NOK_Phone").ToString
            txtemail2.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_Email").ToString
            txtNOKHouseNo.Text = dtUser.Rows(0).Item("NOK_HouseNo").ToString

            txtStateCode4.Text = dtUser.Rows(0).Item("StateofPosting").ToString
            cbState4.Text = getState(Me.txtStateCode4.Text).ToString

            txtLGACode4.Text = dtUser.Rows(0).Item("txtEMPLOYERLGA").ToString
            cbLGA4.Text = getLGA(Me.txtLGACode4.Text).ToString


            If dtUser.Rows(0).Item("txtEMPLOYERCOUNTRY").ToString = "NG" Then
                cbNationality4.Text = "NIGERIA"
            Else
            End If



            txtOrgZipCode.Text = dtUser.Rows(0).Item("Town").ToString
            txtStateCode3.Text = dtUser.Rows(0).Item("NEXT_OF_KIN_STATE").ToString


            Me.cbState3.Text = getState(txtStateCode3.Text).ToString

            txtLGACode3.Text = dtUser.Rows(0).Item("NOK_LGA").ToString
            cbLGA3.Text = getLGA(Me.txtLGACode3.Text).ToString

            GroupBox6.Enabled = True



        Else

            MsgBox("No more record to correct")
            Exit Sub

        End If


    End Sub
    Private Sub newentry1()
      '  cbStatePosting.Text = ""

       txtNewSetID.Text = ""
       txtNIN.Text = ""
       txtNOKZipCode.Text = ""
       txtEmployerPhone.Text = ""
        cbrelation.Text = ""
        txtTown.Text = ""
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
        txtOrgTown.Text = ""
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
        Me.txtOrgPOBox.Text = ""
        Me.txtfname.Text = ""
        Me.txtfname1.Text = ""
        Me.txtophone.Text = ""
        Me.txtMname.Text = ""
        Me.txtSalStep.Text = ""
        Me.txtSalScale.Text = ""
       ' Me.txtRetireAge.Text = ""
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
        Me.txtSector.Text = ""
        Me.txtCaddress.Text = ""
        Me.txtCaddress1.Text = ""
        Me.txtEmployerPhone.Text = ""
        Me.txtEmployerPhone.Text = ""
        Me.txtHouseNo.Text = ""
        Me.grpEmpRecords.Enabled = False
        Me.grpNextKin.Enabled = False
        Me.grpPrivate.Enabled = False
        Me.grpPublic.Enabled = False
        'If fkID > 0 Then
        'fkID = fkID - 1
        'Else
        'fkID = 0
        'End If
        '  load_data()
    End Sub
    Private Sub newentry()
              txtNewSetID.Text = ""
      txtNIN.Text = ""

          txtNOKZipCode.Text = ""
          txtEmployerPhone.Text = ""
        formno = ""
        txtDateOfBirth.Text = ""
        txtDOE.Text = ""
        txtDOC.Text = ""
        cbstate.Text = ""
        txtLGACode.Text = ""
        lstErrors.Items.Clear()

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
        txtOrgZipCode.Text = ""
        txtPOBox.Text = ""
        cbrelation.SelectedIndex = -1
        txtTown.Text = ""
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
        txtOrgTown.Text = ""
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
        Me.txtOrgPOBox.Text = ""
        Me.txtfname.Text = ""
        Me.txtfname1.Text = ""
        Me.txtNOKHouseNo.Text = ""
        Me.txtEmployerHouseNo.Text = ""
        Me.txtophone.Text = ""
        Me.txtMname.Text = ""
        Me.txtSalStep.Text = ""
        Me.txtSalScale.Text = ""
    '    Me.txtRetireAge.Text = ""
        Me.txtPLname.Text = ""
        Me.txtPresentAddress.Text = ""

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
        Me.txtSector.Text = ""
        Me.txtCaddress.Text = ""
        Me.txtCaddress1.Text = ""
        Me.txtEmployerPhone.Text = ""
        Me.txtEmployerPhone.Text = ""
        Me.txtHouseNo.Text = ""
    '    Me.cbStatePosting.SelectedIndex = -1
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

    Private Function get_country(ByVal code As Integer) As String
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT name  FROM pencom_standalone..Country where CountryCode = '" & code & "' order by Name"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Country")
            dtUser = dsUser.Tables("Country")
            If dtUser.Rows.Count = 0 Then
                Return ""
            Else
            End If

        Catch ex As Exception
            MsgBox("Error: country " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return dtUser.Rows(0).Item(0).ToString
        conn.Close()

    End Function

    Private Sub get_country()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT name,CountryCode  FROM pencom_standalone..Country where CountryCode = '566' order by Name"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Country")
            dtUser = dsUser.Tables("Country")

            For i = 0 To dtUser.Rows.Count - 1
                Me.cbNationality.Items.Add(dtUser.Rows(i).Item(0))
            Next


            'For i = 0 To dtUser.Rows.Count - 1

            'cbNationality.DataSource = dtUser
            'cbNationality.DisplayMember = "name"
            'cbNationality.ValueMember = "CountryCode"
            'cbNationality.SelectedIndex = -1

            'Next

        Catch ex As Exception
            'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub get_state_load()
        'Dim i As Integer
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable

        'Me.cbstate.Items.Clear()
        'cbstate2.Items.Clear()
        'cbState3.Items.Clear()
        'Me.cbLGA.Items.Clear()

        'Try
        '    cmdUser = conn.CreateCommand
        '    cmdUser.CommandText = "SELECT stateName FROM state where THE_COUNTRY_FK = (select THE_COUNTRY_FK FROM TBLCOUNTRIES WHERE txtCountry ='" & LTrim(RTrim(Me.cbNationality.Text)) & "' )"
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "tblcountries")
        '    dtUser = dsUser.Tables("tblcountries")
        '    For i = 0 To dtUser.Rows.Count - 1
        '        Me.cbstate.Items.Add(dtUser.Rows(i).Item(0))
        '        Me.cbstate2.Items.Add(dtUser.Rows(i).Item(0))
        '        Me.cbState3.Items.Add(dtUser.Rows(i).Item(0))
        '        ' Me.cbStatePosting.Items.Add(dtUser.Rows(i).Item(0))

        '    Next
        'Catch ex As Exception
        '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        'End Try
        'conn.Close()
        Me.cbtitle.Focus()


    End Sub

    Private Sub get_state()



        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4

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
            '''''''enpowerv2'''''''''''''
            'cmdUser.CommandText = "SELECT Name,Symbol FROM prgstate where THE_COUNTRY_FK = '145' order by Name "
            '''''''''''''''''''''''''''''

            cmdUser.CommandText = "SELECT stateName,code FROM state where countryid = '167' order by stateName"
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
        conn.ConnectionString = cont_string_v4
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
            cmdUser.CommandText = "SELECT distinct Value FROM Relationships"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Relationships")
            dtUser = dsUser.Tables("Relationships")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbrelation.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_LGA()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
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

            '''''''enpower 2.0'''''''''''''
            'cmdUser.CommandText = "SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode.Text & "' order by NAME "

            '''''''''''''''''''''''''''''''

            cmdUser.CommandText = "SELECT a.lgaName, a.Code FROM lga a, state b where a.stateid = b.stateid and b.code = '" & Me.txtStateCode.Text & "' order by lgaName"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1

                Me.cbLGA.Items.Add(dtUser.Rows(i).Item(0))

            Next


        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        End Try
        conn.Close()
    End Sub


    Private Sub get_state2()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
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
            cmdUser.CommandText = "SELECT stateName FROM state where countryid = '" & Me.lblCountryID.Text & "' order by stateName "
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
        conn.ConnectionString = cont_string_v4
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


            '''''''enpower 2.0'''''''''''''
            ' cmdUser.CommandText = " SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode2.Text & "' order by NAME "
            '''''''''''''''''''''''''''''''

            cmdUser.CommandText = "SELECT a.lgaName, a.Code FROM lga a, state b where a.stateid = b.stateid and b.code = '" & Me.txtStateCode2.Text & "' order by lgaName"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLGA2.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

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
            'If chkMilitary.Checked = True Then
            '    btn = 1
            'Else
            '    btn = 0
            'End If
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



            Dim sex As String = cbMstatus.Text, msType As Integer

            Select Case sex

                Case Is = "Single"
                    msType = 1

                Case Is = "Married"
                    msType = 2

                Case Is = "Divorced"
                    msType = 3

                Case Is = "Widow"
                    msType = 4

                Case Is = "Widower"
                    msType = 5


            End Select



            myComm.CommandText = "update pencom_standalone.dbo.employee set MEMBER_FIRSTNAME ='" & Me.txtfname.Text & "', MEMBER_OTHER_NAMES= '" & Me.txtMname.Text & "', MEMBER_LAST_NAME='" & txtsurname.Text & "',MEMBER_TITLE ='" & cbtitle.Text & "',DATE_OF_BIRTH ='" & txtDateOfBirth.Text & "', SEX ='" & CbSex.Text & "', NATIONALITY ='566', MEMBER_EMAIL= '" & txtemail.Text & "', MEMBER_PHONE ='" & txtmphone.Text & "', PERMANENT_HOME_ADDRESS='" & Me.txtHouseNo.Text & "',MEMBER_PHONE='" & txtmphone.Text & "',EmployeeContribution='" & Convert.ToDouble(txtEECont.Text) & "',EmployerContribution='" & Convert.ToDouble(txtERCont.Text) & "',PERMANENT_HOME_ADDRESS='" & txtHouseNo.Text & "',FileNo='" & txtOrgPOBox.Text & "',Designation='" & txtSector.Text & "',EmployerCode='" & txtEmpCode.Text & "',Grade_step='" & txtSalStep.Text & "',Grade_level='" & txtGrade.Text & "',OfficeAddress='" & txtOrgAddress.Text & "',NameofOrganisation='" & txtOrg.Text & "',DateOfFirstEmployement ='" & Me.txtDOE.Text & "',STATE_OF_ORIGIN ='" & Me.txtStateCode.Text & "',LGA ='" & Me.txtLGACode.Text & "',Salary_structure ='" & Me.txtSalScale.Text & "',StateofPosting ='" & Me.txtStateCode4.Text & "',NEXT_OF_KIN_LAST_NAME ='" & Me.txtsurname1.Text & "',NEXT_OF_KIN_FIRST_NAME ='" & Me.txtfname1.Text & "',NEXT_OF_KIN_OTHER_NAMES ='" & Me.txtMname1.Text & "',NEXT_OF_KIN_SEX ='" & Me.cbSex2.Text & "',NEXT_OF_KIN_ADDRESS ='" & Me.txtCaddress.Text & "',NEXT_OF_KIN_TITLE ='" & Me.cbtitle2.Text & "',NEXT_OF_KIN_RELATIONSHIP ='" & Me.cbrelation.Text & "',State ='" & Me.txtStateCode4.Text & "',Town ='" & txtOrgZipCode.Text & "'"


            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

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

        'Dim tLength As Integer = 50
        'Dim iLen As Integer = 0
        'iLen = address1.Length + address2.Length + address3.Length

        'If iLen > tLength Then
        '    Return False
        'Else
        '    Return True
        'End If


    End Function
    Private Function check_state_match_LGA(ByVal stateCode As String, ByVal LGACode As String) As Boolean

        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable

        'Try
        '    cmdUser = conn.CreateCommand
        '    cmdUser.CommandText = "select lgaCode from prgstate a,prgLGA b where a.stateID = b.stateID and symbol = '" & stateCode & "' and lgaCode in ('" & LGACode & "') "

        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "prgLGA")
        '    dtUser = dsUser.Tables("prgLGA")
        '    If dtUser.Rows.Count = 1 Then
        '        Return True
        '    Else
        '        Return False
        '    End If
        'Catch ex As Exception
        '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        'End Try
        'conn.Close()

    End Function

    Private Sub get_state3()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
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

            cmdUser.CommandText = "SELECT stateName FROM state where CountryID = '167' order by stateName"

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
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub


    Private Sub get_LGA3()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbLGA3.Items.Clear()
        txtLGACode3.Text = ""

        Try
            cmdUser = conn.CreateCommand

            '''''''enpower 2.0'''''''''''''
            ' cmdUser.CommandText = " SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode3.Text & "' order by NAME "
            '''''''''''''''''''''''''''''''

            cmdUser.CommandText = "SELECT a.lgaName, a.Code FROM lga a, state b where a.stateid = b.stateid and b.code = '" & Me.txtStateCode3.Text & "' order by lgaName"


            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLGA3.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            ' MsgBox("Error: LGA3" & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_state4()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbState4.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT stateName FROM state where CountryID = '167' order by stateName"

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
            'MsgBox("Error: get State4 " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub get_LGA4()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbLGA4.Items.Clear()
        txtLGACode4.Text = ""
        Try
            cmdUser = conn.CreateCommand

            '''''''enpower 2.0'''''''''''''
            ' cmdUser.CommandText = " SELECT a.Name, LgaCode FROM prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & Me.txtStateCode4.Text & "' order by NAME "
            '''''''''''''''''''''''''''''''

            cmdUser.CommandText = "SELECT a.lgaName, a.Code FROM lga a, state b where a.stateid = b.stateid and b.code = '" & Me.txtStateCode4.Text & "' order by lgaName"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbLGA4.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Function Set_StatePosting(ByVal state As String) As String

        Dim sql As String = ""
        Dim contt_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        Dim statename As String = ""
        cmdUser = conn.CreateCommand
        Try
            sql = "select stateNAME from state where code ='" & state & "'"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            statename = dtUser.Rows(i).Item("stateNAME")
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
        Return statename


    End Function

    Private Sub get_stateposting()
      '  Dim i As Integer
      '  Dim conn As New SqlClient.SqlConnection
      '  conn.ConnectionString = cont_string_v4
      '  conn.Open()
      '  Dim cmdUser As New SqlClient.SqlCommand
      '  Dim daUser As New SqlClient.SqlDataAdapter
      '  Dim dsUser As New DataSet
      '  Dim dtUser As New DataTable
      '  ' conn = GetConnect()

      ''  cbStatePosting.Items.Clear()
      '  Try
      '      cmdUser = conn.CreateCommand
      '      cmdUser.CommandText = "select stateNAME, code from state where countryid = '167' order by stateNAME "
      '      daUser.SelectCommand = cmdUser
      '      daUser.Fill(dsUser, "prgstate")
      '      dtUser = dsUser.Tables("prgstate")
      '      For i = 0 To dtUser.Rows.Count - 1
      '          ' Me.cbStatePosting.Items.Add(dtUser.Rows(i).Item(0))

      '          cbStatePosting.DataSource = dtUser
      '          cbStatePosting.DisplayMember = "stateNAME"
      '          cbStatePosting.ValueMember = "code"
      '          cbStatePosting.SelectedIndex = -1


      '      Next
      '  Catch ex As Exception
      '      '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
      '  End Try
      '  conn.Close()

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

  Private Sub finallcheck_2()

        Dim v As New VEnrollment
        valstatusDOB = 0
        v.BDate = CDate(Me.txtDateOfBirth.Text)
        If valstatusDOB = 1 Then
            ErrorProvider1.SetError(Me.txtDOB, "Age must be positive and greater than 15")
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDateOfBirth, "")
        End If


       If Me.txtOrgAddress.Text = "" Then
            ErrorProvider1.SetError(Me.txtOrgAddress, "Information is Required...")
            Me.btnNext.Enabled = False
            txtOrgAddress.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtOrgAddress, "")
        End If

        If Me.txtOrgTown.Text = "" Then
            ErrorProvider1.SetError(Me.txtOrgTown, "Information is Required...")
            Me.btnNext.Enabled = False
            txtOrgTown.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtOrgTown, "")
        End If

        If Me.txtNatureOfBusiness.Text = "" Then
            ErrorProvider1.SetError(Me.txtNatureOfBusiness, "Information is Required...")
            Me.btnNext.Enabled = False
            txtNatureOfBusiness.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtNatureOfBusiness, "")
        End If


        If Me.txtEmpCode.Text = "" Then
            ErrorProvider1.SetError(Me.txtEmpCode, "Information is Required...")
            Me.btnNext.Enabled = False
            txtEmpCode.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtEmpCode, "")
        End If

        If Me.txtEmployerHouseNo.Text = "" Then
            ErrorProvider1.SetError(Me.txtEmployerHouseNo, "Information is Required...")
            Me.btnNext.Enabled = False
            txtEmployerHouseNo.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtEmployerHouseNo, "")
        End If

        If Me.txtmphone.Text = "" Then
            ErrorProvider1.SetError(Me.txtmphone, "Information is Required...")
            Me.btnNext.Enabled = False
            txtmphone.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtmphone, "")
        End If

        If Me.txtmphone2.Text = "" Then
            ErrorProvider1.SetError(Me.txtmphone2, "Information is Required...")
            Me.btnNext.Enabled = False
            txtmphone2.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtmphone2, "")
        End If

        If Me.txtNOKHouseNo.Text = "" Then
            ErrorProvider1.SetError(Me.txtNOKHouseNo, "Information is Required...")
            Me.btnNext.Enabled = False
            txtNOKHouseNo.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtNOKHouseNo, "")
        End If


        If Me.txttow2.Text = "" Then
            ErrorProvider1.SetError(Me.txttow2, "Information is Required...")
            Me.btnNext.Enabled = False
            txttow2.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txttow2, "")
        End If



       ' If CDate(Format(Me.txtDateConfirm.Value, "M/d/yyyy")) = CDate(Format(Now(), "M/d/yyyy")) Then
       '     '   MsgBox("Confirmation Date Cannot be a Current Date..", , "Verification")
       '     ErrorProvider1.SetError(Me.txtDateConfirm, "Confirmation Date Cannot be a Current Date..")
       '     txtDateConfirm.Focus()
       '     Me.btnNext.Enabled = False
       '     Exit Sub
       ' Else
       '     ErrorProvider1.SetError(Me.txtDateConfirm, "")
       ' End If

        'If valstatus = 1 Or valstatusDOB = 1 Then
        If valstatusDOB = 1 Then
            Exit Sub
        Else
        End If

        CommitChange()

    End Sub


    Private Sub finallcheck()
        '  Match_Status()
        ' Match_Status2()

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


       If Me.txtDOE.Text = "" Then
            ErrorProvider1.SetError(Me.txtDOE, "Information is Required...")
            Me.btnNext.Enabled = False
            txtDOE.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtDOE, "")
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






        If check_Address_Length(txtOrgAddress.Text, txtOrgTown.Text, txtOrgZipCode.Text) = False Then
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


        If check_Address_Length(txtHouseNo.Text, txtTown.Text, txtPOBox.Text) = False Then
            ErrorProvider1.SetError(Me.txtHouseNo, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
            btnNext.Enabled = False
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtHouseNo, "")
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


        'If cbStatePosting.Text = "" Then
        '    ErrorProvider1.SetError(Me.cbStatePosting, "Select Posting State")
        '    Me.btnNext.Enabled = False
        '    cbStatePosting.Focus()
        '    ' MsgBox("Select Posting State")

        'Else
        '    ErrorProvider1.SetError(Me.cbStatePosting, "")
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


        If Me.txtSector.Text = "" Then
            'MsgBox("Enter Value For Total Contribution")
            ErrorProvider1.SetError(Me.txtSector, "Information is Required...")
            Me.btnNext.Enabled = False
            txtSector.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtSector, "")
        End If



        If Me.txtEmployerPhone.Text = "" Then
            'MsgBox("Enter Value For Annual Contribution")
            ErrorProvider1.SetError(Me.txtEmployerPhone, "Enter Value For Total Contribution")
            Me.btnNext.Enabled = False
            txtEmployerPhone.Focus()
            Exit Sub
        Else
            ErrorProvider1.SetError(Me.txtEmployerPhone, "")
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

        'If Me.txtBatchNo.Text = "" Or Me.txtaskID.Text = "" Then
        '    MsgBox("Please Enter a the Batch-No and the task ID as approapriate...")
        '    Exit Sub
        'End If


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

            '    load_data()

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
        Me.lblCompAddy2.Text = Me.txtOrgTown.Text
        Me.lblTown.Text = Me.txtOrgZipCode.Text
        Me.lblLGA.Text = Me.cbLGA4.Text
        Me.lblState.Text = Me.cbState4.Text

    End Sub
    Private Sub txtaskID_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtaskID.LostFocus


        Me.txtaskID.Text = UCase(txtaskID.Text)
        Dim t As String = Me.txtaskID.Text
        If t.StartsWith("T") And t.Length = 11 Then
        Else
            ' MsgBox("Task ID Not in the Right Syntax..", MsgBoxStyle.Information)
            'Me.txtaskID.Text = ""
            'Exit Sub
        End If


        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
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

        'Dim v As New VEnrollment
        'Me.CbSex.Text = UCase(CbSex.Text)
        'v.PAdata = CStr(Me.CbSex.Text)

        'If Me.CbSex.Text = "" Then

        '    ErrorProvider1.SetError(Me.CbSex, "Select Participant's Sex")
        '    Me.btnSave.Enabled = False
        '    valstatus = 1
        '    Exit Sub
        'Else
        '    ErrorProvider1.SetError(Me.CbSex, "")
        'End If


        '    Match_Status()
    End Sub

    Private Sub cbMstatus_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbMstatus.LostFocus

        'If Me.cbMstatus.Text = "" Then
        '    ErrorProvider1.SetError(Me.cbMstatus, "Select Participant's Sex")
        '    Me.btnSave.Enabled = False
        '    valstatus = 1
        '    Exit Sub
        'Else
        '    ErrorProvider1.SetError(Me.cbMstatus, "")
        'End If

        '  Match_Status()

        'If valstatus = 1 Then

        'Else
        '    cbMstatus.BackColor = Color.White
        '    CbSex.BackColor = Color.White

        'End If
    End Sub

    Private Sub txtDOB_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDOB.LostFocus

        'Dim v As New VEnrollment

        'valstatusDOB = 0
        'v.BDate = CDate(Me.txtDOB.Text)
        'If valstatusDOB = 1 Then

        '    ErrorProvider1.SetError(Me.txtDOB, "Age must be positive and greater than 15")

        'Else

        '    ErrorProvider1.SetError(Me.txtDOB, "")
        'End If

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

                'ErrorProvider1.SetError(Me.cbNationality, "Information is Required...")
                Exit Sub
            Else
                ' ErrorProvider1.SetError(Me.cbNationality, "")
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

            ' ErrorProvider1.SetError(Me.cbstate, "Information is Required...")
            Exit Sub
        Else

            ' ErrorProvider1.SetError(Me.cbstate, "")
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
    Private Function getStateCode(ByVal stateNames As String) As String

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select stateID, code from state where stateName = '" & stateNames & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")


        Catch ex As Exception
            'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try


        Return dtUser.Rows(0).Item("code").ToString

    End Function

    Private Sub cbstate_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbstate.SelectedIndexChanged

        Dim v As New VEnrollment
        valstatus = 0
        Me.cbstate.Text = UCase(cbstate.Text)
        v.PAdata = Me.cbstate.Text
        If valstatus = 1 Then

            '   ErrorProvider1.SetError(Me.cbstate, "Information is Required...")
            Exit Sub
        Else

            ' ErrorProvider1.SetError(Me.cbstate, "")
        End If


        Me.lblStateID.Text = ""
        Me.lblLGAid.Text = ""

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select stateID, CODE from state where STATEName = '" & LTrim(RTrim(CStr(Me.cbstate.SelectedItem))) & "'"
            ' select stateID, CODE from state where STATEName = 'LAGOS'

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                Me.lblStateID.Text = dtUser.Rows(i).Item("stateID").ToString
                Me.txtStateCode.Text = dtUser.Rows(i).Item("code").ToString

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

            '  ErrorProvider1.SetError(Me.cbLGA, "Information is Required...")
        Else

            ' ErrorProvider1.SetError(Me.cbLGA, "")
        End If
        Exit Sub



    End Sub
    Private Sub cbLGA_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA.SelectedIndexChanged
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand


            ' cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.Code from lga a, state b where a.stateid = b.stateid and b.code = '" & txtStateCode.Text & "' and a.LGANAME = '" & LTrim(RTrim(Me.cbLGA.Text)) & "'"



            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.lblLGAid.Text = dtUser.Rows(i).Item("LgaID").ToString
                Me.txtLGACode.Text = dtUser.Rows(i).Item("Code").ToString
            Next

            ' Me.txtLGACode.Text = Me.cbLGA.SelectedValue

        Catch ex As Exception
            '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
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

            '  ErrorProvider1.SetError(Me.cbstate2, "Information is Required...")
            Exit Sub
        Else

            ' ErrorProvider1.SetError(Me.cbstate2, "")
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
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbstate2.SelectedItem))) & "'"
            cmdUser.CommandText = "select stateID, CODE from state where STATEName = '" & LTrim(RTrim(CStr(Me.cbstate2.SelectedItem))) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")

            For i = 0 To dtUser.Rows.Count - 1

                Me.txtStateCode2.Text = dtUser.Rows(i).Item("CODE").ToString

            Next


            get_LGA2()

        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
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

            '  ErrorProvider1.SetError(Me.cbLGA2, "Information is Required...")
        Else

            '  ErrorProvider1.SetError(Me.cbLGA2, "")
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


            ' cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode2.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA2.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.Code from lga a, state b where a.stateid = b.stateid and b.code = '" & txtStateCode2.Text & "' and a.LGANAME = '" & LTrim(RTrim(Me.cbLGA2.Text)) & "'"


            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtLGACode2.Text = dtUser.Rows(i).Item("Code").ToString
            Next


        Catch ex As Exception
            '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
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
            '    ErrorProvider1.SetError(Me.txtemail, "E-mail address not valid...")

            txtemail.Text = ""
        Else
            '  ErrorProvider1.SetError(Me.txtemail, "")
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
            ' ErrorProvider1.SetError(Me.cbtitle2, "Please Select Title")
            Exit Sub
        Else
            Me.txtitle1.Text = ""
            Me.txtitle1.Enabled = False
            '  ErrorProvider1.SetError(Me.cbtitle2, "")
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
            '  ErrorProvider1.SetError(Me.cbtitle2, "Please Select Title")
            Exit Sub
        Else
            Me.txtitle1.Text = ""
            Me.txtitle1.Enabled = False
            ' ErrorProvider1.SetError(Me.cbtitle2, "")
        End If



    End Sub

    Private Sub cbSex2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbSex2.LostFocus

        'valstatus = 0
        'Match_Status2()

        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.cbSex2, "Select Correct Sex")
        'Else

        '    ErrorProvider1.SetError(Me.cbSex2, "")
        'End If


        'Dim v As New VEnrollment
        'Me.cbSex2.Text = UCase(cbSex2.Text)
        'v.PAdata = CStr(Me.cbSex2.Text)

        'If Me.cbSex2.Text = "" Then

        '    ErrorProvider1.SetError(Me.cbSex2, "Select Participant's Sex")
        '    Me.btnSave.Enabled = False
        '    valstatus = 1
        '    Exit Sub
        'Else
        '    ErrorProvider1.SetError(Me.cbSex2, "")
        'End If




    End Sub



    Private Sub cbSex2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbSex2.SelectedIndexChanged

    End Sub
    Private Sub cbState3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbState3.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        Me.cbState3.Text = UCase(cbState3.Text)
        v.PAdata = Me.txtStateCode3.Text
        If valstatus = 1 Then

            '  ErrorProvider1.SetError(Me.cbState3, "Information is Required...")
            Exit Sub
        Else

            '  ErrorProvider1.SetError(Me.cbState3, "")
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
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbState3.SelectedItem))) & "'"

            cmdUser.CommandText = "select stateID, CODE from state where STATEName = '" & LTrim(RTrim(CStr(Me.cbState3.SelectedItem))) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                ' Me.lblStateID.Text = dtUser.Rows(i).Item("stateID").ToString
                Me.txtStateCode3.Text = dtUser.Rows(i).Item("CODE").ToString
            Next
            get_LGA3()

        Catch ex As Exception
            '   MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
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
            '  ErrorProvider1.SetError(Me.cbState4, "Information is Required...")
            Exit Sub
        Else
            'cbState4.BackColor = Color.White
            ' ErrorProvider1.SetError(Me.cbState4, "")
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
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select stateID, symbol from prgstate where Name = '" & LTrim(RTrim(CStr(Me.cbState4.SelectedItem))) & "'"

            cmdUser.CommandText = "select stateID, CODE from state where STATEName = '" & LTrim(RTrim(CStr(Me.cbState4.SelectedItem))) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtStateCode4.Text = dtUser.Rows(i).Item("CODE").ToString
            Next
            get_LGA4()
        Catch ex As Exception
            '   MsgBox("Error: cb4SelectedIndexChange" & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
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
            '  ErrorProvider1.SetError(Me.cbLGA4, "Information is Required...")
        Else
            'cbLGA3.BackColor = Color.White
            '  ErrorProvider1.SetError(Me.cbLGA4, "")
        End If
    End Sub




    Private Sub cbLGA4_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA4.SelectedIndexChanged


        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand


            ' cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode4.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA4.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.Code from lga a, state b where a.stateid = b.stateid and b.code = '" & txtStateCode4.Text & "' and a.LGANAME = '" & LTrim(RTrim(Me.cbLGA4.Text)) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtLGACode4.Text = dtUser.Rows(i).Item("Code").ToString
            Next

        Catch ex As Exception
            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()


    End Sub

    Private Sub txtfileno_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgPOBox.LostFocus

        'Dim v As New VEnrollment
        Me.txtOrgPOBox.Text = UCase(txtOrgPOBox.Text)
        ' v.PAdata = Me.txtfileno.Text
    End Sub



    Private Sub txtdateEmployment_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtdateEmployment.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        v.EDate = Me.txtdateEmployment.Text
        If valstatus = 1 Then

            '   ErrorProvider1.SetError(Me.txtdateEmployment, "Date Must not be in future")

        Else

            '  ErrorProvider1.SetError(Me.txtdateEmployment, "")

        End If
    End Sub
    Private Sub txtDateConfirm_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDateConfirm.LostFocus
        Dim v As New VEnrollment
        valstatus = 0
        v.CCDate = Me.txtDateConfirm.Text
        If valstatus = 1 Then
            '  ErrorProvider1.SetError(Me.txtDateConfirm, "Date Must not be in future")
        Else
            '  ErrorProvider1.SetError(Me.txtDateConfirm, "")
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

    Private Sub txtAnnualSal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmployerPhone.LostFocus

        If txtEmployerPhone.Text = "" Or System.Char.IsNumber(Me.txtEmployerPhone.Text) = False Then
            txtEmployerPhone.Text = "0"
        Else
        End If

    End Sub



    Private Sub txtAnnualSal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmployerPhone.TextChanged

    End Sub

    Private Sub txtPayinOrg_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPayinOrg.LostFocus


        '   get_stateposting()
    End Sub
    Private Sub cbStatePosting_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim v As New VEnrollment
        'valstatus = 0
        'v.PAdata = Me.cbStatePosting.Text
        'If valstatus = 1 Then
        '    'cbStatePosting.BackColor = Color.Red
        '    ' ErrorProvider1.SetError(Me.cbStatePosting, "Information is Required...")
        'Else
        '    'cbStatePosting.BackColor = Color.White
        '    '  ErrorProvider1.SetError(Me.cbStatePosting, "")
        'End If
    End Sub

    Private Sub cbStatePosting_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtEmpCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmpCode.LostFocus

        Dim v As New VEnrollment
        valstatus = 0
        Me.txtEmpCode.Text = UCase(txtEmpCode.Text)
        v.PAdata = Me.txtEmpCode.Text
        If valstatus = 1 Then
            'txtEmpCode.BackColor = Color.Red
            '  ErrorProvider1.SetError(Me.txtEmpCode, "Information is Required...")
        Else
            'txtEmpCode.BackColor = Color.White
            '  ErrorProvider1.SetError(Me.txtEmpCode, "")
        End If

    End Sub

    Private Sub txtYrhouseallow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrhouseallow.LostFocus

        If System.Char.IsNumber(Me.txtYrhouseallow.Text) = True Then
            '  ErrorProvider1.SetError(Me.txtYrhouseallow, "")
            Exit Sub
        Else

            '  ErrorProvider1.SetError(Me.txtYrhouseallow, "Enter Numbers Only...")
        End If

    End Sub




    Private Sub txtYrhouseallow_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYrhouseallow.TextChanged

    End Sub

    Private Sub txtYrTransAllow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrTransAllow.LostFocus

        If System.Char.IsNumber(Me.txtYrTransAllow.Text) = True Then
            '  ErrorProvider1.SetError(Me.txtYrTransAllow, "")
            Exit Sub
        Else
            '  ErrorProvider1.SetError(Me.txtYrTransAllow, "Enter Numbers Only...")

        End If

    End Sub



    Private Sub txtYrTransAllow_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYrTransAllow.TextChanged

    End Sub

    Private Sub txtOtherAllow_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOtherAllow.LostFocus

        '  If System.Char.IsNumber(Me.txtOtherAllow.Text) = True Then
        'ErrorProvider1.SetError(Me.txtOtherAllow, "")
        '  finallcheck()
        'Else
        'ErrorProvider1.SetError(Me.txtYrTransAllow, "Enter Numbers Only...")
        'Exit Sub
        'End If


    End Sub

    Private Sub txtOrgAddress2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgTown.LostFocus
        'Me.txtOrgAddress2.Text = UCase(txtOrgAddress2.Text)


        'If txtOrgAddress2.Text.Length > 50 Or check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtOrgAddress2, "Information Required for the address should not be more than 50 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtOrgAddress2, "")
        'End If

    End Sub

    Private Sub txtOrgAddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgAddress.LostFocus
        'Me.txtOrgAddress.Text = UCase(txtOrgAddress.Text)
        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtOrgAddress.Text = UCase(txtOrgAddress.Text)
        'v.PAdata = Me.txtOrgAddress.Text

        'If valstatus = 1 Or txtOrgAddress.Text.Length > 50 Or check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtOrgAddress, "Information Required for the address should not be more than 50 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtOrgAddress, "")
        'End If

    End Sub



    Private Sub txtOrgAddress3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrgZipCode.LostFocus
        'Me.txtOrgAddress3.Text = UCase(txtOrgAddress3.Text)




        'If txtOrgAddress3.Text.Length > 50 Or check_Address_Length(txtOrgAddress.Text, txtOrgAddress2.Text, txtOrgAddress3.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtOrgAddress3, "Information Required for the address should not be more than 50 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtOrgAddress3, "")
        'End If


        'get_state4()
    End Sub



    Private Sub txtOrgAddress3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrgZipCode.TextChanged

    End Sub

    Private Sub txtdesignation_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSector.LostFocus

        'Dim v As New VEnrollment
        'Me.txtdesignation.Text = UCase(txtdesignation.Text)


        'v.PAdata = Me.txtdesignation.Text
        'If valstatus = 1 Then
        '    'Me.txtOrgAddress.BackColor = Color.Red
        '    ErrorProvider1.SetError(Me.txtdesignation, "Information is Required...")
        'Else
        '    'Me.txtOrgAddress.BackColor = Color.White
        '    ErrorProvider1.SetError(Me.txtdesignation, "")
        '    Me.txtdesignation.Text = UCase(txtdesignation.Text)
        'End If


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

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtfname.Text = UCase(txtfname.Text)
        'v.PAdata = Me.txtfname.Text

        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.txtfname, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.txtfname, "")
        'End If


    End Sub






    Private Sub txtsurname_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtsurname.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtsurname.Text = UCase(txtsurname.Text)
        'v.PAdata = Me.txtsurname.Text

        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.txtsurname, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.txtsurname, "")
        'End If

    End Sub



    Private Sub txtaddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtHouseNo.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtaddress.Text = UCase(txtaddress.Text)
        'v.PAdata = Me.txtaddress.Text

        'If valstatus = 1 Or txtaddress.Text.Length > 50 Or check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtaddress, "Information is Required,not More than 50 characters and Total Address not more than 80 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtaddress, "")
        'End If

    End Sub

    Private Sub txtaddress2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTown.LostFocus

        'Me.txtaddress2.Text = UCase(txtaddress2.Text)

        'If txtaddress2.Text.Length > 50 Or check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtaddress2, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtaddress2, "")
        'End If

    End Sub


    Private Sub txtsurname1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtsurname1.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtsurname1.Text = UCase(txtsurname1.Text)
        'v.PAdata = Me.txtsurname1.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.txtsurname1, "Information is Required...")
        'Else
        '    ErrorProvider1.SetError(Me.txtsurname1, "")
        'End If

    End Sub

    Private Sub txtfname1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtfname1.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtfname1.Text = UCase(txtfname1.Text)
        'v.PAdata = Me.txtfname1.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.txtfname1, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.txtfname1, "")
        'End If

    End Sub

    Private Sub txtMname1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMname1.LostFocus

        'Dim v As New VEnrollment
        Me.txtMname1.Text = UCase(txtMname1.Text)
        'v.PAdata = Me.txtMname1.Text

    End Sub

    Private Sub cbrelation_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbrelation.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.cbrelation.Text = UCase(cbrelation.Text)
        'v.PAdata = Me.cbrelation.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.cbrelation, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.cbrelation, "")
        'End If

    End Sub

    Private Sub txtCaddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCaddress.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtCaddress.Text = UCase(txtCaddress.Text)
        'v.PAdata = Me.txtCaddress.Text

        'If valstatus = 1 Or txtCaddress.Text.Length > 50 Or check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then
        '    ErrorProvider1.SetError(Me.txtCaddress, "Total Address not more than 50 characters...")
        'Else
        '    ErrorProvider1.SetError(Me.txtCaddress, "")
        'End If

    End Sub

    Private Sub txtCaddress1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCaddress1.LostFocus

        'Me.txtCaddress1.Text = UCase(txtCaddress1.Text)


        'If txtCaddress1.Text.Length > 50 Or check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtCaddress1, "Total Address not more than 50 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtCaddress1, "")
        'End If

    End Sub

    Private Sub txtOrg_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOrg.LostFocus

      '  txtOrg.Text = txtOrg.Text.Replace("'", "''")

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.txtOrg.Text = UCase(txtOrg.Text)
        'v.PAdata = Me.txtOrg.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.txtOrg, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.txtOrg, "")
        'End If

    End Sub

    Private Sub cbLGA3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbLGA3.LostFocus

        'Dim v As New VEnrollment
        'valstatus = 0
        'Me.cbLGA3.Text = UCase(cbLGA3.Text)
        ''v.PAdata = Me.cbLGA3.Text
        'v.PAdata = Me.txtLGACode3.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.cbLGA3, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.cbLGA3, "")
        'End If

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


    Private Sub txtaddress3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPOBox.LostFocus

        'txtaddress3.Text = UCase(txtaddress3.Text)

        'If txtaddress3.Text.Length > 50 Or check_Address_Length(txtaddress.Text, txtaddress2.Text, txtaddress3.Text) = False Then

        '    ErrorProvider1.SetError(Me.txtaddress3, "Information should not be more than 50 characters and Total Address not more than 80 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txtaddress3, "")
        'End If

    End Sub

    Private Sub txttow2_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txttow2.LostFocus

        'Me.txttow2.Text = UCase(txttow2.Text)

        'If txttow2.Text.Length > 50 Or check_Address_Length(txtCaddress.Text, txtCaddress1.Text, txttow2.Text) = False Then

        '    ErrorProvider1.SetError(Me.txttow2, "Total Address not more than 50 characters...")
        'Else

        '    ErrorProvider1.SetError(Me.txttow2, "")
        'End If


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

    Private Sub cbtitle_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbtitle.SelectedIndexChanged

        'Dim v As New VEnrollment
        'Me.cbtitle.Text = UCase(cbtitle.Text)
        'v.PAdata = CStr(CStr(Me.cbtitle.Text))
        'If CStr(cbtitle.SelectedItem) = "Others" Then
        '    Me.txtitle.Enabled = True
        'ElseIf CStr(cbtitle.SelectedItem) = "" Then
        '    Me.txtitle.Enabled = False
        '    ErrorProvider1.SetError(Me.cbtitle, "Please Select Title")
        '    Exit Sub
        'Else
        '    Me.txtitle.Text = ""
        '    Me.txtitle.Enabled = False
        '    ErrorProvider1.SetError(Me.cbtitle, "")
        'End If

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

    Private Sub txtAgentCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAgentCode.LostFocus
        txtAgentCode.Text = UCase(txtAgentCode.Text)
    End Sub

    Private Sub cbEmployers_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEmployers.LostFocus
        txtEmpCode.Text = cbEmployers.SelectedValue

        'Dim v As New VEnrollment
        'valstatus = 0
        'v.PAdata = cbEmployers.Text
        'If valstatus = 1 Then

        '    ErrorProvider1.SetError(Me.cbEmployers, "Information is Required...")
        'Else

        '    ErrorProvider1.SetError(Me.cbEmployers, "")
        'End If


    End Sub

    Private Sub cbLGA3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbLGA3.SelectedIndexChanged

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_v4
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand


            '  cmdUser.CommandText = "select a.LgaID,a.LgaCode from prglga a, prgstate b where a.stateid = b.stateid and b.symbol = '" & txtStateCode3.Text & "' and a.NAME = '" & LTrim(RTrim(Me.cbLGA3.Text)) & "'"

            cmdUser.CommandText = "select a.LgaID,a.Code from lga a, state b where a.stateid = b.stateid and b.code = '" & txtStateCode3.Text & "' and a.LGANAME = '" & LTrim(RTrim(Me.cbLGA3.Text)) & "'"

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "prglga")
            dtUser = dsUser.Tables("prglga")
            For i = 0 To dtUser.Rows.Count - 1
                Me.txtLGACode3.Text = dtUser.Rows(i).Item("Code").ToString
            Next

        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()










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




    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click

        Try

            Me.loadGrid(Me.populateEmployee(0))

        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try



    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        newentry()
        newentry1()
        Try

            Me.loadGrid(populateEmployee(RTrim(LTrim(txtformRef.Text))))

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub cbErrors_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbErrors.SelectedIndexChanged
        Try
            Me.newentry()
            Me.newentry1()
            Me.loadGrid(populateEmployee(Me.cbErrors.SelectedValue.ToString, ""))
        Catch ex As Exception

        End Try



    End Sub

    Public Sub showRecord(ByVal formRef As String, ByVal status As Integer, ByVal errorlist As String)

        Try

            Me.Text = "Enrollment Correction Screen"
            '  newentry(gridEmployee.Rows(e.RowIndex).Cells(10).Value.ToString)
            newentry1()

            ' populateErrorList(Me.gridEmployee.Rows(e.RowIndex).Cells(11).Value.ToString())
            populateErrorList(errorlist)
            ' formno = gridEmployee.Rows(e.RowIndex).Cells(10).Value.ToString()
            load_data(formRef)

            grpPublic.Enabled = True
            gridEmployee.Enabled = True
            grpNextKin.Enabled = True
            Me.grpEmpRecords.Enabled = True
            Me.grpPrivate.Enabled = True

            'MsgBox("" & Me.gridEmployee.Rows(e.RowIndex).Cells(12).Value.ToString())

            'Dim status As Integer = CInt(status)

            'If Me.gridEmployee.Rows(e.RowIndex).Cells(12).Value.Equals(DBNull.Value) Then
            '    Me.Text = "Enrollment Correction Screen" & "                             Upload Status : Not Sent For PIN"
            'Else

            Select Case status

                Case Is = "0"
                    Me.Text = "Enrollment Correction Screen" & "                             Upload Status : Awaiting PIN"
                Case Is = "1"
                    Me.Text = "Enrollment Correction Screen" & "                             Upload Status : PIN Available"
                    'Case Is = "2"
                    '    Me.Text = Me.Text & "               Upload Status : PIN Error"
                Case Else
                    Me.Text = "Enrollment Correction Screen" & "                             Upload Status : PIN Error"

            End Select


            '  End If



        Catch ex As Exception

            '  MsgBox("" & ex.Message)

        End Try


    End Sub

    Private Sub gridEmployee_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellClick

        Try

            Me.Text = "Enrollment Correction Screen"
            newentry()
            newentry1()

            populateErrorList(Me.gridEmployee.Rows(e.RowIndex).Cells(11).Value.ToString())
            formno = gridEmployee.Rows(e.RowIndex).Cells(10).Value.ToString()
            load_data(Me.gridEmployee.Rows(e.RowIndex).Cells(10).Value.ToString())
            grpPublic.Enabled = True
            gridEmployee.Enabled = True
            grpNextKin.Enabled = True
            Me.grpEmpRecords.Enabled = True
            Me.grpPrivate.Enabled = True

            'MsgBox("" & Me.gridEmployee.Rows(e.RowIndex).Cells(12).Value.ToString())

            Dim status As Integer = CInt(gridEmployee.Rows(e.RowIndex).Cells(12).Value)

            If Me.gridEmployee.Rows(e.RowIndex).Cells(12).Value.Equals(DBNull.Value) Then
                Me.Text = "Enrollment Correction Screen" & "                             Upload Status : Not Sent For PIN"
            Else

                Select Case status

                    Case Is = "0"
                        Me.Text = "Enrollment Correction Screen" & "                             Upload Status : Awaiting PIN"
                    Case Is = "1"
                        Me.Text = "Enrollment Correction Screen" & "                             Upload Status : PIN Available"
                        'Case Is = "2"
                        '    Me.Text = Me.Text & "               Upload Status : PIN Error"
                    Case Else
                        Me.Text = "Enrollment Correction Screen" & "                             Upload Status : PIN Error"

                End Select


            End If



        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try

    End Sub


    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

'finallcheck()
finallcheck_2()



End Sub
Private Sub CommitChange()


        If Me.txtformRef.Text = "" Then
            MsgBox("Please select a record for Update", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        'MsgBox("" & btxtfname.Split("|")(0).ToString)

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, command As New SqlClient.SqlCommand
        myCon.ConnectionString = cont_string_v4
        myCon.Open()

        Dim sqlTran As SqlClient.SqlTransaction = myCon.BeginTransaction
        myComm = myCon.CreateCommand
        myComm.Transaction = sqlTran

        Dim txtOrgs As String
        txtOrgs = txtOrg.Text.ToString.Replace("'", "''")

        Try


Dim _title As String = "", _nationality As String = "", _nationality_emp As String = ""
_title = cbtitle.Text

If Me.cbtitle.Text = "MR" Then
_title = "Mr"
          ElseIf Me.cbtitle.Text = "MRS" Then
_title = "Mrs"
          ElseIf Me.cbtitle.Text = "MISS" Then
_title = "Miss"
          ElseIf Me.cbtitle.Text = "MS" Then
_title = "Ms"
End If


Dim dob As String = CDate(txtDateOfBirth.Text).Day & "/" & CDate(txtDateOfBirth.Text).Month & "/" & CDate(txtDateOfBirth.Text).Year

Dim Sql As String = "update pencom_standalone.dbo.employee set NATIONAL_I_D_CARD_NUM='" & txtNIN.Text & "', SEX ='" & CbSex.Text & "',MEMBER_TITLE ='" & _title & "',MEMBER_FIRSTNAME ='" & Me.txtfname.Text.Replace("'", "''") & "', MEMBER_OTHER_NAMES= '" & Me.txtMname.Text.Replace("'", "''") & "', MEMBER_LAST_NAME='" & txtsurname.Text.Replace("'", "''") & "', MEMBER_EMAIL= '" & txtemail.Text & "',  PRESENT_ADDRESS ='" & Me.txtPresentAddress.Text & "',ResidHouseNo ='" & Me.txtHouseNo.Text & "',mobileNo ='" & txtmphone.Text & "',txtPOBox ='" & txtPOBox.Text & "',STATE_OF_ORIGIN ='" & Me.txtStateCode.Text & "',LGA ='" & Me.txtLGACode.Text & "',txtEMPLOYER_POBOX ='" & txtOrgPOBox.Text & "',EmployerCode='" & txtEmpCode.Text & "',txtEMPLOYERSTREET='" & txtOrgAddress.Text & "',NameofOrganisation='" & txtOrgs & "',DateOfFirstEmployement ='" & DateTime.Parse(CDate(Me.txtDOE.Text)).ToString("yyyy-MM-dd") & "',StateofPosting ='" & txtStateCode4.Text & "',txtEMPLOYERLGA='" & txtLGACode4.Text & "',txtEMPLOYERCITY= '" & Me.txtOrgTown.Text & "',txtEMPLOYER_ZIPCODE = '" & Me.txtOrgZipCode.Text & "',PostalHouseNo = '" & Me.txtEmployerHouseNo.Text & "',NEXT_OF_KIN_LAST_NAME ='" & Me.txtsurname1.Text.Replace("'", "''") & "',NEXT_OF_KIN_FIRST_NAME ='" & Me.txtfname1.Text.Replace("'", "''") & "',NEXT_OF_KIN_OTHER_NAMES ='" & Me.txtMname1.Text.Replace("'", "''") & "',NOK_residentialaddress ='" & Me.txtCaddress.Text & "',NEXT_OF_KIN_STATE ='" & txtStateCode3.Text & "',NOK_LGA = '" & txtLGACode3.Text & "',NEXT_OF_KIN_TOWN ='" & txttow2.Text & "',NOK_HouseNo = '" & Me.txtHouseNo.Text & "',NEXT_OF_KIN_Email = '" & Me.txtemail2.Text & "', NOK_Phone = '" & Me.txtmphone2.Text & "', txtNatureOfBusiness = '" & Me.txtNatureOfBusiness.Text & "',RA_State = '" & txtStateCode2.Text & "',RESID_LGA = '" & txtLGACode2.Text & "',txtEMPLOYER_PHONE = '" & Me.txtEmployerPhone.Text & "', NOK_ZipCode = '" & txtNOKZipCode.Text & "',DATE_OF_BIRTH = '" & DateTime.Parse(CDate(Me.txtDateOfBirth.Text)).ToString("yyyy-MM-dd") & "'  where FormReferenceNo = '" & Me.txtformRef.Text & "'"



            myComm.CommandText = Sql
            myComm.ExecuteNonQuery()


If (DateTime.Parse(CDate(Me.txtDateOfBirth.Text)).ToString("yyyy-MM-dd") = DateTime.Parse(CDate(Me.lblDOB.Text)).ToString("yyyy-MM-dd")) = True Then

          Else


          myComm.CommandText = "insert into AuditEmployee  ([EmployeeID],[EmployerID],[FormReferenceNumber],[MeansOfIdentificationID],[FileNumber],[RSAPIN],[FirstName],[LastName],[MiddleName],[Sex],[DateOfBirth],[PlaceOfBirth],[MaidenName],[MaritalStatus],[NSITFMemberNo],[InsurerID],[FundID],[ContactAddress1],[ContactAddress2],[ContactCountryID],[ContactStateID],[ContactLGAID],[ResidentialAddress1],[ResidentialAddress2],[ResidentialCountryID],[ResidentialStateID],[ResidentialLGAID],[Phone],[Mobile],[Email],[CountryOfOriginID],[StateOfOriginID],[LGAOfOriginID],[StaffNumber],[DateOfEmployment],[DateOfConfirmation],[PostingAddress1],[PostingAddress2],[PostingCountryID],[PostingStateID],[PostingLGAID],[IsCurrentEmployment],[JobTitle],[Designation],[DateOfResignation],[GradeLevel],[Step],[SalaryStructure],[BasicSalary],[Transport],[Housing],[OtherPensionableSalary],[FirstEmploymentDate],[EmployeeContribution],[EmployerContribution],[IsCurrentCompensation],[RegistrationDate],[RegistrationStatus],[RegistrationErrorCode],[RegistrationAttempts],[RSAPINRegistrationDate],[Comment],[PrimaryPFAAgentCode],[SecondaryPFAAgentCode],[SendEStatement],[IsRetired],[DateRetired],[IsReEngaged],[DateReEngaged],[IsDeactivated],[DeactivationInitiatedBy],[DateDeactivationInitiated],[DeactivationConfirmedBy],[DateDeactivationConfirmed],[DateCreated],[CreatedByID],[DateModified],[ModifiedByID],[IsTransferedTo],[TransferedTo],[DateTransferedTo],[IsTransferedFrom],[TransferedFrom],[DateTransferedFrom],[IsDBAScheme],[TitleID],[LastEmployerID],[RelationshipID],[OfficeStreetAddress1],[OfficeStreetAddress2],[OfficeTown],[OfficeLGAID],[OfficeStateID],[OfficeCountryID],[DateOfDeath],[AccountName],[AccountNumber],[BankID],[BankBranchID],[HomePhoneCode],[HomePhoneNo],[OfficePhoneCode],[OfficePhoneNo],[FaxCode],[FaxNumber],[EmployerTown],[Verified],[GUID],[IsPooled],[RunPencomUpdate],[DatePooled],[EditedByMember],[MemberEditDate],[IsDeceased],[ResidHouseNo],[PostingHouseNo],[intBVN],[NATIONAL_ID],[txtPOBOX],[PostingZIPCODE],[PostingPOBOX],[DateJoinedIPPIS]) select [EmployeeID],[EmployerID],[FormReferenceNumber],[MeansOfIdentificationID],[FileNumber],[RSAPIN] ,[FirstName],[LastName],[MiddleName],[Sex],[DateOfBirth],[PlaceOfBirth],[MaidenName],[MaritalStatus],[NSITFMemberNo],[InsurerID],[FundID],[ContactAddress1],[ContactAddress2],[ContactCountryID],[ContactStateID],[ContactLGAID],[ResidentialAddress1],[ResidentialAddress2],[ResidentialCountryID],[ResidentialStateID],[ResidentialLGAID],[Phone],[Mobile],[Email],[CountryOfOriginID],[StateOfOriginID],[LGAOfOriginID],[StaffNumber],[DateOfEmployment],[DateOfConfirmation],[PostingAddress1],[PostingAddress2],[PostingCountryID],[PostingStateID],[PostingLGAID],[IsCurrentEmployment],[JobTitle],[Designation],[DateOfResignation],[GradeLevel],[Step],[SalaryStructure],[BasicSalary],[Transport],[Housing],[OtherPensionableSalary],[FirstEmploymentDate],[EmployeeContribution],[EmployerContribution],[IsCurrentCompensation],[RegistrationDate],[RegistrationStatus],[RegistrationErrorCode],[RegistrationAttempts],[RSAPINRegistrationDate],[Comment],[PrimaryPFAAgentCode],[SecondaryPFAAgentCode],[SendEStatement],[IsRetired],[DateRetired],[IsReEngaged],[DateReEngaged],[IsDeactivated],[DeactivationInitiatedBy],[DateDeactivationInitiated],[DeactivationConfirmedBy],[DateDeactivationConfirmed],[DateCreated],[CreatedByID],[DateModified],[ModifiedByID],[IsTransferedTo],[TransferedTo],[DateTransferedTo],[IsTransferedFrom],[TransferedFrom],[DateTransferedFrom],[IsDBAScheme],[TitleID],[LastEmployerID],[RelationshipID],[OfficeStreetAddress1],[OfficeStreetAddress2],[OfficeTown],[OfficeLGAID],[OfficeStateID],[OfficeCountryID],[DateOfDeath],[AccountName],[AccountNumber],[BankID],[BankBranchID],[HomePhoneCode],[HomePhoneNo],[OfficePhoneCode],[OfficePhoneNo],[FaxCode],[FaxNumber],[EmployerTown],[Verified],[GUID],[IsPooled],[RunPencomUpdate],[DatePooled],[EditedByMember],[MemberEditDate],[IsDeceased],[ResidHouseNo],[PostingHouseNo],[intBVN],[NATIONAL_ID],[txtPOBOX],[PostingZIPCODE],[PostingPOBOX],[DateJoinedIPPIS] from Employee where FormReferenceNumber = '" & Me.formno & "'"
            myComm.ExecuteNonQuery()


          myComm.CommandText = "update enpowerv4..Employee set DateOfBirth = '" & DateTime.Parse(CDate(Me.txtDateOfBirth.Text)).ToString("yyyy-MM-dd") & "'  where FormReferenceNumber = '" & Me.formno & "'"
            myComm.ExecuteNonQuery()

End If


            myComm.CommandText = "update pencom_standalone.dbo.employee set comment = null, Set_ID = null  where FormReferenceNo = '" & Me.formno & "'"
            'command.CommandType = CommandType.Text
            'command.Connection = myCon
            myComm.ExecuteNonQuery()



            ''''''''''''''''

            'Dim sx As String = "", bsx As String = bSex.Split("|")(0).ToString
            'If CbSex.Text = "M" Then
            '    sx = "1"
            'ElseIf CbSex.Text = "F" Then
            '    sx = "2"
            'End If

            'If bcbMstatus.Split("|")(0).ToString <> cbMstatus.Text Then

            '    myComm.CommandText = "insert into tblPSACorrectedField (txtFieldName,txtFieldValue,dteCreatedBy) values ('" & bcbMstatus.Split("|")(1) & "','" & bcbMstatus.Split("|")(0) & "','" & UName & "')"
            '    myComm.ExecuteNonQuery()

            'If btxtfname.Split("|")(0).Trim.ToString <> txtfname.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtfname.Split("|")(1) & "','" & txtfname.Text & "','" & btxtfname.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtMname.Split("|")(0).Trim.ToString <> txtMname.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtMname.Split("|")(1) & "','" & txtMname.Text & "','" & btxtMname.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()

            'Else
            'End If
            'If btxtsurname.Split("|")(0).Trim.ToString <> txtsurname.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtsurname.Split("|")(1) & "','" & txtsurname.Text & "','" & btxtsurname.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If bcbtitle.Split("|")(0).Trim.ToString <> cbtitle.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & bcbtitle.Split("|")(1) & "','" & cbtitle.Text & "','" & bcbtitle.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtDateOfBirth.Split("|")(0).Trim.ToString <> txtDateOfBirth.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtDateOfBirth.Split("|")(1) & "','" & txtDateOfBirth.Text & "','" & btxtDateOfBirth.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If bCbSex.Split("|")(0).Trim.ToString <> CbSex.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & bCbSex.Split("|")(1) & "','" & CbSex.Text & "','" & bCbSex.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtemail.Split("|")(0).Trim.ToString <> txtemail.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtemail.Split("|")(1) & "','" & txtemail.Text & "','" & btxtemail.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtmphone.Split("|")(0).Trim.ToString <> txtmphone.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtmphone.Split("|")(1) & "','" & txtmphone.Text & "','" & btxtmphone.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtEECont.Split("|")(0).Trim.ToString <> txtEECont.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtEECont.Split("|")(1) & "','" & txtEECont.Text & "','" & btxtEECont.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtERCont.Split("|")(0).Trim.ToString <> txtERCont.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtERCont.Split("|")(1) & "','" & txtERCont.Text & "','" & btxtERCont.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtaddress.Split("|")(0).Trim.ToString <> txtaddress.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtaddress.Split("|")(1) & "','" & txtaddress.Text & "','" & btxtaddress.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtfileno.Split("|")(0).Trim.ToString <> txtfileno.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtfileno.Split("|")(1) & "','" & txtfileno.Text & "','" & btxtfileno.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtdesignation.Split("|")(0).Trim.ToString <> txtdesignation.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtdesignation.Split("|")(1) & "','" & txtdesignation.Text & "','" & btxtdesignation.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtEmpCode.Split("|")(0).Trim.ToString <> txtEmpCode.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtEmpCode.Split("|")(1) & "','" & txtEmpCode.Text & "','" & btxtEmpCode.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtSalStep.Split("|")(0).Trim.ToString <> txtSalStep.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtSalStep.Split("|")(1) & "','" & txtSalStep.Text & "','" & btxtSalStep.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtGrade.Split("|")(0).Trim.ToString <> txtGrade.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtGrade.Split("|")(1) & "','" & txtGrade.Text & "','" & btxtGrade.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtOrgAddress.Split("|")(0).Trim.ToString <> txtOrgAddress.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtOrgAddress.Split("|")(1) & "','" & txtOrgAddress.Text & "','" & btxtOrgAddress.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtOrg.Split("|")(0).Trim.ToString <> txtOrg.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtOrg.Split("|")(1).ToString.Replace("'", "''") & "','" & txtOrg.Text & "','" & btxtOrg.Split("|")(0).ToString.Replace("'", "''") & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtDOE.Split("|")(0).Trim.ToString <> txtDOE.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtDOE.Split("|")(1) & "','" & txtDOE.Text & "','" & btxtDOE.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtStateCode.Split("|")(0).Trim.ToString <> txtStateCode.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtStateCode.Split("|")(1) & "','" & txtStateCode.Text & "','" & btxtStateCode.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtLGACode.Split("|")(0).Trim.ToString <> txtLGACode.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtLGACode.Split("|")(1) & "','" & txtLGACode.Text & "','" & btxtLGACode.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtSalScale.Split("|")(0).Trim.ToString <> txtSalScale.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtSalScale.Split("|")(1) & "','" & txtSalScale.Text & "','" & btxtSalScale.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If bcbStatePosting.Split("|")(0).Trim.ToString <> cbStatePosting.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & bcbStatePosting.Split("|")(1) & "','" & getStateCode(cbStatePosting.Text) & "','" & bcbStatePosting.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtsurname1.Split("|")(0).Trim.ToString <> txtsurname1.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtsurname1.Split("|")(1) & "','" & txtsurname1.Text & "','" & btxtsurname1.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtfname1.Split("|")(0).Trim.ToString <> txtfname1.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtfname1.Split("|")(1) & "','" & txtfname1.Text & "','" & btxtfname1.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtMname1.Split("|")(0).Trim.ToString <> txtMname1.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtMname1.Split("|")(1) & "','" & txtMname1.Text & "','" & btxtMname1.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If bcbtitle2.Split("|")(0).Trim.ToString <> cbtitle2.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & bcbtitle2.Split("|")(1) & "','" & cbtitle2.Text & "','" & bcbtitle2.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If bcbSex2.Split("|")(0).Trim.ToString <> cbSex2.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & bcbSex2.Split("|")(1) & "','" & cbSex2.Text & "','" & bcbSex2.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtCaddress.Split("|")(0).Trim.ToString <> txtCaddress.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtCaddress.Split("|")(1) & "','" & txtCaddress.Text & "','" & btxtCaddress.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If bcbrelation.Split("|")(0).Trim.ToString <> cbrelation.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & bcbrelation.Split("|")(1) & "','" & cbrelation.Text & "','" & bcbrelation.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtStateCode4.Split("|")(0).Trim.ToString <> txtStateCode4.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtStateCode4.Split("|")(1) & "','" & txtStateCode4.Text & "','" & btxtStateCode4.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If
            'If btxtOrgAddress3.Split("|")(0).Trim.ToString <> txtOrgAddress3.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtOrgAddress3.Split("|")(1) & "','" & txtOrgAddress3.Text & "','" & btxtOrgAddress3.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If

            'If btxtStateCode3.Split("|")(0).Trim.ToString <> txtStateCode3.Text.Trim Then

            '    myComm.CommandText = "insert into pencom_standalone.dbo.tblPSACorrectedField (txtFieldName,txtFieldValue,txtOldFieldValue,dteCreatedBy,txtFormID) values ('" & btxtStateCode3.Split("|")(1) & "','" & txtStateCode3.Text & "','" & btxtStateCode3.Split("|")(0) & "','" & UName & "','" & txtformRef.Text & "')"
            '    myComm.ExecuteNonQuery()
            'Else
            'End If


            sqlTran.Commit()
            Me.newentry()
            Me.newentry1()
            myCon.Close()
            MsgBox("Record Updated...", MsgBoxStyle.Information)




            Me.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try

    End Sub

    Private Sub btnDate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDate.Click

        newentry()
        newentry1()
        Try

            Me.loadGrid(populateEmployee(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text)))

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, command As New SqlClient.SqlCommand
        myCon.ConnectionString = cont_string_v4
        myCon.Open()
        Try

            If Me.txtformRef.Text = "" Then
                MsgBox("Please Select the Record to Reset", MsgBoxStyle.Information)
                newentry()
                newentry1()
                Exit Sub
            Else
            End If


            If MsgBox("Do You Want to ReSet the Selected Enrollment Form for PIN Fetch ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                myComm.CommandText = "update pencom_standalone.dbo.employee SET  comment = NULL,Set_ID = null where FormReferenceNo = '" & Me.txtformRef.Text & "'"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()
                newentry()
                newentry1()
                MsgBox("Record Reset Successfully", MsgBoxStyle.Information)
                Me.Close()

            Else
            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub


    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked


        If myDt.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New StringBuilder
                'Dim i As Integer = 0
                myWriter.Write(myDt.Columns(17).ColumnName & ",") 'MEMBER_TITLE
                myWriter.Write(myDt.Columns(14).ColumnName & ",") 'MEMBER_OTHER_NAMES
                myWriter.Write(myDt.Columns(15).ColumnName & ",") 'MEMBER_FIRSTNAME
                myWriter.Write(myDt.Columns(16).ColumnName & ",") 'MEMBER_LAST_NAME
                myWriter.Write(myDt.Columns(7).ColumnName & ",") 'SEX
                myWriter.Write(myDt.Columns(4).ColumnName & ",") 'DATE_OF_BIRTH
                myWriter.Write(myDt.Columns(18).ColumnName & ",") 'MEMBER_PHONE
                myWriter.Write(myDt.Columns(19).ColumnName & ",") 'MEMBER_EMAIL
                myWriter.Write(myDt.Columns(5).ColumnName & ",") 'PERMANENT_HOME_ADDRESS
                myWriter.Write(myDt.Columns(35).ColumnName & ",") 'DATE_OF_EMPLOYMENT
                myWriter.Write(myDt.Columns(38).ColumnName & ",") 'DATE_OF_REGISTRATION
                myWriter.Write(myDt.Columns(58).ColumnName & ",") 'NameofOrganisation
                myWriter.Write(myDt.Columns(82).ColumnName & ",") 'EmployerCode
                myWriter.Write(myDt.Columns(59).ColumnName & ",") 'OfficeAddress
                myWriter.Write(myDt.Columns(63).ColumnName & ",") 'Designation
                myWriter.Write(myDt.Columns(64).ColumnName & ",") 'StateofPosting
                myWriter.Write(myDt.Columns(65).ColumnName & ",") 'FileNo
                myWriter.Write(myDt.Columns(66).ColumnName & ",") 'DateOfFirstEmployement    
                myWriter.Write(myDt.Columns(86).ColumnName & ",") 'Comment
                myWriter.Write(myDt.Columns(87).ColumnName) 'FormReferenceNo



                'myWriter.Write(myDt.Columns(17).ColumnName)


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < myDt.Rows.Count

                    myWriter.Write(myDt.Rows(i).Item("MEMBER_TITLE").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("MEMBER_OTHER_NAMES").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("MEMBER_FIRSTNAME").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("MEMBER_LAST_NAME").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("SEX").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("DATE_OF_BIRTH").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("MEMBER_PHONE").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("MEMBER_EMAIL").ToString() & ",")

                    myWriter.Write(myDt.Rows(i).Item("PERMANENT_HOME_ADDRESS").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("DATE_OF_EMPLOYMENT").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("DATE_OF_REGISTRATION").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("NameofOrganisation").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("EmployerCode").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("OfficeAddress").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("Designation").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("StateofPosting").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("FileNo").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("DateOfFirstEmployement").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("Comment").ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item("FormReferenceNo").ToString())

                    myWriter.Write(myWriter.NewLine)

                    i = i + 1

                Loop

                myWriter.Close()
                MsgBox("Record Exported Successfully")

            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If



    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

    End Sub

    Private Sub txtOrg_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOrg.TextChanged

    End Sub

    Private Sub txtformRef_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtformRef.TextChanged

    End Sub

    Private Sub cbrelation_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbrelation.SelectedIndexChanged

    End Sub

Private Sub txttow2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txttow2.TextChanged

End Sub


Private Sub btnUpdateSetID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdateSetID.Click

Dim myCon As New SqlClient.SqlConnection
        Dim myComm, command As New SqlClient.SqlCommand
        myCon.ConnectionString = cont_string_v4
        myCon.Open()


          If isSetIDExist(txtNewSetID.Text).Rows.Count > 0 Then
                    MsgBox("Set ID Already Exists, Duplicate Is Not Allowed")
                    Exit Sub
          Else
          End If



          Try

          If MsgBox("Do You Want to Update the SetID of the Selected Enrollment Form for PIN Fetch ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                myComm.CommandText = "update pencom_standalone.dbo.employee SET Set_ID = '" & LTrim(RTrim(txtNewSetID.Text)) & "', comment = NULL where FormReferenceNo = '" & Me.txtformRef.Text & "'"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()
                newentry()
                newentry1()
                MsgBox("Record's Set ID is Successfully Updated", MsgBoxStyle.Information)
                Me.Close()

            Else
            End If

                    Catch ex As Exception

                    End Try


End Sub

Private Sub btnNINUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNINUpdate.Click


Dim myCon As New SqlClient.SqlConnection
        Dim myComm, command As New SqlClient.SqlCommand
        myCon.ConnectionString = cont_string_v4
        myCon.Open()


          If isNINExist(Me.txtNIN.Text, Me.txtformRef.Text).Rows.Count > 0 Then
                    MsgBox("NIN Already Exists For Another Customer, Duplicate Is Not Allowed")
                    Exit Sub
          Else
          End If


          Try

          If MsgBox("Do You Want to Update the NIN of the Selected Enrollment Form for PIN Fetch ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then


                myComm.CommandText = "update pencom_standalone.dbo.employee SET NATIONAL_I_D_CARD_NUM = '" & LTrim(RTrim(txtNIN.Text)) & "' where FormReferenceNo = '" & Me.txtformRef.Text & "'"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                'myCon.Close()

                myComm = New SqlClient.SqlCommand
                myComm.CommandText = "insert into AuditEmployee  ([EmployeeID],[EmployerID],[FormReferenceNumber],[MeansOfIdentificationID],[FileNumber],[RSAPIN],[FirstName],[LastName],[MiddleName],[Sex],[DateOfBirth],[PlaceOfBirth],[MaidenName],[MaritalStatus],[NSITFMemberNo],[InsurerID],[FundID],[ContactAddress1],[ContactAddress2],[ContactCountryID],[ContactStateID],[ContactLGAID],[ResidentialAddress1],[ResidentialAddress2],[ResidentialCountryID],[ResidentialStateID],[ResidentialLGAID],[Phone],[Mobile],[Email],[CountryOfOriginID],[StateOfOriginID],[LGAOfOriginID],[StaffNumber],[DateOfEmployment],[DateOfConfirmation],[PostingAddress1],[PostingAddress2],[PostingCountryID],[PostingStateID],[PostingLGAID],[IsCurrentEmployment],[JobTitle],[Designation],[DateOfResignation],[GradeLevel],[Step],[SalaryStructure],[BasicSalary],[Transport],[Housing],[OtherPensionableSalary],[FirstEmploymentDate],[EmployeeContribution],[EmployerContribution],[IsCurrentCompensation],[RegistrationDate],[RegistrationStatus],[RegistrationErrorCode],[RegistrationAttempts],[RSAPINRegistrationDate],[Comment],[PrimaryPFAAgentCode],[SecondaryPFAAgentCode],[SendEStatement],[IsRetired],[DateRetired],[IsReEngaged],[DateReEngaged],[IsDeactivated],[DeactivationInitiatedBy],[DateDeactivationInitiated],[DeactivationConfirmedBy],[DateDeactivationConfirmed],[DateCreated],[CreatedByID],[DateModified],[ModifiedByID],[IsTransferedTo],[TransferedTo],[DateTransferedTo],[IsTransferedFrom],[TransferedFrom],[DateTransferedFrom],[IsDBAScheme],[TitleID],[LastEmployerID],[RelationshipID],[OfficeStreetAddress1],[OfficeStreetAddress2],[OfficeTown],[OfficeLGAID],[OfficeStateID],[OfficeCountryID],[DateOfDeath],[AccountName],[AccountNumber],[BankID],[BankBranchID],[HomePhoneCode],[HomePhoneNo],[OfficePhoneCode],[OfficePhoneNo],[FaxCode],[FaxNumber],[EmployerTown],[Verified],[GUID],[IsPooled],[RunPencomUpdate],[DatePooled],[EditedByMember],[MemberEditDate],[IsDeceased],[ResidHouseNo],[PostingHouseNo],[intBVN],[NATIONAL_ID],[txtPOBOX],[PostingZIPCODE],[PostingPOBOX],[DateJoinedIPPIS]) select [EmployeeID],[EmployerID],[FormReferenceNumber],[MeansOfIdentificationID],[FileNumber],[RSAPIN] ,[FirstName],[LastName],[MiddleName],[Sex],[DateOfBirth],[PlaceOfBirth],[MaidenName],[MaritalStatus],[NSITFMemberNo],[InsurerID],[FundID],[ContactAddress1],[ContactAddress2],[ContactCountryID],[ContactStateID],[ContactLGAID],[ResidentialAddress1],[ResidentialAddress2],[ResidentialCountryID],[ResidentialStateID],[ResidentialLGAID],[Phone],[Mobile],[Email],[CountryOfOriginID],[StateOfOriginID],[LGAOfOriginID],[StaffNumber],[DateOfEmployment],[DateOfConfirmation],[PostingAddress1],[PostingAddress2],[PostingCountryID],[PostingStateID],[PostingLGAID],[IsCurrentEmployment],[JobTitle],[Designation],[DateOfResignation],[GradeLevel],[Step],[SalaryStructure],[BasicSalary],[Transport],[Housing],[OtherPensionableSalary],[FirstEmploymentDate],[EmployeeContribution],[EmployerContribution],[IsCurrentCompensation],[RegistrationDate],[RegistrationStatus],[RegistrationErrorCode],[RegistrationAttempts],[RSAPINRegistrationDate],[Comment],[PrimaryPFAAgentCode],[SecondaryPFAAgentCode],[SendEStatement],[IsRetired],[DateRetired],[IsReEngaged],[DateReEngaged],[IsDeactivated],[DeactivationInitiatedBy],[DateDeactivationInitiated],[DeactivationConfirmedBy],[DateDeactivationConfirmed],[DateCreated],[CreatedByID],[DateModified],[ModifiedByID],[IsTransferedTo],[TransferedTo],[DateTransferedTo],[IsTransferedFrom],[TransferedFrom],[DateTransferedFrom],[IsDBAScheme],[TitleID],[LastEmployerID],[RelationshipID],[OfficeStreetAddress1],[OfficeStreetAddress2],[OfficeTown],[OfficeLGAID],[OfficeStateID],[OfficeCountryID],[DateOfDeath],[AccountName],[AccountNumber],[BankID],[BankBranchID],[HomePhoneCode],[HomePhoneNo],[OfficePhoneCode],[OfficePhoneNo],[FaxCode],[FaxNumber],[EmployerTown],[Verified],[GUID],[IsPooled],[RunPencomUpdate],[DatePooled],[EditedByMember],[MemberEditDate],[IsDeceased],[ResidHouseNo],[PostingHouseNo],[intBVN],[NATIONAL_ID],[txtPOBOX],[PostingZIPCODE],[PostingPOBOX],[DateJoinedIPPIS] from Employee where FormReferenceNumber = '" & Me.txtformRef.Text & "'"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                'myCon.Close()



                myComm = New SqlClient.SqlCommand
                myComm.CommandText = "update enpowerV4.dbo.employee SET NATIONAL_ID = '" & LTrim(RTrim(txtNIN.Text)) & "' where FormReferenceNumber = '" & Me.txtformRef.Text & "'"
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                'myCon.Close()

                newentry()
                newentry1()
                MsgBox("Record's NIN is Successfully Updated", MsgBoxStyle.Information)
                Me.Close()

            Else
            End If

                    Catch ex As Exception

                    End Try


End Sub



End Class