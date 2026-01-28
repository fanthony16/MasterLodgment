Imports System.IO
Imports System.Text

Public Class frmReversalDataGenerator
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim PINs As New ArrayList
    Dim findStatus As Integer
    Dim j As Integer = 0, ntotal As Double, ftotal As Double, vtotal, mlTotal As Double
    Dim filterPINRef As String = ""
    Dim SaveData As New DataTable
    Dim personID As Integer
    Dim gn As New General

    

    Private Function getlodgmentID(ByVal txtbatchref As String) As Integer
        Try

            Dim sql As String = ""
            Dim ttotal As Double = 0
            Dim mydb As New DbConnection
            Dim conn As New SqlClient.SqlConnection
            mydb.ServerName = "p-enpower"
            mydb.UserName = "ibs"
            mydb.Password = "vaug"
            mydb.DatabaseName = "Enpower_Midas"
            conn = mydb.con
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("with tab as(select top 1 a.intlodgementid from enpower_midas.dbo.tblmembercontributionrates a,enpower_midas.dbo.tblaccounts b where a.txtbatchref = b.txtprocessref and b.txtbatchref = '" & txtbatchref & "' union all select top 1 a.intlodgementid from enpower_midas.dbo.tblmembersinglepremiums a,enpower_midas.dbo.tblaccounts b where a.txtbatchref = b.txtprocessref and b.txtbatchref = '" & txtbatchref & "') select top 1 intlodgementid from tab order by 1", conn)




            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ReversalData")
            dtUser = dsUser.Tables("ReversalData")
            conn.Close()

            Return dtUser.Rows(0).Item(0)

        Catch ex As Exception

        End Try
    End Function

    Public Function load_grid(ByVal batchref As String, ByVal pin As String, ByVal valdate As Date, ByVal exceptn As Integer, ByVal processTime As Integer, ByVal processedDate As Date, ByVal filterPINRef As String, ByVal dbase As String, ByVal deleteStatus As Integer) As DataTable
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
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getReversalData", conn)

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

            Return dtUser

        Catch ex As Exception

        End Try

    End Function

    Private Sub populateGrid(ByVal dtuser As DataTable)



        Dim counter As Integer = 0
        GroupBox1.Text = "Record Count :" & dtuser.Rows.Count.ToString
        gridReversal.DataSource = Nothing
        gridReversal.Rows.Clear()
        gridReversal.Columns.Clear()
        gridReversal.ColumnCount = 8


        gridReversal.AllowUserToAddRows = False
        gridReversal.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridReversal.Columns(0).HeaderText = "PIN"
        gridReversal.Columns(0).Width = 100
        'gridEmployee.Columns(0).ValueType = System.Boolean

        gridReversal.Columns(1).HeaderText = "ClientName"
        gridReversal.Columns(1).Width = 200

        gridReversal.Columns(2).HeaderText = "ContPortion"
        gridReversal.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridReversal.Columns(2).Width = 100

        gridReversal.Columns(3).HeaderText = "Gross"
        gridReversal.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridReversal.Columns(3).Width = 150
        gridReversal.Columns(3).DefaultCellStyle.Format = ("###,0##.00")

        gridReversal.Columns(4).HeaderText = "Fee"
        gridReversal.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridReversal.Columns(4).Width = 150
        gridReversal.Columns(4).DefaultCellStyle.Format = ("###,0##.00")

        gridReversal.Columns(5).HeaderText = "Vat"
        gridReversal.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridReversal.Columns(5).Width = 150
        gridReversal.Columns(5).DefaultCellStyle.Format = ("###,0##.00")

        gridReversal.Columns(6).HeaderText = "ValueDate"
        gridReversal.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridReversal.Columns(6).Width = 100
        gridReversal.Columns(6).DefaultCellStyle.Format = "yyyy-MM-dd"

        gridReversal.Columns(7).HeaderText = "Accounting Date"
        gridReversal.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridReversal.Columns(7).Width = 100
        gridReversal.Columns(7).DefaultCellStyle.Format = "yyyy-MM-dd"




        Do While counter < dtuser.Rows.Count

            Dim row As Object() = New Object() {dtuser.Rows(counter).Item("PIN"), dtuser.Rows(counter).Item("ClientName"), dtuser.Rows(counter).Item("ContPortion"), dtuser.Rows(counter).Item("Gross"), dtuser.Rows(counter).Item("Fee"), dtuser.Rows(counter).Item("Vat"), dtuser.Rows(counter).Item("ValueDate"), dtuser.Rows(counter).Item("AccountingDate")}


            gridReversal.Rows.Add(row)

            counter = counter + 1

        Loop

        ntotal = 0
        ftotal = 0
        vtotal = 0
        Dim i As Integer = 0, grandtotal As Double
        Do While i < dtuser.Rows.Count

            ntotal = ntotal + dtuser.Rows(i).Item("Gross")
            ftotal = ftotal + dtuser.Rows(i).Item("Fee")
            vtotal = vtotal + dtuser.Rows(i).Item("Vat")
            i = i + 1

        Loop
        ' conn.Close()
        grandtotal = ntotal + ftotal + vtotal
        lblTotal.Text = grandtotal.ToString("N###,0##.00")
        lblTotal.Visible = True


        'Dim img As New DataGridViewImageColumn()
        'Dim inImg As Image = ImgList.Images(0)
        'img.Image = inImg

        'img.HeaderText = "View Record"
        'img.Name = "img"
        'img.Width = 50

        'Dim chk As New DataGridViewCheckBoxColumn
        'chk.FalseValue = 0
        'chk.HeaderText = "Select"
        'chk.Selected = False
        'chk.Visible = True
        'chk.Width = 50

        '  gridReversal.Columns.Add(chk)
        ' gridReversal.Columns.Add(img)


        'Try

        '    DataGrid1.SetDataBinding(ds, "ReversalData")
        '    Dim aGridTableStyle As New DataGridTableStyle
        '    aGridTableStyle.MappingName = "ReversalData"

        '    Dim aCol0 As New DataGridTextBoxColumn
        '    Dim aCol1 As New DataGridTextBoxColumn
        '    Dim aCol2 As New DataGridTextBoxColumn
        '    Dim aCol3 As New DataGridTextBoxColumn
        '    Dim aCol4 As New DataGridTextBoxColumn
        '    Dim aCol5 As New DataGridTextBoxColumn
        '    Dim aCol6 As New DataGridTextBoxColumn
        '    Dim aCol7 As New DataGridTextBoxColumn

        '    With aCol0
        '        .MappingName = "PIN"
        '        .HeaderText = "PIN"
        '        .Width = 100
        '    End With
        '    With aCol1
        '        .MappingName = "ClientName"
        '        .HeaderText = "ClientName"
        '        .Width = 240
        '        .Alignment = HorizontalAlignment.Left
        '    End With
        '    With aCol2
        '        .MappingName = "ContPortion"
        '        .HeaderText = "Cont. Portion"
        '        .Width = 70
        '        .Alignment = HorizontalAlignment.Left
        '    End With
        '    With aCol3
        '        .MappingName = "Gross"
        '        .HeaderText = "Net"
        '        .Width = 100
        '        .Alignment = HorizontalAlignment.Right
        '        .TextBox.Enabled = True
        '        .Format = ("###,0##.00")
        '    End With

        '    With aCol4
        '        .MappingName = "Fee"
        '        .HeaderText = "Fee"
        '        .Width = 50
        '        .Alignment = HorizontalAlignment.Center
        '        .TextBox.Enabled = True
        '        .Format = ("#.00")
        '    End With

        '    With aCol5
        '        .MappingName = "Vat"
        '        .HeaderText = "Vat"
        '        .Width = 50
        '        .Alignment = HorizontalAlignment.Center
        '        .TextBox.Enabled = True
        '        .Format = ("#.00")
        '    End With


        '    With aCol6
        '        .MappingName = "ValueDate"
        '        .HeaderText = "Value Date"
        '        .Alignment = HorizontalAlignment.Left
        '        .Width = 80
        '    End With

        '    With aCol7
        '        .MappingName = "AccountingDate"
        '        .HeaderText = "Accounting Date"
        '        .Alignment = HorizontalAlignment.Center
        '        .Width = 80
        '    End With

        '    With aGridTableStyle.GridColumnStyles
        '        .Add(aCol0)
        '        .Add(aCol1)
        '        .Add(aCol2)
        '        .Add(aCol3)
        '        .Add(aCol4)
        '        .Add(aCol5)
        '        .Add(aCol6)
        '        .Add(aCol7)

        '    End With

        '    If DataGrid1.TableStyles.Count <= 0 Then
        '        aGridTableStyle.AlternatingBackColor = Color.LightGray
        '        DataGrid1.TableStyles.Add(aGridTableStyle)
        '    Else
        '    End If

        'Catch Ex As Exception
        '    MsgBox("Error Loading Reversal's Data" & Ex.Message)
        'End Try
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

        'getReversalBatchForID()

    End Sub
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Dim sql As String = ""

        Dim conn As New SqlClient.SqlConnection
       
        conn = gn.getConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCommand As New SqlClient.SqlCommand

        cmdUser = conn.CreateCommand

        personID = "1203351"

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
            dtUser = load_grid(batchRef, "", CDate(txtDate.Text), exceptn, "0", Date.Now.Date, "", dbase, 1)
            populateGrid(dtUser)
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

                dtUser = load_grid("", CStr(PINs.Item(j)), CDate(txtDate.Text), exceptn, CInt(LTrim(RTrim(Me.txtProcessedTime.Text))), CDate(Me.txtProcessedDate.Text), filterPINRef, dbase, deleteStatus)

                j = j + 1
            Loop
            populateGrid(dtUser)
        ElseIf rdPin.Checked = True And txtfileName.Text = "" Then
            MsgBox("Please Load the Require Pencom PINs", MsgBoxStyle.Information)
            Exit Sub
        End If




        'cmdUser = New SqlClient.SqlCommand
        'daUser = New SqlClient.SqlDataAdapter
        'dsUser = New DataSet
        'dtUser = New DataTable
        'cmdUser = conn.CreateCommand
        'myCommand = New SqlClient.SqlCommand("Select numAmount,numFee,numVat from Enpower.dbo.tblPencomReversals where fkiLastChangePersonID = '" & personID & "'", conn)
        'myCommand.CommandType = CommandType.Text
        'daUser.SelectCommand = myCommand
        'daUser.Fill(dsUser, "ReversalData")
        'dtUser = dsUser.Tables("ReversalData")
        'ntotal = 0
        'ftotal = 0
        'vtotal = 0
        'Dim i As Integer = 0, grandtotal As Double
        'Do While i < dtUser.Rows.Count

        '    ntotal = ntotal + dtUser.Rows(i).Item("numAmount")
        '    ftotal = ftotal + dtUser.Rows(i).Item("numFee")
        '    vtotal = vtotal + dtUser.Rows(i).Item("numVat")
        '    i = i + 1

        'Loop
        'conn.Close()
        'grandtotal = ntotal + ftotal + vtotal
        'lblTotal.Text = grandtotal.ToString("N###,0##.00")
        'lblTotal.Visible = True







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

    Private Sub getReversalBatchForID(ByVal personID As Integer)

        Dim conn As New SqlClient.SqlConnection
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        conn = gn.getIBSConnection
        Dim i As Integer = 0

        Try

            cmdUser = conn.CreateCommand

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getReversalBatchForID", conn)

            myCommand.CommandType = CommandType.StoredProcedure
            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            myCommand.Parameters("@User").Value = UName

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ReversalData")
            dtUser = dsUser.Tables("ReversalData")

            SaveData = dtUser
            Do While i < dtUser.Rows.Count

                mlTotal = mlTotal + dtUser.Rows(i).Item("Reversal_Amount")
                i = i + 1

            Loop

            lblLodgmentReversal.Text = mlTotal.ToString("N###,0##.00")
            lblLodgmentReversal.Visible = True
            Dim counter As Integer = 0

            gridContribution.Columns.Clear()
            gridContribution.Rows.Clear()
            gridContribution.ColumnCount = 11
            gridContribution.AllowUserToAddRows = False
            gridContribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            gridContribution.Columns(0).HeaderText = "Reversal Amount"
            gridContribution.Columns(0).Width = 120

            gridContribution.Columns(1).HeaderText = "Lodgment ID"
            gridContribution.Columns(1).Width = 100


            gridContribution.Columns(2).HeaderText = "Value Date"
            gridContribution.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(2).Width = 100
            gridContribution.Columns(2).DefaultCellStyle.Format = "yyyy-MM-dd"



            gridContribution.Columns(3).HeaderText = "Description"
            gridContribution.Columns(3).Width = 200

            gridContribution.Columns(4).HeaderText = "Client Name"
            gridContribution.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(4).Width = 200

            gridContribution.Columns(5).HeaderText = "Lodgment"
            gridContribution.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(5).DefaultCellStyle.Format = "###,0##.00"
            gridContribution.Columns(5).Width = 120


            gridContribution.Columns(6).HeaderText = "Reversal"
            gridContribution.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(6).DefaultCellStyle.Format = "###,0##.00"
            gridContribution.Columns(6).Width = 120

            gridContribution.Columns(7).HeaderText = "Refund"
            gridContribution.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(7).DefaultCellStyle.Format = "###,0##.00"
            gridContribution.Columns(7).Width = 120


            gridContribution.Columns(8).HeaderText = "Balance"
            gridContribution.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(8).DefaultCellStyle.Format = "###,0##.00"
            gridContribution.Columns(8).Width = 120


            gridContribution.Columns(9).HeaderText = "Processed"
            gridContribution.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(9).DefaultCellStyle.Format = "###,0##.00"
            gridContribution.Columns(9).Width = 120


            gridContribution.Columns(10).HeaderText = "Outstanding"
            gridContribution.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
            gridContribution.Columns(10).DefaultCellStyle.Format = "###,0##.00"
            gridContribution.Columns(10).Width = 120


            Do While counter < dtUser.Rows.Count

                Dim row As Object() = New Object() {dtUser.Rows(counter).Item("Reversal_Amount"), dtUser.Rows(counter).Item("id_journaldetail"), dtUser.Rows(counter).Item("valuedate"), dtUser.Rows(counter).Item("description"), dtUser.Rows(counter).Item("ClientName"), dtUser.Rows(counter).Item("LocalAmount"), dtUser.Rows(counter).Item("Reversals"), dtUser.Rows(counter).Item("Refunds"), dtUser.Rows(counter).Item("balance"), dtUser.Rows(counter).Item("Processed_Fund"), dtUser.Rows(counter).Item("Oustanding")}

                gridContribution.Rows.Add(row)

                If (CDbl(dtUser.Rows(counter).Item("Processed_Fund")) - CDbl(dtUser.Rows(counter).Item("Reversal_Amount"))) < -100 Then
                    gridContribution.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
                End If

                counter = counter + 1

            Loop

        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally

            conn.Close()

        End Try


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
        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("delete from moneybook_fund.dbo.tblPencomReversals", conn)
        myCommand.CommandType = CommandType.Text
        myCommand.ExecuteNonQuery()
        'conn.Close()


        Dim partPIN As String = PINs.Item(0)
        Try
            If Me.rdPin.Checked = True And Me.txtfileName.Text <> "" And Me.chkExceptions.Checked = True Then

                Dim sql As String = ""
                Dim ttotal As Double = 0
                'mydb = New DbConnection
                'conn = New SqlClient.SqlConnection
                'mydb.ServerName = "p-enpower"
                'mydb.UserName = "ibs"
                'mydb.Password = "vaug"
                'mydb.DatabaseName = "Moneybook_Fund"
                'conn = mydb.con
                'conn.Open()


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
                myCommand = New SqlClient.SqlCommand("select * from moneybook_fund.dbo.tblPencomReversals", conn)

                myCommand.CommandType = CommandType.Text
                daUser.SelectCommand = myCommand
                daUser.Fill(dsUser, "ReversalData")
                dtUser = dsUser.Tables("ReversalData")

                Me.gridReversal.DataSource = dtUser
                'gridReversal.DataBindings

                'DataGrid1.SetDataBinding(dsUser, "ReversalData")
                'Dim aGridTableStyle As New DataGridTableStyle
                'aGridTableStyle.MappingName = "ReversalData"

                'Dim aCol0 As New DataGridTextBoxColumn
                'Dim aCol1 As New DataGridTextBoxColumn
                'Dim aCol2 As New DataGridTextBoxColumn
                'Dim aCol3 As New DataGridTextBoxColumn
                'Dim aCol4 As New DataGridTextBoxColumn
                'Dim aCol5 As New DataGridTextBoxColumn
                'Dim aCol6 As New DataGridTextBoxColumn
                'Dim aCol7 As New DataGridTextBoxColumn
                'Dim aCol8 As New DataGridTextBoxColumn
                'Dim aCol9 As New DataGridTextBoxColumn

                'With aCol0
                '    .MappingName = "PIN"
                '    .HeaderText = "PIN"
                '    .Width = 100
                'End With
                'With aCol1
                '    .MappingName = "ClientName"
                '    .HeaderText = "ClientName"
                '    .Width = 240
                '    .Alignment = HorizontalAlignment.Left
                'End With
                'With aCol2
                '    .MappingName = "ContPortion"
                '    .HeaderText = "Cont. Portion"
                '    .Width = 70
                '    .Alignment = HorizontalAlignment.Left
                'End With
                'With aCol3
                '    .MappingName = "Gross"
                '    .HeaderText = "Net"
                '    .Width = 100
                '    .Alignment = HorizontalAlignment.Right
                '    .TextBox.Enabled = True
                '    .Format = ("###,0##.00")
                'End With

                'With aCol4
                '    .MappingName = "Fee"
                '    .HeaderText = "Fee"
                '    .Width = 50
                '    .Alignment = HorizontalAlignment.Center
                '    .TextBox.Enabled = True
                '    .Format = ("#.00")
                'End With

                'With aCol5
                '    .MappingName = "Vat"
                '    .HeaderText = "Vat"
                '    .Width = 50
                '    .Alignment = HorizontalAlignment.Center
                '    .TextBox.Enabled = True
                '    .Format = ("#0.00")
                'End With


                'With aCol6
                '    .MappingName = "ValueDate"
                '    .HeaderText = "Value Date"
                '    .Alignment = HorizontalAlignment.Left
                '    .Width = 80
                'End With

                'With aCol7
                '    .MappingName = "AccountingDate"
                '    .HeaderText = "Accounting Date"
                '    .Alignment = HorizontalAlignment.Center
                '    .Width = 80
                'End With
                'With aCol8
                '    .MappingName = "Runtime"
                '    .HeaderText = "Runtime"
                '    .Alignment = HorizontalAlignment.Center
                '    .Width = 80
                'End With

                'With aCol9
                '    .MappingName = "ProcessedDate"
                '    .HeaderText = "ProcessedDate"
                '    .Alignment = HorizontalAlignment.Center
                '    .Width = 80
                'End With

                'With aGridTableStyle.GridColumnStyles
                '    .Add(aCol0)
                '    .Add(aCol1)
                '    .Add(aCol2)
                '    .Add(aCol3)
                '    .Add(aCol4)
                '    .Add(aCol5)
                '    .Add(aCol6)
                '    .Add(aCol7)
                '    .Add(aCol8)
                '    .Add(aCol9)

                'End With
                ' ''
                ' '' Add the GridColumnStyles to the aGridTableStyle.
                ' ''

                'If DataGrid1.TableStyles.Count <= 0 Then
                '    aGridTableStyle.AlternatingBackColor = Color.LightGray
                '    DataGrid1.TableStyles.Add(aGridTableStyle)
                'Else
                'End If
                ' conn.Close()

            ElseIf Me.rdPin.Checked = True And Me.txtfileName.Text = "" Then

                MsgBox("Please Load the Require Pencom PINs", MsgBoxStyle.Information)
                Exit Sub

            End If


        Catch Ex As Exception
            MsgBox("" & Ex.Message)

        Finally
            conn.Close()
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

    Private Sub btnApply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnApply.Click

        Dim i As Integer = 0
        Dim myNarration As String

        If MsgBox("Are You Sure You want to Apply the Reversal on ML !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            Do While i < SaveData.Rows.Count
                myNarration = SaveData.Rows(i).Item("description").ToString.Replace("'", "''")
                applyUpdate(SaveData.Rows(i).Item("Reversal_Amount"), myNarration, SaveData.Rows(i).Item("id_journaldetail"), SaveData.Rows(i).Item("employer_code"))
                i = i + 1
            Loop
            MsgBox("Master Lodgment Updated...")

        Else
            Exit Sub
        End If



    End Sub

    Private Sub applyUpdate(ByVal amt As Double, ByVal narration As String, ByVal id As Integer, ByVal clientID As Integer)

        'cont_string = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=sa;Pwd=fanthony16.."
        Dim con As New SqlClient.SqlConnection
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim status As Integer
        Dim MyDataAdapter As New SqlClient.SqlDataAdapter

        con.ConnectionString = cont_string
        con.Open()

        status = 0


        Try



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_updatelodgement", con)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)

            myCommand.Parameters("@lodgmentID").Value = id


            myCommand.Parameters.Add("@UpdateAmt", SqlDbType.Decimal)
            myCommand.Parameters("@UpdateAmt").Value = amt


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
            myCommand.Parameters("@ProcessDate").Value = Date.Now.Date


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UStatus", SqlDbType.Int))
            myCommand.Parameters("@UStatus").Value = status


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Narration", SqlDbType.VarChar))
            myCommand.Parameters("@Narration").Value = narration


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Comment", SqlDbType.VarChar))
            myCommand.Parameters("@Comment").Value = "Automated Upload Reversal"


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            myCommand.Parameters("@User").Value = UName


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.VarChar))
            myCommand.Parameters("@ClientID").Value = clientID


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@batchRef", SqlDbType.VarChar))
            myCommand.Parameters("@batchRef").Value = ""



            myCommand.Parameters.Add(New SqlClient.SqlParameter("@updateType", SqlDbType.Bit))
            myCommand.Parameters("@updateType").Value = 1

            myCommand.ExecuteNonQuery()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

        'i = i + 1
        'Loop

        Me.Close()



    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click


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
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)

                Dim str As New StringBuilder


                'select (isnull(numAmount,0)+isnull(numFee,0)+isnull(numVat,0)) as Reversal_Amount,id_journaldetail,valuedate,description, (select txtclientname from Enpower.dbo.tblclients where pkiclientid = employer_code ) as ClientName,LocalAmount, Reversals, Refunds, balance, Processed_Fund, Oustanding,employer_code from Moneybook_fund.dbo.contributioncontrol, Enpower.dbo.tblPencomReversals where intlodgmentid > 0 and id_journaldetail = intlodgmentid


                myWriter.Write(SaveData.Columns(1).ColumnName & ",")
                myWriter.Write(SaveData.Columns(0).ColumnName & ",")
                myWriter.Write(SaveData.Columns(4).ColumnName & ",")
                myWriter.Write(SaveData.Columns(3).ColumnName & ",")
                myWriter.Write(SaveData.Columns(11).ColumnName & ",")
                myWriter.Write(SaveData.Columns(12).ColumnName)



                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < SaveData.Rows.Count

                    myWriter.Write(SaveData.Rows(i).Item("ID_JournalDetail").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Reversal_Amount").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("ClientName").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("description").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("employer_code").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("txtidno").ToString())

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

    Private Sub btnFileUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFileUpload.Click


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


        txtfileName.Text = lstfileName.Item(0)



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

        If MsgBox("Are You Sure You want to Apply the Reversal on ML !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            getRecords(strFilePath, fileName)

        Else

            Exit Sub

        End If





    End Sub

    Private Sub getRecords(ByVal path As String, ByVal myfile As String) 'As ArrayList
        Try


            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            conn.ConnectionString = cont_string
            conn.Open()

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
                'Do While tmpstream.Peek() >= 0
                '    MsgBox("Testing :" & tmpstream.ReadLine())
                'Loop


                ' Redimension the array.
                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")
                num_cols = UBound(strline)


                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 1 To num_rows - 1

                    strline = strlines(x).Split(",")
                    Dim id_journaldetail As Integer, Reversal_Amount As Double, ClientName As String, description As String, employer_code As Integer

                    id_journaldetail = LTrim(RTrim(strline(0).ToString))
                    Reversal_Amount = CDbl(LTrim(RTrim(strline(1)).ToString))
                    ClientName = (LTrim(RTrim(strline(2)).ToString))
                    description = (LTrim(RTrim(strline(3)).ToString))
                    employer_code = CInt(LTrim(RTrim(strline(4)).ToString))


                    applyUpdate(Reversal_Amount, description, id_journaldetail, employer_code)


                Next


                MsgBox("Record Updated Successfully")


            End If

            ' getUpload()

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Sub

    Private Sub chkMLDetails_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMLDetails.CheckedChanged

        If Me.chkMLDetails.Checked = True Then
            getReversalBatchForID(personID)

        ElseIf Me.chkMLDetails.Checked = False Then
            getReversalBatchForID(0)
        End If

        
    End Sub

    Private Sub gridReversal_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridReversal.CellContentClick

    End Sub
End Class