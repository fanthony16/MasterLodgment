Public Class frmParents
Private _inactiveTimeRetriever As cIdleTimeStool
    Public connectedDB As String
    Dim startDate As Date



    Private Sub SMSAnalysisToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' Dim i As New frmSMSAnalysis
        'i.Show()
    End Sub
    Private Sub AddUserToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim j As New frmAddUser
        j.Show()
    End Sub
    Private Sub DepartmentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepartmentToolStripMenuItem.Click

    End Sub
    Private Sub ExitToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem2.Click

        End

    End Sub
    Private Sub ExitToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem1.Click
   ' Me.Hide()
        Dim j As New frmADLogon
        j.Show()
   ' Me.Close()

    End Sub
   Private Sub Application_Idle(ByVal sender As Object, ByVal e As EventArgs)
    ' TODO: Restart the 10-minute timer.
End Sub
    Private Sub frmParents_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

_inactiveTimeRetriever = New cIdleTimeStool
InactivityTimer.Start()

        AddHandler System.Windows.Forms.Application.Idle, AddressOf Application_Idle
        Dim IntCon As New frmConnect
        ' Me.Hide()
        IntCon.ShowDialog(Me)
        ' Me.Close()
        ' Exit Sub
       ' Me.Timer1.Start()
        lblUserName.Text = "Logon User is : " & "" & UCase(UName)
        Me.lblFund.Text = ConnectedDbase

        'g = 0 And 






        If Recons = 1 Then
            mnuReconModule.Visible = True
        Else
            mnuReconModule.Visible = False
        End If


        If scheduleUpdate = 1 Then
            mnuPenaltyReversal.Visible = True
        Else
            mnuPenaltyReversal.Visible = False
        End If


        If uAutoUpdate = 0 Then
            mnuBatchUpdate.Enabled = False
        End If


        If telethonMod = 0 Then
            mnuTelethon.Enabled = False

        End If

        If telethonMod = 1 And accessLevel = 0 Then
            mnuTeleReport.Enabled = False
        End If

        If dataUpdateMod = 0 Then
            mnuDataUpdate.Enabled = False

        End If

        If reverseMod = 0 Then
            mnuReversalCSVGeneratorToolStripMenuItem.Enabled = False
        End If


          If UDept = "FAD" Then
                    mnuRefundAuthorization.Enabled = True
                    mnuLodgmentPositions2.Visible = True
                    mnuLodgmentPosition.Visible = False
          Else
                    mnuRefundAuthorization.Enabled = False
                    mnuLodgmentPositions2.Visible = False
          End If



        If RefundMod = 1 Then
                    mnuRefundAuthorization.Enabled = True
            Else
                    mnuRefundAuthorization.Enabled = False
        End If

        If riskSystem = 0 Then
            mnuRiskSystem.Enabled = False

        End If
        If riskSystem = 1 And accessLevel = 0 Then
            mnuSetupRisk.Enabled = False

        End If




        If UDept <> "SALES" Then

            mnuSalesAccount.Enabled = False
            mnuParticipantUpdate.Enabled = False

        End If

        If secondLevelMOD = 0 Then

            mnuSecondLevel.Enabled = False

        End If

        If NSITFMod = 0 Then

            mnuNSITF.Enabled = False

        End If
        If NSITFMod = 1 And accessLevel = 0 Then

            mnuNSITFNew.Enabled = False

        End If

        If secondLevelMOD = 1 And accessLevel = 0 Then

            mnu2LVReport.Enabled = False

        End If

        If UDept <> "Asset Mgt" Then

            mnuAssetMgt.Enabled = False
            mnuEquityReturns.Enabled = False


        End If









        'If RefundMod = 1 Then
        '    mnuRefundAuthorization.Enabled = True
        'Else
        '    mnuRefundAuthorization.Enabled = False
        'End If

        'If uRefund = 1 Then
        '    mnuRefundAuthorization.Visible = True
        'Else
        '    mnuRefundAuthorization.Visible = False
        'End If


        'If g = 3 Then
        '    mnuBatchUpdate.Visible = True
        'ElseIf d = 1 And g = 0 Then
        '    mnuBatchUpdate.Visible = False
        'ElseIf d = 1 Then
        '    mnuBatchUpdate.Visible = True
        'End If


        'If uAutoUpdate = 1 And d = 0 Then
        '    mnuBatchUpdate.Visible = True
        '    mnuContUploads.Visible = False
        'Else
        '    mnuBatchUpdate.Visible = False
        'End If



        'If g = 3 Then
        '    mnuBatchUpdate.Visible = True
        '    mnuContUploads.Visible = True
        'ElseIf d = 1 And g = 0 Then
        '    mnuBatchUpdate.Visible = False
        'ElseIf d = 1 Then
        '    mnuBatchUpdate.Visible = True
        'End If


        'If g = 1 Then

        '    NewToolStripMenuItem.Visible = True
        '    NewToolStripMenuItem.Enabled = True
        '    mnu2LV.Visible = True

        'End If


        'If reverse = 1 Then
        '    mnuContributionImportReversal.Visible = True
        'End If

        'If dataUpdate = 1 Then
        '    Me.mnuDataUpdate.Visible = True
        'End If

        'If UDept = "SALES" Then
        '    DepartmentToolStripMenuItem.Visible = False
        '    SummaryToolStripMenuItem.Visible = False
        '    QueryToolStripMenuItem.Visible = False
        '    mnuRiskSystem.Visible = False
        '    mnuRefundAuthorization.Visible = False
        'Else
        'End If

        'If telethone = 1 And g = 1 Then
        '    mnuTeleReport.Visible = True
        '    mnuNewteleCall.Visible = True
        'ElseIf telethone = 1 And g = 0 Then
        '    mnuNewteleCall.Visible = True
        '    mnuTeleReport.Visible = False
        'End If

        '  NewToolStripMenuItem.Visible = True


    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewToolStripMenuItem.Click

    End Sub


    Private Sub StatementByEmployerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StatementByEmployerToolStripMenuItem.Click

        Dim i As New frmStmtQuery
        i.Show()

    End Sub

    Private Sub LodgmentsDetailToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LodgmentsDetailToolStripMenuItem.Click

        Dim i As New frmLogdProcessDetail
        i.Show()

    End Sub

    Private Sub LodgmentClientRelatioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LodgmentClientRelatioToolStripMenuItem.Click

        Dim i As New frmClearedClientRelation
        i.Show()

    End Sub

    Private Sub ClientsLodgmentsDetailsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClientsLodgmentsDetailsToolStripMenuItem.Click
        Dim i As New frmQueryClientLodgments
        i.Show()

    End Sub

    Private Sub ImportOtherContibutionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImportOtherContibutionsToolStripMenuItem.Click
        Dim i As New frmUploadOthers
        i.Show()
    End Sub

    Private Sub ClearedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClearedToolStripMenuItem.Click
        Dim j As New frmInternalControl
        j.Show()
    End Sub

    Private Sub UnClearedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnClearedToolStripMenuItem.Click
        Dim j As New frmLodgmentSnapShot
        j.Show()
    End Sub

    Private Sub SalesAccountToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub SendMailToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendMailToolStripMenuItem.Click
        Dim j As New frmClientLodgmentAcknowledger
        j.Show()

    End Sub

    Private Sub GeneratePencomXMLToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GeneratePencomXMLToolStripMenuItem.Click
        Dim j As New frmPencomXML
        j.Show()
    End Sub



    Private Sub LodgmentAnalysisToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LodgmentAnalysisToolStripMenuItem.Click
        Dim j As New frmLodgementAnalysis


        j.Show()
    End Sub

    Private Sub SetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSetupRisk.Click
        Dim j As New frmSetup
        j.Show()

    End Sub

    Private Sub RiskActivityToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RiskActivityToolStripMenuItem.Click
        Dim j As New frmActivity
        j.Show()
    End Sub

    Private Sub mnuNewRefund_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNewRefund.Click

        Dim j As New frmRefundform2
        j.Show()

    End Sub

    Private Sub mnuBatchUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBatchUpdate.Click

    End Sub

   

    Private Sub PrintExceptionReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintExceptionReportToolStripMenuItem.Click

    End Sub

    Private Sub mnuContUploads_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuContUploads.Click

        Dim i As New frmLodgmentBatchUpdate

        i.Show()

    End Sub

    Private Sub ExceptionReportCurrentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExceptionCurrent.Click

        Dim i As New frmUnUpdateLodgmentReport
        i.Show()

    End Sub

    Private Sub mnuExceptionHistory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExceptionHistory.Click

        Dim i As New frmUnUpdateLodgmentHistory
        i.Show()

    End Sub

    Private Sub UpdateReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUpdateReport.Click

        ' Dim i As New frmUpdateReportManual
        Dim i As New frmConsolidatedUpdateReport
        i.Show()



    End Sub

    Private Sub mnuRefundReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRefundReport.Click

        Dim i As New frmRefundReport
        i.Show()

    End Sub

    Private Sub mnuLodgmentPosition_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLodgmentPosition.Click

        Dim j As New frmLodgmentPositionReport
        j.Show()

    End Sub

    Private Sub mnuSecondLevelVerification_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim j As New frm2LVReport
        j.Show()

    End Sub

    Private Sub LodgmentScheduleReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LodgmentScheduleReportToolStripMenuItem.Click

        Dim j As New frmScheduleReport
        j.Show()


    End Sub

    Private Sub LodgmentsUpdateReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LodgmentsUpdateReportToolStripMenuItem.Click

        Dim j As New frmFADLodgmentReport
        j.Show()


    End Sub

    Private Sub UploadedCSVReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UploadedCSVReportToolStripMenuItem.Click

        Dim j As New frmUploadedCSVReport
        j.Show()




    End Sub

    Private Sub ContributionBreakDownToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ContributionBreakDownToolStripMenuItem.Click

        Dim j As New frmContributionBrakedown
        j.Show()

    End Sub

    Private Sub mnuImportRecons_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuImportRecons.Click

        Dim j As New frmUploadReconciliation
        j.Show()

    End Sub

    Private Sub ContributionImportReversalToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)



    End Sub


    Private Sub mnuDataUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim j As New frmDataCorrection
        j.ShowDialog()
    End Sub

    Private Sub mnuUpdateDataReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim j As New frmDataCorrectionReport
        j.ShowDialog()

    End Sub



    Private Sub ContributionReToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim j As New frmScheduleChaseBoard
        j.ShowDialog()



    End Sub

    Private Sub CRUScheduleChaseBoardToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CRUScheduleChaseBoardToolStripMenuItem.Click

        Dim j As New frmScheduleChaseBoard
        j.ShowDialog()

    End Sub







    Private Sub LodgmentOustandingAgeAnalysisToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LodgmentOustandingAgeAnalysisToolStripMenuItem.Click

        Dim j As New LodgmentAgeAnalysisReport
        j.ShowDialog()


    End Sub

    Private Sub TelethonToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub InitiateCallToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim j As New frmTelethron
        j.ShowDialog()

    End Sub

    Private Sub CallReportsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim j As New frmTelethronAdmin
        j.ShowDialog()

    End Sub

    Private Sub ReportsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportsToolStripMenuItem.Click

    End Sub

    Private Sub mnuConnect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuConnect.Click

        Dim j As New frmConnect
        j.ShowDialog()
        Me.lblFund.Text = ConnectedDbase

    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        Dim j As New frmLodgmentSummary
        j.Show()
    End Sub





    Private Sub FindParticipantByPINToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FindParticipantByPINToolStripMenuItem.Click

        Dim j As New frmDataCorrectionManual
        j.ShowDialog()


    End Sub

    Private Sub ReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportToolStripMenuItem.Click

        Dim j As New frmNSITFApplicationReport
        j.ShowDialog()

    End Sub

    Private Sub ViewApplicationsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewApplicationsToolStripMenuItem.Click

        Dim j As New frmNSITFApplications
        j.ShowDialog()

    End Sub

    Private Sub NewApplicationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNSITFNew.Click

        Dim j As New frmNSIFTNewApplication
        j.ShowDialog()

    End Sub



    Private Sub mnuTeleReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTeleReport.Click
        Dim j As New frmTelethronAdmin
        j.ShowDialog()
    End Sub


    Private Sub ParticipantsForEmployerUpdateToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuParticipantUpdate.Click

        Dim j As New frmContributionUploadSummary
        j.ShowDialog()

    End Sub


    Private Sub mnuSalesAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSalesAccount.Click


        Dim j As New frmSaleAccount
        j.Show()

    End Sub

    Private Sub mnuNewteleCall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNewteleCall.Click

        Dim j As New frmTelethron
        j.ShowDialog()

    End Sub

    Private Sub mnuNew2LV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuNew2LV.Click
        Dim j As New frmEnrollment_Backup
        j.Show()


    End Sub


    Private Sub mnu2LVReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnu2LVReport.Click

        Dim j As New frm2LVReport
        j.Show()

    End Sub

    Private Sub mnuEquityReturns_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEquityReturns.Click

        Dim j As New frmEquityReturns
        j.Show()

    End Sub

    Private Sub mnuAssetMgt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAssetMgt.Click

    End Sub


    Private Sub mnuReconModule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReconModule.Click

        Dim i As New frmReconsLodgments
        i.Show()

    End Sub

    Private Sub FinanceReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuFinanceReport.Click

        Dim i As New frmReportsGenerator
        i.Show()



    End Sub

    Private Sub mnureconcilationModule_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnureconcilationModule.Click

        Dim i As New frmReconsLodgments
        i.Show()


    End Sub



    Private Sub ScheduleLoaderToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ScheduleLoaderToolStripMenuItem.Click

        Dim i As New frmScheduleLoader
        i.ShowDialog()

    End Sub




    Private Sub mnuPenaltyReversal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPenaltyReversal.Click

        Dim i As New frmPenaltyReversal
        i.ShowDialog()




    End Sub

    Private Sub PINErrorCorrectionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PINErrorCorrectionToolStripMenuItem.Click

        Dim i As New frmEnrollmentCorrectionMain
        i.ShowDialog()


    End Sub

    Private Sub mnuInterestSetup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInterestSetup.Click

        Dim i As New frmInterestSetup
        i.Show()

    End Sub

    Private Sub mnuPayOutTypes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPayOutTypes.Click

        Dim i As New frmPayOutypes
        i.Show()



        'Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=sa;Pwd=fanthony16.."

        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = cont_string
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable
        'Try
        '    If MsgBox("Do You Want to Enter New Payout Type?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

        '        Dim txt As String
        '        txt = InputBox("Please Enter Penalty Amount to be moved...", "Penalty Movement")
        '        conn.Open()
        '        cmdUser = conn.CreateCommand
        '        cmdUser.CommandText = "insert into tblLodgmentPaymentTypes values ('" & txt & "','" & Date.Now & "')"
        '        cmdUser.CommandType = CommandType.Text
        '        cmdUser.ExecuteNonQuery()
        '        conn.Close()


        '    Else

        '    End If


        'Catch ex As Exception
        '    MsgBox("" & ex.Message)
        'Finally

        'End Try

    End Sub

    Private Sub ContributionImportReversalToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ContributionCSVGeneratorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReversalCSVGeneratorToolStripMenuItem.Click

    End Sub

    Private Sub PencomReversalToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PencomReversalToolStripMenuItem.Click

        Dim j As New frmReversalDataGenerator
        j.Show()

    End Sub

    Private Sub UploadPayoutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UploadPayoutToolStripMenuItem.Click

        Dim j As New frmPayoutgeneration
        j.Show()

    End Sub

    Private Sub EmployerCodeUpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployerCodeUpdateToolStripMenuItem.Click

        Dim j As New frmEmployerCodeUpdate
        j.Show()

    End Sub

    Private Sub mnuTerminated_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuTerminated.Click

        Dim j As New frmDisengagement
        j.Show()

    End Sub

    Private Sub mnuEmployee_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuEmployee.Click

        Dim j As New frmEmployee
        j.Show()

    End Sub

    Private Sub mnuInterestAccrual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuInterestAccrual.Click

        Dim j As New frmAllocationInterestDetails
        j.Show()

    End Sub


    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click

        Dim j As New frmTCFMovementDetail
        j.Show()


    End Sub

    Private Sub RefundApplicationReviewedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefundApplicationReviewedToolStripMenuItem.Click

        Dim j As New frmRefundAuthorisationReview
        j.ShowDialog()


    End Sub

    Private Sub mnuUpdateReconciliation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuUpdateReconciliation.Click


        Dim j As New frmUpdateReconciliation
        j.ShowDialog()

    End Sub

    Private Sub ToolStripMenuItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem4.Click

        Dim j As New frmUpdateReconciliation
        j.ShowDialog()

    End Sub

Private Sub LodgmentPositionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLodgmentPositions2.Click
        Dim j As New frmLodgmentPosition2
        j.Show()
End Sub

Private Sub InactivityTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InactivityTimer.Tick

        Dim inactiveTime = _inactiveTimeRetriever.GetInactiveTime

        If (inactiveTime Is Nothing) Then
          LockStatus = False
        ElseIf (inactiveTime.TotalSeconds > 300) Then
 'ndicatorLabel.Text = String.Format("Inactive for {0}s", _
                                             '   inactiveTime.TotalSeconds.ToString())

  '          IndicatorLabel.BackColor = Color.Red
            If LockStatus = False Then
                    DoSomething()
            Else

            End If

        Else
        LockStatus = False
            'Active
   '         IndicatorLabel.Text = "Active"
   '        IndicatorLabel.BackColor = Color.Green
        End If


End Sub
 Private Sub DoSomething()
InactivityTimer.Stop()
        LockStatus = True
        Dim i As New frmScreenLock
        i.ShowDialog()
        'MsgBox("Closing")
InactivityTimer.Start()
 End Sub

          Dim isScreenLockActive As Boolean = False


             Public Property LockStatus() As Boolean
                  Get
                      LockStatus = isScreenLockActive
                  End Get

                  Set(ByVal Value As Boolean)

                      isScreenLockActive = Value

                  End Set
              End Property

Private Sub CustomersQuarterlySMSStatementGeneratorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomersQuarterlySMSStatementGeneratorToolStripMenuItem.Click

        Dim j As New frmQuarterSMS
        j.Show()

End Sub
End Class

