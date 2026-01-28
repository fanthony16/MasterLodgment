Public Class frmVerification
    ' Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"
    'Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient"
    Private Sub frmCSDControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Left = 300
        Me.Top = 200
        Me.ChkDesc.Checked = False
        Me.txtledgmentID.Text = ledgmentID
        Me.txtlodgmentAmt.Text = lodgmentAmt
        Me.txtdesc.Text = desc
        If CSV = "1" Then
            Me.chkVerification.Checked = True
        Else
            Me.chkVerification.Checked = False
        End If

    End Sub

    Private Sub update_details()

        Dim myComm As New SqlClient.SqlCommand
        Dim d_ate As Date = DateTime.Now
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand




        cmdUser.CommandText = "select isnull(activityHistory,'') as History from ContributionControl where ID_JournalDetail = '" & txtledgmentID.Text & "'"
        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "ContributionControl")
        dtUser = dsUser.Tables("ContributionControl")
        Dim dt As String = (dtUser.Rows(0).Item("History").ToString)
        Dim comment As String = dtUser.Rows(0).Item("History").ToString

        If dt = "" Then
            comment = "Updated on " & " " & d_ate & " " & "By" & " " & UName



            myComm.CommandText = "Update ContributionControl set Verif_Date='" & d_ate & "', Verified_By ='" & UName & "', activityHistory ='" & comment & "' where ID_JournalDetail = '" & txtledgmentID.Text & "'"

            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()
        Else

            comment = comment & "======" & "Modified on " & " " & d_ate & " " & "By " & " " & UName
            myComm.CommandText = "Update ContributionControl set Verif_Date='" & d_ate & "', Verified_By ='" & UName & "', activityHistory ='" & comment & "' where ID_JournalDetail = '" & txtledgmentID.Text & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()

        End If




        conn.Close()

        MsgBox("Master Lodgment Updated...")
        Me.txtRemarks.Text = ""
        Me.Close()

    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Try
            Dim chk As Integer
            Dim cm As String = ""
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim myNarration As String
            If Me.txtRemarks.Text = "" Then
                MsgBox("Your Remark is Necessary...Please Enter.", MsgBoxStyle.Information)
                Exit Sub
            ElseIf balance = 0 Then
                MsgBox("Please Lodgement is Reversed or Refunded", MsgBoxStyle.Information)
                Exit Sub
            End If

            If Me.chkVerification.Checked = True Then
                chk = 1
            Else
                chk = 0
            End If

            If Me.cbMilitary.Text = "Civilian" Then
                cm = "C"
            ElseIf Me.cbMilitary.Text = "Military" Then
                cm = "M"
            Else
            End If



            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon


            myNarration = Me.txtdesc.Text.Replace("'", "''")
            myComm.CommandText = "update ContributionControl set CSV_Verification ='" & chk & "' ,Description = '" & myNarration & "', employer_code ='" & Me.lblSubplan.Text & "', Verif_Remarks = '" & RTrim(LTrim(Me.txtRemarks.Text)) & "',txtBatchNo = '" & RTrim(LTrim(Me.txtBatchNo.Text)) & "',txtSetNo = '" & RTrim(LTrim(Me.txtSetNo.Text)) & "',txtCivilianMilitary = '" & cm & "' where ID_JournalDetail='" & Convert.ToDouble(txtledgmentID.Text) & "' "



            'getCurrentParticipantCount

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()



            Me.Close()
            update_details()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function getCurrentParticipantCount(ByVal clientID As Integer) As Integer
        Dim tEnrolled As Integer = 0
        Dim myComm As New SqlClient.SqlCommand
        Dim conn As New SqlClient.SqlConnection

        Try


            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select count(txtidno) as PartCount from enpower_midas.dbo.memberinformationview where(pkiclientid = '" & CInt(Me.lblSubplan.Text) & "') And fkiclientparentid = 2 and dtedjf < (select valuedate from moneybook_fund.dbo.contributioncontrol where ID_JournalDetail = '" & Me.txtledgmentID.Text & "')"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            tEnrolled = (dtUser.Rows(0).Item("History").ToString)


        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally
            conn.Close()

        End Try
        Return tEnrolled

    End Function

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub ChkDesc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkDesc.CheckedChanged
        If Me.ChkDesc.Checked = True Then
            Me.txtdesc.ReadOnly = False
        Else
            Me.txtdesc.ReadOnly = True
        End If
    End Sub

    Private Sub txtEmpSearch_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmpSearch.LostFocus
        If Me.txtEmpSearch.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtEmpSearch.Text = UCase(txtEmpSearch.Text)
        Dim dtUser As New DataTable, i As Integer
        dtUser = get_employers(Me.txtEmpSearch.Text)
        For i = 0 To dtUser.Rows.Count - 1
            Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
        Next
    End Sub
    Public Function get_employers(ByVal EmpSearch As String) As DataTable
        Dim emp As String = "%" & EmpSearch & "%"
        Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT txtClientName  FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            'For i = 0 To dtUser.Rows.Count - 1
            '    Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
            'Next
            Return dtUser
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Function


    Private Sub txtEmpSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpSearch.TextChanged

    End Sub
    Public Function getClientID(ByVal EmployerName As String) As Integer

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        '  Dim myNarration As String
        Try
            cmdUser = conn.CreateCommand


            ' myNarration = LTrim(RTrim(Me.cbEmployer.Text)).Replace("'", "''")

            cmdUser.CommandText = "select pkiClientID from Enpower_midas.dbo.tblclients where txtClientName = '" & EmployerName & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            ' Me.lblSubplan.Text = dtUser.Rows(0).Item(0)
            Return CInt(dtUser.Rows(0).Item(0))
            conn.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try

    End Function

    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged

        Me.lblSubplan.Text = getClientID(LTrim(RTrim(Me.cbEmployer.Text)).Replace("'", "''")).ToString

        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'Dim myNarration As String
        '' conn = GetConnect()
        'Try
        '    cmdUser = conn.CreateCommand


        '    myNarration = LTrim(RTrim(Me.cbEmployer.Text)).Replace("'", "''")

        '    cmdUser.CommandText = "select pkiClientID from Enpower_midas.dbo.tblclients where txtClientName = '" & myNarration & "'"
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "tblclients")
        '    dtUser = dsUser.Tables("tblclients")
        '    Me.lblSubplan.Text = dtUser.Rows(0).Item(0)
        '    conn.Close()
        'Catch ex As Exception
        '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        'Finally
        '    conn.Close()
        'End Try



    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.txtEmpSearch.Text = ""
        Me.cbEmployer.Text = ""

    End Sub

    Private Sub ChkDesc_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkDesc.Click
        'If Me.ChkDesc.Checked = True Then
        '    Me.txtdesc.ReadOnly = False
        'ElseIf ChkDesc.Checked = False Then
        '    Me.txtdesc.ReadOnly = True
        'End If
    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover

        Me.ToolTip1.SetToolTip(btnUpdate, "Update")

    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover

        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")

    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover

        Me.ToolTip1.SetToolTip(btnClose, "Close")

    End Sub

    Private Sub txtBatchNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBatchNo.LostFocus

        txtBatchNo.Text = txtBatchNo.Text.Replace(" ", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace(",", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace("(", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace(")", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace("-", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace("_", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace("\", "")
        txtBatchNo.Text = txtBatchNo.Text.Replace("/", "")

    End Sub

    Private Sub txtBatchNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBatchNo.TextChanged

    End Sub

    Private Sub txtSetNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSetNo.LostFocus

        txtSetNo.Text = txtSetNo.Text.Replace(" ", "")
        txtSetNo.Text = txtSetNo.Text.Replace(",", "")
        txtSetNo.Text = txtSetNo.Text.Replace("(", "")
        txtSetNo.Text = txtSetNo.Text.Replace(")", "")
        txtSetNo.Text = txtSetNo.Text.Replace("-", "")
        txtSetNo.Text = txtSetNo.Text.Replace("_", "")
        txtSetNo.Text = txtSetNo.Text.Replace("\", "")
        txtSetNo.Text = txtSetNo.Text.Replace("/", "")

    End Sub

    Private Sub txtSetNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSetNo.TextChanged

    End Sub

    Private Sub Label9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label9.Click

    End Sub
End Class