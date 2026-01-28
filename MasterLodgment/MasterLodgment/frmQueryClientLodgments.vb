Public Class frmQueryClientLodgments

    Private Sub frmQueryClientLodgments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.rdAllClients.Checked = True
        Me.rdPerClient.Checked = False
        Me.lblSearch.Enabled = False
        Me.lblClientName.Enabled = False
        Me.txtSearchClient.Enabled = False
        Me.cbEmployer.Enabled = False
        Me.rdRemitted.Checked = True
        Me.rdUnremitted.Checked = False
        Me.rdRemitted.Enabled = True
        Me.rdUnremitted.Enabled = True
        Me.cbSales.Enabled = False
        load_team()
    End Sub
    Private Sub load_team()
        Dim arrteam As New ArrayList
        Dim i As Integer = 0
        arrteam = getTeamhead()
        Do While i < arrteam.Count
            cbSales.Items.Add(arrteam.Item(i))
            i = i + 1
        Loop
    End Sub
    Private Sub delete_table()
        Try
            Dim conn As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            conn.ConnectionString = cont_string
            conn.Open()
            myComm.CommandText = "delete from ClientLodgmentReport2"
            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()
            conn.Close()

            If Me.rdUnremitted.Checked = True Then
                load_gridd()
            Else
                'load_grid()
                load_grid_new()

            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Public Sub load_gridd()
        Try

            'getting lodgment detail from masterlodgment

            Dim sql As String = ""
            Dim ttotal As Double = 0
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim i As Integer = 0
            cmdUser = conn.CreateCommand

            



            'If Me.rdSaleRep.Checked = True Then


            '    sql = "select pkiClientID from SaleAccount where teamCode = '" & Me.lblRepID.Text & "' and isEnrolled = 1 and pkiClientID not in (select  Employer_Code from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Employer_Code is not null)"

            'ElseIf Me.rdAllClients.Checked = True Then

            '    sql = "select pkiClientID from SaleAccount where isEnrolled = 1 and pkiClientID not in (select  Employer_Code from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Employer_Code is not null)"

            'ElseIf Me.rdPerClient.Checked = True Then

            '    sql = "select pkiClientID from SaleAccount where isEnrolled = 1 and pkiClientID = '" & Me.lblClientID.Text & "' and pkiClientID not in (select  Employer_Code from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Employer_Code is not null)"


            'End If


            'If Me.rdSaleRep.Checked = True Then


            '    sql = "select employer_code,(select txtclientname from tblclients where pkiclientid = employer_code) as Employer_Name, (select count(*) from contributioncontrol where employer_code = a.employer_code) as [Total lodgment],(select min(valuedate) from contributioncontrol where employer_code = a.employer_code) as [First Payment Date],(select max(valuedate) from contributioncontrol where employer_code = a.employer_code) as [Last Payment Date] from contributioncontrol a where isnull(employer_code,'')<>''group by employer_code order by (select count(*) from contributioncontrol where employer_code = a.employer_code) asc"

            'ElseIf Me.rdAllClients.Checked = True Then

            '    sql = "select employer_code,(select txtclientname from tblclients where pkiclientid = employer_code) as Employer_Name, (select count(*) from contributioncontrol where employer_code = a.employer_code) as [Total lodgment],(select min(valuedate) from contributioncontrol where employer_code = a.employer_code) as [First Payment Date],(select max(valuedate) from contributioncontrol where employer_code = a.employer_code) as [Last Payment Date] from contributioncontrol a where isnull(employer_code,'')<>''group by employer_code order by (select count(*) from contributioncontrol where employer_code = a.employer_code) asc"

            'ElseIf Me.rdPerClient.Checked = True Then

            '    sql = "select employer_code,(select txtclientname from tblclients where pkiclientid = employer_code) as Employer_Name, (select count(*) from contributioncontrol where employer_code = a.employer_code) as [Total lodgment],(select min(valuedate) from contributioncontrol where employer_code = a.employer_code) as [First Payment Date],(select max(valuedate) from contributioncontrol where employer_code = a.employer_code) as [Last Payment Date] from contributioncontrol a where isnull(employer_code,'')<>''group by employer_code order by (select count(*) from contributioncontrol where employer_code = a.employer_code) asc"



            'End If








            cmdUser.CommandText = "select employer_code,(select txtclientname from Enpower_midas.dbo.tblclients where pkiclientid = employer_code) as Employer_Name, (select count(*) from contributioncontrol where employer_code = a.employer_code) as [Total lodgment],(select min(valuedate) from contributioncontrol where employer_code = a.employer_code) as [First Payment Date],(select max(valuedate) from contributioncontrol where employer_code = a.employer_code) as [Last Payment Date] from contributioncontrol a where isnull(employer_code,'')<>''group by employer_code order by (select count(*) from contributioncontrol where employer_code = a.employer_code) asc"
            cmdUser.CommandType = CommandType.Text
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "contributioncontrol")
            dtUser = dsUser.Tables("contributioncontrol")
            DataGrid2.SetDataBinding(dsUser, "contributioncontrol")

            'If dtUser.Rows.Count < 1 Then
            '    MsgBox("No Client For the specified Period...", , "Master Lodgment")
            'End If

            'Do While i < dtUser.Rows.Count

            ' Dim localAmt As Double = dtUser.Rows(i).Item("LocalAmount")
            ' Dim BalAmt As Double = dtUser.Rows(i).Item("Balance")
            ' Dim ProcessedAmt As Double = dtUser.Rows(i).Item("Processed_Fund")
            ' Dim OutstandingAmt As Double = dtUser.Rows(i).Item("Oustanding")
            '   lblClientID.Text = dtUser.Rows(i).Item("pkiClientID").ToString
            'getting client's name from enpower
            'Dim sqll As String = ""
            'Dim connn As New SqlClient.SqlConnection
            'connn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
            'connn.Open()
            'Dim myComu As New SqlClient.SqlCommand
            'Dim da As New SqlClient.SqlDataAdapter
            'Dim ds As New DataSet
            'Dim dt As New DataTable
            'Dim i As Integer = 0
            'myComu = connn.CreateCommand
            'sqll = "select txtClientName from Enpower_midas.dbo.tblclients where pkiClientID = '" & Me.lblClientID.Text & " '"
            'myComu.CommandText = sqll
            'da.SelectCommand = myComu
            'da.Fill(ds, "tblClients")
            'dt = ds.Tables("tblClients")
            'Dim employername As String = dt.Rows(0).Item(0).ToString
            'employername = employername.Replace("'", " ")
            'If employername.Length > 100 Then
            '    employername = employername.Remove(100, employername.Length - 100)
            'Else
            '    connn.Close()
            'End If
            'Dim myComm As New SqlClient.SqlCommand
            'Dim de As New SqlClient.SqlDataAdapter
            'myComm.Connection = conn
            'myComm.CommandText = "insert into ClientLodgmentReport2 ( Employer_Name )values('" & employername & "')"
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = conn
            'myComm.ExecuteNonQuery()
            'i = i + 1
            'Loop


            'Dim csql As String = ""
            'Dim cndUser As New SqlClient.SqlCommand
            'Dim dnaUser As New SqlClient.SqlDataAdapter
            'Dim dnsUser As New DataSet
            'Dim dntUser As New DataTable
            ''  Dim i As Integer = 0
            'cndUser = conn.CreateCommand
            'csql = "select  * from ClientLodgmentReport2 order by 1 "
            'cndUser.CommandText = csql
            'dnaUser.SelectCommand = cndUser
            'dnaUser.Fill(dnsUser, "ClientLodgmentReport2")
            'dntUser = dnsUser.Tables("ClientLodgmentReport2")
            'DataGrid2.SetDataBinding(dnsUser, "ClientLodgmentReport2")

            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Public Sub load_grid_new()


        Dim mycmd As New SqlClient.SqlCommand
        Dim con As New SqlClient.SqlConnection
        Dim dsUser As DataSet
        Dim dtUser As New DataTable
        con.ConnectionString = cont_string
        con.Open()
        mycmd.CommandTimeout = 3000
        mycmd = con.CreateCommand
        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        MyDataAdapter = New SqlClient.SqlDataAdapter("ml_sp_getClientlodgement", con)
        MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure



        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date1", _
             SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date1").Value = txtStartDate.Text


        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date2", _
            SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date2").Value = txtEndDate.Text


        If Me.rdAllClients.Checked = True Then

            MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@clientid", _
                       SqlDbType.Int))
            MyDataAdapter.SelectCommand.Parameters("@clientid").Value = CInt(0)

            MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@teamCode", _
                       SqlDbType.Int))
            MyDataAdapter.SelectCommand.Parameters("@teamCode").Value = CInt(0)


        ElseIf Me.rdPerClient.Checked = True Then

            MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@clientid", _
                      SqlDbType.Int))
            MyDataAdapter.SelectCommand.Parameters("@clientid").Value = CInt(Me.lblClientID.Text)

            MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@teamCode", _
                     SqlDbType.Int))
            MyDataAdapter.SelectCommand.Parameters("@teamCode").Value = CInt(0)

        ElseIf Me.rdSaleRep.Checked = True Then

            MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@clientid", _
                     SqlDbType.Int))
            MyDataAdapter.SelectCommand.Parameters("@clientid").Value = CInt(0)

            MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@teamCode", _
                     SqlDbType.Int))
            MyDataAdapter.SelectCommand.Parameters("@teamCode").Value = CInt(Me.lblRepID.Text)

        Else
        End If


        dsUser = New DataSet()
        MyDataAdapter.Fill(dsUser, "ClientLodgment")
        dtUser = dsUser.Tables("ClientLodgment")
        DataGrid2.SetDataBinding(dsUser, "ClientLodgment")
        Dim i As Integer = 0
        Dim BalAmt, OutAmt As Double
        Do While i < dtUser.Rows.Count

            BalAmt = BalAmt + dtUser.Rows(i).Item("Lodgement")
            OutAmt = OutAmt + dtUser.Rows(i).Item("UnProcessed")
            i = i + 1
        Loop

        txtotalodgment.Text = Format(BalAmt, "###,0##.00")
        txtotalOutstanding.Text = Format(OutAmt, "###,0##.00")
        lblCount.Text = dtUser.Rows.Count.ToString


        con.Close()
        con = Nothing



    End Sub


    Public Sub load_grid()
        Try

            'getting lodgment detail from masterlodgment

            Dim sql As String = ""
            Dim ttotal As Double = 0
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim i As Integer = 0
            cmdUser = conn.CreateCommand

            If Me.rdPerClient.Checked = True Then

                sql = "select  * from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Employer_Code = '" & Me.lblClientID.Text & "' "

            ElseIf Me.rdAllClients.Checked = True Then
                sql = "select  * from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Employer_Code is not null order by Employer_Code"


            ElseIf Me.rdSaleRep.Checked = True Then

                sql = "select  * from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and Employer_Code is not null and Employer_Code in (select pkiClientID from SaleAccount where teamCode ='" & Me.lblRepID.Text & "') "

            End If
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            If dtUser.Rows.Count < 1 Then
                MsgBox("No Remittance For the specified Period...", , "Master Lodgment")
            End If
            Dim logdmentID As Integer
            Dim valuedate As Date
            Dim localAmt As Double
            Dim BalAmt, bal As Double
            Dim ProcessedAmt, proAmt As Double
            Dim OutstandingAmt, OutAmt As Double

            Do While i < dtUser.Rows.Count
                logdmentID = dtUser.Rows(i).Item("ID_JournalDetail")
                valuedate = dtUser.Rows(i).Item("ValueDate")
                localAmt = dtUser.Rows(i).Item("LocalAmount")
                BalAmt = dtUser.Rows(i).Item("Balance")
                ProcessedAmt = dtUser.Rows(i).Item("Processed_Fund")
                OutstandingAmt = dtUser.Rows(i).Item("Oustanding")
                lblClientID.Text = dtUser.Rows(i).Item("Employer_Code").ToString
                bal = bal + dtUser.Rows(i).Item("Balance")
                proAmt = proAmt + dtUser.Rows(i).Item("Processed_Fund")
                OutAmt = OutAmt + dtUser.Rows(i).Item("Oustanding")

                'getting client's name from enpower
                Dim sqll As String = ""
                Dim connn As New SqlClient.SqlConnection
                connn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
                connn.Open()
                Dim myComu As New SqlClient.SqlCommand
                Dim da As New SqlClient.SqlDataAdapter
                Dim ds As New DataSet
                Dim dt As New DataTable
                'Dim i As Integer = 0
                myComu = connn.CreateCommand
                sqll = "select txtClientName from Enpower_midas.dbo.tblclients where pkiClientID = '" & Me.lblClientID.Text & " '"
                myComu.CommandText = sqll
                da.SelectCommand = myComu
                da.Fill(ds, "tblClients")
                dt = ds.Tables("tblClients")
                Dim employername As String = dt.Rows(0).Item(0).ToString
                If employername.Length > 100 Then
                    employername = employername.Remove(100, employername.Length - 100)
                Else
                    connn.Close()
                End If
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myComm.Connection = conn
                myComm.CommandText = "insert into ClientLodgmentReport ( Employer_Name,Employer_Code ,LocalAmount,Balance,Processed_Fund,Oustanding,ValueDate,LogdmentID)values('" & employername & "','" & Me.lblClientID.Text & "','" & localAmt & "','" & BalAmt & "','" & ProcessedAmt & "','" & OutstandingAmt & "','" & valuedate & "','" & logdmentID & "')"
                myComm.CommandType = CommandType.Text
                myComm.Connection = conn
                myComm.ExecuteNonQuery()
                i = i + 1

            Loop









            Dim csql As String = ""
            Dim cndUser As New SqlClient.SqlCommand
            Dim dnaUser As New SqlClient.SqlDataAdapter
            Dim dnsUser As New DataSet
            Dim dntUser As New DataTable
            '  Dim i As Integer = 0
            cndUser = conn.CreateCommand
            csql = "select  * from ClientLodgmentReport order by 1 "


            cndUser.CommandText = csql
            dnaUser.SelectCommand = cndUser
            dnaUser.Fill(dnsUser, "ClientLodgmentReport")
            dntUser = dnsUser.Tables("ClientLodgmentReport")

            DataGrid2.SetDataBinding(dnsUser, "ClientLodgmentReport")

            ''DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            'Dim aGridTableStyle As New DataGridTableStyle
            'aGridTableStyle.MappingName = "ClientLodgmentReport"
            'Dim aCol0 As New DataGridTextBoxColumn
            'Dim aCol1 As New DataGridTextBoxColumn
            'Dim aCol2 As New DataGridTextBoxColumn
            'Dim aCol3 As New DataGridTextBoxColumn
            'Dim aCol4 As New DataGridTextBoxColumn
            'Dim aCol5 As New DataGridTextBoxColumn
            'Dim aCol6 As New DataGridTextBoxColumn

            'With aCol5
            '    .MappingName = "LogdmentID"
            '    .HeaderText = "LogdmentID"
            '    .Width = 50
            '    .Alignment = HorizontalAlignment.Center
            'End With
            'With aCol6
            '    .MappingName = "ValueDate"
            '    .HeaderText = "ValueDate"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Center
            'End With
            'With aCol0
            '    .MappingName = "Employer_Name"
            '    .HeaderText = "Client's Name"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Left
            'End With
            'With aCol1
            '    .MappingName = "LocalAmount"
            '    .HeaderText = "Remitted Amount"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Right
            '    .Format = ("###,0##.00")
            'End With

            'With aCol2
            '    .MappingName = "Balance"
            '    .HeaderText = "Net Remittance"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Right
            '    .Format = ("###,0##.00")
            'End With

            'With aCol3
            '    .MappingName = "Processed_Fund"
            '    .HeaderText = "Uploaded Amount"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Right
            '    .Format = ("###,0##.00")
            'End With
            'With aCol4
            '    .MappingName = "Oustanding"
            '    .HeaderText = "Outstanding Amount"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Right
            '    .Format = ("###,0##.00")

            'End With


            'With aGridTableStyle.GridColumnStyles
            '    .Add(aCol5)
            '    .Add(aCol6)
            '    .Add(aCol0)
            '    .Add(aCol1)
            '    .Add(aCol2)
            '    .Add(aCol3)
            '    .Add(aCol4)

            'End With
            ''
            '' Add the GridColumnStyles to the aGridTableStyle.
            ''
            'If DataGrid2.TableStyles.Count <= 0 Then
            '    DataGrid2.TableStyles.Add(aGridTableStyle)
            'Else
            'End If

            txtotalodgment.Text = Format(bal, "###,0##.00")
            txtotalProcessed.Text = Format(proAmt, "###,0##.00")
            txtotalOutstanding.Text = Format(OutAmt, "###,0##.00")

            '("###,0##.00")

            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        lblCount.Text = "."
        Me.txtotalodgment.Text = "0"
        txtotalOutstanding.Text = "0"
        delete_table()
    End Sub

    Private Sub get_employers()
        Dim emp As String = "%" & Me.txtSearchClient.Text & "%"
        Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT txtClientName  FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub



    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select pkiClientID from Enpower_midas.dbo.tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

            cmdUser.CommandText = "select pkiClientID from Enpower_midas.dbo.tblclients where txtClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Me.lblClientID.Text = dtUser.Rows(0).Item(0)
            conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try

    End Sub

   

   

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    

    Private Sub cbSales_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbSales.SelectedIndexChanged
        Me.lblRepID.Text = geteamID(Me.cbSales.Text)
    End Sub

    Private Sub rdSaleRep_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdSaleRep.Click
        Me.lblSearch.Enabled = False
        Me.lblClientName.Enabled = False
        Me.txtSearchClient.Enabled = False
        Me.cbEmployer.Enabled = False
        Me.rdRemitted.Enabled = True
        Me.rdUnremitted.Enabled = True
        Me.cbSales.Enabled = True

    End Sub

    Private Sub rdSaleRep_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdSaleRep.CheckedChanged

    End Sub

    Private Sub rdPerClient_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdPerClient.Click
        Me.lblSearch.Enabled = True
        Me.lblClientName.Enabled = True
        Me.txtSearchClient.Enabled = True
        Me.cbEmployer.Enabled = True
        'Me.rdRemitted.Enabled = False
        ' Me.rdUnremitted.Enabled = False
        Me.cbSales.Enabled = False
    End Sub

    Private Sub rdPerClient_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdPerClient.CheckedChanged

    End Sub

    Private Sub rdAllClients_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdAllClients.Click
        
        Me.lblSearch.Enabled = False
        Me.lblClientName.Enabled = False
        Me.txtSearchClient.Enabled = False
        Me.cbEmployer.Enabled = False
        '  Me.rdRemitted.Enabled = False
        ' Me.rdUnremitted.Enabled = False
        Me.cbSales.Enabled = False
    End Sub

    Private Sub rdAllClients_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAllClients.CheckedChanged

    End Sub

    Private Sub DataGrid2_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub

    Private Sub txtSearchClient_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchClient.LostFocus
        If Me.txtSearchClient.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtSearchClient.Text = UCase(txtSearchClient.Text)
        get_employers()
    End Sub


   


    
    Private Sub txtSearchClient_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchClient.TextChanged

    End Sub
End Class