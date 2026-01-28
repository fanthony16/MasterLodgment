Public Class frmAutoException
    Dim aryLodID As New ArrayList, aryLodAmt As New ArrayList
    Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

    Private Sub frmAutoException_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        aryLodID.Clear()
        aryLodAmt.Clear()
        lblintLodgmentID.Text = ledgmentID
        lblAmount.Text = lodgmentAmt
        getLodgment(ledgmentID)

    End Sub

    Sub getLodgment(ByVal intLodgmentid As Integer)

        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        'Directory.CreateDirectory(path_Active)
        Try

            Dim myCommand As SqlClient.SqlCommand
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable

            myCommand = New SqlClient.SqlCommand("select * from contributioncontrol where intMasterLodgmentid = '" & lblintLodgmentID.Text & "' ", myConnection)

            myCommand.CommandTimeout = 1000
            myCommand.CommandType = CommandType.Text

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "MergeLodgment")
            dtUser = dsUser.Tables("MergeLodgment")
            '  dtExp = dtUser
            ' gridException.DataSource = dtUser


            gridLodgment.SetDataBinding(dsUser, "MergeLodgment")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "MergeLodgment"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
          
            With aCol0
                .MappingName = "id_journaldetail"
                .HeaderText = "Logdment ID"
                .ReadOnly = True
                .Width = 70
            End With
            With aCol1
                .MappingName = "balance"
                .HeaderText = "Lodgment"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .ReadOnly = True
            End With
            With aCol2
                .MappingName = "Processed_Fund"
                .HeaderText = "Processed"
                .Alignment = HorizontalAlignment.Right
                .ReadOnly = True
                .Width = 100
                .Format = ("###,0##.00")
            End With

            With aCol3
                .MappingName = "Oustanding"
                .HeaderText = "Outstanding"
                .Alignment = HorizontalAlignment.Right
                .ReadOnly = True
                .Width = 100
                .Format = ("###,0##.00")
            End With

            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridLodgment.TableStyles.Count <= 0 Then
                '  aGridTableStyle.AlternatingBackColor = Color.Gray
                gridLodgment.TableStyles.Add(aGridTableStyle)
            Else
            End If




        Catch ex As Exception
            '   errorMsg("MasterLodgement AutoUpdate", ex)
        Finally
            myConnection.Close()
            '     UpdateLodgments()
        End Try


    End Sub

    Private Sub gridLodgment_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridLodgment.CurrentCellChanged

        Dim row As Integer = Me.gridLodgment.CurrentRowIndex

        If IsDBNull(Me.gridLodgment.Item(row, 0)) = True Then
            Exit Sub
        Else
        End If

        Me.txtOutstanding.Text = Me.gridLodgment.Item(row, 3)
        Me.lblLodgmentID.Text = Me.gridLodgment.Item(row, 0)

    End Sub

    Private Sub gridLodgment_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridLodgment.Navigate

    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        'aryLodID.Clear()
        'aryLodAmt.Clear()
        If txtProcessed.Text = "" Or txtProcessed.Text = 0 Then
            MsgBox("Please Enter Processed Amount", MsgBoxStyle.Information)
            Exit Sub
        End If

        If aryLodID.Contains(Me.lblLodgmentID.Text) = False Then
            aryLodID.Add(lblLodgmentID.Text)
        Else
            MsgBox("Lodgment and Amount Already Added", MsgBoxStyle.Information)
            Exit Sub
        End If

        'If aryLodAmt.Contains(Me.txtProcessed.Text) = False Then
        aryLodAmt.Add(txtProcessed.Text)
        'Else
        'End If

        Me.lblAmount.Text = CDbl(Me.lblAmount.Text) - CDbl(Me.txtProcessed.Text)

        Dim i As Integer = 0, total As Double = 0
        Do While i < aryLodAmt.Count
            total = total + CDbl(aryLodAmt.Item(i))
            i = i + 1
        Loop
        Me.lblAddAmount.Text = total
        txtProcessed.Text = 0

    End Sub

    Private Sub txtProcessed_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtProcessed.LostFocus
        If CDbl(txtProcessed.Text) > CDbl(Me.txtOutstanding.Text) Then
            MsgBox("Processed cannot be more Outstanding", MsgBoxStyle.Information)
            txtProcessed.Text = "0"
        Else
        End If
    End Sub

    Private Sub txtProcessed_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtProcessed.TextChanged

    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click




        Dim con As New SqlClient.SqlConnection
        con.ConnectionString = cont_string
        Dim i As Integer = 0, totalAdded As Double = 0
        aryLodAmt.TrimToSize()
        aryLodID.TrimToSize()
        Do While i < aryLodAmt.Count
            totalAdded = totalAdded + Format(CDbl(aryLodAmt.Item(i)), "##.00")
            i = i + 1
        Loop


        If (lodgmentAmt - Format(totalAdded, "##.00")) > 0 Then

            MsgBox("There is More Un-Added Upload", MsgBoxStyle.Information)
            Exit Sub

        Else
        End If
    


        If (CDbl(Format(lodgmentAmt, "##.00")) - CDbl(Format(totalAdded, "##.00"))) <> 0 Then

            MsgBox("Uploaded is not equal to total Added" & CDbl(Format(lodgmentAmt, "##.00")) & "   " & CDbl(Format(totalAdded, "##.00")), MsgBoxStyle.Information)
            Exit Sub

        Else
        End If



        i = 0
        con.Open()
        Do While i < aryLodID.Count

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_updatelodgement", con)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add("@lodgmentID", SqlDbType.Int)
            myCommand.Parameters("@lodgmentID").Value = CInt(aryLodID.Item(i))

            myCommand.Parameters.Add("@UpdateAmt", SqlDbType.Decimal)
            myCommand.Parameters("@UpdateAmt").Value = CDbl(aryLodAmt.Item(i))

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ProcessDate", SqlDbType.DateTime))
            myCommand.Parameters("@ProcessDate").Value = processDate

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UStatus", SqlDbType.Int))
            myCommand.Parameters("@UStatus").Value = 1

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Narration", SqlDbType.VarChar))
            myCommand.Parameters("@Narration").Value = ""


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Comment", SqlDbType.VarChar))
            myCommand.Parameters("@Comment").Value = "System Update"


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
            ' myCommand.Parameters("@User").Value = UName
            myCommand.Parameters("@User").Value = UName

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ClientID", SqlDbType.VarChar))
            myCommand.Parameters("@ClientID").Value = ""


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@batchRef", SqlDbType.VarChar))
            myCommand.Parameters("@batchRef").Value = batchRef





            myCommand.ExecuteNonQuery()










            i = i + 1
        Loop



        Dim myCmd As SqlClient.SqlCommand = New SqlClient.SqlCommand("update tblMLUpdate set status = 1 where intLodgementID = '" & CInt(lblintLodgmentID.Text) & "' and txtbatchref = '" & batchRef & "'", con)
        myCmd.CommandTimeout = 1000
        myCmd.CommandType = CommandType.Text

        myCmd.ExecuteNonQuery()

        con.Close()

        MsgBox("Updated Successfully", MsgBoxStyle.Information)
        Me.Close()
      







    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Dim i As Integer = 0, totalAdded As Double
        Do While i < aryLodAmt.Count
            totalAdded = totalAdded + CDbl(aryLodAmt.Item(i))
            i = i + 1
        Loop
        Me.lblAmount.Text = CDbl(Me.lblAmount.Text) + totalAdded
        Me.lblAddAmount.Text = CDbl(Me.lblAddAmount.Text) - totalAdded
        Me.txtProcessed.Text = "0"
        aryLodAmt.Clear()
        Me.aryLodID.Clear()
    End Sub
End Class