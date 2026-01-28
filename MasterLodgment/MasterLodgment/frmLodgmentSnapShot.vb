Public Class frmLodgmentSnapShot
    Dim lblID, lblIDMerger As New ArrayList
    ' Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=360;Max Pool Size=600;User ID=sa;Pwd=fanthony16.."


    Private Sub frmLodgmentSnapShot_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        '  b = 1

        If CSVUpdate <> 1 Then

            gridMapLodgement.Enabled = False
            gridMergeLodgement.Enabled = False
            Me.btnSearchMapping.Enabled = False
            Me.btnSearchMerge.Enabled = False
            Me.btnMap.Enabled = False
            Me.btnMerger.Enabled = False

        Else

        End If





        Me.cbEmployer.Enabled = False
        txtSearchClient.Enabled = False

        cbClients.Enabled = False
        Me.txtSearchClientMerger.Enabled = False


        Me.rdDate.Checked = True

        'If g = 1 Then
        '    Me.btnCSD.Visible = False
        '    Me.btnVerification.Visible = False
        '    Me.btnAccount.Visible = False
        '    Me.btnFAD.Visible = False
        'Else
        'End If
        If scheduleUpdate = 1 Then
            Me.btnCSD.Visible = True
        Else
            Me.btnCSD.Visible = False
        End If

        If CSVUpdate = 1 Then
            Me.btnVerification.Visible = True
            Me.btnMap.Visible = True
        Else
            Me.btnVerification.Visible = False
            Me.btnMap.Visible = False
        End If
        If MLImports = 1 Then
            Me.btnAccount.Visible = True
            Me.btnUploadCSV.Visible = True
        Else
            Me.btnAccount.Visible = False
            Me.btnUploadCSV.Visible = False
        End If
        If UploadUpdate = 1 Then
            Me.btnFAD.Visible = True
        Else
            Me.btnFAD.Visible = False
        End If








        loadtree_default()
    End Sub
    Private Function loadLodgments(ByVal clientid As Integer, ByVal lodgmentID As Integer) As DataTable

        Dim sql As String = ""
        Dim ttotal As Double = 0
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Dim i As Integer = 0
        Dim j As Integer = 0

        Dim myCommand As New SqlClient.SqlCommand
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string

        Try



            conn.Open()
            myCommand.Connection = conn

            If lodgmentID <> 0 Then
                myCommand = New SqlClient.SqlCommand("select [ID_JournalDetail] as [Lodgment ID],[localamount] as [Lodgment Amount],[Description] as [Description],[LocalAmount] as [Lodgment],[ValueDate] as [Value Date],(select case when CSD_Schedule = 0 then 'Soft Copy' when CSD_Schedule = 1 then 'Hard Copy' when CSD_Schedule is null then 'None' end) as [Schedule Type] ,[CSD_Remarks] as [CSD's Comment] , [CSD_Recieved_Date] as [Schedule Recieved Date],[CSD_Part_No] as [Participant Count],(select case when CSV_Verification = 0 then 'Not Available' when CSV_Verification = 1 then 'Available' end) as [CSV Status],[Verif_Remarks] as [Verification's Comment],[Verif_Date] as [Description],[Reversals] as [Reversals],[Refunds] as [Refunds],[ACC_Remarks] as [Finance's Comment],[Balance] as [Balance],[Processed_Fund] as [Processed],[Oustanding] as [Outstanding],[FAD_Remarks] as [FAD's Comment],[Contribution_Month_Year] as [Contribution Month(s)],[Schedule_Location] as [Schedule Location],[TransactionDate] as [Transaction Date],[CRUComment] as [CRU's Comment] from contributioncontrol where id_journaldetail = '" & lodgmentID & "' order by valuedate", conn)

            ElseIf clientid > 0 Then




                myCommand = New SqlClient.SqlCommand("select ID_JournalDetail as [Lodgment ID],[localamount] as [Lodgment Amount],[Description] as Narration,ValueDate as [Value Date],TransactionDate as [Transaction Date],[Balance] as Balance ,[Processed_Fund] as Processed ,[Oustanding] as Outstanding from contributioncontrol where employer_code = '" & clientid & "' order by valuedate", conn)

                '  myCommand = New SqlClient.SqlCommand("select * from contributioncontrol where employer_code = '" & clientid & "' order by valuedate", conn)

            End If

            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")



        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally
            conn.Close()

        End Try
        Return dtUser

    End Function

    Private Sub loadtree_default()

        Me.TreeView1.Nodes.Clear()


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string

        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        'cmdUser = conn.CreateCommand
        Dim i As Integer = 0
        Dim j As Integer = 0



        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select top 100 pkiclientid,txtclientname from Enpower_midas.dbo.tblclients where exists  (select distinct employer_code from contributioncontrol where employer_code = pkiclientid and isnull(employer_code,0) > 0 ) order by 2 asc", conn)
        myCommand.CommandType = CommandType.Text
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "ContributionControl")
        dtUser = dsUser.Tables("ContributionControl")

        Do While i < dtUser.Rows.Count
            j = 0
            Dim subNod As New TreeNode
            Me.TreeView1.Nodes.Add("[" + dtUser.Rows(i).Item(0).ToString + "]" + " " + dtUser.Rows(i).Item(1).ToString)


            i = i + 1
        Loop
        '   conn.Close()


    End Sub


    Private Sub loadtree()

        Me.TreeView1.Nodes.Clear()

        Dim dtUser As New DataTable

        Dim i As Integer = 0
        Dim j As Integer = 0


        dtUser = search_lodgment_forTree()

        Do While i < dtUser.Rows.Count
            j = 0
            Dim subNod As New TreeNode
            Me.TreeView1.Nodes.Add("[" + dtUser.Rows(i).Item(0).ToString + "]" + " " + dtUser.Rows(i).Item(1).ToString)


            i = i + 1
        Loop



    End Sub

    Private Sub Panel3_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs)

    End Sub



    Private Sub FormatGridCells(ByVal sender As Object, ByVal e As DataGridFormatCellEventArgs)


        Try

            If (e.Data.Rows(e.Row).Item(6)) > 100 Then
                e.ForeBrush = Brushes.Red
            End If


        Catch ex As Exception


        End Try


    End Sub

    Public Function getInterest(ByVal lodgmentID) As DataSet
        Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select sum(interestPerPerson) from tblContributionInterest, enpower_midas.dbo.tblcsvrows where id_journaldetail = '" & lodgmentID & "' And csvrowid = pkiCSVRowID And dteUploadInAccounts Is null ", conn)
            myCommand.CommandType = CommandType.Text

            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            'myCommand.Parameters("@startDate").Value = Date.Now.Date


            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            'myCommand.Parameters("@endDate").Value = Date.Now.Date

            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
            'myCommand.Parameters("@lodgementID").Value = lodgmentID


            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
            'myCommand.Parameters("@All").Value = 1


            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
            'myCommand.Parameters("@Dialy").Value = 0


            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
            'myCommand.Parameters("@ByDate").Value = 0

            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
            'myCommand.Parameters("@rtype").Value = 0




            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "tblContributionInterest")
            dtUser = dsUser.Tables("tblContributionInterest")
            Return dsUser



            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Function


    Public Function getDetails(ByVal lodgmentID As String, ByVal sdate As Date, ByVal edate As Date, ByVal all As Integer, ByVal daily As Integer, ByVal rdate As Integer, ByVal rtype As Integer) As DataSet

        Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getUploadDetails", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = Date.Now.Date


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = Date.Now.Date

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
            myCommand.Parameters("@lodgementID").Value = lodgmentID


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
            myCommand.Parameters("@All").Value = 1


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
            myCommand.Parameters("@Dialy").Value = 0


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
            myCommand.Parameters("@ByDate").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
            myCommand.Parameters("@rtype").Value = 1




            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "LogdeProcessedDetaill")
            dtUser = dsUser.Tables("LogdeProcessedDetaill")
            Return dsUser



            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Function



    '''''''''''''''''''''''
    ''''before Update''''''
    '''''''''''''''''''''''
    'Private Sub load_grid(ByVal lodgmentID As String)

    '    Dim ttotal As Double = 0
    '    Dim conn As New SqlClient.SqlConnection
    '    conn.ConnectionString = cont_string
    '    conn.Open()
    '    Dim cmdUser As New SqlClient.SqlCommand
    '    Dim daUser As New SqlClient.SqlDataAdapter
    '    Dim dsUser As New DataSet
    '    Dim dtUser As New DataTable
    '    Dim i As Integer
    '    cmdUser = conn.CreateCommand
    '    Try


    '        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getUploadDetails", conn)
    '        myCommand.CommandType = CommandType.StoredProcedure

    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
    '        myCommand.Parameters("@startDate").Value = Date.Now.Date


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
    '        myCommand.Parameters("@endDate").Value = Date.Now.Date

    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
    '        myCommand.Parameters("@lodgementID").Value = lodgmentID


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
    '        myCommand.Parameters("@All").Value = 1


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
    '        myCommand.Parameters("@Dialy").Value = 0


    '        myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
    '        myCommand.Parameters("@ByDate").Value = 0


    '        daUser.SelectCommand = myCommand
    '        daUser.Fill(dsUser, "LogdeProcessedDetaill")
    '        dtUser = dsUser.Tables("LogdeProcessedDetaill")
    '        Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")

    '        If dtUser.Rows.Count = 0 Then
    '            ' MsgBox(" No Records Found ", MsgBoxStyle.Information)
    '            Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
    '            Exit Sub
    '        Else
    '        End If
    '        For i = 0 To dtUser.Rows.Count - 1
    '            ttotal = ttotal + (dtUser.Rows(i).Item(2))
    '        Next
    '        gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
    '        gridDetails.AlternatingBackColor = Color.LightGray
    '        Me.txttotal.Text = "Total Amount Uploaded is : " & ttotal.ToString("N###,0##.00")
    '        conn.Close()

    '    Catch ex As Exception
    '        MsgBox("" & ex.Message)
    '    End Try


    'End Sub

    Private Sub AddCellFormattingColumnStyles(ByVal dtt As DataTable, ByVal grid As DataGrid, ByVal handler As FormatCellEventHandler)

        Dim ts As DataGridTableStyle
        ts = New DataGridTableStyle()
        Dim dt As DataTable
        dt = CType(grid.DataSource, DataTable)
        ts.MappingName = dt.TableName
        Dim j As Integer
        j = 0

        Do While (j < dt.Columns.Count)
            Dim cs As DataGridFormattableTextBoxColumn
            cs = New DataGridFormattableTextBoxColumn(j, dt)
            cs.MappingName = dt.Columns(j).ColumnName
            cs.HeaderText = dt.Columns(j).ColumnName
            cs.Alignment = HorizontalAlignment.Left
            cs.Width = 300

            If j = 0 Then

                cs.Width = 80

            ElseIf j = 2 Or j = 3 Then

                cs.Format = "MM-dd-yyyy"
                cs.Width = 100

            ElseIf j = 6 Or j = 5 Or j = 4 Then

                cs.Width = 150
                cs.Format = ("###,0##.00")

            End If
            AddHandler cs.SetCellFormat, handler

            ts.GridColumnStyles.Add(cs)
            j = (j + 1)

        Loop
        grid.TableStyles.Clear()
        grid.TableStyles.Add(ts)

    End Sub

    Private Sub loadListView()



    End Sub


    Private Sub TreeView1_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles TreeView1.AfterSelect

        Dim clientID As String
        Dim seleected() As String = TreeView1.SelectedNode.Text.Split("]")
        clientID = seleected(0).Replace("[", "")
        '  DataGrid1.DataSource = loadLodgments(CInt(clientID), 0)

        Me.DataGrid1.DataSource = loadLodgments(CInt(clientID), 0)
        DataGrid1.AlternatingBackColor = Color.LightGray
        AddCellFormattingColumnStyles(loadLodgments(CInt(clientID), 0), Me.DataGrid1, New FormatCellEventHandler(AddressOf FormatGridCells))

    End Sub












    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        loadtree()
    End Sub

    Private Function search_lodgment_forTree() As DataTable
        Dim sql As String = ""
        Dim emp As String = "%" & Me.txtClientName.Text & "%"
        Dim ttotal As Double = 0

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update2", conn)
        myCommand.CommandType = CommandType.StoredProcedure


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
        myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
        myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

        Try



            If Me.rdClient.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = emp

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@SearchType", SqlDbType.Bit))
                myCommand.Parameters("@SearchType").Value = 1

            ElseIf Me.rdAmount.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = CDbl(Me.txtAmount.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@SearchType", SqlDbType.Int))
                myCommand.Parameters("@SearchType").Value = 2


            ElseIf Me.rdDate.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@SearchType", SqlDbType.Bit))
                myCommand.Parameters("@SearchType").Value = 0


            End If



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")



        Catch ex As Exception

        Finally
            conn.Close()
        End Try
        Return dtUser
    End Function


    Private Sub search_lodgment(ByVal myGrid As System.Windows.Forms.DataGrid)


        Dim sql As String = ""
        Dim emp As String = "%" & Me.txtClientName.Text & "%"
        Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update", conn)
        myCommand.CommandType = CommandType.StoredProcedure


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
        myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
        myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

        Try

            If Me.rdClient.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = txtClientName.Text

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0

            ElseIf Me.rdAmount.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = CDbl(txtAmount.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0



            End If



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            ' SaveData = dtUser
            myGrid.SetDataBinding(dsUser, "ContributionControl")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "ContributionControl"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn
            Dim aCol8 As New DataGridTextBoxColumn
            Dim aCol9 As New DataGridTextBoxColumn
            Dim aCol10 As New DataGridTextBoxColumn
            Dim aCol11 As New DataGridTextBoxColumn
            Dim aCol12 As New DataGridTextBoxColumn
            Dim aCol13 As New DataGridTextBoxColumn
            Dim aCol14 As New DataGridTextBoxColumn
            Dim aCol15 As New DataGridTextBoxColumn
            Dim aCol16 As New DataGridTextBoxColumn
            Dim aCol17 As New DataGridTextBoxColumn
            Dim aCol18 As New DataGridTextBoxColumn
            Dim aCol19 As New DataGridTextBoxColumn
            Dim aCol20 As New DataGridTextBoxColumn
            Dim aCol21 As New DataGridTextBoxColumn
            Dim aCol22 As New DataGridTextBoxColumn
            Dim aCol23 As New DataGridTextBoxColumn
            Dim aCol25 As New DataGridTextBoxColumn
            'verif_date
            With aCol0
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Logdment ID"
            End With
            With aCol1
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol23
                .MappingName = "EmployerName"
                .HeaderText = "Employer Name"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol2
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With

            With aCol3
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "ScheduleType"
                .HeaderText = "Schedule Status"
                .Alignment = HorizontalAlignment.Left
                .Width = 250
            End With

            With aCol6
                .MappingName = "CSD_Part_No"
                .HeaderText = ""
                .Alignment = HorizontalAlignment.Center
                .Width = 0
            End With

            With aCol7
                .MappingName = "CSD_Recieved_Date"
                .HeaderText = ""
                .Format = "MM-dd-yyyy"
                .Width = 0
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol8
                .MappingName = "CSD_Remarks"
                .HeaderText = "CSD's Comment"
                .Alignment = HorizontalAlignment.Right
                .Width = 150
            End With
            With aCol9
                .MappingName = "CSV_Verification"
                .HeaderText = "CSV Status"
                .Alignment = HorizontalAlignment.Center
            End With
            With aCol10
                .MappingName = "Verif_Remarks"
                .HeaderText = "Verif_Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol11
                .MappingName = "Reversals"
                .HeaderText = "Reversals"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol12
                .MappingName = "Refunds"
                .HeaderText = "Refunds"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol13
                .MappingName = "ACC_Remarks"
                .HeaderText = "Finance's Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol14
                .MappingName = "balance"
                .HeaderText = "Balance"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol15
                .MappingName = "Processed_Fund"
                .HeaderText = "Processed Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol16
                .MappingName = "Oustanding"
                .HeaderText = "UnProcced Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol17
                .MappingName = "FAD_Remarks"
                .HeaderText = "FAD's Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol18
                .MappingName = "Contribution_Month_Year"
                .HeaderText = "Contribution Month"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol19
                .MappingName = "Schedule_Location"
                .HeaderText = "Schedule Location"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol20
                .MappingName = "TransactionDate"
                .HeaderText = "Transaction Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol21
                .MappingName = "verif_date"
                .HeaderText = "Verified Date"
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol22
                .MappingName = "CSD_Schedule"
                .HeaderText = "CSD_Schedule"
                .Alignment = HorizontalAlignment.Left
                .Width = 0
            End With
            With aCol25
                .MappingName = "CRUComment"
                .HeaderText = "CRU's Comment"
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                ' .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol8)
                .Add(aCol9)
                .Add(aCol10)
                .Add(aCol11)
                .Add(aCol12)
                .Add(aCol13)
                .Add(aCol14)
                .Add(aCol15)
                .Add(aCol16)
                .Add(aCol17)

                '.Add(aCol21)
                .Add(aCol18)
                .Add(aCol19)
                .Add(aCol20)
                .Add(aCol21)
                .Add(aCol22)
                .Add(aCol23)
                .Add(aCol25)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If myGrid.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                myGrid.TableStyles.Add(aGridTableStyle)

            Else

            End If
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        search_lodgment(gridLodgment)

    End Sub

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged
        Dim ttotal As Double
        Dim mydt, dtUser As DataTable
        Dim dsUser As DataSet
        Dim h As New ListViewItem.ListViewSubItem
        txttotal.Text = ""
        Try
            Dim row As Integer = DataGrid1.CurrentRowIndex


            If DataGrid1.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            mydt = loadLodgments(0, DataGrid1.Item(row, 0))
            Me.ListView1.Items.Clear()
            Me.ListView1.Columns.Clear()
            ListView1.View = View.Details
            Dim i As Integer = 0
            Me.ListView1.Columns.Add("Properties", 100, HorizontalAlignment.Center)
            Me.ListView1.Columns.Add("Values", 200, HorizontalAlignment.Left)
            Do While i < mydt.Columns.Count - 1

                ListView1.Items.Add(mydt.Columns(i).ColumnName).SubItems.Add(mydt.Rows(0).Item(i).ToString)
                i = i + 1

            Loop

            ' load_grid(DataGrid1.Item(row, 0).ToString)

            ' dtUser = dsUser.Tables("LogdeProcessedDetaill")
            dsUser = getDetails(DataGrid1.Item(row, 0).ToString, Date.Now, Date.Now, 1, 0, 0, 1)
            ' Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            dtUser = dsUser.Tables("LogdeProcessedDetaill")


            If dtUser.Rows.Count = 0 Then
                ' MsgBox(" No Records Found ", MsgBoxStyle.Information)
                Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
            Next
            gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            gridDetails.AlternatingBackColor = Color.LightGray
            Me.txttotal.Text = "Total Amount Uploaded is : " & ttotal.ToString("N###,0##.00")


        Catch ex As Exception
            '  MsgBox("" & ex.Message)
        End Try



    End Sub


    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub

    Private Sub btnCSD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCSD.Click

        Dim CSD As New frmCSDControl()
        CSD.ShowDialog(Me)

    End Sub

    Private Sub btnVerification_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVerification.Click

        Dim Ver As New frmVerification
        Ver.ShowDialog(Me)

    End Sub

    Private Sub btnAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccount.Click

        Dim Ver As New frmRevRef
        Ver.Show()

    End Sub

    Private Sub btnFAD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFAD.Click

        Dim Ver As New frmFundAdmin
        Ver.ShowDialog(Me)

    End Sub

    Private Sub gridLodgment_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridLodgment.CurrentCellChanged


        Try
            Dim row As Integer = gridLodgment.CurrentRowIndex
            If gridLodgment.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            'Me.txtTReversal.Text = trev.ToString("N###,0##.00")
            '  Me.lblLedgmentID.Text = DataGrid1.Item(row, 0)
            ledgmentID = gridLodgment.Item(row, 0)



            Dim ldamt As Double = gridLodgment.Item(row, 2)

            lodgmentAmt = gridLodgment.Item(row, 2)

            desc = gridLodgment.Item(row, 1)
            Me.lbUpdateSelected.Text = ledgmentID.ToString & " : " & lodgmentAmt.ToString("N###,0##.00") & " : " & desc
            lbUpdateSelected.Visible = True
            If gridLodgment.Item(row, 13).ToString = "" Then

                balance = 0
            Else
                Dim bal As Double = gridLodgment.Item(row, 13)

                balance = gridLodgment.Item(row, 13)
            End If

            If gridLodgment.Item(row, 10).ToString = "" Then

                Reversal = 0
            Else
                Dim rev As Double = gridLodgment.Item(row, 10)

                Reversal = gridLodgment.Item(row, 10)

            End If

            If gridLodgment.Item(row, 11).ToString = "" Then

                Refund = 0
            Else
                Dim ref As Double = gridLodgment.Item(row, 11)

                Refund = gridLodgment.Item(row, 11)
            End If

            If gridLodgment.Item(row, 15).ToString = "" Then

                Oustanding = 0
            Else
                Dim outs As Double = gridLodgment.Item(row, 15)

                Oustanding = gridLodgment.Item(row, 15)
            End If

            If gridLodgment.Item(row, 14).ToString = "" Then

                Processed = 0
            Else
                Dim proc As Double = gridLodgment.Item(row, 14)

                Processed = gridLodgment.Item(row, 14)
            End If

            If gridLodgment.Item(row, 21).ToString = "" Then

                schedule = 2
            Else

                schedule = gridLodgment.Item(row, 21)
            End If


            If gridLodgment.Item(row, 8).ToString = "" Then

                CSV = 0
            Else

                CSV = gridLodgment.Item(row, 8).ToString
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridLodgment_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridLodgment.DoubleClick


        If scheduleUpdate = 1 Then
            Dim z As New frmCSDControl
            z.ShowDialog(Me)
        ElseIf CSVUpdate = 1 Then
            Dim x As New frmVerification
            x.ShowDialog(Me)
        ElseIf MLImports = 1 Then
            Dim w As New frmRevRef
            w.ShowDialog(Me)
        ElseIf UploadUpdate = 1 Then
            Dim w As New frmFundAdmin
            w.ShowDialog(Me)
        End If


    End Sub

    Private Sub gridLodgment_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridLodgment.Navigate

    End Sub

    Private Sub ContextMenuStrip1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ContextMenuStrip1.Click

        'scheduleUpdate, CSVUpdate, MLImports, UploadUpdate, SysAdmin, riskSystem, riskClasslevel, RefundMod, uAutoUpdate, reverseMod, dataUpdateMod, telethonMod, accessLevel, secondLevelMOD


        If scheduleUpdate = 1 Then
            Dim z As New frmCSDControl
            z.ShowDialog(Me)
        ElseIf CSVUpdate = 1 Then
            Dim x As New frmVerification
            x.ShowDialog(Me)
        ElseIf MLImports = 1 Then
            Dim w As New frmRevRef
            w.ShowDialog(Me)
        ElseIf UploadUpdate = 1 Then
            Dim w As New frmFundAdmin
            w.ShowDialog(Me)
        End If

    End Sub

    Private Sub ContextMenuStrip1_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ContextMenuStrip1.Opening

        If scheduleUpdate = 1 Then

            ContextMenuStrip1.Items(1).Enabled = True

            ContextMenuStrip1.Items(0).Enabled = False
            ContextMenuStrip1.Items(2).Enabled = False
            ContextMenuStrip1.Items(3).Enabled = False

        ElseIf CSVUpdate = 1 Then

            ContextMenuStrip1.Items(0).Enabled = True
            ContextMenuStrip1.Items(1).Enabled = False
            ContextMenuStrip1.Items(2).Enabled = False
            ContextMenuStrip1.Items(3).Enabled = False

        ElseIf MLImports = 1 Then

            ContextMenuStrip1.Items(3).Enabled = True
            ContextMenuStrip1.Items(0).Enabled = False
            ContextMenuStrip1.Items(1).Enabled = False
            ContextMenuStrip1.Items(2).Enabled = False


        ElseIf UploadUpdate = 1 Then

            ContextMenuStrip1.Items(2).Enabled = True
            ContextMenuStrip1.Items(0).Enabled = False
            ContextMenuStrip1.Items(1).Enabled = False
            ContextMenuStrip1.Items(3).Enabled = False

        End If


        '   MsgBox("Yes")
    End Sub

    Private Sub btnSearchMapping_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearchMapping.Click
        load_grid_mapping()
    End Sub

    Public Sub load_grid_mapping()
        Try
            Dim sql As String = ""
            Dim ttotal As Double = 0

            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            cmdUser = conn.CreateCommand

            sql = "select  (cast (0 as bit)) as BoolColumn, * from Contributioncontrol where ValueDate between '" & CDate(txtStartDate.Value) & "' and '" & CDate(txtEndDate.Value) & "' and employer_code is null "

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Contributioncontrol")
            dtUser = dsUser.Tables("Contributioncontrol")
            ' SaveData = dtUser
            gridMapLodgement.SetDataBinding(dsUser, "Contributioncontrol")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Contributioncontrol"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn


            Dim boolCol As New DataGridBoolColumn
            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With


            With aCol0
                .MappingName = "Description"

                .HeaderText = "Description"
                .Width = 350
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 250
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With
            With aCol2
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With

            With aCol3
                .MappingName = "TransactionDate"
                .HeaderText = "Transaction Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol4
                .MappingName = "Employer_Code"
                .HeaderText = "Client ID"
                .Width = 50
            End With
            With aCol5
                .MappingName = "ID_JournalDetail"
                .HeaderText = "ID"
                .Width = 5

            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridMapLodgement.TableStyles.Count <= 0 Then

                gridMapLodgement.AlternatingBackColor = Color.LightGray
                gridMapLodgement.TableStyles.Add(aGridTableStyle)

            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub gridMapLodgement_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridMapLodgement.CurrentCellChanged

        Try
            Dim row As Integer = gridMapLodgement.CurrentRowIndex
            gridMapLodgement.Item(row, 0) = True
            If gridMapLodgement.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            ledgmentID = gridMapLodgement.Item(row, 6)
            Dim ldamt As Double = gridMapLodgement.Item(row, 2)

            desc = gridMapLodgement.Item(row, 1)

            lbMapSelected.Text = ledgmentID.ToString & " : " & ldamt.ToString("N###,0##.00") & " : " & desc
            lbMapSelected.Visible = True

            If lblID.Contains(gridMapLodgement.Item(row, 6)) = True Then
                gridMapLodgement.Item(row, 0) = False
                Dim indx As Integer = lblID.IndexOf(gridMapLodgement.Item(row, 6))
                lblID.RemoveAt(indx)
                Exit Sub
            End If

            lblID.Add(gridMapLodgement.Item(row, 6))

            Me.lbMapSelected.Visible = True

            Me.cbEmployer.Enabled = True
            txtSearchClient.Enabled = True

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridMapLodgement_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridMapLodgement.LostFocus

    End Sub

    Private Sub gridMapLodgement_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridMapLodgement.Navigate

    End Sub

    Private Sub txtSearchClient_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchClient.LostFocus
        If Me.txtSearchClient.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtSearchClient.Text = UCase(txtSearchClient.Text)
        get_employers(Me.txtSearchClient.Text, cbEmployer)
    End Sub

    Private Sub get_employers(ByVal searchby As String, ByVal cb As System.Windows.Forms.ComboBox)
        Dim emp As String = "%" & searchby & "%"
        cb.Items.Clear()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT txtClientName  FROM tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                cb.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub


    Private Sub txtSearchClient_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchClient.TextChanged

    End Sub

    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string

        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand

            cmdUser.CommandText = "select pkiClientID from tblclients where txtClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"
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

    Private Function checkMtpllodgment(ByVal clientid As Integer) As Integer


        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection

        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim recCount As Integer = 0
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT employer_code,pmtCount FROM ContributionControl where ValueDate between '" & CDate(txtStartDate.Value) & "' and '" & CDate(txtEndDate.Value) & "' and employer_code ='" & Me.lblClientID.Text & "' order by pmtcount"


            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            ' For i = 0 To dtUser.Rows.Count - 1
            'Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
            'Next
            If dtUser.Rows.Count > 0 Then
                recCount = dtUser.Rows(dtUser.Rows.Count - 1).Item("pmtCount") + 1
                Return recCount
            Else
                Return recCount
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Function


    Private Sub btnMerge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMap.Click

        Dim recNo As Integer = 0
        If Me.lblClientID.Text = "" Then
            MsgBox("Please Select The Appropriate Client for the Lodgment...", , "Master Lodgment Client..")
            Exit Sub
        End If
        lblID.TrimToSize()
        If lblID.Count = 1 And checkMtpllodgment(lblClientID.Text) = 0 Then
            recNo = recNo
        ElseIf lblID.Count > 1 And checkMtpllodgment(lblClientID.Text) = 0 Then
            recNo = recNo + 1
        ElseIf lblID.Count > 1 And checkMtpllodgment(lblClientID.Text) > 0 Then
            recNo = checkMtpllodgment(lblClientID.Text)
        End If

        ' recNo = checkMtpllodgment(lblClientID.Text)

        If MsgBox("You have Selected" & " " & lblID.Count & " " & "Rows ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            If lblID.Count <= 0 Then
                Exit Sub
            End If
        Else
            If lblID.Count <= 0 Then
                Exit Sub
            End If
            '  Do While i < lblID.Capacity
            'MsgBox("" & lblID(i))
            'i = i + 1
            'Loop
            Exit Sub
        End If
        If MsgBox("Are Sure of the Selected Client !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        Else
            Exit Sub
        End If
        Try
            Dim logMtId As Integer = 0
            Dim aridx As Integer = 0
            Do While aridx < lblID.Capacity
                logMtId = lblID(aridx)
                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.CommandText = "update Contributioncontrol set Employer_Code = '" & Me.lblClientID.Text & "',pmtCount = '" & recNo & "', mappedDate = '" & Date.Now & "' where ID_JournalDetail='" & Convert.ToDouble(logMtId) & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()
                recNo = recNo + 1
                aridx = aridx + 1
            Loop
            MsgBox("Master Lodgment Updated...")
            Me.cbEmployer.Text = ""
            Me.txtSearchClient.Text = ""
            Me.lblClientID.Text = ""
            Me.cbEmployer.Enabled = False
            txtSearchClient.Enabled = False
            lblID.Clear()
            Me.lbMapSelected.Text = ""
            load_grid_mapping()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    Private Sub search_lodgment_merger()
        Dim sqlodgment As String = ""
        Dim emp As String = "%" & Me.txtSearchClientMerger.Text & "%"
        Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        '   Dim i As Integer
        cmdUser = conn.CreateCommand
        Try



            sqlodgment = "select  (cast (0 as bit)) as BoolColumn,Description,LocalAmount, ValueDate,TransactionDate,blngrouplodgment,ID_JournalDetail from ContributionControl where ValueDate between '" & CDate(txtStartDate.Value) & "' and '" & CDate(txtEndDate.Value) & "' and  Description like  '" & emp & "' order by ValueDate  "


            cmdUser.CommandText = sqlodgment
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            If dtUser.Rows.Count = 0 Then
                MsgBox("No Record Available...")
                gridMergeLodgement.SetDataBinding(dsUser, "ContributionControl")
                Exit Sub
            Else
            End If
            gridMergeLodgement.SetDataBinding(dsUser, "ContributionControl")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Contributioncontrol"


            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridBoolColumn
            'Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn

            'Employer_Code
            Dim boolCol As New DataGridBoolColumn
            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With


            With aCol0
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = 350
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 250
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With
            With aCol2
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
                .Width = 150
            End With

            With aCol3
                .MappingName = "TransactionDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
                .Width = 150
            End With
            With aCol4
                .MappingName = "blngrouplodgment"
                .HeaderText = "Grouped"
                .Width = 50
            End With
            With aCol5
                .MappingName = "ID_JournalDetail"
                .HeaderText = "ID"
                .Width = 100
                .ReadOnly = True


            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridMergeLodgement.TableStyles.Count <= 0 Then
                gridMergeLodgement.AlternatingBackColor = Color.LightGray
                gridMergeLodgement.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()









            '            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub btnSearchMerge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearchMerge.Click
        search_lodgment_merger()
    End Sub

    Private Sub txtSearchClientMerger_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchClientMerger.LostFocus

        If Me.txtSearchClientMerger.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtSearchClientMerger.Text = UCase(txtSearchClientMerger.Text)
        get_employers(Me.txtSearchClientMerger.Text, cbClients)

    End Sub

    Private Sub btnMerger_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMerger.Click

        Dim recNo As Integer = 0
        If Me.lblMergeClientID.Text = "" Then
            MsgBox("Please Select The Appropriate Client for the Lodgments...", , "Master Lodgment Client..")
            Exit Sub
        End If

        lblIDMerger.TrimToSize()
        If lblIDMerger.Count = 1 And checkMtpllodgment(lblMergeClientID.Text) = 0 Then
            recNo = recNo
        ElseIf lblIDMerger.Count > 1 And checkMtpllodgment(lblMergeClientID.Text) = 0 Then
            recNo = recNo + 1
        ElseIf lblIDMerger.Count > 1 And checkMtpllodgment(lblMergeClientID.Text) > 0 Then
            recNo = checkMtpllodgment(lblMergeClientID.Text)
        End If

        ' recNo = checkMtpllodgment(lblClientID.Text)

        If MsgBox("You have Selected" & " " & lblIDMerger.Count & " " & "Lodgment to be Merged..", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            If lblIDMerger.Count <= 0 Then
                Exit Sub
            End If
        Else
            If lblIDMerger.Count <= 0 Then
                Exit Sub
            End If

            Exit Sub
        End If
        If MsgBox("Are Sure of the Selected Client !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        Else
            Exit Sub
        End If
        Try
            Dim logMtId As Integer = 0
            Dim aridx As Integer = 0
            Do While aridx < lblIDMerger.Capacity
                logMtId = lblIDMerger(aridx)
                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon


                myComm.CommandText = "update Contributioncontrol set intMasterLodgmentID = '" & lblIDMerger(0) & "',fkiGroupClientID = '" & lblMergeClientID.Text & "',blnGroupLodgment = '1' where ID_JournalDetail='" & Convert.ToDouble(logMtId) & "' "

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()

                aridx = aridx + 1
            Loop
            MsgBox("Lodgment Merged Successfully...", , "MasterLodgment Client")
            Me.cbClients.Text = ""

            Me.lblMergeClientID.Text = ""
            Me.txtSearchClientMerger.Enabled = False
            Me.cbClients.Enabled = False

            lblIDMerger.Clear()
            search_lodgment_merger()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridMergeLodgement_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridMergeLodgement.CurrentCellChanged

        Try
            Dim row As Integer = gridMergeLodgement.CurrentRowIndex
            gridMergeLodgement.Item(row, 0) = True
            If gridMergeLodgement.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            ledgmentID = gridMergeLodgement.Item(row, 6)
            Dim ldamt As Double = gridMergeLodgement.Item(row, 2)

            desc = gridMergeLodgement.Item(row, 1)

            lbMergeSelected.Text = ledgmentID.ToString & " : " & ldamt.ToString("N###,0##.00") & " : " & desc
            lbMergeSelected.Visible = True

            If lblIDMerger.Contains(gridMergeLodgement.Item(row, 6)) = True Then
                gridMergeLodgement.Item(row, 0) = False
                Dim indx As Integer = lblIDMerger.IndexOf(gridMergeLodgement.Item(row, 6))
                lblIDMerger.RemoveAt(indx)
                Exit Sub
            End If

            lblIDMerger.Add(gridMergeLodgement.Item(row, 6))

            Me.lbMapSelected.Visible = True

            Me.cbClients.Enabled = True
            Me.txtSearchClientMerger.Enabled = True

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridMergeLodgement_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridMergeLodgement.Navigate

    End Sub

    Private Sub txtSearchClientMerger_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchClientMerger.TextChanged

    End Sub

    Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbClients.SelectedIndexChanged

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string

        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = conn.CreateCommand

            cmdUser.CommandText = "select pkiClientID from tblclients where txtClientName = '" & LTrim(RTrim(Me.cbClients.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Me.lblMergeClientID.Text = dtUser.Rows(0).Item(0)
            conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try

    End Sub

    Private Sub btnUploadCSV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUploadCSV.Click
        update_table()

    End Sub


    Private Sub update_table()
        Try
            Dim myPCon As New SqlClient.SqlConnection
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            'Dim myCommTest As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            myCon.ConnectionString = cont_string
            myCon.Open()
            If dbtype = 1 Then

                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100002' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in ('5770','9337','9338','9339','9340') and a.ID_JournalDetail  not in (select ID_JournalDetail from ContributionControl)"



            ElseIf dbtype = 0 Then



                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100002' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"





            Else
            End If


            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()






            myComm.CommandText = "update ContributionControl set CSV_Verification='0',Reversals='0',Refunds='0',Balance=LocalAmount,Processed_Fund='0',Oustanding = LocalAmount, intMasterLodgmentID = ID_JournalDetail, blngrouplodgment = '0',EmailStatus = 0  where Balance Is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            ''''''''''''''''''''''''''''''''''
            ' Parallel table for auto-Update''
            ''''''''''''''''''''''''''''''''''

            'myComm.CommandText = "update ContributionControltest set CSV_Verification='0',Reversals='0',Refunds='0',Balance=LocalAmount,Processed_Fund='0',Oustanding = LocalAmount, intMasterLodgmentID = ID_JournalDetail, blngrouplodgment = '0'  where Balance Is null"
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()





            myComm.CommandText = "update ContributionUncleared set Update_Status ='M'where Description in (select distinct Description from ContributionUncleared group by Description,Amount,Transaction_Date,Value_Date,Update_Status having count(1) > 1 and Update_Status is null)"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()




            myComm.CommandText = "update a  set a.ID_JournalDetail = b.ID_JournalDetail from ContributionUncleared a , ContributionControl b where  a.Description = b.Description and a.Amount = b.LocalAmount and a.Transaction_Date = b.TransactionDate and a.Value_Date = b.ValueDate and Update_Status is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()



            myComm.CommandText = "update b  set b.Employer_Code = a.Employer_Code from ContributionUncleared a , ContributionControl b where  a.Description = b.Description and a.Amount = b.LocalAmount and a.Transaction_Date = b.TransactionDate and a.Value_Date = b.ValueDate and Update_Status is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()



            '''''partial removal'''''



            myPCon.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
            myPCon.Open()
            myComm.CommandText = " insert into saleaccount (pkiClientID,txtclientName)select pkiClientID,txtclientName from Enpower_midas.dbo.tblclients where pkiClientID not in (select pkiClientID from saleaccount where pkiClientID is not null) "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myPCon
            myComm.ExecuteNonQuery()













            myComm.CommandText = "select pkiClientid from moneybook_fund.dbo.saleaccount where isEnrolled is null"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "saleaccount")
            dtUser = dsUser.Tables("saleaccount")

            Dim i As Integer = 0
            Dim partcount As Integer = 0
            Dim EmpAdd As String
            Dim clientinf As New ArrayList

            Do While i < dtUser.Rows.Count
                clientinf.Clear()



                If getEnrollStatus(dtUser.Rows(i).Item("pkiClientid")) = 0 Then
                    partcount = 0
                ElseIf getEnrollStatus(dtUser.Rows(i).Item("pkiClientid")) > 0 Then
                    partcount = 1
                Else
                End If

                clientinf = getClientInfo(dtUser.Rows(i).Item("pkiClientid"))
                EmpAdd = clientinf.Item(3)
                EmpAdd = EmpAdd.Replace("'", "")
                myComm.CommandText = " update moneybook_fund.dbo.saleaccount set txtAddress = '" & EmpAdd & "',txtEMailAddress = '" & clientinf.Item(4) & "',isEnrolled='" & partcount & "' where pkiclientid ='" & dtUser.Rows(i).Item("pkiClientid") & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                i = i + 1
            Loop


            myComm.CommandText = "delete from SaleAccount where pkiclientid not in (select pkiclientid from Enpower_midas.dbo.tblclients)"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()




            'myComm.CommandText = "insert into tblclients select * from Enpower_midas.dbo.tblclients where pkiclientid not in (select pkiclientid from tblclients)"
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()



            'myComm.CommandText = "insert into tblLodgmentForChase (id_journaldetail,Schedule_Status) select id_journaldetail,0 from contributioncontrol a where(DateDiff(dd, ValueDate, getdate()) > 40 And CSD_Schedule Is null And isnull(Processed_Fund, 0) = 0) and balance > 40 and not exists (select id_journaldetail from tblLodgmentForChase where id_journaldetail = a.id_journaldetail) order by valuedate"
            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()





            myCon.Close()
            MsgBox("Master Lodgement Updated Successfully", , "Master Client")

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
End Class