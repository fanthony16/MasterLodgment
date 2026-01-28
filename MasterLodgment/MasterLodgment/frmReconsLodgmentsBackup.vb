Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmReconsLodgments
    Dim dsUser As New DataSet
    Private Sub DataGrid1_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs)

    End Sub

    Private Sub frmReconsLodgments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



    End Sub

    Private Sub loadInterest(ByVal id As Integer)


        Dim dtUser As New DataTable
        Try
            Dim newCall As New frmLodgmentSnapShot
            dsUser = newCall.getInterest(id)
            dtUser = dsUser.Tables("tblContributionInterest")
            If dtUser.Rows.Count = 0 Then
                Me.gridInterest.SetDataBinding(dsUser, "tblContributionInterest")
                Exit Sub
            Else
            End If
            Me.gridInterest.SetDataBinding(dsUser, "tblContributionInterest")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblContributionInterest"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn



            With aCol0
                .MappingName = "AmountCalculated"
                .HeaderText = "Interest Calculated"
                .Alignment = HorizontalAlignment.Right
                .Width = 100
                .Format = ("###,0##.00")
            End With

            With aCol1

                .MappingName = "dteDate"
                .HeaderText = "Date"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .Format = "MM-dd-yyyy"

            End With




            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)




            End With
            
            If gridDetails.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridDetails.TableStyles.Add(aGridTableStyle)
                

            Else

            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try




    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        showreport(txtProcessDate.Text)

    End Sub

    Public Sub showreport(ByVal startDate As Date)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim ireport As New reconsMovement
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.LodgmentViewer.ReportSource = ireport

        sField.ParameterFieldName = "@processDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)

        LodgmentViewer.ParameterFieldInfo = pFields

    End Sub









    Private Sub chkClients_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkClients.CheckedChanged

        If Me.chkClients.Checked = True Then

            txtClientName.Enabled = True

        ElseIf Me.chkClients.Checked = False Then

            txtClientName.Text = ""
            txtClientName.Enabled = False

        End If

    End Sub

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        Dim lodgmentCore As New ReconLodgments

        Try

            If Me.chkClients.Checked = True Then
                dsUser = lodgmentCore.getLodgments(cont_string, Me.txtStartDate.Text, txtEndDate.Text, CInt(Me.lblClientID.Text))
            ElseIf Me.chkClients.Checked = False Then
                dsUser = lodgmentCore.getLodgments(cont_string, Me.txtStartDate.Text, txtEndDate.Text, 0)
            End If


            Me.gridLodgments.SetDataBinding(dsUser, "ContributionControl")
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

            With aCol0
                .MappingName = "intLodgmentID"
                .HeaderText = "Logdment ID"
            End With
            With aCol1
                .MappingName = "ClientName"
                .HeaderText = "Employer Name"
                .Alignment = HorizontalAlignment.Left
                .Width = 200
            End With
            With aCol2
                .MappingName = "MainLodgment"
                .HeaderText = "Lodgment Amount"
                .Alignment = HorizontalAlignment.Right
                .Width = 100
                .Format = ("###,0##.00")
            End With
            With aCol3

                .MappingName = "MainValueDate"
                .HeaderText = "ValueDate"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .Format = "MM-dd-yyyy"

            End With
            With aCol4
                .MappingName = "ValueDate"
                .HeaderText = "MovementDate"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                .Format = "MM-dd-yyyy"
            End With
            With aCol5
                .MappingName = "ReconsAmount"
                .HeaderText = "Movement Amount"
                .Width = 100
                .Alignment = HorizontalAlignment.Right
                .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With

            With aCol6
                .MappingName = "Processed"
                .HeaderText = "Processed"
                .Alignment = HorizontalAlignment.Right
                .Width = 100
                .Format = ("###,0##.00")
            End With

            With aCol7
                .MappingName = "OutStanding"
                .HeaderText = "OutStanding"
                .Alignment = HorizontalAlignment.Right
                .Width = 100
                .Format = ("###,0##.00")
            End With


            With aGridTableStyle.GridColumnStyles

                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
                .Add(aCol4)
                .Add(aCol5)
                .Add(aCol6)
                .Add(aCol7)

            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If gridLodgments.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridLodgments.TableStyles.Add(aGridTableStyle)
                ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

                '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

            Else

            End If
            'conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

    Private Sub gridLodgments_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridLodgments.CurrentCellChanged

        Dim dtUser As New DataTable
        Dim row As Integer = gridLodgments.CurrentRowIndex


        Try

            If gridLodgments.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            loadInterest(CInt(gridLodgments.Item(row, 0).ToString))
            Dim newCall As New frmLodgmentSnapShot
            dsUser = newCall.getDetails(gridLodgments.Item(row, 0).ToString, Date.Now, Date.Now, 1, 0, 0, 0)

            ' Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            dtUser = dsUser.Tables("LogdeProcessedDetaill")


            If dtUser.Rows.Count = 0 Then
                ' MsgBox(" No Records Found ", MsgBoxStyle.Information)
                Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
                Exit Sub
            Else
            End If
            'For i = 0 To dtUser.Rows.Count - 1
            '    ttotal = ttotal + (dtUser.Rows(i).Item(2))
            'Next
            'gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            'gridDetails.AlternatingBackColor = Color.LightGray


            Me.gridDetails.SetDataBinding(dsUser, "LogdeProcessedDetaill")


            ' DataGrid1.SetDataBinding(dsUser, "ContributionControl")

            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "LogdeProcessedDetaill"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn



            With aCol0
                .MappingName = "Uploaded Amount"
                .HeaderText = "Uploaded Amount"
                .Alignment = HorizontalAlignment.Right
                .Width = 100
                '   .TextBox.Enabled = True
                .Format = ("###,0##.00")
            End With
            With aCol1

                .MappingName = "Upload Date"
                .HeaderText = "Upload Date"
                .Width = 100
                .Alignment = HorizontalAlignment.Center
                .Format = "MM-dd-yyyy"

            End With
            With aCol2
                .MappingName = "Contribution Month"
                .HeaderText = "Contribution Month"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                '.Format = "MM-dd-yyyy"
            End With
            With aCol3
                .MappingName = "Schedule Location"
                .HeaderText = "Schedule Location"
                .Width = 100
                .Alignment = HorizontalAlignment.Left
                '.TextBox.Enabled = True
                '.Format = ("###,0##.00")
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
            If gridDetails.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridDetails.TableStyles.Add(aGridTableStyle)
                ' DataGrid1.TableStyles(0).AlternatingBackColor = Color.Aqua

                '    DataGrid1.TableStyles(0).BackColor = Color.LightGray

            Else

            End If
            'conn.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try





    End Sub

    Private Sub txtClientName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtClientName.LostFocus

        Dim empList As New frmInternalControl
        Dim i As Integer
        For i = 0 To empList.get_employers(Me.txtClientName.Text).Rows.Count - 1
            Me.cbClients.Items.Add(empList.get_employers(Me.txtClientName.Text).Rows(i).Item(1))
        Next

    End Sub


    Private Sub cbClients_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbClients.SelectedIndexChanged

        Dim dtUser As New DataTable
        Dim empList As New frmInternalControl
        Try
            dtUser = empList.get_employers(LTrim(RTrim(Me.cbClients.Text)))
            lblClientID.Text = dtUser.Rows(0).Item(0)
        Catch ex As Exception
        Finally
            dtUser = Nothing
        End Try


    End Sub

    Private Sub gridLodgments_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridLodgments.LostFocus



    End Sub

   
    Private Sub gridLodgments_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridLodgments.Navigate



    End Sub
End Class