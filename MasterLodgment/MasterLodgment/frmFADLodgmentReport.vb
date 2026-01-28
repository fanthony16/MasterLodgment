Imports Crystaldecisions.crystalreports.engine
Imports Crystaldecisions.reportsource
Imports Crystaldecisions.shared
Imports Crystaldecisions.windows.forms
Public Class frmFADLodgmentReport

    Private Sub btnLoad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLoad.Click

        Dim rtype As Integer

        If Me.rdPublicSector.Checked = True Then

            rtype = 0
            showreport(Me.txtStartDate.Value, Me.txtEndDate.Value, rtype, 0)

        ElseIf Me.rdLodgmentPerClient.Checked = True Then

            rtype = 1
            showreport(Me.txtStartDate.Value, Me.txtEndDate.Value, rtype, CInt(Me.lblClientID.Text))

        ElseIf Me.rdFullyUnProcessed.Checked = True Then

            rtype = 2
            showreport(Me.txtStartDate.Value, Me.txtEndDate.Value, rtype, 0)

        ElseIf Me.rdPartialProcessed.Checked = True Then

            rtype = 3
            showreport(Me.txtStartDate.Value, Me.txtEndDate.Value, rtype, 0)

        ElseIf Me.rdPrivateSector.Checked = True Then

            rtype = 4
            showreport(Me.txtStartDate.Value, Me.txtEndDate.Value, rtype, 0)




        End If

      


    End Sub

    Public Sub showreport(ByVal startDate As Date, ByVal endDate As Date, ByVal rtype As Integer, ByVal clientid As Integer)
        Dim pFields As New ParameterFields()
        Dim sField As New ParameterField()
        Dim sValDate As New ParameterDiscreteValue()
        Dim eField As New ParameterField()
        Dim eValDate As New ParameterDiscreteValue()

        Dim cField As New ParameterField()
        Dim cVal As New ParameterDiscreteValue()

        Dim typeField As New ParameterField()
        Dim StatusVal As New ParameterDiscreteValue()

        Dim rVal As New ParameterRangeValue()

        Dim ireport As New LodgmentFADReport
        ireport.SetDatabaseLogon("ibs", "vaug")
        Me.LodgmentViewer.ReportSource = ireport

        sField.ParameterFieldName = "@StartDate"
        sValDate.Value = startDate
        sField.CurrentValues.Add(sValDate)
        pFields.Add(sField)


        eField.ParameterFieldName = "@EndDate"
        eValDate.Value = endDate
        eField.CurrentValues.Add(eValDate)
        pFields.Add(eField)


        typeField.ParameterFieldName = "@Status"
        StatusVal.Value = rtype
        typeField.CurrentValues.Add(StatusVal)
        pFields.Add(typeField)


        cField.ParameterFieldName = "@ClientID"
        cVal.Value = clientid
        cField.CurrentValues.Add(cVal)
        pFields.Add(cField)



        LodgmentViewer.ParameterFieldInfo = pFields

    End Sub

    Private Sub txtSearch_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearch.LostFocus

        Dim emp As String = "%" & UCase(LTrim(RTrim(Me.txtSearch.Text))) & "%"
        Me.cbEmployer.Items.Clear()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT txtClientName  FROM Enpower_midas.dbo.tblclients where txtClientName like '" & emp & "'order by txtClientName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub


    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged

        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select pkiClientID from tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

            cmdUser.CommandText = "select pkiClientID from empower_midas.dbo.tblclients where txtClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblclients")
            dtUser = dsUser.Tables("tblclients")
            Me.lblClientID.Text = dtUser.Rows(0).Item(0)
            conn.Close()
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        Finally
            conn.Close()
        End Try


    End Sub

    Private Sub rdLodgmentPerClient_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdLodgmentPerClient.CheckedChanged

        If Me.rdLodgmentPerClient.Checked = True Then

            '   Me.lblClientID.Visible = True
            Me.txtSearch.Visible = True
            Me.cbEmployer.Visible = True
        End If

    End Sub

    Private Sub rdPartialProcessed_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdPartialProcessed.CheckedChanged

        If Me.rdLodgmentPerClient.Checked = False Then

            Me.lblClientID.Visible = False
            Me.txtSearch.Visible = False
            Me.cbEmployer.Visible = False
        End If

    End Sub

    Private Sub rdPublicSector_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdPublicSector.CheckedChanged

        If Me.rdLodgmentPerClient.Checked = False Then

            Me.lblClientID.Visible = False
            Me.txtSearch.Visible = False
            Me.cbEmployer.Visible = False

        End If

    End Sub

    
    Private Sub rdFullyUnProcessed_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdFullyUnProcessed.CheckedChanged


        If Me.rdFullyUnProcessed.Checked = True Then

            Me.lblClientID.Visible = False
            Me.txtSearch.Visible = False
            Me.cbEmployer.Visible = False
        End If

    End Sub

    Private Sub frmFADLodgmentReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class