Public Class frmDisengagement
    Dim eyr As New Employee, chk As Integer, dtUser As DataTable

    Private Sub frmDisengagement_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        eyr.closeConnection()
    End Sub
    Private Sub frmDisengagement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        eyr.getConnection()
        populateEmployer(eyr.getEmployee(1))
        populateDisengagement(eyr.getDisengagements())
    End Sub
    Private Sub populateDisengagement(ByVal dt As DataTable)
        Dim counter As Integer = 0



        gridTerminated.Columns.Clear()
        gridTerminated.Rows.Clear()
        gridTerminated.ColumnCount = 5
        gridTerminated.AllowUserToAddRows = False
        gridTerminated.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridTerminated.Columns(0).HeaderText = "Staff No"
        gridTerminated.Columns(0).Width = 50

        gridTerminated.Columns(1).HeaderText = "Surname"
        gridTerminated.Columns(1).Width = 100

        gridTerminated.Columns(2).HeaderText = "First Name"
        gridTerminated.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridTerminated.Columns(2).Width = 200

        gridTerminated.Columns(3).HeaderText = "Other Name"
        gridTerminated.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridTerminated.Columns(3).Width = 200

        gridTerminated.Columns(4).HeaderText = "Disengagament Date"
        gridTerminated.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridTerminated.Columns(4).Width = 200


        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtStaffno"), dt.Rows(counter).Item("txtSurname"), dt.Rows(counter).Item("txtfirstname"), dt.Rows(counter).Item("txtOthernames"), dt.Rows(counter).Item("dteTerminated")}

            gridTerminated.Rows.Add(row)
            counter = counter + 1

        Loop
        gridTerminated.AlternatingRowsDefaultCellStyle.BackColor = Color.Gray

    End Sub
    Private Sub populateEmployer(ByVal dt As DataTable)

        Dim counter As Integer = 0

        gridStaff.Columns.Clear()
        gridStaff.Rows.Clear()
        gridStaff.ColumnCount = 4
        gridStaff.AllowUserToAddRows = False
        gridStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridStaff.Columns(0).HeaderText = "Staff No"
        gridStaff.Columns(0).Width = 50

        gridStaff.Columns(1).HeaderText = "Surname"
        gridStaff.Columns(1).Width = 100

        gridStaff.Columns(2).HeaderText = "First Name"
        gridStaff.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridStaff.Columns(2).Width = 200

        gridStaff.Columns(3).HeaderText = "Other Name"
        gridStaff.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridStaff.Columns(3).Width = 200


        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtStaffno"), dt.Rows(counter).Item("txtSurname"), dt.Rows(counter).Item("txtfirstname"), dt.Rows(counter).Item("txtOthernames"), dt.Rows(counter).Item("dteDOB")}


            gridStaff.Rows.Add(row)

            counter = counter + 1

        Loop
        gridStaff.AlternatingRowsDefaultCellStyle.BackColor = Color.Gray

    End Sub


    Private Sub populateTerminated(ByVal dt As DataTable)

        Dim counter As Integer = 0

        gridTerminated.Columns.Clear()
        gridTerminated.Rows.Clear()
        gridTerminated.ColumnCount = 5
        gridTerminated.AllowUserToAddRows = False
        gridTerminated.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridTerminated.Columns(0).HeaderText = "Staff No"
        gridTerminated.Columns(0).Width = 50

        gridTerminated.Columns(1).HeaderText = "Surname"
        gridTerminated.Columns(1).Width = 100

        gridTerminated.Columns(2).HeaderText = "First Name"
        gridTerminated.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridTerminated.Columns(2).Width = 200

        gridTerminated.Columns(3).HeaderText = "Other Name"
        gridTerminated.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridTerminated.Columns(3).Width = 200

        gridTerminated.Columns(4).HeaderText = "Disengagement Date"
        gridTerminated.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridTerminated.Columns(4).Width = 200

        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtStaffno"), dt.Rows(counter).Item("txtSurname"), dt.Rows(counter).Item("txtfirstname"), dt.Rows(counter).Item("txtOthernames"), dt.Rows(counter).Item("dteDOB")}


            gridTerminated.Rows.Add(row)

            counter = counter + 1

        Loop
        gridTerminated.AlternatingRowsDefaultCellStyle.BackColor = Color.Gray

    End Sub



    Private Sub gridStaff_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridStaff.CellClick
        Try
            Me.txtStaffNo.Text = eyr.getEmployee(gridStaff.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtStaffNo").ToString

            Me.txtSurname.Text = eyr.getEmployee(gridStaff.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtSurname").ToString
            Me.txtFirstName.Text = eyr.getEmployee(gridStaff.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtfirstname").ToString
            Me.txtOtherNames.Text = eyr.getEmployee(gridStaff.Rows(e.RowIndex).Cells(0).Value.ToString).Rows(0).Item("txtOthernames").ToString


        Catch ex As Exception

        End Try
        


    End Sub

    Private Sub gridStaff_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridStaff.CellContentClick

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try

            eyr.insertDisengagemenrRecords(Me.txtStaffNo.Text, CDate(Me.dteDisengagement.Text), Me.cbReason.Text, Me.cbDismissed.Text, Me.txtComments.Text)
            newentry()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub newentry()

        Me.txtStaffNo.Text = ""
        Me.txtSurname.Text = ""
        Me.txtOtherNames.Text = ""
        Me.txtFirstName.Text = ""
        Me.txtComments.Text = ""
        Me.dteDisengagement.Text = Now.Date

    End Sub

   
End Class