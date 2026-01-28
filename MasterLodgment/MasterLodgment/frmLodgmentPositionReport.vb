Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmLodgmentPositionReport

    Public Sub showreport(ByVal startDate As Date, ByVal endDate As Date, ByVal rtype As Integer)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim typeField As New ParameterField()
        Dim StatusVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentPositionFinance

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

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Dim rtype As Integer

        If Me.rdFull.Checked = True Then

            rtype = 1

        ElseIf Me.rdPart.Checked = True Then

            rtype = 0

        End If
        showreport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), rtype)
        ' generateReport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), rtype)




    End Sub

    Private Sub frmLodgmentPositionReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub generateReport(ByVal date1 As Date, ByVal date2 As Date, ByVal rtype As Integer)

        ' Try

        Dim conString As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
        Dim con As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        con.ConnectionString = conString
        con.Open()

        myComm = con.CreateCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        myComm.CommandText = "ml_sp_LodgmentPosition"
        myComm.CommandType = CommandType.StoredProcedure

        myComm.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
        myComm.Parameters("@StartDate").Value = date1

        myComm.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
        myComm.Parameters("@EndDate").Value = date2

        myComm.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
        myComm.Parameters("@Status").Value = rtype

        'myComm.Parameters.Add(New SqlClient.SqlParameter("@postPeriod", SqlDbType.VarChar, 6))
        'myComm.Parameters("@postPeriod").Value = accPeriod

        daUser.SelectCommand = myComm
        daUser.Fill(dsUser, "lodgmentPosition")
        dtUser = dsUser.Tables("lodgmentPosition")


        ' Me.DataGridView1.DataSource = dtUser
        'DataGridView1.DataSource = dtUser
        'Me.GroupBox3.Text = dtUser.Rows.Count.ToString

        ' Me.DataGridView1.SetDataBinding(dsUser, "lodgmentPosition")




    End Sub

Private Sub rdFull_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdFull.CheckedChanged

End Sub

Private Sub rdPart_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdPart.CheckedChanged

End Sub
End Class