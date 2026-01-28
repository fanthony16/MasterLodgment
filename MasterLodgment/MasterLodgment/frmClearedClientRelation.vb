Imports System.Text
Public Class frmClearedClientRelation

    Dim lblID As New ArrayList
    Dim SaveData As New DataTable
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


            'Else

            sql = "select  (cast (0 as bit)) as BoolColumn, * from Contributioncontrol where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' and employer_code is null "
            'Else
            'End If
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Contributioncontrol")
            dtUser = dsUser.Tables("Contributioncontrol")
            SaveData = dtUser
            DataGrid1.SetDataBinding(dsUser, "Contributioncontrol")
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
            Me.lblLedgmentID.Text = DataGrid1.Item(row, 6)
            ledgmentID = DataGrid1.Item(row, 6)
            Dim ldamt As Double = DataGrid1.Item(row, 2)
            txtLodgementAmt.Text = ldamt.ToString("N###,0##.00")
            txtdesc.Text = DataGrid1.Item(row, 1)
            desc = DataGrid1.Item(row, 1)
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
            SaveData = dtUser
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

            Dim myComm As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim myCon As New SqlClient.SqlConnection
            myCon.ConnectionString = cont_string
            myCon.Open()

            myComm.CommandText = "update contributioncontrol set employer_code = null where employer_code = 0 "
            myComm.CommandType = CommandType.Text

            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            myCon.Close()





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
        conn.ConnectionString = cont_string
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
        'conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.ConnectionString = cont_string

        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myNarration As String
        Try
            cmdUser = conn.CreateCommand
            myNarration = LTrim(RTrim(Me.cbEmployer.Text)).Replace("'", "''")
            cmdUser.CommandText = "select pkiClientID from Enpower_midas.dbo.tblclients where txtClientName = '" & myNarration & "'"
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

        'Dim emp As String = "%" & Me.txtSearchClient.Text & "%"
        'Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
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

Private Sub newRoute(ByVal CSD_Schedule As Integer, ByVal Schedule_Location As String, ByVal CSD_Part_No As Integer, ByVal CSD_Remarks As String, ByVal CSD_Recieved_Date As Date, ByVal ContributionPeriod As String, ByVal Contribution_Month_Year As String, ByVal SchedulePath As String, ByVal txtledgmentID As Integer, ByVal lblSubplan As Integer)
Dim conString As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
        Dim con As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        con.ConnectionString = conString
        con.Open()
        myComm = con.CreateCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

If lblSubplan <> 0 Then
        myComm.CommandText = "update ContributionControl set CSD_Schedule = @CSD_Schedule , Schedule_Location = @Schedule_Location, CSD_Part_No = @CSD_Part_No, CSD_Remarks = @CSD_Remarks,CSD_Recieved_Date = @CSD_Recieved_Date, ContributionPeriod = @ContributionPeriod,Contribution_Month_Year = @Contribution_Month_Year, SchedulePath = @SchedulePath, employer_code = @employer_code where ID_JournalDetail= @ID_JournalDetail "

Else

                  myComm.CommandText = "update ContributionControl set CSD_Schedule = @CSD_Schedule , Schedule_Location = @Schedule_Location, CSD_Part_No = @CSD_Part_No, CSD_Remarks = @CSD_Remarks,CSD_Recieved_Date = @CSD_Recieved_Date, ContributionPeriod = @ContributionPeriod,Contribution_Month_Year = @Contribution_Month_Year, SchedulePath = @SchedulePath where ID_JournalDetail= @ID_JournalDetail "

End If




        myComm.CommandType = CommandType.Text

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Schedule", SqlDbType.Int))
        myComm.Parameters("@CSD_Schedule").Value = CSD_Schedule

        myComm.Parameters.Add(New SqlClient.SqlParameter("@Schedule_Location", SqlDbType.VarChar))
        myComm.Parameters("@Schedule_Location").Value = Schedule_Location

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Part_No", SqlDbType.Int))
        myComm.Parameters("@CSD_Part_No").Value = CSD_Part_No

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Remarks", SqlDbType.VarChar))
        myComm.Parameters("@CSD_Remarks").Value = CSD_Remarks

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Recieved_Date", SqlDbType.DateTime))
        myComm.Parameters("@CSD_Recieved_Date").Value = CSD_Recieved_Date

myComm.Parameters.Add(New SqlClient.SqlParameter("@ContributionPeriod", SqlDbType.VarChar))
        myComm.Parameters("@ContributionPeriod").Value = ContributionPeriod

myComm.Parameters.Add(New SqlClient.SqlParameter("@Contribution_Month_Year", SqlDbType.VarChar))
        myComm.Parameters("@Contribution_Month_Year").Value = ContributionPeriod

myComm.Parameters.Add(New SqlClient.SqlParameter("@SchedulePath", SqlDbType.VarChar))
        myComm.Parameters("@SchedulePath").Value = SchedulePath

myComm.Parameters.Add(New SqlClient.SqlParameter("@ID_JournalDetail", SqlDbType.Int))
        myComm.Parameters("@ID_JournalDetail").Value = txtledgmentID

If lblSubplan <> 0 Then

myComm.Parameters.Add(New SqlClient.SqlParameter("@employer_code", SqlDbType.Int))
        myComm.Parameters("@employer_code").Value = lblSubplan


          Else

End If

            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()

End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        ' Dim i As Integer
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
                Dim myComm, myCommP As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter
                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                'myComm.Connection = myCon

               ' myComm.CommandText = "update Contributioncontrol set Employer_Code = '" & Me.lblClientID.Text & "',pmtCount = '" & recNo & "', mappedDate = '" & Date.Now & "' where ID_JournalDetail='" & Convert.ToDouble(logMtId) & "' "

myComm.CommandText = "update Contributioncontrol set Employer_Code = @Employer_Code,pmtCount = @pmtCount, mappedDate = @mappedDate where ID_JournalDetail= @ID_JournalDetail "

        myComm.CommandType = CommandType.Text
        myComm.Parameters.Add(New SqlClient.SqlParameter("@Employer_Code", SqlDbType.Int))
        myComm.Parameters("@Employer_Code").Value = lblClientID.Text

        myComm.Parameters.Add(New SqlClient.SqlParameter("@pmtCount", SqlDbType.Int))
        myComm.Parameters("@pmtCount").Value = recNo

        myComm.Parameters.Add(New SqlClient.SqlParameter("@mappedDate", SqlDbType.DateTime))
        myComm.Parameters("@mappedDate").Value = Now.Date

        myComm.Parameters.Add(New SqlClient.SqlParameter("@ID_JournalDetail", SqlDbType.Int))
        myComm.Parameters("@ID_JournalDetail").Value = CInt(logMtId)



                myComm.Connection = myCon
                myComm.ExecuteNonQuery()



                myCommP.CommandType = CommandType.Text
                myCommP.Connection = myCon
                myCommP.CommandText = "update cc set cc.totalEnrollment = (select count(pkiemailid) from enpower_midas.dbo.tblemailstatus e join enpower_midas.dbo.tblmemberfundinformation m on e.fkimemberid = m.pkimemberid join Enpower_midas.dbo.tblclients c on c.pkiclientid = m.fkiclientid where m.dtedjf < cc.valuedate and isretiree = 'false' and fkiclientid = cc.employer_code) from moneybook_fund.dbo.contributioncontrol cc where employer_code = '" & Me.lblClientID.Text & "'"
                myCommP.CommandType = CommandType.Text
                myCommP.Connection = myCon
                myCommP.ExecuteNonQuery()











                myCon.Close()
                recNo = recNo + 1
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

    Private Sub txtdesc_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtdesc.TextChanged

    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover
        Me.ToolTip1.SetToolTip(btnClose, "Close")
    End Sub

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover
        Me.ToolTip1.SetToolTip(btnSearch, "Search")
    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update")
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        saveRecord()
    End Sub

    Private Sub saveRecord()


        If SaveData.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Dim lstfileName As New ArrayList
        Dim i As Integer = 1
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)
                Dim col As Integer = SaveData.Columns.Count
                'Dim dt As DataTable = dsUser.Tables(0)
                Dim dt As DataTable = SaveData
                Dim myString As New StringBuilder

                Dim j As Integer = 0
                Do While j < dt.Rows.Count
                    'Do While i < col And i = 4
                    i = 1
                    Do While i <= 4

                        If IsDBNull(dt.Rows(j).Item(i)) = False Then
                            myWriter.Write(dt.Rows(j).Item(i).ToString())
                        End If

                        ' If i < col - 1 Then
                        If i < 4 Then
                            myWriter.Write(",")
                        End If
                        i = i + 1
                    Loop
                    myWriter.Write(myWriter.NewLine)
                    i = 0
                    j = j + 1
                Loop
                myWriter.Close()
                MsgBox("Record Exported Successfully")
                'ProgressBar.Value = 100
                'Timer1.Stop()
            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If

    End Sub

    Private Sub txtSearchClient_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchClient.TextChanged

    End Sub
End Class