Public Class frmLodgmentClientRelation

    Dim lblID As New ArrayList




    Public LedgerID As Integer = 0
   
    Private Sub update_table()
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            myCon.ConnectionString = cont_string
            myCon.Open()
            If dbtype = 1 Then
                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select ID_JournalDetail,Description,LocalAmount,TransactionDate,ValueDate from JournalDetail where GLActNo ='11100002' and DrCr ='-1' and ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
            ElseIf dbtype = 0 Then
                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select ID_JournalDetail,Description,LocalAmount,TransactionDate,ValueDate from JournalDetail where GLActNo ='11100003' and DrCr ='-1' and ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
            Else
            End If
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myComm.CommandText = "update ContributionControl set CSD_Schedule ='0',CSV_Verification='0',Reversals='0',Refunds='0',Balance=LocalAmount,Processed_Fund='0',Oustanding = LocalAmount where Balance Is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            MsgBox("Master Lodgement Updated Successfully", , "Master Client")

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Public Sub load_grid()
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            cmdUser = conn.CreateCommand
            'If a = 1 And b = 0 And c = 0 And d = 0 Then
            sql = "select  (cast (0 as bit)) as BoolColumn, * from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' "
            'Else
            'End If
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            DataGrid1.SetDataBinding(dsUser, "ContributionControl")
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

            Dim boolCol As New DataGridBoolColumn
            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With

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

            With aCol4
                .MappingName = "CSD_Schedule"
                .HeaderText = "Schedule Status"
                .Alignment = HorizontalAlignment.Center
            End With
            With aCol5
                .MappingName = "CSD_Remarks"
                .HeaderText = "CSD_Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol6
                .MappingName = "CSV_Verification"
                .HeaderText = "CSV Status"
                .Alignment = HorizontalAlignment.Center
            End With
            With aCol7
                .MappingName = "Verif_Remarks"
                .HeaderText = "Verif_Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol8
                .MappingName = "Reversals"
                .HeaderText = "Reversals"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol9
                .MappingName = "Refunds"
                .HeaderText = "Refunds"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol10
                .MappingName = "ACC_Remarks"
                .HeaderText = "Finance's Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol11
                .MappingName = "balance"
                .HeaderText = "Balance"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol12
                .MappingName = "Processed_Fund"
                .HeaderText = "Processed Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol13
                .MappingName = "Oustanding"
                .HeaderText = "UnProcced Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol14
                .MappingName = "FAD_Remarks"
                .HeaderText = "FAD's Remarks"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol15
                .MappingName = "Contribution_Month_Year"
                .HeaderText = "Contribution Month"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol16
                .MappingName = "Schedule_Location"
                .HeaderText = "Schedule Location"
                .Alignment = HorizontalAlignment.Right
            End With

            With aCol17
                .MappingName = "Employer_Code"
                .HeaderText = "Client ID"
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol18
                .MappingName = "TransactionDate"
                .HeaderText = "Transaction Date"
                .Alignment = HorizontalAlignment.Center
            End With


            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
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
                .Add(aCol18)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid1.TableStyles.Count <= 0 Then
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub clear_grid()

    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        'Me.txtbalance.Text = 0
        'Me.txtdesc.Text = ""
        'Me.txtLodgementAmt.Text = 0
        'Me.txtOustanding.Text = 0
        'Me.txtProcessed.Text = 0
        'Me.txtRefund.Text = 0
        'Me.txtReversal.Text = 0
        balance = 0
        Reversal = 0
        Refund = 0
        Oustanding = 0
        Processed = 0
        schedule = 0
        ledgmentID = "0"
        desc = ""
        lodgmentAmt = 0
        CSV = 0
        load_grid()
    End Sub
    Private Sub DataGrid1_CurrentCellChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged
        Try
            Dim row As Integer = DataGrid1.CurrentRowIndex
            DataGrid1.Item(row, 0) = True
            If DataGrid1.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            Me.lblLedgmentID.Text = DataGrid1.Item(row, 1)
            ledgmentID = DataGrid1.Item(row, 1)
            Dim ldamt As Double = DataGrid1.Item(row, 3)
            txtLodgementAmt.Text = ldamt.ToString("N###,0##.00")
            txtdesc.Text = DataGrid1.Item(row, 2)
            desc = DataGrid1.Item(row, 2)
            Me.grpSearchClientID.Enabled = True

            'Me.lblLedgmentID.Text = DataGrid1.Item(row, 0).ToString
            If lblID.Contains(Me.lblLedgmentID.Text) = True Then
                DataGrid1.Item(row, 0) = False
                Dim indx As Integer = lblID.IndexOf(lblLedgmentID.Text)
                lblID.RemoveAt(indx)
                Exit Sub
            End If
            'lblID.Capacity = 30
            lblID.Add(Me.lblLedgmentID.Text)

            

            
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub DataGrid1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.DoubleClick
        ''If a = 1 Then
        ''    Dim z As New frmCSDControl
        ''    z.ShowDialog(Me)
        ''ElseIf b = 1 Then
        ''    Dim x As New frmVerification
        ''    x.ShowDialog(Me)
        ''ElseIf c = 1 Then
        ''    Dim w As New frmRevRef
        ''    w.ShowDialog(Me)
        ''ElseIf d = 1 Then
        ''    Dim v As New frmFundAdmin
        ''    v.ShowDialog(Me)
        ''Else
        ''End If
    End Sub
    Private Sub search_lodgment()
        Dim sql As String = ""
        Dim emp As String = "%" & Me.txtEmpName.Text & "%"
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
            'If a = 1 And b = 0 And c = 0 And d = 0 Then
            If Me.rdEmpName.Checked = True Then
                'CDate((Me.txtEndDate.Text)).Day
                sql = "select  * from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and  Description like  '" & emp & "' order by ValueDate  "
                'and ACC_Remarks is not null and Description like  '" & emp & "' order by ValueDate  "
            ElseIf Me.rdAmt.Checked = True Then
                sql = "select  * from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and LocalAmount =  '" & txtAmount.Text & "' order by ValueDate  "
                'ACC_Remarks is not null and LocalAmount =  '" & txtAmount.Text & "' order by ValueDate  "
            Else
            End If
            '  ElseIf g = 1 Then        
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            If dtUser.Rows.Count = 0 Then
                MsgBox("No Record Available...")
                DataGrid1.SetDataBinding(dsUser, "ContributionControl")
                Exit Sub
            Else
            End If
            DataGrid1.SetDataBinding(dsUser, "ContributionControl")
            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        search_lodgment()
    End Sub
    Private Sub rdEmpName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdEmpName.CheckedChanged
        If Me.rdEmpName.Checked = True Then
            Me.txtEmpName.Enabled = True
            Me.txtAmount.Enabled = False
        Else
            Me.txtEmpName.Enabled = False
            Me.txtAmount.Enabled = True
        End If
    End Sub
    Private Sub rdAmt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAmt.CheckedChanged
        If Me.rdAmt.Checked = True Then
            Me.txtEmpName.Enabled = False
            Me.txtAmount.Enabled = True
        Else
            Me.txtEmpName.Enabled = True
            Me.txtAmount.Enabled = False
        End If
    End Sub
   

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub grpSearchClientID_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles grpSearchClientID.Enter

    End Sub
    Private Sub frmLodgmentClientRelation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.Left = 150
            Me.Top = 100
            Me.rdAmt.Checked = False
            Me.txtAmount.Enabled = False
            Me.rdEmpName.Checked = True
            Me.txtEmpName.Enabled = True
            Me.grpSearchClientID.Enabled = False
            'If g = 1 Then
            '    Me.btnRelate.Visible = True
            'Else
            '    Me.btnRelate.Visible = False
            'End If
            '''''' '  update_table()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub

    Private Sub txtSearchClient_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchClient.LostFocus
        'Me.cbEmployer.Items.Clear()
        If Me.txtSearchClient.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtSearchClient.Text = UCase(txtSearchClient.Text)
        get_employers()
    End Sub
    Private Sub get_employers()
        Dim emp As String = "%" & Me.txtSearchClient.Text & "%"
        Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=Enpower;User ID=sa;Pwd=sa"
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
                Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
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
        conn.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=Enpower;User ID=sa;Pwd=sa"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select pkiClientID from tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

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
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim i As Integer
        ' ''If Me.lblClientID.Text = "" Then
        ' ''    MsgBox("Please Select The Appropriate Client for the Lodgment...", , "Master Lodgment Client..")
        ' ''    Exit Sub
        ' ''End If
        lblID.TrimToSize()

        If MsgBox("You have Selected" & " " & lblID.Count & " " & "Rows ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            If lblID.Count <= 0 Then
                Exit Sub
            End If
        Else
            If lblID.Count <= 0 Then
                Exit Sub
            End If

            Do While i < lblID.Capacity
                MsgBox("" & lblID(i))
                i = i + 1
            Loop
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

              
                myComm.CommandText = "update ContributionControl set Employer_Code = '" & Me.lblClientID.Text & "' where ID_JournalDetail='" & Convert.ToDouble(logMtId) & "' "

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()

                aridx = aridx + 1
            Loop


            MsgBox("Master Lodgment Updated...")

            Me.cbEmployer.Text = ""
            Me.txtSearchClient.Text = ""
            Me.lblClientID.Text = ""
            Me.grpSearchClientID.Enabled = False
            lblID.Clear()
            load_grid()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try


    End Sub
End Class