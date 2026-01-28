Imports System.Data.SqlClient

Public Class frmFundAdmin

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Private Sub frmFundAdmin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.grpContUpdate.Enabled = True

        Me.lblSubplan.Text = ""
        Me.lblSubplan.Visible = True
        Me.lblSubplan.Enabled = True
        Me.Left = 300
        Me.Top = 200
        Me.ChkDesc.Checked = False
        Me.rdProcess.Checked = True
        Me.txtReversal.Enabled = False

        Me.txtledgmentID.Text = ledgmentID
        Me.txtlodgmentAmt.Text = lodgmentAmt
        Me.txtdesc.Text = desc

        Me.txtProcessed.Text = "0"
        Me.txtReversal.Text = "0"
        'If balance = "0" Then
        'Me.txtBalance.Text = Me.txtlodgmentAmt.Text

        'Else
        Me.txtBalance.Text = balance
        'End If

        Me.txtOustanding.Text = Oustanding


    End Sub

    Private Sub txtProcessed_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProcessed.LostFocus
        Try

            If (Convert.ToDouble(Me.txtOustanding.Text) - Convert.ToDouble(Me.txtProcessed.Text)) < "-100" Then

                MsgBox("Processed is More Than Outstanding Fund")
                txtProcessed.Text = "0"
                Exit Sub
            Else

            End If

            If System.Char.IsNumber(Me.txtProcessed.Text) = True Then
                Me.txtOustanding.Text = Convert.ToDouble(Me.txtOustanding.Text) - Convert.ToDouble(Me.txtProcessed.Text)
                Exit Sub
            Else
                MsgBox("Enter Numbers Only...")
                txtProcessed.Text = "0"
            End If



        Catch Ex As Exception
            MsgBox("" & Ex.Message)
            txtProcessed.Text = 0
        End Try

    End Sub
    Private Sub txtProcessed_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtProcessed.TextChanged

        If txtProcessed.Text = "" Then
            txtProcessed.Text = "0"
        End If

    End Sub
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Try
            'Me.txtProcessed.Text = Processed
            Me.txtProcessed.Text = ""
            Me.txtReversal.Text = ""
            Me.txtRemarks.Text = ""
            If balance = "0" Then
                Me.txtBalance.Text = Me.txtlodgmentAmt.Text
            Else
                Me.txtBalance.Text = balance
            End If

            ' If Oustanding = "0" Then
            'Me.txtOustanding.Text = txtBalance.Text
            'Else
            Me.txtOustanding.Text = Oustanding
            'End If

            Me.chkNormal.Checked = True

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        If Me.rdCommentUpdate.Checked = True Then
            If Me.txtLodgmentComment.Text = "" Then
                MsgBox("Please Enter Comment", MsgBoxStyle.Information)
                Exit Sub
                Else
                commentUpdate(CInt(txtledgmentID.Text), Me.txtLodgmentComment.Text)
            End If

        ElseIf Me.rdContUpdate.Checked = True Then

            contributionUpdate()

        End If

    End Sub
Private Sub commentUpdate(ByVal lodgmentID As Integer, ByVal comment As String)

 Try

            Dim con As New SqlClient.SqlConnection
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim status As Integer, UploadAmt As Double
            Dim MyDataAdapter As New SqlClient.SqlDataAdapter
            Dim myNarration As String
            con.ConnectionString = cont_string

            Dim myCommand As SqlCommand = New SqlCommand("update contributioncontrol set FAD_Remarks = @Comment where id_journaldetail = @lodgmentID", con)
            myCommand.CommandType = CommandType.Text

            myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)
            myCommand.Parameters("@lodgmentID").Value = lodgmentID

            myCommand.Parameters.Add("@Comment", SqlDbType.VarChar)
            myCommand.Parameters("@Comment").Value = comment

            con.Open()
            myCommand.ExecuteNonQuery()

            MsgBox("Master Lodgment Updated...")
            Me.Close()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

End Sub
Private Sub contributionUpdate()
        Try

            Dim con As New SqlClient.SqlConnection
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim status As Integer, UploadAmt As Double
            Dim MyDataAdapter As New SqlClient.SqlDataAdapter
            Dim myNarration As String
            con.ConnectionString = cont_string

            If Me.lblSubplan.Text = "" Then
                MsgBox("Please Select the Client Name...", MsgBoxStyle.Information)
                Exit Sub
            End If

            If Me.txtRemarks.Text = "" Then
                MsgBox("Please Enter Comment For the Update ...", MsgBoxStyle.Information)
                Exit Sub
            End If

            If Me.rdProcess.Checked = True Then
                status = 1
                UploadAmt = Convert.ToDouble(Me.txtProcessed.Text)
            ElseIf Me.rdReverse.Checked = True Then
                status = 0
                UploadAmt = Convert.ToDouble(Me.txtReversal.Text)
            Else
            End If

            myNarration = Me.txtdesc.Text.Replace("'", "''")

            Dim myCommand As SqlCommand = New SqlCommand("ml_sp_updatelodgement", con)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)
            myCommand.Parameters("@lodgmentID").Value = CInt(txtledgmentID.Text)


            myCommand.Parameters.Add("@UpdateAmt", SqlDbType.Decimal)
            myCommand.Parameters("@UpdateAmt").Value = UploadAmt


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
            myCommand.Parameters("@ProcessDate").Value = CDate(txtdate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UStatus", SqlDbType.Int))
            myCommand.Parameters("@UStatus").Value = status


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Narration", SqlDbType.VarChar))
            myCommand.Parameters("@Narration").Value = myNarration


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Comment", SqlDbType.VarChar))
            myCommand.Parameters("@Comment").Value = LTrim(RTrim(txtRemarks.Text))


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            myCommand.Parameters("@User").Value = UName

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.VarChar))
            myCommand.Parameters("@ClientID").Value = Me.lblSubplan.Text


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@batchRef", SqlDbType.VarChar))
            myCommand.Parameters("@batchRef").Value = ""

            If Me.chkNormal.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@updateType", SqlDbType.Bit))
                myCommand.Parameters("@updateType").Value = 1

            ElseIf Me.chkPenalty.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@updateType", SqlDbType.Bit))
                myCommand.Parameters("@updateType").Value = 0

            End If

            con.Open()
            myCommand.ExecuteNonQuery()

            MsgBox("Master Lodgment Updated...")
            Me.Close()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub
    Private Sub process()
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            ' Dim a As New SqlClient.SqlTransaction

            ' a = myCon.BeginTransaction

            If Me.txtRemarks.Text = "" Then
                MsgBox("Your Remark is Necessary...Please Enter.")
                Exit Sub
            End If
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            Dim totalProcess As Double = 0
            Dim totalOutstanding As Double = 0
            If Me.rdProcess.Checked = True Then
                totalProcess = Processed + Convert.ToDouble(Me.txtProcessed.Text)
                totalOutstanding = Oustanding - Convert.ToDouble(Me.txtProcessed.Text)
            ElseIf Me.rdReverse.Checked = True Then
                totalProcess = Processed - Convert.ToDouble(Me.txtReversal.Text)
                totalOutstanding = Oustanding + Convert.ToDouble(Me.txtReversal.Text)
            Else
            End If





            myComm.CommandText = "update ContributionControl set Processed_Fund =  '" & totalProcess & "' , Oustanding ='" & totalOutstanding & "',FAD_Remarks='" & Me.txtRemarks.Text & "',Description = '" & Me.txtdesc.Text & "',Employer_Code = '" & Me.lblSubplan.Text & "' where ID_JournalDetail='" & Convert.ToDouble(txtledgmentID.Text) & "' "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            update_details()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub update_details()
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        myCon.ConnectionString = cont_string
        myCon.Open()
        'myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        Dim upload As Double = 0
        'Dim dday As Double = CDate(txtdate.Text).Day
        'Dim mmonth As Double = CDate(txtdate.Text).Month
        'Dim yyear As Double = CDate(txtdate.Text).Year
        Dim d_ate As Date = CDate(Me.txtdate.Text)
        'Dim sys_d_ate As Date = Date.Today.Date
        Dim sys_d_ate As Date = DateTime.Now

        If Me.rdReverse.Checked = True Then
            upload = upload - Me.txtReversal.Text
        ElseIf Me.rdProcess.Checked = True Then
            upload = Me.txtProcessed.Text
        End If

        'If Me.rdProcess.Checked = True Then
        'upload = Me.txtProcessed.Text
        'Else
        'upload = Me.txtReversal.Text
        'End If

        'myComm.CommandText = "insert into LogdeProcessedDetaill ( ID,Naration ,Amount,Description,d_day,m_month,y_year,U_ser)values('" & ledgmentID & "','" & txtdesc.Text & "','" & upload & "','" & txtRemarks.Text & "','" & dday & "','" & mmonth & "','" & yyear & "','" & UName & "')"

        myComm.CommandText = "insert into LogdeProcessedDetaill ( ID,Naration ,Amount,Description,D_ate,U_ser,User_PostDate)values('" & ledgmentID & "','" & txtdesc.Text & "','" & upload & "','" & txtRemarks.Text & "','" & d_ate & "','" & UName & "','" & sys_d_ate & "')"

        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        myComm.ExecuteNonQuery()
        myCon.Close()



        MsgBox("Master Lodgment Updated...")
        Me.txtRemarks.Text = ""
        Me.Close()
        'frmInternalControl.
    End Sub
    Private Sub rdProcess_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdProcess.CheckedChanged
        Me.txtProcessed.Enabled = True
        Me.txtProcessed.ReadOnly = False
        Me.txtReversal.Enabled = False
        Me.txtReversal.ReadOnly = True
    End Sub
    Private Sub rdReverse_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdReverse.CheckedChanged
        Me.txtProcessed.Enabled = False
        Me.txtProcessed.ReadOnly = True
        Me.txtReversal.Enabled = True
        Me.txtReversal.ReadOnly = False
    End Sub

    Private Sub txtReversal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReversal.LostFocus

        Try
            If System.Char.IsNumber(Me.txtReversal.Text) = True Then

                Me.txtOustanding.Text = Convert.ToDouble(Me.txtOustanding.Text) + Convert.ToDouble(Me.txtReversal.Text)
                Exit Sub
            Else
                MsgBox("Enter Numbers Only...")
                txtReversal.Text = "0"
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
            txtReversal.Text = 0
        End Try

    End Sub
    Private Sub txtReversal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReversal.TextChanged
        If txtReversal.Text = "" Then
            txtReversal.Text = "0"
        End If
    End Sub
    Private Sub ChkDesc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkDesc.CheckedChanged
        If Me.ChkDesc.Checked = True Then
            Me.txtdesc.Enabled = True
            Me.txtdesc.ReadOnly = False
        Else
            Me.txtdesc.Enabled = False
        End If
    End Sub

    Private Sub txtEmpSearch_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmpSearch.LostFocus
        'Me.cbEmployer.Items.Clear()
        If Me.txtEmpSearch.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtEmpSearch.Text = UCase(txtEmpSearch.Text)
        get_employers()
    End Sub
    Private Sub get_employers()
        Dim emp As String = "%" & Me.txtEmpSearch.Text & "%"
        Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        ' conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string

        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT txtClientName  FROM enpower_midas..tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged
        Dim conn As New SqlClient.SqlConnection

        'conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim emName As String
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select pkiClientID from tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

            emName = LTrim(RTrim(Me.cbEmployer.Text)).Replace("'", "''")

            cmdUser.CommandText = "select pkiClientID from enpower_midas..tblclients where txtClientName = '" & emName & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Me.lblSubplan.Text = dtUser.Rows(0).Item(0)
            conn.Close()
        Catch ex As Exception

            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


    End Sub

    Private Sub txtEmpSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpSearch.TextChanged

    End Sub

    Private Sub txtBalance_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBalance.LostFocus

    End Sub

    Private Sub txtBalance_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBalance.TextChanged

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

    Private Sub chkPenalty_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPenalty.CheckedChanged

        If Me.chkPenalty.Checked = True Then

            Me.chkNormal.Checked = False

            'Intbalance = CDbl(gridContribution.Rows(e.RowIndex).Cells(26).Value)
            'IntOustanding = CDbl(gridContribution.Rows(e.RowIndex).Cells(27).Value)
            'IntProcessed = CDbl(gridContribution.Rows(e.RowIndex).Cells(28).Value)

            Me.txtlodgmentAmt.Text = IntlodgmentAmt
            Me.txtdesc.Text = desc

            ' Me.txtProcessed.Text = Processed

            Me.txtProcessed.Text = "0"
            Me.txtReversal.Text = "0"
            If Intbalance = "0" Then
                Me.txtBalance.Text = Me.txtlodgmentAmt.Text
            Else
                Me.txtBalance.Text = Intbalance
            End If

            ' If Oustanding = "0" Then
            'Me.txtOustanding.Text = txtBalance.Text
            'Else

            Me.txtOustanding.Text = IntOustanding

        Else

        End If

    End Sub

    Private Sub chkNormal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkNormal.CheckedChanged

        If Me.chkNormal.Checked = True Then
            Me.chkPenalty.Checked = False
            Me.txtledgmentID.Text = ledgmentID
            Me.txtlodgmentAmt.Text = lodgmentAmt
            Me.txtdesc.Text = desc

            Me.txtProcessed.Text = "0"
            Me.txtReversal.Text = "0"
            'If balance = "0" Then
            '    Me.txtBalance.Text = Me.txtlodgmentAmt.Text
            'Else
            Me.txtBalance.Text = balance
            'End If

            Me.txtOustanding.Text = Oustanding


        Else
        End If


    End Sub

    Private Sub chkNormal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkNormal.Click

       

    End Sub

    Private Sub chkPenalty_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkPenalty.Click

        

    End Sub


Private Sub rdCommentUpdate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCommentUpdate.CheckedChanged

If Me.rdCommentUpdate.Checked = True Then
    Me.grpCommentUpdate.Enabled = True

     Me.grpContUpdate.Enabled = False
End If

End Sub

Private Sub rdContUpdate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdContUpdate.CheckedChanged
     If Me.rdContUpdate.Checked = True Then
        Me.grpContUpdate.Enabled = True
        Me.grpCommentUpdate.Enabled = False
     End If
End Sub
End Class