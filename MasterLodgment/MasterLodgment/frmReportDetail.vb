Public Class frmReportDetail
    Public selectedAccount As Integer
    Public masterID As Integer, intFormular As Integer, formular As String = "", itemCode As String = "", itemDesc As String = "", intFormularSource As Integer
    Dim core As New ReportGenerator

    Dim contstring As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug; Connection Timeout=360"
    Private Sub btnFrom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFrom.Click

        Dim i As New frmReportAccountChart
        i.ShowDialog(Me)
        selectedAccount = i.AccountNo
        Me.txtFrom.Text = selectedAccount


    End Sub

    Private Sub btnTo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTo.Click
        Dim i As New frmReportAccountChart
        i.ShowDialog(Me)
        selectedAccount = i.AccountNo
        Me.txtTo.Text = selectedAccount
    End Sub

    Private Sub frmReportDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.txtMasterID.Text = Id
        txtItemCode.Text = itemCode
        txtItemDesc.Text = itemDesc
        Me.lstFormularNumbers.Items.Add(formular)

        If intFormularSource = 1 Then
            Me.rdReportItem.Checked = False
            Me.rdAccountRange.Checked = True
        ElseIf intFormularSource = 0 Then
            Me.rdAccountRange.Checked = False
            Me.rdReportItem.Checked = True
        End If

    End Sub


    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click

        Me.lstFormularNumbers.Items.Remove(lstFormularNumbers.SelectedItem)

    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        Dim i As Integer = 0, j As Integer = 0, k As Integer = 0
        If CInt(Me.txtFrom.Text) > CInt(Me.txtTo.Text) Then

            MsgBox("The Beginning Account Range must be lesser than the Ending ", MsgBoxStyle.Information)

        ElseIf (CInt(Me.txtTo.Text) - CInt(Me.txtFrom.Text)) = 0 Then

            ' lstFormularNumbers.Items.Add(Me.txtFrom.Text)
            formular = Me.txtFrom.Text

        Else
            k = CInt(Me.txtFrom.Text)
            i = CInt(Me.txtTo.Text) - CInt(Me.txtFrom.Text)
            formular = txtFrom.Text & ","
            Do While j < i

                If j < i - 1 Then

                    formular = formular & (CInt(k) + 1).ToString & ","
                Else
                    formular = formular & (CInt(k) + 1).ToString
                End If

                k = k + 1
                j = j + 1


            Loop

        End If

        lstFormularNumbers.Items.Add(formular)

        If Me.rdAccountRange.Checked = True Then
            Me.intFormular = 1
        ElseIf Me.rdReportItem.Checked = True Then
            Me.intFormular = 0
        End If


       
       

    End Sub

    Private Sub clear()

    End Sub

    Private Sub rdAccountRange_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAccountRange.CheckedChanged

    End Sub

    Private Sub rdAccountRange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdAccountRange.Click

        If Me.rdAccountRange.Checked = True Then

            txtFrom.Enabled = True
            txtTo.Enabled = True
            btnFrom.Enabled = True
            btnTo.Enabled = True
            txtItemForm.Enabled = False

        Else

        End If

    End Sub

    Private Sub rdReportItem_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdReportItem.CheckedChanged

    End Sub

    Private Sub rdReportItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdReportItem.Click

        If Me.rdReportItem.Checked = True Then

            txtFrom.Enabled = False
            txtTo.Enabled = False
            btnFrom.Enabled = False
            btnTo.Enabled = False
            txtItemForm.Enabled = True

        Else
        End If

    End Sub

  
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim fCount As Integer = 0, j As Integer = 0
        formular = ""

        Do While fCount < Me.lstFormularNumbers.Items.Count

            If fCount < Me.lstFormularNumbers.Items.Count - 1 Then
                formular = formular & lstFormularNumbers.Items(fCount).ToString & ","
            Else
                formular = formular & lstFormularNumbers.Items(fCount).ToString
            End If
            fCount = fCount + 1

        Loop

        If Me.rdAccountRange.Checked = True Then
            intFormular = 1
        ElseIf Me.rdReportItem.Checked = True Then
            intFormular = 0
        End If


        '   core.SaveRecord(contstring, CInt(txtMasterID.Text), CInt(txtItemCode.Text).ToString, txtItemDesc.Text, intFormular, formular)
        MsgBox("Record Saved Successfully")


    End Sub
End Class