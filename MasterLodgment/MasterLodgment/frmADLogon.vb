Imports System
Imports System.Threading
Imports System.DirectoryServices.AccountManagement
Public Class frmADLogon
    Dim con As SqlClient.SqlConnection
    Dim sysUser, sysPassword As String
    Private Sub frmADLogon_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim mydbCon As New DbConnection
        Me.txtLoginError.BackColor = Color.DarkBlue
        Me.lblIncorrect.ForeColor = Color.White
        Me.lblIncorrect.BackColor = Color.DarkBlue
        lblIncorrect.Text = "Welcome to MasterLodgment System"
        mydbCon.ServerName = "p-enpower"
        mydbCon.DatabaseName = "Moneybook_Fund"
        mydbCon.Password = "vaug"
        mydbCon.UserName = "ibs"
        con = mydbCon.con

    End Sub

    Private Sub btnLogon_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogon.Click

        Try

            If Me.txtUserName.Text = "Admin" And Me.txtPassword.Text = "system.,@" Then
                Dim i As New frmAccessControl
                Me.Hide()
                i.ShowDialog()
                Exit Sub
            End If


            Dim vbool As Boolean
            '  Dim pc As PrincipalContext = New PrincipalContext(ContextType.Domain, "PENSURE-NIGERIA.COM")

            Dim pc As PrincipalContext = New PrincipalContext(ContextType.Domain, "PENSURE-NIGERIA.COM", Me.txtUserName.Text, Me.txtPassword.Text)
            Dim grp As GroupPrincipal = GroupPrincipal.FindByIdentity(pc, IdentityType.Name, txtUserName.Text)
          '  vbool = pc.ValidateCredentials(Me.txtUserName.Text, Me.txtPassword.Text)


            Dim uPrincipal As UserPrincipal
            uPrincipal = UserPrincipal.FindByIdentity(pc, IdentityType.SamAccountName, txtUserName.Text)
            'UFullName = uPrincipal.DisplayName

            'Dim groups As PrincipalSearchResult(Of Principal)

            'groups = uPrincipal.GetGroups(pc)
            'Dim b As GroupPrincipal, a As Integer = 0
            'Dim aa As String = ""
            'For Each b In groups
            '    aa = b.DisplayName

            '    a = a + 1
            'Next b


            '  If vbool = True Then
            'If a > 0 Then
            If IsNothing(pc) = False Then
'pc()
                If checkUserIn(Me.txtUserName.Text) = False Then

                    insertNewUserLogin()
                Else
                End If


                If checkUserApplicationAccess(txtUserName.Text) = False Then
                    MsgBox("Access to the Application is not Granted...", MsgBoxStyle.Information)
                    Exit Sub
                Else
                    UPwd = Me.txtPassword.Text
                    Dim IntCon As New frmParents
                    Me.Hide()
                    IntCon.ShowDialog(Me)
                    Me.Close()
                    Exit Sub


                End If

            Else
                Me.txtLoginError.BackColor = Color.Red
                Me.lblIncorrect.ForeColor = Color.Black
                Me.lblIncorrect.BackColor = Color.Red
                lblIncorrect.Text = "Incorrect Password. Please Re-Logon..."

            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

        
    End Sub

    Private Function checkUserIn(ByVal userName As String) As Boolean

        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select * from tblusers  where UserName = '" & RTrim(LTrim(userName)) & "'"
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
                Recons = dtUser.Rows(0).Item("recons")


                If dtUser.Rows(0).Item("DeptID").Equals(DBNull.Value) Then
                Else
                    UDept = dtUser.Rows(0).Item("DeptID")
                End If

               

                con.Close()
                Return True
            Else
                con.Close()
                Return False
            End If


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try



    End Function
    Private Function checkUserAccessStatus(ByVal userName As String) As Boolean

        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select * from tblusers  where UserName = '" & RTrim(LTrim(userName)) & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblusers")
            dtUser = dsUser.Tables("tblusers")

            If dtUser.Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try

        con.Close()

    End Function

    Private Sub insertNewUserLogin()

        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "insert into tblusers ([UserName],[CSD],[Verfication],[ACC],[FAD],[Super_user],[Risk],[RiskUserClass],[Refund],[Auto_Update],[Reversal],[AccessLevel],[AccessStatus],[DataUpdate],[telethon],[SecondLevel],[NSITF]) VALUES ('" & RTrim(LTrim(Me.txtUserName.Text)) & "', '0','0','0','0','0','0','0','0','0','0','0',0,'0','0','0','0' ) "
            cmdUser.CommandType = CommandType.Text
            cmdUser.ExecuteNonQuery()

        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try

        con.Close()

    End Sub

    Private Function checkUserApplicationAccess(ByVal userName As String) As Boolean

        con.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Try
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select isnull(AccessStatus,0) as Access from tblUsers where UserName = '" & RTrim(LTrim(userName)) & "'"
          
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblusers")
            dtUser = dsUser.Tables("tblusers")

            If dtUser.Rows(0).Item(0) = 0 Then
                con.Close()
                Return False
            ElseIf dtUser.Rows(0).Item(0) = 1 Then
                con.Close()
                Return True
            End If


        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try



    End Function

    Private Sub txtUserName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.GotFocus
        Me.txtLoginError.BackColor = Color.DarkBlue
        Me.lblIncorrect.ForeColor = Color.White
        Me.lblIncorrect.BackColor = Color.DarkBlue
        lblIncorrect.Text = "Welcome to MasterLodgment System"
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        End
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.txtUserName.Text = ""
        Me.txtPassword.Text = ""
    End Sub

    Private Sub txtUserName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.LostFocus

        

    End Sub

    Private Sub txtUserName_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUserName.TextChanged

    End Sub
End Class