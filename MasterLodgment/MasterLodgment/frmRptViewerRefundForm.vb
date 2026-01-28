
Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms

Public Class frmRptViewerRefundForm

    Private Sub frmRptViewerRefundForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim pFields As New ParameterFields()
        Dim pField As New ParameterField()
        Dim disVal As New ParameterDiscreteValue()
        Dim rVal As New ParameterRangeValue()

        Dim ireport As New RefundAuthorisation
        ireport.SetDatabaseLogon("ibs", "vaug")
        ' ireport.Refresh()

        Me.CrystalReportViewerRefund.ReportSource = ireport

        pField.ParameterFieldName = "@RefundID"

        disVal.Value = dbtype
        'disVal.Value = CInt(frmRefundform.lblSelID.Text)

        pField.CurrentValues.Add(disVal)

        pFields.Add(pField)
        CrystalReportViewerRefund.ParameterFieldInfo = pFields

    End Sub
End Class