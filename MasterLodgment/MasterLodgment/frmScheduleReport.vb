Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmScheduleReport

    Private Sub frmScheduleReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Public Sub showreport(ByVal startDate As Date, ByVal endDate As Date, ByVal rtype As Integer)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim typeField As New ParameterField()
        Dim StatusVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentSchStatus
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.LodgmentPositionViewer.ReportSource = ireport

        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)


        typeField.ParameterFieldName = "@Status"
        StatusVal.Value = rtype
        typeField.CurrentValues.Add(StatusVal)
        pFields.Add(typeField)



        LodgmentPositionViewer.ParameterFieldInfo = pFields

    End Sub
    Public Sub showreportPerContact(ByVal startDate As Date, ByVal endDate As Date)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        'Dim typeField As New ParameterField()
        'Dim StatusVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentNoSchPerContact
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.LodgmentPerContactViewer.ReportSource = ireport

        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)


        'typeField.ParameterFieldName = "@Status"
        'StatusVal.Value = rtype
        'typeField.CurrentValues.Add(StatusVal)
        'pFields.Add(typeField)



        LodgmentPerContactViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Dim rtype As Integer

        If Me.rdSchRecieved.Checked = True Then

            rtype = 0

        ElseIf Me.rdSchRecievedNoCSV.Checked = True Then

            rtype = 1
        ElseIf Me.rdSchRecievedUnprocessed.Checked = True Then

            rtype = 2

        ElseIf Me.rdUnprocessedCSV.Checked = True Then
            rtype = 3

        End If

        If Me.rdNoSchPerContact.Checked = True Then

            showreportPerContact(Me.txtStartDate.Value, Me.txtEndDate.Value)

            LodgmentPerContactViewer.Visible = True
            Me.LodgmentPositionViewer.Visible = False

        Else

            Me.LodgmentPerContactViewer.Visible = False
            Me.LodgmentPositionViewer.Visible = True
            showreport(Me.txtStartDate.Value, Me.txtEndDate.Value, rtype)

        End If




    End Sub
End Class