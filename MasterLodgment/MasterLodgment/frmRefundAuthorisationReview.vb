Imports System.IO
Public Class frmRefundAuthorisationReview
    Public cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
    Public cont_string_midas As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
    Dim dts As New DataTable
    Dim aryRowID As New ArrayList, aryRowLodgmentID As New ArrayList
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim strFilePath As String
    Dim uploads As New List(Of RefundUpload)
    Dim csvRows As New List(Of CSVRows)
    Dim refundSource As Integer = 0
    Private Sub frmRefundAuthorisationReview_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub findRecords()

        Dim iCount As Integer = 0
        Dim str As String = ""

        If txtLodgmentID.Lines.Length > 1 Then

            Do While iCount < txtLodgmentID.Lines.Length
                If iCount = 0 Then
                    str = Me.txtLodgmentID.Lines(iCount) & ","
                ElseIf iCount < txtLodgmentID.Lines.Length - 1 Then
                    str = str & Me.txtLodgmentID.Lines(iCount) & ","
                ElseIf iCount = txtLodgmentID.Lines.Length - 1 Then
                    str = str & Me.txtLodgmentID.Lines(iCount)
                End If
                iCount = iCount + 1
            Loop


        ElseIf txtLodgmentID.Lines.Length = 1 Then

            str = Me.txtLodgmentID.Lines(0)

        End If


        getRows(str.Replace("'", ""))


    End Sub
    Private Sub findRecords(ByVal surname As String)

        Dim iCount As Integer = 0
        Dim str As String = ""

        'Do While iCount < txtLodgmentID.Lines.Length

        '    If iCount = 0 Then
        '        str = Me.txtLodgmentID.Lines(iCount) & ","
        '    ElseIf iCount < txtLodgmentID.Lines.Length - 1 Then
        '        str = str & Me.txtLodgmentID.Lines(iCount) & ","
        '    ElseIf iCount = txtLodgmentID.Lines.Length - 1 Then
        '        str = str & Me.txtLodgmentID.Lines(iCount)
        '    End If

        '    iCount = iCount + 1

        'Loop

        If txtLodgmentID.Lines.Length > 1 Then

            Do While iCount < txtLodgmentID.Lines.Length
                If iCount = 0 Then
                    str = Me.txtLodgmentID.Lines(iCount) & ","
                ElseIf iCount < txtLodgmentID.Lines.Length - 1 Then
                    str = str & Me.txtLodgmentID.Lines(iCount) & ","
                ElseIf iCount = txtLodgmentID.Lines.Length - 1 Then
                    str = str & Me.txtLodgmentID.Lines(iCount)
                End If
                iCount = iCount + 1
            Loop


        ElseIf txtLodgmentID.Lines.Length = 1 Then

            str = Me.txtLodgmentID.Lines(0)

        End If


        getRows(str.Replace("'", ""), surname)


    End Sub

    Private Sub getRows(ByVal str As String, ByVal surname As String)
        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection
        Dim empName As String = "%" & surname & "%"
        Try
            conn.ConnectionString = cont_string_midas
            conn.Open()
            command.Connection = conn
            command.CommandText = "select top 1000  pkiCSVRowID,intLodgmentID,txtEmployerCode,txtEmployerName,txtEmployeeName,txRSAPin, numTotalContribution,(select employer_code from moneybook_fund..contributioncontrol where id_journaldetail = intLodgmentID) as ClientID, (select balance from moneybook_fund..contributioncontrol where id_journaldetail = intLodgmentID) as Lodgment from tblcsvrows where dteCSVRowsExported is null and intLodgmentID in (" & str & ") and txtEmployeeName like '" & empName & "' "
            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "CSVRows")
            dtUser = dsUser.Tables("CSVRows")
            dts = dtUser

            generateData(dts)
            conn.Close()
        Catch ex As Exception
        Finally
            conn = Nothing
            dtUser = Nothing
            daUser = Nothing
        End Try
    End Sub
Private Sub getRows(ByVal str As String)

        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection
        Try
            conn.ConnectionString = cont_string_midas
            conn.Open()
            command.Connection = conn

            command.CommandText = "select pkiCSVRowID,intLodgmentID,txtEmployerCode,txtEmployerName,txtEmployeeName,txRSAPin, numTotalContribution,(select employer_code from moneybook_fund..contributioncontrol where id_journaldetail = intLodgmentID) as ClientID, (select balance from moneybook_fund..contributioncontrol where id_journaldetail = intLodgmentID) as Lodgment from tblcsvrows where dteCSVRowsExported is null and intLodgmentID in (" & str & ")"



            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "CSVRows")
            dtUser = dsUser.Tables("CSVRows")
            dts = dtUser

            generateData(dts)
            conn.Close()
        Catch ex As Exception
        Finally
            conn = Nothing
            dtUser = Nothing
            daUser = Nothing
        End Try
    End Sub

    Private Function getRows(ByVal lodgmentID As String, ByVal accountingDate As Date, ByVal pin As String, ByVal accountingDateEnd As Date) As CSVRows

        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection
        Dim csvrow As New CSVRows
        Try
            conn.ConnectionString = cont_string_midas
            conn.Open()
            command.Connection = conn

'msgbox"" & Format(accountingDate, "M/d/yyyy"))

'MsgBox("" & Format(accountingDate, "YYYY/MM/DD"))



command.CommandText = "select pkiCSVRowID,intLodgmentID,txtEmployerCode,txtEmployerName,txtEmployeeName,txRSAPin, numTotalContribution,(select employer_code from moneybook_fund..contributioncontrol where id_journaldetail = intLodgmentID) as ClientID, (select balance from moneybook_fund..contributioncontrol where id_journaldetail = intLodgmentID) as Lodgment from tblcsvrows where dteCSVRowsExported is null and intLodgmentID = '" & lodgmentID & "' and dteAccountingDate ='" & DateTime.Parse(accountingDate).ToString("yyyy-MM-dd") & "' and txRSAPin = '" & pin & "' and isnull(dteAccountingDateend,dteAccountingDate) = '" & DateTime.Parse(accountingDateEnd).ToString("yyyy-MM-dd") & "'"




            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "CSVRows")
            dtUser = dsUser.Tables("CSVRows")
            conn.Close()

            If dtUser.Rows.Count > 0 Then

            csvrow.CSVRowID = dtUser.Rows(0).Item("pkiCSVRowID")
            csvrow.LodgmentID = dtUser.Rows(0).Item("intLodgmentID")
            csvrow.RSAPin = dtUser.Rows(0).Item("txRSAPin")
            csvrow.RSAPin = dtUser.Rows(0).Item("txRSAPin")
            csvrow.EmployerCode = dtUser.Rows(0).Item("txtEmployerCode")
            csvrow.EmployerName = dtUser.Rows(0).Item("txtEmployerName")
            csvrow.EmployeeName = dtUser.Rows(0).Item("txtEmployeeName")
            csvrow.TotalContribution = dtUser.Rows(0).Item("numTotalContribution")
            csvrow.ClientID = dtUser.Rows(0).Item("ClientID")
            csvrow.Balance = dtUser.Rows(0).Item("Lodgment")
            Else

            End If
            Return csvrow
        Catch ex As Exception
        Finally
            conn = Nothing
            dtUser = Nothing
            daUser = Nothing
        End Try
    End Function

Private Sub generateData(ByVal csvrows As List(Of CSVRows))

        Dim counter As Integer = 0

        gridCSVRows.Columns.Clear()
        gridCSVRows.Rows.Clear()
        gridCSVRows.ColumnCount = 9
        gridCSVRows.AllowUserToAddRows = False
        gridCSVRows.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridCSVRows.Columns(0).HeaderText = "RowID"
        gridCSVRows.Columns(0).Width = 100

        gridCSVRows.Columns(1).HeaderText = "Lodgment ID"
        gridCSVRows.Columns(1).Width = 200

        gridCSVRows.Columns(2).HeaderText = "Employer Code"
        gridCSVRows.Columns(2).Width = 150
        gridCSVRows.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(3).HeaderText = "Employer Name"
        gridCSVRows.Columns(3).Width = 150
        gridCSVRows.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(4).HeaderText = "Employee Name"
        gridCSVRows.Columns(4).Width = 150
        gridCSVRows.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(5).HeaderText = "RSA Pin"
        gridCSVRows.Columns(5).Width = 150
        gridCSVRows.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(6).HeaderText = "Total Contribution"
        gridCSVRows.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridCSVRows.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        gridCSVRows.Columns(6).Width = 150

        gridCSVRows.Columns(7).HeaderText = "ClientID"
        gridCSVRows.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridCSVRows.Columns(7).Width = 100

        gridCSVRows.Columns(8).HeaderText = "Total Lodgment"
        gridCSVRows.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridCSVRows.Columns(8).DefaultCellStyle.Format = "###,0##.00"
        gridCSVRows.Columns(8).Width = 150


        Do While counter < csvrows.Count

            Dim row As Object() = New Object() {csvrows(counter).CSVRowID, csvrows(counter).LodgmentID, csvrows(counter).EmployerCode, csvrows(counter).EmployerName, csvrows(counter).EmployeeName, csvrows(counter).RSAPin, csvrows(counter).TotalContribution, csvrows(counter).ClientID, csvrows(counter).Balance}

            gridCSVRows.Rows.Add(row)


            counter = counter + 1

        Loop


        Dim lnk2 As New DataGridViewCheckBoxColumn
        lnk2.FalseValue = 0
        lnk2.HeaderText = "Select"
        lnk2.Selected = False
        lnk2.Visible = True

        gridCSVRows.Columns.Add(lnk2)
        gridCSVRows.ClearSelection()
        Me.lblRowCount.Text = "Total Row Count is : " & csvrows.Count

    End Sub

    Private Sub generateData(ByVal dt As DataTable)

        Dim counter As Integer = 0

        gridCSVRows.Columns.Clear()
        gridCSVRows.Rows.Clear()
        gridCSVRows.ColumnCount = 9
        gridCSVRows.AllowUserToAddRows = False
        gridCSVRows.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridCSVRows.Columns(0).HeaderText = "RowID"
        gridCSVRows.Columns(0).Width = 100

        gridCSVRows.Columns(1).HeaderText = "Lodgment ID"
        gridCSVRows.Columns(1).Width = 200

        gridCSVRows.Columns(2).HeaderText = "Employer Code"
        gridCSVRows.Columns(2).Width = 150
        gridCSVRows.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(3).HeaderText = "Employer Name"
        gridCSVRows.Columns(3).Width = 150
        gridCSVRows.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(4).HeaderText = "Employee Name"
        gridCSVRows.Columns(4).Width = 150
        gridCSVRows.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(5).HeaderText = "RSA Pin"
        gridCSVRows.Columns(5).Width = 150
        gridCSVRows.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridCSVRows.Columns(6).HeaderText = "Total Contribution"
        gridCSVRows.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridCSVRows.Columns(6).DefaultCellStyle.Format = "###,0##.00"
        gridCSVRows.Columns(6).Width = 150

        gridCSVRows.Columns(7).HeaderText = "ClientID"
        gridCSVRows.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridCSVRows.Columns(7).Width = 100

        gridCSVRows.Columns(8).HeaderText = "Total Lodgment"
        gridCSVRows.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridCSVRows.Columns(8).DefaultCellStyle.Format = "###,0##.00"
        gridCSVRows.Columns(8).Width = 150

        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("pkiCSVRowID"), dt.Rows(counter).Item("intLodgmentID"), dt.Rows(counter).Item("txtEmployerCode"), dt.Rows(counter).Item("txtEmployerName"), dt.Rows(counter).Item("txtEmployeeName"), dt.Rows(counter).Item("txRSAPin"), dt.Rows(counter).Item("numTotalContribution"), dt.Rows(counter).Item("ClientID"), dt.Rows(counter).Item("Lodgment")}

            gridCSVRows.Rows.Add(row)
            counter = counter + 1

        Loop


        Dim lnk2 As New DataGridViewCheckBoxColumn
        lnk2.FalseValue = 0
        lnk2.HeaderText = "Select"
        lnk2.Selected = False
        lnk2.Visible = True

        gridCSVRows.Columns.Add(lnk2)
        gridCSVRows.ClearSelection()
        Me.lblRowCount.Text = "Total Row Count is : " & dt.Rows.Count

    End Sub

    Private Sub UnTagAll()

        Dim i As Integer = 0

        If refundSource = 2 Then

            If IsNothing(csvRows) = False Then

                    Do While i < csvRows.Count
                        gridCSVRows.Rows(i).Cells(9).Value = False
                        i = i + 1
                    Loop

            End If
        ElseIf refundSource <> 2 Then

            Do While i < dts.Rows.Count
                        gridCSVRows.Rows(i).Cells(9).Value = False
                        i = i + 1
            Loop

        End If

    





'        Do While i < dts.Rows.Count

            '  If Me.actionType = 0 Then

 '           gridCSVRows.Rows(i).Cells(9).Value = False

            'ElseIf actionType = 1 Then
            'gridCSVRows.Rows(i).Cells(11).Value = False
            'End If

  '          i = i + 1
   '     Loop

        'calSelectedItem()

    End Sub

    Private Sub TagAll()

        Dim i As Integer = 0

        If refundSource = 2 Then

            If IsNothing(csvRows) = False Then

                    Do While i < csvRows.Count
                        gridCSVRows.Rows(i).Cells(9).Value = True
                        i = i + 1
                    Loop

            End If
        ElseIf refundSource <> 2 Then

            Do While i < dts.Rows.Count
                        gridCSVRows.Rows(i).Cells(9).Value = True
                        i = i + 1
            Loop

        End If

       
        'calSelectedItem()

    End Sub

    Private Sub btnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAll.Click
        TagAll()

    End Sub

    Private Sub btnUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAll.Click
        UnTagAll()

    End Sub

    Private Sub cmdPEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPEdit.Click

        getSelectedDetailItem()

    End Sub


    Private Sub getSelectedDetailItem()
        Dim i As Integer = 0
        Dim aryLodgmentID As New ArrayList
        aryRowID.Clear()
        aryRowLodgmentID.Clear()
        aryLodgmentID.Clear()


        'Do While i < dts.Rows.Count
        Do While i < gridCSVRows.Rows.Count


            If CBool(Me.gridCSVRows.Rows(i).Cells(9).Value) = True Then

                aryRowID.Add(Me.gridCSVRows.Rows(i).Cells(0).Value)
                aryRowLodgmentID.Add(Me.gridCSVRows.Rows(i).Cells(1).Value)

                If aryLodgmentID.Contains(Me.gridCSVRows.Rows(i).Cells(1).Value) Then

                Else
                    aryLodgmentID.Add(Me.gridCSVRows.Rows(i).Cells(1).Value)
                End If


            Else
            End If


            i = i + 1

        Loop

        MsgBox(aryLodgmentID.Count & " Lodgment(s) Selected :")


        Dim iCount As Integer = 0
        Dim str As String = ""

If aryLodgmentID.Count > 0 Then

        Do While iCount < aryRowID.Count

            If iCount = 0 And aryRowID.Count = 1 Then
                str = aryRowID(iCount)
            ElseIf iCount = 0 And aryRowID.Count > 1 Then
                str = aryRowID(iCount) & ","
            ElseIf iCount < aryRowID.Count - 1 Then
                str = str & aryRowID(iCount) & ","
            ElseIf iCount = aryRowID.Count - 1 Then
                str = str & aryRowID(iCount)
            End If

            iCount = iCount + 1

        Loop

        ' MsgBox("" & str)
        generateSummary(str)

    Else
    gridLodgmentSummary.Rows.Clear()

End If
        



    End Sub
Private Sub PostApplication()

        Dim i As Integer = 0, refundedRows As Integer = 0
        Dim refundSummary As New ArrayList ', aryLodgmentID As New ArrayList
        'Dim rSummary As New List(Of RefundCls)
        'Dim aryObject As New ArrayList

        refundSummary.Clear()
        'aryLodgmentID.Clear()

        Do While i < gridCSVRows.Rows.Count



If gridCSVRows.Rows(i).Cells(9).Value = True Then

                    Dim RefundDate As Date, lodgmentID As Integer, ClientID As Integer, refundAmount As Double, Reasons As String = "", ParticipantNo As Integer, OriginDept As String = "", ReqOfficer As String = "", ICOfficer As String = "", Comments As String = "", balance As Double = 0, rpin As String, rowID As Integer

                    RefundDate = Now.Date
                    ''''''''''''''''old script''''''''''''''''''''''''''''''''''''''
                    'lodgmentID = CInt(Me.gridLodgmentSummary.Rows(i).Cells(0).Value)
                    'ClientID = Me.gridLodgmentSummary.Rows(i).Cells(1).Value
                    'balance = CDbl(gridLodgmentSummary.Rows(i).Cells(2).Value)
                    'refundAmount = CDbl(Me.gridLodgmentSummary.Rows(i).Cells(3).Value)
                    ''''''''''''''''old script''''''''''''''''''''''''''''''''''''''
                    rowID = Me.gridCSVRows.Rows(i).Cells(0).Value
                    rpin = Me.gridCSVRows.Rows(i).Cells(5).Value
                    lodgmentID = Me.gridCSVRows.Rows(i).Cells(1).Value
                    ClientID = Me.gridCSVRows.Rows(i).Cells(7).Value
                    refundAmount = CDbl(Me.gridCSVRows.Rows(i).Cells(6).Value)
                    balance = CDbl(Me.gridCSVRows.Rows(i).Cells(8).Value)

                    'Reasons = txtRefundComment
                    'ParticipantNo = 0
                    'OriginDept = UDept
                    'ReqOfficer = UName
                    'ICOfficer = UName
                    'Comments = txtRefundComment

                    If IsNothing(uploads) = False Then
                    Dim j As Integer = 0
                    Dim upl As New RefundUpload
                        Do While j < uploads.Count
                            upl = uploads(j)
                            If upl.lodgmentID = lodgmentID And upl.PIN = rpin Then
                                Reasons = upl.refundReason
                                ICOfficer = upl.internalControlOfficer
                                OriginDept = upl.requestingDepartment
                                ReqOfficer = upl.requestingOfficer
                                Comments = upl.comment

                            End If
                            j = j + 1
                        Loop

                    End If

                    frmRefundform2.insertData(RefundDate, lodgmentID, ClientID, refundAmount, Reasons, ParticipantNo, OriginDept, ReqOfficer, ICOfficer, Comments, balance, rowID)

refundedRows = refundedRows + 1

Else

End If





            i = i + 1

        Loop
        'UnTagAll()
        'findRecords()
        MsgBox("Total of " & refundedRows & "Records were Refunded", MsgBoxStyle.Information)
        gridLodgmentSummary.Rows.Clear()
        gridCSVRows.Rows.Clear()
        Me.lblRowCount.Text = "."
        'MsgBox("Refund Application Posted Successfully !!!")





    End Sub

    Private Sub PostApplication(ByVal refundComment As String)

        Dim i As Integer = 0
        Dim refundSummary As New ArrayList ', aryLodgmentID As New ArrayList
        'Dim rSummary As New List(Of RefundCls)
        'Dim aryObject As New ArrayList

        refundSummary.Clear()
        'aryLodgmentID.Clear()

        Do While i < gridLodgmentSummary.RowCount

            Dim RefundDate As Date, lodgmentID As Integer, ClientID As Integer, refundAmount As Double, Reasons As String = "", ParticipantNo As Integer, OriginDept As String = "", ReqOfficer As String = "", ICOfficer As String = "", Comments As String = "", balance As Double = 0, rpin As String, rowID As Integer

            RefundDate = Now.Date
            ''''''''''''''''old script''''''''''''''''''''''''''''''''''''''
           ' rowID = Me.gridCSVRows.Rows(i).Cells(0).Value
            lodgmentID = CInt(Me.gridLodgmentSummary.Rows(i).Cells(0).Value)
            ClientID = Me.gridLodgmentSummary.Rows(i).Cells(1).Value
            balance = CDbl(gridLodgmentSummary.Rows(i).Cells(2).Value)
            refundAmount = CDbl(Me.gridLodgmentSummary.Rows(i).Cells(3).Value)
            ''''''''''''''''old script''''''''''''''''''''''''''''''''''''''

            Reasons = refundComment
            ParticipantNo = 0
            OriginDept = UDept
            ReqOfficer = UName
            ICOfficer = UName
            Comments = refundComment

            frmRefundform2.insertData(RefundDate, lodgmentID, ClientID, refundAmount, Reasons, ParticipantNo, OriginDept, ReqOfficer, ICOfficer, Comments, balance, -1)



            i = i + 1

        Loop
        UnTagAll()
        findRecords()
        gridLodgmentSummary.RowCount = 0
        MsgBox("Refund Application Posted Successfully !!!")
        Me.lblRowCount.Text = "."



    End Sub

    Private Sub generateSummary(ByVal str As String)

        Dim counter As Integer = 0

        gridLodgmentSummary.Columns.Clear()
        gridLodgmentSummary.Rows.Clear()
        gridLodgmentSummary.ColumnCount = 4
        gridLodgmentSummary.AllowUserToAddRows = False
        gridLodgmentSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridLodgmentSummary.Columns(0).HeaderText = "Lodgment ID"
        gridLodgmentSummary.Columns(0).Width = 100

        gridLodgmentSummary.Columns(1).HeaderText = "Client ID"
        gridLodgmentSummary.Columns(1).Width = 200

        gridLodgmentSummary.Columns(2).HeaderText = "Total Lodgment"
        gridLodgmentSummary.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridLodgmentSummary.Columns(2).DefaultCellStyle.Format = "###,0##.00"
        gridLodgmentSummary.Columns(2).Width = 150

        gridLodgmentSummary.Columns(3).HeaderText = "Amount To Refund"
        gridLodgmentSummary.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridLodgmentSummary.Columns(3).DefaultCellStyle.Format = "###,0##.00"
        gridLodgmentSummary.Columns(3).Width = 150

        'gridLodgmentSummary.Columns(4).HeaderText = "Reasons"
        'gridLodgmentSummary.Columns(4).Width = 150
        'gridLodgmentSummary.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft



        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection


        conn.ConnectionString = cont_string_midas
        conn.Open()
        command.Connection = conn

        command.CommandText = "select intLodgmentID,(select employer_code from moneybook_fund.dbo.contributioncontrol where id_journaldetail = intLodgmentID) [ClientID],(select balance from moneybook_fund.dbo.contributioncontrol where id_journaldetail = intLodgmentID) [Lodgment],sum(numTotalContribution) [Contribution To Refund] from tblcsvrows a, moneybook_fund.dbo.contributioncontrol b where pkiCSVRowID in (" & str & ") and intLodgmentID = id_journaldetail group by intLodgmentID"

        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "CSVRows")
        dtUser = dsUser.Tables("CSVRows")

        'gridCSVRows.DataSource = dtUser
        'generateData(dts)
        conn.Close()



        Do While counter < dtUser.Rows.Count

            Dim row As Object() = New Object() {dtUser.Rows(counter).Item("intLodgmentID"), dtUser.Rows(counter).Item("ClientID"), dtUser.Rows(counter).Item("Lodgment"), dtUser.Rows(counter).Item("Contribution To Refund")}

            gridLodgmentSummary.Rows.Add(row)

            counter = counter + 1

        Loop


        'Dim lnk2 As New DataGridViewCheckBoxColumn
        'lnk2.FalseValue = 0
        'lnk2.HeaderText = "Select"
        'lnk2.Selected = False
        'lnk2.Visible = True

        'gridLodgmentSummary.Columns.Add(lnk2)
        gridLodgmentSummary.ClearSelection()




    End Sub


    Private Sub btnPostApplication_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPostApplication.Click

        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection, i As Integer = 0
        Dim txtRefundComment As String = ""



        aryRowID.TrimToSize()
        aryRowLodgmentID.TrimToSize()

            If Me.gridLodgmentSummary.Rows.Count = 0 And refundSource <> 2 Then
            MsgBox("There is no refund data to post", MsgBoxStyle.Information)
                Exit Sub
            ElseIf refundSource <> 2 And Me.gridCSVRows.Rows.Count = 0 Then
            MsgBox("There is no refund data to post", MsgBoxStyle.Information)
                Exit Sub
                ElseIf refundSource = 0 Then
            MsgBox("There is no refund data to post", MsgBoxStyle.Information)
            End If

        If MsgBox("Are You Sure You Want to Refund Select Row(s)", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            If refundSource <> 2 Then

                        txtRefundComment = InputBox("Please Enter Reason For the Refund...", "Lodgment Refund")
                        If txtRefundComment = "" Then
                            Exit Sub
                        ElseIf txtRefundComment <> "" Then
                        End If

                Else

            End If


            Try

                'old  implementation''''
                'conn.ConnectionString = cont_string
                'conn.Open()
                'command.Connection = conn


                'Do While i < gridCSVRows.Rows.Count
                '    If CBool(Me.gridCSVRows.Rows(i).Cells(9).Value) = True Then

                '    command.CommandText = "insert into tmpRefundDetails (fkiRowID,intLodgmentID) values ('" & CInt(gridCSVRows.Rows(i).Cells(0).Value) & "','" & CInt(gridCSVRows.Rows(i).Cells(1).Value) & "')"
                '    command.CommandType = CommandType.Text
                '    command.ExecuteNonQuery()

                '        Else
                '    End If
                'i = i + 1
                'Loop

                'conn.Close()

                If refundSource <> 2 Then


                conn.ConnectionString = cont_string
                conn.Open()
                command.Connection = conn


                Do While i < gridCSVRows.Rows.Count
                    If CBool(Me.gridCSVRows.Rows(i).Cells(9).Value) = True Then

                    command.CommandText = "insert into tmpRefundDetails (fkiRowID,intLodgmentID) values ('" & CInt(gridCSVRows.Rows(i).Cells(0).Value) & "','" & CInt(gridCSVRows.Rows(i).Cells(1).Value) & "')"
                    command.CommandType = CommandType.Text
                    command.ExecuteNonQuery()

                        Else
                    End If
                i = i + 1
                Loop



                    PostApplication(UCase(txtRefundComment))
                    ElseIf refundSource = 2 Then

                 PostApplication()

                End If

                'PostApplication(UCase(txtRefundComment))
              '  PostApplication()
                'MsgBox("Successful ! " & aryRowID.Count & " Record(s) Inserted ", MsgBoxStyle.Information)
            Catch ex As Exception
                MsgBox("" & ex.Message)
            End Try




        Else

            Exit Sub

        End If






    End Sub



    Private Sub txtPView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPView.Click

        Dim i As New frmRefundform2
        i.ShowDialog()

    End Sub

    Private Sub txtLodgmentID_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub



    Private Sub btnFindSurname_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFindSurname.Click
        refundSource = 3
        If Me.txtLodgmentID.Lines.Length = 0 Then
            MsgBox("Lodgment ID(s) Are Required For the Refund Process", MsgBoxStyle.Information)
            Exit Sub
        ElseIf Me.txtLodgmentID.Lines.Length = 0 And Me.txtSurname.Text = "" Then
            MsgBox("Please Enter The Surname To Filter Record With", MsgBoxStyle.Information)
            Exit Sub
        Else
            findRecords(txtSurname.Text)
        End If

    End Sub

    Private Sub btnClearSurname_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearSurname.Click
        Me.txtSurname.Text = ""
    End Sub





Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click
csvRows.Clear()
        refundSource = 1
        If Me.txtLodgmentID.Lines.Length = 0 Then
            MsgBox("Lodgment ID(s) Are Required For the Refund Process")
            Exit Sub
        ElseIf Me.txtLodgmentID.Lines.Length > 0 Then
            findRecords()
        End If


End Sub


Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtLodgmentID.Clear()
End Sub

Private Sub btnUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpload.Click
refundSource = 2
uploads = New List(Of RefundUpload)
strFilePath = ""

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

        txtfilename.Text = lstfileName.Item(0)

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

        getPINs(strFilePath, fileName)


End Sub


Private Sub getPINs(ByVal path As String, ByVal myfile As String) 'As ArrayList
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

                If strline.Length < 10 Then
                    MsgBox("Numbers of Columns is less than Expected", MsgBoxStyle.Information)
                    Exit Sub
                Else
                End If

                num_cols = UBound(strline)
                Dim streamArrayList As ArrayList = New ArrayList(strlines)
                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.


                loopStream(streamArrayList)

            End If

        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)
            Finally
            GC.Collect()


        End Try

    End Sub

Private Sub loopStream(ByVal dataArray As ArrayList)
csvRows.Clear()

        Dim x As Integer = 0
        Dim strline() As String

        Try

uploads.Clear()
            Do While x < dataArray.Count

                strline = dataArray(x).ToString.Split(",")
                Dim upload As New RefundUpload

                upload.lodgmentID = CInt(LTrim(RTrim(strline(1)).ToString))
                upload.refundAmount = CDbl(LTrim(RTrim(strline(2)).ToString))
                upload.refundReason = LTrim(RTrim(strline(3)).ToString)
                upload.accountingPeriod = CDate(LTrim(RTrim(strline(4))))
                upload.PIN = LTrim(RTrim(strline(5)).ToString)

                upload.requestingDepartment = LTrim(RTrim(strline(6)).ToString)
                upload.requestingOfficer = LTrim(RTrim(strline(7)).ToString)
                upload.internalControlOfficer = LTrim(RTrim(strline(8)).ToString)
                upload.comment = LTrim(RTrim(strline(9)).ToString)
                upload.accountingPeriodEnd = LTrim(RTrim(strline(10)).ToString)
                uploads.Add(upload)

If IsNothing(Me.getRows(LTrim(RTrim(strline(1)).ToString), CDate(LTrim(RTrim(strline(4)))), LTrim(RTrim(strline(5)).ToString), CDate(LTrim(RTrim(strline(10)))))) = False And Me.getRows(LTrim(RTrim(strline(1)).ToString), CDate(LTrim(RTrim(strline(4)))), LTrim(RTrim(strline(5)).ToString), CDate(LTrim(RTrim(strline(10))))).CSVRowID <> 0 Then

    csvRows.Add(Me.getRows(LTrim(RTrim(strline(1)).ToString), CDate(LTrim(RTrim(strline(4)))), LTrim(RTrim(strline(5)).ToString), CDate(LTrim(RTrim(strline(10))))))

End If


                dataArray.RemoveAt(x)
                dataArray.TrimToSize()

            Loop

        '    MsgBox(tDone.ToString & " Lodgments ID Uploaded Successfully", MsgBoxStyle.Information)
generateData(csvRows)
            'csvRows.Clear()
        Catch ex As Exception
            MsgBox("Error ! : " & ex.Message)

           ' errorMsg("", ex, dataArray, x)

        End Try

    End Sub


Private Sub gridCSVRows_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles gridCSVRows.CellContentClick

End Sub
End Class