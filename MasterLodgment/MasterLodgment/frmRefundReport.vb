Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms

Public Class frmRefundReport
    Dim startDatte, sdate, edate As DateTime
    Private Sub frmRefundReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub showreport(ByVal startDate As Date, ByVal endDate As Date)


        Dim ConstrData1 As String = cont_string
        Dim Str_ServerName As String = (ConstrData1.Substring(ConstrData1.IndexOf("=") + 1, ConstrData1.IndexOf(";") - ConstrData1.IndexOf("=") - 1)).Trim
        ConstrData1 = ConstrData1.Substring(ConstrData1.IndexOf(";") + 1)
        Dim Str_DatabaseName As String = (ConstrData1.Substring(ConstrData1.IndexOf("=") + 1, ConstrData1.IndexOf(";") - ConstrData1.IndexOf("=") - 1)).Trim
        ConstrData1 = ConstrData1.Substring(ConstrData1.IndexOf(";") + 1)
        Dim Str_UserID As String = (ConstrData1.Substring(ConstrData1.IndexOf("=") + 1, ConstrData1.IndexOf(";") - ConstrData1.IndexOf("=") - 1)).Trim
        ConstrData1 = ConstrData1.Substring(ConstrData1.IndexOf(";") + 1)
        Dim Str_Password As String = (ConstrData1.Substring(ConstrData1.IndexOf("=") + 1, ConstrData1.IndexOf(";") - ConstrData1.IndexOf("=") - 1)).Trim


        MsgBox("" & Str_ServerName & " : " & Str_DatabaseName & " : " & Str_UserID & " : " & Str_Password)

        '  MsgBox()


        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim typeField As New ParameterField()
        Dim StatusVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()
        ' Dim ireport As New AllRefundReport

        Dim repnam As Object = New AllRefundReport
        Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
        Dim tliCurrent As CrystalDecisions.Shared.TableLogOnInfo
        For Each tbCurrent In repnam.Database.Tables
            tliCurrent = tbCurrent.LogOnInfo
            With tliCurrent.ConnectionInfo

                .ServerName = "p-enpower"
                .DatabaseName = "Moneybook_fund"
                .UserID = "ibs"
                .Password = "vaug"

            End With
            tbCurrent.ApplyLogOnInfo(tliCurrent)
        Next tbCurrent
        RefundReportViewer.ReportSource = repnam


        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)

        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)
        RefundReportViewer.ParameterFieldInfo = pFields

        RefundReportViewer.Show()





















        'ireport.SetDatabaseLogon("ibs", "vaug")
        'Me.RefundReportViewer.ReportSource = ireport


        'sField.ParameterFieldName = "@StartDate"
        'sValDate.Value = startDate
        'sField.CurrentValues.Add(sValDate)
        'pFields.Add(sField)


        'eField.ParameterFieldName = "@EndDate"
        'eValDate.Value = endDate
        'eField.CurrentValues.Add(eValDate)
        'pFields.Add(eField)
        'RefundReportViewer.ParameterFieldInfo = pFields


        ''typeField.ParameterFieldName = "@Status"
        ''StatusVal.Value = rtype
        ''typeField.CurrentValues.Add(StatusVal)
        ''pFields.Add(typeField)





    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click


        'startDatte = DateTime.Now
        'sdate = Me.txtStartDate.Value
        'edate = Me.txtEndDate.Value
        'BackgroundWorker1.RunWorkerAsync()
        'Timer1.Start()

        showreport(Me.txtStartDate.Value, Me.txtEndDate.Value)



    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork


        'showreport(sdate, edate)

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        ProgressBar1.Value = 100
        Timer1.Stop()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDatte)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        lblTimer.Text = sTime
        If ProgressBar1.Value = ProgressBar1.Maximum Then
            ProgressBar1.Value = 0
        End If
        ProgressBar1.PerformStep()
    End Sub
End Class