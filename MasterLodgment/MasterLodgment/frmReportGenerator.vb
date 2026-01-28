Public Class frmReportGenerator
    Dim core As New ReportGenerator
    Dim selectedAccount As Integer
    Dim mymasterID As Integer, intFormular As Integer, formular As String = "", itemCode As String = "", itemDesc As String = "", intFormularSource As Integer
    Dim contstring As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
    Private Sub popularPages()
        Dim RMData As New DataSet
        RMData = core.getMaster(contstring, "tblReportMaster", 0)

        gridPages.SetDataBinding(RMData, "TableResult")

        Dim tableStyle As New DataGridTableStyle()

        tableStyle.MappingName = "TableResult"


        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn


        With aCol0
            .MappingName = "ID_ReportMaster"
            .HeaderText = "Report ID"
            .Width = 50
        End With

        With aCol1
            .MappingName = "ReportName"
            .HeaderText = "Report Name"
            .Width = 250
        End With

      

        With tableStyle.GridColumnStyles

            .Add(aCol0)
            .Add(aCol1)
           
        End With

        If gridPages.TableStyles.Count <= 0 Then

            tableStyle.AlternatingBackColor = Color.LightGray
            gridPages.TableStyles.Add(tableStyle)

        Else
        End If

    End Sub
    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click

        Dim rM As New frmReportMaster
        rM.ShowDialog()

        '  popularPages()

    End Sub

    Private Sub frmReportGenerator_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        popularPages()

    End Sub

   

    Private Sub gridPages_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridPages.CurrentCellChanged

        Dim row As Integer = gridPages.CurrentRowIndex
        If gridPages.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If


        Id = CInt(gridPages.Item(row, 0))
        getDetails(Id)

    End Sub
    Private Sub getDetails(ByVal Id As Integer)
       
        Dim RMDetails As New DataSet
        RMDetails = core.getMaster(contstring, "tblReportDetails", Id)
        gridItems.SetDataBinding(RMDetails, "TableResult")
        Dim tableStyle As New DataGridTableStyle()
        ' tableStyle.MappingName = accChart.TableName("AccChart")
        tableStyle.MappingName = "TableResult"


        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn
        Dim aCol2 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "itemCode"
            .HeaderText = "Item Code"
            .Width = 50
        End With

        With aCol1
            .MappingName = "itemDescription"
            .HeaderText = "Item Description"
            .Width = 200
        End With

        With aCol2
            .MappingName = "itemFormular"
            .HeaderText = "Item Formular"
            .Width = 200
        End With

        If gridItems.TableStyles.Count <= 0 Then

            tableStyle.AlternatingBackColor = Color.LightGray
            gridItems.TableStyles.Add(tableStyle)

        Else
        End If

    End Sub

    Private Sub gridPages_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridPages.Navigate



    End Sub




   

    Private Sub gridItems_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click

        Dim newReportItem As New frmReportGenerate

        newReportItem.masterID = Id
        'newReportItem.itemCode = itemCode
        'newReportItem.itemDesc = itemDesc
        'newReportItem.formular = formular
        'newReportItem.intFormularSource = intFormularSource

        newReportItem.ShowDialog()

    End Sub


    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        'Dim newReportItem As New frmReportDetail
        'newReportItem.ShowDialog()
        'newReportItem.masterID = mymasterID
        'newReportItem.txtMasterID.Text = mymasterID
        'getDetails(Id)
        Me.txtMasterID.Text = Id


    End Sub



    Private Sub btnItemChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnItemChange.Click

        Dim newReportItem As New frmReportDetail

        newReportItem.masterID = Id
        newReportItem.itemCode = itemCode
        newReportItem.itemDesc = itemDesc
        newReportItem.formular = formular
        newReportItem.intFormularSource = intFormularSource

        newReportItem.ShowDialog()
        Me.txtMasterID.Text = Id

    End Sub

    Private Sub btnAccountAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountAdd.Click

        Dim i As Integer = 0, j As Integer = 0, k As Integer = 0
        If CInt(Me.txtFrom.Text) > CInt(Me.txtTo.Text) Then

            MsgBox("The Beginning Account Range must be lesser than the Ending ", MsgBoxStyle.Information)

        ElseIf (CInt(Me.txtTo.Text) - CInt(Me.txtFrom.Text)) = 0 Then

            ' lstFormularNumbers.Items.Add(Me.txtFrom.Text)
            formular = Me.txtFrom.Text

        Else
            k = CInt(Me.txtFrom.Text)
            i = CInt(Me.txtTo.Text) - CInt(Me.txtFrom.Text)
            formular = txtFrom.Text & ","
            Do While j < i

                If j < i - 1 Then

                    formular = formular & (CInt(k) + 1).ToString & ","
                Else
                    formular = formular & (CInt(k) + 1).ToString
                End If

                k = k + 1
                j = j + 1


            Loop

        End If

        lstFormularNumbers.Items.Add(formular)

        If Me.rdAccountRange.Checked = True Then
            Me.intFormular = 1
        ElseIf Me.rdReportItem.Checked = True Then
            Me.intFormular = 0
        End If




    End Sub

    Private Sub btnAccountSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountSave.Click

        Dim fCount As Integer = 0, j As Integer = 0
        formular = ""


        If Me.rdAccountRange.Checked = True Then

            Do While fCount < Me.lstFormularNumbers.Items.Count

                If fCount < Me.lstFormularNumbers.Items.Count - 1 Then
                    formular = formular & lstFormularNumbers.Items(fCount).ToString & ","
                Else
                    formular = formular & lstFormularNumbers.Items(fCount).ToString
                End If
                fCount = fCount + 1

            Loop

        ElseIf Me.rdReportItem.Checked = True Then

            formular = LTrim(RTrim(Me.txtItemForm.Text))

        End If

        If Me.rdAccountRange.Checked = True Then
            intFormular = 1
        ElseIf Me.rdReportItem.Checked = True Then
            intFormular = 0
        End If


        ' core.SaveRecord(contstring, CInt(txtMasterID.Text), CInt(txtItemCode.Text).ToString, txtItemDesc.Text, intFormular, formular)
        getDetails(CInt(txtMasterID.Text))
        clearItem()
        MsgBox("Record Saved Successfully")


    End Sub

    Private Sub btnFrom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFrom.Click

        Dim i As New frmReportAccountChart
        i.ShowDialog(Me)
        selectedAccount = i.AccountNo
        Me.txtFrom.Text = selectedAccount

    End Sub

    Private Sub clearItem()

        Me.txtMasterID.Text = ""
        Me.txtItemCode.Text = ""
        Me.txtItemDesc.Text = ""
        Me.txtFrom.Text = ""
        Me.txtTo.Text = ""
        Me.lstFormularNumbers.Items.Clear()

    End Sub

    Private Sub btnTo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTo.Click

        Dim i As New frmReportAccountChart
        i.ShowDialog(Me)
        selectedAccount = i.AccountNo
        Me.txtTo.Text = selectedAccount

    End Sub

    Private Sub rdAccountRange_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAccountRange.CheckedChanged

    End Sub

    Private Sub rdAccountRange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdAccountRange.Click

        If Me.rdAccountRange.Checked = True Then

            txtFrom.Enabled = True
            txtTo.Enabled = True
            btnFrom.Enabled = True
            btnTo.Enabled = True
            txtItemForm.Enabled = False

        Else

        End If

    End Sub

    Private Sub rdReportItem_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdReportItem.CheckedChanged

    End Sub

    Private Sub rdReportItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdReportItem.Click

        If Me.rdReportItem.Checked = True Then

            txtFrom.Enabled = False
            txtTo.Enabled = False
            btnFrom.Enabled = False
            btnTo.Enabled = False
            txtItemForm.Enabled = True

        Else
        End If

    End Sub

    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)



    End Sub

    Private Sub btnAccountRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountRemove.Click

        Me.lstFormularNumbers.Items.Remove(lstFormularNumbers.SelectedItem)

    End Sub

    Private Sub gridItems_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridItems.CurrentCellChanged

        Dim row As Integer = gridItems.CurrentRowIndex
        If gridItems.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If
        lstFormularNumbers.Items.Clear()
        itemCode = gridItems.Item(row, 0).ToString
        itemDesc = gridItems.Item(row, 1).ToString
        formular = gridItems.Item(row, 2).ToString
        intFormularSource = gridItems.Item(row, 3).ToString



        Me.txtMasterID.Text = Id
        txtItemCode.Text = itemCode
        txtItemDesc.Text = itemDesc
        Me.lstFormularNumbers.Items.Add(formular)

        If intFormularSource = 1 Then
            Me.rdReportItem.Checked = False
            Me.rdAccountRange.Checked = True
        ElseIf intFormularSource = 0 Then
            Me.rdAccountRange.Checked = False
            Me.rdReportItem.Checked = True
        End If


    End Sub

    

    

   
 
    Private Sub gridItems_Navigate_1(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridItems.Navigate

    End Sub
End Class