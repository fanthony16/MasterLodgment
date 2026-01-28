Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmUnUpdateLodgmentHistory

    Private Sub btnShowReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowReport.Click

        showreport(CDate(txtDate.Text))

    End Sub

    Public Sub showreport(ByVal EffectiveDate As Date)
        Dim pFields As New ParameterFields()
        Dim pField As New ParameterField()
        Dim pField2 As New ParameterField()
        Dim disValDate As New ParameterDiscreteValue()

        Dim disRtype As New ParameterDiscreteValue()
        Dim rVal As New ParameterRangeValue()

        Dim ireport As New AutoUpdateExceptionHistory
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.AutoUpdateExceptionHistoryViewer.ReportSource = ireport
        pField.ParameterFieldName = "@EffectiveDate"
        disValDate.Value = EffectiveDate
        pField.CurrentValues.Add(disValDate)
        pFields.Add(pField)

        pField2.ParameterFieldName = "@Status"
        disRtype.Value = 1
        pField2.CurrentValues.Add(disRtype)
        pFields.Add(pField2)


        AutoUpdateExceptionHistoryViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub frmUnUpdateLodgmentHistory_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class