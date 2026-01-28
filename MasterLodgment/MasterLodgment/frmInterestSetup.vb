Public Class frmInterestSetup
    Dim lodgmentCore As New ReconLodgments
    Dim dsUser As New DataSet

    Private Sub frmInterestSetup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        getRates()

    End Sub
    Private Sub getRates()
        Try

            lodgmentCore.connectString = cont_string
            dsUser = lodgmentCore.getRates

            Me.gridRate.SetDataBinding(dsUser, "tblContributionInterestSetup")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblContributionInterestSetup"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridBoolColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            Dim aCol4 As New DataGridTextBoxColumn
            Dim aCol5 As New DataGridTextBoxColumn
            Dim aCol6 As New DataGridTextBoxColumn
            Dim aCol7 As New DataGridTextBoxColumn

            With aCol2
                .MappingName = "ID_Interest"
                .HeaderText = ""
                .Width = 1
            End With
            With aCol0
                .MappingName = "Amount"
                .HeaderText = "Interest Amount"
                .Width = 100
            End With
            With aCol1
                .MappingName = "Status"
                .HeaderText = "Status"
                .Alignment = HorizontalAlignment.Center
                .Width = 50
                .ReadOnly = True
            End With

            With aCol3
                .MappingName = "dteStartDate"
                .HeaderText = "Start Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 50
                .ReadOnly = True
                .Format = "MM-dd-yyyy"
            End With

            With aCol4
                .MappingName = "dteEndDate"
                .HeaderText = "End Date"
                .Alignment = HorizontalAlignment.Center
                .Width = 50
                .ReadOnly = True
                .Format = "MM-dd-yyyy"
            End With

            With aGridTableStyle.GridColumnStyles

                .Add(aCol2)
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol3)
                .Add(aCol4)

            End With

            If gridRate.TableStyles.Count <= 0 Then
                aGridTableStyle.AlternatingBackColor = Color.LightGray
                gridRate.TableStyles.Add(aGridTableStyle)

            Else

            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Try
            Dim chkActive As Integer, chkTillDate

            If Me.chkRate.Checked = True Then
                chkActive = 1
            Else
                chkActive = 0
            End If

            If Me.chkTillDate.Checked = True Then
                chkTillDate = 1
            Else
                chkTillDate = 0
            End If


            lodgmentCore.connectString = cont_string
            lodgmentCore.saveRate(CInt(Me.lblRateID.Text), CDbl(Me.txtRate.Text), Now.Date, CDate(Me.txtStartDate.Text), CDate(Me.txtEndDate.Text), UName, chkActive, chkTillDate)
            txtRate.Text = ""
            Me.chkRate.Checked = False
            Me.chkTillDate.Checked = False
            Me.lblRateID.Text = 0
            getRates()
        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try
        
    End Sub

    Private Sub txtRate_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRate.LostFocus

        If System.Char.IsNumber(Me.txtRate.Text) = False Then

            MsgBox("Enter Numbers Only...")
            txtRate.Text = "0"
            Exit Sub
        Else

        End If


    End Sub

    Private Sub txtRate_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtRate.TextChanged

    End Sub

    Private Sub gridRate_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridRate.CurrentCellChanged


        Dim row As Integer = gridRate.CurrentRowIndex
        Try


            If gridRate.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else

                lodgmentCore.connectString = cont_string
                lblRateID.Text = 0
                lblRateID.Text = gridRate.Item(row, 0).ToString

                dsUser = lodgmentCore.getRates(CInt(gridRate.Item(row, 0)))
                '  MsgBox("" & dsUser.Tables(0).Rows(0).Item(0).ToString)
                Me.txtRate.Text = dsUser.Tables(0).Rows(0).Item(1).ToString

            End If

        Catch ex As Exception

        End Try


    End Sub

    Private Sub gridRate_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridRate.Navigate

       

        

    End Sub

    Private Sub chkRate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRate.CheckedChanged

    End Sub
End Class