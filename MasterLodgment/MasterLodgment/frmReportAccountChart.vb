Public Class frmReportAccountChart
    Dim core As New ReportGenerator
    Public AccountNo As Integer
    Private Sub frmReportAccountChart_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim contstring As String = "data Source=p-enpower;Initial Catalog=Moneybook_PFA;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
        Dim accChart As New DataSet
        accChart = core.getAccountChart(contstring)
        gridAccChart.SetDataBinding(accChart, "accChart")

        Dim tableStyle As New DataGridTableStyle()
        ' tableStyle.MappingName = accChart.TableName("AccChart")
        tableStyle.MappingName = "accChart"


        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "id_subcategory"
            .HeaderText = "my testing"
            .Width = 200
        End With
        With aCol1
            .MappingName = "subcategory"
            .HeaderText = "subcategoryTests"
            .Width = 300
            .Alignment = HorizontalAlignment.Left
        End With



        With tableStyle.GridColumnStyles

            .Add(aCol0)
            .Add(aCol1)



        End With

        If gridAccChart.TableStyles.Count <= 0 Then
            tableStyle.AlternatingBackColor = Color.LightGray
            gridAccChart.TableStyles.Add(tableStyle)


        Else

        End If








        'Step 2: Create DataGridColumnStyle for each col 
        '        we want to see in the grid and in the 
        '        order that we want to see them.

        'Discontinued.
        'Dim discontinuedCol As New DataGridTextBoxColumn
        'discontinuedCol.MappingName = "id_subcategory"
        'discontinuedCol.HeaderText = "ID"
        'discontinuedCol.Width = 30
        ''turn off tristate
        ''discontinuedCol.AllowNull = False
        'tableStyle.GridColumnStyles.Add(discontinuedCol)

        ''Step 2: ReorderLevel
        'Dim column As New DataGridTextBoxColumn
        'column = New DataGridTextBoxColumn()
        'column.MappingName = "subcategory"
        'column.HeaderText = "Account Name"
        'tableStyle.GridColumnStyles.Add(column)

        ''Step 3: Add the tablestyle to the datagrid
        'Me.gridAccChart.TableStyles.Add(tableStyle)





    End Sub

    Private Sub gridAccChart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridAccChart.Click


        Dim discontinuedColumn As Integer = 0
        Dim pt As Point = Me.gridAccChart.PointToClient(Control.MousePosition)
        Dim hti As DataGrid.HitTestInfo = Me.gridAccChart.HitTest(pt)
        Dim bmb As BindingManagerBase = Me.BindingContext(Me.gridAccChart.DataSource, Me.gridAccChart.DataMember)

        If hti.Row < bmb.Count AndAlso hti.Type = DataGrid.HitTestType.Cell _
           AndAlso hti.Column = discontinuedColumn Then
            Me.gridAccChart(hti.Row, discontinuedColumn) = _
               Not CBool(Me.gridAccChart(hti.Row, discontinuedColumn))
        End If
        ''   afterCurrentCellChanged = False


    End Sub

    Private Sub gridAccChart_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridAccChart.CurrentCellChanged

        Dim discontinuedColumn As Integer = 0
        Dim val As Object = Me.gridAccChart(Me.gridAccChart.CurrentRowIndex, discontinuedColumn)
        ' Dim productDiscontinued As Boolean = CBool(val)
        'If productDiscontinued Then
        Me.gridAccChart.CurrentCell = New DataGridCell(Me.gridAccChart.CurrentRowIndex, discontinuedColumn)
        AccountNo = CInt(val)
        'End If
        ' MsgBox("" & CInt(val).ToString)


    End Sub

    Private Sub gridAccChart_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridAccChart.Navigate

    End Sub

  
    Private Sub cmdSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelect.Click
        Dim chartDetail As New frmReportDetail
        chartDetail.selectedAccount = AccountNo
        Me.Close()
    End Sub
End Class