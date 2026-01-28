Public Class frmSetup
    Dim rCode As Integer
    Private Sub frmSetup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'With cbProbability
        '    .Items.Add("Very Low")
        '    .Items.Add("Low")
        '    .Items.Add("Medium")
        '    .Items.Add("High")
        '    .Items.Add("Very High")
        'End With

        'With cbImpact
        '    .Items.Add("Very Low")
        '    .Items.Add("Low")
        '    .Items.Add("Medium")
        '    .Items.Add("High")
        '    .Items.Add("Very High")
        'End With

        Me.rdAll.Checked = True
        Me.rdEvent.Checked = False
        Label21.Enabled = False
        Me.cbRiskEventCode2.Enabled = False
        popPreference()
        popThreshold()
        popAssetClass()
        populateUnit()
        populateDept()
        populateClass()
        popDepartment()
        populateEvent()
        popClass()
        popDept()
        populateRiskEvent()
        EventNewentry()

    End Sub


    Private Sub popPreference()

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        'Me.cbDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT * from Preference"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Preference")
            dtUser = dsUser.Tables("Preference")
            Me.txtLodgmentAge.Text = dtUser.Rows(0).Item("AllowableLodgmentAge")
            Me.txtExcessAmount.Text = dtUser.Rows(0).Item("AllowableExcessUpload")

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub popAssetClass()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneytor_INV;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT ID_InvestmentType, InvestmentType FROM InvestmentType order by InvestmentType"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "InvestmentType")
            dtUser = dsUser.Tables("InvestmentType")
            For i = 0 To dtUser.Rows.Count - 1
                cbInvestmenType.DataSource = dtUser
                cbInvestmenType.DisplayMember = "InvestmentType"
                cbInvestmenType.ValueMember = "ID_InvestmentType"

                cbInvestmenType.SelectedIndex = -1
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub









    Private Sub btnDeptSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeptSave.Click
        Try

            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim dcreate As Date
            dcreate = Date.Now

            dcreate = dcreate.AddDays(30)
            myCon.ConnectionString = cont_string_risk
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon

            myComm.CommandText = "insert into Department (Dept_Code,Description,CreatedDate,CreatedBy) values ('" & txtDeptCode.Text & "', '" & txtDeptDesc.Text & "','" & dcreate & "','" & UName & "') "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()

            MsgBox("Record Added Successfully...", , "Risk Management System")

            populateDept()
            newentry()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub newentry()
        txtDeptCode.Text = ""
        txtDeptDesc.Text = ""
    End Sub
    Private Sub populateDept()
        Try

            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            sql = "select Dept_Code,Description from Department"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")
            gridDept.SetDataBinding(dsUser, "Department")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Department"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "Dept_Code"
                .HeaderText = "Code"
                .Width = "50"
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = "200"
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridDept.TableStyles.Count <= 0 Then
                gridDept.TableStyles.Add(aGridTableStyle)
            Else
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub populateEvent()
        Try

            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            sql = "select distinct RiskEventID,Risk_Event_Desc from tblRiskEvent"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            gridEvent.SetDataBinding(dsUser, "tblRiskEvent")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblRiskEvent"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "RiskEventID"
                .HeaderText = "Risk Event Code"
                .Width = "50"
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol1
                .MappingName = "Risk_Event_Desc"
                .HeaderText = "Risk Description"
                .Width = "200"
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridEvent.TableStyles.Count <= 0 Then
                gridEvent.TableStyles.Add(aGridTableStyle)
            Else
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub


    Private Sub populateUnit()
        Try

            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            sql = "select Unit_Code,Dept_Code,Description from DeptUnits order by Dept_Code"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "DeptUnits")
            dtUser = dsUser.Tables("DeptUnits")
            gridUnit.SetDataBinding(dsUser, "DeptUnits")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "DeptUnits"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "Unit_Code"
                .HeaderText = "Code"
                .Width = "50"
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1

                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = "200"
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridUnit.TableStyles.Count <= 0 Then
                gridUnit.TableStyles.Add(aGridTableStyle)
            Else
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub popDepartment()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Dept_Code, Description FROM Department order by Description"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")
            For i = 0 To dtUser.Rows.Count - 1
                cbDept.DataSource = dtUser
                cbDept.DisplayMember = "Description"
                cbDept.ValueMember = "Dept_Code"
                '  Me.cbDept.Items.Add(dtUser.Rows(i).Item(0))
                cbDept.SelectedIndex = -1
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub popClass()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbClassification.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT ClassID, ClassDesc FROM RiskClassification order by ClassDesc"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "RiskClassification")
            dtUser = dsUser.Tables("RiskClassification")

            '     myComm.CommandText = "insert into RiskClassification (ClassID,ClassDesc,CreatedDate,CreatedBy) values ('" & Me.txtClassCode.Text & "', '" & Me.txtClassDesc.Text & "','" & dcreate & "','" & UName & "') "

            For i = 0 To dtUser.Rows.Count - 1
                cbClassification.DataSource = dtUser
                cbClassification.DisplayMember = "ClassDesc"
                cbClassification.ValueMember = "ClassID"
                '  Me.cbDept.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbClassification.SelectedIndex = -1

            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub


    Private Sub popDept()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbEventDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Dept_Code, Description FROM Department order by Description"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")

            For i = 0 To dtUser.Rows.Count - 1
                cbEventDept.DataSource = dtUser
                cbEventDept.DisplayMember = "Description"
                cbEventDept.ValueMember = "Dept_Code"
                '  Me.cbDept.Items.Add(dtUser.Rows(i).Item(0))
                Me.cbEventDept.SelectedIndex = -1

            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub popUnit()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEventDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Unit_Code, Description FROM DeptUnits where Dept_Code = '" & Me.cbEventDept.SelectedValue.ToString & "'order by Description"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "DeptUnits")
            dtUser = dsUser.Tables("DeptUnits")


            For i = 0 To dtUser.Rows.Count - 1
                Me.cbEventUnit.DataSource = dtUser
                Me.cbEventUnit.DisplayMember = "Description"
                Me.cbEventUnit.ValueMember = "Unit_Code"
                cbEventUnit.SelectedIndex = -1

            Next
        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Function getDept(ByVal UnitCode As String) As String
        Dim dept As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Dept_Code FROM DeptUnits where Unit_Code = '" & UnitCode & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "DeptUnits")
            dtUser = dsUser.Tables("DeptUnits")
            dept = (dtUser.Rows(0).Item(0))

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Description FROM Department where Dept_Code = '" & dept & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")
            dept = (dtUser.Rows(0).Item(0))
            conn.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return dept
    End Function
    Function getDeptDescription(ByVal DeptCode As String) As String
        Dim dept As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Description FROM Department where Dept_Code = '" & DeptCode & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")
            dept = (dtUser.Rows(0).Item(0))

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return dept
    End Function
    Function getUnitDescription(ByVal UnitCode As String) As String
        Dim unit As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Description FROM DeptUnits where Unit_Code = '" & UnitCode & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "DeptUnits")
            dtUser = dsUser.Tables("DeptUnits")
            unit = (dtUser.Rows(0).Item(0))

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return unit
    End Function
    Private Sub btnUnitSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnitSave.Click
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim dcreate As Date
            dcreate = Date.Now

            dcreate = dcreate.AddDays(30)
            myCon.ConnectionString = cont_string_risk
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.CommandText = "insert into DeptUnits (Unit_Code,Dept_Code,Description,CreatedDate,CreatedBy) values ('" & txtUnitCode.Text & "', '" & cbDept.SelectedValue.ToString & "','" & txtUnitDesc.Text & "','" & dcreate & "','" & UName & "') "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            MsgBox("Record Added Successfully...", , "Risk Management System")
            populateUnit()
            newentry()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridUnit_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridUnit.CurrentCellChanged


        Dim row As Integer = gridUnit.CurrentRowIndex
        If gridUnit.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If

        Me.txtUnitCode.Text = gridUnit.Item(row, 0).ToString
        Me.cbDept.Text = getDept(gridUnit.Item(row, 0).ToString)
        Me.txtUnitDesc.Text = gridUnit.Item(row, 1).ToString



    End Sub


    Private Sub gridUnit_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridUnit.Navigate

    End Sub

    Private Sub gridDept_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridDept.CurrentCellChanged


        Dim row As Integer = gridDept.CurrentRowIndex
        If gridDept.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If

        Me.txtDeptCode.Text = gridDept.Item(row, 0).ToString
        Me.txtDeptDesc.Text = gridDept.Item(row, 1).ToString


    End Sub

    Private Sub gridDept_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridDept.Navigate

    End Sub

    Private Sub btnClassSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClassSave.Click

        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim dcreate As Date
            dcreate = Date.Now

            dcreate = dcreate.AddDays(30)
            myCon.ConnectionString = cont_string_risk
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.CommandText = "insert into RiskClassification (ClassID,ClassDesc,CreatedDate,CreatedBy) values ('" & Me.txtClassCode.Text & "', '" & Me.txtClassDesc.Text & "','" & dcreate & "','" & UName & "') "

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            MsgBox("Record Added Successfully...", , "Risk Management System")
            populateClass()

            txtClassCode.Text = ""
            txtClassDesc.Text = ""

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub populateClass()
        Try





            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            sql = "select ClassID,ClassDesc from RiskClassification order by ClassDesc"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "RiskClassification")
            dtUser = dsUser.Tables("RiskClassification")
            gridClass.SetDataBinding(dsUser, "RiskClassification")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "RiskClassification"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "ClassID"
                .HeaderText = "Code"
                .Width = "100"
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1

                .MappingName = "ClassDesc"
                .HeaderText = "Description"
                .Width = "300"
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridClass.TableStyles.Count <= 0 Then
                gridClass.TableStyles.Add(aGridTableStyle)
            Else
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub gridClass_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridClass.CurrentCellChanged

        Dim row As Integer = gridClass.CurrentRowIndex
        If gridClass.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If

        txtClassCode.Text = gridClass.Item(row, 0).ToString
        txtClassDesc.Text = gridClass.Item(row, 1).ToString

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click

        txtClassCode.Text = ""
        txtClassDesc.Text = ""

    End Sub

    Private Sub gridClass_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridClass.Navigate

    End Sub
    Private Sub btnCAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCAdd.Click
        If txtConsequence.Text = "" Then
            Exit Sub
        Else
            Me.lstConsequence.Items.Add(UCase((LTrim(RTrim(Me.txtConsequence.Text))).Replace("'", "")))
            Me.txtConsequence.Text = ""
        End If
    End Sub
    Private Sub btnMAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMAdd.Click
        If txtMitigation.Text = "" Then
            Exit Sub
        Else
            Me.lstMitigation.Items.Add(UCase((LTrim(RTrim(Me.txtMitigation.Text))).Replace("'", "")))
            Me.txtMitigation.Text = ""
        End If
    End Sub

    Private Sub btnCRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCRemove.Click
        Me.lstConsequence.Items.Remove(lstConsequence.SelectedItem)
    End Sub

    Private Sub btnMRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMRemove.Click
        Me.lstMitigation.Items.Remove(lstMitigation.SelectedItem)
    End Sub

    Private Sub lstMitigation_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstMitigation.SelectedIndexChanged
        Me.txtMitigation.Text = ""
        Me.txtMitigation.Text = lstMitigation.SelectedItem
    End Sub

    Private Sub lstConsequence_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstConsequence.SelectedIndexChanged
        Me.txtConsequence.Text = ""
        Me.txtConsequence.Text = lstConsequence.SelectedItem
    End Sub
    Private Sub btnESave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnESave.Click
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdRisk As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim comments As String
        Dim dcreate As Date
        Dim C As Integer, M As Integer
        Dim j As Integer, Mitigation As String, Consequence As String
        Dim chG As Integer, chM As Integer, status As Integer = 1
        dcreate = Date.Now

        Try



            If lstConsequence.Items.Count = Me.lstMitigation.Items.Count = False Then

                MsgBox("The Numbers of Consequence Does Not Equate Mitigation. Please Adjust", , "Risk Management System")
                Exit Sub
            Else

            End If





            If txtEventCode.Text = "" Or Me.txtEventDesc.Text = "" Or Me.cbImpact.SelectedItem = "" Or Me.cbProbability.SelectedItem = "" Then
                MsgBox(" Please Enter Neccesary Information...", , "Risk Management System")
                Exit Sub
            End If


            Dim riskgrade As Integer = 0, probOccur As Integer = 0
            Select Case Me.cbProbability.Text
                Case Is = "Very Low"
                    probOccur = 1
                Case Is = "Low"
                    probOccur = 2
                Case Is = "Medium"
                    probOccur = 3
                Case Is = "High"
                    probOccur = 4
                Case Is = "Very High"
                    probOccur = 5
            End Select

            Dim impact As Integer = 0
            Select Case Me.cbImpact.Text
                Case Is = "Very Low"
                    impact = 1
                Case Is = "Low"
                    impact = 2
                Case Is = "Medium"
                    impact = 3
                Case Is = "High"
                    impact = 4
                Case Is = "Very High"
                    impact = 5
            End Select
            riskgrade = impact * probOccur
            txtRiskGrade.Text = riskgrade
            cmdRisk = conn.CreateCommand
            cmdRisk.CommandText = "select * from tblRiskEvent where RiskEventID = '" & LTrim(RTrim(txtEventCode.Text)) & "' "
            daUser.SelectCommand = cmdRisk
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            If dtUser.Rows.Count > 0 Then

                comments = dtUser.Rows(0).Item("CreatedBy").ToString
                comments = comments + " " + "Modified by" + " " + UName + " " + "on" + " " + dcreate
                If MsgBox("Overwrite Existing Record...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    cmdRisk.CommandText = "delete from tblRiskEvent where RiskEventID = '" & Me.txtEventCode.Text & "' "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()



                    cmdRisk.CommandText = "delete from tblMitigation where fkiRiskEventID = '" & Me.txtEventCode.Text & "'"
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()



                    cmdRisk.CommandText = "delete from tblConsequence where fkiRiskEventID = '" & Me.txtEventCode.Text & "'"
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()


                    If Me.chkGrade.Checked = True Then
                        chG = 1
                    Else
                        chG = 0
                    End If
                    If Me.chkMitigation.Checked = True Then
                        chM = 1
                    Else
                        chM = 0
                    End If




                    ''''inserting risk event
                    Dim description As String = Me.txtEventDesc.Text
                    description = description.Replace("'", "")
                    cmdRisk.CommandText = "insert into tblRiskEvent (RiskEventID,Risk_Event_Desc,DeptCode,UnitCode,RisKClassCode,ProbOccur,Impact,RiskGrade,RiskAppetite,IsGradeAccept,IsMitiEffective,WarningSignal,CreatedBy,CreatedDate,Status) values ('" & Me.txtEventCode.Text & "', '" & (Me.txtEventDesc.Text).Replace("'", "") & "','" & cbEventDept.SelectedValue.ToString & "','" & cbEventUnit.SelectedValue.ToString & "','" & cbClassification.SelectedValue.ToString & "','" & Me.cbProbability.SelectedItem & "','" & Me.cbImpact.SelectedItem & "','" & riskgrade & "','" & (Me.txtAppetite.Text).Replace("'", "") & "','" & chG & "','" & chM & "','" & (Me.txtWarning.Text).Replace("'", "") & "','" & comments & "','" & dcreate & "','" & status & "') "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()


                    Dim conseCode As Integer = getNextConsequenceCode()


                    ''''inserting consequence
                    C = 0
                    Do While C < Me.lstConsequence.Items.Count

                        ' Dim conseCode As Integer = getNextConsequenceCode()
                        Consequence = Me.lstConsequence.Items(C).ToString
                        Consequence = Consequence.Replace("'", "")
                        cmdRisk.CommandText = "insert into tblConsequence (pkiConsequenceID,Description,fkiRiskEventID) values ('" & conseCode & "','" & Consequence & "', '" & Me.txtEventCode.Text & "') "
                        cmdRisk.CommandType = CommandType.Text
                        cmdRisk.Connection = conn
                        cmdRisk.ExecuteNonQuery()




                        Mitigation = Me.lstMitigation.Items(C).ToString
                        Mitigation = Mitigation.Replace("'", "")
                        cmdRisk.CommandText = "insert into tblMitigation (Description,fkiRiskEventID,fkiConsequenceID) values ('" & Mitigation & "', '" & Me.txtEventCode.Text & "','" & conseCode & "') "
                        cmdRisk.CommandType = CommandType.Text
                        cmdRisk.Connection = conn
                        cmdRisk.ExecuteNonQuery()
                        conseCode = conseCode + 1
                        C = C + 1

                    Loop

                    ''''updating Consequence Code
                    conseCode = conseCode - 1
                    cmdRisk.CommandText = "update AutoCodes set ConseqenceCode = '" & conseCode & "' "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()

                    ''''inserting mitigation
                    'M = 0
                    'Do While M < Me.lstMitigation.Items.Count
                    '    Mitigation = Me.lstMitigation.Items(M).ToString
                    '    Mitigation = Mitigation.Replace("'", "")
                    '    cmdRisk.CommandText = "insert into tblMitigation (Description,fkiRiskEventID) values ('" & Mitigation & "', '" & Me.txtEventCode.Text & "') "
                    '    cmdRisk.CommandType = CommandType.Text
                    '    cmdRisk.Connection = conn
                    '    cmdRisk.ExecuteNonQuery()
                    '    M = M + 1
                    'Loop

                    EventNewentry()
                    populateEvent()


                    Exit Sub
                Else


                    Exit Sub
                End If



            Else

                comments = ""
                comments = "Updated By" + " " + UName + " " + "on" + " " + dcreate

                If Me.chkGrade.Checked = True Then
                    chG = 1
                Else
                    chG = 0
                End If
                If Me.chkMitigation.Checked = True Then
                    chM = 1
                Else
                    chM = 0
                End If


                ''''inserting risk event
                Dim description As String = Me.txtEventDesc.Text
                description = description.Replace("'", "")

                cmdRisk.CommandText = "insert into tblRiskEvent (RiskEventID,Risk_Event_Desc,DeptCode,UnitCode,RisKClassCode,ProbOccur,Impact,RiskGrade,RiskAppetite,IsGradeAccept,IsMitiEffective,WarningSignal,CreatedBy,CreatedDate,Status) values ('" & Me.txtEventCode.Text & "', '" & (Me.txtEventDesc.Text).Replace("'", "") & "','" & cbEventDept.SelectedValue.ToString & "','" & cbEventUnit.SelectedValue.ToString & "','" & cbClassification.SelectedValue.ToString & "','" & Me.cbProbability.SelectedItem & "','" & Me.cbImpact.SelectedItem & "','" & riskgrade & "','" & (Me.txtAppetite.Text).Replace("'", "") & "','" & chG & "','" & chM & "','" & (Me.txtWarning.Text).Replace("'", "") & "','" & comments & "','" & dcreate & "','" & status & "') "
                cmdRisk.CommandType = CommandType.Text
                cmdRisk.Connection = conn
                cmdRisk.ExecuteNonQuery()





                Dim conseCode As Integer = getNextConsequenceCode()


                ''''inserting consequence
                Do While C < Me.lstConsequence.Items.Count

                    ' Dim conseCode As Integer = getNextConsequenceCode()
                    Consequence = Me.lstConsequence.Items(C).ToString
                    Consequence = Consequence.Replace("'", "")
                    cmdRisk.CommandText = "insert into tblConsequence (pkiConsequenceID,Description,fkiRiskEventID) values ('" & conseCode & "','" & Consequence & "', '" & Me.txtEventCode.Text & "') "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()


                    Mitigation = Me.lstMitigation.Items(C).ToString
                    Mitigation = Mitigation.Replace("'", "")
                    cmdRisk.CommandText = "insert into tblMitigation (Description,fkiRiskEventID,fkiConsequenceID) values ('" & Mitigation & "', '" & Me.txtEventCode.Text & "','" & conseCode & "') "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()
                    conseCode = conseCode + 1
                    C = C + 1

                Loop






                ''''inserting mitigation
                M = 0
                'Do While M < Me.lstMitigation.Items.Count
                '    cmdRisk.CommandText = "insert into tblMitigation (Description,fkiRiskEventID,fkiConsequenceID) values ('" & Me.lstMitigation.Items(M).ToString & "', '" & Me.txtEventCode.Text & "') "
                '    cmdRisk.CommandType = CommandType.Text
                '    cmdRisk.Connection = conn
                '    cmdRisk.ExecuteNonQuery()
                '    M = M + 1
                'Loop



                conseCode = conseCode - 1
                cmdRisk.CommandText = "update AutoCodes set EventCode = '" & rCode & "',ConseqenceCode = '" & conseCode & "'"
                cmdRisk.CommandType = CommandType.Text
                cmdRisk.Connection = conn
                cmdRisk.ExecuteNonQuery()


                EventNewentry()
                populateEvent()



            End If
            conn.Close()



        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub


    Private Sub enablecomponents()
        Me.pnlConsequence.Enabled = True
        Me.pnlMitigation.Enabled = True
        pnlCheck.Enabled = True


        txtEventDesc.Enabled = True
        cbClassification.Enabled = True


        cbProbability.Enabled = True
        cbImpact.Enabled = True
        txtRiskGrade.Enabled = True
        txtAppetite.Enabled = True
        Me.chkMitigation.Checked = True
        Me.chkGrade.Checked = True
        txtWarning.Enabled = True
        Me.txtAppetite.Enabled = True


    End Sub

    Private Sub EventNewentry()

        txtEventCode.Text = ""
        txtEventDesc.Text = ""
        cbClassification.SelectedIndex = -1
        Me.cbEventUnit.SelectedIndex = -1
        Me.cbEventDept.SelectedIndex = -1
        lstConsequence.Items.Clear()
        lstMitigation.Items.Clear()
        cbProbability.SelectedIndex = -1
        cbImpact.SelectedIndex = -1
        txtRiskGrade.Text = ""
        txtAppetite.Text = ""
        Me.chkMitigation.Checked = False
        Me.chkGrade.Checked = False
        txtWarning.Text = ""
        Me.txtAppetite.Text = ""

        Me.pnlConsequence.Enabled = False
        Me.pnlMitigation.Enabled = False
        pnlCheck.Enabled = False

        txtEventCode.Text = ""
        txtEventDesc.Enabled = False
        cbClassification.Enabled = False


        cbProbability.Enabled = False
        cbImpact.Enabled = False
        txtRiskGrade.Enabled = False
        txtAppetite.Enabled = False
        Me.chkMitigation.Checked = False
        Me.chkGrade.Checked = False
        txtWarning.Enabled = False
        Me.txtAppetite.Enabled = False

    End Sub

    Private Sub gridEvent_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridEvent.CurrentCellChanged
        Dim RiskID As String
        Dim Consequence As New ArrayList
        Dim Mitigation As New ArrayList
        Consequence.Clear()
        Mitigation.Clear()
        txtMitigation.Text = ""
        txtConsequence.Text = ""
        Dim row As Integer = gridEvent.CurrentRowIndex
        If gridEvent.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If
        RiskID = gridEvent.Item(row, 0).ToString
        Dim i As Integer = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select distinct * from tblRiskEvent where RiskEventID = '" & RiskID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            Do While i < dtUser.Rows.Count


                txtEventCode.Text = dtUser.Rows(i).Item("RiskEventID").ToString
                txtEventDesc.Text = dtUser.Rows(i).Item("Risk_Event_Desc").ToString
                Me.txtWarning.Text = dtUser.Rows(i).Item("WarningSignal").ToString
                Me.txtAppetite.Text = dtUser.Rows(i).Item("RiskAppetite").ToString
                Me.cbImpact.Text = dtUser.Rows(i).Item("Impact").ToString
                Me.cbProbability.Text = dtUser.Rows(i).Item("ProbOccur").ToString
                Me.txtRiskGrade.Text = dtUser.Rows(i).Item("RiskGrade").ToString
                Me.cbClassification.Text = getClassDesc(dtUser.Rows(i).Item("RisKClassCode").ToString)

                If dtUser.Rows(i).Item("IsGradeAccept") = True Then
                    Me.chkGrade.CheckState = CheckState.Checked
                Else
                    Me.chkGrade.CheckState = CheckState.Unchecked
                End If

                If dtUser.Rows(i).Item("IsMitiEffective") = True Then
                    Me.chkMitigation.CheckState = CheckState.Checked
                Else
                    Me.chkMitigation.CheckState = CheckState.Unchecked
                End If
                Me.cbEventDept.Text = getDeptDescription(dtUser.Rows(i).Item("DeptCode"))
                Me.cbEventUnit.Text = getUnitDescription(dtUser.Rows(i).Item("UnitCode"))



                'If dtUser.Rows(i).Item(5).Equals(DBNull.Value) Or dtUser.Rows(i).Item(5).Equals("") Then

                'Else
                '    Consequence.Add(dtUser.Rows(i).Item(5))
                'End If

                'If dtUser.Rows(i).Item(6).Equals(DBNull.Value) Or dtUser.Rows(i).Item(6).Equals("") Then

                'Else
                '    Mitigation.Add(dtUser.Rows(i).Item(6))
                'End If




                i = i + 1
            Loop

            Consequence = getConsequence(RiskID)
            Mitigation = getMitigation(RiskID)
            lstConsequence.Items.Clear()
            lstMitigation.Items.Clear()


            For i = 0 To Consequence.Count - 1
                Me.lstConsequence.Items.Add(Consequence.Item(i))
            Next

            For i = 0 To Mitigation.Count - 1
                Me.lstMitigation.Items.Add(Mitigation.Item(i))
            Next



        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub

    Function getClassDesc(ByVal ClassCode As String) As String

        Dim CDesc As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select ClassDesc from RiskClassification where ClassID = '" & ClassCode & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "RiskClassification")
            dtUser = dsUser.Tables("RiskClassification")
            CDesc = dtUser.Rows(0).Item(0).ToString
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return CDesc


    End Function

    Private Sub btnDCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDCancel.Click
        Me.txtDeptCode.Text = ""
        Me.txtDeptDesc.Text = ""
    End Sub

    Private Sub btnUCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUCancel.Click
        Me.txtUnitCode.Text = ""
        Me.txtUnitDesc.Text = ""
    End Sub

    Private Function getMitigation(ByVal RiskCode As String) As ArrayList

        Dim Mitigation As New ArrayList
        Mitigation.Clear()
        Dim conn As New SqlClient.SqlConnection
        Dim i As Integer = 0
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select description from tblMitigation where fkiRiskEventID = '" & RiskCode & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblMitigation")
            dtUser = dsUser.Tables("tblMitigation")

            Do While i < dtUser.Rows.Count
                Mitigation.Add(dtUser.Rows(i).Item("description"))
                i = i + 1
            Loop


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try

        Return Mitigation


    End Function


    Private Function getConsequence(ByVal RiskCode As String) As ArrayList

        Dim Consequence As New ArrayList
        Consequence.Clear()
        Dim conn As New SqlClient.SqlConnection
        Dim i As Integer = 0
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select description from tblConsequence where fkiRiskEventID = '" & RiskCode & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblConsequence")
            dtUser = dsUser.Tables("tblConsequence")

            Do While i < dtUser.Rows.Count
                Consequence.Add(dtUser.Rows(i).Item("description"))
                i = i + 1
            Loop


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try

        Return Consequence


    End Function

    Private Function getNextConsequenceCode() As Integer

        Dim Consequence As New ArrayList
        Consequence.Clear()
        Dim conn As New SqlClient.SqlConnection
        Dim code As Integer = 0
        Dim i As Integer = 0
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select isnull(ConseqenceCode,0) as ConseqenceCode from AutoCodes "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "AutoCodes")
            dtUser = dsUser.Tables("AutoCodes")

            code = 1 + dtUser.Rows(0).Item("ConseqenceCode")
            ' rCode = code
            'If i.ToString.Length = 1 Then
            '    code = "00" + i.ToString
            'ElseIf i.ToString.Length = 2 Then
            '    code = "0" + i.ToString
            'Else
            '    code = i.ToString
            'End If
            '  code = Me.cbEventUnit.SelectedValue + code

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return code




    End Function
    Private Function getNextRiskCode() As String

        Dim Consequence As New ArrayList
        Consequence.Clear()
        Dim conn As New SqlClient.SqlConnection
        Dim code As String = ""
        Dim i As Integer = 0
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select EventCode from AutoCodes "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "AutoCodes")
            dtUser = dsUser.Tables("AutoCodes")

            i = 1 + dtUser.Rows(0).Item("EventCode")
            rCode = i
            If i.ToString.Length = 1 Then
                code = "00" + i.ToString
            ElseIf i.ToString.Length = 2 Then
                code = "0" + i.ToString
            Else
                code = i.ToString
            End If
            code = Me.cbEventUnit.SelectedValue + code

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return code




    End Function


    Private Sub cbClassification_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbClassification.SelectedIndexChanged

    End Sub

    Private Sub cbEventDept_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEventDept.SelectedIndexChanged
        popUnit()
    End Sub

    Private Sub gridEvent_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridEvent.Navigate

    End Sub

    Private Sub cbEventUnit_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEventUnit.LostFocus

        If Me.txtEventCode.Text = "" Then

            If MsgBox("Accept Risk ID..." + " " + getNextRiskCode(), MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                Me.txtEventCode.Text = getNextRiskCode()
                enablecomponents()
            Else
                Exit Sub
            End If

        Else
            enablecomponents()

        End If
    End Sub

    Private Sub cbEventUnit_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEventUnit.SelectedIndexChanged

    End Sub

    Private Sub btnECancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnECancel.Click
        EventNewentry()
    End Sub

    Private Sub btnDActivate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDActivate.Click
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdRisk As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable


        cmdRisk.CommandText = "update tblRiskEvent set Status = '0' where RiskEventID = '" & Me.txtEventCode.Text & "'"
        cmdRisk.CommandType = CommandType.Text
        cmdRisk.Connection = conn
        cmdRisk.ExecuteNonQuery()

        MsgBox("Risk Event De-activated Successfully...", MsgBoxStyle.Information)
        populateEvent()
    End Sub


    Private Sub populateRiskEvent()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' Me.cbEventDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT RiskEventID, Risk_Event_Desc FROM tblRiskEvent order by Risk_Event_Desc"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")




            For i = 0 To dtUser.Rows.Count - 1

                cbRiskEventCode.Items.Add(dtUser.Rows(i).Item("RiskEventID"))
                cbRiskEventCode2.Items.Add(dtUser.Rows(i).Item("RiskEventID"))

            Next




            'For i = 0 To dtUser.Rows.Count - 1
            '    Me.cbRiskEventCode.DataSource = dtUser
            '    Me.cbRiskEventCode.DisplayMember = "RiskEventID"
            '    Me.cbRiskEventCode.ValueMember = "Risk_Event_Desc"
            '    '    cbRiskEventCode.SelectedIndex = -1

            'Next
        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub cbRiskEventCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbRiskEventCode.LostFocus
        'Me.txtRiskEventDescription.Text = ""
        'Me.txtRiskEventDescription.Text = cbRiskEventCode.SelectedValue
    End Sub


    Private Sub cbRiskEventCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbRiskEventCode.SelectedIndexChanged
        Me.txtRiskEventDescription.Text = ""


        'txtMitigation.Text = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT  Risk_Event_Desc FROM tblRiskEvent where RiskEventID ='" & Me.cbRiskEventCode.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            If dtUser.Rows.Count > 0 Then
                txtRiskEventDescription.Text = dtUser.Rows(0).Item("Risk_Event_Desc").ToString

            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()




    End Sub




    Private Sub btnRDSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRDSave.Click
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdRisk As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        'Dim comments As String
        Dim dcreate As Date
        ' Dim C As Integer, M As Integer
        ' Dim j As Integer, Mitigation As String, Consequence As String
        ' Dim chG As Integer, chM As Integer, status As Integer = 1
        dcreate = Date.Now

        Dim eventCode As String = getNextDescriptionCode()

        cmdRisk.CommandText = "insert into tblRiskDescription (RiskDesciptionID,RiskDesciption,fkiRiskEventID,CreatedDate,CreatedBy) values ('" & eventCode & "', '" & (Me.txtRiskDescription.Text).Replace("'", "") & "','" & cbRiskEventCode.Text & "','" & dcreate & "','" & UName & "') "
        cmdRisk.CommandType = CommandType.Text
        cmdRisk.Connection = conn
        cmdRisk.ExecuteNonQuery()



        cmdRisk.CommandText = "update AutoCodes set  DescriptionCode = '" & rCode & "'"
        cmdRisk.CommandType = CommandType.Text
        cmdRisk.Connection = conn
        cmdRisk.ExecuteNonQuery()

        MsgBox("Risk Description Added Successfully", , "Risk Management System")
        eventDescription()

        conn.Close()


    End Sub
    Private Sub eventDescription()
        cbRiskEventCode.SelectedIndex = -1
        Me.txtRiskEventDescription.Text = ""
        txtRiskDescription.Text = ""
    End Sub

    Private Function getNextDescriptionCode() As String

        Dim Consequence As New ArrayList
        Consequence.Clear()
        Dim conn As New SqlClient.SqlConnection
        Dim code As String = ""
        Dim i As Integer = 0
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select isnull(DescriptionCode,0) as DescriptionCode from AutoCodes "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "AutoCodes")
            dtUser = dsUser.Tables("AutoCodes")

            i = 1 + dtUser.Rows(0).Item("DescriptionCode")
            rCode = i
            If i.ToString.Length = 1 Then
                code = "00" + i.ToString
            ElseIf i.ToString.Length = 2 Then
                code = "0" + i.ToString
            Else
                code = i.ToString
            End If

            'code = Me.cbEventUnit.SelectedValue + code

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        Return code

    End Function



    Private Sub rdAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdAll.Click

        Me.rdAll.Checked = True
        Me.rdEvent.Checked = False
        Label21.Enabled = False
        Me.cbRiskEventCode2.Enabled = False

    End Sub



    Private Sub rdEvent_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdEvent.Click
        Me.rdAll.Checked = False
        Me.rdEvent.Checked = True
        Label21.Enabled = True
        Me.cbRiskEventCode2.Enabled = True
    End Sub




    Private Sub btnShowDescription_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowDescription.Click

        Try

            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string_risk
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand


            If Me.rdAll.Checked = True Then

                sql = "select RiskDesciptionID,RiskDesciption from tblRiskDescription"
            ElseIf Me.rdEvent.Checked = True Then
                sql = "select RiskDesciptionID,RiskDesciption from tblRiskDescription where fkiRiskEventID = '" & Me.cbRiskEventCode2.Text & "'"
            End If


            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskDescription")
            dtUser = dsUser.Tables("tblRiskDescription")
            gridRiskDescription.SetDataBinding(dsUser, "tblRiskDescription")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblRiskDescription"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "RiskDesciptionID"
                .HeaderText = "Risk Description Code"
                .Width = "50"
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol1
                .MappingName = "RiskDesciption"
                .HeaderText = "Risk Description"
                .Width = "200"
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridRiskDescription.TableStyles.Count <= 0 Then
                gridRiskDescription.TableStyles.Add(aGridTableStyle)
            Else
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub txtRiskDescription_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRiskDescription.LostFocus

        txtRiskDescription.Text = UCase(txtRiskDescription.Text)

    End Sub

    Private Sub txtRiskDescription_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRiskDescription.TextChanged

    End Sub

    Private Sub txtEventDesc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEventDesc.LostFocus
        txtEventDesc.Text = UCase(txtEventDesc.Text)
    End Sub

    Private Sub txtEventDesc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEventDesc.TextChanged

    End Sub

    Private Sub txtWarning_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtWarning.LostFocus
        txtWarning.Text = UCase(txtWarning.Text)
    End Sub



    Private Sub txtAppetite_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAppetite.TextChanged
        txtAppetite.Text = UCase(txtAppetite.Text)
    End Sub

    Private Sub txtClassCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClassCode.LostFocus
        txtClassCode.Text = UCase(txtClassCode.Text)
    End Sub

    Private Sub txtClassDesc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClassDesc.LostFocus
        txtClassDesc.Text = UCase(txtClassDesc.Text)
    End Sub




    Private Sub txtDeptCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDeptCode.LostFocus
        txtDeptCode.Text = UCase(txtDeptCode.Text)
    End Sub

    Private Sub txtDeptCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDeptCode.TextChanged

    End Sub

    Private Sub txtDeptDesc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDeptDesc.LostFocus
        txtDeptDesc.Text = UCase(txtDeptDesc.Text)
    End Sub



    Private Sub txtUnitCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUnitCode.LostFocus
        txtUnitCode.Text = UCase(txtUnitCode.Text)
    End Sub


    Private Sub txtUnitDesc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUnitDesc.LostFocus
        txtUnitDesc.Text = UCase(txtUnitDesc.Text)
    End Sub



    Private Sub btnDeptSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeptSave.MouseHover
        Me.ToolTip1.SetToolTip(btnDeptSave, "Save")
    End Sub

    Private Sub btnDCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnDCancel, "Cancel")
    End Sub

    Private Sub btnUnitSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUnitSave.MouseHover
        Me.ToolTip1.SetToolTip(btnUnitSave, "Save")
    End Sub

    Private Sub btnUCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnUCancel, "Cancel")
    End Sub

    Private Sub btnClassSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClassSave.MouseHover

        Me.ToolTip1.SetToolTip(btnClassSave, "Save")

    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub

    Private Sub btnCRemove_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCRemove.MouseHover
        Me.ToolTip1.SetToolTip(btnCRemove, "Remove")
    End Sub

    Private Sub btnCAdd_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCAdd.MouseHover
        Me.ToolTip1.SetToolTip(btnCAdd, "Add")
    End Sub

    Private Sub btnthreshSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnthreshSave.Click
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        Dim cmdRisk As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim dcreate As Date
        Dim cmdUser As New SqlClient.SqlCommand
        Dim Sql As String
        dcreate = Date.Now
        conn.Open()
        If Me.cbInvestmenType.Text = "" Then


        Else
            cmdRisk.CommandText = "insert into tblthreshold (AssetCode,Percentage) values ('" & cbInvestmenType.SelectedValue & "', '" & CInt(Me.txtPercentage.Text) & "') "
            cmdRisk.CommandType = CommandType.Text
            cmdRisk.Connection = conn
            cmdRisk.ExecuteNonQuery()
            cbInvestmenType.SelectedIndex = -1
            txtPercentage.Text = 0
        End If








        cmdUser = conn.CreateCommand
        Sql = "select * from Preference"
        cmdUser.CommandText = Sql
        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "Preference")
        dtUser = dsUser.Tables("Preference")

        If dtUser.Rows.Count = 0 Then

            cmdRisk.CommandText = "insert into Preference (AllowableLodgmentAge,AllowableExcessUpload) values ('" & txtLodgmentAge.Text & "', '" & CDbl(txtExcessAmount.Text) & "') "
            cmdRisk.CommandType = CommandType.Text
            cmdRisk.Connection = conn
            cmdRisk.ExecuteNonQuery()

        Else

            cmdRisk.CommandText = " update Preference set AllowableLodgmentAge = '" & txtLodgmentAge.Text & "',AllowableExcessUpload= '" & CDbl(txtExcessAmount.Text) & "'"
            cmdRisk.CommandType = CommandType.Text
            cmdRisk.Connection = conn
            cmdRisk.ExecuteNonQuery()


        End If




        conn.Close()


        popThreshold()
        popPreference()

    End Sub


    Private Sub popThreshold()

        Try

            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneytor_INV;User ID=ibs;Pwd=vaug"
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand



            sql = "select (select InvestmentType from InvestmentType where id_InvestmentType = AssetCode) as AssetType,Percentage from RiskCo.dbo.tblthreshold"



            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblthreshold")
            dtUser = dsUser.Tables("tblthreshold")
            gridthreshold.SetDataBinding(dsUser, "tblthreshold")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblthreshold"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "AssetType"
                .HeaderText = "Asset Description"
                .Width = "300"
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol1
                .MappingName = "Percentage"
                .HeaderText = "Percentage Limit (%)"
                .Width = "200"
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridthreshold.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridthreshold.TableStyles.Add(aGridTableStyle)
            Else
            End If


            Dim i As Integer = 0, tPercent As Integer
            Do While i < dtUser.Rows.Count
                tPercent = tPercent + dtUser.Rows(i).Item(1)
                i = i + 1
            Loop
            Me.txtTotalLimit.Text = tPercent & " " & "%"

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
End Class