Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmLodgmentPosition2

Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

Dim rtype As Integer

        If Me.rdFull.Checked = True Then

            rtype = 1

        ElseIf Me.rdPart.Checked = True Then

            rtype = 0

        End If
        showreport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), rtype)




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

        Dim ireport As New LodgmentPosition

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

End Class