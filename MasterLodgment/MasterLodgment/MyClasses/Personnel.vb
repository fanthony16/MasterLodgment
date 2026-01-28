Public Class Personnel
    Dim con As New SqlClient.SqlConnection
    Dim myCon As New DbConnection
    Public Sub init()

        myCon.ServerName = "."
        myCon.DatabaseName = "Moneybook_Fund"
        myCon.UserName = "sa"
        myCon.Password = "fanthony16.."
        con = myCon.con
        con.Open()

    End Sub

    Public Sub insertPersonalInfo(ByVal txtStaffno As String, ByVal txtSex As String, ByVal txtSurname As String, ByVal txtfirstname As String, ByVal txtOthernames As String, ByVal txtStateOfOrigin As String, ByVal dteDOB As Date, ByVal txtLGA As String, ByVal txtAddress As String, ByVal txtContactState As String, ByVal txtContactLGA As String, ByVal txtTelephone As String, ByVal txtEmail As String, ByVal dteEmployment As Date, ByVal blnActive As Integer, ByVal dteDisengagement As Date, ByVal txtNOKSurname As String, ByVal txtNOKFirstName As String, ByVal txtNOKOthernames As String, ByVal txtNOKContactAddress As String, ByVal txtNOKState As String, ByVal txtNOKLGA As String, ByVal txtNOKTelephone As String, ByVal txtNOKEmail As String, ByVal txtPassport As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand
        'mconn.Open()
        Try
            myCommand.Connection = con
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblEmployee] ([txtStaffno],[txtSex],[txtSurname],[txtfirstname],[txtOthernames],[txtStateOfOrigin],[dteDOB],[txtLGA],[txtAddress],[txtContactState],[txtContactLGA],[txtTelephone],[txtEmail],[dteEmployment],[blnActive],[dteDisengagement],[txtNOKSurname],[txtNOKFirstName],[txtNOKOthernames],[txtNOKContactAddress],[txtNOKState],[txtNOKLGA],[txtNOKTelephone],[txtNOKEmail],[txtPassport])            VALUES('" & txtStaffno & "','" & txtSex & "','" & txtSurname & "','" & txtfirstname & "','" & txtOthernames & "','" & txtStateOfOrigin & "','" & dteDOB & "','" & txtLGA & "','" & txtAddress & "','" & txtContactState & "','" & txtContactLGA & "','" & txtTelephone & "','" & txtEmail & "','" & dteEmployment & "','" & blnActive & "','" & dteDisengagement & "','" & txtNOKSurname & "','" & txtNOKFirstName & "','" & txtNOKOthernames & "','" & txtNOKContactAddress & "','" & txtNOKState & "','" & txtNOKLGA & "','" & txtNOKTelephone & "','" & txtNOKEmail & "','" & txtPassport & "')"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Public Sub insertAcademicInfo(ByVal txtInstitutionName As String, ByVal txtDegree As String, ByVal numMonth As Integer, ByVal numYear As Integer, ByVal txtStaffno As String)


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand
        'mconn.Open()
        Try
            myCommand.Connection = con
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblInstitution]([txtInstitutionName],[txtDegree],[numMonth],[numYear],[txtStaffno]) VALUES('" & txtInstitutionName & "','" & txtDegree & "','" & numMonth & "','" & numYear & "','" & txtStaffno & "')"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

            ' mconn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Public Sub insertWorkExperienceInfo(ByVal txtEmployer As String, ByVal txtDesignation As String, ByVal dteStartDate As Date, ByVal dteEndDate As Date, ByVal txtStaffno As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = con
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblWorkExperience] ([txtEmployer],[txtDesignation],[dteStartDate],[dteEndDate],[txtStaffno])VALUES('" & txtEmployer & "','" & txtDesignation & "','" & dteStartDate & "','" & dteEndDate & "','" & txtStaffno & "')"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

            ' mconn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Public Sub insertQualificationInfo(ByVal txtProfessionBody As String, ByVal dteDateObtained As String, ByVal txtStaffno As String)


        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = con
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblProfessionalQualification]([txtProfessionBody],[txtQualification],[dteDateObtained],[txtStaffno])VALUES('" & txtProfessionBody & "', '" & dteDateObtained & "', '" & txtStaffno & "')"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

            ' mconn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

End Class
