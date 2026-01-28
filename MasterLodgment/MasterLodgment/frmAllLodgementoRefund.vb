Public Class frmAllLodgementoRefund
    'Protected contt_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=sa;Pwd=fanthony16.."
    Public cont_string As String
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        Try
            Dim sql As String = ""
            Dim ttotal As Double = 0
            'cont_string
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand



            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getlodgement4Update", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@desc", SqlDbType.VarChar, 250))
            myCommand.Parameters("@desc").Value = ""

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgmentAmt", SqlDbType.Decimal))
            myCommand.Parameters("@lodgmentAmt").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.Int))
            myCommand.Parameters("@ClientID").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@filter", SqlDbType.Int))
            myCommand.Parameters("@filter").Value = 1



            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            DataGrid1.SetDataBinding(dsUser, "ContributionControl")










            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "ContributionControl"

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
            Dim aCol13 As New DataGridTextBoxColumn
            Dim aCol14 As New DataGridTextBoxColumn
            Dim aCol15 As New DataGridTextBoxColumn
            Dim aCol16 As New DataGridTextBoxColumn
            Dim aCol17 As New DataGridTextBoxColumn
            Dim aCol18 As New DataGridTextBoxColumn
            Dim aCol19 As New DataGridTextBoxColumn
            Dim aCol20 As New DataGridTextBoxColumn
            With aCol0
                .MappingName = "ID_JournalDetail"
                .HeaderText = "Logdment ID"
            End With
            With aCol1
                .MappingName = "Description"
                .HeaderText = "Description"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol2
                .MappingName = "balance"
                .HeaderText = "Logdment Balance"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                ' .Format = ("###,0##.00")
            End With
            With aCol3
                .MappingName = "ValueDate"
                .HeaderText = "Value Date"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol4
                .MappingName = "EmployerName"
                .HeaderText = "Client Name"
                .Alignment = HorizontalAlignment.Center
            End With

            With aCol5
                .MappingName = "Employer_Code"
                .HeaderText = "Client ID"
                .Alignment = HorizontalAlignment.Center
            End With

      
         
        


            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
               

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid1.TableStyles.Count <= 0 Then
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    

    Private Sub DataGrid1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.DoubleClick

        Try
            frmRefundform.txtLodgmentID.Text = ""
            frmRefundform.txtEmployerName.Text = ""
            frmRefundform.txtAmtRecieved.Text = ""
            Dim row As Integer = DataGrid1.CurrentRowIndex
            If DataGrid1.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            'frmRefundform.txtLodgmentID.Text = DataGrid1.Item(row, 0)
            'frmRefundform.txtEmployerName.Text = DataGrid1.Item(row, 4)
            ' frmRefundform.txtAmtRecieved.Text = DataGrid1.Item(row, 2)
            ledgmentID = DataGrid1.Item(row, 0)
            fileName = DataGrid1.Item(row, 4)
            lodgmentAmt = DataGrid1.Item(row, 2)
            UnClearCID = DataGrid1.Item(row, 5)
            lodgmentValDate = DataGrid1.Item(row, 3)
            '  frmRefundform.lblClientID.Text = DataGrid1.Item(row, 5)
            Me.Close()

        Catch Ex As Exception
            MsgBox("Error r300 : The Selected Lodgment is not matched to the Employer")
        End Try

    End Sub

    Private Sub frmAllLodgementoRefund_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub
End Class