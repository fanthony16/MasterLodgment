Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmNSITFApplicationReport

    Private Sub frmNSITFApplicationReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.rdDate.Checked = True
        Me.rdBatch.Checked = False
        Me.rdPIN.Checked = False
        Me.txtBatchNo.Enabled = False
        Me.txtPIN.Enabled = False

    End Sub



    Private Sub rdBatch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdBatch.Click

        If rdBatch.Checked = True Then
            Me.txtBatchNo.Enabled = True
            Me.txtStartDate.Enabled = False
            Me.txtEndDate.Enabled = False
            Me.txtPIN.Enabled = False

        Else
        End If

    End Sub





    Private Sub rdDate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdDate.Click
        If Me.rdDate.Enabled = True Then

            Me.txtStartDate.Enabled = True
            Me.txtEndDate.Enabled = True
            Me.txtPIN.Enabled = False
            Me.txtBatchNo.Enabled = False

        Else
        End If
    End Sub



    Private Sub rdPIN_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdPIN.Click

        If Me.rdPIN.Enabled = True Then

            Me.txtStartDate.Enabled = False
            Me.txtEndDate.Enabled = False
            Me.txtPIN.Enabled = True
            Me.txtBatchNo.Enabled = False

        Else
        End If

    End Sub

    Public Sub showreport(ByVal startDate As Date, ByVal endDate As Date, ByVal batch As String, ByVal PIN As String, ByVal rtype As Integer)
        Dim pFields As New ParameterFields()

        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()

        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()




        Dim pinField As New ParameterField()
        Dim pinValue As New ParameterDiscreteValue()

        Dim batchField As New ParameterField()
        Dim batchValue As New ParameterDiscreteValue()

        Dim statusField As New ParameterField()
        Dim StatusVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()

        Dim ireport As New NSITFReport
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.NSITFReportViewer.ReportSource = ireport

        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)


        pinField.ParameterFieldName = "@PIN"
        pinValue.Value = PIN
        pinField.CurrentValues.Add(pinValue)
        pFields.Add(pinField)


        batchField.ParameterFieldName = "@BatchNo"
        batchValue.Value = batch
        batchField.CurrentValues.Add(batchValue)
        pFields.Add(batchField)


        statusField.ParameterFieldName = "@Status"
        StatusVal.Value = rtype
        statusField.CurrentValues.Add(StatusVal)
        pFields.Add(statusField)



        NSITFReportViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Dim rtype As Integer

        If Me.rdBatch.Checked = True Then

            rtype = 2
            showreport(Date.Now.Date, Date.Now.Date, LTrim(RTrim(Me.txtBatchNo.Text)), "", rtype)

        ElseIf Me.rdDate.Checked = True Then

            rtype = 3
            showreport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), "", "", rtype)

        ElseIf Me.rdPIN.Checked = True Then

            rtype = 1
            showreport(CDate(Me.txtStartDate.Value), CDate(Me.txtEndDate.Value), "", LTrim(RTrim(Me.txtPIN.Text)), rtype)

        End If

    End Sub




End Class