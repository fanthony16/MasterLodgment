Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Text
Public Class frmInternalControl
    Public LedgerID As Integer = 0
    Dim SaveData As New DataTable
    Dim dtEmployer As New DataTable
    Dim dtPenalty As New DataTable
    Dim myClientID As Integer
    Dim penaltyAmt As Double
    Dim schedulePath As String
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    'Protected cont_string As String = "data Source=b-enpower;Initial Catalog=Moneybook_fund;User ID=ibs;Pwd=vaug"
    Private Sub frmInternalControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            Me.Left = 150
            Me.Top = 100
            Me.rdAmt.Checked = False
            Me.txtAmount.Enabled = False
            Me.rdEmpName.Checked = True
            Me.txtEmpName.Enabled = True

            If MLImports = 1 Then

                Me.btnAccount.Visible = True
                btnUploadCSV.Visible = True
                Me.btnSelect.Visible = True
                Me.btnDeSelect.Visible = True
                Me.btnMovement.Visible = True
                Me.btnDebitTCF.Visible = True
                btnBrowse.Visible = True

            ElseIf CSVUpdate = 1 Then

                Me.btnVerification.Visible = True
                Me.btnMerge.Visible = True
 
            ElseIf UploadUpdate = 1 And UDept = "FAD" Then

                Me.btnFAD.Visible = True

            ElseIf scheduleUpdate = 1 Then

                Me.btnCSD.Visible = True

            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    Private Sub saveRecord()

        If SaveData.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        'saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.Filter = "EOB files (*.eob)|*.eob"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()

            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New StringBuilder
                'Dim i As Integer = 0

                myWriter.Write(SaveData.Columns(0).ColumnName & ",")
                myWriter.Write(SaveData.Columns(1).ColumnName & ",")
                myWriter.Write(SaveData.Columns(35).ColumnName & ",")

                myWriter.Write(SaveData.Columns(2).ColumnName & ",")
                myWriter.Write(SaveData.Columns(3).ColumnName & ",")
                myWriter.Write(SaveData.Columns(36).ColumnName & ",")
                myWriter.Write(SaveData.Columns(8).ColumnName & ",")


                myWriter.Write(SaveData.Columns(12).ColumnName & ",")
                myWriter.Write(SaveData.Columns(13).ColumnName & ",")
                myWriter.Write(SaveData.Columns(15).ColumnName & ",")
                myWriter.Write(SaveData.Columns(16).ColumnName & ",")
                myWriter.Write(SaveData.Columns(17).ColumnName)


                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < SaveData.Rows.Count

                    myWriter.Write(SaveData.Rows(i).Item("ID_JournalDetail").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Description").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("EmployerName").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("LocalAmount").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("ValueDate").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("ScheduleType").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("CSV_Verification").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Reversals").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Refunds").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Balance").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Processed_Fund").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Oustanding").ToString())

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

Private Sub updateMap(ByVal id As Integer, ByVal sourceid As String)

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try

            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandText = "update ContributionControl set txtSourceID = '" & sourceid & "' where id_journaldetail = '" & id & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()

        Catch ex As Exception
          MsgBox("" & ex.Message)
        Finally
            myCon.Close()
        End Try



    End Sub


    Private Function getPenaltyLodgment() As DataTable

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try

            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandText = "select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100002' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in ('5770','9337','9338','9339','9340','9339','9338','9337','9340') and b.id_journalmaster not in (19,564,572) and a.ID_JournalDetail  not in (select ID_JournalDetail from ContributionControl) AND a.Description like '%INTEREST PENALTY'"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "Contribution")
            dtUser = dsUser.Tables("Contribution")

            Return dtUser

        Catch ex As Exception

        Finally
            myCon.Close()
        End Try



    End Function

    Private Sub update_table()
        Try
            Dim myPCon As New SqlClient.SqlConnection
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            myCon.ConnectionString = cont_string
            myCon.Open()


            If dbtype = 1 Then


                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100002' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in ('5770','9337','9338','9339','9340','9339','9338','9337','9340') and b.id_journalmaster not in (19,564,572) and a.ID_JournalDetail  not in (select ID_JournalDetail from ContributionControl)"

                dtPenalty = getPenaltyLodgment()

            ElseIf dbtype = 0 Then


                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100002' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"

            ElseIf dbtype = 2 Then


                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100003' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"


            ElseIf dbtype = 3 Then

                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100003' and a.DrCr ='-1' and substring(b.voucherno,1,3) = 'ext' and a.ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"


            ElseIf dbtype = 4 Then

                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100003' and a.DrCr ='-1' and a.ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"

            ElseIf dbtype = 5 Then

                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate,TransactionDate)select a.ID_JournalDetail,a.Description,a.LocalAmount,a.TransactionDate,a.ValueDate from JournalDetail a, JournalMaster b where b.ID_JournalMaster = a.ID_JournalMaster and b.Status = 'A' and a.GLActNo ='11100003' and a.DrCr ='-1' and a.ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"

            Else
            End If


            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()


            myComm.CommandText = "update ContributionControl set CSV_Verification='0',Reversals='0',Refunds='0',Balance=LocalAmount,Processed_Fund='0',Oustanding = LocalAmount, intMasterLodgmentID = ID_JournalDetail, blngrouplodgment = '0',EmailStatus = 0  where Balance Is null"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()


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




            myComm.CommandText = " insert into moneybook_fund.dbo.saleaccount (pkiClientID,txtclientName,isEnrolled)select pkiClientID,txtclientName,0 from Enpower_midas.dbo.tblclients where pkiClientID not in (select pkiClientID from moneybook_fund.dbo.saleaccount where pkiClientID is not null) "
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()





            'myComm.CommandText = "select pkiClientid from moneybook_fund.dbo.saleaccount where isEnrolled is null"
            myComm.CommandText = "select pkiClientid from moneybook_fund.dbo.saleaccount where isEnrolled = 0"
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "saleaccount")
            dtUser = dsUser.Tables("saleaccount")

            Dim i As Integer = 0
            Dim partcount As Integer = 0
            Dim EmpAdd As String
            Dim clientinf As New ArrayList

            Do While i < dtUser.Rows.Count
                clientinf.Clear()



                'If getEnrollStatus(dtUser.Rows(i).Item("pkiClientid")) = 0 Then
                '    partcount = 0
                'ElseIf getEnrollStatus(dtUser.Rows(i).Item("pkiClientid")) > 0 Then
                '    partcount = 1
                'Else
                'End If

                clientinf = getClientInfo(dtUser.Rows(i).Item("pkiClientid"))
                EmpAdd = clientinf.Item(3)
                EmpAdd = EmpAdd.Replace("'", "")
                myComm.CommandText = " update moneybook_fund.dbo.saleaccount set txtAddress = '" & EmpAdd & "',txtEMailAddress = '" & clientinf.Item(4) & "',isEnrolled='" & partcount & "' where pkiclientid ='" & dtUser.Rows(i).Item("pkiClientid") & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                i = i + 1
            Loop


            myComm.CommandText = "delete from moneybook_fund.dbo.SaleAccount where pkiclientid not in (select pkiclientid from Enpower_midas.dbo.tblclients)"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()

            i = 0
            If IsNothing(dtPenalty) = False Then

            Do While i < dtPenalty.Rows.Count
                movePenalty(CDbl(dtPenalty.Rows(i).Item("LocalAmount")), CInt(dtPenalty.Rows(i).Item("ID_JournalDetail")))
                i = i + 1
            Loop
              Else

            End If

            myCon.Close()
            MsgBox("Master Lodgement Updated Successfully", , "Master Client")

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub loadGridView(ByVal dt As DataTable)

        Dim counter As Integer = 0

        If Me.rdClient.Checked = True And Me.txtClientName.Text = "" Then
            MsgBox("Please Select Employer Name", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        gridContribution.Columns.Clear()
        gridContribution.Rows.Clear()
        'gridContribution.ColumnCount = 32
        gridContribution.ColumnCount = 32
        gridContribution.AllowUserToAddRows = False
        gridContribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gridContribution.Columns(0).HeaderText = "Lodgment ID"

        gridContribution.Columns(1).HeaderText = "Description"
        gridContribution.Columns(1).Width = 200

        gridContribution.Columns(2).HeaderText = "Employer Name"
        gridContribution.Columns(2).Width = 150
        gridContribution.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(3).HeaderText = "Logdment Amount"
        gridContribution.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(3).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(3).Width = 150

        gridContribution.Columns(4).HeaderText = "Value Date"
        gridContribution.Columns(4).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(4).Width = 100

        gridContribution.Columns(5).HeaderText = "Schedule Status"
        gridContribution.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridContribution.Columns(5).Width = 100

        gridContribution.Columns(6).HeaderText = "Participant Nos"
        gridContribution.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(6).Width = 100

        gridContribution.Columns(7).HeaderText = "Schedule Recived Date"
        gridContribution.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(7).Width = 100
        gridContribution.Columns(7).DefaultCellStyle.Format = "yyyy-MM-dd"

        gridContribution.Columns(8).HeaderText = "CSD 's Comment"
        gridContribution.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridContribution.Columns(8).Width = 150

        gridContribution.Columns(9).HeaderText = "CSV Status"
        gridContribution.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridContribution.Columns(9).Width = 50

        gridContribution.Columns(10).HeaderText = "CSV Remarks"
        gridContribution.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridContribution.Columns(10).Width = 50

        gridContribution.Columns(11).HeaderText = "Reversals"
        gridContribution.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(11).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(11).Width = 100

        gridContribution.Columns(12).HeaderText = "Refunds"
        gridContribution.Columns(12).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(12).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(12).Width = 100

        gridContribution.Columns(13).HeaderText = "Finance's Remarks"
        gridContribution.Columns(13).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        gridContribution.Columns(13).Width = 150

        gridContribution.Columns(14).HeaderText = "Balance"
        gridContribution.Columns(14).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(14).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(14).Width = 100

        gridContribution.Columns(15).HeaderText = "Processed Fund"
        gridContribution.Columns(15).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(15).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(15).Width = 150

        gridContribution.Columns(16).HeaderText = "UnProcessed Fund"
        gridContribution.Columns(16).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(16).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(16).Width = 150

        gridContribution.Columns(17).HeaderText = "FAD 's Remarks"
        gridContribution.Columns(17).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        gridContribution.Columns(17).Width = 100

        gridContribution.Columns(18).HeaderText = "Contribution Month"
        gridContribution.Columns(18).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        gridContribution.Columns(18).Width = 100

        gridContribution.Columns(19).HeaderText = "schedule Location"
        gridContribution.Columns(19).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        gridContribution.Columns(19).Width = 150

        gridContribution.Columns(20).HeaderText = "Transaction Date"
        gridContribution.Columns(20).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(20).Width = 100
        gridContribution.Columns(20).DefaultCellStyle.Format = "yyyy-MM-dd"

        gridContribution.Columns(21).HeaderText = "Verified Date"
        gridContribution.Columns(21).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(21).Width = 100
        gridContribution.Columns(21).DefaultCellStyle.Format = "yyyy-MM-dd"
        'Transaction Date

        gridContribution.Columns(22).HeaderText = "CSD_Schedule"
        gridContribution.Columns(22).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        gridContribution.Columns(22).Width = 100

        gridContribution.Columns(23).HeaderText = "CRU's Comment"
        gridContribution.Columns(23).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        gridContribution.Columns(23).Width = 150

        gridContribution.Columns(24).HeaderText = "Penalty Interest"
        gridContribution.Columns(24).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(24).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(24).Width = 150

        gridContribution.Columns(25).HeaderText = "Agent Account"
        gridContribution.Columns(25).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(25).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(25).Width = 150

        gridContribution.Columns(26).HeaderText = "Penalty Interest Balance"
        gridContribution.Columns(26).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(26).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(26).Width = 150

        gridContribution.Columns(27).HeaderText = "Processed Penalty"
        gridContribution.Columns(27).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(27).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(27).Width = 150

        gridContribution.Columns(28).HeaderText = "UnProcessed Penalty"
        gridContribution.Columns(28).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(28).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(28).Width = 150

        gridContribution.Columns(29).HeaderText = "TCF Movement"
        gridContribution.Columns(29).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(29).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(29).Width = 150

        gridContribution.Columns(30).HeaderText = "Grouping Status"
        gridContribution.Columns(30).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(30).Width = 100

        gridContribution.Columns(31).HeaderText = "Fund Type"
        gridContribution.Columns(31).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(31).Width = 100

        'gridContribution.Columns(31).HeaderText = "Source ID"
        'gridContribution.Columns(31).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        'gridContribution.Columns(31).Width = 100

        Do While counter < dt.Rows.Count
            '     dt.Rows(counter).Item("Description")
            Dim row As Object() = New Object() {dt.Rows(counter).Item("ID_JournalDetail"), dt.Rows(counter).Item("Description"), dt.Rows(counter).Item("EmployerName"), dt.Rows(counter).Item("LocalAmount"), dt.Rows(counter).Item("ValueDate"), dt.Rows(counter).Item("ScheduleType"), dt.Rows(counter).Item("CSD_Part_No"), dt.Rows(counter).Item("CSD_Recieved_Date"), dt.Rows(counter).Item("CSD_Remarks"), dt.Rows(counter).Item("CSV_Verification"), dt.Rows(counter).Item("Verif_Remarks"), dt.Rows(counter).Item("CalReversal"), dt.Rows(counter).Item("CalRefunds"), dt.Rows(counter).Item("ACC_Remarks"), dt.Rows(counter).Item("CalBalance"), dt.Rows(counter).Item("CalProcessed"), dt.Rows(counter).Item("CalOutStanding"), dt.Rows(counter).Item("FAD_Remarks"), dt.Rows(counter).Item("Contribution_Month_Year"), dt.Rows(counter).Item("Schedule_Location"), dt.Rows(counter).Item("TransactionDate"), dt.Rows(counter).Item("verif_date"), dt.Rows(counter).Item("CSD_Schedule"), dt.Rows(counter).Item("CRUComment"), dt.Rows(counter).Item("PanaltyPaid"), dt.Rows(counter).Item("EscrewAmt"), dt.Rows(counter).Item("NetPenalty"), dt.Rows(counter).Item("CalPenaltyProcessed"), dt.Rows(counter).Item("CalPenaltyOutstanding"), dt.Rows(counter).Item("numTCFMovement"), dt.Rows(counter).Item("GroupStatus"), dt.Rows(counter).Item("FundType")}
            ', dt.Rows(counter).Item("txtsourceid")

            gridContribution.Rows.Add(row)

            If dt.Rows(counter).Item("CSD_Schedule").ToString = "" And CInt(dt.Rows(counter).Item("CSV_Verification")) = 1 Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Brown
            End If

            If dt.Rows(counter).Item("CSD_Schedule").ToString <> "" And CInt(dt.Rows(counter).Item("CSV_Verification")) = 0 Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Purple
            End If

            If CDbl(dt.Rows(counter).Item("CalOutStanding")) <= 100 And dt.Rows(counter).Item("CSD_Schedule").ToString <> "" And CInt(dt.Rows(counter).Item("CSV_Verification")) = 1 Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Green
            End If

            If CInt(dt.Rows(counter).Item("CSV_Verification")) = 0 And dt.Rows(counter).Item("CSD_Schedule").ToString = "" Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
            End If


            If dt.Rows(counter).Item("PanaltyPaid") > 0 Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Blue
            End If

            ' MsgBox("" & (dt.Rows(counter).Item("blnEscrewMoved")).ToString)

            If dt.Rows(counter).Item("PanaltyPaid") > 0 And (dt.Rows(counter).Item("blnEscrewMoved")) = True Then
                gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Orange
            End If


            If dbtype = 4 Then
                'dt.Rows(counter).Item("intMasterID")

                If dt.Rows(counter).Item("intMasterID") Is DBNull.Value = False Then
                    gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Gray
                Else
                End If

            Else

            End If

            counter = counter + 1

        Loop



        'Dim cmb As New DataGridViewButtonColumn
        'cmb.UseColumnTextForButtonValue = True
        'cmb.Name = "Sel"
        'cmb.Text = "Update For Schedule"
        'cmb.HeaderText = "Update For Schedule"
        'gridContribution.Columns.Add(cmb)

        Dim lnkPenalty As New DataGridViewButtonColumn
        lnkPenalty.UseColumnTextForButtonValue = True
        lnkPenalty.Name = "vwSchedule"
        lnkPenalty.Text = "Filter Penalty"
        lnkPenalty.HeaderText = "Filter Penalty"


        Dim lnkReciept As New DataGridViewButtonColumn
        lnkReciept.UseColumnTextForButtonValue = True
        lnkReciept.Name = "gnReciept"
        lnkReciept.Text = "Generate Reciept"
        lnkReciept.HeaderText = "Generate Reciept"


       

        'Dim lnkTCF As New DataGridViewButtonColumn
        'lnkTCF.UseColumnTextForButtonValue = True
        'lnkTCF.Name = "lnkMain"
        'lnkTCF.Text = "Link To Main Lodgment"
        'lnkTCF.HeaderText = "Link To Main Lodgment"

        Dim lnkSelect As New DataGridViewCheckBoxColumn
        lnkSelect.FalseValue = 0
        lnkSelect.HeaderText = "Select"
        lnkSelect.Selected = False
        lnkSelect.Visible = True

        Dim lnkCRUComment As New DataGridViewButtonColumn
        lnkCRUComment.UseColumnTextForButtonValue = True
        lnkCRUComment.Name = "vwCRUComment"
        lnkCRUComment.Text = "CRU's Comment"
        lnkCRUComment.HeaderText = "CRU's Comment"
        
        Dim lnkMapMainlodgment As New DataGridViewButtonColumn
        lnkMapMainlodgment.UseColumnTextForButtonValue = True
        lnkMapMainlodgment.Name = "lnkMain"
        lnkMapMainlodgment.Text = "Link To Main Lodgment"
        lnkMapMainlodgment.HeaderText = "Link To Main Lodgment"
        lnkMapMainlodgment.Width = "150"
        lnkMapMainlodgment.Visible = False

        Dim lnkUpdateHistory As New DataGridViewButtonColumn
        lnkUpdateHistory.UseColumnTextForButtonValue = True
        lnkUpdateHistory.Name = "updSchedule"
        lnkUpdateHistory.Text = "Update History"
        lnkUpdateHistory.HeaderText = "Update History"

        Dim lnkViewSchedule As New DataGridViewButtonColumn
        lnkViewSchedule.UseColumnTextForButtonValue = True
        lnkViewSchedule.Name = "vwSchedule"
        lnkViewSchedule.Text = "View Schedule"
        lnkViewSchedule.HeaderText = "View Schedule"

        'Dim lnk7 As New DataGridViewButtonColumn
        'lnk7.UseColumnTextForButtonValue = True
        'lnk7.Name = "vwMaptoSource"
        'lnk7.Text = "Map To Source"
        'lnk7.HeaderText = "Map To Source"



        If scheduleUpdate = 1 And UDept = "FAD" Then

            lnkCRUComment.Visible = True
            lnkPenalty.Visible = True
            lnkReciept.Visible = True

        ElseIf scheduleUpdate = 0 And UDept = "FAD" Then

            lnkCRUComment.Visible = False
            lnkPenalty.Visible = False
            lnkReciept.Visible = False

        End If


        If MLImports = 1 And dbtype = 4 Then
            lnkMapMainlodgment.Visible = True
        ElseIf scheduleUpdate = 0 Then
            lnkMapMainlodgment.Visible = False
        End If

        If MLImports = 1 Then
            lnkSelect.Visible = True
        ElseIf MLImports = 0 Then
            lnkSelect.Visible = False
        End If

        gridContribution.Columns.Add(lnkPenalty)
        gridContribution.Columns.Add(lnkReciept)
        gridContribution.Columns.Add(lnkCRUComment)
        gridContribution.Columns.Add(lnkMapMainlodgment)
        gridContribution.Columns.Add(lnkSelect)
        gridContribution.Columns.Add(lnkUpdateHistory)
        gridContribution.Columns.Add(lnkViewSchedule)
        'gridContribution.Columns.Add(lnk7)

        gridContribution.ClearSelection()



          'Dim i As Integer = 0
          'Do While i < dt.Rows.Count
          '          If dt.Rows(i).Item("txtsourceid").ToString <> "" Then
          'Dim CellBtn As New DataGridViewButtonCell
          'CellBtn = (gridContribution.Rows(i).Cells(38))
          'CellBtn.Value = "trye"
          'gridContribution.Rows(i).Cells(38) = CellBtn
          '          End If
          'i = i + 1
          'Loop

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
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
            myCommand.Parameters("@desc").Value = ""

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
            myCommand.Parameters("@lodgmentAmt").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
            myCommand.Parameters("@ClientID").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
            myCommand.Parameters("@lodgmentID").Value = 0


            If Me.rdAll.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 1

            ElseIf Me.rdBlack.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 2

            ElseIf Me.rdRed.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 3

            ElseIf Me.rdOrange.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 4

            ElseIf Me.rdTorquise.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 5

            ElseIf Me.rdGreen.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 6

            ElseIf Me.rdPurple.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 7

            ElseIf Me.rdBlue.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 8

            End If

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            SaveData = dtUser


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
            Dim aCol19 As New DataGridTextBoxColumn
            Dim aCol20 As New DataGridTextBoxColumn
            Dim aCol21 As New DataGridTextBoxColumn
            Dim aCol22 As New DataGridTextBoxColumn
            Dim aCol23 As New DataGridTextBoxColumn
            Dim aCol24 As New DataGridTextBoxColumn
            Dim aCol25 As New DataGridTextBoxColumn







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
            If DataGrid1.TableStyles.Count <= 0 Then


                aGridTableStyle.AlternatingBackColor = Color.LightGray
                DataGrid1.TableStyles.Add(aGridTableStyle)
                ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua
                '
                '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

            Else

            End If
            conn.Close()
            loadGridView(SaveData)

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub clear_grid()

    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Me.txtbalance.Text = 0
        Me.txtdesc.Text = ""
        Me.txtLodgementAmt.Text = 0
        Me.txtOustanding.Text = 0
        Me.txtProcessed.Text = 0
        Me.txtRefund.Text = 0
        Me.txtReversal.Text = 0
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


    Private Sub btnAccount_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccount.Click

        Dim Ver As New frmRevRef
        Ver.Show()

    End Sub

    Private Sub btnVerification_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVerification.Click
        Dim Ver As New frmVerification
        Ver.ShowDialog(Me)
    End Sub

    Private Sub btnCSD_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCSD.Click
        Dim CSD As New frmCSDControl()
        CSD.parentype = "C"
        CSD.ShowDialog(Me)

    End Sub

   
    Private Sub search_lodgment()


        Dim sql As String = ""
        Dim emp As String = "%" & Me.txtEmpName.Text & "%"
        Dim ttotal As Double = 0

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim myComm As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable


           myComm.CommandText = " insert into moneybook_fund.dbo.saleaccount (pkiClientID,txtclientName,isEnrolled)select pkiClientID,txtclientName,0 from Enpower_midas.dbo.tblclients where pkiClientID not in (select pkiClientID from moneybook_fund.dbo.saleaccount where pkiClientID is not null) "
            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()



        cmdUser = conn.CreateCommand
        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update", conn)
        myCommand.CommandType = CommandType.StoredProcedure


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
        myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


        myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
        myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

        Try

            If Me.rdEmpName.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = txtEmpName.Text

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
                myCommand.Parameters("@lodgmentID").Value = 0



            ElseIf Me.rdAmt.Checked = True Then



                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = CDbl(txtAmount.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
                myCommand.Parameters("@lodgmentID").Value = 0



            ElseIf Me.rdClient.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = myClientID

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
                myCommand.Parameters("@lodgmentID").Value = 0


            ElseIf Me.rdLodgmentID.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
                myCommand.Parameters("@desc").Value = ""

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
                myCommand.Parameters("@lodgmentAmt").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
                myCommand.Parameters("@ClientID").Value = myClientID

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentID", SqlDbType.Int))
                myCommand.Parameters("@lodgmentID").Value = CInt(Me.txtLodgmentID.Text)

               


            End If

            If Me.rdLodgmentID.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 9

            ElseIf Me.rdAll.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 1

            ElseIf Me.rdBlack.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 2

            ElseIf Me.rdRed.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 3

            ElseIf Me.rdOrange.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 4

            ElseIf Me.rdTorquise.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 5

            ElseIf Me.rdGreen.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 6

            ElseIf Me.rdPurple.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 7

            ElseIf Me.rdBlue.Checked = True Then

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
                myCommand.Parameters("@filter").Value = 8

            End If


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")

            SaveData = dtUser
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

            'With aCol4
            '    .MappingName = "TransactionDate"
            '    .HeaderText = "Transaction Date"
            '    .Alignment = HorizontalAlignment.Center
            'End With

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
            If DataGrid1.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                DataGrid1.TableStyles.Add(aGridTableStyle)

            Else

            End If
            conn.Close()
            loadGridView(SaveData)


        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
          If Me.rdLodgmentID.Checked = True Then

          findRecords()
                    Else
          search_lodgment()

          End If

    End Sub

    

    Private Sub rdEmpName_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdEmpName.CheckedChanged
        If Me.rdEmpName.Checked = True Then
            txtLodgmentID.Enabled = False
            txtLodgmentID.Text = ""
            Me.txtEmpName.Enabled = True
            Me.txtAmount.Enabled = False
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False
            Me.Label13.Visible = False
        Else
            Me.txtEmpName.Enabled = False
            Me.txtAmount.Enabled = True
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False
        End If
    End Sub

    Private Sub rdAmt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAmt.CheckedChanged
        If Me.rdAmt.Checked = True Then
            txtLodgmentID.Enabled = False
            txtLodgmentID.Text = ""
            Me.txtEmpName.Enabled = False
            Me.txtEmpName.ReadOnly = True
            Me.txtAmount.Enabled = True
            Me.txtAmount.ReadOnly = False
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False
            Me.Label13.Visible = False
        Else
            Me.txtEmpName.ReadOnly = False
            Me.txtAmount.ReadOnly = True
            Me.txtEmpName.Enabled = True
            Me.txtAmount.Enabled = False
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False

        End If
    End Sub

    Private Sub btnUploadCSV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUploadCSV.Click
        update_table()
    End Sub

    Private Sub cmdMerge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMerge.Click
        Dim Ver As New frmMergeLodgment
        'Ver.ShowDialog(Me)
        Me.Hide()
        Ver.ShowDialog()
        Me.Show()
    End Sub

    Private Sub btnFAD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFAD.Click
        Dim Ver As New frmFundAdmin
        Ver.ShowDialog(Me)
    End Sub

   

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover
        Me.ToolTip1.SetToolTip(Me.btnSearch, "Search")
    End Sub

    Private Sub btnLoad_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoad.MouseHover
        Me.ToolTip1.SetToolTip(Me.btnLoad, "Search")
    End Sub

    Private Sub btnMerge_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnMerge.MouseHover
        Me.ToolTip1.SetToolTip(btnMerge, "Merge")
    End Sub

    Private Sub btnUploadCSV_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUploadCSV.MouseHover
        Me.ToolTip1.SetToolTip(btnUploadCSV, "Update List")
    End Sub

    Private Sub btnFAD_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFAD.MouseHover
        Me.ToolTip1.SetToolTip(btnFAD, "Comments")
    End Sub

    Private Sub btnAccount_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAccount.MouseHover
        Me.ToolTip1.SetToolTip(btnAccount, "Comments")
    End Sub

    Private Sub btnVerification_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnVerification.MouseHover
        Me.ToolTip1.SetToolTip(btnVerification, "Comments")
    End Sub

    Private Sub btnCSD_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCSD.MouseHover
        Me.ToolTip1.SetToolTip(btnCSD, "Comments")
    End Sub

    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked

        saveRecord()

    End Sub

    Private Sub txtClientName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClientName.LostFocus
        Dim i As Integer
        If Me.txtClientName.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtClientName.Text = UCase(txtClientName.Text)
        dtEmployer = get_employers(Me.txtClientName.Text)

        For i = 0 To dtEmployer.Rows.Count - 1
            Me.cbClients.Items.Add(dtEmployer.Rows(i).Item(1))
        Next

    End Sub



    Public Function get_employers(ByVal employerName As String) As DataTable
        Dim emp As String = "%" & employerName & "%"

        Me.cbClients.Items.Clear()


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT pkiClientID,txtClientName FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")


            Return dtUser

       
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        Finally
            conn.Close()
        End Try

    End Function

    Private Sub rdClient_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdClient.CheckedChanged

        If Me.rdClient.Checked = True Then
            txtLodgmentID.Enabled = False
            txtLodgmentID.Text = ""
            Me.txtEmpName.Enabled = False
            Me.txtEmpName.ReadOnly = True
            Me.txtAmount.Enabled = False
            Me.txtAmount.ReadOnly = True
            Me.cbClients.Visible = True
            Me.txtClientName.Visible = True
        Else

            Me.Label13.Visible = False
            Me.txtEmpName.ReadOnly = False
            Me.txtAmount.ReadOnly = True
            Me.txtEmpName.Enabled = True
            Me.txtAmount.Enabled = False
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False

        End If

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


            cmdUser.CommandText = "select pkiClientID from Enpower_midas.dbo.tblclients where txtClientName = '" & LTrim(RTrim(Me.cbClients.Text.Replace("'", "''"))) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            myClientID = dtUser.Rows(0).Item(0)
            conn.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try

    End Sub

    
    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged

        Try

            Dim row As Integer = DataGrid1.CurrentRowIndex
            If DataGrid1.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If

            Me.lblLedgmentID.Text = DataGrid1.Item(row, 0)
            ledgmentID = DataGrid1.Item(row, 0)
            Dim ldamt As Double = DataGrid1.Item(row, 2)
            txtLodgementAmt.Text = ldamt.ToString("N###,0##.00")

            lodgmentAmt = DataGrid1.Item(row, 2)
            txtdesc.Text = DataGrid1.Item(row, 1)
            desc = DataGrid1.Item(row, 1)

            If DataGrid1.Item(row, 13).ToString = "" Then
                txtbalance.Text = 0
                balance = 0
            Else
                Dim bal As Double = DataGrid1.Item(row, 13)
                txtbalance.Text = bal.ToString("N###,0##.00")
                balance = DataGrid1.Item(row, 13)
            End If

            If DataGrid1.Item(row, 10).ToString = "" Then

                txtReversal.Text = 0
                Reversal = 0
            Else
                Dim rev As Double = DataGrid1.Item(row, 10)
                txtReversal.Text = rev.ToString("N###,0##.00")
                Reversal = DataGrid1.Item(row, 10)

            End If

            If DataGrid1.Item(row, 11).ToString = "" Then
                txtRefund.Text = 0
                Refund = 0
            Else
                Dim ref As Double = DataGrid1.Item(row, 11)
                txtRefund.Text = ref.ToString("N###,0##.00")
                Refund = DataGrid1.Item(row, 11)
            End If

            If DataGrid1.Item(row, 15).ToString = "" Then
                txtOustanding.Text = 0
                Oustanding = 0
            Else
                Dim outs As Double = DataGrid1.Item(row, 15)
                txtOustanding.Text = outs.ToString("N###,0##.00")
                Oustanding = DataGrid1.Item(row, 15)
            End If

            If DataGrid1.Item(row, 14).ToString = "" Then
                txtProcessed.Text = 0
                Processed = 0
            Else
                Dim proc As Double = DataGrid1.Item(row, 14)
                txtProcessed.Text = proc.ToString("N###,0##.00")
                Processed = DataGrid1.Item(row, 14)
            End If


            If DataGrid1.Item(row, 21).ToString = "" Then
                Me.lblSchedule.Text = 0
                schedule = 2
            Else
                lblSchedule.Text = DataGrid1.Item(row, 21).ToString
                schedule = DataGrid1.Item(row, 21)
            End If


            If DataGrid1.Item(row, 8).ToString = "" Then
                Me.lblVerification.Text = 0
                CSV = 0
            Else
                lblVerification.Text = DataGrid1.Item(row, 8).ToString
                CSV = DataGrid1.Item(row, 8).ToString
            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub DataGrid1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.DoubleClick

      

        If UDept = "CSD" And SysAdmin = 1 Then

            Dim v As New frmCRUComments
            v.LID = ledgmentID
            v.ShowDialog(Me)

        Else

        End If
       


    End Sub


    Private Sub gridContribution_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridContribution.CellClick

        Try

            Me.lblLedgmentID.Text = Me.gridContribution.Rows(e.RowIndex).Cells(0).Value.ToString()

            ledgmentID = Me.gridContribution.Rows(e.RowIndex).Cells(0).Value
            Dim ldamt As Double = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(3).Value)
            txtLodgementAmt.Text = ldamt.ToString("N###,0##.00")

            lodgmentAmt = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(3).Value)
            txtdesc.Text = Me.gridContribution.Rows(e.RowIndex).Cells(1).Value.ToString
            desc = Me.gridContribution.Rows(e.RowIndex).Cells(1).Value.ToString

            If Me.gridContribution.Rows(e.RowIndex).Cells(14).Value.ToString = "" Then
                txtbalance.Text = 0
                balance = 0
            Else
                Dim bal As Double = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(14).Value)
                txtbalance.Text = bal.ToString("N###,0##.00")
                balance = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(14).Value)
            End If

            If Me.gridContribution.Rows(e.RowIndex).Cells(11).Value.ToString = "" Then
                txtReversal.Text = 0
                Reversal = 0
            Else
                Dim rev As Double = Me.gridContribution.Rows(e.RowIndex).Cells(11).Value
                txtReversal.Text = rev.ToString("N###,0##.00")
                Reversal = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(11).Value)

            End If

            If Me.gridContribution.Rows(e.RowIndex).Cells(12).Value.ToString = "" Then
                txtRefund.Text = 0
                Refund = 0
            Else
                Dim ref As Double = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(12).Value)
                txtRefund.Text = ref.ToString("N###,0##.00")
                Refund = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(12).Value)
            End If


            If Me.gridContribution.Rows(e.RowIndex).Cells(16).Value.ToString = "" Then
                txtOustanding.Text = 0
                Oustanding = 0
            Else
                Dim outs As Double = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(16).Value)
                txtOustanding.Text = outs.ToString("N###,0##.00")
                Oustanding = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(16).Value)
            End If

            If Me.gridContribution.Rows(e.RowIndex).Cells(15).Value.ToString = "" Then
                txtProcessed.Text = 0
                Processed = 0
            Else
                Dim proc As Double = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(15).Value)
                txtProcessed.Text = proc.ToString("N###,0##.00")
                Processed = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(15).Value)
            End If


            If Me.gridContribution.Rows(e.RowIndex).Cells(29).Value.ToString = "" Then
                Me.txtTCFMovement.Text = 0
                Processed = 0

            Else
                Dim TCFMovement As Double = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(29).Value)
                txtTCFMovement.Text = TCFMovement.ToString("N###,0##.00")
                Processed = CDbl(Me.gridContribution.Rows(e.RowIndex).Cells(29).Value)
            End If

'txtTCFMovement


            If Me.gridContribution.Rows(e.RowIndex).Cells(22).Value.ToString = "" Then
                Me.lblSchedule.Text = 0
                schedule = 2
            Else
                lblSchedule.Text = Me.gridContribution.Rows(e.RowIndex).Cells(22).Value.ToString
                schedule = (Me.gridContribution.Rows(e.RowIndex).Cells(22).Value.ToString)
            End If


            If Me.gridContribution.Rows(e.RowIndex).Cells(9).Value.ToString = "" Then
                Me.lblVerification.Text = 0
                CSV = 0
            Else
                lblVerification.Text = Me.gridContribution.Rows(e.RowIndex).Cells(9).Value.ToString
                CSV = Me.gridContribution.Rows(e.RowIndex).Cells(9).Value.ToString
            End If

            Intbalance = gridContribution.Rows(e.RowIndex).Cells(26).Value.ToString
            IntOustanding = gridContribution.Rows(e.RowIndex).Cells(28).Value.ToString
            IntProcessed = gridContribution.Rows(e.RowIndex).Cells(27).Value.ToString
            IntlodgmentAmt = gridContribution.Rows(e.RowIndex).Cells(24).Value.ToString

            Me.txtIntPenalty.Text = IntlodgmentAmt
            Me.txtIntBalance.Text = Intbalance
            Me.txtIntProcessed.Text = IntProcessed
            Me.txtIntOutStanding.Text = IntOustanding


            If e.ColumnIndex = 31 And IntlodgmentAmt = 0 And penaltyAmt = 0 Then
                Dim txt As String
                txt = InputBox("Please Enter Penalty Amount to be moved...", "Penalty Movement")
                If MsgBox("Do You Want to Complete the Penalty Filtering Now?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then


                    If doubleChecker(txt) = False Then
                        MsgBox("Invalid Input Data", MsgBoxStyle.Information)
                        Exit Sub
                    Else
                        penaltyAmt = CDbl(txt)
                    End If

                    If CDbl(Oustanding) < penaltyAmt Then

                        MsgBox("No sufficient fund to move", MsgBoxStyle.Information)
                        Exit Sub
                    Else
                    End If


                    IntlodgmentAmt = penaltyAmt
                    movePenalty(penaltyAmt, CInt(lblLedgmentID.Text))
                    IntlodgmentAmt = 0
                    penaltyAmt = 0
                    Dim csd As New frmCSDControl
                    csd.update_details("Penalty Interest", ledgmentID)
                Else
                End If


            End If

            If e.ColumnIndex = 33 Then

                Dim v As New frmCRUComments
                v.LID = ledgmentID
                v.ShowDialog(Me)

            End If

            If e.ColumnIndex = 34 Then
                Dim i As New frmAllLodgementoRefund

                i.cont_string = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
                i.ShowDialog()

                Dim conn As New SqlClient.SqlConnection
                conn.ConnectionString = cont_string
                conn.Open()
                Dim cmdUser As New SqlClient.SqlCommand
                Dim daUser As New SqlClient.SqlDataAdapter
                Dim dsUser As New DataSet
                Dim dtUser As New DataTable


                cmdUser = conn.CreateCommand
                cmdUser.CommandText = "update contributioncontrol set intMasterID ='" & ledgmentID & "' where id_journaldetail = '" & lblLedgmentID.Text & "' "
                cmdUser.CommandType = CommandType.Text
                cmdUser.Connection = conn
                cmdUser.ExecuteNonQuery()
                conn.Close()

                'daUser.SelectCommand = cmdUser
                'daUser.Fill(dsUser, "tblclients")
                'dtUser = dsUser.Tables("tblclients")


            End If

            If e.ColumnIndex = 32 And SaveData.Rows.Count > 0 Then
                Dim i As New frmLodgmentReciept
                ' Dim i As New frmLodgmentReciept(ledgmentID, SaveData.Rows(e.RowIndex).Item("EmployerName"), SaveData.Rows(e.RowIndex).Item("address1"), SaveData.Rows(e.RowIndex).Item("address2"), SaveData.Rows(e.RowIndex).Item("address3"))
                ' i.id = ledgmentID
                i.ini(ledgmentID, SaveData.Rows(e.RowIndex).Item("EmployerName").ToString, SaveData.Rows(e.RowIndex).Item("address1").ToString, SaveData.Rows(e.RowIndex).Item("address2").ToString, SaveData.Rows(e.RowIndex).Item("address3").ToString, SaveData.Rows(e.RowIndex).Item("city").ToString, SaveData.Rows(e.RowIndex).Item("state").ToString)

                '  i.empName = SaveData.Rows(e.RowIndex).Item("EmployerName")
                ' i.address1 = SaveData.Rows(e.RowIndex).Item("address1")
                'i.address2 = SaveData.Rows(e.RowIndex).Item("address2")
                'i.address3 = SaveData.Rows(e.RowIndex).Item("address3")
                i.ShowDialog()

            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



        If e.ColumnIndex = 36 Then

            Dim j As New General, dt As New DataTable
            j.initialDBConnection()
            dt = j.getContribution(CInt(Me.gridContribution.Rows(e.RowIndex).Cells(0).Value.ToString))
            ledgmentID = dt.Rows(0).Item("ID_JournalDetail")
            desc = dt.Rows(0).Item("Description")
            balance = dt.Rows(0).Item("balance")
            lodgmentValDate = dt.Rows(0).Item("valuedate")
            lodgmentAmt = dt.Rows(0).Item("LocalAmount")

            Dim pDetails As New LodgmentProcessedSearch
            pDetails.load_grid(ledgmentID)
            pDetails.ShowDialog()

        ElseIf e.ColumnIndex = 37 Then

            Dim j As New General, dt As New DataTable
            j.initialDBConnection()
            dt = j.getContribution(CInt(Me.gridContribution.Rows(e.RowIndex).Cells(0).Value.ToString))
            schedulePath = dt.Rows(0).Item("SchedulePath").ToString

            If schedulePath = "" Then
                MsgBox("Schedule Not Mapped Yet", MsgBoxStyle.Information)
                Exit Sub
            ElseIf schedulePath <> "" Then

                Try
                    Dim str() As String = schedulePath.Split("|")
                    Dim FI As FileInfo, fileExt As String, i As Integer = 0

                    Do While i < str.Length

                        FI = New FileInfo(str(i).Trim.ToString)
                        fileExt = FI.Extension

                        Select Case fileExt.ToLower
                            Case Is = ".xls"
                                Process.Start("EXCEL", str(i).Trim.ToString)
                            Case Is = ".xlsx"
                                Process.Start("EXCEL", str(i).Trim.ToString)
                            Case Is = ".csv"
                                Process.Start("EXCEL", str(i).Trim.ToString)
                            Case Is = ".pdf"
                                Process.Start("ACRORD32", str(i).Trim.ToString)
                            Case Is = ".PDF"
                                Process.Start("ACRORD32", str(i).Trim.ToString)
                            Case Is = ".doc"
                                Process.Start("WINWORD", str(i).Trim.ToString)
                            Case Is = ".docx"
                                Process.Start("WINWORD", str(i).Trim.ToString)
                            Case Is = ".jpg"
                                Process.Start("EXPLORER", str(i).Trim.ToString)
                            Case Is = ".PNG"
                                Process.Start("EXPLORER", str(i).Trim.ToString)
                         End Select
                        i = i + 1
                    Loop

                Catch ex As Exception
                    MsgBox("Error opening schedule.." & ex.Message, MsgBoxStyle.Information)
                End Try


            End If
        ElseIf e.ColumnIndex = 38 Then

         Dim frmMap As New frmMapSource
         frmMap.ShowDialog()
         If ledgmentID <> 0 And sourceID <> "" Then
                    If MsgBox("Do You want to Continue Mapping !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                              updateMap(ledgmentID, sourceID)
                    Else
                              Exit Sub
                    End If

         Else
                    Exit Sub
         End If




        End If

    End Sub
    Private Sub movePenalty(ByVal penaltyAmt As Double, ByVal ID As Integer)
        Try

            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim netPenalty As Double = penaltyAmt * 0.5
            myCon.ConnectionString = cont_string
            myCon.Open()

            '  myComm.CommandText = "update contributioncontrol set PanaltyPaid = '" & penaltyAmt & "', NetPenalty = '" & netPenalty & "'  ,EscrewAmt = '" & netPenalty & "',PenaltyOutstanding = '" & netPenalty & "',balance = (balance - '" & penaltyAmt & "'),oustanding = (oustanding - '" & penaltyAmt & "'),PenaltyProcessed = 0 where id_journaldetail = '" & ID & "'"
            netPenalty = 0
            myComm.CommandText = "update contributioncontrol set PanaltyPaid = '" & penaltyAmt & "', NetPenalty = '" & penaltyAmt & "'  ,EscrewAmt = '" & netPenalty & "',PenaltyOutstanding = '" & penaltyAmt & "',balance = (balance - '" & penaltyAmt & "'),oustanding = (oustanding - '" & penaltyAmt & "'),PenaltyProcessed = 0 where id_journaldetail = '" & ID & "'"

            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            myCon = Nothing
            myComm = Nothing

        Catch ex As Exception

        End Try

    End Sub

    Public Function doubleChecker(ByVal txt As String) As Boolean

        Try
            Dim i As Double = CDbl(txt)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Sub btnMovement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMovement.Click

        Dim i As Integer = 0, arySelected As New ArrayList
        Dim rCount As Integer = Me.gridContribution.RowCount
        arySelected.Clear()
        Do While i < rCount
            If CBool(gridContribution.Item(30, i).Value) = True And CDbl(gridContribution.Item(25, i).Value) > 0 Then
                arySelected.Add(gridContribution.Item(0, i).Value)

            Else
            End If
            i = i + 1
        Loop
        arySelected.TrimToSize()
        MsgBox("" & arySelected.Count.ToString)
        movedAmount(arySelected)

    End Sub

    Private Sub movedAmount(ByVal ID As ArrayList)
        Dim i As Integer = 0
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        Try
            myCon.ConnectionString = cont_string
            If MsgBox("Are You Ready To Moved to Escrew Account Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                myCon.Open()
                Do While i < ID.Count

                    myComm.CommandText = "update contributioncontrol set blnEscrewMoved  = 1 where ID_JournalDetail ='" & CInt(ID.Item(i)) & "'"
                    myComm.CommandType = CommandType.Text
                    myComm.Connection = myCon
                    myComm.ExecuteNonQuery()

                    i = i + 1
                Loop

                myCon.Close()

            Else
                Exit Sub
            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click

        Dim i As Integer = 0
        Dim rCount As Integer = Me.gridContribution.RowCount

        Do While i < rCount
            gridContribution.Item(30, i).Value = True
            i = i + 1
        Loop

    End Sub

    Private Sub btnDeSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeSelect.Click


        Dim i As Integer = 0
        Dim rCount As Integer = Me.gridContribution.RowCount

        Do While i < rCount
            gridContribution.Item(30, i).Value = False
            i = i + 1
        Loop


    End Sub

    

    Private Sub btnMovement_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnMovement.MouseHover
        Me.ToolTip1.SetToolTip(btnMovement, "Move Agent Commission")
    End Sub

    Private Sub btnDeSelect_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeSelect.MouseHover

        Me.ToolTip1.SetToolTip(btnDeSelect, "DeSelect All Lodgments")

    End Sub

    Private Sub btnSelect_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSelect.MouseHover

        Me.ToolTip1.SetToolTip(btnSelect, "Select All Lodgments")

    End Sub

    Private Sub rdBlack_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBlack.CheckedChanged

    End Sub

    Private Sub rdBlack_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdBlack.MouseHover

        Me.ToolTip1.SetToolTip(rdBlack, "Unprocessed")

    End Sub

    Private Sub rdTorquise_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdTorquise.CheckedChanged

    End Sub

    Private Sub rdTorquise_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdTorquise.MouseHover
        Me.ToolTip1.SetToolTip(rdTorquise, "No Schedule")
    End Sub

    

    Private Sub rdPurple_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdPurple.MouseHover
        Me.ToolTip1.SetToolTip(rdPurple, "No CSV")
    End Sub

    

    Private Sub rdGreen_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdGreen.MouseHover
        Me.ToolTip1.SetToolTip(rdGreen, "Fully Processed")
    End Sub

    

    Private Sub rdRed_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdRed.MouseHover
        Me.ToolTip1.SetToolTip(rdRed, "No Schedule, No CSV")
    End Sub

    

    Private Sub rdBlue_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdBlue.MouseHover
        Me.ToolTip1.SetToolTip(rdBlue, "Penalty")
    End Sub

   

    Private Sub rdOrange_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdOrange.MouseHover
        Me.ToolTip1.SetToolTip(rdOrange, "Moved Commission")
    End Sub

    Private Sub txtClientName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtClientName.TextChanged

    End Sub

    Private Sub btnDebitTCF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDebitTCF.Click

        getTCFMovement()

        'Dim filepath As String = "C:\deleted\text.csv"
        'System.IO.File.WriteAllText(filepath, Str.ToString)

        'Process.Start("EXCEL", filepath)

        'If MsgBox("Do You Want Complete The Transaction as TCF Debit From the Lodgments?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

        'readFile(filepath)

        'Else

        ' Exit Sub

        'End If


    End Sub

    Private Sub getTCFMovement()

        Dim myCon As New SqlClient.SqlConnection
        Dim Command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dtUser As New DataTable
        Dim dsUser As New DataSet

        myCon.ConnectionString = cont_string
        myCon.Open()

        Command = myCon.CreateCommand
        Command.CommandText = "select numTotalContribution	TotalContribution,intLodgmentID LodgmentID, txtEmployerName EmployerName,	txtEmployeeName EmployeeName from enpower_midas..tblcsvtcfrows where dtefinanceapproved is not null"

        daUser.SelectCommand = Command
        daUser.Fill(dsUser, "TCFRows")
        dtUser = dsUser.Tables("TCFRows")

        If dtUser.Rows.Count = 0 Then
            MsgBox(" No Records Found ")

            Exit Sub
        Else

            saveRecord(dtUser)

        End If





    End Sub


    Private Sub saveRecord(ByVal SaveData As DataTable)
        Dim filepath As String = Path.GetDirectoryName(Application.ExecutablePath)
        If SaveData.Rows.Count = 0 Then
            MsgBox("No Available TCF Movement", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        'Dim myStream As IO.Stream

        Dim str As New StringBuilder
        i = 0
        Do While i < SaveData.Rows.Count

            str.Append(SaveData.Rows(i).Item("LodgmentID").ToString() & ",")
            str.Append(SaveData.Rows(i).Item("TotalContribution").ToString() & ",")
            str.Append(SaveData.Rows(i).Item("EmployerName").ToString() & ",")
            str.Append(SaveData.Rows(i).Item("EmployeeName").ToString())
            str.AppendLine()

            i = i + 1

        Loop
        filepath = "C:\deleted\text.csv"
        System.IO.File.WriteAllText(filepath, str.ToString)

        Process.Start("EXCEL", filepath)

        If MsgBox("Do You Want to Complete The Transaction as TCF Debit From the Lodgment(s)?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            readFile(filepath)

        Else

            Exit Sub

        End If





    End Sub
    Private Sub readFile(ByVal fileName As String)
        Try

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String
            Dim pinarray As New ArrayList
            Dim dtUser As New DataTable, dsUser As New DataSet, daUser As New SqlClient.SqlDataAdapter, conn As New SqlClient.SqlConnection, Command As New SqlClient.SqlCommand
            'Dim cont_string As String = "data Source=.;Initial Catalog=Moneybook_Fund;Connection Timeout=360;Max Pool Size=600;User ID=sa;Pwd=fanthony16"
            ' Load the file.
            conn.ConnectionString = cont_string
            conn.Open()
            strfilename = fileName

            'Check if file exist
            If File.Exists(strfilename) Then
                Dim tmpstream As StreamReader = File.OpenText(strfilename)
                Dim strlines() As String
                Dim strline() As String
                'Load content of file to strLines array



                strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)
                'Do While tmpstream.Peek() >= 0
                '    MsgBox("Testing :" & tmpstream.ReadLine())
                'Loop


                ' Redimension the array.
                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")
                num_cols = UBound(strline)


                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 0 To num_rows

                    strline = strlines(x).Split(",")
                    Dim LodgmentID As Integer, TotalContribution As Double

                    LodgmentID = LTrim(RTrim(strline(0).ToString))
                    TotalContribution = CDbl(LTrim(RTrim(strline(1)).ToString))



                    Command = conn.CreateCommand
                    Command.CommandText = "select count(*) from moneybook_fund.dbo.contributioncontrol where intMasterLodgmentID = '" & LodgmentID & "'"

                    daUser.SelectCommand = Command
                    daUser.Fill(dsUser, "ContributionControl")
                    dtUser = dsUser.Tables("ContributionControl")


                    If dtUser.Rows(0).Item(0) = 1 Then


                        Command.CommandText = "ml_sp_TCFLodgementDebit"
                        Command.CommandType = CommandType.StoredProcedure

                        Command.Parameters.Add("@lodgmentID", SqlDbType.Int)
                        Command.Parameters("@lodgmentID").Value = CInt(LodgmentID)

                        Command.Parameters.Add("@Amount", SqlDbType.Decimal)
                        Command.Parameters("@Amount").Value = TotalContribution

                        Command.ExecuteNonQuery()

                        'sqlTran.Commit()





                    ElseIf dtUser.Rows(0).Item(0) > 1 Then



                        Dim myCon As New SqlClient.SqlConnection
                        Dim myComm As New SqlClient.SqlCommand
                        Dim cmdUser As New SqlClient.SqlCommand
                        Dim daaUser As New SqlClient.SqlDataAdapter
                        Dim dssUser As New DataSet
                        Dim dttUser As New DataTable
                        Dim i As Integer = 0, uploadAmt As Decimal = 0
                        myComm.CommandTimeout = 1000
                        myCon.ConnectionString = cont_string

                        myCon.Open()


                        uploadAmt = dtUser.Rows(i).Item("UploadedAmount")


                        Dim j As Integer = 0
                        dttUser = New DataTable
                        dssUser = New DataSet
                        daaUser = New SqlClient.SqlDataAdapter
                        cmdUser.Connection = myCon
                        cmdUser.CommandText = "select id_journaldetail,oustanding,balance from contributioncontrol where intMasterLodgmentID = '" & LodgmentID & "' order by oustanding desc"
                        cmdUser.CommandType = CommandType.Text
                        daaUser.SelectCommand = cmdUser
                        daaUser.Fill(dssUser, "contributioncontrol")
                        dttUser = dssUser.Tables("contributioncontrol")

                        Do While j < dttUser.Rows.Count


                            If TotalContribution > dttUser.Rows(j).Item("oustanding") And TotalContribution > 0 Then


                                cmdUser = New SqlClient.SqlCommand
                                cmdUser.Connection = myCon
                                cmdUser.CommandText = "update moneybook_fund.dbo.contributioncontrol set numTCFMovement = isnull(numTCFMovement,0) + '" & dttUser.Rows(j).Item("oustanding") & "',Oustanding = Oustanding - '" & dttUser.Rows(j).Item("oustanding") & "',balance = balance  - '" & dttUser.Rows(j).Item("oustanding") & "' where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"
                                cmdUser.CommandType = CommandType.Text
                                cmdUser.ExecuteNonQuery()



                                cmdUser = New SqlClient.SqlCommand
                                cmdUser.Connection = myCon
                                cmdUser.CommandText = "insert into TCFMovementDetaill (ID,Amount,D_ate,U_ser,User_PostDate) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & dttUser.Rows(j).Item("oustanding") & "','" & Now.Date & "','" & Now & "')"
                                cmdUser.CommandType = CommandType.Text
                                cmdUser.ExecuteNonQuery()



                            ElseIf dttUser.Rows(j).Item("oustanding") - TotalContribution > -100 And TotalContribution > 0 Then



                                cmdUser = New SqlClient.SqlCommand
                                cmdUser.Connection = myCon
                                cmdUser.CommandText = "update moneybook_fund.dbo.contributioncontrol set numTCFMovement = isnull(numTCFMovement,0) + '" & TotalContribution & "',Oustanding = Oustanding - '" & TotalContribution & "',balance = balance  - '" & TotalContribution & "'  where id_journaldetail = '" & dttUser.Rows(j).Item("id_journaldetail") & "'"
                                cmdUser.CommandType = CommandType.Text
                                cmdUser.ExecuteNonQuery()




                                cmdUser = New SqlClient.SqlCommand
                                cmdUser.Connection = myCon
                                cmdUser.CommandText = "insert into moneybook_fund.dbo.TCFMovementDetaill (ID,Amount,D_ate,U_ser,User_PostDate) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & TotalContribution & "','" & Now.Date & "','" & Now & "'))"
                                cmdUser.CommandType = CommandType.Text
                                cmdUser.ExecuteNonQuery()



                                TotalContribution = TotalContribution - TotalContribution


                            End If


                            TotalContribution = TotalContribution - dttUser.Rows(j).Item("oustanding")

                            j = j + 1
                        Loop

                        myCon.Close()


                    End If

                Next
                MsgBox("Transaction Conpleted")
            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub btnDebitTCF_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDebitTCF.MouseHover

        Me.ToolTip1.SetToolTip(btnDebitTCF, "Auto Apply TCF Fund Movement")

    End Sub

    Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowse.Click


        Dim strFilePath As String = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            lstfileName.Add(OFD.FileNames(Counter))
        Next

        If lstfileName.Count = 0 Then
            Exit Sub
        Else
        End If


        ' txtfilename.Text = lstfileName.Item(0)



        fname = lstfileName.Item(0)
        Dim aryfile As Array = fname.Split("\")
        Array.Reverse(aryfile)
        fileName = aryfile(0)
        i = aryfile.Length - 1

        Do While i > 0
            If i = aryfile.Length - 1 Then
                strFilePath = strFilePath + aryfile(i)
            Else
                strFilePath = strFilePath + "\" + aryfile(i)
            End If
            i = i - 1
        Loop

        If MsgBox("Do You Want to Complete The Transaction as TCF Debit From the Lodgment(s)?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes And strFilePath <> "" And fileName <> "" Then

            readFile(strFilePath & "\" & fileName)

        Else

            Exit Sub

        End If





    End Sub

    Private Sub btnBrowse_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBrowse.MouseHover

        Me.ToolTip1.SetToolTip(btnBrowse, "Apply TCF Fund Movement From File")

    End Sub

    Private Sub GroupBox5_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox5.Enter

    End Sub

    Private Sub findRecords()

        Dim iCount As Integer = 0
        Dim str As String = ""

Try


        If txtLodgmentIDs.Lines.Length > 1 Then

            Do While iCount < txtLodgmentIDs.Lines.Length
                If iCount = 0 And doubleChecker(txtLodgmentIDs.Lines(0).ToString) = True Then
                    str = Me.txtLodgmentIDs.Lines(iCount)
                ElseIf iCount < txtLodgmentIDs.Lines.Length - 1 And doubleChecker(txtLodgmentIDs.Lines(iCount).ToString) = True Then
                    str = str & "," & Me.txtLodgmentIDs.Lines(iCount)
                ElseIf iCount = txtLodgmentIDs.Lines.Length - 1 And doubleChecker(txtLodgmentIDs.Lines(iCount).ToString) = True Then
                    str = str & "," & Me.txtLodgmentIDs.Lines(iCount)
                End If
                iCount = iCount + 1
            Loop


        ElseIf txtLodgmentIDs.Lines.Length = 1 Then

            str = Me.txtLodgmentIDs.Lines(0)

        End If


Me.loadGridView(getLodgmentsByIDs(str.Replace("'", "")))

Catch ex As Exception
 MsgBox("Error Retrieve Lodgments By ID(s)..." & ex.Message)
End Try

    End Sub

Private Function getLodgmentsByIDs(ByVal str As String) As DataTable

        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            command.Connection = conn

            command.CommandText = "select  * ,(select txtclientname from Enpower_midas.dbo.tblclients where pkiclientid = a.Employer_Code) as EmployerName,(select case when CSD_Schedule = 0 then 'Soft' when CSD_Schedule = 1 then 'Hard' when CSD_Schedule = 2 then 'Scanned' when CSD_Schedule is null then 'None' end) as ScheduleType, (select case when blnGroupLodgment = 0 then 0  when blnGroupLodgment = 1 then intMasterLodgmentID end) GroupStatus,(select isnull(sum(amount),0) from dbo.LogdeRefundDetaill where id = a.id_journaldetail) as CalRefunds,(select isnull(sum(amount),0) from dbo.LogdeReversalDetaill where id = a.id_journaldetail) as CalReversal,(select isnull(sum(amount),0) from LogdeprocessedDetaill where id = a.id_journaldetail and isnull(isPenalty,0) = 0) as CalProcessed,(localamount - ( PanaltyPaid + (select isnull(sum(amount),0) from dbo.LogdeRefundDetaill where id = a.id_journaldetail) + (select isnull(sum(amount),0) from dbo.LogdeReversalDetaill where id = a.id_journaldetail))) as CalBalance,((localamount - ( PanaltyPaid + numTCFMovement + (select isnull(sum(amount),0) from dbo.LogdeRefundDetaill where id = a.id_journaldetail) + (select isnull(sum(amount),0) from dbo.LogdeReversalDetaill where id = a.id_journaldetail))) - (select isnull(sum(amount),0) from LogdeprocessedDetaill where id = a.id_journaldetail and isnull(isPenalty,0) = 0)) as CalOutStanding,(select isnull(sum(amount),0) from dbo.LogdeprocessedDetaill where id = a.id_journaldetail and ispenalty = 1) as CalPenaltyProcessed,(NetPenalty - (select isnull(sum(amount),0) from dbo.LogdeprocessedDetaill where id = a.id_journaldetail and ispenalty = 1)) as CalPenaltyOutstanding from contributioncontrol a where id_journaldetail in (" & str & ")"



            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "CSVRows")
            dtUser = dsUser.Tables("CSVRows")

            Return dtUser
            'generateData(dts)
            conn.Close()
        Catch ex As Exception
        Finally
            conn = Nothing
            dtUser = Nothing
            daUser = Nothing
        End Try
    End Function




    Private Sub rdLodgmentID_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdLodgmentID.CheckedChanged

        If Me.rdLodgmentID.Checked = True Then
            txtLodgmentID.ReadOnly = False
            txtLodgmentID.Enabled = True

            txtLodgmentIDs.Enabled = True
            txtLodgmentIDs.ReadOnly = False

            Me.txtEmpName.Enabled = False
            Me.txtEmpName.ReadOnly = True
            Me.txtAmount.Enabled = False
            Me.txtAmount.ReadOnly = True
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False
            Me.Label13.Visible = False
        Else
            Me.txtEmpName.ReadOnly = False
            Me.txtAmount.ReadOnly = True
            Me.txtEmpName.Enabled = True
            Me.txtAmount.Enabled = False
            Me.cbClients.Visible = False
            Me.txtClientName.Visible = False
            txtLodgmentID.Enabled = False
            txtLodgmentID.Text = ""
        End If

    End Sub

    Private Sub gridContribution_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridContribution.LostFocus

    End Sub

Private Sub gridContribution_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridContribution.CellContentClick

End Sub
End Class