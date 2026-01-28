Imports System.Text
Public Class frmSubplan
    Dim mysubplan As New Subplan
    Dim dtUser As New DataTable
    Dim dt As New DataTable, dtID As New DataTable
    Dim nextID As String = ""
    Dim serialID As Integer = 0
    Dim SerialNum As Integer
    Dim groupID As String = ""
    Dim visiblePanel As Integer = 0
    Dim lgaCode As String

    Private Sub loadSectors()
        Dim i As Integer
        dtUser = New DataTable
        cbSectors.Items.Clear()

        Try
            mysubplan.initialDBConnection()
            dtUser = mysubplan.getSector("").Tables(0)
            'cbSectors.DataSource = dtUser
            'cbSectors.DisplayMember = "SectorName"
            'cbSectors.ValueMember = "SectorCode"

            For i = 0 To dtUser.Rows.Count - 1
                Me.cbSectors.Items.Add(dtUser.Rows(i).Item(1))
                Me.cbSector1.Items.Add(dtUser.Rows(i).Item(1))
            Next
        Catch ex As Exception
            MsgBox("load sector" & ex.Message)
        End Try

    End Sub

    Private Sub frmSubplan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        visiblePanel = 1
        Me.lbl1.Enabled = True
        Me.lbl2.Enabled = False
        Me.lbl3.Enabled = False
        Me.lbl4.Enabled = False
        Dim dtuser As New DataTable, i As Integer = 0
        Try

            Me.pnlNewSubplan.Show()
            loadSuplans()
            loadSectors()
            loadDummies()
            mysubplan.initialDBConnectionPD()
            dtuser = mysubplan.get_state.Tables(0)

            cbState.DataSource = dtuser
            cbState.DisplayMember = "Name"
            cbState.ValueMember = "Symbol"

            'Do While i < dtuser.Rows.Count
            '    cbState.Items.Add(dtuser.Rows(i).Item(0))
            '    i = i + 1
            'Loop

        Catch ex As Exception
            MsgBox("Connection Error !!!" & ex.Message)
        End Try

    End Sub

    Private Sub chkSetNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If Me.chkSetNumber.Checked = True Then

            Me.txtID.Enabled = True
        Else
            Me.txtID.Enabled = False
        End If

    End Sub

    Private Sub txtSearchEmp_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim i As Integer
        Me.cbClients.Items.Clear()
        mysubplan.initialDBConnection()
        dtUser = New DataTable
        Try

            dtUser = mysubplan.getEmployers(LTrim(RTrim(Me.txtSearchEmp.Text))).Tables(0)
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbClients.Items.Add(dtUser.Rows(i).Item(1))
            Next

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub

   

    Private Sub chkIsMember_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If Me.chkIsMember.Checked = True Then
            txtSearchEmp.Enabled = True
            Me.cbClients.Enabled = True
        Else
            txtSearchEmp.Enabled = False
            Me.cbClients.Enabled = False
        End If

    End Sub

    Private Sub cbState_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbState.LostFocus

        Dim i As Integer
        Me.cbLGA.Items.Clear()
        cbLGA.Text = ""
        mysubplan.initialDBConnectionPD()
        dtUser = mysubplan.get_LGA(cbState.SelectedValue).Tables(0)

        Do While i < dtUser.Rows.Count

            Me.cbLGA.Items.Add(dtUser.Rows(i).Item("Name"))
            i = i + 1

        Loop


    End Sub


    Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbState.SelectedIndexChanged
        Dim dss As New DataSet
        mysubplan.initialDBConnection()
        Try

            groupID = ""
            dss = mysubplan.getEmployers(LTrim(RTrim(Me.cbClients.Text)))
            groupID = dss.Tables(0).Rows(0).Item(2).ToString
            Me.txtSubplanID.Text = dss.Tables(0).Rows(0).Item(2).ToString & getSerialFullLenght(dss.Tables(0).Rows(0).Item(3).ToString)

        Catch ex As Exception
            MsgBox("cbOnChange" & ex.Message)
        End Try

    End Sub
    
    
    Private Sub txtID_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            txtID.Text = CDbl(Me.txtID.Text).ToString
        Catch ex As Exception
            txtID.Text = 0
        End Try
    End Sub

    
    Private Sub txtSectorCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        txtSectorCode.Text = UCase(LTrim(RTrim(txtSectorCode.Text)))
    End Sub

    

    Private Sub txtSectorName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        txtSectorName.Text = UCase(LTrim(RTrim(txtSectorName.Text)))

    End Sub

   

    Private Sub txtSectorID_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            txtSectorID.Text = CDbl(Me.txtSectorID.Text).ToString
        Catch ex As Exception
            txtSectorID.Text = 0
        End Try
    End Sub

    Private Sub txtSectorID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbSectors_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        txtSubplanID.Text = ""
        mysubplan.initialDBConnection()

        Try
            dt = mysubplan.getSector(LTrim(RTrim(Me.cbSectors.Text))).Tables(0)
            mysubplan.initialDBConnection()
            Me.txtSubplanID.Text = dt.Rows(0).Item(2).ToString
            dtID = mysubplan.getNextSubplan(dt.Rows(0).Item(0).ToString).Tables(0)
            If CInt(dtID.Rows(0).Item("NextSerial")) < 1000 And CInt(dtID.Rows(0).Item("NextID")) > 1 Then
                nextID = (CInt(dtID.Rows(0).Item("NextID")) - 1).ToString & getSerialFullLenght(dtID.Rows(0).Item("NextSerial").ToString)
                serialID = CInt(dtID.Rows(0).Item("NextID")) - 1
                SerialNum = CInt(dtID.Rows(0).Item("NextSerial"))

            ElseIf CInt(dtID.Rows(0).Item("NextSerial")) < 1000 And CInt(dtID.Rows(0).Item("NextID")) = 1 Then
                nextID = (CInt(dtID.Rows(0).Item("NextID"))).ToString & getSerialFullLenght(dtID.Rows(0).Item("NextSerial").ToString)
                serialID = CInt(dtID.Rows(0).Item("NextID"))
                SerialNum = CInt(dtID.Rows(0).Item("NextSerial"))

            ElseIf CInt(dtID.Rows(0).Item("NextSerial")) > 999 Then 'And CInt(dtID.Rows(0).Item("NextID")) = 1 Then
                SerialNum = 1
                serialID = CInt(dtID.Rows(0).Item("NextID"))
                nextID = CInt((CInt(dtID.Rows(0).Item("NextID"))).ToString & getSerialFullLenght(SerialNum.ToString))
            End If


            Select Case Len(nextID)
                Case Is = "1"
                    txtSubplanID.Text = Me.txtSubplanID.Text & "0000000" & nextID
                Case Is = "2"
                    txtSubplanID.Text = txtSubplanID.Text & "000000" & nextID
                Case Is = "3"
                    txtSubplanID.Text = txtSubplanID.Text & "00000" & nextID
                Case Is = "4"
                    txtSubplanID.Text = txtSubplanID.Text & "0" & nextID
                Case Is = "5"
                    txtSubplanID.Text = txtSubplanID.Text & "000" & nextID
                Case Is = "6"
                    txtSubplanID.Text = txtSubplanID.Text & "00" & nextID
                Case Is = "7"
                    txtSubplanID.Text = txtSubplanID.Text & "0" & nextID
                Case Else
                    txtSubplanID.Text = txtSubplanID.Text & nextID
            End Select

            txtSubplanID.Text = txtSubplanID.Text & getChar(txtSubplanID.Text)



        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub
    Private Function getSerialFullLenght(ByVal txt As String) As String
        Dim retxt As String = ""
        Select Case Len(txt)
            Case Is = "1"
                retxt = "00" & txt
            Case Is = "2"
                retxt = "0" & txt
            Case Is = "3"
                retxt = txt
           
        End Select
        Return retxt

    End Function
    Private Function getChar(ByVal txt As String) As String
        Dim noTochar As String = "", tchar As String = ""
        Dim i As Integer = 0

        If Len(txt) > 2 Then
            noTochar = Mid(txt, Len(txt) - 2, Len(txt))
        ElseIf Len(txt) = 2 Then
            noTochar = Mid(txt, Len(txt) - 1, Len(txt))
        ElseIf Len(txtSubplanName.Text) = 1 Then
            noTochar = Mid(txt, Len(txt), Len(txt))
        End If
        '  MsgBox("" & noTochar)

        Dim ary As Array = noTochar.ToString.ToCharArray
        noTochar = mysubplan.getCharacter(CInt(ary(ary.Length - 1).ToString)) & mysubplan.getCharacter(CInt(ary(ary.Length - 1).ToString) + CInt(ary(ary.Length - 2).ToString)) & mysubplan.getCharacter(CInt(ary(ary.Length - 1).ToString) + CInt(ary(ary.Length - 2).ToString + CInt(ary(ary.Length - 3).ToString)))

        'Do While i < ary.Length
        '    MsgBox("" & ary(i))
        '    tchar = tchar & mysubplan.getCharacter(CInt(ary(i).ToString))
        '    MsgBox("" & tchar)
        '    i = i + 1
        'Loop
        Return noTochar



    End Function
    Private Sub loadDummies()


        Dim dt As New DataTable, i As Integer = 0
        mysubplan.initialDBConnection()
        dt = mysubplan.getDummyClients.Tables("tblclients")

        gridViewClients.Rows.Clear()
        gridViewClients.ColumnCount = 3
        gridViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridViewClients.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray
        gridViewClients.Columns(1).Width = 200

        ' gridViewClients.AlternatingRowsDefaultCellStyle.BackColor = Color.Red

        ' Dim cmb As New DataGridViewCheckBoxCell
        ' cmb.HeaderText = "Select Data"
        'cmb.
        ' cmb.Name = "cmb"
        'cmb.MaxDropDownItems = 4
        'cmb.Items.Add("True")
        'cmb.Items.Add("False")
        '   
        
        '   gridViewClients.Columns.Add(a)
        'gridViewClients.Columns(0).Name = "Select"
        'gridViewClients.Columns(0).ValueType = Boolean.False
        'gridViewClients.Columns(1).Name = "Client ID"
        'gridViewClients.Columns(2).Name = "Client Name"
        'gridViewClients.Columns(3).Name = "SubplanID"


        Do While i < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(i).Item("pkiClientID"), dt.Rows(i).Item("txtClientName"), dt.Rows(i).Item("txtSubPlanID")}
            i = i + 1
            gridViewClients.Rows.Add(row)

        Loop

        Dim a As New DataGridViewCheckBoxColumn
        ' a.Selected = False
        'a.HeaderText = "Select"
        'a.Name = "a"
        'gridViewClients.Columns.Add(a)


        'Dim cmb As New DataGridViewComboBoxColumn()
        'cmb.HeaderText = "Select Data"
        'cmb.Name = "cmb"
        'cmb.MaxDropDownItems = 4
        'cmb.Items.Add("True")
        'cmb.Items.Add("False")
        'DataGridView1.Columns.Add(cmb)

    End Sub

    Private Sub loadSuplans()

        Dim dt As New DataTable, i As Integer = 0
        mysubplan.initialDBConnection()
        dt = mysubplan.getSuplan(0, "").Tables("Subplan")

        gridSubplan.Rows.Clear()
        gridSubplan.ColumnCount = 5
        gridSubplan.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray

        gridSubplan.Columns(0).Name = "Subplan ID"
        gridSubplan.Columns(1).Name = "Subplan Name"
        gridSubplan.Columns(2).Name = "RC NUmber"
        gridSubplan.Columns(3).Name = "Address"
        gridSubplan.Columns(4).Name = "Created Date"
        gridSubplan.Columns(1).Width = 200
        gridSubplan.Columns(3).Width = 300



        '   gridSubplan.Columns(2).Name = "Status"
        gridSubplan.Columns(2).ReadOnly = True


        Do While i < dt.Rows.Count

            'If dt.Rows(i).Item("txtRCNumber").ToString = "" Then
            '    gridSubplan.Rows(i).DefaultCellStyle.BackColor = Color.DarkRed
            'Else
            'End If
            Dim row As String() = New String() {dt.Rows(i).Item("txtSubplanID").ToString, dt.Rows(i).Item("txtSubplanName").ToString, dt.Rows(i).Item("txtRCNumber").ToString, dt.Rows(i).Item("addy").ToString, dt.Rows(i).Item("CreatedDate").ToString}

            gridSubplan.Rows.Add(row)


            If dt.Rows(i).Item("txtRCNumber") Is DBNull.Value = True Then
                gridSubplan.Rows(i).DefaultCellStyle.ForeColor = Color.Red

            ElseIf dt.Rows(i).Item("txtRCNumber") Is DBNull.Value = False And CBool(dt.Rows(i).Item("blnEmployerCode")) = False And CInt(dt.Rows(i).Item("intEmailStatus")) = 1 Then

                gridSubplan.Rows(i).DefaultCellStyle.ForeColor = Color.Green

            ElseIf dt.Rows(i).Item("txtRCNumber") Is DBNull.Value = False And CBool(dt.Rows(i).Item("blnEmployerCode")) = False And dt.Rows(i).Item("intEmailStatus") = 0 Then

                gridSubplan.Rows(i).DefaultCellStyle.ForeColor = Color.Navy

            End If



            i = i + 1

            'If dt.Rows(counter).Item("SchedulePath") Is DBNull.Value = False Then
            '    gridFiles.Rows(counter).DefaultCellStyle.ForeColor = Color.Green
            'End If

        Loop

        Dim cmb As New DataGridViewButtonColumn
        cmb.HeaderText = "Select"
        cmb.Text = "Select"
        cmb.UseColumnTextForButtonValue = True

        'cmb.HeaderText = "Select Data"
        'cmb.Name = "cmb"
        'cmb.MaxDropDownItems = 4
        'cmb.Items.Add("True")
        'cmb.Items.Add("False")
        gridSubplan.Columns.Add(cmb)

    End Sub

    Private Sub newentry()

        Me.txtRCN.Text = ""
        txtSearchEmp2.Text = ""
        btnUpdate.Enabled = True
        Me.txtAddress1.Text = ""
        Me.txtAddress2.Text = ""
        Me.txtAddress3.Text = ""
        Me.cbState.Text = ""
        Me.cbLGA.Text = ""
        Me.txtSubplanID.Text = ""
        Me.txtSubplanID1.Text = ""
        Me.txtSubplanID2.Text = ""
        Me.txtSubplanID3.Text = ""
        Me.txtSubplanName2.Text = ""
        Me.txtSubplanName3.Text = ""

        cbSector1.Text = ""
        txtSubplanName1.Text = ""
        chkIsMember1.Checked = False
        txtSearch1.Text = ""
        cbClients1.Text = ""

        txtSubplanName.Text = ""
        cbSectors.Text = ""
        Me.chkIsMember.Checked = False
        Me.txtSearchEmp.Enabled = False
        Me.cbClients.Enabled = False
        Me.cbClients.Text = ""
        Me.txtSearchEmp.Text = ""
        txtSectorCode.Text = ""
        txtSectorName.Text = ""
        Me.txtID.Text = 0
        txtSectorID.Text = 0

    End Sub

    

   

    

   
    Private Sub showPanel(ByVal caseNo As Integer)
        Select Case caseNo

            Case Is = 1
                Me.lbl1.Enabled = True

                Me.lbl2.Enabled = False
                Me.lbl3.Enabled = False
                Me.lbl4.Enabled = False
                Me.pnlNewSubplan.Visible = True
                Me.pnlUpdateClient.Visible = False
                Me.pnlEmployerCode.Visible = False
                Me.pnlClientCreation.Visible = False
            Case Is = 2
                Me.lbl1.Enabled = False
                Me.lbl2.Enabled = True
                Me.lbl3.Enabled = False
                Me.lbl4.Enabled = False
                Me.pnlNewSubplan.Visible = False
                Me.pnlClientCreation.Visible = True
                Me.pnlUpdateClient.Visible = False
                Me.pnlEmployerCode.Visible = False

            Case Is = 3
                Me.lbl1.Enabled = False
                Me.lbl2.Enabled = False
                Me.lbl3.Enabled = True
                Me.lbl4.Enabled = False
                Me.pnlNewSubplan.Visible = False
                Me.pnlClientCreation.Visible = False
                Me.pnlUpdateClient.Visible = True
                Me.pnlEmployerCode.Visible = False
            Case Is = 4
                Me.lbl1.Enabled = False
                Me.lbl2.Enabled = False
                Me.lbl3.Enabled = False
                Me.lbl4.Enabled = True
                Me.pnlNewSubplan.Visible = False
                Me.pnlClientCreation.Visible = False
                Me.pnlUpdateClient.Visible = False
                Me.pnlEmployerCode.Visible = True

            Case Else

        End Select


    End Sub
    Private Sub moveNext()
        If visiblePanel = 4 Then
            showPanel(visiblePanel)
        Else
            visiblePanel = visiblePanel + 1
            showPanel(visiblePanel)
        End If
    End Sub
    Private Sub movePrevious()
        If visiblePanel = 1 Then
            showPanel(visiblePanel)
        Else
            visiblePanel = visiblePanel - 1
            showPanel(visiblePanel)
        End If
    End Sub
   

   

   

    Private Sub getID()

        If Me.cbSector1.Text = "" Then
            txtSubplanID1.Text = ""
            Exit Sub
        Else

        End If
        txtSubplanID1.Text = ""
        mysubplan.initialDBConnection()



        Try
            dt = mysubplan.getSector(LTrim(RTrim(Me.cbSector1.Text))).Tables(0)
            mysubplan.initialDBConnection()
            Me.txtSubplanID1.Text = dt.Rows(0).Item(2).ToString
            dtID = mysubplan.getNextSubplan(dt.Rows(0).Item(0).ToString).Tables(0)
            If CInt(dtID.Rows(0).Item("NextSerial")) < 1000 And CInt(dtID.Rows(0).Item("NextID")) > 1 Then
                nextID = (CInt(dtID.Rows(0).Item("NextID")) - 1).ToString & getSerialFullLenght(dtID.Rows(0).Item("NextSerial").ToString)
                serialID = CInt(dtID.Rows(0).Item("NextID")) - 1
                SerialNum = CInt(dtID.Rows(0).Item("NextSerial"))

            ElseIf CInt(dtID.Rows(0).Item("NextSerial")) < 1000 And CInt(dtID.Rows(0).Item("NextID")) = 1 Then
                nextID = (CInt(dtID.Rows(0).Item("NextID"))).ToString & getSerialFullLenght(dtID.Rows(0).Item("NextSerial").ToString)
                serialID = CInt(dtID.Rows(0).Item("NextID"))
                SerialNum = CInt(dtID.Rows(0).Item("NextSerial"))

            ElseIf CInt(dtID.Rows(0).Item("NextSerial")) > 999 Then 'And CInt(dtID.Rows(0).Item("NextID")) = 1 Then
                SerialNum = 1
                serialID = CInt(dtID.Rows(0).Item("NextID"))
                nextID = CInt((CInt(dtID.Rows(0).Item("NextID"))).ToString & getSerialFullLenght(SerialNum.ToString))
            End If


            Select Case Len(nextID)
                Case Is = "1"
                    txtSubplanID1.Text = Me.txtSubplanID1.Text & "0000000" & nextID
                Case Is = "2"
                    txtSubplanID1.Text = txtSubplanID1.Text & "000000" & nextID
                Case Is = "3"
                    txtSubplanID1.Text = txtSubplanID1.Text & "00000" & nextID
                Case Is = "4"
                    txtSubplanID1.Text = txtSubplanID1.Text & "0" & nextID
                Case Is = "5"
                    txtSubplanID1.Text = txtSubplanID1.Text & "000" & nextID
                Case Is = "6"
                    txtSubplanID1.Text = txtSubplanID1.Text & "00" & nextID
                Case Is = "7"
                    txtSubplanID1.Text = txtSubplanID1.Text & "0" & nextID
                Case Else
                    txtSubplanID1.Text = txtSubplanID1.Text & nextID
            End Select

            txtSubplanID1.Text = txtSubplanID1.Text & getChar(txtSubplanID1.Text)



        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    
    Private Sub txtSearchEmp_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

   

    Private Sub txtSubplanName1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        txtSubplanName1.Text = UCase(txtSubplanName1.Text)
    End Sub

   

   

   

  

    Private Sub cbLGA_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

        mysubplan.initialDBConnectionPD()
        lgaCode = mysubplan.get_LGA_Name(Me.cbLGA.Text)

    End Sub

  

   
    
   

    Private Sub pnlNewSubplan_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs)

    End Sub

   
    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click

        moveNext()

    End Sub

    Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click

        movePrevious()

    End Sub
   
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        If txtSearchEmp2.Text = "" Then
            Exit Sub
        Else
        End If

        Dim dt As New DataTable
        Dim i As Integer = 0
        Try
            mysubplan.initialDBConnectionPD()
            dt = mysubplan.getEmployerCodes(LTrim(RTrim(txtSearchEmp2.Text))).Tables("pencom_employer_codes")
            gridViewCodes.Rows.Clear()
            gridViewCodes.ColumnCount = 2
            gridViewCodes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            gridViewCodes.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray
            gridViewCodes.Columns(1).Width = 300

            Do While i < dt.Rows.Count

                Dim row As Object() = New Object() {dt.Rows(i).Item("employer_code"), dt.Rows(i).Item("employer_name")}
                i = i + 1
                gridViewCodes.Rows.Add(row)

            Loop

            Dim a As New DataGridViewCheckBoxColumn
            ' a.Selected = False
            'a.HeaderText = "Select"
            'a.Name = "a"
            'gridViewClients.Columns.Add(a)

        Catch ex As Exception

        End Try


    End Sub

    
    
    Private Sub btnSendRequest_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSendRequest.Click

        If txtSubplanName3.Text = "" Then
            Exit Sub
        Else
        End If

        Using myWriter As IO.StreamWriter = New IO.StreamWriter("C:\scheduleTest2\scheduleTest2.csv")

            Dim str As New StringBuilder
            myWriter.Write("S/N" & ",")
            myWriter.Write("RC NUMBER" & ",")
            myWriter.Write("ORGANIZATION" & ",")
            myWriter.Write("ADDRESS")

            myWriter.Write(myWriter.NewLine)

            myWriter.Write("1" & ",")
            myWriter.Write(Me.txtRCN.Text & ",")
            myWriter.Write(UCase(Me.txtSubplanName3.Text) & ",")
            myWriter.Write(UCase(Me.txtAddress1.Text) & " " & UCase(Me.txtAddress2.Text) & " " & UCase(Me.txtAddress3.Text) & " " & UCase(Me.cbLGA.Text) & " " & UCase(Me.cbState.Text))

            myWriter.Write(myWriter.NewLine)
            myWriter.Close()

        End Using

        Dim i As New eMailPush()
        i.sendMail("C:\scheduleTest2\scheduleTest2.csv")
        MsgBox("E-mail Successfully Sent to Pencom", MsgBoxStyle.Information)
        newentry()
        showPanel(1)
        Me.loadSuplans()


    End Sub

    Private Sub cbSector1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbSector1.SelectedIndexChanged

        getID()

    End Sub

    Private Sub btnUpdate2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate2.Click

        If Me.txtSubplanID3.Text = "" Then
            Exit Sub
        Else

        End If

        Try

            mysubplan.initialDBConnection()
            mysubplan.updateEmployerCode(Me.txtSubplanID3.Text, gridViewCodes.Rows(gridViewCodes.SelectedRows.Item(0).Index).Cells(0).Value, gridViewCodes.Rows(gridViewCodes.SelectedRows.Item(0).Index).Cells(1).Value)

            Me.newentry()
            showPanel(1)
            loadSuplans()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnSaveSubplan_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSaveSubplan.Click

        MsgBox("Enter Sub")
        Exit Sub
        Dim isMember As Integer = 0
        Try

            If Me.chkIsMember.Checked = True And Me.cbClients.Text = "" Then
                MsgBox("Please Select the Parent Subplan", MsgBoxStyle.Information)
                Exit Sub
            End If

            If Me.txtSubplanName.Text = "" Then
                MsgBox("Please Enter the Subplan Name", MsgBoxStyle.Information)
                Exit Sub
            End If

            mysubplan = New Subplan
            mysubplan.initialDBConnection()



            If Me.chkIsMember.Checked = True Then
                isMember = 1

            Else
                isMember = 0
                groupID = txtSubplanID.Text
            End If

            '   mysubplan.enterSubplan(txtSubplanID.Text, Me.txtSubplanName.Text, groupID, isMember, "o-taiwo", SerialNum, serialID, dt.Rows(0).Item(0).ToString)

            ' newentry()
            visiblePanel = 2
            Me.btnSave.Enabled = False
            Me.moveNext()

        Catch ex As Exception

            MsgBox("Button Save" & ex.Message)

        End Try


    End Sub

    
    Private Sub chkIsMember1_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIsMember1.CheckedChanged

        If Me.chkIsMember1.Checked = True Then
            txtSearch1.Enabled = True
            Me.cbClients1.Enabled = True
        Else
            txtSearch1.Enabled = False
            txtSearch1.Text = ""
            cbClients1.Text = ""
            Me.cbClients1.Enabled = False
            getID()
        End If


    End Sub

    Private Sub txtSearch1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearch1.LostFocus

        Dim i As Integer
        Me.cbClients1.Items.Clear()
        mysubplan.initialDBConnection()
        dtUser = New DataTable
        Try

            dtUser = mysubplan.getEmployers(LTrim(RTrim(Me.txtSearch1.Text))).Tables(0)
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbClients1.Items.Add(dtUser.Rows(i).Item(1))
            Next

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub cbClients1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbClients1.SelectedIndexChanged


        Dim dss As New DataSet
        mysubplan.initialDBConnection()
        Try

            groupID = ""
            dss = mysubplan.getEmployers(LTrim(RTrim(Me.cbClients1.Text)))
            groupID = dss.Tables(0).Rows(0).Item(2).ToString
            Me.txtSubplanID1.Text = dss.Tables(0).Rows(0).Item(2).ToString & getSerialFullLenght(dss.Tables(0).Rows(0).Item(3).ToString)

        Catch ex As Exception
            MsgBox("cbOnChange" & ex.Message)
        End Try


    End Sub

    

    Private Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click

    End Sub

    Private Sub Button8_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button8.Click

    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        MsgBox("Enter Sub")
        Exit Sub


        Try
            Dim id As Integer
            If Me.txtID.Text = "" Then
                id = 0
            Else
            End If
            mysubplan.initialDBConnection()
            mysubplan.createSector(CInt(txtSectorID.Text), txtSectorCode.Text, Me.txtSectorName.Text, id)
            newentry()
            loadSectors()


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub btnEnter_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEnter.Click

        Dim address As String
        If Me.txtAddress1.Text = "" And Me.txtAddress2.Text = "" And Me.txtAddress3.Text = "" Then
            MsgBox("Please Enter Address of the New Subplan", MsgBoxStyle.Information)
            Exit Sub

        Else
        End If


        address = LTrim(RTrim(Me.txtAddress1.Text)) & " " & LTrim(RTrim(Me.txtAddress2.Text)) & " " & LTrim(RTrim(Me.txtAddress3.Text))

        Try

            If Me.chkIsMember1.Checked = True And Me.cbClients1.Text = "" Then
                MsgBox("Please Select the Parent Subplan", MsgBoxStyle.Information)
                Exit Sub
            End If

            If Me.txtSubplanName1.Text = "" Then
                MsgBox("Please Enter the Subplan Name", MsgBoxStyle.Information)
                Exit Sub
            End If

            mysubplan = New Subplan
            mysubplan.initialDBConnection()
            Dim isMember As Integer = 0


            If Me.chkIsMember1.Checked = True Then
                isMember = 1

            Else
                isMember = 0
                groupID = txtSubplanID1.Text
            End If

            '  mysubplan.enterSubplan(txtSubplanID1.Text, Me.txtSubplanName1.Text, groupID, isMember, "o-taiwo", SerialNum, serialID, dt.Rows(0).Item(0).ToString, RTrim(LTrim(Me.txtRCN.Text)), RTrim(LTrim(txtAddress1.Text)), RTrim(LTrim(txtAddress2.Text)), RTrim(LTrim(txtAddress3.Text)), Me.cbState.SelectedValue, lgaCode)


            mysubplan.enterSubplan(txtSubplanID1.Text, Me.txtSubplanName1.Text, groupID, isMember, "o-taiwo", SerialNum, serialID, dt.Rows(0).Item(0).ToString, RTrim(LTrim(Me.txtRCN.Text)), UCase(RTrim(LTrim(txtAddress1.Text))), UCase(RTrim(LTrim(txtAddress2.Text))), UCase(RTrim(LTrim(txtAddress3.Text))), Me.cbState.Text, Me.cbLGA.Text)




            txtSubplanName2.Text = txtSubplanName1.Text
            txtSubplanID2.Text = txtSubplanID1.Text
            txtSubplanName3.Text = txtSubplanName1.Text
            txtSubplanID3.Text = txtSubplanID1.Text
            '  newentry()
            moveNext()

        Catch ex As Exception

            MsgBox("Button Save" & ex.Message)

        End Try

    End Sub

  
    Private Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        If Me.txtSubplanID2.Text = "" Then
            Exit Sub
        Else
        End If


        Try

            mysubplan.initialDBConnection()

           

            mysubplan.updateDummy(gridViewClients.Rows(gridViewClients.SelectedRows.Item(0).Index).Cells(0).Value, Me.txtSubplanID2.Text, Me.txtSubplanName2.Text)

            loadDummies()

            MsgBox(" Index : " & gridViewClients.SelectedRows.Item(0).Index.ToString & "  Value :" & gridViewClients.Rows(gridViewClients.SelectedRows.Item(0).Index).Cells(0).Value.ToString())

            btnUpdate.Enabled = False

            moveNext()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub gridSubplan_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridSubplan.CellClick

        Dim inRCN As String = ""
        Dim dsUser As New DataSet
        Dim lodgmentCore As New ReconLodgments
        Dim i As New frmContributionInterestDetails


        If e.ColumnIndex = 5 And (Me.gridSubplan.Rows(e.RowIndex).Cells(2).Value.ToString) = "" Then
            mysubplan.initialDBConnection()
            dsUser = Me.mysubplan.getSuplan(1, Me.gridSubplan.Rows(e.RowIndex).Cells(0).Value.ToString)
            inRCN = InputBox("Enter RC Number", "Subplan Generator", "")

            mysubplan.initialDBConnection()
            mysubplan.updateSubplan(Me.gridSubplan.Rows(e.RowIndex).Cells(0).Value.ToString, inRCN)



         

            MsgBox("" & Me.gridSubplan.Rows(e.RowIndex).Cells(0).Value.ToString)
            '   MsgBox("" & Me.DataGridView1.Rows(e.RowIndex).Cells(0).Value)

        Else
            Exit Sub
        End If


    End Sub

    Private Sub gridSubplan_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridSubplan.CellContentClick

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

    End Sub
End Class