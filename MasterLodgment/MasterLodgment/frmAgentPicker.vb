Public Class frmAgentPicker
    Public agentCCode As Integer
    Private Sub frmAgentPicker_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        get_employers()

    End Sub

    Private Sub get_employers()

        Me.cbAgentName.Items.Clear()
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
            cmdUser.CommandText = "select * from moneybook_fund.dbo.SaleTeam"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "saleteam")
            dtUser = dsUser.Tables("saleteam")

            cbAgentName.DataSource = dtUser
            cbAgentName.DisplayMember = "Team_Head"
            cbAgentName.ValueMember = "Team_Code"
            cbAgentName.SelectedIndex = -1
           
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click

        Me.Close()
      
    End Sub

    Private Sub cbAgentName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbAgentName.LostFocus

        Dim frmBoard As New frmScheduleChaseBoard

        '   MsgBox("" & Me.cbAgentName.SelectedValue)
        agentCCode = CInt(Me.cbAgentName.SelectedValue)
        frmBoard.agentCode = CInt(Me.cbAgentName.SelectedValue)



    End Sub

    Private Sub cbAgentName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbAgentName.SelectedIndexChanged

      

    End Sub
End Class