
Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms

Public Class frmUpdateReport

    Private Sub frmUnpdateReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load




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

        Me.UpdateReportViewer.ReportSource = ireport

        pField.ParameterFieldName = "@EffectiveDate"
        disValDate.Value = CDate(processDate)
        pField.CurrentValues.Add(disValDate)
        pFields.Add(pField)

        pField2.ParameterFieldName = "@ReportType"
        disRtype.Value = 1
        pField2.CurrentValues.Add(disRtype)
        pFields.Add(pField2)

        UpdateReportViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub UpdateReportViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateReportViewer.Load

    End Sub
End Class