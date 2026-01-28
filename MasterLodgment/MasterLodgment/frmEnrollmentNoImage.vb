Public Class frmEnrollmentNoImage

Private Sub btnSaved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaved.Click

Try

            Me.loadGrid(populateEmployee(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text)))

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

End Sub

    Private Sub loadGrid(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
        GroupBox1.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridEmployee.Columns.Clear()
        gridEmployee.Rows.Clear()
        gridEmployee.ColumnCount = 13
        gridEmployee.AllowUserToAddRows = False
        gridEmployee.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridEmployee.Columns(0).HeaderText = "Title"
        gridEmployee.Columns(0).Width = 50
        'gridEmployee.Columns(0).ValueType = System.Boolean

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
        gridEmployee.Columns(12).Visible = False


        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("MEMBER_TITLE"), dtuser.Rows(counter).Item("MEMBER_LAST_NAME"), dtuser.Rows(counter).Item("MEMBER_FIRSTNAME"), dtuser.Rows(counter).Item("MEMBER_OTHER_NAMES"), dtuser.Rows(counter).Item("DATE_OF_BIRTH"), dtuser.Rows(counter).Item("SEX"), dtuser.Rows(counter).Item("MEMBER_EMAIL"), dtuser.Rows(counter).Item("MEMBER_PHONE"), dtuser.Rows(counter).Item("NameofOrganisation"), dtuser.Rows(counter).Item("EmployerCode"), dtuser.Rows(counter).Item("FormReferenceNo"), dtuser.Rows(counter).Item("comment"), dtuser.Rows(counter).Item("UploadStatus")}


            gridEmployee.Rows.Add(row)

            If CInt(dtuser.Rows(counter).Item("UploadStatus")) = 8 Then
                gridEmployee.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            End If


           
            counter = counter + 1

        Loop

        Dim img As New DataGridViewImageColumn()
        Dim inImg As Image = ImgList.Images(0)
        img.Image = inImg

        img.HeaderText = "View Record"
        img.Name = "img"
        img.Width = 50

        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 50

        gridEmployee.Columns.Add(chk)
        gridEmployee.Columns.Add(img)


    End Sub

  Private Function populateEmployee(ByVal date1 As Date, ByVal date2 As Date) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEmployers.Items.Clear()
        Try

            'cmdUser.CommandText = "select b.* from [enpower40db].enpowerv4.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0)"


            cmdUser = conn.CreateCommand

'''''as at 2015-01-21''''''''

cmdUser.CommandText = "with tab as (select b.* from pencom_standalone.dbo.everification_audit a,pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0) union all select b.* from pencom_standalone.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus = 0 and member_reg_num = 'PEN_ERROR' union all select b.* from pencom_standalone.dbo.everification_audit a,pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0) union all select b.* from pencom_standalone.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and comment like '%WARNING%') select distinct MEMBER_TITLE,MEMBER_LAST_NAME,MEMBER_FIRSTNAME,MEMBER_OTHER_NAMES,DATE_OF_BIRTH,SEX,MEMBER_EMAIL,MEMBER_PHONE,NameofOrganisation,EmployerCode,FormReferenceNo,comment,UploadStatus from tab"


            cmdUser.CommandTimeout = 5000
            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@date1", SqlDbType.DateTime))
            cmdUser.Parameters("@date1").Value = date1


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@date2", SqlDbType.DateTime))
            cmdUser.Parameters("@date2").Value = date2

            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser

        Catch ex As Exception

            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function

End Class