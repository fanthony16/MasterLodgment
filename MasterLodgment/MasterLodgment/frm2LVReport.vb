Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frm2LVReport

    Private Sub frm2LVReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        Dim ireport As New SecondLVReport
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.SecondLevelViewer.ReportSource = ireport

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



        SecondLevelViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click


        Dim rtype As Integer

        If Me.rdEmployer.Checked = True Then

            rtype = 0

        ElseIf Me.rdStaff.Checked = True Then

            rtype = 1

        End If
        showreport(CDate(txtStartDate.Text), CDate(txtEndDate.Text), rtype)

    End Sub
End Class