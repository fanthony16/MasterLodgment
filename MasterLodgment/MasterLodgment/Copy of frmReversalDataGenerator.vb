Imports System.IO
Imports System.Text
Public Class frmReversalDataGenerator
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim PINs As New ArrayList
    Dim findStatus As Integer
    Dim j As Integer = 0, ntotal As Double, ftotal As Double, vtotal As Double
    Dim filterPINRef As String = ""

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtLogdementID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Public Sub load_grid(ByVal batchref As String, ByVal pin As String, ByVal valdate As Date, ByVal exceptn As Integer, ByVal processTime As Integer, ByVal processedDate As Date, ByVal filterPINRef As String, ByVal dbase As String, ByVal deleteStatus As Integer)
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            Dim mydb As New DbConnection
            Dim conn As New SqlClient.SqlConnection
            mydb.ServerName = "p-enpower"
            mydb.UserName = "ibs"
            mydb.Password = "vaug"
            mydb.DatabaseName = "Moneybook_Fund"
            conn = mydb.con
            '  conn.ConnectionTimeout
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getReversalData_backup_1", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@PIN", SqlDbType.VarChar))
            myCommand.Parameters("@PIN").Value = pin


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@BatchRef", SqlDbType.VarChar))
            myCommand.Parameters("@BatchRef").Value = batchref


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteEffectiveDate", SqlDbType.DateTime))
            myCommand.Parameters("@dteEffectiveDate").Value = valdate

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            myCommand.Parameters("@Status").Value = exceptn

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Runtime", SqlDbType.Int))
            myCommand.Parameters("@Runtime").Value = processTime

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessedDate", SqlDbType.DateTime))
            myCommand.Parameters("@ProcessedDate").Value = processedDate


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@filterPINRef", SqlDbType.VarChar))
            myCommand.Parameters("@filterPINRef").Value = filterPINRef


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@fund", SqlDbType.VarChar))
            myCommand.Parameters("@fund").Value = dbase

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            myCommand.Parameters("@User").Value = UName

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@DeleteStatus", SqlDbType.Int))
            myCommand.Parameters("@DeleteStatus").Value = deleteStatus


            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ReversalData")
            dtUser = dsUser.Tables("ReversalData")
            DataGrid1.SetDataBinding(dsUser, "ReversalData")


            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "ReversalData"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "PIN"
                .HeaderText = "PIN"
                .Width = 100
            End With
            With aCol1
                .MappingName = "ClientName"
                .HeaderText = "ClientName"
                .Width = 240
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol2
                .MappingName = "ContPortion"
                .HeaderText = "Cont. Portion"
                .Width = 70
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol3
                .MappingName = "Gross"
                .HeaderText = "Net"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With

            With aCol4
                .MappingName = "Fee"
                .HeaderText = "Fee"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
                .TextBox.Enabled = True
                .Format = ("#.00")
            End With

            With aCol5
                .MappingName = "Vat"
                .HeaderText = "Vat"
                .Width = 50
                .Alignment = HorizontalAlignment.Center
                .TextBox.Enabled = True
                .Format = ("#.00")
            End With


            With aCol6
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Left
                .Width = 80
            End With

            With aCol7
                .MappingName = "AccountingDate"
                .HeaderText = "Accounting Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 80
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

            End With
            ''
            '' Add the GridColumnStyles to the aGridTableStyle.
            ''

            If DataGrid1.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If

            conn.Close()
        Catch Ex As Exception
            MsgBox("Error Loading Reversal's Data" & Ex.Message)
        End Try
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


        '  txtBatchRef.Text = lstfileName.Item(0)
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

        'PINs.Clear()
        'PINs = getPINs(strFilePath, fileName)
        ReadAllText(strFilePath, fileName)


    End Sub
    Private Function getPINs(ByVal path As String, ByVal myfile As String) As ArrayList



        Dim strfilename As String
        Dim num_rows As Long
        Dim num_cols As Long
        Dim x As Integer
        Dim y As Integer
        Dim strarray(1, 1) As String
        Dim pinarray As New ArrayList

        ' Load the file.
        strfilename = path & "\" & myfile


        'Check if file exist
        If File.Exists(strfilename) Then
            Dim tmpstream As StreamReader = File.OpenText(strfilename)
            Dim strlines() As String
            Dim strline() As String

            'Load content of file to strLines array
            strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)

            ' Redimension the array.
            num_rows = UBound(strlines)
            strline = strlines(0).Split(",")
            num_cols = UBound(strline)
            ReDim strarray(num_rows, num_cols)

            ' Copy the data into the array.
            For x = 0 To num_rows
                strline = strlines(x).Split(",")


                For y = 0 To num_cols

                    If strline.Length = y Then
                        MsgBox("CSV File is not well formatted", MsgBoxStyle.Information)
                        pinarray.Clear()
                        Return pinarray
                    Else
                    End If

                    strarray(x, y) = strline(y)
                Next
            Next
            x = 0
            Do While x < num_rows
                ' pinarray.Add(strarray(x, 0))
                'trygetName(CStr(strarray(x, 0)))
                pinarray.Add(strarray(x, 0))
                x = x + 1
            Loop



            Return pinarray


        End If

    End Function
    Private Sub frmReversalDataGenerator_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.rdBatchRef.Checked = True
        Me.LinkLabel1.Enabled = False
        Me.lnkPreview.Enabled = False
        Me.lblProcessDate.Visible = False
        Me.lblProcessedTime.Visible = False
        Me.txtProcessedDate.Visible = False
        Me.txtProcessedTime.Visible = False
        Me.chkExceptions.Enabled = False
        Me.chkFilter.Enabled = False
        Me.rdRSA.Checked = True
        Me.rdRetiree.Checked = False

    End Sub

    Private Sub trygetName(ByVal a As String)
        Dim i As Integer = 0
        Dim con As New SqlClient.SqlConnection

        Dim mycon As New DbConnection
        mycon.DatabaseName = "Enpower"
        mycon.UserName = "sa"
        mycon.Password = "sa"
        mycon.ServerName = "p-enpower"
        con = mycon.con
        'con.Open()

        Dim cmd As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dtUser As New DataTable
        Dim dsUser As New DataSet
        con.Open()

        cmd.CommandText = "select top 2 txtFirstName,txtOtherNames,txtSurname from tblpeople where txtidno =  '" & a & "'"
        cmd.CommandType = CommandType.Text
        cmd.Connection = con
        daUser.SelectCommand = cmd
        daUser.Fill(dsUser, "tblpeople")
        dtUser = dsUser.Tables("tblpeople")
        MsgBox("Rows Fetched..." & dtUser.Rows.Count)
        MsgBox("" & dtUser.Rows(0).Item("txtFirstName") & "  " & dtUser.Rows(0).Item("txtOtherNames") & "  " & dtUser.Rows(0).Item("txtOtherNames"))


        con.Close()
        cmd = Nothing
        daUser = Nothing
        dtUser = Nothing
        dsUser = Nothing

    End Sub


    Private Sub ReadAllText(ByVal strFilePath As String, ByVal fileName As String)


        Dim ary As New ArrayList

        ' Reader to read from the file
        'Dim sr As New System.IO.StreamReader("LocalFile.csv" Or "Localfile.txt")
        Dim strfilename As String = strFilePath & "\" & fileName
        Me.txtfileName.Text = strfilename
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

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        loadFile()
    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
     
        Dim sql As String = ""
        Dim mydb As New DbConnection
        Dim conn As New SqlClient.SqlConnection
        mydb.ServerName = "p-enpower"
        mydb.UserName = "ibs"
        mydb.Password = "vaug"
        mydb.DatabaseName = "Enpower_Midas"
        conn = mydb.con
        'conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand
        Dim personID As Integer
        cmdUser = conn.CreateCommand


        'set @PersonID = (select pkipersonID from enpower_midas.dbo.tblpeople where txtusername = @User)

        myCommand = New SqlClient.SqlCommand("select pkipersonID from enpower_midas.dbo.tblpeople where txtusername = '" & UName & "'", conn)
        myCommand.CommandType = CommandType.Text

        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "userID")
        dtUser = dsUser.Tables("userID")

        personID = dtUser.Rows(0).Item(0)
        conn.Close()


        Dim exceptn As Integer, dbase As String = ""

        If chkExceptions.Checked = True Then
            exceptn = 1
        ElseIf chkExceptions.Checked = False Then
            exceptn = 0
        End If

        If Me.rdRSA.Checked = True Then

            dbase = "RSA"

        ElseIf Me.rdRetiree.Checked = True Then

            dbase = "RETIREE"

        ElseIf Me.rdGuniness.Checked = True Then

            dbase = "Guniness"

        End If


        Dim batchRef As String = ""
        If Me.rdBatchRef.Checked = True Then
            exceptn = 0
            batchRef = LTrim(RTrim(Me.txtBatchRef.Text))
            load_grid(batchRef, "", CDate(txtDate.Text), exceptn, "0", Date.Now.Date, "", dbase, 1)

        ElseIf Me.rdPin.Checked = True And txtfileName.Text <> "" Then
            If txtProcessedTime.Text = "" Then
                txtProcessedTime.Text = "0"
            Else
            End If

            

            Dim j As Integer = 0
            Dim deleteStatus As Integer
            Do While j < PINs.Count

                If j = 0 Then
                    deleteStatus = 1
                Else
                    deleteStatus = 0
                End If

                load_grid("", CStr(PINs.Item(j)), CDate(txtDate.Text), exceptn, CInt(LTrim(RTrim(Me.txtProcessedTime.Text))), CDate(Me.txtProcessedDate.Text), filterPINRef, dbase, deleteStatus)

                j = j + 1
            Loop


        ElseIf rdPin.Checked = True And txtfileName.Text = "" Then
            MsgBox("Please Load the Require Pencom PINs", MsgBoxStyle.Information)
            Exit Sub
        End If

        conn.Open()
        cmdUser = New SqlClient.SqlCommand
        daUser = New SqlClient.SqlDataAdapter
        dsUser = New DataSet
        dtUser = New DataTable
        cmdUser = conn.CreateCommand
        myCommand = New SqlClient.SqlCommand("Select numAmount,numFee,numVat from enpower.dbo.tblPencomReversals where fkiLastChangePersonID = '" & personID & "'", conn)
        myCommand.CommandType = CommandType.Text

        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "ReversalData")
        dtUser = dsUser.Tables("ReversalData")
        ntotal = 0
        ftotal = 0
        vtotal = 0
        Dim i As Integer = 0, grandtotal As Double
        Do While i < dtUser.Rows.Count
            ntotal = ntotal + dtUser.Rows(i).Item("numAmount")
            ftotal = ftotal + dtUser.Rows(i).Item("numFee")
            vtotal = vtotal + dtUser.Rows(i).Item("numVat")

            i = i + 1
        Loop
        conn.Close()

        grandtotal = ntotal + ftotal + vtotal
        lblTotal.Text = grandtotal.ToString("N###,0##.00")
        lblTotal.Visible = True
      

    End Sub

    Private Sub rdPin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdPin.Click
        txtBatchRef.Text = ""
        txtBatchRef.ReadOnly = True
        Me.LinkLabel1.Enabled = True
        Me.chkExceptions.Enabled = True
        Me.chkFilter.Enabled = True
    End Sub

    Private Sub rdBatchRef_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdBatchRef.CheckedChanged

    End Sub

    Private Sub rdBatchRef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdBatchRef.Click

        Me.txtfileName.Text = ""
        txtBatchRef.ReadOnly = False
        Me.LinkLabel1.Enabled = False
        Me.chkExceptions.Enabled = False
        Me.txtProcessedDate.Visible = False
        Me.txtProcessedTime.Visible = False
        Me.lblProcessedTime.Visible = False
        Me.lblProcessDate.Visible = False
        Me.lnkPreview.Enabled = False
        Me.chkExceptions.Checked = False
        Me.chkFilter.Checked = False
        Me.chkFilter.Enabled = False


    End Sub


    Private Sub lnkPreview_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkPreview.LinkClicked


        If Me.txtfileName.Text = "" Then
            MsgBox("Select the CSV file...", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        Dim mydb As New DbConnection
        Dim conn As New SqlClient.SqlConnection
        mydb.ServerName = "p-enpower"
        mydb.UserName = "ibs"
        mydb.Password = "vaug"
        mydb.DatabaseName = "Moneybook_Fund"
        conn = mydb.con
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("delete from tblPencomReversals", conn)
        myCommand.CommandType = CommandType.Text
        myCommand.ExecuteNonQuery()
        conn.Close()


        Dim partPIN As String = PINs.Item(0)
        Try
            If Me.rdPin.Checked = True And Me.txtfileName.Text <> "" And Me.chkExceptions.Checked = True Then

                Dim sql As String = ""
                Dim ttotal As Double = 0
                mydb = New DbConnection
                conn = New SqlClient.SqlConnection
                mydb.ServerName = "p-enpower"
                mydb.UserName = "ibs"
                mydb.Password = "vaug"
                mydb.DatabaseName = "Moneybook_Fund"
                conn = mydb.con
                conn.Open()
               

                Dim j As Integer = 0
                Do While j < PINs.Count
                    
                    cmdUser = New SqlClient.SqlCommand
                    daUser = New SqlClient.SqlDataAdapter
                    dsUser = New DataSet
                    dtUser = New DataTable
                    cmdUser = conn.CreateCommand

                    myCommand = New SqlClient.SqlCommand("ml_sp_getReversalPreview", conn)
                    myCommand.CommandType = CommandType.StoredProcedure
                    myCommand.Parameters.Add(New SqlClient.SqlParameter("@PIN", SqlDbType.VarChar))
                    myCommand.Parameters("@PIN").Value = PINs.Item(j)

                    myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteEffectiveDate", SqlDbType.DateTime))
                    myCommand.Parameters("@dteEffectiveDate").Value = CDate(Me.txtDate.Text)

                    myCommand.ExecuteNonQuery()
                    j = j + 1
                Loop

                myCommand = Nothing
                myCommand = New SqlClient.SqlCommand("select * from tblPencomReversals", conn)
            
                myCommand.CommandType = CommandType.Text
                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "ReversalData")
                dtUser = dsUser.Tables("ReversalData")
                DataGrid1.SetDataBinding(dsUser, "ReversalData")


                Dim aGridTableStyle As New DataGridTableStyle
                aGridTableStyle.MappingName = "ReversalData"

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

                With aCol0
                    .MappingName = "PIN"
                    .HeaderText = "PIN"
                    .Width = 100
                End With
                With aCol1
                    .MappingName = "ClientName"
                    .HeaderText = "ClientName"
                    .Width = 240
                    .Alignment = HorizontalAlignment.Left
                End With
                With aCol2
                    .MappingName = "ContPortion"
                    .HeaderText = "Cont. Portion"
                    .Width = 70
                    .Alignment = HorizontalAlignment.Left
                End With
                With aCol3
                    .MappingName = "Gross"
                    .HeaderText = "Net"
                    .Width = 100
                    .Alignment = HorizontalAlignment.Right
                    .TextBox.Enabled = True
                    .Format = ("###,0##.00")
                End With

                With aCol4
                    .MappingName = "Fee"
                    .HeaderText = "Fee"
                    .Width = 50
                    .Alignment = HorizontalAlignment.Center
                    .TextBox.Enabled = True
                    .Format = ("#.00")
                End With

                With aCol5
                    .MappingName = "Vat"
                    .HeaderText = "Vat"
                    .Width = 50
                    .Alignment = HorizontalAlignment.Center
                    .TextBox.Enabled = True
                    .Format = ("#0.00")
                End With


                With aCol6
                    .MappingName = "ValueDate"
                    .HeaderText = "Value Date"
                    .Alignment = HorizontalAlignment.Left
                    .Width = 80
                End With

                With aCol7
                    .MappingName = "AccountingDate"
                    .HeaderText = "Accounting Date"
                    .Alignment = HorizontalAlignment.Center
                    .Width = 80
                End With
                With aCol8
                    .MappingName = "Runtime"
                    .HeaderText = "Runtime"
                    .Alignment = HorizontalAlignment.Center
                    .Width = 80
                End With

                With aCol9
                    .MappingName = "ProcessedDate"
                    .HeaderText = "ProcessedDate"
                    .Alignment = HorizontalAlignment.Center
                    .Width = 80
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

                End With
                ''
                '' Add the GridColumnStyles to the aGridTableStyle.
                ''

                If DataGrid1.TableStyles.Count <= 0 Then
                    aGridTableStyle.AlternatingBackColor = Color.LightGray
                    DataGrid1.TableStyles.Add(aGridTableStyle)
                Else
                End If
                conn.Close()

            ElseIf Me.rdPin.Checked = True And Me.txtfileName.Text = "" Then
                MsgBox("Please Load the Require Pencom PINs", MsgBoxStyle.Information)
                Exit Sub

            End If


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try




    End Sub

    Private Sub chkExceptions_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkExceptions.CheckedChanged

        If Me.chkExceptions.Checked = True Then

            Me.lnkPreview.Enabled = True
            Me.lblProcessDate.Visible = True
            Me.lblProcessedTime.Visible = True
            Me.txtProcessedDate.Visible = True
            Me.txtProcessedTime.Visible = True
            Me.chkFilter.Checked = False
            Me.chkFilter.Enabled = False
        ElseIf Me.chkExceptions.Checked = False Then

            Me.lnkPreview.Enabled = False
            Me.lblProcessDate.Visible = False
            Me.lblProcessedTime.Visible = False
            Me.txtProcessedDate.Visible = False
            Me.txtProcessedTime.Visible = False
            Me.chkFilter.Enabled = True

        End If

    End Sub

    Private Sub rdPin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdPin.CheckedChanged

    End Sub

    Private Sub chkFilter_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkFilter.CheckedChanged

    End Sub

    Private Sub chkFilter_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkFilter.Click
        If Me.chkFilter.Checked = True Then


            filterPINRef = InputBox("Enter Batch Ref", "Reversal Data Generator", "")
            MsgBox("" & filterPINRef)

        ElseIf Me.chkFilter.Checked = False Then
            filterPINRef = ""

            Exit Sub


        End If
    End Sub

   

End Class