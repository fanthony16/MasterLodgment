Imports System.Text
Public Class frmDataCorrectionReport
    Dim SaveData As New DataTable
    Private Sub btnShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnShow.Click

        Try



            'If Me.rdDIndividual.Checked = True And Me.cbUsers.SelectedIndex = -1 Then

            '    MsgBox("Please Select Expected User Name", MsgBoxStyle.Information)
            '    Exit Sub
            'Else
            'End If

            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_Midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()





            If Me.rdSummary.Checked = True Then

                command.Connection = conn
                command.CommandText = "ml_sp_dataUpdateReport"
                command.CommandType = CommandType.StoredProcedure


                'command.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
                'command.Parameters("@User").Value = ""

                command.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
                command.Parameters("@StartDate").Value = CDate(Me.txtDate.Text)

                command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
                command.Parameters("@Status").Value = "S"

                daUser.SelectCommand = command
                daUser.Fill(dsUser, "tblDataUpdate")
                dtUser = dsUser.Tables("tblDataUpdate")
                SaveData = dtUser
                DataGrid2.SetDataBinding(dsUser, "tblDataUpdate")
                Dim aGridTableStylee As New DataGridTableStyle
                aGridTableStylee.MappingName = "tblDataUpdate"

                Dim aCol0 As New DataGridTextBoxColumn
                Dim aCol1 As New DataGridTextBoxColumn
                With aCol0
                    .MappingName = "txtuser"
                    .HeaderText = "User Name"
                    .Width = 250
                    .ReadOnly = True
                End With
                With aCol1
                    .MappingName = "RecordCount"
                    .HeaderText = "Record Count"
                    .Width = 250
                    .ReadOnly = True

                End With
                With aGridTableStylee.GridColumnStyles
                    .Add(aCol0)
                    .Add(aCol1)

                End With
                '
                ' Add the GridColumnStyles to the aGridTableStyle.
                '
                If DataGrid2.TableStyles.Count <= 0 Then
                    aGridTableStylee.AlternatingBackColor = Color.LightGray
                    DataGrid2.TableStyles.Add(aGridTableStylee)
                Else
                End If

                Me.DataGrid3.Visible = False
                Me.DataGrid2.Visible = True
                Me.DataGrid1.Visible = False




            ElseIf Me.rdDIndividual.Checked = True Then

                command.Connection = conn
                command.CommandText = "ml_sp_dataUpdateReport"
                command.CommandType = CommandType.StoredProcedure

                'command.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
                'command.Parameters("@User").Value = Me.cbUsers.SelectedValue.ToString

                command.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
                command.Parameters("@StartDate").Value = CDate(Me.txtDate.Text)

                command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
                command.Parameters("@Status").Value = "D"


                daUser.SelectCommand = command
                daUser.Fill(dsUser, "tblDataUpdateDetails")
                dtUser = dsUser.Tables("tblDataUpdateDetails")
                SaveData = dtUser
                DataGrid1.SetDataBinding(dsUser, "tblDataUpdateDetails")
                Dim aGridTableStyle As New DataGridTableStyle
                aGridTableStyle.MappingName = "tblDataUpdateDetails"

                Dim aCol0 As New DataGridTextBoxColumn
                Dim aCol1 As New DataGridTextBoxColumn
                Dim aCol2 As New DataGridTextBoxColumn
                Dim aCol3 As New DataGridTextBoxColumn
                Dim aCol4 As New DataGridTextBoxColumn
                Dim aCol5 As New DataGridTextBoxColumn


                With aCol0
                    .MappingName = "txtuser"
                    .HeaderText = "User Name"
                    .Width = 250
                    .ReadOnly = True
                End With
                With aCol1
                    .MappingName = "txtidno"
                    .HeaderText = "txtidno"
                    .Width = 250
                    .ReadOnly = True

                End With
                With aCol2
                    .MappingName = "txtrequiredfield"
                    .HeaderText = "Required Field"
                    .Width = 250
                    .ReadOnly = True

                End With
                With aCol3
                    .MappingName = "txtNewValue"
                    .HeaderText = "Updated Value"
                    .Width = 250
                    .ReadOnly = True

                End With

                With aCol3
                    .MappingName = "NearestMinute"
                    .HeaderText = "Nearest Minute"
                    .Width = 250
                    .ReadOnly = True

                End With

                With aCol5
                    .MappingName = "Seconds"
                    .HeaderText = "Seconds"
                    .Width = 250
                    .ReadOnly = True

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
                    aGridTableStyle.AlternatingBackColor = Color.LightGray
                    DataGrid1.TableStyles.Add(aGridTableStyle)
                Else
                End If
                Dim k As Integer = 0, totalRecount As Integer
                Do While k < dtUser.Rows.Count
                    totalRecount = totalRecount + 1
                    k = k + 1
                Loop
                Me.lbltotalRecord.Text = "Total Record Updated is " & totalRecount.ToString
                Me.lbltotalRecord.Visible = True

                Me.DataGrid3.Visible = False
                Me.DataGrid2.Visible = False
                Me.DataGrid1.Visible = True


            ElseIf Me.rdFieldCount.Checked = True Then

                command.Connection = conn
                command.CommandText = "ml_sp_dataUpdateReport"
                command.CommandType = CommandType.StoredProcedure

                'command.Parameters.Add(New SqlClient.SqlParameter("@User", SqlDbType.VarChar))
                'command.Parameters("@User").Value = Me.cbUsers.SelectedValue.ToString

                command.Parameters.Add(New SqlClient.SqlParameter("@StartDate", SqlDbType.DateTime))
                command.Parameters("@StartDate").Value = CDate(Me.txtDate.Text)

                command.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.VarChar))
                command.Parameters("@Status").Value = "C"


                daUser.SelectCommand = command
                daUser.Fill(dsUser, "tblDataUpdateDetails")
                dtUser = dsUser.Tables("tblDataUpdateDetails")
                SaveData = dtUser
                DataGrid3.SetDataBinding(dsUser, "tblDataUpdateDetails")
                Dim aGridTableStyle As New DataGridTableStyle
                aGridTableStyle.MappingName = "tblDataUpdateDetails"

                Dim aCol0 As New DataGridTextBoxColumn
                Dim aCol1 As New DataGridTextBoxColumn
                Dim aCol2 As New DataGridTextBoxColumn
                Dim aCol3 As New DataGridTextBoxColumn
                Dim aCol4 As New DataGridTextBoxColumn
               

                With aCol0
                    .MappingName = "txtuser"
                    .HeaderText = "User Name"
                    .Width = 250
                    .ReadOnly = True
                End With
                With aCol1
                    .MappingName = "txtidno"
                    .HeaderText = "txtidno"
                    .Width = 250
                    .ReadOnly = True

                End With
                With aCol2
                    .MappingName = "FieldsCount"
                    .HeaderText = "Fields Count"
                    .Width = 250
                    .ReadOnly = True

                End With
                With aCol3
                    .MappingName = "NearestMinutes"
                    .HeaderText = "Time in Minutes"
                    .Width = 250
                    .ReadOnly = True

                End With

                With aCol4
                    .MappingName = "TotalSeconds"
                    .HeaderText = "Time in Seconds"
                    .Width = 250
                    .ReadOnly = True

                End With

            

                With aGridTableStyle.GridColumnStyles

                    .Add(aCol0)
                    .Add(aCol1)
                    .Add(aCol2)
                    .Add(aCol3)
                    .Add(aCol4)


                End With
                '
                ' Add the GridColumnStyles to the aGridTableStyle.
                '
                If DataGrid3.TableStyles.Count <= 0 Then
                    aGridTableStyle.AlternatingBackColor = Color.LightGray
                    DataGrid3.TableStyles.Add(aGridTableStyle)
                Else
                End If
                Dim k As Integer = 0, totalRecount As Integer
                Do While k < dtUser.Rows.Count
                    totalRecount = totalRecount + 1
                    k = k + 1
                Loop
                Me.lbltotalRecord.Text = "Total Record Updated is " & totalRecount.ToString
                Me.lbltotalRecord.Visible = True

                Me.DataGrid3.Visible = True
                Me.DataGrid2.Visible = False
                Me.DataGrid1.Visible = False


            End If

            conn.Close()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub frmDataCorrectionReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.rdSummary.Checked = True
        populateUser()

    End Sub
    Private Sub saveRecord()


        If SaveData.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)
                Dim col As Integer = SaveData.Columns.Count
                'Dim dt As DataTable = dsUser.Tables(0)
                Dim dt As DataTable = SaveData
                Dim myString As New StringBuilder

                Dim j As Integer = 0
                Do While j < dt.Rows.Count
                    Do While i < col

                        If IsDBNull(dt.Rows(j).Item(i)) = False Then
                            myWriter.Write(dt.Rows(j).Item(i).ToString())
                        End If

                        If i < col - 1 Then
                            myWriter.Write(",")
                        End If
                        i = i + 1
                    Loop
                    myWriter.Write(myWriter.NewLine)
                    i = 0
                    j = j + 1
                Loop
                myWriter.Close()
                MsgBox("Record Exported Successfully")
                'ProgressBar.Value = 100
                'Timer1.Stop()
            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If

    End Sub
    Private Sub populateUser()

        Dim i As Integer = 0
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower_Midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        Me.cbUsers.Items.Clear()
        Try
            command = conn.CreateCommand
            command.CommandText = "SELECT distinct txtuser  FROM tblDataUpdate order by txtuser"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblDataUpdate")
            dtUser = dsUser.Tables("tblDataUpdate")
            For i = 0 To dtUser.Rows.Count - 1
                cbUsers.DataSource = dtUser
                cbUsers.DisplayMember = "txtuser"
                cbUsers.ValueMember = "txtuser"

                cbUsers.SelectedIndex = -1
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()





    End Sub

    Private Sub rdSummary_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdSummary.CheckedChanged
        Me.Label1.Enabled = False
        Me.cbUsers.Enabled = False
        Me.cbUsers.SelectedIndex = -1
        Me.lbltotalRecord.Visible = False

    End Sub

    Private Sub rdDIndividual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdDIndividual.CheckedChanged

        Me.Label1.Enabled = True
        Me.cbUsers.Enabled = True

    End Sub

    Private Sub DataGrid2_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles DataGrid2.Navigate

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        saveRecord()
    End Sub
End Class