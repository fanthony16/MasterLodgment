Public Class frmTestWebServices

    Private Sub frmTestWebServices_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Dim testService As New localhost.Contribution
        Try

            Dim ss As New com.ipintegrated.websms.WSIntegrator_1Service
            Dim msg = ss.testConnection()
            MsgBox("" & msg)
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

       





    End Sub
End Class