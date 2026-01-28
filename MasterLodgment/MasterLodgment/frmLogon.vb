Imports System.Data.SqlClient.SqlClientPermissionAttribute
Imports System.Data
Public Class frmLogon


    ' Dim UName, UPwd As String
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog = Moneybook_Fund;User ID=ibs;Pwd=vaug"
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"
    Private Sub frmLogon_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Left = 300
        Me.Top = 200
        ' load_users()
    End Sub
    Private Sub load_users()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbUserName.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT UserName FROM tblusers order by UserName"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblusers")
            dtUser = dsUser.Tables("tblusers")
            For i = 0 To dtUser.Rows.Count - 1
                Me.cbUserName.Items.Add(dtUser.Rows(i).Item(0))
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub cbUserName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbUserName.SelectedIndexChanged
        getUser()

    End Sub
    Private Sub getUser()

        'Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        'Me.cbUserName.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "select * from tblusers where UserName ='" & LTrim(RTrim(Me.txtUserName.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblusers")
            dtUser = dsUser.Tables("tblusers")
            'IControl_Users

            If dtUser.Rows.Count > 0 Then

                UName = dtUser.Rows(0).Item("UserName")
                scheduleUpdate = dtUser.Rows(0).Item("CSD")
                CSVUpdate = dtUser.Rows(0).Item("Verfication")
                MLImports = dtUser.Rows(0).Item("ACC")
                UploadUpdate = dtUser.Rows(0).Item("FAD")
                SysAdmin = dtUser.Rows(0).Item("Super_user")
                riskSystem = dtUser.Rows(0).Item("Risk")
                riskClasslevel = dtUser.Rows(0).Item("RiskUserClass")
                dataUpdateMod = dtUser.Rows(0).Item("DataUpdate")
                telethonMod = dtUser.Rows(0).Item("telethon")
                RefundMod = dtUser.Rows(0).Item("Refund")
                uAutoUpdate = dtUser.Rows(0).Item("Auto_Update")
                reverseMod = dtUser.Rows(0).Item("Reversal")
                accessLevel = dtUser.Rows(0).Item("Accesslevel")
                secondLevelMOD = dtUser.Rows(0).Item("SecondLevel")
                NSITFMod = dtUser.Rows(0).Item("NSITF")




                If dtUser.Rows(0).Item("DeptID").Equals(DBNull.Value) Then
                Else
                    UDept = dtUser.Rows(0).Item("DeptID")
                End If



                'pwdstatus = dtUser.Rows(0).Item("PWD_Status")
                'pwdcreated = dtUser.Rows(0).Item("PWD_Date_Created")
                'pwdexpire = DateDiff(DateInterval.Day, Now(), pwdcreated)
            Else
            End If



            'For i = 0 To dtUser.Rows.Count - 1
            '    Me.cbUserName.Items.Add(dtUser.Rows(i).Item(0))
            'Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()


    End Sub
    Private Sub lost()

        ' Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        ' conn = GetConnect()
        Me.cbUserName.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select * from IControl_Users where UserName ='" & LTrim(RTrim(Me.cbUserName.Text)) & "'"
            cmdUser.CommandText = "select * from tblusers where UserName ='" & LTrim(RTrim(Me.txtUserName.Text)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblusers")
            dtUser = dsUser.Tables("tblusers")

            If dtUser.Rows.Count > 0 Then

                UName = dtUser.Rows(0).Item("UserName")
                scheduleUpdate = dtUser.Rows(0).Item("CSD")
                CSVUpdate = dtUser.Rows(0).Item("Verfication")
                MLImports = dtUser.Rows(0).Item("ACC")
                UploadUpdate = dtUser.Rows(0).Item("FAD")
                SysAdmin = dtUser.Rows(0).Item("Super_user")
                riskSystem = dtUser.Rows(0).Item("Risk")
                riskClasslevel = dtUser.Rows(0).Item("RiskUserClass")
                dataUpdateMod = dtUser.Rows(0).Item("DataUpdate")
                telethonMod = dtUser.Rows(0).Item("telethon")
                RefundMod = dtUser.Rows(0).Item("Refund")
                uAutoUpdate = dtUser.Rows(0).Item("Auto_Update")
                reverseMod = dtUser.Rows(0).Item("Reversal")
                accessLevel = dtUser.Rows(0).Item("Accesslevel")
                secondLevelMOD = dtUser.Rows(0).Item("SecondLevel")
                NSITFMod = dtUser.Rows(0).Item("NSITF")





            Else
            End If



            'For i = 0 To dtUser.Rows.Count - 1
            '    Me.cbUserName.Items.Add(dtUser.Rows(i).Item(0))
            'Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()

    End Sub

    Private Sub btnLogon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogon.Click

        Try
            If Me.txtPwd.Text = "" Or Me.txtUserName.Text = "" Then
                MsgBox("Please Enter UserName and Password to Logon...")
                Exit Sub
                'ElseIf Me.txtPwd.Text <> UPwd Then
                '    lblIncorrect.Visible = True
                '    Exit Sub
            Else
            End If
            pwdexpire = 100
            If pwdexpire <= 0 Then
                MsgBox("Invalid Password. Please Contact Your Administrator")
                Exit Sub
            End If

            Select Case pwdexpire
                Case Is = "7"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "days.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
                Case Is = "6"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "days.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
                Case Is = "5"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "days.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
                Case Is = "4"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "days.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
                Case Is = "3"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "days.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
                Case Is = "2"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "days.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
                Case Is = "1"
                    If MsgBox("Password Expire in " & pwdexpire & " " & "Today.Change Password Now.", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        Dim a As New frmChangePwd
                        a.ShowDialog(Me)
                    Else
                    End If
            End Select
            If pwdstatus = "A" Then
                If MsgBox("Default Password Still In Use. Please Change Your Password Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    Dim changPWD As New frmChangePwd
                    changPWD.ShowDialog(Me)
                Else
                End If
            Else
            End If

            'Me.Visible = False
            'Dim IntCon As New frmConnect
            'IntCon.ShowDialog(Me)
            'Me.Close()

            Dim IntCon As New frmParents
            Me.Hide()
            IntCon.ShowDialog(Me)
            Me.Close()
            Exit Sub



        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub
    Private Sub txtPwd_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPwd.GotFocus
        Me.lblIncorrect.Visible = False
    End Sub
    Private Sub txtPwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPwd.LostFocus
        Me.lblIncorrect.Visible = False
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        End
    End Sub

    Private Sub GroupBox3_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox3.Enter

    End Sub

    Private Sub txtUserName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.LostFocus
        getUser()
    End Sub

    Private Sub txtUserName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUserName.TextChanged

    End Sub
End Class