Public Class frmPayoutforUpdate
    Dim mymcon As New General
    Dim myCon As New General
    Dim dt As New DataTable
    Public passRef As String

    Private Sub frmPayoutforUpdate_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        mymcon.CloseMConnection()
        myCon.CloseConnection()
    End Sub
    Private Sub frmPayoutforUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        myCon.initialPDBConnection()
        myMCon.initialDBConnection()
        chkTop.Checked = True
        populateEntry()

    End Sub

    Private Sub populateEntry()

        Dim gn As New General


        If Me.chkTop.Checked = True Then
            dt = gn.getBatchForUpdate(0)
        ElseIf Me.chkAll.Checked = True Then
            dt = gn.getBatchForUpdate(1)
        End If
        ' MsgBox("Record Count is :" & dt.Rows.Count)


        Dim counter As Integer = 0

        gridUpload.Columns.Clear()
        gridUpload.Rows.Clear()
        gridUpload.ColumnCount = 3
        gridUpload.AllowUserToAddRows = False

        gridUpload.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridUpload.Columns(0).HeaderText = "Batch Ref"
        gridUpload.Columns(0).Width = 150
        gridUpload.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft


        gridUpload.Columns(1).HeaderText = "Lodgment ID"
        gridUpload.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft
        gridUpload.Columns(1).Width = 150


        gridUpload.Columns(2).HeaderText = "Amount"
        gridUpload.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
        gridUpload.Columns(2).DefaultCellStyle.Format = "###,0##.00"
        gridUpload.Columns(2).Width = 150


        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("txtbatchref"), dt.Rows(counter).Item("intlodgmentid"), dt.Rows(counter).Item("numGross")}
            gridUpload.Rows.Add(row)
            counter = counter + 1

        Loop


        Dim chk As New DataGridViewCheckBoxColumn
        chk.FalseValue = 0
        chk.HeaderText = "Select"
        chk.Selected = False
        chk.Visible = True
        chk.Width = 50

        gridUpload.Columns.Add(chk)

        For Each column As DataGridViewColumn In gridUpload.Columns

            column.SortMode = DataGridViewColumnSortMode.NotSortable

        Next

    End Sub

    Private Sub chkTop_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTop.CheckedChanged

        If Me.chkTop.Checked = True Then
            Me.chkAll.Checked = False
            populateEntry()
        Else
        End If

    End Sub

    Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
        If Me.chkAll.Checked = True Then
            Me.chkTop.Checked = False
            populateEntry()
        Else
        End If
    End Sub

    Private Sub cnmSelectAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmSelectAll.Click

        If Me.gridUpload.RowCount > 0 Then
            Me.gridUpload.SelectAll()
        Else
        End If

    End Sub

    Private Sub cnmTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmTag.Click

        Dim row As DataGridViewRow
        Dim selCount As Integer = 0

        For Each row In Me.gridUpload.SelectedRows

            If CBool(Me.gridUpload.Rows(row.Index).Cells(3).Value) = False Then
                Me.gridUpload.Rows(row.Index).Cells(3).Value = True
            End If

            calSelectedItem()
        Next

    End Sub

    Private Sub calSelectedItem()
        Dim i As Integer = 0, selAmount As Double

        Do While i < dt.Rows.Count

            If CBool(Me.gridUpload.Rows(i).Cells(3).Value) = True Then
                selAmount = selAmount + CDbl(Me.gridUpload.Rows(i).Cells(2).Value)
            Else
            End If
            i = i + 1

        Loop

        lblAmount.Text = selAmount.ToString("N###,0##.00") & " of " & dt.Rows.Count & " Records"
    End Sub
    Private Sub TagAll()
        Dim i As Integer = 0
        Do While i < dt.Rows.Count

            gridUpload.Rows(i).Cells(3).Value = True            
            i = i + 1

        Loop
        calSelectedItem()

    End Sub
    Private Sub UnTagAll()
        Dim i As Integer = 0
        Do While i < dt.Rows.Count

            gridUpload.Rows(i).Cells(3).Value = False
            i = i + 1

        Loop
        calSelectedItem()

    End Sub
    Private Sub cnmUnTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmUnTag.Click

        Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim selCount As Integer = 0

        For Each row In Me.gridUpload.SelectedRows

            If CBool(Me.gridUpload.Rows(row.Index).Cells(3).Value) = True Then
                Me.gridUpload.Rows(row.Index).Cells(3).Value = False
            End If

            calSelectedItem()

        Next

    End Sub

    Private Sub cnmTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmTagAll.Click
        TagAll()
    End Sub

    Private Sub cnmUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cnmUnTagAll.Click
        UnTagAll()
    End Sub

    Private Sub Update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Dim i As Integer = 0

        Do While i < dt.Rows.Count

            If CBool(Me.gridUpload.Rows(i).Cells(3).Value) = True Then


                If mymcon.isMergered(CInt(dt.Rows(i).Item("intlodgmentID"))) = True Then

                    mymcon.mergedlodgmentUploadReversal(CInt(dt.Rows(i).Item("intlodgmentid")), CInt(dt.Rows(i).Item("numGross")), (dt.Rows(i).Item("txtbatchref")), CInt((dt.Rows(i).Item("intMemberID"))), UName)
                    mymcon.updatePayoutMLUpdate(CInt(dt.Rows(i).Item("intlodgmentID")), (dt.Rows(i).Item("txtbatchref")), CInt(dt.Rows(i).Item("fkimemberID")), UName)

                ElseIf mymcon.isMergered(CInt(dt.Rows(i).Item("intlodgmentID"))) = False Then

                    mymcon.lodgmentUploadReversal(CInt(dt.Rows(i).Item("intlodgmentID")), CDbl(dt.Rows(i).Item("numGross")), 0, UName)
                    mymcon.updatePayoutMLUpdate(CInt(dt.Rows(i).Item("intlodgmentID")), (dt.Rows(i).Item("txtbatchref")), CInt(dt.Rows(i).Item("fkimemberID")), UName)

                End If


            Else
            End If

            i = i + 1

        Loop


        MsgBox("Record Updated Successfully", MsgBoxStyle.Information)
        Me.Close()


    End Sub

    Private Sub btnDetails_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetails.Click
        getDetails()
    End Sub
    Private Sub getDetails()
        ' Dim cell As DataGridViewCell
        Dim row As DataGridViewRow
        Dim i As Integer = 0
        Dim rowIndex As Integer
        Dim selCount As Integer = 0


        Do While i < dt.Rows.Count

            If CBool(Me.gridUpload.Rows(i).Cells(3).Value) = True Then
                rowIndex = i
                selCount = selCount + 1
            End If
            i = i + 1

        Loop
        If selCount > 1 Or selCount = 0 Then
            MsgBox("Multiple Selection is not Allowed", MsgBoxStyle.Information)
            Exit Sub
        Else


            passRef = gridUpload.Rows(rowIndex).Cells(0).Value.ToString


            Me.Close()
        End If

    End Sub

    Private Sub cmnDetail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmnDetail.Click

        getDetails()
        

    End Sub

    Private Sub btnDetails_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetails.MouseHover
        Me.ToolTip1.SetToolTip(btnDetails, "Get Batch Details")
    End Sub

    
    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update ML")
    End Sub
End Class