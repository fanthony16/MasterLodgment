Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmUploadedCSVReport

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

      
        showreport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text))



    End Sub

    Private Sub frmUploadedCSVReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Public Sub showreport(ByVal startDate As Date, ByVal endDate As Date)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        'Dim cField As New ParameterField()
        'Dim cVal As New ParameterDiscreteValue()

        'Dim typeField As New ParameterField()
        'Dim StatusVal As New ParameterDiscreteValue()

        'Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentUploadCSVReport
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.LodgmentViewer.ReportSource = ireport

        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)

'ireport.ExportToDisk(ExportFormatType.PortableDocFormat, filePath)

        'typeField.ParameterFieldName = "@Status"
        'StatusVal.Value = rtype
        'typeField.CurrentValues.Add(StatusVal)
        'pFields.Add(typeField)
'ireport.SaveAs()



        'cField.ParameterFieldName = "@ClientID"
        'cVal.Value = clientid
        'cField.CurrentValues.Add(cVal)
        'pFields.Add(cField)



        LodgmentViewer.ParameterFieldInfo = pFields
        'LodgmentViewer.AccessibleDescription

    End Sub
End Class