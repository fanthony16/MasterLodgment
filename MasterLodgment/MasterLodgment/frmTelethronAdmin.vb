Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Imports System.Text
Public Class frmTelethronAdmin
    Dim lblID As New ArrayList
    Dim dt1 As DataTable, dt2 As DataTable, dt3 As DataTable
    Private Sub frmTelethronAdmin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        getCallAgent()
        getCallBackList()
        getCallDelayList()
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

        Dim ireport As New Telethon
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.tellReportViewer.ReportSource = ireport

        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)


        'typeField.ParameterFieldName = "@Status"
        'StatusVal.Value = rtype
        'typeField.CurrentValues.Add(StatusVal)
        'pFields.Add(typeField)


        'cField.ParameterFieldName = "@ClientID"
        'cVal.Value = clientid
        'cField.CurrentValues.Add(cVal)
        'pFields.Add(cField)



        tellReportViewer.ParameterFieldInfo = pFields



    End Sub
    Private Sub getCallAgent()

        ' Dim emp As String = "%" & Me.txtSearchClient.Text & "%"
        Me.cbAgents.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT distinct agentname from tblCallHistory order by agentname"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "AgentList")
            dtUser = dsUser.Tables("AgentList")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbAgents.Items.Add(dtUser.Rows(i).Item(0))
            Next
            Me.cbAgents.Items.Add("ALL")
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub getCallBackList()

        Dim conn As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        Try
            cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "select AgentName,txtIDno,CallDate ,* from  dbo.tblCallHistory a where CallMeBack = 1 and (select COUNT(*) from tblCallHistory b, tblPINs a where b.txtIDno = a.txtIDno and CallMeBack = 0 and CallStatus = 6 ) = 0"


            cmdUser.CommandText = "select AgentName,b.txtIDno,CallDate  from  dbo.tblCallHistory a, tblPINs b where a.txtidno = b.txtidno and b.CallMeBack = 1 "

            cmdUser.CommandType = CommandType.Text

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "teleCallBack")
            dtUser = dsUser.Tables("teleCallBack")
            ' Me.lblComplaints.Text = dtUser.Rows(0).Item(2)
            gridCallBack.SetDataBinding(dsUser, "teleCallBack")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "telethonReport"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "AgentName"
                .HeaderText = "Agent Name"
                .Width = 100
            End With

            With aCol1
                .MappingName = "txtIDno"
                .HeaderText = "Pencom PIN"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "CallDate"
                .HeaderText = "Call Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridCallBack.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridCallBack.TableStyles.Add(aGridTableStyle)


            Else

            End If

            'Me.getDataUpdateRequest(0)
            'Me.getComplaints(0)
            'Me.getComments(0)
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub



    Private Sub getCallDelayList()

        Dim conn As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select cast (0 as bit) as BoolColumn,Comments,(select case when CallStatus = 1 then 'Dropped' when CallStatus = 2 then 'Out Of coverage' when CallStatus = 3 then 'Switched Off' when CallStatus = 4 then 'Invalid Number' when CallStatus = 5 then 'Number Busy' when CallStatus = 6 then 'Valid' else 'None' end) as [CallStatus],AgentName,a.txtIDno,CallDate , (select txtcellphone from enpower.dbo.tblpeople where txtidno = a.txtidno) as PhoneNo, * from  dbo.tblCallHistory a, tblPINS b where  a.txtidno = b.txtidno and b.delayrecord = 1"
            cmdUser.CommandType = CommandType.Text

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "teleCallDelay")
            dtUser = dsUser.Tables("teleCallDelay")
            ' Me.lblComplaints.Text = dtUser.Rows(0).Item(2)
            gridCallDelay.SetDataBinding(dsUser, "teleCallDelay")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "teleCallDelay"

            Dim aCol0 As New DataGridBoolColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
            End With

            With aCol1
                .MappingName = "txtIDno"
                .HeaderText = "Pencom PIN"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "CallDate"
                .HeaderText = "Call Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With

            With aCol3
                .MappingName = "Comments"
                .HeaderText = "Comments"
                .Alignment = HorizontalAlignment.Left
                .Width = 100
            End With

            With aCol4
                .MappingName = "Callstatus"
                .HeaderText = "Call Status"
                .Alignment = HorizontalAlignment.Left
                .Width = 100
            End With

            With aCol5
                .MappingName = "AgentName"
                .HeaderText = "Agent Name"
                .Alignment = HorizontalAlignment.Left
                .Width = 100
            End With
            With aCol6
                .MappingName = "PhoneNo"
                .HeaderText = "PhoneNo"
                .Alignment = HorizontalAlignment.Left
                .Width = 100
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridCallDelay.TableStyles.Count <= 0 Then

                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridCallDelay.TableStyles.Add(aGridTableStyle)

            Else

            End If




         
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub




    Private Sub getReports_state_stat()


        Dim conn As New SqlClient.SqlConnection

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()


        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "get_tele_callStatistics1"
            cmdUser.CommandType = CommandType.StoredProcedure


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            cmdUser.Parameters("@StartDate").Value = CDate(Me.txtStartDate.Text)


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
            cmdUser.Parameters("@EndDate").Value = CDate(Me.txtEndDate.Text)

            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            cmdUser.Parameters("@Status").Value = 1

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "telethonReport")
            dtUser = dsUser.Tables("telethonReport")
            Me.lblComplaints.Text = dtUser.Rows(0).Item(2)
            gridCallLocation.SetDataBinding(dsUser, "telethonReport")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "telethonReport"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "Location"
                .HeaderText = "State"
            End With

            With aCol1
                .MappingName = "Total_Complaints"
                .HeaderText = "Total Complaints"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "Percen_Tage"
                .HeaderText = "Percentage"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridCallLocation.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridCallLocation.TableStyles.Add(aGridTableStyle)


            Else

            End If




            Me.getDataUpdateRequest(0)
            Me.getComplaints(0)
            Me.getComments(0)
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub getReports_agent_stat()


        Dim conn As New SqlClient.SqlConnection

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()


        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "get_tele_callStatistics1"
            cmdUser.CommandType = CommandType.StoredProcedure


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            cmdUser.Parameters("@StartDate").Value = CDate(Me.txtStartDate.Text)


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
            cmdUser.Parameters("@EndDate").Value = CDate(Me.txtEndDate.Text)

            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            cmdUser.Parameters("@Status").Value = 0

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "telethonReport")
            dtUser = dsUser.Tables("telethonReport")
            ' Me.lblComplaints.Text = dtUser.Rows(0).Item(2)
            gridAgentSummary.SetDataBinding(dsUser, "telethonReport")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "telethonReport"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "agentname"
                .HeaderText = "Agent Name"
            End With

            With aCol1
                .MappingName = "Dropped Call"
                .HeaderText = "Total Dropped Call"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol2
                .MappingName = "Out Of Coverage"
                .HeaderText = "Total Out Of Coverage"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With

            With aCol3
                .MappingName = "Switched Off"
                .HeaderText = "Total Switched Off"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With

            With aCol4
                .MappingName = "Invalid Number"
                .HeaderText = "Total Invalid Number"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With

            With aCol5
                .MappingName = "Number Busy"
                .HeaderText = "Total Number Busy"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With

            With aCol6
                .MappingName = "Valid Call"
                .HeaderText = "Total Valid Call"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridAgentSummary.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridAgentSummary.TableStyles.Add(aGridTableStyle)


            Else

            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub


    Private Sub getRequestSummary()


        Dim conn As New SqlClient.SqlConnection

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()


        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "get_tele_callStatistics1"
            cmdUser.CommandType = CommandType.StoredProcedure


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            cmdUser.Parameters("@StartDate").Value = CDate(Me.txtStartDate.Text)


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
            cmdUser.Parameters("@EndDate").Value = CDate(Me.txtEndDate.Text)

            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            cmdUser.Parameters("@Status").Value = 2

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "telethonReport")
            dtUser = dsUser.Tables("telethonReport")
            ' Me.lblComplaints.Text = dtUser.Rows(0).Item(2)
            gridRequestSummary.SetDataBinding(dsUser, "telethonReport")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "telethonReport"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            


            With aCol0
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol1
                .MappingName = "Total"
                .HeaderText = "Total"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
            End With

            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridRequestSummary.TableStyles.Count <= 0 Then

                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridRequestSummary.TableStyles.Add(aGridTableStyle)

            Else

            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try


        conn.Close()

    End Sub




    Private Sub getReports()


        Dim conn As New SqlClient.SqlConnection

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()


        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "get_telethon_report"
            cmdUser.CommandType = CommandType.StoredProcedure

            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@AgentCode", SqlDbType.VarChar))
            cmdUser.Parameters("@AgentCode").Value = cbAgents.Text


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@CallStatus", SqlDbType.VarChar))
            cmdUser.Parameters("@CallStatus").Value = Me.cbCallStatus.Text


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@Category", SqlDbType.VarChar))
            cmdUser.Parameters("@Category").Value = Me.cbCategory.Text


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
            cmdUser.Parameters("@StartDate").Value = CDate(Me.txtStartDate.Text)


            cmdUser.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
            cmdUser.Parameters("@EndDate").Value = CDate(Me.txtEndDate.Text)

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "telethonReport")
            dtUser = dsUser.Tables("telethonReport")
            dt1 = dtUser
            gridCalls.SetDataBinding(dsUser, "telethonReport")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "telethonReport"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn
            Dim aCol8 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "Call_ID"
                .HeaderText = "Call ID"
            End With

            With aCol1
                .MappingName = "txtIDno"
                .HeaderText = "Pencom PIN"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "CDate"
                .HeaderText = "Call Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 100
            End With


            With aCol3
                .MappingName = "CallMeBack"
                .HeaderText = "Call Me Back"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol4
                .MappingName = "VisitMe"
                .HeaderText = "Visit Me"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "CallStatuss"
                .HeaderText = "Call Status"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol6
                .MappingName = "Comments"
                .HeaderText = "Call Category"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol7
                .MappingName = "AgentName"
                .HeaderText = "Agent Name"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol8
                .MappingName = "CallDuration"
                .HeaderText = "Call Duration"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol7)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol8)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridCalls.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridCalls.TableStyles.Add(aGridTableStyle)


            Else

            End If




            Me.getDataUpdateRequest(0)
            Me.getComplaints(0)
            Me.getComments(0)
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub getComplaints(ByVal callID As Integer)

        Dim conn As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select txtidno,description from tblComplaints where fkiCallID = '" & callID & "'"
            cmdUser.CommandType = CommandType.Text
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Complaints")
            dtUser = dsUser.Tables("Complaints")
            '  gridComplaints.DataSource = dtUser


            gridComplaints.SetDataBinding(dsUser, "Complaints")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Complaints"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "txtidno"
                .HeaderText = "Pencom PIN"
                .Width = 150
            End With

            With aCol1
                .MappingName = "description"
                .HeaderText = "Complaints"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '

            If gridComplaints.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridComplaints.TableStyles.Add(aGridTableStyle)


            Else
            End If




        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub


    Private Sub getComments(ByVal callID As Integer)

        Dim conn As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        ' conn = GetConnect()
        Try

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select  txtidno,description from tblComments where fkiCallID = '" & callID & "'"
            cmdUser.CommandType = CommandType.Text
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Comments")
            dtUser = dsUser.Tables("Comments")

            gridComments.SetDataBinding(dsUser, "Comments")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Comments"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn


            With aCol0
                .MappingName = "txtidno"
                .HeaderText = "Pencom PIN"
                .Width = 150
            End With

            With aCol1
                .MappingName = "description"
                .HeaderText = "Commments"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridComments.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridComments.TableStyles.Add(aGridTableStyle)
                ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

                '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

            Else
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()




    End Sub



    Private Sub getDataUpdateRequest(ByVal callID As Integer)


        Dim conn As New SqlClient.SqlConnection

        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select txtidno,fieldrequest,fielddata,address1,address2,address3,LGA,State from tblCallDataUpdateRequest where fkiCallID = '" & callID & "'"
            cmdUser.CommandType = CommandType.Text
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "UpdateRequest")
            dtUser = dsUser.Tables("UpdateRequest")

            '  Me.gridUpdateRequest.DataSource = dtUser


            gridUpdateRequest.SetDataBinding(dsUser, "UpdateRequest")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "UpdateRequest"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "txtidno"
                .HeaderText = "Pencom PIN"
                .Width = 150
            End With

            With aCol1
                .MappingName = "fieldrequest"
                .HeaderText = "Field Request"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "fielddata"
                .HeaderText = "Value"
                .Width = 200
                .Alignment = HorizontalAlignment.Left
            End With


            With aCol3
                .MappingName = "address1"
                .HeaderText = "Address1"
                .Width = 200
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol4
                .MappingName = "address2"
                .HeaderText = "Address2"
                .Width = 200
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol5
                .MappingName = "address3"
                .HeaderText = "Address3"
                .Width = 200
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol6
                .MappingName = "LGA"
                .HeaderText = "Local Govt. Area"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol7
                .MappingName = "State"
                .HeaderText = "State"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '

            If gridUpdateRequest.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridUpdateRequest.TableStyles.Add(aGridTableStyle)


            Else
            End If


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()




    End Sub


    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
        If Me.cbAgents.Text = "" Or Me.cbCallStatus.Text = "" Or Me.cbCategory.Text = "" Then
            MsgBox("Please Select the Report Parameters", MsgBoxStyle.Information, "Telethon")
            Exit Sub
        Else
            getReports()
            getReports_state_stat()
            getReports_agent_stat()
            getRequestSummary()
            showreport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text))
        End If

    End Sub

    Private Sub cbAgents_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbAgents.SelectedIndexChanged

    End Sub

    Private Sub gridCalls_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridCalls.CurrentCellChanged

        Try


            Dim row As Integer = gridCalls.CurrentRowIndex
            If gridCalls.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else

                Me.getComments(CInt(gridCalls.Item(row, 0)))
                Me.getComplaints(CInt(gridCalls.Item(row, 0)))
                Me.getDataUpdateRequest(CInt(Me.gridCalls.Item(row, 0)))

            End If
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

   
    Private Sub gridCalls_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridCalls.Navigate

    End Sub

    Private Sub gridCallDelay_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridCallDelay.CurrentCellChanged

        Try
            Dim row As Integer = gridCallDelay.CurrentRowIndex
            gridCallDelay.Item(row, 0) = True
            If gridCallDelay.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            Me.lblPIN.Text = gridCallDelay.Item(row, 1)

            If lblID.Contains(Me.lblPIN.Text) = True Then
                gridCallDelay.Item(row, 0) = False
                Dim indx As Integer = lblID.IndexOf(lblPIN.Text)
                lblID.RemoveAt(indx)
                Exit Sub
            End If

            lblID.Add(Me.lblPIN.Text)


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridCallDelay_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridCallDelay.Navigate

    End Sub

    Private Sub btnRelease_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRelease.Click

        lblID.TrimToSize()
        If MsgBox("You have Selected" & " " & lblID.Count & " " & "Lodgment to be Merged..", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            If lblID.Count <= 0 Then
                Exit Sub
            End If
        Else
            Exit Sub
        End If

        If MsgBox("Are Sure of the Selected Items !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        Else
            Exit Sub
        End If



        Try
            Dim logMtId As Integer = 0
            Dim aridx As Integer = 0
            Do While aridx < lblID.Count
                'logMtId = lblID(aridx)
                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                cont_string = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"


                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon

                'tblpins

                myComm.CommandText = "update tblpins set delayrecord = 0 where txtidno = '" & lblID(0) & "'"

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()

                aridx = aridx + 1
            Loop
            MsgBox("Lodgment Merged Successfully...", , "MasterLodgment Client")
           
            lblID.Clear()
            getCallDelayList()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    Private Sub lnkSave1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave1.LinkClicked

        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New StringBuilder
                Dim i As Integer = 0

                myWriter.Write(dt1.Columns(0).ColumnName & ",")
                myWriter.Write(dt1.Columns(1).ColumnName & ",")
                myWriter.Write(dt1.Columns(7).ColumnName & ",")
                myWriter.Write(dt1.Columns(3).ColumnName & ",")
                myWriter.Write(dt1.Columns(4).ColumnName & ",")
                myWriter.Write(dt1.Columns(5).ColumnName & ",")
                myWriter.Write(dt1.Columns(12).ColumnName & ",")
                myWriter.Write(dt1.Columns(8).ColumnName & ",")
                myWriter.Write(dt1.Columns(10).ColumnName)


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < dt1.Rows.Count
                    myWriter.Write(dt1.Rows(i).Item("Call_ID").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("AgentName").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("txtIDno").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("CDate").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("CallMeBack").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("VisitMe").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("CallStatuss").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("Comments").ToString() & ",")
                    myWriter.Write(dt1.Rows(i).Item("CallDuration").ToString())

                    myWriter.Write(myWriter.NewLine)

                    i = i + 1
                Loop

                myWriter.Close()
                MsgBox("Record Exported Successfully")

            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If

    End Sub
End Class