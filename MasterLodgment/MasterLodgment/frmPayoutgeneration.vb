Imports System.IO
Imports System.Text
Public Class frmPayoutgeneration
    Dim myCon As New General
    Dim myMCon As New General
    Dim startDatte As DateTime
    Dim myDt As New DataTable
    Dim actionType As Integer = 0
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim aryPINS As New ArrayList
    Dim bref As String = ""

    Private Sub frmPayoutgeneration_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        myCon.CloseConnection()
        myMCon.CloseMConnection()


    End Sub
    
    Public Property batchRef() As String
        Get
            Return bref
        End Get
        Set(ByVal value As String)
            bref = value
        End Set
    End Property

    Private Sub frmPayoutgeneration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        myCon.initialPDBConnection()
        myMCon.initialDBConnection()
        populatePaymentypes()

        Me.gridContribution.MultiSelect = True
        chkPIN.Checked = False
        txtfile.Enabled = False
        lnkLoadFile.Enabled = False
        txtbatchref.Enabled = True
        dteDate.Enabled = False
        Me.chkBatchRef.Checked = True
        '  gridContribution.SelectedCells

    End Sub

    Private Sub populatePaymentypes()

        Try

            Dim mydt As New DataTable
            mydt = myCon.getPaymentTypes
            Me.cbPaymentDescription.DataSource = mydt
            cbPaymentDescription.DisplayMember = "txtDescription"
            cbPaymentDescription.ValueMember = "pkiMemberPaymentsTypeID"
            cbPaymentDescription.SelectedIndex = -1

        Catch ex As Exception

        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDatte)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        lblTimer.Text = sTime
        If ProgressBar1.Value = ProgressBar1.Maximum Then
            ProgressBar1.Value = 0
        End If
        ProgressBar1.PerformStep()

    End Sub
    Private Sub Testdowork()
        Dim testDt As New DataTable
        'actionType = 1
        Try
            If actionType = 0 And Me.chkBatchRef.Checked = True Then
                testDt = generateDetail(LTrim(RTrim(Me.txtbatchref.Text)), CDate(dtePayout.Text), Me.cbPaymentDescription.SelectedValue)

            ElseIf actionType = 0 And Me.chkPIN.Checked = True Then
                myCon.resetTemptbl()
                Dim i As Integer = 0
                Do While i < aryPINS.Count
                    testDt = generateDetail(myCon.getMemberID(aryPINS(i)), CDate(dtePayout.Text), CDate(Me.dteDate.Text), Me.cbPaymentDescription.SelectedValue)

                    i = i + 1
                Loop
                testDt = myCon.getPayOutPins
                myDt = testDt

            ElseIf actionType = 1 Then

                myDt = myMCon.getCSVForUpdate(RTrim(LTrim(txtSearchBatch.Text)))


            End If

            ' MsgBox("" & testDt.Rows.Count)
            completed()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            If actionType = 0 And Me.chkBatchRef.Checked = True Then
                e.Result = generateDetail(LTrim(RTrim(Me.txtbatchref.Text)), CDate(dtePayout.Text), Me.cbPaymentDescription.SelectedValue)

            ElseIf actionType = 0 And Me.chkPIN.Checked = True Then
                myCon.resetTemptbl()
                Dim i As Integer = 0
                Do While i < aryPINS.Count
                    e.Result = generateDetail(myCon.getMemberID(aryPINS(i)), CDate(dtePayout.Text), CDate(Me.dteDate.Text), Me.cbPaymentDescription.SelectedValue)

                    i = i + 1
                Loop

                e.Result = myCon.getPayOutPins

            ElseIf actionType = 1 Then

                e.Result = myMCon.getCSVForUpdate(RTrim(LTrim(txtSearchBatch.Text)))

            End If


        Catch ex As Exception

        End Try

    End Sub

    Private Function generateDetail(ByVal memberID As Integer, ByVal payoutDate As Date, ByVal effectiveDate As Date, ByVal narration As Integer) As DataTable

        Dim mydt As New DataTable

        Try
            mydt = myMCon.getContributionUpload("", payoutDate, narration, memberID, effectiveDate, 2)
        Catch ex As Exception

        End Try

        Return mydt
    End Function


    Private Function generateDetail(ByVal batchref As String, ByVal payoutDate As DateTime, ByVal narration As Integer) As DataTable

        Dim mydt As New DataTable

        Try
            mydt = myMCon.getContributionUpload(batchref, payoutDate, narration, Now.Date, 1)
        Catch ex As Exception

        End Try

        Return mydt
    End Function

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        If Me.chkPIN.Checked = True And Me.txtfile.Text = "" And Me.cbPaymentDescription.Text = "" Or Me.cbPaymentDescription.Text = "" Then
            MsgBox("Please load PIN(s) For Data Generation. Ensure Payout Narration is also Selected", MsgBoxStyle.Information)
            Exit Sub

        ElseIf Me.chkPIN.Checked = True And Me.aryPINS.Count = 0 Or Me.cbPaymentDescription.Text = "" Then
            MsgBox("Please load PIN(s) For Data Generation. Ensure Payout Narration is also Selected", MsgBoxStyle.Information)
            Exit Sub

        ElseIf Me.chkBatchRef.Checked = True And Me.txtbatchref.Text = "" Or Me.cbPaymentDescription.Text = "" Then
            MsgBox("Please Enter the Batch Ref. Ensure Payout Narration is also Selected", MsgBoxStyle.Information)
            Exit Sub

        End If

        actionType = 0
        startDatte = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()
        'Testdowork()

    End Sub

    Private Sub completed()
        Dim dt As New DataTable
        ' dt = e.Result
        dt = myDt



        Dim counter As Integer = 0
        gridContribution.Columns.Clear()
        gridContribution.Rows.Clear()
        If actionType = 0 Then
            gridContribution.ColumnCount = 9
        ElseIf actionType = 1 Then
            gridContribution.ColumnCount = 11
        End If
        gridContribution.AllowUserToAddRows = False

        gridContribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridContribution.Columns(0).HeaderText = "Payout Date"
        gridContribution.Columns(0).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(0).Width = 150

        gridContribution.Columns(1).HeaderText = "Accounting Date Start"
        gridContribution.Columns(1).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(1).Width = 150

        gridContribution.Columns(2).HeaderText = "Accounting Date End"
        gridContribution.Columns(2).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(2).Width = 150

        gridContribution.Columns(3).HeaderText = "Pencom PIN"
        gridContribution.Columns(3).Width = 100
        gridContribution.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(4).HeaderText = "Member ID"
        gridContribution.Columns(4).Width = 150
        gridContribution.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(5).HeaderText = "Payment Value"
        gridContribution.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(5).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(5).Width = 150

        gridContribution.Columns(6).HeaderText = "Narration ID"
        gridContribution.Columns(6).Width = 150
        gridContribution.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


        gridContribution.Columns(7).HeaderText = "Surname"
        gridContribution.Columns(7).Width = 150
        gridContribution.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(8).HeaderText = "Last Name"
        gridContribution.Columns(8).Width = 200
        gridContribution.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


        If actionType = 1 Then

            gridContribution.Columns(9).HeaderText = "Gross"
            gridContribution.Columns(9).Width = 200
            gridContribution.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

            gridContribution.Columns(10).HeaderText = "Lodgment ID"
            gridContribution.Columns(10).Width = 200
            gridContribution.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        ElseIf actionType = 0 Then

        End If




        Do While counter < dt.Rows.Count

            If actionType = 1 Then

                Dim row As Object() = New Object() {dt.Rows(counter).Item("Payoutdate"), dt.Rows(counter).Item("dteAccountingDate"), dt.Rows(counter).Item("dteAccountingDateEnd"), dt.Rows(counter).Item("PIN"), dt.Rows(counter).Item("fkimemberID"), (CDbl(dt.Rows(counter).Item("Unit")) * CDbl(dt.Rows(counter).Item("UnitPrice"))), dt.Rows(counter).Item("DescriptionID"), dt.Rows(counter).Item("Surname"), dt.Rows(counter).Item("FirstName"), dt.Rows(counter).Item("numGross"), dt.Rows(counter).Item("intlodgmentID")}
                gridContribution.Rows.Add(row)

            ElseIf actionType = 0 Then

                If IsDBNull(dt.Rows(counter).Item("UnitPrice")) = True Then
                    MsgBox("No Price For the Date Specified", MsgBoxStyle.Information)
                    Exit Sub
                Else
                End If


                Dim row As Object() = New Object() {dt.Rows(counter).Item("Payoutdate"), dt.Rows(counter).Item("dteAccountingDate"), dt.Rows(counter).Item("dteAccountingDateEnd"), dt.Rows(counter).Item("PIN"), dt.Rows(counter).Item("fkimemberID"), (CDbl(dt.Rows(counter).Item("Unit")) * CDbl(dt.Rows(counter).Item("UnitPrice"))), dt.Rows(counter).Item("DescriptionID"), dt.Rows(counter).Item("Surname"), dt.Rows(counter).Item("FirstName")}
                gridContribution.Rows.Add(row)

            End If





            counter = counter + 1

        Loop


        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 50

        gridContribution.Columns.Add(chk)
        calSelectedItem()

        For Each column As DataGridViewColumn In gridContribution.Columns

            column.SortMode = DataGridViewColumnSortMode.NotSortable

        Next


    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Dim dt As New DataTable
        dt = e.Result
        myDt = dt



        Dim counter As Integer = 0
        gridContribution.Columns.Clear()
        gridContribution.Rows.Clear()
        If actionType = 0 Then
            gridContribution.ColumnCount = 9
        ElseIf actionType = 1 Then
            gridContribution.ColumnCount = 11
        End If
        gridContribution.AllowUserToAddRows = False

        gridContribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridContribution.Columns(0).HeaderText = "Payout Date"
        gridContribution.Columns(0).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(0).Width = 150

        gridContribution.Columns(1).HeaderText = "Accounting Date Start"
        gridContribution.Columns(1).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(1).Width = 150

        gridContribution.Columns(2).HeaderText = "Accounting Date End"
        gridContribution.Columns(2).DefaultCellStyle.Format = "yyyy-MM-dd"
        gridContribution.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(2).Width = 150

        gridContribution.Columns(3).HeaderText = "Pencom PIN"
        gridContribution.Columns(3).Width = 100
        gridContribution.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(4).HeaderText = "Member ID"
        gridContribution.Columns(4).Width = 150
        gridContribution.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(5).HeaderText = "Payment Value"
        gridContribution.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridContribution.Columns(5).DefaultCellStyle.Format = "###,0##.00"
        gridContribution.Columns(5).Width = 150

        gridContribution.Columns(6).HeaderText = "Narration ID"
        gridContribution.Columns(6).Width = 150
        gridContribution.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


        gridContribution.Columns(7).HeaderText = "Surname"
        gridContribution.Columns(7).Width = 150
        gridContribution.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridContribution.Columns(8).HeaderText = "Last Name"
        gridContribution.Columns(8).Width = 200
        gridContribution.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


        If actionType = 1 Then

            gridContribution.Columns(9).HeaderText = "Gross"
            gridContribution.Columns(9).Width = 200
            gridContribution.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

            gridContribution.Columns(10).HeaderText = "Lodgment ID"
            gridContribution.Columns(10).Width = 200
            gridContribution.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        ElseIf actionType = 0 Then

        End If




        Do While counter < dt.Rows.Count

            If actionType = 1 Then

                Dim row As Object() = New Object() {dt.Rows(counter).Item("Payoutdate"), dt.Rows(counter).Item("dteAccountingDate"), dt.Rows(counter).Item("dteAccountingDateEnd"), dt.Rows(counter).Item("PIN"), dt.Rows(counter).Item("fkimemberID"), ((CDbl(dt.Rows(counter).Item("Unit")) + CDbl(dt.Rows(counter).Item("OutFlowUnit"))) * CDbl(dt.Rows(counter).Item("UnitPrice"))), dt.Rows(counter).Item("DescriptionID"), dt.Rows(counter).Item("Surname"), dt.Rows(counter).Item("FirstName"), dt.Rows(counter).Item("numGross"), dt.Rows(counter).Item("intlodgmentID")}
                gridContribution.Rows.Add(row)

            ElseIf actionType = 0 Then

                If IsDBNull(dt.Rows(counter).Item("UnitPrice")) = True Then
                    MsgBox("No Price For the Date Specified", MsgBoxStyle.Information)
                    Exit Sub
                Else
                End If


                Dim row As Object() = New Object() {dt.Rows(counter).Item("Payoutdate"), dt.Rows(counter).Item("dteAccountingDate"), dt.Rows(counter).Item("dteAccountingDateEnd"), dt.Rows(counter).Item("PIN"), dt.Rows(counter).Item("fkimemberID"), ((CDbl(dt.Rows(counter).Item("Unit")) + CDbl(dt.Rows(counter).Item("OutFlowUnit"))) * CDbl(dt.Rows(counter).Item("UnitPrice"))), dt.Rows(counter).Item("DescriptionID"), dt.Rows(counter).Item("Surname"), dt.Rows(counter).Item("FirstName")}
                gridContribution.Rows.Add(row)

            End If





            counter = counter + 1

        Loop


        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 50

        gridContribution.Columns.Add(chk)
        calSelectedItem()

        For Each column As DataGridViewColumn In gridContribution.Columns

            column.SortMode = DataGridViewColumnSortMode.NotSortable

        Next

        ProgressBar1.Value = 100
        Timer1.Stop()

    End Sub

    Private Sub UnTagAll()

        Dim i As Integer = 0
        Do While i < myDt.Rows.Count

            If Me.actionType = 0 Then
                gridContribution.Rows(i).Cells(9).Value = False
            ElseIf actionType = 1 Then
                gridContribution.Rows(i).Cells(11).Value = False
            End If

            i = i + 1
        Loop

        calSelectedItem()

    End Sub

    Private Sub TagAll()
        Dim i As Integer = 0
        Do While i < myDt.Rows.Count

            If Me.actionType = 0 Then
                gridContribution.Rows(i).Cells(9).Value = True
            ElseIf actionType = 1 Then
                gridContribution.Rows(i).Cells(11).Value = True
            End If


            i = i + 1
        Loop

        calSelectedItem()

    End Sub
    Private Sub btnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAll.Click

        TagAll()

    End Sub

    Private Sub btnUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAll.Click

        UnTagAll()

    End Sub

    Private Sub gridContribution_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridContribution.CellClick

        If actionType = 0 Then

            If e.ColumnIndex = 9 Then
                If CBool(Me.gridContribution.Rows(e.RowIndex).Cells(9).Value) = False Then
                    Me.gridContribution.Rows(e.RowIndex).Cells(9).Value = True
                Else
                    Me.gridContribution.Rows(e.RowIndex).Cells(9).Value = False
                End If

                calSelectedItem()
            Else

            End If

        ElseIf actionType = 1 Then

            If e.ColumnIndex = 11 Then
                If CBool(Me.gridContribution.Rows(e.RowIndex).Cells(11).Value) = False Then
                    Me.gridContribution.Rows(e.RowIndex).Cells(11).Value = True
                Else
                    Me.gridContribution.Rows(e.RowIndex).Cells(11).Value = False
                End If

                calSelectedItem()
            Else

            End If

        End If






    End Sub

    Private Sub calSelectedItem()
        Dim i As Integer = 0, selAmount As Double

        Do While i < myDt.Rows.Count

            If actionType = 0 Then

                If CBool(Me.gridContribution.Rows(i).Cells(9).Value) = True Then
                    selAmount = selAmount + CDbl(Me.gridContribution.Rows(i).Cells(5).Value)
                Else

                End If

            ElseIf actionType = 1 Then

                If CBool(Me.gridContribution.Rows(i).Cells(11).Value) = True Then
                    selAmount = selAmount + CDbl(Me.gridContribution.Rows(i).Cells(5).Value)
                Else

                End If

            End If

            i = i + 1

        Loop

        lblAmount.Text = selAmount.ToString("N###,0##.00") & " of " & myDt.Rows.Count & " Records"


    End Sub

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click

        generateCSV()

    End Sub
    Private Sub generateCSV()

        If myDt.Rows.Count = 0 Then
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
                'Dim i As Integer = 0

                'myWriter.Write(myDt.Columns(15).ColumnName & ",")
                'myWriter.Write(myDt.Columns(10).ColumnName & ",")
                'myWriter.Write(myDt.Columns(11).ColumnName & ",")

                'myWriter.Write(myDt.Columns(12).ColumnName & ",")
                'myWriter.Write(myDt.Columns(0).ColumnName & ",")
                'myWriter.Write(myDt.Columns(3).ColumnName & ",")
                'myWriter.Write(myDt.Columns(16).ColumnName & ",")


                'myWriter.Write(myDt.Columns(13).ColumnName & ",")
                'myWriter.Write(myDt.Columns(14).ColumnName)

                'myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < myDt.Rows.Count

                    If CBool(Me.gridContribution.Rows(i).Cells(9).Value) = True Then

                        myWriter.Write(myDt.Rows(i).Item("Payoutdate").ToString().Substring(0, 10).Replace("-", "").Trim & ",")
                        myWriter.Write(myDt.Rows(i).Item("dteAccountingDate").ToString().Substring(0, 10).Replace("-", "").Trim & ",")
                        myWriter.Write(myDt.Rows(i).Item("dteAccountingDateEnd").ToString().Substring(0, 10).Replace("-", "").Trim & ",")
                        myWriter.Write(myDt.Rows(i).Item("PIN").ToString() & ",")
                        myWriter.Write(myDt.Rows(i).Item("fkimemberID").ToString() & ",")
                        myWriter.Write((CDbl(myDt.Rows(i).Item("Unit")) * CDbl(myDt.Rows(i).Item("UnitPrice"))).ToString("###.00") & ",")
                        myWriter.Write(myDt.Rows(i).Item("DescriptionID").ToString() & ",")
                        myWriter.Write(myDt.Rows(i).Item("Surname").ToString() & ",")
                        myWriter.Write(myDt.Rows(i).Item("FirstName").ToString())
                        myWriter.Write(myWriter.NewLine)

                    Else



                    End If

                    i = i + 1

                Loop

                myWriter.Close()


                If MsgBox("Do You Want Save Record Now?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then


                    i = 0
                    Do While i < myDt.Rows.Count

                        If CBool(Me.gridContribution.Rows(i).Cells(9).Value) = True Then

                            myMCon.insertPayout(CDate(myDt.Rows(i).Item("Payoutdate")), CDate(myDt.Rows(i).Item("dteAccountingDate")), CDate(myDt.Rows(i).Item("dteAccountingDateEnd")), myDt.Rows(i).Item("PIN").ToString(), CInt(myDt.Rows(i).Item("fkimemberID")), (CDbl(myDt.Rows(i).Item("Unit")) * CDbl(myDt.Rows(i).Item("UnitPrice"))).ToString("###.00"), CInt(myDt.Rows(i).Item("DescriptionID")), myDt.Rows(i).Item("Surname").ToString(), myDt.Rows(i).Item("FirstName").ToString(), myDt.Rows(i).Item("batchref").ToString(), myDt.Rows(i).Item("intLodgementID").ToString(), myDt.Rows(i).Item("Gross").ToString())

                        Else
                        End If

                        i = i + 1

                    Loop



                Else
                End If




                MsgBox("Record Exported Successfully")

            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If


    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click


        actionType = 1
        startDatte = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()

    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Dim i As Integer = 0

        Do While i < myDt.Rows.Count

            If CBool(Me.gridContribution.Rows(i).Cells(9).Value) = True Then


                If myMCon.isMergered(CInt(myDt.Rows(i).Item("intlodgmentID"))) = True Then

                    myMCon.mergedlodgmentUploadReversal(CInt(myDt.Rows(i).Item("intlodgmentID")), CInt(myDt.Rows(i).Item("numGross")), (myDt.Rows(i).Item("txtbatchref")), CInt((myDt.Rows(i).Item("fkimemberID"))), UName)


                ElseIf myMCon.isMergered(CInt(myDt.Rows(i).Item("intlodgmentID"))) = False Then

                    myMCon.lodgmentUploadReversal(CInt(myDt.Rows(i).Item("intlodgmentID")), CDbl(myDt.Rows(i).Item("numGross")), 0, UName)
                    myMCon.updatePayoutMLUpdate(CInt(myDt.Rows(i).Item("intlodgmentID")), (myDt.Rows(i).Item("txtbatchref")), CInt(myDt.Rows(i).Item("fkimemberID")), UName)

                End If

            Else
            End If

            i = i + 1

        Loop


        MsgBox("Record Updated Successfully", MsgBoxStyle.Information)


    End Sub


    Private Sub btnTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnTagAll.MouseHover
        Me.ToolTip1.SetToolTip(btnTagAll, "Tag All")
    End Sub

    Private Sub btnUnTagAll_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUnTagAll.MouseHover
        Me.ToolTip1.SetToolTip(btnUnTagAll, "UnTag All")
    End Sub

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover

        Me.ToolTip1.SetToolTip(btnSearch, "Search")

    End Sub

    Private Sub btnFind_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFind.MouseHover

        Me.ToolTip1.SetToolTip(btnFind, "Find Payout Batch")

    End Sub

    Private Sub gridContribution_CellMouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles gridContribution.CellMouseDown


       
        If e.Button = Windows.Forms.MouseButtons.Right Then

            gridContribution.ContextMenuStrip = Me.gridcontextMenu

            

        End If




    End Sub


    Private Sub cnmTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmTag.Click
        Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim selCount As Integer = 0
        ' For Each cell In Me.gridContribution.SelectedCells
        For Each row In Me.gridContribution.SelectedRows
            ' MsgBox("" & " " & cell.RowIndex & " " & cell.ColumnIndex)
            If CBool(Me.gridContribution.Rows(row.Index).Cells(9).Value) = False Then
                Me.gridContribution.Rows(row.Index).Cells(9).Value = True
            End If

            calSelectedItem()
            ' selCount = selCount + 1

        Next

    End Sub

    Private Sub gridContribution_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridContribution.CellContentClick

    End Sub

    Private Sub cnmUnTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmUnTag.Click

        Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim selCount As Integer = 0

        For Each row In Me.gridContribution.SelectedRows

            If CBool(Me.gridContribution.Rows(row.Index).Cells(9).Value) = True Then
                Me.gridContribution.Rows(row.Index).Cells(9).Value = False
            End If

            calSelectedItem()


        Next

    End Sub

    Private Sub cnmSelectAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmSelectAll.Click

        If Me.gridContribution.RowCount > 0 Then
            Me.gridContribution.SelectAll()
        Else
        End If


    End Sub

    Private Sub cnmGenerateCSV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmGenerateCSV.Click

        generateCSV()

    End Sub

    Private Sub cnmTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmTagAll.Click

        TagAll()

    End Sub

    Private Sub cnmUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmUnTagAll.Click

        UnTagAll()

    End Sub


    Private Sub lnkLoadFile_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkLoadFile.LinkClicked
        loadFile()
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

        Dim strPIN As String
        aryPINS = myCon.getPINfromfile(strFilePath, fileName)
        strPIN = "("
        i = 0

        Do While i < aryPINS.Count
            If i = aryPINS.Count - 1 Then

                strPIN = strPIN & "'" & myCon.getMemberID(aryPINS(i)).ToString & "'"
            Else
                strPIN = strPIN & "'" & myCon.getMemberID(aryPINS(i)).ToString & "'" & ","
            End If

            i = i + 1
        Loop
        strPIN = strPIN & ")"
        Me.txtfile.Text = fileName
        ' MsgBox("" & strPIN)

    End Sub

    Private Sub chkBatchRef_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkBatchRef.CheckedChanged
        aryPINS.Clear()
        If Me.chkBatchRef.Checked = True Then

            chkPIN.Checked = False
            txtfile.Enabled = False
            lnkLoadFile.Enabled = False
            txtbatchref.Enabled = True
            dteDate.Enabled = False
            Me.txtfile.Text = ""

        Else

        End If

    End Sub

    Private Sub chkPIN_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPIN.CheckedChanged


        If Me.chkPIN.Checked = True Then
            chkPIN.Checked = True
            ' txtfile.Enabled = True
            lnkLoadFile.Enabled = True
            dteDate.Enabled = True
            txtbatchref.Enabled = False
            txtbatchref.Text = ""
            Me.chkBatchRef.Checked = False
        Else

        End If
    End Sub


    Private Sub btnBatchUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBatchUpdate.Click

        Dim batchUpdate As New frmPayoutforUpdate
        batchUpdate.ShowDialog()
        Me.txtSearchBatch.Text = batchUpdate.passRef
        Me.txtSearchBatch.Text = batchUpdate.passRef

        Testdowork()

        'MsgBox("" & batchUpdate.passRef)
    End Sub

    Private Sub btnGenerate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerate.MouseHover
        Me.ToolTip1.SetToolTip(btnGenerate, "Generate CSV")
    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update Batch on ML")
    End Sub

    Private Sub btnBatchUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBatchUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnBatchUpdate, "Update Multiple Batches on ML")

    End Sub
End Class

