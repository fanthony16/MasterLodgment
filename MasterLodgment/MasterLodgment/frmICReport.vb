Public Class frmICReport
    Dim chkID As Integer = 0
    Dim lblID As New ArrayList
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        load_grid()
        'chkID = 0
    End Sub
    Private Sub load_grid()
        Try
            Dim sql As String = ""
            Dim ttotal As Double = 0
            'Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
            ' Dim emp As String = Me.txtLogdementID.Text
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = "data Source=vm-p-enpower;Initial Catalog=Enpower;User ID=ibs;Pwd=masterclient;Connect Timeout=360"
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            '   Dim i As Integer
            cmdUser = conn.CreateCommand

            '-- cast (datename(day,dtelastchange)+'-'+datename(month,dtelastchange)+'-'+datename(year,dtelastchange) as datetime) = '2009-07-21'

            ' sql = "select distinct top 10 (cast (0 as bit)) as BoolColumn, dtelastchange ProccessDate, dteeffectivedate ValueDate, dteaccountingdate AccountingDateStart,dteaccountingdateEnd accountingDateEnd,(select txtidno from memberinformationview where pkimemberid = a.fkimemberid) pin,(select txtsurname+' '+txtfirstname  from memberinformationview where pkimemberid = a.fkimemberid) names,(select txtclientname from tblclients where pkiclientid = a.fkiclientid) employer,(select sum(isnull(numamount,0)) from tblaccounts where dtelastchange = a.dtelastchange and fkimemberID= a.fkimemberid and dteeffectivedate = a.dteeffectivedate and dteaccountingdate = a.dteaccountingdate and fkiledgerid in (4000,4020) and fkidescriptionid in (1,32))  gross,(select sum(isnull(numamount,0)) from tblaccounts where dtelastchange = a.dtelastchange and fkimemberId = a.fkimemberid and dteeffectivedate = a.dteeffectivedate and dteaccountingdate = a.dteaccountingdate and fkiledgerid in (2000) and fkidescriptionid in (7,37))  AdminFee,(select sum(isnull(numvat,0)) from tblaccounts where dtelastchange = a.dtelastchange and fkimemberID = a.fkimemberid and dteeffectivedate = a.dteeffectivedate and dteaccountingdate = a.dteaccountingdate and fkiledgerid in (2000) and fkidescriptionid in (7,37))  Vat,(select sum(isnull(numamount,0)) from tblaccounts where dtelastchange = a.dtelastchange and fkimemberId = a.fkimemberid And dteeffectivedate = a.dteeffectivedate And dteaccountingdate = a.dteaccountingdate and fkiledgerid in (1010) and fkidescriptionid in (8))  Net from tblaccounts a where dtelastchange between '2009-05-21' and '2009-05-22'and fkiclientparentid = 2 group by fkimemberid,fkiclientid,dtelastchange, dteeffectivedate, dteaccountingdate ,dteaccountingdateEnd"




            ' sql = "select  distinct top 1000 (cast (0 as bit)) as BoolColumn, fkimemberid from tblaccounts where dtelastchange between '2009-05-21' and '2009-05-22' and fkiclientparentid = 2 and fkimemberid is not null group by fkimemberid,fkiclientid,dtelastchange, dteeffectivedate, dteaccountingdate, dteaccountingdateEnd"


            '     sql = "select  distinct top 100 (cast (0 as bit)) as BoolColumn, fkimemberid from tblaccounts where day(dtelastchange)>= '21' and day(dtelastchange)<= '22' and month(dtelastchange)='05' and year(dtelastchange)='2009'  and fkiclientparentid = 2 and fkimemberid is not null group by fkimemberid,fkiclientid,dtelastchange, dteeffectivedate, dteaccountingdate, dteaccountingdateEnd"


            'day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' "




            sql = "select  distinct top 10 (cast (0 as bit)) as BoolColumn, txtidno from tblpeople where txtidno != '' and txtidno is not null"





            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblpeople")
            dtUser = dsUser.Tables("tblpeople")
            DataGrid1.SetDataBinding(dsUser, "tblpeople")


            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblpeople"
            aGridTableStyle.AlternatingBackColor = Color.LightBlue
            '  Dim DataGridColumnStyle boolCol = New DataGridBoolColumn()
            Dim boolCol As New DataGridBoolColumn
            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50


            End With


            Dim aCol0 As New DataGridTextBoxColumn
            'Dim aCol1 As New DataGridTextBoxColumn
            'Dim aCol2 As New DataGridTextBoxColumn
            'Dim aCol3 As New DataGridTextBoxColumn
            'Dim aCol4 As New DataGridTextBoxColumn
            'Dim aCol5 As New DataGridTextBoxColumn
            'Dim aCol6 As New DataGridTextBoxColumn
            'Dim aCol7 As New DataGridTextBoxColumn
            'Dim aCol8 As New DataGridTextBoxColumn
            'Dim aCol9 As New DataGridTextBoxColumn
            'Dim aCol10 As New DataGridTextBoxColumn
            'Dim aCol11 As New DataGridTextBoxColumn
            'Dim aCol12 As New DataGridTextBoxColumn
            'Dim aCol13 As New DataGridTextBoxColumn
            'Dim aCol14 As New DataGridTextBoxColumn
            'Dim aCol15 As New DataGridTextBoxColumn
            'Dim aCol16 As New DataGridTextBoxColumn
            'Dim aCol17 As New DataGridTextBoxColumn
            'Dim aCol18 As New DataGridTextBoxColumn

            With aCol0
                .MappingName = "txtidno"
                .HeaderText = "Pencom PIN"
                .Width = 100
            End With
            'With aCol1
            '    .MappingName = "Description"
            '    .HeaderText = "Description"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Left
            'End With
            'With aCol2
            '    .MappingName = "LocalAmount"
            '    .HeaderText = "Logdment Amount"
            '    .Width = 100
            '    .Alignment = HorizontalAlignment.Right
            '    .TextBox.Enabled = True
            '    .Format = ("###,0##.00")
            'End With
            'With aCol3
            '    .MappingName = "ValueDate"
            '    .HeaderText = "Value Date"
            '    .Alignment = HorizontalAlignment.Center
            'End With

            'With aCol4
            '    .MappingName = "CSD_Schedule"
            '    .HeaderText = "Schedule Status"
            '    .Alignment = HorizontalAlignment.Center
            'End With
            'With aCol5
            '    .MappingName = "CSD_Remarks"
            '    .HeaderText = "CSD_Remarks"
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol6
            '    .MappingName = "CSV_Verification"
            '    .HeaderText = "CSV Status"
            '    .Alignment = HorizontalAlignment.Center
            'End With
            'With aCol7
            '    .MappingName = "Verif_Remarks"
            '    .HeaderText = "Verif_Remarks"
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol8
            '    .MappingName = "Reversals"
            '    .HeaderText = "Reversals"
            '    .Width = 100
            '    .Format = ("###,0##.00")
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol9
            '    .MappingName = "Refunds"
            '    .HeaderText = "Refunds"
            '    .Width = 100
            '    .Format = ("###,0##.00")
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol10
            '    .MappingName = "ACC_Remarks"
            '    .HeaderText = "Finance's Remarks"
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol11
            '    .MappingName = "balance"
            '    .HeaderText = "Balance"
            '    .Width = 100
            '    .Format = ("###,0##.00")
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol12
            '    .MappingName = "Processed_Fund"
            '    .HeaderText = "Processed Fund"
            '    .Width = 100
            '    .Format = ("###,0##.00")
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol13
            '    .MappingName = "Oustanding"
            '    .HeaderText = "UnProcced Fund"
            '    .Width = 100
            '    .Format = ("###,0##.00")
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol14
            '    .MappingName = "FAD_Remarks"
            '    .HeaderText = "FAD's Remarks"
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol15
            '    .MappingName = "Contribution_Month_Year"
            '    .HeaderText = "Contribution Month"
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol16
            '    .MappingName = "Schedule_Location"
            '    .HeaderText = "Schedule Location"
            '    .Alignment = HorizontalAlignment.Right
            'End With

            'With aCol17
            '    .MappingName = "Employer_Code"
            '    .HeaderText = "Client ID"
            '    .Alignment = HorizontalAlignment.Right
            'End With
            'With aCol18
            '    .MappingName = "TransactionDate"
            '    .HeaderText = "Transaction Date"
            '    .Alignment = HorizontalAlignment.Center
            'End With


            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                'aGridTableStyle.GridColumnStyles.Add(boolCol)
                .Add(boolCol)
                '    .Add(aCol1)
                '    .Add(aCol2)
                '    .Add(aCol3)
                '    .Add(aCol4)
                '    .Add(aCol5)
                '    .Add(aCol6)
                '    .Add(aCol7)
                '    .Add(aCol8)
                '    .Add(aCol9)
                '    .Add(aCol10)
                '    .Add(aCol11)
                '    .Add(aCol12)
                '    .Add(aCol13)
                '    .Add(aCol14)
                '    .Add(aCol15)
                '    .Add(aCol16)
                '    .Add(aCol17)
                '    .Add(aCol18)

            End With
            ''
            '' Add the GridColumnStyles to the aGridTableStyle.
            ''
            If DataGrid1.TableStyles.Count <= 0 Then
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If



            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        '   myCon.ConnectionString = cont_string

        myCon.ConnectionString = "data Source=vm-p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=masterclient;Connect Timeout=360"

        myCon.Open()
        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon

        myComm.CommandText = "MemberUploadDetails"
        myComm.CommandType = CommandType.StoredProcedure
        myComm.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
        myComm.Parameters(0).Direction = ParameterDirection.Input
        myComm.Parameters(0).Value = Me.txtStartDate.Value

        myComm.Parameters.Add(New SqlClient.SqlParameter("@EndDate", SqlDbType.DateTime))
        myComm.Parameters(1).Direction = ParameterDirection.Input
        myComm.Parameters(1).Value = Me.txtEndDate.Value

        myComm.ExecuteNonQuery()
        myCon.Close()



    End Sub

    Private Sub frmICReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged
        ' Try


        Dim row As Integer = DataGrid1.CurrentRowIndex
        DataGrid1.Item(row, 1) = True
        If DataGrid1.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If
        Me.lblLedgmentID.Text = DataGrid1.Item(row, 0).ToString
        If lblID.Contains(Me.lblLedgmentID.Text) = True Then
            DataGrid1.Item(row, 1) = False
            'MsgBox("Selection made already")
            Dim indx As Integer = lblID.IndexOf(lblLedgmentID.Text)
            lblID.RemoveAt(indx)
            Exit Sub
        End If
        lblID.Capacity = 30
        lblID.Add(Me.lblLedgmentID.Text)

       
       



        '        Catch Ex As Exception
        'MsgBox("" & Ex.Message)
        'End Try














        'MsgBox("New Row Selected...")


    End Sub



    Dim myCheckBoxCol As Integer = 9 'my checkbox column 

    Private Sub DataGrid1_MouseUp(ByVal sender As Object, ByVal e As MouseEventArgs) Handles DataGrid1.MouseUp
        Dim hti As DataGrid.HitTestInfo = Me.DataGrid1.HitTest(e.X, e.Y)
        Try
            If hti.Type = DataGrid.HitTestType.Cell AndAlso hti.Column = myCheckBoxCol Then
                Me.DataGrid1(hti.Row, hti.Column) = Not CBool(Me.DataGrid1(hti.Row, hti.Column))
            End If
        Catch ex As Exception
            MessageBox.Show(ex.ToString())
        End Try
    End Sub 'dataGrid2_MouseUp 










    'Dim pt = New Point(e.X, e.Y)
    'Dim hti As DataGrid.HitTestInfo = DataGrid1.HitTest(pt)
    'If hti.Type = DataGrid.HitTestType.Cell Then
    '    DataGrid1.CurrentCell = New DataGridCell(hti.Row, hti.Column)
    '    DataGrid1.Select(hti.Row)
    'End If



    Public Function GetSelectedRows(ByVal dg As DataGrid) As System.Collections.ArrayList
        Dim al As New ArrayList()
        Dim cm As CurrencyManager = Me.BindingContext(dg.DataSource, dg.DataMember)
        Dim dv As DataView = CType(cm.List, DataView)
        Dim i As Integer = 0
        Do While i <= dv.Count - 1
            ' For i = 0 To dv.Count - 1
            If dg.IsSelected(i) Then
                al.Add(i)
            End If
            'End Next 
            i = i + 1
        Loop
        Return al
    End Function
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        lblID.TrimToSize()
        MsgBox("Array Size is now :" & lblID.Count)
        Dim i As Integer = 0
        Do While i < lblID.Capacity
            MsgBox("" & lblID(i))
            i = i + 1
        Loop
        'Dim s As String = "Selected rows:"
        'Dim o As Object
        'For Each o In GetSelectedRows(DataGrid1)
        '    s += " " + o.ToString()
        'Next o
        'MessageBox.Show(s)

    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate



    End Sub
    ' ''Public Class MyDataGrid

    ' ''    Inherits DataGrid
    ' ''    Protected Overrides Sub OnMouseMove(ByVal e As System.Windows.Forms.MouseEventArgs)
    ' ''        Dim hti As DataGrid.HitTestInfo = Me.HitTest(New Point(e.X, e.Y))
    ' ''        If hti.Type = DataGrid.HitTestType.ColumnResize Then
    ' ''            Return 'no baseclass call 
    ' ''        End If
    ' ''        MyBase.OnMouseMove(e)
    ' ''    End Sub
    ' ''End Class

End Class