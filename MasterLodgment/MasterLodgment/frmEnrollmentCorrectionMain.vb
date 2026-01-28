Imports System.Text
Public Class frmEnrollmentCorrectionMain

    Dim myDt As DataTable
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
    Protected cont_string_v4 As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug"
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"

    Private Sub frmEnrollmentCorrectionMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'populateErrorCodes()
        loadGrid(populateEmployee(0))

    End Sub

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
              '  cmdUser.CommandText = "select top 300 * from pencom_standalone.dbo.employee where UploadStatus not in (1,0) and member_reg_num = 'PEN_ERROR' order by id desc"

                 cmdUser.CommandText = "select top 200 * from pencom_standalone.dbo.employee where set_id is not null and len(set_id)>1 and isnull(comment,'') <>'' order by id desc"

            ElseIf rows = 1 Then
                'cmdUser.CommandText = "select  * from pencom_standalone.dbo.employee where UploadStatus not in (1,0)"
                cmdUser.CommandText = "select * from pencom_standalone.dbo.employee where set_id is not null and len(set_id)>1 and isnull(comment,'') <>'' order by id desc"

            End If


            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)
            myDt = dtUser
            Return dtUser

        Catch ex As Exception

            '  MsgBox("Error: populateEmployee" & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally

            conn.Close()

        End Try


    End Function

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

        'gridEmployee.Columns(12).HeaderText = ""
        'gridEmployee.Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        'gridEmployee.Columns(12).Width = 2
        'gridEmployee.Columns(12).Visible = False


        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("MEMBER_TITLE"), dtuser.Rows(counter).Item("MEMBER_LAST_NAME"), dtuser.Rows(counter).Item("MEMBER_FIRSTNAME"), dtuser.Rows(counter).Item("MEMBER_OTHER_NAMES"), dtuser.Rows(counter).Item("DATE_OF_BIRTH"), dtuser.Rows(counter).Item("SEX"), dtuser.Rows(counter).Item("MEMBER_EMAIL"), dtuser.Rows(counter).Item("MEMBER_PHONE"), dtuser.Rows(counter).Item("NameofOrganisation"), dtuser.Rows(counter).Item("EmployerCode"), dtuser.Rows(counter).Item("FormReferenceNo"), dtuser.Rows(counter).Item("comment")}


            gridEmployee.Rows.Add(row)

            'If CInt(dtuser.Rows(counter).Item("UploadStatus")) = 8 Then
            '    gridEmployee.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            'End If


            ' If (CDbl(dtUser.Rows(counter).Item("Processed_Fund")) - CDbl(dtUser.Rows(counter).Item("Reversal_Amount"))) < -100 Then
            ' gridEmployee.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            'End If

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
        '  gridEmployee.Rows.Add(img)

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

            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try

        Return dtUser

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

'cmdUser.CommandText = "with tab as (select b.* from pencom_standalone.dbo.everification_audit a,pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0) union all  select b.* from pencom_standalone.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus = 0 and member_reg_num = 'PEN_ERROR' union all  select b.* from pencom_standalone.dbo.everification_audit a,pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0) union all select b.* from pencom_standalone.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and comment like '%WARNING%' union all select b.* from pencom_standalone.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and UploadStatus not in (1,0) and Len(member_reg_num) < 12) select distinct MEMBER_TITLE,MEMBER_LAST_NAME,MEMBER_FIRSTNAME,MEMBER_OTHER_NAMES,DATE_OF_BIRTH,SEX,MEMBER_EMAIL,MEMBER_PHONE,NameofOrganisation,EmployerCode,FormReferenceNo,comment,UploadStatus from tab"



cmdUser.CommandText = "with tab as (select b.* from pencom_standalone.dbo.everification_audit a, pencom_standalone.dbo.employee b where a.formRef = b.FormReferenceNo and cast(convert(char(11), DateVerified, 113) as datetime) between @date1 and @date2 and isnull(comment,'') <>'') select distinct MEMBER_TITLE,MEMBER_LAST_NAME,MEMBER_FIRSTNAME,MEMBER_OTHER_NAMES,DATE_OF_BIRTH,SEX,MEMBER_EMAIL,mobileNo [MEMBER_PHONE],NameofOrganisation,EmployerCode,FormReferenceNo,comment,Set_ID  from tab"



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


    Private Sub btnSaved_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaved.Click


        Try

            Me.loadGrid(populateEmployee(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text)))

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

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
           ' cmdUser.CommandText = "select * from pencom_standalone.dbo.employee where set_id is not null and isnull(comment,'') <>'' and FormReferenceNo= '" & txtbatchRef & "'"


cmdUser.CommandText = "select * from pencom_standalone.dbo.employee where FormReferenceNo= '" & txtbatchRef & "'"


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


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        Try

            Me.loadGrid(populateEmployee(RTrim(LTrim(txtformRef.Text))))

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click

        Try

            Me.loadGrid(Me.populateEmployee(0))

        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try

    End Sub
    Private Sub newentry()

        Me.txtformRef.Text = ""
        Me.populateEmployee(0)

    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click

        Dim i As Integer = 0, j = 0
        Do While i < gridEmployee.Rows.Count

            If gridEmployee.Rows(i).Cells(13).Value = True Then
                j = j + 1
            Else
            End If
            i = i + 1
        Loop



        If j = 0 Then
            MsgBox("Please Select Record(s) to Reset ", MsgBoxStyle.Information)

            Exit Sub
        Else
        End If



        i = 0
        If MsgBox("Do You Want to ReSet the Selected Enrollment Form for PIN Fetch ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Do While i < myDt.Rows.Count
                If gridEmployee.Rows(i).Cells(13).Value = True Then
                    reset(gridEmployee.Rows(i).Cells(10).Value.ToString)
                End If
                i = i + 1
            Loop
            MsgBox(j & " Record(s) Reset Successfully", MsgBoxStyle.Information)
            newentry()
        Else
            Exit Sub
        End If


    End Sub

    Private Sub delay(ByVal formref As String)

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, command As New SqlClient.SqlCommand
        myCon.ConnectionString = cont_string_v4
        myCon.Open()
        Try


            myComm.CommandText = "update pencom_standalone.dbo.employee SET  UPLOADSTATUS=0, UPLOADCOUNT= 8 where FormReferenceNo = '" & formref & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub


    Private Sub reset(ByVal formref As String)
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, command As New SqlClient.SqlCommand
        myCon.ConnectionString = cont_string_v4
        myCon.Open()
        Try

            'If formno = "" Then
            '    MsgBox("Please Select the Record to Reset", MsgBoxStyle.Information)
            '    newentry()
            '    newentry1()
            '    Exit Sub
            'Else
            'End If


            ' If MsgBox("Do You Want to ReSet the Selected Enrollment Form for PIN Fetch ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            myComm.CommandText = "update pencom_standalone.dbo.employee SET   comment = NULL,Set_ID = null where FormReferenceNo = '" & formref & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            ' newentry()
            'newentry1()
            ' MsgBox("Record Reset Successfully", MsgBoxStyle.Information)
            ' Else
            ' End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Private Sub cbErrors_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbErrors.SelectedIndexChanged

        Try
            ' Me.newentry()
            'Me.newentry1()
            Me.loadGrid(populateEmployee(Me.cbErrors.SelectedValue.ToString, ""))
        Catch ex As Exception

        End Try



    End Sub

    Private Sub btnUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAll.Click

        Dim i As Integer = 0
        Do While i < myDt.Rows.Count
            ' gridPending.Item(i, 0) = True
            gridEmployee.Rows(i).Cells(13).Value = False
            i = i + 1
        Loop

    End Sub

    Private Sub btnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAll.Click

        Dim i As Integer = 0
        Do While i < myDt.Rows.Count
            ' gridPending.Item(i, 0) = True
            gridEmployee.Rows(i).Cells(13).Value = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click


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

    Private Sub gridEmployee_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellClick

        If e.ColumnIndex = 14 Then
            '   Me.gridEmployee.Rows(e.RowIndex).Cells(13).Value.ToString = ""
            Dim v As New frmEnrollmentCorrection
            v.ini()
            v.showRecord(gridEmployee.Rows(e.RowIndex).Cells(10).Value.ToString, CInt(gridEmployee.Rows(e.RowIndex).Cells(12).Value), gridEmployee.Rows(e.RowIndex).Cells(11).Value.ToString)
            v.ShowDialog()

        End If

    End Sub

    Private Sub gridEmployee_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellContentClick

    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click

        Try

            Me.loadGrid(Me.populateEmployee(1))

        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try


    End Sub

    Private Sub btnView_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.MouseHover

        Me.ToolTip1.SetToolTip(btnView, "View All Records")

    End Sub

    Private Sub btnRefresh_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRefresh.MouseHover

        Me.ToolTip1.SetToolTip(btnRefresh, "Refresh Records")

    End Sub

    Private Sub btnReset_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.MouseHover
        Me.ToolTip1.SetToolTip(btnReset, "Reset For PIN Upload")
    End Sub

    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(btnSave, "Save Record(s) to File")
    End Sub

    Private Sub btnTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnTagAll.MouseHover

        Me.ToolTip1.SetToolTip(btnTagAll, "Tag All Record(s)")

    End Sub

    Private Sub btnUnTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUnTagAll.MouseHover

        Me.ToolTip1.SetToolTip(btnUnTagAll, "Un-Tag All Record(s)")

    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Dim i As Integer = 0, j = 0
        Do While i < gridEmployee.Rows.Count

            If gridEmployee.Rows(i).Cells(13).Value = True Then
                j = j + 1
            Else
            End If
            i = i + 1
        Loop

        If j = 0 Then
            MsgBox("Please Select Record(s) to Suspend ", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        i = 0
        If MsgBox("Do You Want to Suspend the Selected Enrollment Form for PIN Fetch ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Do While i < myDt.Rows.Count
                If gridEmployee.Rows(i).Cells(13).Value = True Then
                    reset(gridEmployee.Rows(i).Cells(10).Value.ToString)
                End If
                i = i + 1
            Loop
            MsgBox(j & " Record(s) Suspended Successfully", MsgBoxStyle.Information)
            newentry()
        Else
            Exit Sub
        End If


    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover

        Me.ToolTip1.SetToolTip(btnUpdate, "Suspend Record(s)")

    End Sub
End Class