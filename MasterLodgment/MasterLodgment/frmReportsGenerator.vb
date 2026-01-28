Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmReportsGenerator
    Dim core As New ReportGenerator
    Dim selectedAccount As Integer
    Public aryID As New ArrayList
    Dim mymasterID As Integer, intFormular As Integer, formular As String = "", itemCode As String = "", itemDesc As String = "", intFormularSource As Integer, reportIndex As Integer = 0
    Dim contstring As String = "data Source=p-enpower;Initial Catalog=Moneybook_PFA;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
    ' Dim contSetup As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
    Private Sub popularPages()
        Dim RMData As New DataSet
        RMData = core.getMaster(contstring, "RiskCo.dbo.tblReportMaster", 0)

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
    'Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click

    '    Dim rM As New frmReportMaster
    '    rM.ShowDialog()



    'End Sub

    Private Sub frmReportGenerator_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.chkYear2Date.Checked = True
        Me.chkMonthly.Checked = False
        Me.rdAccountRange.Checked = True
        txtFrom.Enabled = True
        txtTo.Enabled = True
        btnFrom.Enabled = True
        btnTo.Enabled = True
        txtItemForm.Enabled = False
        Me.rdReportItem.Checked = False
        Me.rdProc.Checked = False
        Me.txtProcedureName.Enabled = False
        popularPages()

    End Sub



    Private Sub getDetails(ByVal Id As Integer)

        Dim RMDetails As New DataSet
        RMDetails = core.getMaster(contstring, "RiskCo.dbo.tblReportDetails", Id)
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


    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click
        aryID.TrimToSize()
        Dim newReportItem As New frmReportGenerate
        newReportItem.masterID = Id
        newReportItem.contstring = contstring
        'newReportItem.contData = contstring
        newReportItem.ShowDialog()
        aryID.TrimToSize()

        Do While reportIndex < newReportItem.aryID.Count
            aryID.Add(newReportItem.aryID.Item(reportIndex))
            reportIndex = reportIndex + 1
        Loop
        reportIndex = 0
        aryID.TrimToSize()
        
       
        'Dim i As New mgtReportPencom
        'showreport(Id, "mgtReportPencom")

        Dim i As New mgtReportPencom
        showreport(aryID(reportIndex), "mgtReportPencom")


    End Sub
    Public Sub showreport(ByVal masterID As Integer, ByVal rName As String)

        Dim rFields As New ParameterFields()
        Dim paraField As New ParameterField()
        Dim paraVal As New ParameterDiscreteValue()
        Dim rVal As New ParameterRangeValue()

        ' Dim rrp As new Object = "mgtReportPencom.rpt"

        ' reportDocument1.FileName = "C:\GeneralProject\MasterLodgment\MasterLodgment\MasterLodgment\Reports\mgtReportPencom.rpt"

        '    reportDocument1.FileName = Application.StartupPath & "\" & "mgtReportPencom.rpt"

        ' reportDocument1.FileName = "mgtReportPencom.rpt" 'rName
        Dim ireport As New mgtReportPencom
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.mgtcrpViewer.ReportSource = ireport

        paraField.ParameterFieldName = "@MasterID"
        paraVal.Value = masterID
        paraField.CurrentValues.Add(paraVal)
        rFields.Add(paraField)

        mgtcrpViewer.ParameterFieldInfo = rFields


    End Sub






    Private Sub btnItemChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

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

        Me.txtFrom.Text = ""
        Me.txtTo.Text = ""


    End Sub

    Private Sub btnAccountSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountSave.Click

        Dim fCount As Integer = 0, j As Integer = 0, intBold As Integer = 0, intLine As Integer = 0, intFrequency As Integer, intPeriod As Integer, isPositive As Integer

        formular = ""

        If Me.chkPositive.Checked = True Then
            isPositive = 1
        ElseIf Me.chkNegative.Checked = True Then
            isPositive = 0
        End If

        If Me.chkYear2Date.Checked = True Then
            intPeriod = 0
        ElseIf Me.chkMonthly.Checked = True Then
            intPeriod = 1
        End If


        If Me.chkMonthly.Checked = True Then
            intFrequency = 0
        Else
            intFrequency = 1
        End If


        If Me.chkBold.Checked = True Then

            intBold = 1
        Else
            intBold = 0
        End If


        If Me.chkUnderLine.Checked = True Then

            intLine = 1
        Else
            intLine = 0
        End If

        If Me.rdAccountRange.Checked = True Then

            Do While fCount < Me.lstFormularNumbers.Items.Count

                If fCount < Me.lstFormularNumbers.Items.Count - 1 Then
                    formular = formular & lstFormularNumbers.Items(fCount).ToString & ","
                Else
                    formular = formular & lstFormularNumbers.Items(fCount).ToString
                End If
                fCount = fCount + 1

            Loop

        ElseIf Me.rdReportItem.Checked = True And Me.txtItemForm.Text = "" Then

            formular = 0

        ElseIf Me.rdReportItem.Checked = True Then

            formular = LTrim(RTrim(Me.txtItemForm.Text))

        ElseIf Me.rdProc.Checked = True Then

            formular = LTrim(RTrim(Me.txtProcedureName.Text))

        End If

        If Me.rdAccountRange.Checked = True Then
            intFormular = 1
        ElseIf Me.rdReportItem.Checked = True Then
            intFormular = 0
        ElseIf Me.rdProc.Checked = True Then
            intFormular = 2
        End If


        core.SaveRecord(contstring, CInt(txtMasterID.Text), CInt(txtItemCode.Text).ToString, txtItemDesc.Text, intFormular, formular, intBold, intLine, intFrequency, intPeriod, isPositive)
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
        txtItemForm.Text = ""
        Me.chkUnderLine.Checked = False
        Me.chkBold.Checked = False

    End Sub

    Private Sub btnTo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTo.Click

        Dim i As New frmReportAccountChart
        i.ShowDialog(Me)
        selectedAccount = i.AccountNo
        Me.txtTo.Text = selectedAccount

    End Sub

    Private Sub rdAccountRange_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAccountRange.CheckedChanged

        If Me.rdAccountRange.Checked = True Then

            txtFrom.Enabled = True
            txtTo.Enabled = True
            btnFrom.Enabled = True
            btnTo.Enabled = True
            txtItemForm.Enabled = False
            txtItemForm.Text = ""
            Me.txtProcedureName.Text = ""
            Me.rdReportItem.Checked = False

        Else

        End If

    End Sub

  

    Private Sub rdReportItem_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdReportItem.CheckedChanged

        If Me.rdReportItem.Checked = True Then

            txtFrom.Enabled = False
            txtTo.Enabled = False
            btnFrom.Enabled = False
            btnTo.Enabled = False
            'Me.rdReportItem.Checked = Fals
            txtItemForm.Enabled = True
            Me.txtProcedureName.Enabled = False
            txtProcedureName.Text = ""
        Else
        End If

    End Sub

    Private Sub rdReportItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdReportItem.Click

       

    End Sub

    Private Sub btnChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)



    End Sub

    Private Sub btnAccountRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAccountRemove.Click

        Me.lstFormularNumbers.Items.Remove(lstFormularNumbers.SelectedItem)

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




    Private Sub gridPages_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridPages.Navigate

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


        If CInt(gridItems.Item(row, 4)) = 1 Then
            Me.chkBold.Checked = True
        Else
            Me.chkBold.Checked = False
        End If

        If CInt(gridItems.Item(row, 5)) = 1 Then
            Me.chkUnderLine.Checked = True
        Else
            Me.chkUnderLine.Checked = False
        End If
        


        Me.txtMasterID.Text = Id
        txtItemCode.Text = itemCode
        txtItemDesc.Text = itemDesc


        If intFormularSource = 1 Then
            Me.rdReportItem.Checked = False
            Me.rdAccountRange.Checked = True
            Me.lstFormularNumbers.Items.Add(formular)
        ElseIf intFormularSource = 0 Then
            Me.rdAccountRange.Checked = False
            Me.rdReportItem.Checked = True
            Me.txtItemForm.Text = formular
            txtItemForm.Enabled = True
            txtProcedureName.Enabled = False
        ElseIf intFormularSource = 2 Then
            Me.rdProc.Checked = True
            Me.txtProcedureName.Text = formular
            txtProcedureName.Enabled = True
            txtItemForm.Enabled = False
            'Me.rdReportItem.Checked = True
        End If


    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        'Dim newReportItem As New frmReportDetail
        'newReportItem.ShowDialog()
        'newReportItem.masterID = mymasterID
        'newReportItem.txtMasterID.Text = mymasterID
        'getDetails(Id)
        clearItem()
        Me.txtMasterID.Text = Id

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Note that deleting the report also delete the page detail.Do you want to continue... ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            core.DeleteRecord(contstring, Id, "", "M")
            popularPages()

        Else
            Exit Sub
        End If

        'MsgBox("" & Application.StartupPath)


        ' DeleteRecord()

      

    End Sub

    Private Sub gridItems_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridItems.Navigate

    End Sub

    Private Sub rdProc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdProc.CheckedChanged

        If Me.rdProc.Checked = True Then

            txtFrom.Enabled = False
            txtTo.Enabled = False
            btnFrom.Enabled = False
            btnTo.Enabled = False
            Me.txtProcedureName.Enabled = True
            txtItemForm.Text = ""
            txtItemForm.Enabled = False
            Me.rdProc.Checked = True

        Else
        End If


    End Sub

    Private Sub chkYear2Date_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkYear2Date.CheckedChanged
        If Me.chkYear2Date.Checked = True Then
            Me.chkMonthly.Checked = False
        Else
        End If

    End Sub

    Private Sub chkMonthly_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMonthly.CheckedChanged
        If Me.chkMonthly.Checked = True Then
            Me.chkYear2Date.Checked = False
        Else
        End If
    End Sub

    Private Sub chkPositive_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPositive.CheckedChanged

        If Me.chkPositive.Checked = True Then
            Me.chkNegative.Checked = False
        Else
        End If

    End Sub

    Private Sub chkNegative_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkNegative.CheckedChanged

        If Me.chkNegative.Checked = True Then
            Me.chkPositive.Checked = False
        Else
        End If

    End Sub

    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click

        Dim rM As New frmReportMaster
        rM.reportID = 0
        rM.ShowDialog()
        popularPages()

    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click

        Dim rM As New frmReportMaster

        rM.reportID = Id
        rM.ShowDialog()

    End Sub

    Private Sub lnkPrev_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkPrev.LinkClicked

        If reportIndex = 0 Then

        Else
            reportIndex = reportIndex - 1

        End If



        If reportIndex < 0 Then
        Else
            Dim i As New mgtReportPencom
            showreport(aryID(reportIndex), "mgtReportPencom")
        End If

        'If reportIndex = 0 Then
        '    Dim i As New mgtReportPencom
        '    showreport(aryID(reportIndex), "mgtReportPencom")
        'Else
        '    reportIndex = reportIndex - 1
        '    Dim i As New mgtReportPencom
        '    showreport(aryID(reportIndex), "mgtReportPencom")

        'End If

        
    End Sub

    Private Sub lnkNext_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkNext.LinkClicked

        If reportIndex < aryID.Count Then
            reportIndex = reportIndex + 1
        Else
        End If


        If reportIndex < aryID.Count Then
            Dim i As New mgtReportPencom
            showreport(aryID(reportIndex), "mgtReportPencom")
        Else
        End If


    End Sub

    Private Sub Delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Delete.Click

        If MsgBox("Do you want to continue... ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

            core.DeleteRecord(contstring, Id, RTrim(LTrim(Me.txtItemCode.Text)), "D")
            clearItem()
            getDetails(Id)



        Else
            Exit Sub
        End If




    End Sub
End Class