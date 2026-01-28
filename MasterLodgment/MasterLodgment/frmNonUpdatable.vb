Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmNonUpdatable

    Private Sub frmNonUpdatable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        'Dim pFields As New ParameterFields()
        'Dim pField As New ParameterField()
        'Dim disValDate As New ParameterDiscreteValue()
        'Dim ireport As New AutoUpdateException
        'ireport.SetDatabaseLogon("ibs", "vaug")
        'Me.NonUpdatableViewer.ReportSource = ireport
        'pField.ParameterFieldName = "@ProcessedDate"
        'disValDate.Value = CDate(processDate)
        'pField.CurrentValues.Add(disValDate)
        'pFields.Add(pField)
        'NonUpdatableViewer.ParameterFieldInfo = pFields



      

    End Sub



    Public Sub showReport(ByVal pDate As Date)
        Dim ireport As New AutoUpdateException
        'cryRpt.Load("c:\testing.rpt")
        ireport.SetDatabaseLogon("ibs", "vaug")
        Dim crParameterFieldDefinitions As ParameterFieldDefinitions
        Dim crParameterFieldDefinition As ParameterFieldDefinition
        Dim crParameterValues As New ParameterValues
        Dim crParameterDiscreteValue As New ParameterDiscreteValue

        crParameterDiscreteValue.Value = CDate(processDate)
        crParameterFieldDefinitions = ireport.DataDefinition.ParameterFields()
        crParameterFieldDefinition = crParameterFieldDefinitions.Item("@ProcessedDate")
        crParameterValues = crParameterFieldDefinition.CurrentValues

        crParameterValues.Clear()
        crParameterValues.Add(crParameterDiscreteValue)
        crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

        NonUpdatableViewer.ReportSource = ireport
        NonUpdatableViewer.Refresh()

    End Sub

    Private Sub NonUpdatableViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NonUpdatableViewer.Load

    End Sub
End Class