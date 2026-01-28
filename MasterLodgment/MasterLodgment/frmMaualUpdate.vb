Public Class frmMaualUpdate

    Private Sub frmMaualUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.txtUnClearedID.Text = UnClearCID
        Me.txtdesc.Text = desc
        ' Me.txtAmount.Text = Format(lodgmentAmt, "N###,0##,00")
        txtAmount.Text = lodgmentAmt.ToString("N###,0##.00")


    End Sub
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Me.Close()
    End Sub

    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
        Me.txtLodgmentID.Text = ""
    End Sub
    Private Sub cmdUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdUpdate.Click


        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        myComm.Connection = conn
       
        myComm.CommandText = "update ContributionUncleared  set ID_JournalDetail = '" & LTrim(RTrim(Me.txtLodgmentID.Text)) & "' from ContributionUncleared  where ID_UnCleared = '" & RTrim(LTrim(Me.txtUnClearedID.Text)) & "'"
        myComm.CommandType = CommandType.Text
        myComm.Connection = conn
        myComm.ExecuteNonQuery()
        conn.Close()

        Me.Close()
       




    End Sub
End Class