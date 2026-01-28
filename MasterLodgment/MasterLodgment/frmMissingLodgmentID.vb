Public Class frmMissingLodgmentID
 Protected cont_string As String = "data Source=b-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"

Protected cont_string_prod As String = "data Source=p-enpower;Initial Catalog=Moneybook_fund;User ID=ibs;Pwd=vaug"
Dim lodgmentID As Integer = 0

Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
Dim filterRef As String = ""
Dim emp As String = "%" & RTrim(LTrim(txtProcessRef.Text)) & "%"
loadGrid(populateEmployee(emp))

End Sub

Private Function populateEmployeeLodgments(ByVal vDate As Date) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_prod
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEmployers.Items.Clear()
        Try


            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "with tab as (select (select EmployerName from [ENPOWER40DB].enpowerv4.dbo.employer where employerid = Employer_Code) EmpName,* from Moneybook_Fund..ContributionControl where ValueDate = '" & DateTime.Parse(vDate).ToString("yyyy-MM-dd") & "' ) select * from tab order by EmpName asc"
            cmdUser.CommandTimeout = 5000
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)

        Catch ex As Exception

            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function

Private Function updateEmpower(ByVal contributionID As Integer, ByVal lodgmentID As Integer) As DataTable

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_prod
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "update [ENPOWER40DB].enpowerv4.dbo.contribution set LodgementID = " & lodgmentID & " where contributionID = " & contributionID & ""
            cmdUser.CommandTimeout = 5000
            cmdUser.ExecuteNonQuery()

        Catch ex As Exception

          MsgBox("" & ex.Message)

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function


Private Function populateEmployeeLodgments(ByVal employerName As String, ByVal vDate As Date) As DataTable

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_prod
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEmployers.Items.Clear()
        Try


            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "with tab as (select (select EmployerName from [ENPOWER40DB].enpowerv4.dbo.employer where employerid = Employer_Code) EmpName,* from Moneybook_Fund..ContributionControl where ValueDate = '" & DateTime.Parse(vDate).ToString("yyyy-MM-dd") & "' ) select * from tab where empName = '" & employerName & "'"
            cmdUser.CommandTimeout = 5000
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)

        Catch ex As Exception

            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function

Private Function populateEmployee(ByVal processref As String) As DataTable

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

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from [dbo].[tblscrapbook] where [BATCH REF] like '" & processref & "'"
            cmdUser.CommandTimeout = 5000
            daUser.SelectCommand = cmdUser
            daUser.Fill(dtUser)

        Catch ex As Exception

            ' MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try
        Return dtUser

    End Function

Private Sub loadGridEmployeeLodgment(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
'        GroupBox1.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridEmployeeLodgment.Columns.Clear()
        gridEmployeeLodgment.Rows.Clear()
        gridEmployeeLodgment.ColumnCount = 6
        gridEmployeeLodgment.AllowUserToAddRows = False
        gridEmployeeLodgment.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridEmployeeLodgment.Columns(0).HeaderText = "EmpName"
        gridEmployeeLodgment.Columns(0).Width = 200
        'gridEmployee.Columns(0).ValueType = System.Boolean

        gridEmployeeLodgment.Columns(1).HeaderText = "ID_JournalDetail"
        gridEmployeeLodgment.Columns(1).Width = 100

        gridEmployeeLodgment.Columns(2).HeaderText = "Description"
        gridEmployeeLodgment.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployeeLodgment.Columns(2).Width = 200

        gridEmployeeLodgment.Columns(3).HeaderText = "LocalAmount"
        gridEmployeeLodgment.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployeeLodgment.Columns(3).Width = 100


        gridEmployeeLodgment.Columns(4).HeaderText = "ValueDate"
        gridEmployeeLodgment.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployeeLodgment.Columns(4).Width = 100
        gridEmployeeLodgment.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"


        gridEmployeeLodgment.Columns(5).HeaderText = "Contribution_Month_Year"
        gridEmployeeLodgment.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployeeLodgment.Columns(5).Width = 100


        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("EmpName"), dtuser.Rows(counter).Item("ID_JournalDetail"), dtuser.Rows(counter).Item("Description"), dtuser.Rows(counter).Item("LocalAmount"), dtuser.Rows(counter).Item("ValueDate"), dtuser.Rows(counter).Item("Contribution_Month_Year")}

            gridEmployeeLodgment.Rows.Add(row)
            counter = counter + 1

        Loop

 '       Dim img As New DataGridViewImageColumn()
 ''      Dim inImg As Image = ImgList.Images(0)
 ''       img.Image = inImg

 '       img.HeaderText = "View Record"
 '       img.Name = "img"
 '       img.Width = 50

        'Dim chk As New DataGridViewCheckBoxColumn
        'chk.FalseValue = 0
        'chk.HeaderText = "Select"
        'chk.Selected = False
        'chk.Visible = True
        'chk.Width = 50

        'gridEmployee.Columns.Add(chk)
       ' gridEmployee.Columns.Add(img)


    End Sub

Private Sub loadGrid(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
'        GroupBox1.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridEmployee.Columns.Clear()
        gridEmployee.Rows.Clear()
        gridEmployee.ColumnCount = 6
        gridEmployee.AllowUserToAddRows = False
        gridEmployee.SelectionMode = DataGridViewSelectionMode.FullRowSelect


        gridEmployee.Columns(0).HeaderText = "CSV NAME"
        gridEmployee.Columns(0).Width = 50
        'gridEmployee.Columns(0).ValueType = System.Boolean

        gridEmployee.Columns(1).HeaderText = "VALUE DATE"
        gridEmployee.Columns(1).Width = 100

        gridEmployee.Columns(2).HeaderText = "BATCH REF"
        gridEmployee.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(2).Width = 200

        gridEmployee.Columns(3).HeaderText = "NAME OF ORGANISATION"
        gridEmployee.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(3).Width = 200


        gridEmployee.Columns(4).HeaderText = "CONTRIBUTION MONTH/YEAR"
        gridEmployee.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(4).Width = 100
        gridEmployee.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"


        gridEmployee.Columns(5).HeaderText = ""
        gridEmployee.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridEmployee.Columns(5).Width = 2
        gridEmployee.Columns(5).Visible = False

        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("CSV NAME"), dtuser.Rows(counter).Item("VALUE DATE"), dtuser.Rows(counter).Item("BATCH REF"), dtuser.Rows(counter).Item("NAME OF ORGANISATION"), dtuser.Rows(counter).Item("CONTRIBUTION MONTH/YEAR")}

            gridEmployee.Rows.Add(row)
            counter = counter + 1

        Loop

 '       Dim img As New DataGridViewImageColumn()
 ''      Dim inImg As Image = ImgList.Images(0)
 ''       img.Image = inImg

 '       img.HeaderText = "View Record"
 '       img.Name = "img"
 '       img.Width = 50

        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 50

        gridEmployee.Columns.Add(chk)
       ' gridEmployee.Columns.Add(img)


    End Sub

              Private Sub gridEmployee_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellClick

                        If Me.chkDate.Checked = True Then

Me.loadGridEmployeeLodgment(populateEmployeeLodgments(CDate(Me.gridEmployee.Rows(e.RowIndex).Cells(1).Value.ToString())))

                                  Else

Me.loadGridEmployeeLodgment(populateEmployeeLodgments(Me.gridEmployee.Rows(e.RowIndex).Cells(3).Value.ToString(), CDate(Me.gridEmployee.Rows(e.RowIndex).Cells(1).Value.ToString())))

                        End If


        End Sub

Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
                    Try

                    If txtContributionID.Text = "" Or lodgmentID = 0 Then
                              Exit Sub
                              Else
                    End If

                    If MsgBox("Do You Want Update Contribution ID : " & Me.txtContributionID.Text & " with Lodgment ID : " & lodgmentID, MsgBoxStyle.YesNo) = MsgBoxResult.Yes And txtContributionID.Text <> "" And lodgmentID > 0 Then

                    updateEmpower(txtContributionID.Text, lodgmentID)
                    txtContributionID.Text = ""
                    lodgmentID = 0
                    MsgBox("Update Complete Successfully")


                    Else


                    End If


                    Catch ex As Exception

                    End Try
End Sub

Private Sub gridEmployee_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployee.CellContentClick

End Sub

          Private Sub gridEmployeeLodgment_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployeeLodgment.CellClick

                    lodgmentID = Me.gridEmployeeLodgment.Rows(e.RowIndex).Cells(1).Value.ToString()


          End Sub


Private Sub gridEmployeeLodgment_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridEmployeeLodgment.CellContentClick

End Sub
End Class