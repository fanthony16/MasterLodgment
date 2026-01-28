Imports System.Text.RegularExpressions
Imports System.Text.RegularExpressions.Regex

Public Class frmTelethronDataCapture
    Public aryFields As New ArrayList
    Public aryValues As New ArrayList
    Public aryOtherRequests As New ArrayList

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        If Me.cbFields.Text <> "" And Me.txtValue.Text <> "" Then
            Me.lstField.Items.Add(Me.cbFields.Text)
            Me.lstData.Items.Add(txtValue.Text)
            Exit Sub
        End If

        If Me.cbFields.Text.Contains("Address") And Me.txtAddress1.Text = "" Or Me.txtAddress2.Text = "" Or Me.txtAddress3.Text = "" Or Me.cbState.Text = "" Or Me.cbLGA.Text = "" Then

            MsgBox("All Address fields must be supplied with value", MsgBoxStyle.Information, "Telethon")
            Exit Sub
        Else
            Dim val As String = ""
            val = txtAddress1.Text & "|" & txtAddress2.Text & "|" & txtAddress3.Text & "|" & Me.cbLGA.Text & "|" & Me.cbState.Text
            Me.lstField.Items.Add(Me.cbFields.Text)
            Me.lstData.Items.Add(val)

        End If



    End Sub

    
    

    Shared Function EmailValidation(ByVal ctxt As String) As Boolean
        If ctxt.Trim <> "" Then
            Dim rex As Match = Regex.Match(Trim(ctxt), "\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*", RegexOptions.IgnoreCase)
            If rex.Success = False Then
                MessageBox.Show("Please Enter a valid Email-Address ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'ctxt.Focus()
                Return False
            Else
                Return True
            End If
        Else
            Return True
        End If
    End Function

    Private Sub txtValue_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus

        If Me.cbFields.Text = "E-mail" Then
            If EmailValidation(txtValue.Text) = False Then
                MessageBox.Show("Please Enter a valid Email-Address ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else

            End If

        End If

    End Sub

    Private Sub txtValue_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtValue.TextChanged

    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        'Me.lstField.Items.Remove(lstField.SelectedItem)
        'Me.lstData.Items.RemoveAt(lstField.SelectedIndex)

    End Sub

    Private Sub cbFields_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbFields.SelectedIndexChanged

        If Me.cbFields.Text.Contains("Address") Then

            Me.txtAddress1.Enabled = True
            Me.txtAddress2.Enabled = True
            Me.txtAddress3.Enabled = True
            Me.cbState.Enabled = True
            Me.cbLGA.Enabled = True
            Me.txtValue.Enabled = False
            Me.txtValue.Text = ""

        Else

            txtValue.Enabled = True
            txtAddress1.Enabled = False
            txtAddress2.Enabled = False
            txtAddress3.Enabled = False
            cbState.Enabled = False
            cbLGA.Enabled = False
            txtAddress1.Text = ""
            txtAddress2.Text = ""
            txtAddress3.Text = ""
            cbState.Text = ""
            cbLGA.Text = ""


        End If

    End Sub

    Private Sub frmTelethronDataCapture_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        populateState(Me.cbState)
    End Sub
    Public Function getStateID(ByVal StateDesc As String) As Integer




        Dim i As Integer = 0
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower_Midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()



        Try
            command = conn.CreateCommand
            command.CommandText = "SELECT StateID FROM prgstate where NAME = '" & StateDesc & "'order by symbol "
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dtUser = dsUser.Tables("prgstate")


            Return dtUser.Rows(0).Item(0).ToString

        Catch ex As Exception
            '  MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()







    End Function

    Private Sub populateLGA()


        If Me.cbState.Text = "" Then
            Exit Sub
        Else

            Dim i As Integer = 0
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "Enpower_Midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

            Me.cbLGA.Items.Clear()
            Try
                command = conn.CreateCommand
                command.CommandText = "SELECT LgaCode, NAME FROM prglga where stateID =  '" & (getStateID(cbState.Text)) & "' order by Name"
                daUser.SelectCommand = command
                daUser.Fill(dsUser, "prglga")
                dtUser = dsUser.Tables("prglga")
                'For i = 0 To dtUser.Rows.Count - 1
                '    dcLGA.DataSource = dtUser
                '    dcLGA.DisplayMember = "NAME"
                '    dcLGA.ValueMember = "LgaCode"
                '    dcLGA.SelectedIndex = -1
                'Next



                For i = 0 To dtUser.Rows.Count - 1
                    Me.cbLGA.Items.Add(dtUser.Rows(i).Item("NAME"))
                Next



            Catch ex As Exception
                'MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
            End Try
            conn.Close()

        End If

    End Sub

    Public Sub populateState(ByVal cb As System.Windows.Forms.ComboBox)


        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dttUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "Enpower_Midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        cb.Items.Clear()

        Try
            command = conn.CreateCommand
            command.CommandText = "SELECT SYMBOL,NAME FROM prgstate order by NAME"
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "prgstate")
            dttUser = dsUser.Tables("prgstate")
            For i = 0 To dttUser.Rows.Count - 1

                cb.DataSource = dttUser
                cb.DisplayMember = "NAME"
                cb.ValueMember = "SYMBOL"
                '   dcState.SelectedIndex = -1

            Next
        Catch ex As Exception
            '    MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub cbState_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbState.SelectedIndexChanged
        populateLGA()

    End Sub

   
    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click


        'If Me.lstField.Items.Count <> Me.lstData.Items.Count Then
        '    MsgBox("Wrong fields and data match", MsgBoxStyle.Information, "Telethon")
        '    Exit Sub
        'Else

        '    Dim tele As New frmTelethron

        '    tele.aryFields.Clear()
        '    tele.aryValues.Clear()
        '    tele.aryOtherRequests.Clear()

        '    Dim i As Integer = 0

        '    Do While i < lstField.Items.Count

        '        aryFields.Add(lstField.Items(i))
        '        aryValues.Add(lstData.Items(i))

        '        i = i + 1

        '    Loop
        '    Me.Close()

        'End If


        If Me.lstField.Items.Count <> Me.lstData.Items.Count Then
            MsgBox("Wrong fields and data match", MsgBoxStyle.Information, "Telethon")
            Exit Sub
        Else

            Dim tele As New frmTelethron

            tele.aryFields.Clear()
            tele.aryValues.Clear()
            tele.aryOtherRequests.Clear()

            aryFields.Clear()
            aryValues.Clear()
            aryOtherRequests.Clear()

            Dim i As Integer = 0

            Do While i < lstField.Items.Count

                aryFields.Add(lstField.Items(i))
                aryValues.Add(lstData.Items(i))

                i = i + 1
            Loop

            i = 0

            Do While i < Me.lstOtherRequest.Items.Count

                aryOtherRequests.Add(lstOtherRequest.Items(i))
                i = i + 1

            Loop

            Me.Close()

        End If


    End Sub

    Private Sub btnAddRequest_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddRequest.Click


        If txtOtherRequests.Text = "" And Me.cbOtherRequests.Text = "" Then
            Exit Sub

        ElseIf lstOtherRequest.Items.Contains(LTrim(RTrim(Me.cbOtherRequests.Text)).Replace("'", "")) Then

            Exit Sub

        ElseIf txtOtherRequests.Text <> "" Then
            Me.lstOtherRequest.Items.Add(UCase((LTrim(RTrim(Me.txtOtherRequests.Text))).Replace("'", "")))
            Me.txtOtherRequests.Text = ""
            Me.cbOtherRequests.SelectedIndex = -1


        ElseIf Me.cbOtherRequests.Text <> "" And Me.cbOtherRequests.Text <> "Others" Then
            Me.lstOtherRequest.Items.Add(UCase((LTrim(RTrim(Me.cbOtherRequests.Text))).Replace("'", "")))
            Me.cbOtherRequests.SelectedIndex = -1
            Me.txtOtherRequests.Text = ""

        End If


    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click

        Me.lstData.Items.Clear()
        Me.lstField.Items.Clear()
        Me.lstOtherRequest.Items.Clear()
        Me.cbFields.SelectedIndex = -1
        Me.cbOtherRequests.SelectedIndex = -1
        Me.txtAddress1.Text = ""
        Me.txtAddress2.Text = ""
        Me.txtAddress3.Text = ""
        Me.cbLGA.SelectedIndex = -1
        Me.cbState.SelectedIndex = -1
        Me.txtValue.Text = ""

    End Sub

    Private Sub cbOtherRequests_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbOtherRequests.SelectedIndexChanged

        If cbOtherRequests.Text = "Others" Then

            Me.txtOtherRequests.Enabled = True

        Else
            Me.txtOtherRequests.Text = ""
            Me.txtOtherRequests.Enabled = False

        End If

    End Sub
End Class