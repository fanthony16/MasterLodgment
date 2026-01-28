Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmConsolidatedUpdateReport




    Public Sub showreport(ByVal processDate As Date, ByVal ReportType As Integer)

        Dim pFields As New ParameterFields()
        Dim pField As New ParameterField()
        Dim pField2 As New ParameterField()
        Dim disValDate As New ParameterDiscreteValue()

        Dim disRtype As New ParameterDiscreteValue()
        Dim rVal As New ParameterRangeValue()

        Dim ireport As New ConsolidatedUpdateReport
        ireport.SetDatabaseLogon("ibs", "vaug")
        ' ireport.Refresh()

        Me.consolidatedViewer.ReportSource = ireport

        pField.ParameterFieldName = "@EffectiveDate"
        disValDate.Value = CDate(processDate)
        pField.CurrentValues.Add(disValDate)
        pFields.Add(pField)

        pField2.ParameterFieldName = "@ReportType"
        disRtype.Value = ReportType
        pField2.CurrentValues.Add(disRtype)
        pFields.Add(pField2)

        consolidatedViewer.ParameterFieldInfo = pFields

    End Sub

   
    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click

        '  MsgBox("" & CDate(Me.dteDate.Text))

        If Me.rdSuccess.Checked = True Then
            showreport(CDate(Me.dteDate.Text), 0)
        ElseIf Me.rdFailure.Checked = True Then
            showreport(CDate(Me.dteDate.Text), 1)
        End If

    End Sub
End Class