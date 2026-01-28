
Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Imports System.IO
Imports System.Text

Public Class frmRefundform
    Dim refundID As Integer = 0
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim PINs As New ArrayList
    Public aryID As New ArrayList
    Dim positionID As Integer
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog = Moneybook_Fund;User ID=ibs;Pwd=vaug"
    Protected cont_string_rs As String = "data Source=p-enpower;Initial Catalog = RiskCo;User ID=ibs;Pwd=vaug"
    Protected cont_string_en As String = "data Source=p-enpower;Initial Catalog = Enpower_Midas;User ID=ibs;Pwd=vaug"




    Public Sub populateEmployer()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbEmployers.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select txtClientname,pkiClientid from enpower_midas..tblclients order by txtClientname"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                cbEmployers.DataSource = dtUser
                cbEmployers.DisplayMember = "txtClientname"
                cbEmployers.ValueMember = "pkiClientid"
                cbEmployers.SelectedIndex = -1
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub
    Public Sub populateDepartment()

        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_rs
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cbDepartment.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select Dept_Code,Description from Department order by Description"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")
            For i = 0 To dtUser.Rows.Count - 1
                cbDepartment.DataSource = dtUser
                cbDepartment.DisplayMember = "Description"
                cbDepartment.ValueMember = "Dept_Code"
                cbDepartment.SelectedIndex = -1
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Public Function getDepartment(ByVal desc As String) As DataTable

        ' Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_rs
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cbDepartment.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select Dept_Code,Description from Department where [Description] ='" & desc & "' order by Description"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")
            Return dtUser
            'For i = 0 To dtUser.Rows.Count - 1
            '    cbDepartment.DataSource = dtUser
            '    cbDepartment.DisplayMember = "Description"
            '    cbDepartment.ValueMember = "Dept_Code"
            '    cbDepartment.SelectedIndex = -1
            'Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Function


  Private Sub frmRefundform_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

  If accessLevel = 0 Then
          btnCSOApprove.Visible = False
  ElseIf RefundMod = 1 Then
  'Me.Close()
  End If

        populateEmployer()
        populateDepartment()

        If aryID.Count > 0 Then
            populateEntries(aryID.Item(0))
            Me.positionID = 0
        Else
            cmdPrint.Visible = False
        End If

        If Me.txtLodgmentID.Text = "" Then

            Me.lnkBack.Visible = False
            Me.lnkFirst.Visible = False
            Me.lnkNext.Visible = False
            Me.lnkLast.Visible = False
            Me.btnCSOApprove.Visible = False

        Else

        End If


        'If lblSelID.Text = 0 Then
        '    cmdPrint.Visible = False
        'ElseIf chkCOOapproval.Checked = False Or chkFINapproval.Checked = False Or chkRSKapproval.Checked = False Or chkFADapproval.Checked = False Then

        '    cmdPrint.Visible = False
        'End If

    End Sub
    Public Sub populateEntries(ByVal id As Integer)

        Dim sql As String = ""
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

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_populateRefunds", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char, 5))
            myCommand.Parameters("@Status").Value = ""

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
            myCommand.Parameters("@RefundID").Value = id
            'myCommand.Parameters("@RefundID").Value = Me.lblSelID.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@who", SqlDbType.VarChar))
            myCommand.Parameters("@who").Value = UDept


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "RefundAuthorisation")
            dtUser = dsUser.Tables("RefundAuthorisation")
            gridRefund.SetDataBinding(dsUser, "RefundAuthorisation")



            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "RefundAuthorisation"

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
            Dim boolCol As New DataGridBoolColumn
            Dim aCol13 As New DataGridTextBoxColumn
            Dim aCol14 As New DataGridTextBoxColumn
            Dim aCol15 As New DataGridTextBoxColumn
            Dim aCol16 As New DataGridTextBoxColumn

            If dtUser.Rows.Count > 0 Then

                Me.txtDate.Text = dtUser.Rows(0).Item("dtePosted")
                Me.txtEmployerName.Text = dtUser.Rows(0).Item("fkiClientID")
                Me.txtAmtRecieved.Text = dtUser.Rows(0).Item("AmountRecieved")
                Me.txtAmtRefunded.Text = dtUser.Rows(0).Item("AmountRefunded")
                Me.txtReasons.Text = dtUser.Rows(0).Item("Reason")
                Me.txtPartCount.Text = dtUser.Rows(0).Item("partCount")
                If dtUser.Rows(0).Item("ReqDepartment").Equals(DBNull.Value) Then
                Else
                    Me.cbDepartment.Text = dtUser.Rows(0).Item("ReqDepartment")
                End If
                Me.txtLodgmentID.Text = dtUser.Rows(0).Item("ID_JournalDetail")
                Me.txtOtherComments.Text = dtUser.Rows(0).Item("OtherComments")
                Me.txtIntOfficer.Text = dtUser.Rows(0).Item("IntConOfficer")
                Me.txtReqOfficer.Text = dtUser.Rows(0).Item("ReqOfficer")
                Me.lblClientID.Text = dtUser.Rows(0).Item("ClientID")
                Me.txtValueDate.Text = dtUser.Rows(0).Item("dtePosted")
                dbtype = id


                If CBool(dtUser.Rows(0).Item("FADApproval")) = True Then
                    Me.chkFADapproval.Checked = True
                Else
                    Me.chkFADapproval.Checked = False

                End If


                If CBool(dtUser.Rows(0).Item("RSKApproval")) = True Then
                    Me.chkRSKapproval.Checked = True
                Else
                    Me.chkRSKapproval.Checked = False

                End If


                If CBool(dtUser.Rows(0).Item("FINApproval")) = True Then
                    Me.chkFINapproval.Checked = True
                Else
                    Me.chkFINapproval.Checked = False

                End If


                If CBool(dtUser.Rows(0).Item("COOApproval")) = True Then
                    Me.chkCOOapproval.Checked = True
                Else
                    Me.chkCOOapproval.Checked = False

                End If

                If Me.chkCOOapproval.Checked = True And Me.chkFINapproval.Checked = True And Me.chkRSKapproval.Checked = True And Me.chkFADapproval.Checked = True Then

                    Me.cmdPrint.Visible = True
                Else
                    Me.cmdPrint.Visible = False

                End If


            Else

            End If



            With aCol0
                .MappingName = "pkiRefundID"
                .HeaderText = "Refund ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With

            With aCol1
                .MappingName = "dtePosted"
                .HeaderText = "Request Date"
                .Alignment = HorizontalAlignment.Center
                .Format = "yyyy/MM/dd"
            End With


            With aCol2
                .MappingName = "fkiClientID"
                .HeaderText = "Employer Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With


            With aCol3
                .MappingName = "AmountRecieved"
                .HeaderText = "Amount Recieved"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With


            With aCol4
                .MappingName = "AmountRefunded"
                .HeaderText = "Amount Refunded"
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = False
                .Format = ("###,0##.00")
            End With

            With aCol5
                .MappingName = "Reason"
                .HeaderText = "Reason"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol6
                .MappingName = "partCount"
                .HeaderText = "No of Participants"
                .Width = 50
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol7
                .MappingName = "ReqDepartment"
                .HeaderText = "Department"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol8
                .MappingName = "ReqOfficer"
                .HeaderText = "Requesting Officer"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With


            With aCol9
                .MappingName = "IntConOfficer"
                .HeaderText = "Internal Control Officer"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With


            With aCol10
                .MappingName = "OtherComments"
                .HeaderText = "Other Comments"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With


            With aCol11
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Lodgment ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With


            With aCol12
                .MappingName = "ClientID"
                .HeaderText = "Client ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol13
                .MappingName = "FADApproval"
                .HeaderText = "FAD Approval"
                .Width = 10
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol14
                .MappingName = "RSKApproval"
                .HeaderText = "IC Approval"
                .Width = 10
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol15
                .MappingName = "FINApproval"
                .HeaderText = "FIN Approval"
                .Width = 10
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With

            With aCol16
                .MappingName = "COOApproval"
                .HeaderText = "COO Approval"
                .Width = 10
                .Alignment = HorizontalAlignment.Left
                .TextBox.ReadOnly = True
            End With




            With aGridTableStyle.GridColumnStyles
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
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridRefund.TableStyles.Count <= 0 Then
                gridRefund.TableStyles.Add(aGridTableStyle)
            Else
            End If


            conn.Close()
















        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try





    End Sub
    Private Sub txtAmtRecieved_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmtRecieved.LostFocus

        'Dim i As Integer = 0
        'If txtAmtRecieved.Text = "" Or txtAmtRecieved.Text.IndexOf(".") < 0 Then
        '    txtAmtRecieved.Text = "0"
        'Else
        'End If

        ' '' ''If Value.IndexOf("@") < 0 And Value.IndexOf(".") < 0 Then

        ' '' ''    MsgBox("E-mail address not valid...")
        ' '' ''Else
        ' '' ''    pemail = Value
        ' '' ''End If

        'Do While i < Me.txtAmtRecieved.Text.Length
        '    If System.Char.IsNumber(Me.txtAmtRecieved.Text.Chars(i)) = False Then
        '        txtAmtRecieved.Text = "0"
        '        Exit Do
        '    Else

        '    End If
        '    i = i + 1
        'Loop



        Try
            If System.Char.IsNumber(Me.txtAmtRecieved.Text) = True Then

                Exit Sub
            Else
                MsgBox("Enter Numbers Only...")
                txtAmtRecieved.Text = "0"
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
            txtAmtRecieved.Text = 0
        End Try

    End Sub

    Private Sub txtEmpName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAmtRecieved.TextChanged

    End Sub

    Private Sub txtAmtRefunded_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAmtRefunded.LostFocus
        'Dim i As Integer = 0
        'If txtAmtRefunded.Text = "" Then
        '    txtAmtRefunded.Text = "0"
        'Else
        'End If


        'Do While i < Me.txtAmtRefunded.Text.Length
        '    If System.Char.IsNumber(Me.txtAmtRefunded.Text.Chars(i)) = False Then
        '        txtAmtRefunded.Text = "0"
        '        Exit Do
        '    Else

        '    End If
        '    i = i + 1
        'Loop



        Try
            If System.Char.IsNumber(Me.txtAmtRefunded.Text) = True Then
                Exit Sub
            Else
                MsgBox("Enter Numbers Only...")
                txtAmtRefunded.Text = "0"
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
            txtAmtRefunded.Text = 0
        End Try



    End Sub

    Private Sub txtAmtRefunded_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAmtRefunded.TextChanged

    End Sub
    Private Sub newentry()
        cbEmployers.SelectedIndex = -1
        txtAmtRecieved.Text = "0"
        txtAmtRefunded.Text = "0"
        txtReasons.Text = ""
        txtPartCount.Text = "0"
        cbDepartment.SelectedIndex = -1
        txtReqOfficer.Text = ""
        txtIntOfficer.Text = ""
        txtOtherComments.Text = ""
        Me.txtEmployerName.Text = ""
        txtLodgmentID.Text = ""
        Me.chkCOOapproval.Checked = False
        Me.chkFADapproval.Checked = False
        Me.chkFINapproval.Checked = False
        Me.chkRSKapproval.Checked = False

    End Sub

    Private Sub loadFile()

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

        ReadAllText(strFilePath, fileName)

    End Sub

    Private Sub ReadAllText(ByVal strFilePath As String, ByVal fileName As String)


        Dim ary As New ArrayList

        ' Reader to read from the file
        'Dim sr As New System.IO.StreamReader("LocalFile.csv" Or "Localfile.txt")
        Dim strfilename As String = strFilePath & "\" & fileName
        Me.txtFile.Text = strfilename
        Dim sr As New System.IO.StreamReader(strfilename)
        Do While sr.Peek <> -1 ' Is -1 when no data exists on the next line of the CSV file

            ary.Add(sr.ReadLine)

        Loop

        ' NOTE: If you wish to parse the data inside the array,
        ' loop through all elements, use the String.Split() method
        ' delimited by a comma (for CSV).

        ary.TrimToSize()
        ' MsgBox("PIN Size    " & ary.Count)
        PINs.Clear()
        PINs = ary


    End Sub



    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If Me.txtLodgmentID.Text = "" Or txtPartCount.Text = "" Then
            Exit Sub
        Else
        End If

        Dim myCon As New SqlClient.SqlConnection
        Dim de As New SqlClient.SqlDataAdapter
        Dim dcreate As Date
        Dim refundID As Integer = 0

        dcreate = Date.Now
        dcreate = dcreate.AddDays(30)
        myCon.ConnectionString = cont_string
        myCon.Open()



        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim daUser As New SqlClient.SqlDataAdapter

        Try

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_addNewRefund", myCon)
            myCommand.CommandType = CommandType.StoredProcedure

            If Me.lblSelID.Text = "0" Then

                'If Me.txtFile.Text = "" And PINs.Count > 0 Then
                '    MsgBox("Please Select the CSV File for the PINs to be Refunded", , "Master Lodgment")
                '    Exit Sub
                'Else
                'End If

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
                myCommand.Parameters("@RefundID").Value = 0

            Else

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@RefundID", SqlDbType.Int))
                myCommand.Parameters("@RefundID").Value = CInt(Me.lblSelID.Text)

            End If


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lblClientID", SqlDbType.Int))
            myCommand.Parameters("@lblClientID").Value = CInt(Me.lblClientID.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtAmtRecieved", SqlDbType.Decimal))
            myCommand.Parameters("@txtAmtRecieved").Value = Me.txtAmtRecieved.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtAmtRefunded", SqlDbType.Decimal))
            myCommand.Parameters("@txtAmtRefunded").Value = Me.txtAmtRefunded.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtReasons", SqlDbType.VarChar))
            myCommand.Parameters("@txtReasons").Value = Me.txtReasons.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtPartCount", SqlDbType.Int))
            myCommand.Parameters("@txtPartCount").Value = CInt(Me.txtPartCount.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@cbDepartment", SqlDbType.VarChar))
            myCommand.Parameters("@cbDepartment").Value = Me.cbDepartment.SelectedValue

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtReqOfficer", SqlDbType.VarChar))
            myCommand.Parameters("@txtReqOfficer").Value = Me.txtReqOfficer.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtIntOfficer", SqlDbType.VarChar))
            myCommand.Parameters("@txtIntOfficer").Value = Me.txtIntOfficer.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtOtherComments", SqlDbType.VarChar))
            myCommand.Parameters("@txtOtherComments").Value = Me.txtOtherComments.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dcreate", SqlDbType.DateTime))
            myCommand.Parameters("@dcreate").Value = Date.Now.Date

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtDate", SqlDbType.DateTime))
            myCommand.Parameters("@txtDate").Value = CDate(txtDate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtLodgmentID", SqlDbType.Int))
            myCommand.Parameters("@txtLodgmentID").Value = CInt(txtLodgmentID.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UName", SqlDbType.VarChar))
            myCommand.Parameters("@UName").Value = UName
            myCommand.ExecuteNonQuery()

            'daUser.SelectCommand = myCommand
            'daUser.Fill(dsUser, "Refund")
            'dtUser = dsUser.Tables(0)
            'refundID = dtUser.Rows(0).Item(0)
            'Dim i As Integer = 0, PIN As String


            'If refundID > 0 Then

            '    Do While i < PINs.Count

            '        PIN = PINs(i)
            '        myCommand = New SqlClient.SqlCommand("insert into tblRefundedPIN (fkiRefundID,txtIDno) values('" & refundID & "','" & PIN & "')", myCon)
            '        myCommand.CommandType = CommandType.Text
            '        myCommand.ExecuteNonQuery()
            '        i = i + 1
            '    Loop

            'Else
            'End If


            myCon.Close()

            populateEntries(0)
            'sendNotification()
            newentry()
            Me.Close()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try





    End Sub

    Public Function getValueDate(ByVal lodgmentID As Integer) As Date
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

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select valuedate from contributioncontrol where id_journaldetail = '" & Me.txtLodgmentID.Text & "'", conn)
        myCommand.CommandType = CommandType.Text

        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "ContributionControl")
        dtUser = dsUser.Tables("ContributionControl")
        Return CDate(dtUser.Rows(0).Item("valuedate"))

    End Function

    Private Sub sendNotification()

        Dim newAlert As New eMailPushRefund
        Dim valDate As Date = getValueDate(Me.txtLodgmentID.Text)
        newAlert.sendMail(Me.txtAmtRecieved.Text, Me.txtAmtRefunded.Text, valDate, Me.txtEmployerName.Text)


    End Sub

    Private Sub txtPartCount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPartCount.LostFocus
        Dim i As Integer = 0
        If txtPartCount.Text = "" Then
            txtPartCount.Text = "0"
        Else
        End If


        Do While i < Me.txtPartCount.Text.Length
            If System.Char.IsNumber(Me.txtPartCount.Text.Chars(i)) = False Then
                txtPartCount.Text = "0"
                Exit Do
            Else

            End If
            i = i + 1
        Loop

    End Sub

    Private Sub txtPartCount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPartCount.TextChanged

    End Sub

    Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click

        Dim newreport As New frmRptViewerRefundForm
        newreport.ShowDialog()
        newreport.Close()



        ''''''''''''''''''''''''''''''''''
        '''''auto sending to printer''''''
        ''''''''''''''''''''''''''''''''''

        '' '' ''Dim ireport As New RefundAuthorisation
        '' '' ''ireport.SetDatabaseLogon("ibs", "vaug")
        '' '' ''Dim crParameterDiscreteValue As New ParameterDiscreteValue
        '' '' ''Dim crParameterFieldDefinitions As ParameterFieldDefinitions
        '' '' ''Dim crParameterFieldLocation As ParameterFieldDefinition
        '' '' ''Dim crParameterValues As New ParameterValues
        '' '' ''ireport.Refresh()
        '' '' ''crParameterFieldDefinitions = ireport.DataDefinition.ParameterFields
        '' '' ''crParameterFieldLocation = crParameterFieldDefinitions.Item("@RefundID")
        '' '' ''crParameterValues = crParameterFieldLocation.CurrentValues
        '' '' ''crParameterDiscreteValue = New CrystalDecisions.Shared.ParameterDiscreteValue
        '' '' ''crParameterDiscreteValue.Value = dbtype
        '' '' ''crParameterValues.Add(crParameterDiscreteValue)
        '' '' ''crParameterFieldLocation.ApplyCurrentValues(crParameterValues)

        ''''''''''''''''''''''''''''''''''''''''''''''
        ''''''exporting report to PDF Document''''''''
        ''''''''''''''''''''''''''''''''''''''''''''''

        ' ireport.ExportToDisk(ExportFormatType.PortableDocFormat, "c:\tryy.pdf")



        '' '' ''ireport.PrintOptions.PrinterName = ""
        '' '' ''ireport.PrintToPrinter(1, False, 0, 0)



    End Sub

    Private Sub gridRefund_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridRefund.CurrentCellChanged
        newentry()
        dbtype = 0
        Me.lblSelID.Text = "0"

        Try
            Dim row As Integer = gridRefund.CurrentRowIndex
            If gridRefund.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            lblSelID.Text = gridRefund.Item(row, 0)
            ' assign the refund ID
            dbtype = gridRefund.Item(row, 0)
            txtDate.Text = gridRefund.Item(row, 1)
            'cbEmployers.Text = gridRefund.Item(row, 2)
            txtEmployerName.Text = gridRefund.Item(row, 2)
            txtAmtRecieved.Text = gridRefund.Item(row, 3)
            txtAmtRefunded.Text = gridRefund.Item(row, 4)
            txtReasons.Text = gridRefund.Item(row, 5)
            txtPartCount.Text = gridRefund.Item(row, 6)

            If gridRefund.Item(row, 7).Equals(DBNull.Value) Then

            Else
                cbDepartment.Text = gridRefund.Item(row, 7)
            End If




            txtReqOfficer.Text = gridRefund.Item(row, 8)
            txtIntOfficer.Text = gridRefund.Item(row, 9)
            txtOtherComments.Text = gridRefund.Item(row, 10)
            txtLodgmentID.Text = gridRefund.Item(row, 11)
            Me.lblClientID.Text = gridRefund.Item(row, 12)

            If CBool(gridRefund.Item(row, 13)) = True Then
                Me.chkFADapproval.Checked = True
            Else
                Me.chkFADapproval.Checked = False

            End If


            If CBool(gridRefund.Item(row, 14)) = True Then
                Me.chkRSKapproval.Checked = True
            Else
                Me.chkRSKapproval.Checked = False

            End If


            If CBool(gridRefund.Item(row, 15)) = True Then
                Me.chkFINapproval.Checked = True
            Else
                Me.chkFINapproval.Checked = False

            End If

            If CBool(gridRefund.Item(row, 16)) = True Then
                Me.chkCOOapproval.Checked = True
            Else
                Me.chkCOOapproval.Checked = False

            End If

            If Me.chkCOOapproval.Checked = True And Me.chkFINapproval.Checked = True And Me.chkRSKapproval.Checked = True And Me.chkFADapproval.Checked = True Then

                Me.cmdPrint.Visible = True
            Else
                Me.cmdPrint.Visible = False

            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub

    Private Sub gridRefund_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridRefund.Navigate

    End Sub


    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim a As New frmAllLodgementoRefund

        Hide()
        a.cont_string = cont_string
        a.ShowDialog()
        a.Close()
        Me.txtAmtRecieved.Text = lodgmentAmt
        Me.lblClientID.Text = UnClearCID
        Me.txtEmployerName.Text = fileName
        Me.txtLodgmentID.Text = ledgmentID
        Me.txtValueDate.Text = lodgmentValDate
        lodgmentAmt = 0
        UnClearCID = 0
        fileName = ""
        ledgmentID = 0

        Show()
    End Sub

    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
        newentry()
    End Sub

    Private Sub cmdPrint_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdPrint.MouseHover
        Me.ToolTip1.SetToolTip(cmdPrint, "Print")
    End Sub

    Private Sub cmdSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdSave.MouseHover
        Me.ToolTip1.SetToolTip(cmdSave, "Save")
    End Sub

    Private Sub cmdCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCancel.MouseHover
        Me.ToolTip1.SetToolTip(cmdCancel, "Cancel")
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

    End Sub

    Private Sub cmdClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdClose.MouseHover
        Me.ToolTip1.SetToolTip(cmdClose, "Cancel")
    End Sub

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover
        Me.ToolTip1.SetToolTip(btnSearch, "Select The Lodgment")
    End Sub



    Private Sub btnCSOApprove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCSOApprove.Click

        Dim a As New frmRefundform2
        Dim id As New ArrayList
        If aryID.Count > 0 Then

            id.Clear()
            id.Add(aryID.Item(positionID))
            id.TrimToSize()

        Else

            MsgBox("No Record to Approve", MsgBoxStyle.Information)
            Exit Sub

        End If








        'positionID = positionID + 1


        If UDept = "IT" Then

            a.updateActivity("A", id, "COO")
            aryID.RemoveAt(positionID)
            aryID.TrimToSize()
            If aryID.Count > 0 Then
                newentry()
                populateEntries(aryID.Item(0))
            Else
                newentry()
                populateEntries(0)
            End If

        ElseIf UDept = "IC" Then

            a.updateActivity("A", id, "RSK")
            aryID.RemoveAt(positionID)
            aryID.TrimToSize()
            If aryID.Count > 0 Then
                populateEntries(aryID.Item(0))
            Else
                newentry()
                populateEntries(0)
            End If

        ElseIf UDept = "FIN" Then

            a.updateActivity("A", id, "FIN")
            aryID.RemoveAt(positionID)
            aryID.TrimToSize()
            If aryID.Count > 0 Then
                populateEntries(aryID.Item(0))
            Else
                newentry()
                populateEntries(0)
            End If

        ElseIf UDept = "FAD" Then

            a.updateActivity("A", id, "FAD")
            aryID.RemoveAt(positionID)
            aryID.TrimToSize()
            If aryID.Count > 0 Then
                populateEntries(aryID.Item(0))
            Else
                newentry()
                populateEntries(0)
            End If

        Else
            Exit Sub
        End If



        'If positionID < aryID.Count - 1 Then

        '    newentry()
        '    positionID = positionID + 1
        '    populateEntries(aryID.Item(positionID))

        'Else
        '    newentry()
        'End If






    End Sub

    Private Sub lnkNext_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkNext.LinkClicked


        If positionID < aryID.Count - 1 Then

            positionID = positionID + 1
            populateEntries(aryID.Item(positionID))

        Else
        End If


    End Sub

    Private Sub lnkBack_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkBack.LinkClicked

        If positionID > 0 And aryID.Count > 0 Then

            positionID = positionID - 1
            populateEntries(aryID.Item(positionID))

        Else



        End If

    End Sub

    Private Sub lnkFirst_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkFirst.LinkClicked

        If aryID.Count > 0 Then
            populateEntries(aryID.Item(0))
        Else
        End If

    End Sub

    Private Sub lnkLast_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkLast.LinkClicked

        If aryID.Count > 0 Then
            populateEntries(aryID.Item(aryID.Count - 1))

        Else
        End If

    End Sub

    Private Sub lnkLast_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkLast.MouseHover
        Me.ToolTip1.SetToolTip(lnkLast, "Last")
    End Sub

    Private Sub lnkFirst_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkFirst.MouseHover
        Me.ToolTip1.SetToolTip(lnkFirst, "First")
    End Sub

    Private Sub lnkNext_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkNext.MouseHover
        Me.ToolTip1.SetToolTip(lnkNext, "Next")
    End Sub

    Private Sub lnkBack_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkBack.MouseHover
        Me.ToolTip1.SetToolTip(lnkBack, "Previous")
    End Sub


    Private Sub btnFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFile.Click

        loadFile()

    End Sub
End Class