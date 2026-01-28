Public Class frmActivityEntry
    Private Sub populate()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dttUser As New DataTable
        Me.cbEventCode.Items.Clear()
        Try
            cmdUser = conn.CreateCommand

            If riskClasslevel = 0 Then

                cmdUser.CommandText = "SELECT RiskEventID, Risk_Event_Desc FROM tblRiskEvent where deptcode = '" & UDept & "' order by RiskEventID"
            Else
                cmdUser.CommandText = "SELECT RiskEventID, Risk_Event_Desc FROM tblRiskEvent order by RiskEventID"
            End If
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dttUser = dsUser.Tables("tblRiskEvent")





            For i = 0 To dttUser.Rows.Count - 1

                cbEventCode.Items.Add(dttUser.Rows(i).Item("RiskEventID"))
                'cbEventCode.DataSource = dttUser
                'cbEventCode.DisplayMember = "RiskEventID"
                'cbEventCode.ValueMember = "Risk_Event_Desc"
                'Me.cbEventCode.SelectedIndex = -1

                'Me.txtEventDesc.Text = ""
                'txtWarning.Text = ""
            Next


        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub frmActivityEntry_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        populate()
        If Me.lblActID.Text = "." Or Me.lblActID.Text = "" Then
            Exit Sub
        Else
            getAcitvity(CInt(Me.lblActID.Text))
        End If
    End Sub

    Private Sub cbEventCode_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEventCode.Click

       

    End Sub

    Private Sub cbEventCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEventCode.SelectedIndexChanged
        txtMitigation.Text = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct Risk_Event_Desc,WarningSignal FROM tblRiskEvent where RiskEventID ='" & Me.cbEventCode.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            If dtUser.Rows.Count > 0 Then
                txtEventDesc.Text = dtUser.Rows(0).Item("Risk_Event_Desc").ToString
                txtWarning.Text = dtUser.Rows(0).Item("WarningSignal").ToString
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub cbEventCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEventCode.TextChanged
        txtMitigation.Text = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct Risk_Event_Desc,WarningSignal FROM tblRiskEvent where RiskEventID ='" & Me.cbEventCode.SelectedValue & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            If dtUser.Rows.Count > 0 Then
                txtEventDesc.Text = dtUser.Rows(0).Item("Risk_Event_Desc").ToString
                txtWarning.Text = dtUser.Rows(0).Item("WarningSignal").ToString
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub btnMAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMAdd.Click



        If txtMitigation.Text = "" Then
            Exit Sub
        Else
            Me.lstMitigation.Items.Add((LTrim(RTrim(Me.txtMitigation.Text))).Replace("'", ""))
            Me.txtMitigation.Text = ""
        End If
    End Sub
    Private Sub btnMRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMRemove.Click
        Me.lstMitigation.Items.Remove(lstMitigation.SelectedItem)
    End Sub

    Private Sub lstMitigation_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstMitigation.SelectedIndexChanged
        Me.txtMitigation.Text = ""
        Me.txtMitigation.Text = lstMitigation.SelectedItem
    End Sub
   
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdRisk As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim comments As String
        Dim dcreate As Date
        Dim M As Integer
        Dim j As Integer, Mitigation As String
        Dim chM As Integer, status As Integer = 1
        dcreate = Date.Now
        lblActID.Text = "0"
        Try
            If lblActID.Text = "" Then

                'iCode = getCode()
                RCode = getCode()
            Else
                RCode = CInt(lblActID.Text)
            End If
            If cbEventCode.Text = "" Or Me.txtEventDesc.Text = "" Or txtActDescription.Text = "" Then
                MsgBox(" Please Enter Neccesary Information...", , "Risk Management System")
                Exit Sub
            End If
            cmdRisk = conn.CreateCommand
            cmdRisk.CommandText = "select * from tblRiskActivity where ActivityID = '" & RCode & "' "
            daUser.SelectCommand = cmdRisk
            daUser.Fill(dsUser, "tblRiskActivity")
            dtUser = dsUser.Tables("tblRiskActivity")
            If dtUser.Rows.Count > 0 Then
                comments = dtUser.Rows(0).Item("CapturedBy").ToString
                comments = comments + " " + "Modified by" + " " + UName + " " + "on" + " " + dcreate
                If MsgBox("Overwrite Existing Record...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                    cmdRisk.CommandText = "delete from tblRiskActivity where ActivityID = '" & RCode & "' "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()



                    Mitigation = Me.lstMitigation.Items(j)
                    Mitigation = Mitigation.Replace("'", "")
                    Dim description As String = Me.txtEventDesc.Text
                    description = description.Replace("'", "")




                    If chkMitigationYes.Checked = True Then
                        chM = 1
                    ElseIf chkMitigationYes.Checked = False Then
                        chM = 0
                    Else
                    End If


                    'Mitigation.Replace("'", "")

                    cmdRisk.CommandText = "insert into tblRiskActivity (ActivityID,RiskDate,fkiRiskEventID,Risk_Activity_desc,IsMitiEffective,Early_Warning,Comments,CapturedDate,CapturedBy,Status,ActStatus,DeptID) values ('" & RCode & "', '" & txtdate.Value & "','" & Me.cbEventCode.Text & "','" & (txtActDescription.Text).Replace("'", "") & "','" & chM & "','" & txtWarning.Text & "','" & (txtComment.Text).Replace("'", "") & "','" & dcreate & "','" & UName & "','P','1','" & UDept & "') "

                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()



                    M = 0
                    Do While M < Me.lstMitigation.Items.Count
                        Mitigation = Me.lstMitigation.Items(M).ToString
                        Mitigation = Mitigation.Replace("'", "")
                        cmdRisk.CommandText = "insert into tblActMitigation (Description,fkiActivityID) values ('" & Mitigation & "', '" & RCode & "') "
                        cmdRisk.CommandType = CommandType.Text
                        cmdRisk.Connection = conn
                        cmdRisk.ExecuteNonQuery()
                        M = M + 1
                    Loop

                    Me.Close()


                    Exit Sub
                Else
                    Exit Sub
                End If
            Else
                comments = ""
                comments = "Updated By" + " " + UName + " " + "on" + " " + dcreate


                Dim description As String = Me.txtEventDesc.Text
                description = description.Replace("'", "")
                RCode = getCode()

                cmdRisk.CommandText = "insert into tblRiskActivity (ActivityID,RiskDate,fkiRiskEventID,Risk_Activity_desc,IsMitiEffective,Early_Warning,Comments,CapturedDate,CapturedBy,Status,ActStatus,DeptID) values ('" & RCode & "', '" & txtdate.Value & "','" & Me.cbEventCode.Text & "','" & txtActDescription.Text & "','" & chM & "','" & txtWarning.Text & "','" & txtComment.Text & "','" & dcreate & "','" & UName & "','P','1','" & UDept & "') "

                cmdRisk.CommandType = CommandType.Text
                cmdRisk.Connection = conn
                cmdRisk.ExecuteNonQuery()



                M = 0
                Do While M < Me.lstMitigation.Items.Count
                    Mitigation = Me.lstMitigation.Items(M).ToString
                    Mitigation = Mitigation.Replace("'", "")
                    cmdRisk.CommandText = "insert into tblActMitigation (Description,fkiActivityID) values ('" & Mitigation & "', '" & RCode & "') "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()
                    M = M + 1
                Loop


                cmdRisk.CommandText = "update AutoCodes set ActivityCode = '" & RCode & "' "
                cmdRisk.CommandType = CommandType.Text
                cmdRisk.Connection = conn
                cmdRisk.ExecuteNonQuery()
                Me.Close()

            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Public Sub getAcitvity(ByVal RiskActID As Integer)


        Dim conn As New SqlClient.SqlConnection
        Dim i As Integer
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim Mitigation As New ArrayList

        ' Me.btnSave.Enabled = status
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select  * from tblRiskActivity where ActivityID = '" & RiskActID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskActivity")
            dtUser = dsUser.Tables("tblRiskActivity")
            Do While i < dtUser.Rows.Count
                cbEventCode.Text = dtUser.Rows(i).Item("fkiRiskEventID").ToString
                txtActDescription.Text = dtUser.Rows(i).Item("Risk_Activity_desc").ToString
                txtdate.Value = CDate(dtUser.Rows(i).Item("RiskDate"))


                ' MsgBox("" + dtUser.Rows(i).Item("IsMitiEffective").ToString)


                If dtUser.Rows(i).Item("IsMitiEffective") = True Then
                    chkMitigationYes.Checked = True
                    chkMitigationNo.Checked = False
                ElseIf dtUser.Rows(i).Item("IsMitiEffective") = False Then
                    chkMitigationYes.Checked = False
                    chkMitigationNo.Checked = True
                End If
                Me.txtComment.Text = dtUser.Rows(i).Item("Comments").ToString


                'Mitigation.Add(dtUser.Rows(i).Item(5))
                i = i + 1
            Loop

            Mitigation = getMitigation(RiskActID)
            lstMitigation.Items.Clear()


            For i = 0 To Mitigation.Count - 1
                Me.lstMitigation.Items.Add(Mitigation.Item(i))
            Next

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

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
            cmdUser.CommandText = "select description from tblActMitigation where fkiActivityID = '" & RiskCode & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblActMitigation")
            dtUser = dsUser.Tables("tblActMitigation")

            Do While i < dtUser.Rows.Count
                Mitigation.Add(dtUser.Rows(i).Item("description"))
                i = i + 1
            Loop


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try

        Return Mitigation


    End Function
    Function getCode() As Integer

        Dim conn As New SqlClient.SqlConnection
        Dim ID As Integer
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select ActivityCode from AutoCodes"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "AutoCodes")
            dtUser = dsUser.Tables("AutoCodes")
            If dtUser.Rows.Count > 0 Then
                ID = dtUser.Rows(0).Item(0) + 1
                Return ID
            Else
                Return ID = 1
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Function




    Private Sub chkMitigationYes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMitigationYes.CheckedChanged

    End Sub

    Private Sub chkMitigationYes_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkMitigationYes.Click
        Me.chkMitigationYes.Checked = True
        Me.chkMitigationNo.Checked = False
    End Sub

    Private Sub chkMitigationNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMitigationNo.CheckedChanged

    End Sub

    Private Sub chkMitigationNo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkMitigationNo.Click
        Me.chkMitigationYes.Checked = False
        Me.chkMitigationNo.Checked = True
    End Sub
End Class