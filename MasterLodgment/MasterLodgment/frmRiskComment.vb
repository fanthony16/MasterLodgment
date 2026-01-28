Public Class frmRiskComment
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
            cmdUser.CommandText = "select isnull(CommentCode,0) as CommentCode from AutoCodes"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "AutoCodes")
            dtUser = dsUser.Tables("AutoCodes")
            If dtUser.Rows.Count > 0 Then
                ID = dtUser.Rows(0).Item("CommentCode") + 1
                Return ID
            Else
                Return ID = 1
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Function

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

        Try
            If lblActID.Text = "" Then

                'iCode = getCode()
                RCode = getCode()
            Else
                RCode = CInt(lblActID.Text)
            End If


            If txtComment.Text = "" Or Me.txtActDescription.Text = "" Or txtRiskDescription.Text = "" Then
                MsgBox(" Please Enter Neccesary Information...", , "Risk Management System")
                Exit Sub
            End If

            cmdRisk = conn.CreateCommand
            cmdRisk.CommandText = "select * from tblRiskComment where CommentID = '" & RCode & "' "
            daUser.SelectCommand = cmdRisk
            daUser.Fill(dsUser, "tblRiskComment")
            dtUser = dsUser.Tables("tblRiskComment")
            If dtUser.Rows.Count > 0 Then
                comments = dtUser.Rows(0).Item("CreatedBy").ToString
                comments = comments + " " + "Modified by" + " " + UName + " " + "on" + " " + dcreate
                If MsgBox("Overwrite Existing Record...", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                    cmdRisk.CommandText = "delete from tblRiskComment where CommentID = '" & RCode & "' "
                    cmdRisk.CommandType = CommandType.Text
                    cmdRisk.Connection = conn
                    cmdRisk.ExecuteNonQuery()

                Else
                    Exit Sub
                End If

                cmdRisk.CommandText = "insert into tblRiskComment (CommentID,fkiRiskDesciptionID,fkiRiskEventID,Comments,RiskDate,CreatedDate,CreatedBy,CreatedDept,Status,ActStatus) values ('" & RCode & "', '" & cbRiskDescription.Text & "','" & cbEventCode.Text & "','" & (txtComment.Text).Replace("'", "") & "','" & txtdate.Value & "','" & DateTime.Parse(dcreate).ToString("yyyy-MM-dd") & "','" & comments & "','" & UDept & "','P','1') "



                cmdRisk.CommandType = CommandType.Text
                cmdRisk.Connection = conn
                cmdRisk.ExecuteNonQuery()

                Me.Close()


                Exit Sub
            Else

                comments = ""
                comments = "Updated By" + " " + UName + " " + "on" + " " + dcreate


                Dim description As String = Me.txtRiskDescription.Text
                description = description.Replace("'", "")
                '   RCode = getCode()

                cmdRisk.CommandText = "insert into tblRiskComment (CommentID,fkiRiskDesciptionID,fkiRiskEventID,Comments,RiskDate,CreatedDate,CreatedBy,CreatedDept,Status,ActStatus) values ('" & RCode & "', '" & cbRiskDescription.Text & "','" & cbEventCode.Text & "','" & (txtComment.Text).Replace("'", "") & "','" & DateTime.Parse(txtdate.Value).ToString("yyyy-MM-dd") & "','" & DateTime.Parse(dcreate).ToString("yyyy-MM-dd") & "','" & comments & "','" & UDept & "','P','1') "



                cmdRisk.CommandType = CommandType.Text
                cmdRisk.Connection = conn
                cmdRisk.ExecuteNonQuery()

                cmdRisk.CommandText = "update AutoCodes set CommentCode = '" & RCode & "' "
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
    Public Sub getAcitvity(ByVal CommentID As Integer)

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
            cmdUser.CommandText = "select  * from tblRiskComment where CommentID = '" & CommentID & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskComment")
            dtUser = dsUser.Tables("tblRiskComment")
            Do While i < dtUser.Rows.Count
                cbEventCode.Text = dtUser.Rows(i).Item("fkiRiskEventID").ToString
                Me.cbRiskDescription.Text = dtUser.Rows(i).Item("fkiRiskDesciptionID").ToString
                txtdate.Value = CDate(dtUser.Rows(i).Item("RiskDate"))




                ' MsgBox("" + dtUser.Rows(i).Item("IsMitiEffective").ToString)


                'If dtUser.Rows(i).Item("IsMitiEffective") = True Then
                '    chkMitigationYes.Checked = True
                '    chkMitigationNo.Checked = False
                'ElseIf dtUser.Rows(i).Item("IsMitiEffective") = False Then
                '    chkMitigationYes.Checked = False
                '    chkMitigationNo.Checked = True
                'End If
                Me.txtComment.Text = dtUser.Rows(i).Item("Comments").ToString


                'Mitigation.Add(dtUser.Rows(i).Item(5))
                i = i + 1
            Loop

            'Mitigation = getMitigation(RiskActID)
            'lstMitigation.Items.Clear()


            'For i = 0 To Mitigation.Count - 1
            '    Me.lstMitigation.Items.Add(Mitigation.Item(i))
            'Next

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub


    Private Sub frmRiskComment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        populateRiskEvent()


        If Me.lblActID.Text = "." Or Me.lblActID.Text = "" Then
            Exit Sub
        Else
            getAcitvity(CInt(Me.lblActID.Text))
        End If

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

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT RiskEventID, Risk_Event_Desc FROM tblRiskEvent order by RiskEventID"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            For i = 0 To dtUser.Rows.Count - 1
                cbEventCode.Items.Add(dtUser.Rows(i).Item("RiskEventID"))

            Next
            
        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub


    Private Sub populateRiskDescription()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cbRiskDescription.Items.Clear()
            cbRiskDescription.Text = ""
            txtRiskDescription.Text = ""
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT RiskDesciptionID, RiskDesciption FROM tblRiskDescription where fkiRiskEventID = '" & cbEventCode.Text & "' order by RiskDesciption"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskDescription")
            dtUser = dsUser.Tables("tblRiskDescription")

            For i = 0 To dtUser.Rows.Count - 1

                cbRiskDescription.Items.Add(dtUser.Rows(i).Item("RiskDesciptionID"))

            Next

        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub cbEventCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEventCode.SelectedIndexChanged


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT  Risk_Event_Desc FROM tblRiskEvent where RiskEventID ='" & Me.cbEventCode.Text & "' order by Risk_Event_Desc"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            If dtUser.Rows.Count > 0 Then

                txtActDescription.Text = dtUser.Rows(0).Item("Risk_Event_Desc").ToString

            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
        populateRiskDescription()


    End Sub

    Private Sub cbRiskDescription_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbRiskDescription.SelectedIndexChanged


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT  RiskDesciption FROM tblRiskDescription where RiskDesciptionID ='" & Me.cbRiskDescription.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskDescription")
            dtUser = dsUser.Tables("tblRiskDescription")
            If dtUser.Rows.Count > 0 Then

                txtRiskDescription.Text = dtUser.Rows(0).Item("RiskDesciption").ToString

            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub cbEventCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbEventCode.TextChanged


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Risk_Event_Desc FROM tblRiskEvent where RiskEventID ='" & Me.cbEventCode.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskEvent")
            dtUser = dsUser.Tables("tblRiskEvent")
            If dtUser.Rows.Count > 0 Then
                txtActDescription.Text = dtUser.Rows(0).Item("Risk_Event_Desc").ToString
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub

    Private Sub cbRiskDescription_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbRiskDescription.TextChanged


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT RiskDesciption FROM tblRiskDescription where RiskDesciptionID ='" & Me.cbRiskDescription.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblRiskDescription")
            dtUser = dsUser.Tables("tblRiskDescription")
            If dtUser.Rows.Count > 0 Then
                txtRiskDescription.Text = dtUser.Rows(0).Item("RiskDesciption").ToString
            Else


                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()


    End Sub

    Private Sub txtComment_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtComment.LostFocus
        txtComment.Text = UCase(txtComment.Text)
    End Sub

   
    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(btnSave, "Save")
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click

    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub
End Class