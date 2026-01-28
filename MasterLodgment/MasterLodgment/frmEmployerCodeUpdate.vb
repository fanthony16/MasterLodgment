Public Class frmEmployerCodeUpdate
    Dim gn As New General
    Dim dtCode, dtClients, dtEnrollments As DataTable
    Dim startDate As Date
   
    Private Sub frmEmployerCodeUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'gn.initialPSAConnection()
        gn.initialDBConnection()
    End Sub

    Private Sub loadAwaitingPinGrid(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
        gridEnrollments.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridEnrollments.Columns.Clear()
        gridEnrollments.Rows.Clear()
        gridEnrollments.ColumnCount = 10
        gridEnrollments.AllowUserToAddRows = False
        gridEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridEnrollments.Columns(0).HeaderText = "Title"
        gridEnrollments.Columns(0).Width = 100

        gridEnrollments.Columns(1).HeaderText = "Surname"
        gridEnrollments.Columns(1).Width = 250

        gridEnrollments.Columns(2).HeaderText = "First Names"
        gridEnrollments.Columns(2).Width = 250

        gridEnrollments.Columns(3).HeaderText = "Other Names"
        gridEnrollments.Columns(3).Width = 250

        gridEnrollments.Columns(4).HeaderText = "Sex"
        gridEnrollments.Columns(4).Width = 250

        gridEnrollments.Columns(5).HeaderText = "Employer Name"
        gridEnrollments.Columns(5).Width = 250

        gridEnrollments.Columns(6).HeaderText = "Designation"
        gridEnrollments.Columns(6).Width = 250

        gridEnrollments.Columns(7).HeaderText = "PIN"
        gridEnrollments.Columns(7).Width = 250

        gridEnrollments.Columns(8).HeaderText = "Phone"
        gridEnrollments.Columns(8).Width = 250

        gridEnrollments.Columns(9).HeaderText = "E-mail"
        gridEnrollments.Columns(9).Width = 250


        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("MEMBER_TITLE"), dtuser.Rows(counter).Item("MEMBER_LAST_NAME"), dtuser.Rows(counter).Item("MEMBER_FIRSTNAME"), dtuser.Rows(counter).Item("MEMBER_OTHER_NAMES"), dtuser.Rows(counter).Item("SEX"), dtuser.Rows(counter).Item("NameofOrganisation"), dtuser.Rows(counter).Item("Designation"), dtuser.Rows(counter).Item("MEMBER_REG_NUM"), dtuser.Rows(counter).Item("MEMBER_PHONE"), dtuser.Rows(counter).Item("MEMBER_EMAIL")}


            gridEnrollments.Rows.Add(row)

            counter = counter + 1

        Loop

    End Sub


    Private Sub loadClientGrid(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
        gridClient.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridClient.Columns.Clear()
        gridClient.Rows.Clear()
        gridClient.ColumnCount = 3
        gridClient.AllowUserToAddRows = False
        gridClient.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridClient.Columns(0).HeaderText = "Employer Code"
        gridClient.Columns(0).Width = 100

        gridClient.Columns(1).HeaderText = "Employer Name"
        gridClient.Columns(1).Width = 250

        gridClient.Columns(2).HeaderText = "Alternate Employer Name"
        gridClient.Columns(2).Width = 250


        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("txtsarsno"), dtuser.Rows(counter).Item("txtClientName"), dtuser.Rows(counter).Item("txtaltClientName")}


            gridClient.Rows.Add(row)

            counter = counter + 1

        Loop

        'Dim img As New DataGridViewImageColumn()
        'Dim inImg As Image = ImgList.Images(0)
        'img.Image = inImg

        'img.HeaderText = "View Record"
        'img.Name = "img"
        'img.Width = 50

        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 50

        gridClient.Columns.Add(chk)
        'gridEmployee.Columns.Add(img)


    End Sub


    Private Sub loadCodeGrid(ByVal dtuser As DataTable)

        Dim counter As Integer = 0
        ' GroupBox1.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridEmployerCode.Columns.Clear()
        gridEmployerCode.Rows.Clear()
        gridEmployerCode.ColumnCount = 2
        gridEmployerCode.AllowUserToAddRows = False
        gridEmployerCode.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridEmployerCode.Columns(0).HeaderText = "Employer Name"
        gridEmployerCode.Columns(0).Width = 250


        gridEmployerCode.Columns(1).HeaderText = "Employer Code"
        gridEmployerCode.Columns(1).Width = 150

        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("employer_name"), dtuser.Rows(counter).Item("employer_code")}

            gridEmployerCode.Rows.Add(row)

            counter = counter + 1

        Loop

        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 20

        gridEmployerCode.Columns.Add(chk)
        'gridEmployee.Columns.Add(img)


    End Sub

    Private Sub btnEmployerFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEmployerFind.Click
        dtCode = gn.get_employerCode(LTrim(RTrim(Me.txtEmployerName.Text)), gn.getConnection)
        Me.loadCodeGrid(dtCode)

    End Sub

    Private Sub btnClientFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClientFind.Click

        dtClients = gn.get_employers(LTrim(RTrim(Me.txtClientSearch.Text)), gn.getIBSConnection, 1)
        Me.loadClientGrid(dtClients)


    End Sub

    Private Sub gridClient_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridClient.CellClick

        dtEnrollments = gn.getAwaitingPIN(CInt(gridClient.Rows(e.RowIndex).Cells(0).Value), gn.getIBSConnection)
        loadAwaitingPinGrid(gn.getAwaitingPIN(CInt(gridClient.Rows(e.RowIndex).Cells(0).Value), gn.getIBSConnection))
       
    End Sub

  

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Dim i As Integer = 0, j = 0, k = 0
        Dim employercode As String, employername As String, subplan As Integer

        Do While i < Me.gridEmployerCode.Rows.Count

            If gridEmployerCode.Rows(i).Cells(2).Value = True Then
                j = j + 1
            Else
            End If
            i = i + 1

        Loop

        i = 0
        Do While i < Me.gridClient.Rows.Count

            If gridClient.Rows(i).Cells(3).Value = True Then
                k = k + 1
            Else
            End If
            i = i + 1

        Loop

        If j = 0 Or j > 1 Then

            MsgBox("Please Only One to One Mapping is Allowed", MsgBoxStyle.Information)

        ElseIf k = 0 Or k > 1 Then

            MsgBox("Please Only One to One Mapping is Allowed", MsgBoxStyle.Information)

            Exit Sub

        Else
            i = 0
            Do While i < Me.dtCode.Rows.Count

                If gridEmployerCode.Rows(i).Cells(2).Value = True Then

                    employercode = gridEmployerCode.Rows(i).Cells(1).Value.ToString
                    employername = gridEmployerCode.Rows(i).Cells(0).Value.ToString

                End If
                i = i + 1
            Loop

            i = 0
            Do While i < Me.dtClients.Rows.Count

                If gridClient.Rows(i).Cells(3).Value = True Then

                    subplan = gridClient.Rows(i).Cells(0).Value.ToString

                End If
                i = i + 1
            Loop


            gn.updateEmployerCode(employercode, employername, subplan, gn.getIBSConnection)

            dtClients = gn.get_employers(LTrim(RTrim(Me.txtClientSearch.Text)), gn.getIBSConnection, 1)
            Me.loadClientGrid(dtClients)

            dtCode = gn.get_employerCode(LTrim(RTrim(Me.txtEmployerName.Text)), gn.getConnection)
            Me.loadCodeGrid(dtCode)

            loadAwaitingPinGrid(gn.getAwaitingPIN(0, gn.getIBSConnection))

            lblMessage.Text = dtEnrollments.Rows.Count & " Record(s) Updated Successfully"
            lblMessage.Visible = True
            '  MsgBox(dtEnrollments.Rows.Count & " Record(s) Updated Successfully", MsgBoxStyle.Information)

        End If

    End Sub

   
   

    
   
    Private Sub gridClient_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridClient.CellContentClick

    End Sub

    Private Sub btnEmployerFind_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEmployerFind.MouseHover
        Me.ToolTip1.SetToolTip(btnEmployerFind, "Search For Employer Code")
    End Sub

    Private Sub btnClientFind_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClientFind.MouseHover

        Me.ToolTip1.SetToolTip(btnClientFind, "Search For Subplan")

    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover

        Me.ToolTip1.SetToolTip(btnUpdate, "Update Subplan with Employer Code")

    End Sub
End Class