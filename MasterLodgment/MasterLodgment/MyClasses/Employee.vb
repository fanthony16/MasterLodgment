Public Class Employee
    Dim myCon As New DbConnection
    Dim mconn As New SqlClient.SqlConnection
    Public Function getConnection() As SqlClient.SqlConnection

        myCon.ServerName = "."
        myCon.DatabaseName = "Moneybook_Fund"
        myCon.UserName = "sa"
        myCon.Password = "fanthony16.."
        mconn = myCon.con
        mconn.Open()
        Return mconn

    End Function


    Public Function closeConnection() As SqlClient.SqlConnection
        Try

        Catch ex As Exception

        Finally

            mconn.Close()

        End Try

    End Function
    Public Sub resetWorkExperienceRecord(ByVal staffNo As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "delete from moneybook_fund..tblWorkExperience where txtStaffno = '" & staffNo & "'"
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()


        Catch ex As Exception

        End Try

    End Sub
    Public Sub ResetProfessionalRecord(ByVal staffNo As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "delete from moneybook_fund..tblProfessionalQualification where txtStaffno = '" & staffNo & "'"
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

        Catch ex As Exception

        End Try

    End Sub
    Public Sub ResetAcademicRecord(ByVal staffNo As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "delete moneybook_fund..tblInstitution where txtStaffno = '" & staffNo & "'"
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()
            'daUser.SelectCommand = myCommand
            'daUser.Fill(dsUser, "tblInstitution")
            'If dsUser.Tables("tblInstitution").Rows.Count > 0 Then
            '    Return True
            'ElseIf dsUser.Tables("tblInstitution").Rows.Count = 0 Then
            '    Return False
            'End If
        Catch ex As Exception

        End Try

    End Sub
    Private Function checkRecord(ByVal staffNo As String) As Boolean

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "Select * from moneybook_fund..tblEmployee where txtStaffno = '" & staffNo & "'"
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Employee")
            If dsUser.Tables("Employee").Rows.Count > 0 Then
                Return True
            ElseIf dsUser.Tables("Employee").Rows.Count = 0 Then
                Return False
            End If
        Catch ex As Exception

        End Try

    End Function
    Public Sub insertEmployeeRecords(ByVal txtStaffno As String, ByVal txtSex As String, ByVal txtSurname As String, ByVal txtfirstname As String, ByVal txtOthernames As String, ByVal txtStateOfOrigin As String, ByVal dteDOB As Date, ByVal txtLGA As String, ByVal txtAddress As String, ByVal txtContactState As String, ByVal txtContactLGA As String, ByVal txtTelephone As String, ByVal txtEmail As String, ByVal dteEmployment As Date, ByVal blnActive As Integer, ByVal txtNOKSurname As String, ByVal txtNOKFirstName As String, ByVal txtNOKOthernames As String, ByVal txtNOKContactAddress As String, ByVal txtNOKState As String, ByVal txtNOKLGA As String, ByVal txtNOKTelephone As String, ByVal txtNOKEmail As String, ByVal txtPassport As Object, ByVal txtRelationship As String, ByVal txtNOKSex As String, ByVal txtNOKTitle As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand
        Dim sql As String = ""
        Try
            myCommand.Connection = mconn

            If checkRecord(txtStaffno) = True Then

                sql = "update tblEmployee set[txtSex]=@txtSex,[txtSurname]=@txtSurname,[txtfirstname]=@txtfirstname,[txtOthernames]=@txtOthernames,[dteDOB]=@dteDOB,[txtStateOfOrigin]=@txtStateOfOrigin,[txtLGA]=@txtLGA,[txtAddress]=@txtAddress,[txtContactState]=@txtContactState,[txtContactLGA]=@txtContactLGA,[txtTelephone]=@txtTelephone,[txtEmail]=@txtEmail,[txtNOKSurname]=@txtNOKSurname,[txtNOKFirstName]=@txtNOKFirstName,[txtNOKOthernames]=@txtNOKOthernames,[txtNOKContactAddress]=@txtNOKContactAddress,[txtNOKState]=@txtNOKState,[txtNOKLGA]=@txtNOKLGA,[txtNOKTelephone]=@txtNOKTelephone,[txtNOKEmail]=@txtNOKEmail,[dteEmployment]=@dteEmployment,[txtPassport]=@txtPassport,[blnActive]=@blnActive,[txtRelationship]=@txtRelationship,[txtNOKSex]=@txtNOKSex,[txtNOKTitle]=@txtNOKTitle"

            ElseIf checkRecord(txtStaffno) = False Then

                sql = "INSERT INTO tblEmployee ([txtStaffno],[txtSex],[txtSurname],[txtfirstname],[txtOthernames],[dteDOB],[txtStateOfOrigin],[txtLGA],[txtAddress],[txtContactState],[txtContactLGA],[txtTelephone],[txtEmail],[txtNOKSurname],[txtNOKFirstName],[txtNOKOthernames],[txtNOKContactAddress],[txtNOKState],[txtNOKLGA],[txtNOKTelephone],[txtNOKEmail],[dteEmployment],[txtPassport],[blnActive],[txtRelationship],[txtNOKSex],[txtNOKTitle]) VALUES(@txtStaffno,@txtSex,@txtSurname,@txtfirstname,@txtOthernames,@dteDOB,@txtStateOfOrigin,@txtLGA,@txtAddress,@txtContactState,@txtContactLGA,@txtTelephone,@txtEmail,@txtNOKSurname,@txtNOKFirstName,@txtNOKOthernames,@txtNOKContactAddress,@txtNOKState,@txtNOKLGA,@txtNOKTelephone,@txtNOKEmail,@dteEmployment,@txtPassport,@blnActive,@txtRelationship,@txtNOKSex,@txtNOKTitle)"

            End If


            myCommand.Parameters.AddWithValue("@txtStaffno", txtStaffno)
            myCommand.Parameters.AddWithValue("@txtSex", txtSex)
            myCommand.Parameters.AddWithValue("@txtSurname", txtSurname)
            myCommand.Parameters.AddWithValue("@txtfirstname", txtfirstname)
            myCommand.Parameters.AddWithValue("@txtOthernames", txtOthernames)
            myCommand.Parameters.AddWithValue("@dteDOB", CDate(dteDOB))
            myCommand.Parameters.AddWithValue("@txtStateOfOrigin", txtStateOfOrigin)
            myCommand.Parameters.AddWithValue("@txtLGA", txtLGA)
            myCommand.Parameters.AddWithValue("@txtAddress", txtAddress)
            myCommand.Parameters.AddWithValue("@txtContactState", txtContactState)
            myCommand.Parameters.AddWithValue("@txtContactLGA", txtContactLGA)
            myCommand.Parameters.AddWithValue("@txtTelephone", txtTelephone)
            myCommand.Parameters.AddWithValue("@txtEmail", txtEmail)
            myCommand.Parameters.AddWithValue("@txtNOKSurname", txtNOKSurname)
            myCommand.Parameters.AddWithValue("@txtNOKFirstName", txtNOKFirstName)
            myCommand.Parameters.AddWithValue("@txtNOKOthernames", txtNOKOthernames)
            myCommand.Parameters.AddWithValue("@txtNOKContactAddress", txtNOKContactAddress)
            myCommand.Parameters.AddWithValue("@txtNOKState", txtNOKState)
            myCommand.Parameters.AddWithValue("@txtNOKLGA", txtNOKLGA)
            myCommand.Parameters.AddWithValue("@txtNOKTelephone", txtNOKTelephone)
            myCommand.Parameters.AddWithValue("@txtNOKEmail", txtNOKEmail)
            myCommand.Parameters.AddWithValue("@dteEmployment", dteEmployment)
            myCommand.Parameters.AddWithValue("@blnActive", blnActive)
            myCommand.Parameters.AddWithValue("@txtRelationship", txtRelationship)
            myCommand.Parameters.AddWithValue("@txtNOKSex", txtNOKSex)
            myCommand.Parameters.AddWithValue("@txtNOKTitle", txtNOKTitle)

            Dim p As New SqlClient.SqlParameter("@txtPassport", SqlDbType.Image)
            p.Value = txtPassport
            myCommand.Parameters.Add(p)
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()



        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Public Sub insertAcademiRecords(ByVal txtInstitutionName As String, ByVal txtDegree As String, ByVal dteDate As Date, ByVal numYear As Integer, ByVal txtStaffno As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn

            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblInstitution]([txtInstitutionName],[txtDegree], [dteDate],[txtStaffno]) VALUES('" & txtInstitutionName & "','" & txtDegree & "','" & dteDate & "','" & txtStaffno & "')"
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub


    Public Sub insertDisengagemenrRecords(ByVal txtStaffno As String, ByVal dteTerminated As Date, ByVal txtReason As String, ByVal txtDisengagementype As String, ByVal txtComments As String)

        Dim sqlTran As SqlClient.SqlTransaction = mconn.BeginTransaction()
        Dim command As SqlClient.SqlCommand = mconn.CreateCommand()
        command.Transaction = sqlTran

        Try

            command.CommandText = "INSERT INTO [Moneybook_Fund].[dbo].[tblDisengagement] ([txtStaffno],[dteTerminated],[txtReason],[txtDisengagementype],[txtComments]) VALUES('" & txtStaffno & "','" & dteTerminated & "','" & txtReason & "','" & txtDisengagementype & "','" & txtComments & "')"
            command.ExecuteNonQuery()

            command.CommandText = "update [Moneybook_Fund].[dbo].[tblEmployee] set blnActive ='0' where txtStaffno = '" & txtStaffno & "'"

            command.ExecuteNonQuery()

            sqlTran.Commit()


        Catch ex As Exception
            
            Try

                sqlTran.Rollback()

            Catch exRollback As Exception

            End Try
        End Try

    End Sub


    Public Sub insertExperienceRecords(ByVal txtEmployer As String, ByVal txtDesignation As String, ByVal dteStartDate As Date, ByVal dteEndDate As Date, ByVal txtStaffno As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblWorkExperience] ([txtEmployer],[txtDesignation],[dteStartDate],[dteEndDate],[txtStaffno]) VALUES('" & txtEmployer & "','" & txtDesignation & "','" & dteStartDate & "','" & dteEndDate & "','" & txtStaffno & "')"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Public Sub insertQualificationRecords(ByVal txtProfessionBody As String, ByVal txtQualification As String, ByVal dteDateObtained As String, ByVal txtStaffno As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "INSERT INTO [Moneybook_Fund].[dbo].[tblProfessionalQualification]([txtProfessionBody],[txtQualification],[dteDateObtained],[txtStaffno]) VALUES('" & txtProfessionBody & "','" & txtQualification & "','" & dteDateObtained & "','" & txtStaffno & "')"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            myCommand.ExecuteNonQuery()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub
    Public Function getEmployee(ByVal txtStaffno As String) As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "select * from [Moneybook_Fund].[dbo].tblEmployee where txtStaffno = '" & txtStaffno & "'"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Employer")
            dtUser = dsUser.Tables("Employer")

            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function
    Public Function getEmployee(ByVal active As Integer) As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand
        Dim sql As String = ""
        Try

            myCommand.Connection = mconn

            If active = 1 Then

                sql = "select * from [Moneybook_Fund].[dbo].tblEmployee where blnActive = 1"

            ElseIf active = 0 Then

                sql = "select * from [Moneybook_Fund].[dbo].tblEmployee where blnActive = 0"

            ElseIf active = 2 Then

                sql = "select * from [Moneybook_Fund].[dbo].tblEmployee"

            End If

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Employer")
            dtUser = dsUser.Tables("Employer")

            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function

    Public Function getDisengagements() As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "select a.txtStaffno,a.txtSurname,a.txtfirstname,a.txtOthernames,dteTerminated 	from tblemployee a,tbldisengagement b where(a.txtstaffno = b.txtstaffno)"


            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tbldisengagement")
            dtUser = dsUser.Tables("tbldisengagement")

            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function


    Public Function getEmployee() As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "select * from [Moneybook_Fund].[dbo].tblEmployee"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Employer")
            dtUser = dsUser.Tables("Employer")

            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function

    Public Function getAcedemicRecords(ByVal txtStaffno As String) As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "select * from [Moneybook_Fund].[dbo].tblInstitution where txtStaffno = '" & txtStaffno & "'"

            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblInstitution")
            dtUser = dsUser.Tables("tblInstitution")
            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function

    Public Function getWorkExperience(ByVal txtStaffno As String) As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try

            myCommand.Connection = mconn
            Dim sql As String = "select * from [Moneybook_Fund].[dbo].tblWorkExperience where txtStaffno = '" & txtStaffno & "'"
            myCommand.CommandText = sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Employer")
            dtUser = dsUser.Tables("Employer")

            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function
    Public Function getProfessionalRecord(ByVal txtStaffno As String) As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        Try
            myCommand.Connection = mconn
            Dim sql As String = "select * from [Moneybook_Fund].[dbo].tblProfessionalQualification where txtStaffno ='" & txtStaffno & "'"

            myCommand.CommandText = Sql
            myCommand.CommandType = CommandType.Text
            myCommand.CommandTimeout = "2000"
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "Employer")
            dtUser = dsUser.Tables("Employer")
            ' MsgBox("" & dtUser.Rows.Count)
            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function
    
End Class
