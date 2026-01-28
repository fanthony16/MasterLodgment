Public Class frmContactInfo

    Private Sub frmContactInfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.lblClientID.Text = Id
        Me.txtClientName.Text = desc

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If Me.txtName.Text = "" Or Me.txtEmailAddress.Text = "" Or Me.txtPhoneNo.Text = "" Then

            MsgBox("Please Fill Contact's Information", MsgBoxStyle.Information)
            Exit Sub

        End If

        Dim myCon As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter

        myCon.ConnectionString = cont_string
        myCon.Open()
        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon


        myComm.CommandText = "update SaleAccount set txtContactName = '" & Me.txtName.Text & "',txtContactEmail = '" & Me.txtEmailAddress.Text & "',txtContactPhone = '" & Me.txtPhoneNo.Text & "'   where pkiClientID='" & CInt(Me.lblClientID.Text) & "' "


        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        myComm.ExecuteNonQuery()
        myCon.Close()
        Me.Close()

    End Sub

    Private Sub txtName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtName.LostFocus
        txtName.Text = UCase(txtName.Text)
    End Sub
    Private Sub txtEmailAddress_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmailAddress.LostFocus
        Me.txtEmailAddress.Text = UCase(Me.txtEmailAddress.Text)
    End Sub
    Private Sub txtPhoneNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPhoneNo.LostFocus
        txtPhoneNo.Text = UCase(txtPhoneNo.Text)
    End Sub

  
End Class