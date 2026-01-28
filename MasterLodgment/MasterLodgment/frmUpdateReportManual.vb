Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmUpdateReportManual

    Private Sub frmUnUpdateLodgments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

   

    Private Sub btnShowReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowReport.Click

        showreport(CDate(Me.txtDate.Text), 1)

    End Sub

    Public Sub showreport(ByVal EffectiveDate As Date, ByVal ReportType As Integer)

        Dim pFields As New ParameterFields()
        Dim pField As New ParameterField()
        Dim pField2 As New ParameterField()
        Dim disValDate As New ParameterDiscreteValue()

        Dim disRtype As New ParameterDiscreteValue()
        Dim rVal As New ParameterRangeValue()

        Dim ireport As New AutoUpdate
        ireport.SetDatabaseLogon("ibs", "vaug")
        ' ireport.Refresh()

        Me.UpdateReportManualViewer.ReportSource = ireport

        pField.ParameterFieldName = "@EffectiveDate"
        disValDate.Value = CDate(EffectiveDate)
        pField.CurrentValues.Add(disValDate)
        pFields.Add(pField)

        pField2.ParameterFieldName = "@ReportType"
        disRtype.Value = 0
        pField2.CurrentValues.Add(disRtype)
        pFields.Add(pField2)

        UpdateReportManualViewer.ParameterFieldInfo = pFields

    End Sub
End Class