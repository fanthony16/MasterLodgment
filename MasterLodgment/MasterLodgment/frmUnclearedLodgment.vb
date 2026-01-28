Public Class frmUnclearedLodgment

    Private Sub frmUnclearedLodgment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        load_team()
    End Sub
    Private Sub load_team()
        Dim arrteam As New ArrayList
        Dim i As Integer = 0
        arrteam = getTeamhead()
        'Dim sql As String = ""
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'Dim i As Integer
        'cmdUser = conn.CreateCommand
        'Try
        '    sql = "select Team_head from moneybook_fund.dbo.SaleTeam"
        '    cmdUser.CommandText = sql
        '    daUser.SelectCommand = cmdUser
        '    daUser.Fill(dsUser, "SaleTeam")
        '    dtUser = dsUser.Tables("SaleTeam")
        '    If dtUser.Rows.Count = 0 Then
        '        MsgBox(" No Records Found ")
        '        DataGrid1.SetDataBinding(dsUser, "SaleTeam")
        '        Me.txttotal.Text = ""
        '        Exit Sub
        '    Else
        '    End If
        Do While i < arrteam.Count
            cbTeam.Items.Add(arrteam.Item(i))
            i = i + 1
        Loop

        'conn.Close()
        'Catch ex As Exception
        '    MsgBox("" & ex.Message)
        'End Try

    End Sub
    Private Sub btnShowUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShowUpload.Click
        showUncleared()
    End Sub

    Private Sub showUncleared()

        Dim sql As String = ""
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
            sql = "select  ID_JournalDetail, Description,Amount ,Transaction_Date,Value_Date,ID_UnCleared,Employer_Code from ContributionUncleared where ID_JournalDetail is null order by Transaction_Date "


            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionUncleared")
            dtUser = dsUser.Tables("ContributionUncleared")
            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ")
                DataGrid1.SetDataBinding(dsUser, "ContributionUncleared")
                Me.txttotal.Text = ""
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            DataGrid1.SetDataBinding(dsUser, "ContributionUncleared")
            '  conn.Close()



            ' DataGrid1.SetDataBinding(dnsUser, "ClientLodgmentReport")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "ContributionUncleared"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            'Employer_Code
            With aCol0
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Journal ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = 200
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol2
                .MappingName = "Amount"
                .HeaderText = "Un-Cleared Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .Format = ("###,0##.00")
            End With

            With aCol3
                .MappingName = "Transaction_Date"
                .HeaderText = "Transaction Date"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol4
                .MappingName = "Value_Date"
                .HeaderText = "Value Date"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol5
                .MappingName = "Employer_Code"
                .HeaderText = "Client ID"
                .Width = 80
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol6
                .MappingName = "ID_UnCleared"
                .HeaderText = "ID"
                .Width = 20
                .Alignment = HorizontalAlignment.Right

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
            If DataGrid1.TableStyles.Count <= 0 Then
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub cbTeam_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbTeam.SelectedIndexChanged
        Me.lblTeamID.Text = geteamID(Me.cbTeam.Text)

        Try
            Dim conn As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            conn.ConnectionString = cont_string
            conn.Open()
            myComm.CommandText = "delete from ContributionUnclearedReport"
            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()
            conn.Close()
            load_team_uncleared()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub
    Private Sub load_team_uncleared()
        Dim sql As String = ""

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        cmdUser = conn.CreateCommand
        Try
            sql = "select Description,amount,transaction_date,Value_date,Employer_Code from ContributionUncleared where ID_JournalDetail is null and Employer_Code in (select pkiClientID from saleaccount where teamCode ='" & Me.lblTeamID.Text & "')"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionUncleared")
            dtUser = dsUser.Tables("ContributionUncleared")
            If dtUser.Rows.Count = 0 Then
                MsgBox("No Un-Cleared Lodgment for this team..", MsgBoxStyle.Information, "Master Lodgment")

                'Exit Sub
            Else
            End If
            Do While i < dtUser.Rows.Count
                Dim amt As Double = dtUser.Rows(i).Item("amount")
                Dim Tdate As Date = dtUser.Rows(i).Item("transaction_date")
                Dim Vdate As Date = dtUser.Rows(i).Item("Value_date")
                Dim clientID As Integer = dtUser.Rows(i).Item("Employer_Code")
                Dim Cinf As New ArrayList
                Cinf.Clear()
                Cinf = getClientInfo(clientID)


                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myComm.Connection = conn
                myComm.CommandText = "insert into ContributionUnclearedReport ( Employer_Name,Employer_Code ,Amount,Transaction_Date,Value_Date)values('" & Cinf.Item(0) & "','" & Cinf.Item(1) & "','" & amt & "','" & Tdate & "','" & Vdate & "')"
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
            Dim j As Integer = 0
            Dim ttotal As Double
            cndUser = conn.CreateCommand
            csql = "select  * from ContributionUnclearedReport order by 1 "


            cndUser.CommandText = csql
            dnaUser.SelectCommand = cndUser
            dnaUser.Fill(dnsUser, "ContributionUnclearedReport")
            dntUser = dnsUser.Tables("ContributionUnclearedReport")
            Do While j < dntUser.Rows.Count
                ttotal = ttotal + dntUser.Rows(j).Item("Amount")
                j = j + 1
            Loop

            DataGrid2.SetDataBinding(dnsUser, "ContributionUnclearedReport")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "ContributionUnclearedReport"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn

            'Employer_Code
            With aCol0
                .MappingName = "Employer_Name"
                .HeaderText = "Client's Name"
                .Width = 200
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Employer_Code"
                .HeaderText = "Client ID"
                .Width = 70
                .ReadOnly = True
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol2
                .MappingName = "Amount"
                .HeaderText = "Un-Cleared Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .Format = ("###,0##.00")
            End With

            With aCol3
                .MappingName = "Transaction_Date"
                .HeaderText = "Transaction Date"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .Format = "yyyy/MM/dd"
            End With

            With aCol4
                .MappingName = "Value_Date"
                .HeaderText = "Value Date"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .Format = "yyyy/MM/dd"
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid2.TableStyles.Count <= 0 Then
                DataGrid2.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
            txttotall.Text = Format(ttotal, "N###,0##.00")

            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub rdPerTeam_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged

        Dim row As Integer = DataGrid1.CurrentRowIndex
        desc = Me.DataGrid1.Item(row, 1)
        lodgmentAmt = Me.DataGrid1.Item(row, 2)



        UnClearCID = Me.DataGrid1.Item(row, 6)


    End Sub

    Private Sub DataGrid1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.DoubleClick

    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim i As New frmMaualUpdate
        i.ShowDialog()

        showUncleared()
    End Sub
End Class