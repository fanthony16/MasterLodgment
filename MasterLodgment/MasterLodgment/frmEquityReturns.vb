Imports System.Text
Public Class frmEquityReturns
    Dim dBase As String = ""
    Dim contt_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=moneytor_inv;User ID=ibs;Pwd=vaug"
    Dim myDt As New DataTable
    Dim startDatte, sdate, edate As DateTime
    Dim fund As String

    Private Function getReturnsDetails(ByVal cont_string As String, ByVal fund As String) As DataTable

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim connect As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection

        ' MsgBox("Fund :::" & fund)

        Try

            conn.ConnectionString = cont_string

            conn.Open()
            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_assetReturnDatails", conn)
            myCommand.CommandType = CommandType.StoredProcedure
            myCommand.CommandTimeout = "2000"
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@FundName", SqlDbType.VarChar, 100))
            myCommand.Parameters("@FundName").Value = fund

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            conn.Close()
            'MsgBox("" & dtUser.Rows.Count)

            'myDt = dtUser

            '  e.Result = dtUser
            'DataGrid2.DataSource = dtUser
            'DataGrid2.SetDataBinding(dsUser, "ContributionControl")

            'Dim aGridTableStyle As New DataGridTableStyle
            'aGridTableStyle.MappingName = "ContributionControl"

            'Dim aCol0 As New DataGridTextBoxColumn
            'Dim aCol1 As New DataGridTextBoxColumn
            'Dim aCol2 As New DataGridTextBoxColumn
            'Dim aCol3 As New DataGridTextBoxColumn
            'Dim aCol4 As New DataGridTextBoxColumn
            'Dim aCol5 As New DataGridTextBoxColumn
            'Dim aCol6 As New DataGridTextBoxColumn

            'With aCol0
            '    .MappingName = "Fund"
            '    .HeaderText = "Fund"
            '    .Width = 100
            'End With
            'With aCol1
            '    .MappingName = "Current_Value"
            '    .HeaderText = "Current Value"
            '    .Width = 200
            '    .Alignment = HorizontalAlignment.Left
            '    .Format = ("###,0##.00")
            'End With
            'With aCol2
            '    .MappingName = "Sale_and_Dividend"
            '    .HeaderText = "YTD Sales/Dividend"
            '    .Width = 200
            '    .Alignment = HorizontalAlignment.Left
            '    .Format = ("###,0##.00")
            'End With
            'With aCol3
            '    .MappingName = "Begin_Value"
            '    .HeaderText = "Beginning Value"
            '    .Width = 200
            '    .Alignment = HorizontalAlignment.Left
            '    .Format = ("###,0##.00")
            'End With

            'With aCol4
            '    .MappingName = "YTDPurchases"
            '    .HeaderText = "YTD Purchases"
            '    .Width = 200
            '    .Alignment = HorizontalAlignment.Left
            '    .Format = ("###,0##.00")
            'End With

            'With aCol5
            '    .MappingName = "FundReturns"
            '    .HeaderText = "Returns(%)"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Left
            '    .Format = ("###,0##.00")
            'End With
            'With aCol6
            '    .MappingName = "name"
            '    .HeaderText = "Stock Name"
            '    .Width = 300
            '    .Alignment = HorizontalAlignment.Left
            '    ' .Format = ("###,0##.00")
            'End With




            'With aGridTableStyle.GridColumnStyles

            '    '.Add(aCol0)
            '    .Add(aCol6)
            '    .Add(aCol1)
            '    .Add(aCol2)
            '    .Add(aCol3)
            '    .Add(aCol4)
            '    .Add(aCol5)

            'End With
            ''
            '' Add the GridColumnStyles to the aGridTableStyle.
            ''
            'If DataGrid2.TableStyles.Count <= 0 Then
            '    aGridTableStyle.AlternatingBackColor = Color.LightGray
            '    DataGrid2.TableStyles.Add(aGridTableStyle)
            '    ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

            '    '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

            'Else
            'End If


            Return dtUser


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Function


    Private Sub getReturns(ByVal cont_string As String, ByVal fund As String)

        Dim daUser As New SqlClient.SqlDataAdapter
        Dim connect As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string

        conn.Open()
        cmdUser = conn.CreateCommand


        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_assetReturn", conn)
        myCommand.CommandType = CommandType.StoredProcedure

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
        myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
        myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

        myCommand.Parameters.Add(New SqlClient.SqlParameter("@FundName", SqlDbType.VarChar, 100))
        myCommand.Parameters("@FundName").Value = fund


        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "ContributionControl")
        dtUser = dsUser.Tables("ContributionControl")


        connect.ConnectionString = contt_string
        connect.Open()
        Dim rs As String = " insert into tmpEquityReturns (Fund,CurrentValue,YTDSaleDividend,BeginValue,YTDPurchase,FundReturns) values ('" & dtUser.Rows(0).Item("Fund") & "', " & dtUser.Rows(0).Item("Current_Value") & "," & dtUser.Rows(0).Item("Sale_and_Dividend") & "," & dtUser.Rows(0).Item("Begin_Value") & "," & dtUser.Rows(0).Item("YTDPurchases") & "," & dtUser.Rows(0).Item("FundReturns") & ")"
        myCommand.CommandText = rs
        myCommand.CommandType = CommandType.Text
        myCommand.Connection = connect
        myCommand.ExecuteNonQuery()
        connect.Close()
        conn.Close()

    End Sub


    Private Sub deleteRecord()

        Dim sql As String = ""
        Dim ttotal As Double = 0

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = contt_string
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        conn.Open()
        cmdUser.CommandText = " delete from tmpEquityReturns"
        cmdUser.CommandType = CommandType.Text
        cmdUser.Connection = conn
        cmdUser.ExecuteNonQuery()
        conn.Close()

    End Sub



    Private Sub frmEquityReturns_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub


    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        deleteRecord()
        Dim connect As New SqlClient.SqlConnection
        Dim i As Integer = 0
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        connect.ConnectionString = contt_string
        Do While i < lstFund.Items.Count


            Select Case LTrim(RTrim(Me.lstFund.Items(i)))
                Case Is = "RSA Fund"

                    dBase = "Moneytor_INV"

                Case Is = "Retiree Fund"

                    dBase = "Moneytor_RSAR"

                Case Is = "FBN Fund"

                    dBase = "Moneytor_FBN"

                Case Is = "CBN Fund"

                    dBase = "Moneytor_CBN"

                Case Is = "NNPC Fund"

                    dBase = "Moneytor_NNPC"

            End Select

            Dim cont_string As String = "data Source=p-enpower;Connection Timeout=360;Max Pool Size=600;Initial Catalog=" & dBase & ";User ID=ibs;Pwd=vaug"

            getReturns(cont_string, Me.lstFund.Items(i).ToString)

            '  cont_string = ""
            i = i + 1

        Loop




        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        cmdUser = New SqlClient.SqlCommand("select * from tmpEquityReturns", connect)
        cmdUser.CommandType = CommandType.Text
        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "ContributionControl")
        dtUser = dsUser.Tables("ContributionControl")
        DataGrid1.DataSource = dtUser

        DataGrid1.SetDataBinding(dsUser, "ContributionControl")

        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "ContributionControl"

        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn
        Dim aCol2 As New DataGridTextBoxColumn
        Dim aCol3 As New DataGridTextBoxColumn
        Dim aCol4 As New DataGridTextBoxColumn
        Dim aCol5 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "Fund"
            .HeaderText = "Fund"
            .Width = 100
        End With
        With aCol1
            .MappingName = "CurrentValue"
            .HeaderText = "Current Value"
            .Width = 150
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With
        With aCol2
            .MappingName = "YTDSaleDividend"
            .HeaderText = "YTD Sales/Dividend"
            .Width = 150
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With
        With aCol3
            .MappingName = "BeginValue"
            .HeaderText = "Beginning Value"
            .Width = 150
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With

        With aCol4
            .MappingName = "YTDPurchase"
            .HeaderText = "YTD Purchases"
            .Width = 150
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With

        With aCol5
            .MappingName = "FundReturns"
            .HeaderText = "Returns(%)"
            .Width = 50
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With





        With aGridTableStyle.GridColumnStyles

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
        If DataGrid1.TableStyles.Count <= 0 Then
            aGridTableStyle.AlternatingBackColor = Color.LightGray
            DataGrid1.TableStyles.Add(aGridTableStyle)
            ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

            '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

        Else
        End If

        'Catch ex As Exception

        'End Try


    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        Me.lstFund.Items.Add(LTrim(RTrim(Me.cbFund.Text)))

    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click

        Me.lstFund.Items.Remove(lstFund.SelectedItem)

    End Sub

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged



        Dim row As Integer = DataGrid1.CurrentRowIndex
        If DataGrid1.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
            fund = DataGrid1.Item(row, 0).ToString
            'generateDetail()
        End If

        startDatte = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub
    Private Function generateDetail() As DataTable

        Select Case fund
            Case Is = "RSA Fund"

                dBase = "Moneytor_INV"

            Case Is = "Retiree Fund"

                dBase = "Moneytor_RSAR"

            Case Is = "FBN Fund"

                dBase = "Moneytor_FBN"

            Case Is = "CBN Fund"

                dBase = "Moneytor_CBN"

        End Select

        Dim cont_string As String = "data Source=p-enpower;Connection Timeout=6000;Max Pool Size=600;Initial Catalog=" & dBase & ";User ID=ibs;Pwd=vaug"

        'getReturns(cont_string, Me.lstFund.Items(i).ToString)

        ' MsgBox("getReturnsDetails    :" & getReturnsDetails(cont_string, fund).Rows.Count)

        ' getReturnsDetails(cont_string, fund)

        '  MsgBox("" & myDt.Rows.Count)

        Return getReturnsDetails(cont_string, fund)
        'Me.lblLedgmentID.Text = DataGrid1.Item(row, 0)
        'ledgmentID = DataGrid1.Item(row, 0)
        'Dim ldamt As Double = DataGrid1.Item(row, 2)


    End Function


    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub

   

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        e.Result = generateDetail()

        'e.Result = dtUser
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        myDt = e.Result


        '  MsgBox("Completed    :" & myDt.Rows.Count)

        DataGrid2.DataSource = myDt
        'DataGrid2.SetDataBinding(dsUser, "ContributionControl")

        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "ContributionControl"

        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn
        Dim aCol2 As New DataGridTextBoxColumn
        Dim aCol3 As New DataGridTextBoxColumn
        Dim aCol4 As New DataGridTextBoxColumn
        Dim aCol5 As New DataGridTextBoxColumn
        Dim aCol6 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "Fund"
            .HeaderText = "Fund"
            .Width = 100
        End With
        With aCol1
            .MappingName = "Current_Value"
            .HeaderText = "Current Value"
            .Width = 200
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With
        With aCol2
            .MappingName = "Sale_and_Dividend"
            .HeaderText = "YTD Sales/Dividend"
            .Width = 200
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With

        With aCol3
            .MappingName = "Begin_Value"
            .HeaderText = "Beginning Value"
            .Width = 200
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With

        With aCol4
            .MappingName = "YTDPurchases"
            .HeaderText = "YTD Purchases"
            .Width = 200
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With

        With aCol5
            .MappingName = "FundReturns"
            .HeaderText = "Returns(%)"
            .Width = 100
            .Alignment = HorizontalAlignment.Left
            .Format = ("###,0##.00")
        End With
        With aCol6
            .MappingName = "name"
            .HeaderText = "Stock Name"
            .Width = 300
            .Alignment = HorizontalAlignment.Left
            ' .Format = ("###,0##.00")
        End With




        With aGridTableStyle.GridColumnStyles

            '.Add(aCol0)
            .Add(aCol6)
            .Add(aCol1)
            .Add(aCol2)
            .Add(aCol3)
            .Add(aCol4)
            .Add(aCol5)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If DataGrid2.TableStyles.Count <= 0 Then
            aGridTableStyle.AlternatingBackColor = Color.LightGray
            DataGrid2.TableStyles.Add(aGridTableStyle)
            ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

            '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

        Else
        End If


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

    
    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked

        If myDt.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New StringBuilder
                'Dim i As Integer = 0

                myWriter.Write(myDt.Columns(0).ColumnName & ",") 'MEMBER_TITLE
                myWriter.Write(myDt.Columns(1).ColumnName & ",") 'MEMBER_OTHER_NAMES
                myWriter.Write(myDt.Columns(2).ColumnName & ",") 'MEMBER_FIRSTNAME
                myWriter.Write(myDt.Columns(3).ColumnName & ",") 'MEMBER_LAST_NAME
                myWriter.Write(myDt.Columns(4).ColumnName & ",") 'SEX
                myWriter.Write(myDt.Columns(5).ColumnName & ",") 'SEX
                myWriter.Write(myDt.Columns(6).ColumnName)


                'myWriter.Write(myDt.Columns(17).ColumnName)


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < myDt.Rows.Count

                    myWriter.Write(myDt.Rows(i).Item(0).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(1).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(2).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(3).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(4).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(5).ToString() & ",")
                    myWriter.Write(myDt.Rows(i).Item(6).ToString())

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

    Private Sub lblTimer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblTimer.Click

    End Sub

    Private Sub ProgressBar1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProgressBar1.Click

    End Sub
End Class