Public Class frmActivityEntry
    Private Sub populate()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbEventCode.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct RiskID, RiskDesc FROM RiskEvent order by RiskID"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "RiskEvent")
            dtUser = dsUser.Tables("RiskEvent")
            For i = 0 To dtUser.Rows.Count - 1
                cbEventCode.DataSource = dtUser
                cbEventCode.DisplayMember = "RiskID"
                cbEventCode.ValueMember = "RiskDesc"
                Me.cbEventCode.SelectedIndex = -1

                Me.txtEventDesc.Text = ""
                txtWarning.Text = ""
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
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

    End Sub
    Private Sub cbEventCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEventCode.TextChanged
        txtMitigation.Text = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct RiskDesc,WarningSignal FROM RiskEvent where RiskID ='" & Me.cbEventCode.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "RiskEvent")
            dtUser = dsUser.Tables("RiskEvent")
            If dtUser.Rows.Count > 0 Then
                txtEventDesc.Text = dtUser.Rows(0).Item(0).ToString
                txtWarning.Text = dtUser.Rows(0).Item(1).ToString
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub btnMAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If txtMitigation.Text = "" Then
            Exit Sub
        Else
            Me.lstMitigation.Items.Add(LTrim(RTrim(Me.txtMitigation.Text)))
            Me.txtMitigation.Text = ""
        End If
    End Sub
    Private Sub btnMRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.lstMitigation.Items.Remove(lstMitigation.SelectedItem)
    End Sub

    Private Sub lstMitigation_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.txtMitigation.Text = ""
        Me.txtMitigation.Text = lstMitigation.SelectedItem
    End Sub
   
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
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
            cmdRisk.CommandText = "select * from RiskActivity where RiskActID = '" & RCode & "' "
            daUser.SelectCommand = cmdRisk
            daUser.Fill(dsUser, "RiskActivity")
            dtUser = dsUser.Tables("RiskActivity")
            If dtUser.Rows.Count > 0 Then
                comments = dtUser.Rows(0).Item(8).ToString
                comments = comments + " " + "Modified by" + " " + UName + " " + "on" + " " + dcreate
                If MsgBox("Overwrite Existing Record...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    cmdRisk.CommandText = "delete from RiskActivity where RiskActID = '" & RCode & "' "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()
                    M = Me.lstMitigation.Items.Count
                    If chkMitigationYes.Checked = True Then
                        chM = 1
                    ElseIf chkMitigationNo.Checked = True Then
                        chM = 0
                    End If
                    Do While j < M
                        Mitigation = Me.lstMitigation.Items(j)
                        Mitigation = Mitigation.Replace("'", "")
                        Dim description As String = Me.txtEventDesc.Text
                        description = description.Replace("'", "")
                        RCode = getCode()
                        cmdRisk.CommandText = "insert into RiskActivity (RiskActID,RiskDate,RiskID,Risk_Activity_desc,Mitigation_Action,Mitigating_Effective,Early_Warning,Comments,CapturedDate,CapturedBy,Status,ActStatus,DeptID) values ('" & RCode & "', '" & txtdate.Value & "','" & Me.cbEventCode.Text & "','" & txtActDescription.Text & "','" & Mitigation & "','" & chM & "','" & txtWarning.Text & "','" & txtComment.Text & "','" & dcreate & "','" & UName & "','P','1','" & UDept & "') "

                        cmdRisk.CommandType = CommandType.Text
                        cmdRisk.Connection = conn
                        cmdRisk.ExecuteNonQuery()
                        j = j + 1
                    Loop
                    Me.Close()
                    Exit Sub
                Else
                    Exit Sub
                End If
            Else
                comments = ""
                comments = "Updated By" + " " + UName + " " + "on" + " " + dcreate

                M = Me.lstMitigation.Items.Count
                If chkMitigationYes.Checked = True Then
                    chM = 1
                ElseIf chkMitigationNo.Checked = True Then
                    chM = 0
                End If
                Do While j < M
                    Mitigation = Me.lstMitigation.Items(j)
                    Mitigation = Mitigation.Replace("'", "")
                    Dim description As String = Me.txtEventDesc.Text
                    description = description.Replace("'", "")
                    RCode = getCode()
                    cmdRisk.CommandText = "insert into RiskActivity (RiskActID,RiskDate,RiskID,Risk_Activity_desc,Mitigation_Action,Mitigating_Effective,Early_Warning,Comments,CapturedDate,CapturedBy,Status,ActStatus,DeptID) values ('" & RCode & "', '" & txtdate.Value & "','" & Me.cbEventCode.Text & "','" & txtActDescription.Text & "','" & Mitigation & "','" & chM & "','" & txtWarning.Text & "','" & txtComment.Text & "','" & dcreate & "','" & UName & "','P','1','" & UDept & "') "


                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()
                    j = j + 1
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
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim Mitigation As New ArrayList
        Mitigation.Clear()
        ' Me.btnSave.Enabled = status
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select distinct * from RiskActivity where RiskActID = '" & RiskActID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "RiskActivity")
            dtUser = dsUser.Tables("RiskActivity")
            Do While i < dtUser.Rows.Count
                cbEventCode.Text = dtUser.Rows(i).Item(2).ToString
                txtActDescription.Text = dtUser.Rows(i).Item(3).ToString
                txtdate.Value = CDate(dtUser.Rows(i).Item(1))

                If dtUser.Rows(i).Item(6) = True Then
                    chkMitigationYes.Checked = True
                    chkMitigationNo.Checked = False
                ElseIf dtUser.Rows(i).Item(6) = False Then
                    chkMitigationYes.Checked = False
                    chkMitigationNo.Checked = True
                End If
                Me.txtComment.Text = dtUser.Rows(i).Item(8).ToString
                Mitigation.Add(dtUser.Rows(i).Item(5))
                i = i + 1
            Loop
            lstMitigation.Items.Clear()
            i = 0


            Do While i < Mitigation.Count
                If Mitigation.Item(i) = vbNullString Then
                Else
                    lstMitigation.Items.Add(Mitigation.Item(i))
                End If
                i = i + 1
            Loop


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub
    Function getCode() As Integer

        Dim conn As New SqlClient.SqlConnection
        Dim ID As Integer
        conn.ConnectionString = cont_string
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