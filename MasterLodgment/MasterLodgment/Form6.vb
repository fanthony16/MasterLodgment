Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data
Imports System.Data.SqlClient

Public Class Form6

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        ConfigureReport()
    End Sub

    '    Dim pFields As New ParameterFields()
    '    Dim sField As New ParameterField()
    '    Dim sValDate As New ParameterDiscreteValue()
    '    Dim eField As New ParameterField()
    '    Dim eValDate As New ParameterDiscreteValue()

    '    Dim typeField As New ParameterField()
    '    Dim StatusVal As New ParameterDiscreteValue()

    '    Dim rVal As New ParameterRangeValue()

    '    Private crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()



    '    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
    '    End Sub
    '    Private Sub showreport()


    '        Dim crpt As New AllRefundReport

    '        Dim cn As New SqlClient.SqlConnection("data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug")


    '        Dim cmd As New SqlClient.SqlCommand("ml_sp_LodgementRefundReport", cn)
    '        cmd.CommandType = CommandType.StoredProcedure
    '        cmd.Parameters.Add("@StartDate", CDate(Me.txtStartDate.Value))

    '        Dim da As New SqlClient.SqlDataAdapter(cmd)

    '        da.Fill(ds)

    '        crpt.SetDataSource(ds)

    'crw.ReportSource = crpt (crystal report viewer object)

    '        End If



    '    End Sub


    '    Private Sub frmReports_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '        ' This is the report object  

    '      crReportDocument = New AllRefundReport


    '        LoadReport()





    '    End Sub
    '    Private Sub LoadReport()

    '        ' Configure the connection properties  

    '        Dim myConnectionInfo As ConnectionInfo = New ConnectionInfo()

    '        ' Set the server name  

    '        myConnectionInfo.ServerName = "p-enpower"



    '        ' Set the database name  

    '        myConnectionInfo.DatabaseName = "Moneybook_fund"
    '        myConnectionInfo.UserID = "ibs"
    '        myConnectionInfo.Password = "vaug"

    '        ' Use the logged in user credentials  

    '        ' myConnectionInfo.IntegratedSecurity = True


    '        ' Set the database logon for the report  

    '        SetDBLogonForReport(myConnectionInfo, crReportDocument)



    '        ' Set the database logon for the sub reports  

    '        ' SetDBLogonForSubreports(myConnectionInfo, crReportDocument)



    '        ' Set the parameters to be passed to the report  

    '        ' SetReportParameters()


    '        Dim olead As New Data.OleDb.OleDbDataAdapter
    '        Dim dt As New Data.DataTable




    '        cn = New ADODB.Connection
    '        rs = New ADODB.Recordset
    '        openconnection(cn, rs)
    '        com = New ADODB.Command
    '        com.ActiveConnection = cn
    '        com.CommandText = "exec ml_sp_LodgementRefundReport '" & Me.txtStartDate.Value & "','" & Me.txtEndDate.Value & "'"
    '        rs = com.Execute


    '        olead.Fill(dt, rs)
    '        'DataGridView1.DataSource = dt
    '        ' Dim ii As Object = openconnection(cn, rs)

    '        crReportDocument.SetDataSource(dt)


    '        ' Set the Report Viewer's source to be the Report Document  

    '        Me.RefundReportViewer.ReportSource = crReportDocument

    '        sField.ParameterFieldName = "@StartDate"
    '        sValDate.Value = Me.txtStartDate.Value
    '        sField.CurrentValues.Add(sValDate)
    '        pFields.Add(sField)

    '        eField.ParameterFieldName = "@EndDate"
    '        eValDate.Value = Me.txtEndDate.Value
    '        eField.CurrentValues.Add(eValDate)
    '        pFields.Add(eField)
    '        RefundReportViewer.ParameterFieldInfo = pFields

    '        RefundReportViewer.Show()


    '    End Sub

    '    Private Sub SetDBLogonForReport(ByVal myConnectionInfo As ConnectionInfo, ByVal myReportDocument As ReportDocument)

    '        ' The tables that display data in the report  

    '        Dim myTables As Tables = myReportDocument.Database.Tables

    '        ' The login information used to connect to the database  

    '        Dim myTableLogonInfo As TableLogOnInfo



    '        ' Loop through each of the tables found  

    '        For Each myTable As CrystalDecisions.CrystalReports.Engine.Table In myTables

    '            ' Set the login information used to connect to the database  

    '            myTableLogonInfo = myTable.LogOnInfo



    '            ' Set the connection credentials  

    '            myTableLogonInfo.ConnectionInfo = myConnectionInfo



    '            ' Apply this to the table found  

    '            myTable.ApplyLogOnInfo(myTableLogonInfo)



    '        Next




    Private Sub Form6_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ConfigureReport()
    End Sub


    'Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
    '    ConfigureReport()
    'End Sub

    Private Sub ConfigureReport()

        Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        crReportDocument = New AllRefundReport
        Dim myConnectionInfo As ConnectionInfo = New ConnectionInfo()
        myConnectionInfo.DatabaseName = "Moneybook_fund"
        myConnectionInfo.UserID = "ibs"
        myConnectionInfo.Password = "vaug"
        Dim ReportPath As String = "C:\GeneralProject\MasterLodgment\MasterLodgment\MasterLodgment\CrystalReport1.rpt" 'Server.MapPath("CrystalReport1.rpt")

        'Dim ReportPath As String = Server.MapPath("CrystalReport1.rpt")


        ' RefundReportViewer.ReportSource = crReportDocument
        RefundReportViewer.ReportSource = ReportPath

        Dim field1 As ParameterField = Me.RefundReportViewer.ParameterFieldInfo(0)
        Dim field2 As ParameterField = Me.RefundReportViewer.ParameterFieldInfo(1)
        Dim val1 As New ParameterDiscreteValue()
        Dim val2 As New ParameterDiscreteValue()
        'val1.Value = CDate(Me.txtStartDate.Text)
        'val2.Value = CDate(Me.txtEndDate.Text)

        val1.Value = "2012/01/01"
        val2.Value = "2012/06/30"

        field1.CurrentValues.Add(val1)
        field2.CurrentValues.Add(val2)


        SetDBLogonForReport(myConnectionInfo)
        ' End If
    End Sub

    Private Sub SetDBLogonForReport(ByVal myConnectionInfo As ConnectionInfo)
        Dim myTableLogOnInfos As TableLogOnInfos = RefundReportViewer.LogOnInfo()
        For Each myTableLogOnInfo As TableLogOnInfo In myTableLogOnInfos
            myTableLogOnInfo.ConnectionInfo = myConnectionInfo
        Next
    End Sub



End Class