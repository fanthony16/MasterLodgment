Public Class frmMergeLodgment
    Dim lblID As New ArrayList
    Public LedgerID As Integer = 0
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
            cmdUser = conn.CreateCommand



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Merge", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
            'myCommand.Parameters("@desc").Value = ""


            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
            'myCommand.Parameters("@lodgmentAmt").Value = 0


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            gridMerge.SetDataBinding(dsUser, "Contributioncontrol")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "Contributioncontrol"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            '            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridBoolColumn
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
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 100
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
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With
            With aCol4
                '     .MappingName = "Employer_Code"
                '    .HeaderText = "Client ID"
                .MappingName = "blngrouplodgment"
                .HeaderText = "Grouped"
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

            If gridMerge.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridMerge.TableStyles.Add(aGridTableStyle)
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
    Private Sub DataGrid1_CurrentCellChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridMerge.CurrentCellChanged
        Try
            Dim row As Integer = gridMerge.CurrentRowIndex
            gridMerge.Item(row, 0) = True
            If gridMerge.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            Me.lblLedgmentID.Text = gridMerge.Item(row, 6)
            ledgmentID = gridMerge.Item(row, 6)
            Dim ldamt As Double = gridMerge.Item(row, 2)
            '  txtLodgementAmt.Text = ldamt.ToString("N###,0##.00")
            ' txtdesc.Text = DataGrid1.Item(row, 1)
            desc = gridMerge.Item(row, 1)
            Me.grpSearchClientID.Enabled = True

            'Me.lblLedgmentID.Text = DataGrid1.Item(row, 0).ToString
            If lblID.Contains(Me.lblLedgmentID.Text) = True Then
                gridMerge.Item(row, 0) = False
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

    Private Sub gridMerge_DataSourceChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridMerge.DataSourceChanged

    End Sub

    Private Sub DataGrid1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridMerge.DoubleClick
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
        Dim sqlodgment As String = ""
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
                sqlodgment = "select  (cast (0 as bit)) as BoolColumn,Description,LocalAmount, ValueDate,TransactionDate,blngrouplodgment,ID_JournalDetail from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and  Description like  '" & emp & "' order by ValueDate  "
                'and ACC_Remarks is not null and Description like  '" & emp & "' order by ValueDate  "




            ElseIf Me.rdAmt.Checked = True Then
                sqlodgment = "select  (cast (0 as bit)) as BoolColumn, Description,LocalAmount, ValueDate,TransactionDate,blngrouplodgment,ID_JournalDetail from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and LocalAmount =  '" & txtAmount.Text & "' order by ValueDate  "
                'ACC_Remarks is not null and LocalAmount =  '" & txtAmount.Text & "' order by ValueDate  "






            Else
            End If
            '  ElseIf g = 1 Then        
            cmdUser.CommandText = sqlodgment
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            If dtUser.Rows.Count = 0 Then
                MsgBox("No Record Available...")
                gridMerge.SetDataBinding(dsUser, "ContributionControl")
                Exit Sub
            Else
            End If
            gridMerge.SetDataBinding(dsUser, "ContributionControl")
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
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 100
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
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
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
            If gridMerge.TableStyles.Count <= 0 Then
                gridMerge.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()









            '            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        lblID.Clear()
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

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridMerge.Navigate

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

    Private Sub txtSearchClient_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchClient.TextChanged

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
            '  cmdUser.CommandText = "select pkiClientID from tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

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

    Private Function isCSVFullyMapped(ByVal lodgmentID As Integer) As Boolean


        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim recCount As Integer = 0
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
'            cmdUser.CommandText = "select (balance - numCSVAmountMapped) as outStanding from contributioncontrol a,tblCSVLodgments b             where id_journaldetail = fkiJournalDetailID  and id_journaldetail = '" & lodgmentID & "'"

            cmdUser.CommandText = "select (balance - isnull((select sum(numCSVAmountMapped) from tblCSVLodgments where fkiJournalDetailID = id_journaldetail),0)) as outStanding from contributioncontrol where id_journaldetail = '" & lodgmentID & "'"

'select (balance - isnull((select sum(numCSVAmountMapped) from tblCSVLodgments where fkiJournalDetailID = id_journaldetail),0)) as outStanding from contributioncontrol where id_journaldetail = '585457'

            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            If dtUser.Rows(0).Item(0) <= 0 Then

                Return True

            ElseIf dtUser.Rows(0).Item(0) > 0 Then

                Return False

            End If

        Catch ex As Exception

            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        End Try

        conn.Close()

    End Function

    Private Function checkMtpllodgment(ByVal clientid As Integer) As Integer

        'Dim emp As String = "%" & Me.txtSearchClient.Text & "%"
        'Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim recCount As Integer = 0
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT employer_code,pmtCount FROM ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and employer_code ='" & Me.lblClientID.Text & "' order by pmtcount"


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

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        ' Dim i As Integer
        Dim recNo As Integer = 0
        If Me.lblClientID.Text = "" Then
            MsgBox("Please Select The Appropriate Client for the Lodgments...", , "Master Lodgment Client..")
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

        If MsgBox("You have Selected" & " " & lblID.Count & " " & "Lodgment to be Merged..", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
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

                If isCSVFullyMapped(lblID(aridx)) = True Then
                    MsgBox("Please Lodgment ID" & lblID(aridx).ToString & "is Already Mapped to CSV. Hence you can't Merge with another lodgment")
                    Exit Sub
                Else
                End If

                aridx = aridx + 1

            Loop

            aridx = 0
            Do While aridx < lblID.Capacity
                logMtId = lblID(aridx)
                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon

                myComm.CommandText = "update Contributioncontrol set intMasterLodgmentID = '" & lblID(0) & "',fkiGroupClientID = '" & lblClientID.Text & "',blnGroupLodgment = '1' where ID_JournalDetail='" & Convert.ToDouble(logMtId) & "' "

                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()
                '  recNo = recNo + 1
                aridx = aridx + 1
            Loop
            MsgBox("Lodgment Merged Successfully...", , "MasterLodgment Client")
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

    Private Sub btnLoad_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoad.MouseHover
        Me.ToolTip1.SetToolTip(btnLoad, "Search")
    End Sub

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover
        Me.ToolTip1.SetToolTip(btnSearch, "Search")
    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Merger")
    End Sub
End Class