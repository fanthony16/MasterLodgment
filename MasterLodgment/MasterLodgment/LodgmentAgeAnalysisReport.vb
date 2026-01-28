Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class LodgmentAgeAnalysisReport

    Private Sub LodgmentAgeAnalysisReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' showreport()
        '  Me.ReportViewer1.RefreshReport()
    End Sub

    Public Sub load_grid()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0

            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string

            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dt As New DataTable
            cmdUser = conn.CreateCommand



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4finance", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@date1", SqlDbType.DateTime))
            myCommand.Parameters("@date1").Value = CDate(txtStartDate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@date2", SqlDbType.DateTime))
            myCommand.Parameters("@date2").Value = CDate(txtEndDate.Text)

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dt = dsUser.Tables("ContributionControl")
            'SaveData = dtUser

            ' DataGridView1.DataSource = dtser


            DataGridView1.Columns.Clear()
            DataGridView1.Rows.Clear()
            DataGridView1.ColumnCount = 6
            DataGridView1.AllowUserToAddRows = False
            DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            DataGridView1.Columns(0).HeaderText = "Month / Year"
            DataGridView1.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight

            DataGridView1.Columns(1).HeaderText = "Total Amount"
            DataGridView1.Columns(1).Width = 120
            DataGridView1.Columns(1).DefaultCellStyle.Format = "###,0##.00"
            DataGridView1.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight


            DataGridView1.Columns(2).HeaderText = "Total Reversal"
            DataGridView1.Columns(2).Width = 120
            DataGridView1.Columns(2).DefaultCellStyle.Format = "###,0##.00"
            DataGridView1.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight

            DataGridView1.Columns(3).HeaderText = "Total Refund"
            DataGridView1.Columns(3).Width = 120
            DataGridView1.Columns(3).DefaultCellStyle.Format = "###,0##.00"
            DataGridView1.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight

            DataGridView1.Columns(4).HeaderText = "Total Proccessed"
            DataGridView1.Columns(4).Width = 120
            DataGridView1.Columns(4).DefaultCellStyle.Format = "###,0##.00"
            DataGridView1.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight

            DataGridView1.Columns(5).HeaderText = "Total Outstanding"
            DataGridView1.Columns(5).Width = 120
            DataGridView1.Columns(5).DefaultCellStyle.Format = "###,0##.00"
            DataGridView1.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
           

            ' For counter = 0 To dt.Rows.Count
            Dim counter As Integer = 0
            Do While counter < dt.Rows.Count
                '     dt.Rows(counter).Item("Description")
                Dim row As Object() = New Object() {dt.Rows(counter).Item(0), dt.Rows(counter).Item(1), dt.Rows(counter).Item(2), dt.Rows(counter).Item(3), dt.Rows(counter).Item(4), dt.Rows(counter).Item(5)}
                DataGridView1.Rows.Add(row)

                'If dt.Rows(counter).Item("EmployerName") Is DBNull.Value Then
                '    gridFiles.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
                'End If

                'If dt.Rows(counter).Item("SchedulePath") Is DBNull.Value = False Then
                '    gridFiles.Rows(counter).DefaultCellStyle.ForeColor = Color.Green
                'End If

                counter = counter + 1

            Loop


           
         
         

           
          
           
           
           
           
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Public Sub showreport(ByVal sDate As Date, ByVal eDate As Date, ByVal status As Integer)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim typeField As New ParameterField()
        Dim sVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentOutstandingAgeAnalysis
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.CrystalReportViewer1.ReportSource = ireport


        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = sDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = eDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)

        typeField.ParameterFieldName = "@Status"
        sVal.Value = status
        typeField.CurrentValues.Add(sVal)
        pFields.Add(typeField)

        CrystalReportViewer1.ParameterFieldInfo = pFields


    End Sub

    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click

       
        Dim status As Integer
       
        If Me.rdAll.Checked = True Then
            status = 1
        ElseIf Me.rd30.Checked = True Then
            status = 2
        ElseIf Me.rd60.Checked = True Then
            status = 3
        ElseIf Me.rd90.Checked = True Then
            status = 4
        ElseIf Me.rdAbove.Checked = True Then
            status = 5
        End If

      
        showreport(CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), status)
        load_grid()
       
    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub
End Class