Imports System.IO
Imports System.Text

Public Class frmRevRef
 Dim OFD As New System.Windows.Forms.OpenFileDialog
 Dim fname As String = ""
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

'fname
        Dim myCon As New SqlClient.SqlConnection
        Dim de As New SqlClient.SqlDataAdapter
        myCon.ConnectionString = cont_string
        If Me.txtRemarks.Text = "" Then

            MsgBox("Your Remark is Necessary...Please Enter.")
            Exit Sub

        ElseIf cbPayoutype.SelectedIndex = 1 And CDbl(Me.txtReversal.Text) > Oustanding Then

            MsgBox("Amount to be reversed is more that Unprocessed Balance", MsgBoxStyle.Information)
            Exit Sub

        ElseIf cbPayoutype.SelectedIndex = 2 And fname = "" Then
            MsgBox("Please Select the Appropriate File", MsgBoxStyle.Information)
            Exit Sub

          ElseIf cbPayoutype.SelectedIndex = 2 And fname <> "" Then
           readFile(fname)
           Exit Sub

        ElseIf cbPayoutype.SelectedIndex = 0 Then

          MsgBox("Please Select Appropriate Reversal Option", MsgBoxStyle.Information)
          Exit Sub

        End If

        If CDbl(Me.txtBalance.Text) < 0 Then
            MsgBox("Cannot Reverse More than Lodgement", MsgBoxStyle.Information)
            Exit Sub
        End If
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_UpdateReversal", myCon)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)
            myCommand.Parameters("@lodgmentID").Value = CInt(txtledgmentID.Text)


            myCommand.Parameters.Add("@Reversal", SqlDbType.Decimal)
            myCommand.Parameters("@Reversal").Value = CDbl(Me.txtReversal.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@PostedBy", SqlDbType.VarChar))
            myCommand.Parameters("@PostedBy").Value = UName


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Comments", SqlDbType.VarChar))
            myCommand.Parameters("@Comments").Value = LTrim(RTrim(Me.txtRemarks.Text))

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Desc", SqlDbType.VarChar))
            myCommand.Parameters("@Desc").Value = LTrim(RTrim(Me.txtdesc.Text))

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Payoutype", SqlDbType.VarChar))
            myCommand.Parameters("@Payoutype").Value = CInt(Me.cbPayoutype.SelectedValue)

            myCon.Open()

            myCommand.ExecuteNonQuery()

            MsgBox("Master Lodgment Updated...")
            Me.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub update_details()
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        Dim dday As Double = CDate(txtdate.Text).Day
        Dim mmonth As Double = CDate(txtdate.Text).Month
        Dim yyear As Double = CDate(txtdate.Text).Year
        If Me.rdRefund.Checked = True Then

            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.CommandText = "insert into LogdeRefundDetaill ( ID,Naration ,Amount,Description,d_day,m_month,y_year,U_ser)values('" & ledgmentID & "','" & txtdesc.Text & "','" & txtRefund.Text & "','" & txtRemarks.Text & "','" & dday & "','" & mmonth & "','" & yyear & "','" & UName & "')"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()

        ElseIf Me.rdReversal.Checked = True Then
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.CommandText = "insert into LogdeReversalDetaill ( ID,Naration ,Amount,Description,d_day,m_month,y_year,U_ser)values('" & ledgmentID & "','" & txtdesc.Text & "','" & txtReversal.Text & "','" & txtRemarks.Text & "','" & dday & "','" & mmonth & "','" & yyear & "','" & UName & "')"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
        Else
        End If
        MsgBox("Master Lodgment Updated...")
        Me.txtReversal.Text = "0"
        Me.txtRefund.Text = "0"
        Me.txtRemarks.Text = ""
        Me.Close()

    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub populatePaymentype()

        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try

            conn.Open()
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from tblLodgmentPaymentTypes "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblLodgmentPaymentTypes")
            dtUser = dsUser.Tables("tblLodgmentPaymentTypes")
            conn.Close()
            Me.cbPayoutype.DataSource = dtUser
            Me.cbPayoutype.DisplayMember = "txtDescription"
            Me.cbPayoutype.ValueMember = "pkiPaymentTypeID"

        Catch ex As Exception

        End Try

    End Sub
    Private Sub frmRevRef_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.cbPayoutype.SelectedIndex = 0
        Me.Left = 300
        Me.Top = 200

        Me.ChkDesc.Checked = False
        Me.rdRefund.Checked = True
        Me.txtRefund.ReadOnly = False
        Me.txtReversal.ReadOnly = True
        Me.txtledgmentID.Text = ledgmentID
        Me.txtlodgmentAmt.Text = lodgmentAmt
        Me.txtdesc.Text = desc
        Me.txtReversal.Text = "0"
        Me.txtRefund.Text = "0"
        Me.txtBalance.Text = balance

        'populatePaymentype()

        Me.cbPayoutype.Text = ""


    End Sub
    Private Sub txtReversal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReversal.LostFocus
        If System.Char.IsNumber(Me.txtReversal.Text) = True Then
            Me.txtBalance.Text = Convert.ToDouble(Me.txtBalance.Text) - Convert.ToDouble(Me.txtReversal.Text)
            Exit Sub


        ElseIf System.Char.IsLetter(Me.txtReversal.Text) = True Then
            MsgBox("Enter Numbers Only...")
            txtReversal.Text = "0"
        End If
    End Sub
    Private Sub txtRefund_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRefund.LostFocus

        If System.Char.IsNumber(Me.txtRefund.Text) = True Then
            Me.txtBalance.Text = Convert.ToDouble(Me.txtBalance.Text) - Convert.ToDouble(Me.txtRefund.Text)
            Exit Sub

        ElseIf System.Char.IsLetter(Me.txtRefund.Text) = True Then
            MsgBox("Enter Numbers Only...")
            txtRefund.Text = "0"
        End If

    End Sub
    Private Sub txtRefund_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRefund.TextChanged
        If txtRefund.Text = "" Then
            txtRefund.Text = "0"
        Else
        End If

    End Sub

    Private Sub txtReversal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReversal.TextChanged
        If txtReversal.Text = "" Then
            txtReversal.Text = "0"
        Else
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        'balance
        If frmInternalControl.txtbalance.Text = "0" Then
            Me.txtBalance.Text = Me.txtlodgmentAmt.Text
        Else
            'Me.txtBalance.Text = frmInternalControl.txtbalance.Text
            Me.txtBalance.Text = balance
        End If
        Me.txtRefund.Text = frmInternalControl.txtRefund.Text
        Me.txtReversal.Text = frmInternalControl.txtReversal.Text

    End Sub



    Private Sub rdRefund_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdRefund.CheckedChanged
        Me.txtReversal.ReadOnly = True
        Me.txtRefund.ReadOnly = False
        Me.txtReversal.Text = "0"
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkDesc.CheckedChanged

        If Me.ChkDesc.Checked = True Then
            Me.txtdesc.ReadOnly = False
        Else
            Me.txtdesc.ReadOnly = True
        End If

    End Sub

    Private Sub update_table()
        Try
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            myCon.ConnectionString = cont_string
            myCon.Open()
            If dbtype = 1 Then
                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate)select ID_JournalDetail,Description,LocalAmount,TransactionDate from JournalDetail where GLActNo ='11100002' and DrCr ='-1' and ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
            ElseIf dbtype = 0 Then
                myComm.CommandText = "insert into ContributionControl ( ID_JournalDetail,Description,LocalAmount,ValueDate)select ID_JournalDetail,Description,LocalAmount,TransactionDate from JournalDetail where GLActNo ='11100003' and DrCr ='-1' and ID_JournalDetail not in (select ID_JournalDetail from ContributionControl)"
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
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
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
        Dim myStream As IO.Stream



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
        'filepath = "C:\deleted\text.csv"
        System.IO.File.WriteAllText(filepath, str.ToString)

        Process.Start("EXCEL", filepath)
        readFile(filepath)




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

            Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=360;Max Pool Size=600;User ID=ibs;Pwd=vaug"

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
                'strline = strlines(0).Split(",")
                strline = strlines(0).Split(vbTab)
                num_cols = UBound(strline)


                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 0 To num_rows

                    strline = strlines(x).Split(",")
                    'strline = strlines(x).Split(vbTab)
                    Dim LodgmentID As Integer, TotalContribution As Double

                    If strline.Length = 1 Then
                                       Exit Sub
                                       Else
                    End If

                    LodgmentID = LTrim(RTrim(strline(0).ToString))
                    TotalContribution = CDbl(LTrim(RTrim(strline(1)).Replace(",", "").ToString))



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

                        Command.Parameters.Add("@PostedBy", SqlDbType.VarChar)
                        Command.Parameters("@PostedBy").Value = UName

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

                        'TotalContribution
                        'uploadAmt = dtUser.Rows(i).Item("UploadedAmount")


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
                                cmdUser.CommandText = "insert into TCFMovementDetaill (ID,Amount,D_ate,U_ser,User_PostDate) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & dttUser.Rows(j).Item("oustanding") & "','" & Now.Date & "','" & UName & "','" & Now & "')"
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
                                cmdUser.CommandText = "insert into TCFMovementDetaill (ID,Amount,D_ate,U_ser,User_PostDate) values ('" & dttUser.Rows(j).Item("id_journaldetail") & "','" & TotalContribution & "','" & Now.Date & "','" & UName & "','" & Now & "'))"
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

            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub btnUploadCSV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUploadCSV.Click
        'update_table()
        'Dim fileName As String = "c:\deleted\text.csv"



        Dim strFilePath As String = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList

        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = False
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

        'getPINs(strFilePath, fileName)
         'readFile(fname)



    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update")
    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover

        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover

        Me.ToolTip1.SetToolTip(btnClose, "Close")

    End Sub


    Private Sub rdReversal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdReversal.CheckedChanged

        Me.txtReversal.ReadOnly = False
        Me.txtRefund.ReadOnly = True
        Me.txtRefund.Text = "0"

    End Sub

    Private Sub cbPayoutype_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbPayoutype.SelectedIndexChanged

        If cbPayoutype.SelectedIndex = 0 Then
            Exit Sub
        ElseIf cbPayoutype.SelectedIndex = 1 Then
            Me.txtReversal.Enabled = True
            Me.txtReversal.ReadOnly = False
        ElseIf cbPayoutype.SelectedIndex = 2 Then

           ' getTCFMovement()
           Me.btnUploadCSV.Enabled = True
           Me.btnUploadCSV.Visible = True
           Me.txtReversal.Enabled = False
        End If

        'If Me.cbPayoutype.SelectedValue = 2 Then

        '    'browse()
        'Else
        '    'browse()

        'End If

    End Sub
End Class