Public Class frmTCFMovementDetail

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        If rdDate.Checked = True And Me.txtLogdementID.Text = "" Then
            MsgBox("Please Enter Logdment ID", MsgBoxStyle.Information)
            Exit Sub
        ElseIf rdAll.Checked = True And Me.txtLogdementID.Text = "" Then
            MsgBox("Please Enter Logdment ID", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If
        load_grid_TCFMovementDetail()

    End Sub

    Private Sub load_grid_TCFMovementDetail()

        Dim sql As String = ""
        Dim ttotal As Double = 0
        ' Dim emp As String = "%" & Me.txtLogdementID.Text & "%"
        Dim emp As String = Me.txtLogdementID.Text
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getTCFMovementUpdateDetails", conn)
            myCommand.CommandType = CommandType.StoredProcedure


            If Me.rdDate.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
                myCommand.Parameters("@lodgementID").Value = txtLogdementID.Text


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
                myCommand.Parameters("@All").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
                myCommand.Parameters("@Dialy").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
                myCommand.Parameters("@ByDate").Value = 1

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
                myCommand.Parameters("@rtype").Value = 1



            ElseIf Me.rdAll.Checked = True Then

               
                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
                myCommand.Parameters("@lodgementID").Value = txtLogdementID.Text


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
                myCommand.Parameters("@All").Value = 1


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
                myCommand.Parameters("@Dialy").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
                myCommand.Parameters("@ByDate").Value = 0

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
                myCommand.Parameters("@rtype").Value = 1




            ElseIf Me.rdDaily.Checked = True Then


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
                myCommand.Parameters("@startDate").Value = CDate(txtStartDate.Text)


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
                myCommand.Parameters("@endDate").Value = CDate(txtEndDate.Text)

                myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
                myCommand.Parameters("@lodgementID").Value = ""


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
                myCommand.Parameters("@All").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
                myCommand.Parameters("@Dialy").Value = 1


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
                myCommand.Parameters("@ByDate").Value = 0


                myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
                myCommand.Parameters("@rtype").Value = 1


            Else
            End If

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "TCFMovementProcessedDetaill")
            dtUser = dsUser.Tables("TCFMovementProcessedDetaill")
            DataGrid1.SetDataBinding(dsUser, "TCFMovementProcessedDetaill")

            If dtUser.Rows.Count = 0 Then
                MsgBox(" No Records Found ", MsgBoxStyle.Information)
                DataGrid1.SetDataBinding(dsUser, "TCFMovementProcessedDetaill")
                Exit Sub
            Else
            End If
            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + (dtUser.Rows(i).Item(2))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            DataGrid1.SetDataBinding(dsUser, "TCFMovementProcessedDetaill")
            DataGrid1.AlternatingBackColor = Color.LightGray
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub
End Class