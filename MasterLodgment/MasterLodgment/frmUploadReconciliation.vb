Imports System.Math
Public Class frmUploadReconciliation
    Dim con As New SqlClient.SqlConnection
    Private Sub frmUploadReconciliation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Dim mydbCon As New DbConnection
        'mydbCon.ServerName = "p-enpower"
        'mydbCon.DatabaseName = "Moneybook_Fund"
        'mydbCon.Password = "vaug"
        'mydbCon.UserName = "ibs"
        con.ConnectionString = cont_string
        ' con = mydbCon.con





    End Sub

    Private Sub txtDate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDate.LostFocus
        'Dim j As Integer
        Me.cbImportype.Items.Clear()
        Me.cbImportype.Text = ""

        'MsgBox("Item Count" & cbImportype.Items.Count)

        'If cbImportype.Items.Count > 0 Then
        '    j = cbImportype.Items.Count - 1
        '    Do While j >= 0
        '        cbImportype.Items.RemoveAt(j)
        '        j = j - 1
        '    Loop
        'End If


        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select id_journalmaster,desription from journalmaster where voucherno like 'ext%' and posted = 1 and status = 'A' and transactiondate = '" & CDate(Me.txtDate.Text) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "journalmaster")
            dtUser = dsUser.Tables("journalmaster")
            'For i = 0 To dtUser.Rows.Count - 1
            '    Me.cbImportype.DataSource = dtUser
            '    Me.cbImportype.DisplayMember = "desription"
            '    Me.cbImportype.ValueMember = "id_journalmaster"
            '    Me.cbImportype.SelectedIndex = -1
            'Next

            i = 0
            Do While i < dtUser.Rows.Count

                cbImportype.Items.Add(dtUser.Rows(i).Item(1))
                i = i + 1

            Loop

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        con.Close()

    End Sub









    Private Sub cbImportype_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbImportype.SelectedIndexChanged

        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select id_journalmaster from journalmaster where voucherno like 'ext%' and posted = 1 and status = 'A' and transactiondate = '" & CDate(Me.txtDate.Text) & "' and desription = '" & RTrim(LTrim(Me.cbImportype.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "journalmaster")
            dtUser = dsUser.Tables("journalmaster")
            lblSelectedValue.Text = dtUser.Rows(0).Item(0).ToString


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        con.Close()






    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        Dim ibs As Double, enp As Double
        If Me.cbImportype.Text = "" Then
            MsgBox("Please Select Import Type", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim GlData As DataTable
        Dim EnpowerData As DataTable
        Dim myRecons As New ReconInformation
        Dim status As Integer
        If Me.rdFee.Checked = True Then
            status = 1
        ElseIf Me.rdGross.Checked = True Then
            status = 0
        End If
        GlData = myRecons.getIBSReconsData(CInt(Me.lblSelectedValue.Text), status)
        Me.lblGLTotal.Text = Format(Abs(myRecons.RecordTotal), "#,##0.00")
        ibs = Abs(myRecons.RecordTotal)

        EnpowerData = myRecons.getEnpowerReconsData(CDate(Me.txtDate.Text), status)
        Me.lblEnpowerTotal.Text = Format(Abs(myRecons.RecordTotal), "#,##0.00")
        enp = Abs(myRecons.RecordTotal)
        Me.gridGL.DataSource = GlData
        Me.gridEnpower.DataSource = EnpowerData
        lblDiff.Text = Format((ibs - enp), "#,##0.00")

    End Sub
   

    Private Sub rdGross_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdGross.CheckedChanged
        Me.cbImportype.Text = ""
    End Sub

    Private Sub rdFee_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdFee.CheckedChanged
        Me.cbImportype.Text = ""
    End Sub
End Class