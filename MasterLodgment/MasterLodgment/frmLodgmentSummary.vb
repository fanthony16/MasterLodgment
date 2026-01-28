Imports System.Text
Public Class frmLodgmentSummary
    Dim SaveData As New DataTable
    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        'load_grid()
        load_grid_new()
    End Sub
    Private Sub load_grid_new()

        Dim mycmd As New SqlClient.SqlCommand
        Dim con As New SqlClient.SqlConnection
        Dim dsUser As DataSet
        Dim dtUser As New DataTable
        con.ConnectionString = cont_string
        con.Open()
        mycmd = con.CreateCommand
        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        MyDataAdapter = New SqlClient.SqlDataAdapter("ml_sp_getlodgementSummary", con)
        MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure


        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date1", _
             SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date1").Value = txtStartDate.Text


        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@date2", _
            SqlDbType.DateTime))
        MyDataAdapter.SelectCommand.Parameters("@date2").Value = txtEndDate.Text



        dsUser = New DataSet()
        MyDataAdapter.Fill(dsUser, "lodgementSummary")
        dtUser = dsUser.Tables("lodgementSummary")

        'DataGrid1.SetDataBinding(dsUser, "lodgementSummary")

        SaveData = dtUser

        DataGrid1.SetDataBinding(dsUser, "lodgementSummary")
        Dim aGridTableStyle As New DataGridTableStyle
        aGridTableStyle.MappingName = "lodgementSummary"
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

        With aCol0
            .MappingName = "LocalAmount"
            .HeaderText = "Remitted Amount"
            .Width = 100
            .Alignment = HorizontalAlignment.Right
            .Format = ("###,0##.00")
        End With

        With aCol1
            .MappingName = "Description"
            .HeaderText = "Naration"
            .Width = 100
            .Alignment = HorizontalAlignment.Left
        End With

        With aCol2
            .MappingName = "CSD_Schedule"
            .HeaderText = "Schedule Status"
            .Width = 30
            .Alignment = HorizontalAlignment.Center
        End With

        With aCol3
            .MappingName = "CSV_Verification"
            .HeaderText = "CSV Status"
            .Width = 30
            .Alignment = HorizontalAlignment.Left
        End With


        With aCol4
            .MappingName = "Reversals"
            .HeaderText = "Reversals"
            .Width = 100
            .Alignment = HorizontalAlignment.Right
            .Format = ("###,0##.00")
        End With

        With aCol5
            .MappingName = "Refunds"
            .HeaderText = "Refunds"
            .Width = 100
            .Alignment = HorizontalAlignment.Right
            .Format = ("###,0##.00")
        End With
        With aCol6
            .MappingName = "Processed_Fund"
            .HeaderText = "Processed Amount"
            .Width = 100
            .Alignment = HorizontalAlignment.Right
            .Format = ("###,0##.00")

        End With

        With aCol7
            .MappingName = "Oustanding"
            .HeaderText = "UnProcessed Amount"
            .Width = 100
            .Alignment = HorizontalAlignment.Right
            .Format = ("###,0##.00")

        End With

        With aCol8
            .MappingName = "ValueDate"
            .HeaderText = "ValueDate"
            .Width = 100
            .Alignment = HorizontalAlignment.Center


        End With
        With aCol9
            .MappingName = "ID_journaldetail"
            .HeaderText = "Lodgment ID"
            .Width = 100
            .Alignment = HorizontalAlignment.Left


        End With


        With aGridTableStyle.GridColumnStyles

            .Add(aCol1)
            .Add(aCol2)
            .Add(aCol3)
            .Add(aCol4)
            .Add(aCol5)
            .Add(aCol0)
            .Add(aCol6)
            .Add(aCol7)
            .Add(aCol8)
            .Add(aCol9)

        End With
        '
        ' Add the GridColumnStyles to the aGridTableStyle.
        '
        If DataGrid1.TableStyles.Count <= 0 Then
            DataGrid1.TableStyles.Add(aGridTableStyle)
        Else
        End If

        Dim tlodge As Double, tsch As Double, tcsv As Double, trev As Double, trefund As Double, tproces As Double, toutsta As Double
        tlodge = 0
        tsch = 0
        tcsv = 0
        trev = 0
        trefund = 0
        tproces = 0
        toutsta = 0
        Dim i As Integer = 0

        txtlodgmentCount.Text = dtUser.Rows.Count
        Do While i < dtUser.Rows.Count

            tlodge = tlodge + (dtUser.Rows(i).Item(0))
            Dim sch As String
            ' sch = (dtUser.Rows(i).Item(2)).ToString

            'If dtUser.Rows(i).Item(2).Equals(DBNull.Value) Then
            '    tsch = tsch + 1
            'Else
            'End If

            If dtUser.Rows(i).Item(2).Equals(DBNull.Value) Then
                tsch = tsch + 1
            Else
            End If

            tcsv = tcsv + (dtUser.Rows(i).Item(3))
            trev = trev + (dtUser.Rows(i).Item(4))
            trefund = trefund + (dtUser.Rows(i).Item(5))
            tproces = tproces + (dtUser.Rows(i).Item(6))
            toutsta = toutsta + (dtUser.Rows(i).Item(7))

            i = i + 1

        Loop
        '  MsgBox("" & trefund & " " & tlodge & " " & (trefund / tlodge) * 100)

        Me.percentRefund.Text = ((trefund / tlodge) * 100).ToString("##.0000") & " %"
        Me.percentReversal.Text = ((trev / tlodge) * 100).ToString("##.0000") & " %"
        Me.percentProcesssed.Text = ((tproces / tlodge) * 100).ToString("##.0000") & " %"
        Me.percentOutstanding.Text = ((toutsta / tlodge) * 100).ToString("##.0000") & " %"


        Me.txtTLodgement.Text = tlodge.ToString("N###,0##.00")
        Me.txtTReversal.Text = trev.ToString("N###,0##.00")
        Me.txtTRefund.Text = trefund.ToString("N###,0##.00")
        Me.txtTProcessed.Text = tproces.ToString("N###,0##.00")
        Me.txtTOustanding.Text = toutsta.ToString("N###,0##.00")
        Me.txtOutCSV.Text = Me.txtlodgmentCount.Text - tcsv
        Me.txtOutSch.Text = tsch


        con.Close()
        con = Nothing


    End Sub

    Private Sub load_grid()
        Dim sql As String = ""
        Dim ttotal As Double = 0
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
            'sql = "select  LocalAmount,Description,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding,ValueDate from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' "


            sql = "select  LocalAmount,Description,CSD_Schedule,CSV_Verification,Reversals,Refunds,Processed_Fund,Oustanding,ValueDate from ContributionControl where day(ValueDate) >= '" & CDate((Me.txtStartDate.Text)).Day & "' and month(ValueDate) >= '" & Month(txtStartDate.Text) & "' and year(ValueDate) >= '" & Year(txtStartDate.Text) & "' and day(ValueDate) <= '" & CDate((Me.txtEndDate.Text)).Day & "' and month(ValueDate) <= '" & Month(txtEndDate.Text) & "' and year(ValueDate) <= '" & Year(txtEndDate.Text) & "' "




            Dim rs As New ADODB.Recordset, daTitles As New OleDb.OleDbDataAdapter, tlodge As Double, tsch As Double, tcsv As Double, trev As Double, trefund As Double, tproces As Double, toutsta As Double

            tlodge = 0
            tsch = 0
            tcsv = 0
            trev = 0
            trefund = 0
            tproces = 0
            toutsta = 0

            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")
            If dtUser.Rows.Count = 0 Then
                MsgBox("No Record Available...")
                DataGrid1.SetDataBinding(dsUser, "ContributionControl")
                Exit Sub
            End If
            Me.txtlodgmentCount.Text = dtUser.Rows.Count
            For i = 0 To dtUser.Rows.Count - 1
                tlodge = tlodge + (dtUser.Rows(i).Item(0))
                Dim sch As String
                sch = (dtUser.Rows(i).Item(2)).ToString
                'If sch.Contains("") Then
                If dtUser.Rows(i).Item(2).Equals(DBNull.Value) Then
                    tsch = tsch + 1
                Else
                    'DBNull.Value
                End If


                ' tsch = tsch + (dtUser.Rows(i).Item(2))
                tcsv = tcsv + (dtUser.Rows(i).Item(3))
                trev = trev + (dtUser.Rows(i).Item(4))
                trefund = trefund + (dtUser.Rows(i).Item(5))
                tproces = tproces + (dtUser.Rows(i).Item(6))
                toutsta = toutsta + (dtUser.Rows(i).Item(7))
            Next
            DataGrid1.SetDataBinding(dsUser, "ContributionControl")
            Me.txtTLodgement.Text = tlodge.ToString("N###,0##.00")
            Me.txtTReversal.Text = trev.ToString("N###,0##.00")
            Me.txtTRefund.Text = trefund.ToString("N###,0##.00")
            Me.txtTProcessed.Text = tproces.ToString("N###,0##.00")
            Me.txtTOustanding.Text = toutsta.ToString("N###,0##.00")
            Me.txtOutCSV.Text = Me.txtlodgmentCount.Text - tcsv
            'Me.txtOutSch.Text = Me.txtlodgmentCount.Text - tsch
            Me.txtOutSch.Text = tsch
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub
    
    Private Sub btnSummary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim v As New frmSummaryReport
        v.ShowDialog(Me)
    End Sub





    Private Sub frmLodgmentSummary_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


    End Sub

    Private Sub btnLoad_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoad.MouseHover
        Me.ToolTip1.SetToolTip(btnLoad, "Search")
    End Sub

   

    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked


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

                Dim str As New StringBuilder
                'Dim i As Integer = 0

                myWriter.Write(SaveData.Columns(0).ColumnName & ",")
                myWriter.Write(SaveData.Columns(1).ColumnName & ",")
                myWriter.Write(SaveData.Columns(2).ColumnName & ",")

                myWriter.Write(SaveData.Columns(3).ColumnName & ",")
                myWriter.Write(SaveData.Columns(4).ColumnName & ",")
                myWriter.Write(SaveData.Columns(5).ColumnName & ",")
                myWriter.Write(SaveData.Columns(6).ColumnName & ",")


                myWriter.Write(SaveData.Columns(7).ColumnName & ",")
                myWriter.Write(SaveData.Columns(8).ColumnName)
               

                myWriter.Write(myWriter.NewLine)

                i = 0
                Do While i < SaveData.Rows.Count

                    myWriter.Write(SaveData.Rows(i).Item("LocalAmount").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Description").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Schedule Status").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("CSV Status").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Reversals").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Refunds").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Processed_Fund").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("Oustanding").ToString() & ",")
                    myWriter.Write(SaveData.Rows(i).Item("ValueDate").ToString())

                    myWriter.Write(myWriter.NewLine)

                    i = i + 1
                Loop

                myWriter.Close()
                MsgBox("Record Exported Successfully")

            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If



            '    myStream = saveFileDialog1.OpenFile()
            '    Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)
            '        Dim col As Integer = SaveData.Columns.Count
            '        'Dim dt As DataTable = dsUser.Tables(0)
            '        Dim dt As DataTable = SaveData
            '        Dim myString As New StringBuilder

            '        Dim j As Integer = 0
            '        Do While j < dt.Rows.Count
            '            Do While i < col

            '                If IsDBNull(dt.Rows(j).Item(i)) = False Then
            '                    myWriter.Write(dt.Rows(j).Item(i).ToString())
            '                End If

            '                If i < col - 1 Then
            '                    myWriter.Write(",")
            '                End If
            '                i = i + 1
            '            Loop
            '            myWriter.Write(myWriter.NewLine)
            '            i = 0
            '            j = j + 1
            '        Loop
            '        myWriter.Close()
            '        MsgBox("Record Exported Successfully")
            '        'ProgressBar.Value = 100
            '        'Timer1.Stop()
            '    End Using

            '    If (myStream IsNot Nothing) Then
            '        myStream.Close()
            '    End If
            'End If




    End Sub

    Private Sub txtTReversal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTReversal.TextChanged

    End Sub

    Private Sub txtTRefund_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTRefund.TextChanged

    End Sub

    Private Sub Label7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label7.Click

    End Sub
End Class