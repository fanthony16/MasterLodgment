Public Class frmContributionInterestDetails
    Dim dtUser As DataTable
    Public dsUser As DataSet
    Private Sub frmContributionInterestDetails_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim i As Integer = 0, totalInterest As Double = 0
        dtUser = dsUser.Tables("tblContributionInterest")
        gridViewDetails.DataSource = dtUser

        Do While i < dtUser.Rows.Count
            totalInterest = totalInterest + dtUser.Rows(i).Item(1)
            i = i + 1
        Loop
        txtTotal.Text = totalInterest
    End Sub
End Class