Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmReconsLodgments
    Dim dsUser As New DataSet
    Dim lodgmentID As Integer
    '  Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"
    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub

    Private Sub frmReconsLodgments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



    End Sub

    Private Sub loadInterest(ByVal id As Integer)


        Dim dtUser As New DataTable
        Try
            ' Dim newCall As New frmLodgmentSnapShot
            Dim newCall As New ReconLodgments
            'dsUser = newCall.getInterest(id)
            dsUser = newCall.getInterestDetail(cont_string, id)

            dtUser = dsUser.Tables("tblContributionInterest")
            gridViewInterest.DataSource = dtUser

            '  tblContributionInterest()
            

            With gridViewInterest
                .AlternatingRowsDefaultCellStyle.BackColor = Color.Gray
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            End With


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try




    End Sub

    
    Public Sub showDailyMovement(ByVal startDate As Date, ByVal endDate As Date)
        Dim pFields As New ParameterFields()

        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()

        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim clientField As New ParameterField()
        Dim valclient As New ParameterDiscreteValue()

        Dim typeField As New ParameterField()
        Dim valtype As New ParameterDiscreteValue()

        Dim ireport As New reconsDailyMovementReport
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.movementViewer.ReportSource = ireport

        sField.ParameterFieldName = "@startDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)

        eField.ParameterFieldName = "@endDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)

        clientField.ParameterFieldName = "@ClientID"
        valclient.Value = 0
        clientField.CurrentValues.Add(valclient)
        pFields.Add(clientField)

        typeField.ParameterFieldName = "@type"
        valtype.Value = "F"
        typeField.CurrentValues.Add(valtype)
        pFields.Add(typeField)

        movementViewer.ParameterFieldInfo = pFields

    End Sub


    Public Sub showreport(ByVal startDate As Date)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim ireport As New reconsMovement
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.LodgmentViewer.ReportSource = ireport

        sField.ParameterFieldName = "@processDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)

        LodgmentViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub chkClients_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkClients.CheckedChanged

        If Me.chkClients.Checked = True Then

            txtClientName.Enabled = True

        ElseIf Me.chkClients.Checked = False Then

            txtClientName.Text = ""
            txtClientName.Enabled = False

        End If

    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Dim lodgmentCore As New ReconLodgments
        Dim dtUser As New DataTable
        dsUser = New DataSet
        Try

            gridViewLodgments.Refresh()
            If Me.chkClients.Checked = True Then
                dsUser = lodgmentCore.getLodgments(cont_string, Me.txtStartDate.Text, txtEndDate.Text, CInt(Me.lblClientID.Text))
            ElseIf Me.chkClients.Checked = False Then
                dsUser = lodgmentCore.getLodgments(cont_string, Me.txtStartDate.Text, txtEndDate.Text, 0)
            End If


            'gridViewLodgments.DataSource = dsUser
            ' Me.gridLodgments.SetDataBinding(dsUser, "ContributionControl")


            dtUser = dsUser.Tables("ContributionControl")
            gridViewLodgments.DataSource = dtUser
            gridViewLodgments.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            lodgmentID = "0"
            loadInterest("0")
            Dim newCall As New frmLodgmentSnapShot
            dsUser = newCall.getDetails("0", Date.Now, Date.Now, 1, 0, 0, 0)
            getDetails(dsUser)

            showDailyMovement(CDate(Me.txtStartDate.Text), CDate(Me.txtStartDate.Text))
            showreport(CDate(Me.txtStartDate.Text))
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    'Private Sub gridLodgments_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Private Sub getDetails(ByVal ds As DataSet)

        Dim dtUser As New DataTable


        Try

            dtUser = ds.Tables("LogdeProcessedDetaill")
            gridViewDetails.DataSource = dtUser



        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub txtClientName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClientName.LostFocus

        Dim empList As New frmInternalControl
        Dim i As Integer
        For i = 0 To empList.get_employers(Me.txtClientName.Text).Rows.Count - 1
            Me.cbClients.Items.Add(empList.get_employers(Me.txtClientName.Text).Rows(i).Item(1))
        Next

    End Sub


    Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbClients.SelectedIndexChanged

        Dim dtUser As New DataTable
        Dim empList As New frmInternalControl
        Try
            dtUser = empList.get_employers(LTrim(RTrim(Me.cbClients.Text)))
            lblClientID.Text = dtUser.Rows(0).Item(0)
        Catch ex As Exception
        Finally
            dtUser = Nothing
        End Try


    End Sub

    Private Sub gridLodgments_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)



    End Sub

   
    Private Sub gridLodgments_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)



    End Sub

    Private Sub gridViewLodgments_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridViewLodgments.CellClick

        'If e.ColumnIndex = 4 Then

        If (Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString) <> "" Then
            lodgmentID = CInt(Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString)
            loadInterest(Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString)
            Dim newCall As New frmLodgmentSnapShot
            dsUser = newCall.getDetails(Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString, Date.Now, Date.Now, 1, 0, 0, 0)
            getDetails(dsUser)
        Else
            lodgmentID = "0"
            loadInterest("0")
            Dim newCall As New frmLodgmentSnapShot
            dsUser = newCall.getDetails("0", Date.Now, Date.Now, 1, 0, 0, 0)
            getDetails(dsUser)
            Exit Sub
        End If


       

        

    End Sub

    Private Sub gridViewLodgments_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridViewLodgments.CellContentClick

        loadInterest(Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString)
        Dim newCall As New frmLodgmentSnapShot
        dsUser = newCall.getDetails(Me.gridViewLodgments.Rows(e.RowIndex).Cells(1).Value.ToString, Date.Now, Date.Now, 1, 0, 0, 0)
        getDetails(dsUser)

    End Sub

    Private Sub gridViewInterest_CellBorderStyleChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub gridViewInterest_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

        'Dim lodgmentCore As New ReconLodgments
        'Dim i As New frmContributionInterestDetails

        'If e.ColumnIndex = 0 Then

        '    dsUser = lodgmentCore.getInterestDetail(cont_string, lodgmentID)
        '    i.dsUser = dsUser
        '    i.Show()



        'Else
        '    Exit Sub
        'End If

    End Sub

   
    Private Sub gridViewInterest_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked

        Dim i As New frmInterestModule
        i.Show()

    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click

        showreport(txtProcessDate.Text)

    End Sub

    Private Sub btnUploadExtract_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUploadExtract.Click
        Dim i As New frmUploadExtract
        i.sdate = CDate(Me.txtStartDate.Text)
        i.edate = CDate(Me.txtEndDate.Text)
        i.loadGridView(i.loadUpload(i.sdate, i.edate))
        i.lblRecordCount.Text = (i.loadUpload(i.sdate, i.edate)).Rows.Count & " Record(s) Fetched."
        i.ShowDialog()
    End Sub
End Class