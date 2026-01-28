Public Class frmOtherReconItem

    Private Sub froOtherReconItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        submitApplication()

    End Sub

    Private Sub submitApplication()
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0
        db.DatabaseName = "Enpower"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        Try

            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_newApplication", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ApplicationCode", SqlDbType.VarChar))
            myCommand.Parameters("@ApplicationCode").Value = Me.txtAAppCode.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtIDno", SqlDbType.VarChar))
            myCommand.Parameters("@txtIDno").Value = Me.txtPIN.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtNSIFTNo", SqlDbType.VarChar))
            myCommand.Parameters("@txtNSIFTNo").Value = Me.txtANSITFNo.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtSurname", SqlDbType.VarChar))
            myCommand.Parameters("@txtSurname").Value = Me.txtSurname.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtFirstName", SqlDbType.VarChar))
            myCommand.Parameters("@txtFirstName").Value = Me.txtFirstName.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtOthername", SqlDbType.VarChar))
            myCommand.Parameters("@txtOthername").Value = txtOtherName.Text

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@fkiClienID", SqlDbType.Int))
            myCommand.Parameters("@fkiClienID").Value = "0"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char))
            myCommand.Parameters("@Status").Value = "P"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteApplication", SqlDbType.DateTime))
            myCommand.Parameters("@dteApplication").Value = CDate(Me.txtADate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dtePosted", SqlDbType.DateTime))
            myCommand.Parameters("@dtePosted").Value = Date.Now


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UName", SqlDbType.VarChar))
            myCommand.Parameters("@UName").Value = "o-taiwo" 'UName


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtDocNo", SqlDbType.Int))
            myCommand.Parameters("@txtDocNo").Value = CInt(Me.txtDocumentNo.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtBalance", SqlDbType.Decimal))
            myCommand.Parameters("@txtBalance").Value = CDbl(Me.txtABalance.Text)

            myCommand.ExecuteNonQuery()
            conn.Close()
            insertAppDocument()
            MsgBox("Successful Insert")

            'populateEntries()
            'sendNotification()
            newentry()
            Me.Close()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try



    End Sub

End Class