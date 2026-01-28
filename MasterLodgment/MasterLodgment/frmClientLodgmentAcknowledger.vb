Public Class frmClientLodgmentAcknowledger
    Dim con As New SqlClient.SqlConnection
    Dim mydb As New DbConnection
    Dim command As New SqlClient.SqlCommand
    Dim dtUser As New DataTable
    Dim dtAddress As New DataTable
    Dim dsUser As New DataSet
    Dim lblID As New ArrayList
    Dim lblAmount As New ArrayList
    Dim lblClients As New ArrayList
    Dim lblValueDate As New ArrayList, lblTransDate As New ArrayList
    Dim lblclientname As String, vdate As Date, tdate As Date

    Private Sub frmClientLodgmentAcknowledger_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        lnkAddresses.Enabled = False

        mydb.DatabaseName = "Moneybook_Fund"
        mydb.Password = "vaug"
        mydb.UserName = "ibs"
        mydb.ServerName = "p-enpower"
        con = mydb.con
        loadLodgementDefault()
    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        loadLodgement()
    End Sub



    Private Sub loadLodgementDefault()

        Try

            lblDefaultotal.Text = 0
            Dim sql As String = ""
            Dim ttotal As Double = 0
            con.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = con.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4EMail", con)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = Date.Now.Date
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = Date.Now.Date

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int, 250))
            myCommand.Parameters("@ClientID").Value = "0"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ViewStatus", SqlDbType.Int, 250))
            myCommand.Parameters("@ViewStatus").Value = "0"

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            gridDefault.SetDataBinding(dsUser, "ContributionControl")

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
            Dim abol As New DataGridBoolColumn
            Dim aCol10 As New DataGridTextBoxColumn
            With abol
                .MappingName = "bol"
                .HeaderText = "Select"
            End With
            With aCol0
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Logdment ID"
            End With
            'With aCol1
            '    .MappingName = "Description"
            '    .HeaderText = "Description"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Left
            'End With
            With aCol2
                .MappingName = "EmployerName"
                .HeaderText = "Employer Name"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol3
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With

            With aCol4
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "TransactionDate"
                .HeaderText = "Transaction Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol6
                .MappingName = "balance"
                .HeaderText = "Balance"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol7
                .MappingName = "Processed_Fund"
                .HeaderText = "Processed Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol8
                .MappingName = "Oustanding"
                .HeaderText = "UnProcced Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol9
                .MappingName = "EmailStatus"
                .HeaderText = "Email Status"
                .Width = 100
                '.Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol10
                .MappingName = "Employer_Code"
                .HeaderText = "em"
                .Width = 100
                '.Format = ("###,0##.00")
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(abol)
                .Add(aCol0)
                '.Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol8)
                .Add(aCol9)
                .Add(aCol10)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridDefault.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridDefault.TableStyles.Add(aGridTableStyle)
            Else
            End If
            con.Close()

        Catch ex As Exception

            MsgBox("Error Loading Data...  " & ex.Message,MsgBoxStyle.Information)

        End Try

    End Sub
    Private Sub loadLodgement()

        Try
            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text

            con.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = con.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4EMail", con)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int, 250))
            myCommand.Parameters("@ClientID").Value = CInt(Me.lblClientID.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ViewStatus", SqlDbType.Int, 250))
            myCommand.Parameters("@ViewStatus").Value = "1"

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            gridClient.SetDataBinding(dsUser, "ContributionControl")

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
            Dim abol As New DataGridBoolColumn
            With abol
                .MappingName = "bol"
                .HeaderText = "Select"
            End With
            With aCol0
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Logdment ID"
            End With
            'With aCol1
            '    .MappingName = "Description"
            '    .HeaderText = "Description"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Left
            'End With
            With aCol2
                .MappingName = "EmployerName"
                .HeaderText = "Employer Name"
                .Width = 150
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol3
                .MappingName = "LocalAmount"
                .HeaderText = "Logdment Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With

            With aCol4
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "TransactionDate"
                .HeaderText = "Transaction Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol6
                .MappingName = "balance"
                .HeaderText = "Balance"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol7
                .MappingName = "Processed_Fund"
                .HeaderText = "Processed Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol8
                .MappingName = "Oustanding"
                .HeaderText = "UnProcced Fund"
                .Width = 100
                .Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Right
            End With
            With aCol9
                .MappingName = "EmailStatus"
                .HeaderText = "Email Status"
                .Width = 100
                '.Format = ("###,0##.00")
                .Alignment = HorizontalAlignment.Left
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(abol)
                .Add(aCol0)
                '.Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)
                .Add(aCol8)
                .Add(aCol9)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridClient.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridClient.TableStyles.Add(aGridTableStyle)
            Else
            End If
            con.Close()


            If dtUser.Rows.Count > 0 Then
                Dim myCRMcon As New SqlClient.SqlConnection
                Dim nwdbcon As New DbConnection
                nwdbcon.ServerName = "p-enpower"
                nwdbcon.DatabaseName = "CRM"
                nwdbcon.UserName = "ibs"
                nwdbcon.Password = "vaug"
                myCRMcon = nwdbcon.con
                myCRMcon.Open()

                cmdUser = New SqlClient.SqlCommand
                daUser = New SqlClient.SqlDataAdapter
                dsUser = New DataSet
                Dim dttUser As New DataTable
                cmdUser = myCRMcon.CreateCommand

                myCommand = New SqlClient.SqlCommand("select txtEmailAddress,txtMobilePhone,txttitle,txtlastname,txtfirstname,txtothername from tblcontacts where fkiemployerbranchcodeid in (select pkiemployerbranchcode from tblEmployerBranchCodes a,tblEmployerCodes b where(b.pkiEmployerID = a.fkiemployercode) and b.fkiClientID = '" & CInt(Me.lblClientID.Text) & "') and blnCompanyMainContact = 1", myCRMcon)
                myCommand.CommandType = CommandType.Text
                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "ContributionControl")
                dttUser = dsUser.Tables("ContributionControl")
                dtAddress = dttUser
                ' MsgBox("" & dttUser.Rows.Count.ToString)

                myCRMcon.Close()

            End If

            If dtAddress.Rows.Count > 0 Then
                Me.lnkAddresses.Enabled = True

            Else
                Me.lnkAddresses.Enabled = False

            End If












        Catch Ex As Exception
            con.Close()
            MsgBox("Error Loading Data... " & Ex.Message, MsgBoxStyle.Information)

        End Try

    End Sub

   
    Private Sub get_employers()
        Dim emp As String = "%" & RTrim(LTrim(Me.txtSearchBy.Text)) & "%"
        Me.cbEmployer.Items.Clear()
        Dim i As Integer
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=masterclient"
        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = con.CreateCommand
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
        con.Close()

    End Sub
   

   

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim lblclientname As String, vdate As Date, tdate As Date


    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub

   
    Private Sub updateEmailStatus(ByVal lodgmentID As Integer)

        Dim myComm As New SqlClient.SqlCommand
        Dim mydb As New DbConnection
        Dim updateCon As New SqlClient.SqlConnection
        mydb.ServerName = "p-enpower"
        mydb.DatabaseName = "Moneybook_Fund"
        mydb.UserName = "ibs"
        mydb.Password = "vaug"
        updateCon = mydb.con

        Try
            updateCon.Open()
            myComm.CommandText = "update ContributionControl set EmailStatus= '1',EmailLastDateSent =  '" & Now & "' where ID_JournalDetail = '" & lodgmentID & "' "
            myComm.CommandType = CommandType.Text
            myComm.Connection = updateCon
            myComm.ExecuteNonQuery()

            updateCon.Close()
        Catch ex As Exception

        End Try

    End Sub

   


    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'loadLodgement()
    End Sub

    Private Sub btnLoadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoadd.Click
        loadLodgement()
    End Sub

   
   
    Private Sub lnkAddresses_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkAddresses.LinkClicked

        lstAddresses.Items.Clear()
        txtTo.Text = ""
        If dtAddress.Rows.Count > 0 Then
            ' Me.lnkAddresses.Enabled = True
            Me.txtTo.Text = dtAddress.Rows(0).Item("txtEmailAddress")
        Else
        End If

        Dim a As Integer = 1
        Do While a <= dtAddress.Rows.Count - 1
            lstAddresses.Items.Add(dtAddress.Rows(a).Item("txtEmailAddress"))
            a = a + 1
        Loop




    End Sub

    Private Sub gridClient_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridClient.CurrentCellChanged

        Dim row As Integer = gridClient.CurrentRowIndex
        Dim selTotal As Double, k As Integer = 0
        Try

            gridClient.Item(row, 0) = True
            If gridClient.Item(row, 1) Is DBNull.Value Then
                Exit Sub
            Else
                lblclientname = gridClient.Item(row, 2)
                vdate = CDate(gridClient.Item(row, 4))
                tdate = CDate(gridClient.Item(row, 5))
            End If

            If lblID.Contains(gridClient.Item(row, 1)) = True Then

                gridClient.Item(row, 0) = False

                Dim indx As Integer = lblID.IndexOf(gridClient.Item(row, 1))
                lblID.RemoveAt(indx)
                lblAmount.RemoveAt(indx)
                lblAmount.TrimToSize()
                lblID.TrimToSize()

                Do While k < lblAmount.Count
                    selTotal = selTotal + lblAmount(k)
                    k = k + 1
                Loop
                lblSelAmount.Text = selTotal.ToString("N###,0##.00")

                Exit Sub
            End If

            lblID.Add(gridClient.Item(row, 1))
            lblAmount.Add(gridClient.Item(row, 3))
            lblAmount.TrimToSize()
            lblID.TrimToSize()

            Do While k < lblAmount.Count
                selTotal = selTotal + lblAmount(k)
                k = k + 1
            Loop
            lblSelAmount.Text = selTotal.ToString("N###,0##.00")

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try


    End Sub

    Private Sub gridClient_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridClient.Navigate

    End Sub

    Private Sub txtSearchBy_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchBy.LostFocus
        get_employers()
    End Sub

  
    Private Sub txtSearchBy_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearchBy.TextChanged

    End Sub

    
    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged

        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select pkiClientID from tblclients where txtClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Me.lblClientID.Text = dtUser.Rows(0).Item(0)
            con.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            con.Close()
        End Try

    End Sub

   
    Private Sub btnSend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSend.Click
        If Me.txtTo.Text = "" Then
            MsgBox("Please Enter E-mail Address(es)", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim aryAddress As New ArrayList, j As Integer = 0
        aryAddress.Clear()
        aryAddress.Add(Me.txtTo.Text)
        Do While j < Me.lstAddresses.Items.Count
            aryAddress.Add(lstAddresses.Items(j))
            j = j + 1
        Loop
        aryAddress.TrimToSize()

        Try


            'Dim lblclientname As String, vdate As Date, tdate As Date
            Dim myEmail As New eMailPush
            If lblID.Count = 0 Then
                Exit Sub

            Else
                Dim i As Integer = 0
                Do While i < lblID.Count
                    ' myEmail.sendMail(lblAmount.Item(i), vdate, tdate, lblclientname, aryAddress)
                    ' updateEmailStatus(lblID.Item(i))
                    i = i + 1
                Loop

                MsgBox("E-mail Successfully Sent")
            End If
        Catch ex As Exception
            MsgBox("Error Sending E-mail..." & ex.Message, MsgBoxStyle.Exclamation)
        End Try


    End Sub
    Private Sub gridDefault_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridDefault.CurrentCellChanged

        Dim row As Integer = gridDefault.CurrentRowIndex
        Dim selTotal As Double, k As Integer = 0
        Me.txtDTo.Text = ""
        Me.lstDefault.Items.Clear()
        Try



            '    If dtUser.Rows.Count > 0 Then
            Dim myCRMcon As New SqlClient.SqlConnection
            Dim nwdbcon As New DbConnection
            nwdbcon.ServerName = "p-enpower"
            nwdbcon.DatabaseName = "CRM"
            nwdbcon.UserName = "ibs"
            nwdbcon.Password = "vaug"
            myCRMcon = nwdbcon.con
            myCRMcon.Open()

            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dttUser As New DataTable
            cmdUser = myCRMcon.CreateCommand

            Dim myCommand As New SqlClient.SqlCommand("select txtEmailAddress,txtMobilePhone,txttitle,txtlastname,txtfirstname,txtothername from tblcontacts where fkiemployerbranchcodeid in (select pkiemployerbranchcode from tblEmployerBranchCodes a,tblEmployerCodes b where(b.pkiEmployerID = a.fkiemployercode) and b.fkiClientID = '" & CInt(gridDefault.Item(row, 10)) & "') and blnCompanyMainContact = 1", myCRMcon)
            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dttUser = dsUser.Tables("ContributionControl")
            dtAddress = dttUser
            '   MsgBox("" & dttUser.Rows.Count.ToString)

            myCRMcon.Close()

            ' End If

            If dtAddress.Rows.Count > 0 Then
                Me.lnkDefault.Enabled = True

            Else
                Me.lnkDefault.Enabled = False

            End If






            gridDefault.Item(row, 0) = True
            If gridDefault.Item(row, 1) Is DBNull.Value Then
                Exit Sub
            Else
                lblclientname = gridDefault.Item(row, 2)
                vdate = CDate(gridDefault.Item(row, 4))
                tdate = CDate(gridDefault.Item(row, 5))
            End If

            If lblID.Contains(gridDefault.Item(row, 1)) = True Then

                gridDefault.Item(row, 0) = False

                Dim indx As Integer = lblID.IndexOf(gridDefault.Item(row, 1))
                lblID.RemoveAt(indx)
                lblAmount.RemoveAt(indx)
                lblClients.RemoveAt(indx)
                lblValueDate.RemoveAt(indx)
                lblTransDate.RemoveAt(indx)

                lblAmount.TrimToSize()
                lblID.TrimToSize()
                lblClients.TrimToSize()
                lblValueDate.TrimToSize()
                lblTransDate.TrimToSize()

                Do While k < lblAmount.Count
                    selTotal = selTotal + lblAmount(k)
                    k = k + 1
                Loop
                lblDefaultotal.Text = selTotal.ToString("N###,0##.00")

                Exit Sub
            End If

            lblID.Add(gridDefault.Item(row, 1))
            lblAmount.Add(gridDefault.Item(row, 3))
            lblClients.Add(gridDefault.Item(row, 2))
            lblValueDate.Add(gridDefault.Item(row, 4))
            lblTransDate.Add(gridDefault.Item(row, 5))

            lblAmount.TrimToSize()
            lblID.TrimToSize()
            lblClients.TrimToSize()
            lblValueDate.TrimToSize()
            lblTransDate.TrimToSize()

            Do While k < lblAmount.Count
                selTotal = selTotal + lblAmount(k)
                k = k + 1
            Loop

            lblDefaultotal.Text = selTotal.ToString("N###,0##.00")


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridDefault_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridDefault.Navigate

    End Sub

   
    Private Sub btnSendDefault_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSendDefault.Click

        If Me.txtDTo.Text = "" Then
            MsgBox("Please Enter E-mail Address(es)", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim aryAddress As New ArrayList, j As Integer = 0
        aryAddress.Clear()
        aryAddress.Add(Me.txtDTo.Text)
        Do While j < Me.lstDefault.Items.Count
            aryAddress.Add(lstDefault.Items(j))
            j = j + 1
        Loop
        aryAddress.TrimToSize()
        lblAmount.TrimToSize()
        lblID.TrimToSize()
        lblClients.TrimToSize()
        lblValueDate.TrimToSize()
        lblTransDate.TrimToSize()

        Try


            'Dim lblclientname As String, vdate As Date, tdate As Date
            Dim myEmail As New eMailPush
            If lblID.Count = 0 Then
                Exit Sub

            Else
                Dim i As Integer = 0
                Do While i < lblID.Count
                    ' myEmail.sendMail(lblAmount.Item(i), lblValueDate.Item(i), lblTransDate.Item(i), lblClients.Item(i), aryAddress)
                    '  updateEmailStatus(lblID.Item(i))
                    i = i + 1
                Loop

                MsgBox("E-mail Successfully Sent")

                loadLodgementDefault()

            End If
        Catch ex As Exception
            MsgBox("Error Sending E-mail..." & ex.Message, MsgBoxStyle.Exclamation)
        End Try

    End Sub

    Private Sub lnkDefault_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkDefault.LinkClicked

        lstDefault.Items.Clear()
        txtTo.Text = ""
        If dtAddress.Rows.Count > 0 Then
            ' Me.lnkAddresses.Enabled = True
            Me.txtDTo.Text = dtAddress.Rows(0).Item("txtEmailAddress")
        Else
        End If



        Dim a As Integer = 1
        Do While a <= dtAddress.Rows.Count - 1
            lstDefault.Items.Add(dtAddress.Rows(a).Item("txtEmailAddress"))
            a = a + 1
        Loop



    End Sub

    Private Sub btnDAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDAdd.Click

        If Me.txtDCC.Text = "" Then
            MsgBox("Please Enter Email Address", MsgBoxStyle.Information)
            Exit Sub
        Else
            Me.lstDefault.Items.Add(RTrim(LTrim(txtDCC.Text)))
        End If
        txtDCC.Text = ""
    End Sub

    Private Sub btnDRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDRemove.Click
        Me.lstDefault.Items.Remove(Me.lstDefault.SelectedItem)

    End Sub

    Private Sub btnCC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCC.Click

        If Me.txtCC.Text = "" Then
            MsgBox("Please Enter Email Address", MsgBoxStyle.Information)
            Exit Sub
        Else
            Me.lstAddresses.Items.Add(RTrim(LTrim(txtCC.Text)))
        End If
        Me.txtCC.Text = ""

    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        Me.lstAddresses.Items.Remove(Me.lstAddresses.SelectedItem)
    End Sub
End Class