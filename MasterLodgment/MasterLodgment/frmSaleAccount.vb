Public Class frmSaleAccount
    Dim lblID As New ArrayList
    Dim lblUnmappedIDs As New ArrayList

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        get_client()
    End Sub

    Private Sub txtSearch_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearch.LostFocus
        If Me.txtSearch.Text = "" Then
            'MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtSearch.Text = UCase(txtSearch.Text)
        Me.txtRowNo.Text = ""
        ' get_client()
    End Sub
    Private Sub get_client()


        Dim emp As String = ""
        Dim Sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try

            cmdUser = conn.CreateCommand
            If Len(Me.txtSearch.Text) > 0 Then
                emp = "%" & Me.txtSearch.Text & "%"
                Sql = "SELECT (cast (0 as bit)) as BoolColumn,pkiClientID, txtClientName  FROM SaleAccount where txtClientName like '" & emp & "' and teamCode is null order by txtClientName"

            ElseIf Len(Me.txtRowNo.Text) > 0 Then
                emp = "top" & " " & txtRowNo.Text
                Sql = "select " & " " & emp & " " & "(cast (0 as bit)) as BoolColumn,pkiClientID, txtClientName from saleaccount where teamCode is null order by txtClientName"

            End If

            cmdUser.CommandText = Sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "SaleAccount")
            dtUser = dsUser.Tables("SaleAccount")
            DataGrid1.SetDataBinding(dsUser, "SaleAccount")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "SaleAccount"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn



            'Employer_Code
            Dim boolCol As New DataGridBoolColumn
            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With


            With aCol0
                .MappingName = "pkiClientID"
                .HeaderText = "Client ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "txtClientName"
                .HeaderText = "Client's Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left

            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid1.TableStyles.Count <= 0 Then
                DataGrid1.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()



    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub txtRowNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRowNo.LostFocus
        If Me.txtRowNo.Text = "" Then
            'MsgBox("Info. is required...")
            Exit Sub
        End If
        'Me.txtSearch.Text = UCase(txtSearch.Text)
        Me.txtSearch.Text = ""
    End Sub

   
    Private Sub frmSaleAccount_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim arrteam As New ArrayList
        Dim i As Integer = 0
        arrteam = getTeamhead()
        Do While i < arrteam.Count
            cbTeam.Items.Add(arrteam.Item(i))
            i = i + 1
        Loop
    End Sub

    Private Sub cbTeam_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbTeam.SelectedIndexChanged
        Me.lblTeamID.Text = geteamID(Me.cbTeam.Text)
        load_grid()
    End Sub

    Public Sub load_grid()
        Try
            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim i As Integer = 0
            cmdUser = conn.CreateCommand

            ' sql = "select * from saleaccount where isEnrolled = '1' and teamCode = '" & Me.lblTeamID.Text & "'"
            sql = "select (cast (0 as bit)) as BoolColumn,* from saleaccount where teamCode = '" & Me.lblTeamID.Text & "'"

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "SaleAccount")
            dtUser = dsUser.Tables("SaleAccount")

            Me.lbltotalAssigned.Text = dtUser.Rows.Count
            DataGrid2.SetDataBinding(dsUser, "SaleAccount")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "SaleAccount"
            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn


            Dim boolCol As New DataGridBoolColumn
            With boolCol
                .MappingName = "BoolColumn"
                .HeaderText = "Select"
                .AllowNull = True
                .Width = 50
            End With


            With aCol0
                .MappingName = "pkiClientID"
                .HeaderText = "Client ID"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With

            With aCol1
                .MappingName = "txtClientName"
                .HeaderText = "Client's Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With
            With aCol2
                .MappingName = "txtAddress"
                .HeaderText = "HQ Address"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With
            With aCol3
                .MappingName = "txtEMailAddress"
                .HeaderText = "Email Address"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With

            With aCol4
                .MappingName = "txtContactName"
                .HeaderText = "Contact Name"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With
            With aCol5
                .MappingName = "txtContactEmail"
                .HeaderText = "Email Address"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With
            With aCol6
                .MappingName = "txtContactPhone"
                .HeaderText = "Contact Phone"
                .Width = 300
                .Alignment = HorizontalAlignment.Left
                .ReadOnly = True
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(boolCol)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If DataGrid2.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                DataGrid2.TableStyles.Add(aGridTableStyle)
            Else
            End If
            conn.Close()

        
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        If Me.lblTeamID.Text = "" Or cbLocation.Text = "" Or cbLocation.Text = "--" Then
            MsgBox("Please Select The Appropriate Information...", MsgBoxStyle.Information, "MasterLodgment")
            Exit Sub
        End If

        lblID.TrimToSize()

        If MsgBox("You have Selected" & " " & lblID.Count & " " & "Rows ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            If lblID.Count <= 0 Then
                Exit Sub
            End If
        Else
            If lblID.Count <= 0 Then
                Exit Sub
            End If

            Exit Sub
        End If



        If MsgBox("Are Sure of the Selected Team Head !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        Else
            Exit Sub
        End If


        Try

            Dim logMtId As Integer = 0
            Dim aridx As Integer = 0
            Do While aridx < lblID.Capacity
                logMtId = lblID(aridx)
                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter

                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon


                myComm.CommandText = "update SaleTeam set Location = '" & Me.cbLocation.Text & "' where Team_Code = '" & CInt(lblTeamID.Text) & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()


                myComm.CommandText = "update SaleAccount set teamCode = '" & Me.lblTeamID.Text & "' where pkiClientID='" & Convert.ToDouble(logMtId) & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()

                aridx = aridx + 1
            Loop


            MsgBox("Master Lodgment Updated...")


            lblID.Clear()
            load_grid()
            get_client()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    Private Sub DataGrid2_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid2.CurrentCellChanged

        
        Dim row As Integer = DataGrid2.CurrentRowIndex
        DataGrid2.Item(row, 0) = True
        If DataGrid2.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If

        Me.lblUnmapID.Text = DataGrid2.Item(row, 1)

        If lblUnmappedIDs.Contains(Me.lblUnmapID.Text) = True Then
            DataGrid2.Item(row, 0) = False
            Dim indx As Integer = lblUnmappedIDs.IndexOf(lblUnmapID.Text)
            lblUnmappedIDs.RemoveAt(indx)
            Exit Sub
        End If
        lblUnmappedIDs.Add(Me.lblUnmapID.Text)


    End Sub
    Private Sub DataGrid2_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGrid2.MouseClick

        If e.Button = Windows.Forms.MouseButtons.Right Then

            Me.ContextMenuStrip1.Show(DataGrid2, e.Location)

        End If

    End Sub

    Private Sub ContextMenuStrip1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ContextMenuStrip1.Click

        Dim frm As New frmContactInfo
        frm.ShowDialog()
        load_grid()



    End Sub

 
    Private Sub ContextMenuStrip1_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles ContextMenuStrip1.Opening

    End Sub

    Private Sub DataGrid2_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid2.Navigate

    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update")
    End Sub

    Private Sub btnSearch_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.MouseHover
        Me.ToolTip1.SetToolTip(btnSearch, "Search")
    End Sub

    Private Sub DataGrid1_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DataGrid1.CurrentCellChanged


        Dim row As Integer = DataGrid1.CurrentRowIndex
        DataGrid1.Item(row, 0) = True
        If DataGrid1.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If

        Me.lblClientID.Text = DataGrid1.Item(row, 1)

        If lblID.Contains(Me.lblClientID.Text) = True Then
            DataGrid1.Item(row, 0) = False
            Dim indx As Integer = lblID.IndexOf(lblClientID.Text)
            lblID.RemoveAt(indx)
            Exit Sub
        End If
        lblID.Add(Me.lblClientID.Text)

    End Sub

    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid1.Navigate

    End Sub

    Private Sub btnDeAllocate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeAllocate.Click


        Me.lblUnmappedIDs.TrimToSize()

        If MsgBox("You have Selected" & " " & lblUnmappedIDs.Count & " " & "Rows ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            If lblUnmappedIDs.Count <= 0 Then
                Exit Sub
            End If
        Else
            If lblUnmappedIDs.Count <= 0 Then
                Exit Sub
            End If

            Exit Sub
        End If



        If MsgBox("Are You Sure You want to De-allocate the Select Account(s) !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
        Else
            Exit Sub
        End If


        Try

            Dim logMtId As Integer = 0
            Dim aridx As Integer = 0
            Do While aridx < lblUnmappedIDs.Capacity
                logMtId = lblUnmappedIDs(aridx)
                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter

                myCon.ConnectionString = cont_string
                myCon.Open()
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon

                myComm.CommandText = "update SaleAccount set teamCode = null where pkiClientID='" & Convert.ToDouble(logMtId) & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()
                myCon.Close()

                aridx = aridx + 1
            Loop


            MsgBox("Master Lodgment Updated...")


            lblID.Clear()
            load_grid()
            lblUnmappedIDs.Clear()
            'get_client()

        Catch ex As Exception

        End Try


    End Sub
End Class