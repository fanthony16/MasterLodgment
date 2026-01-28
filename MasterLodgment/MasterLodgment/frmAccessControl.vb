Public Class frmAccessControl


    Dim con As SqlClient.SqlConnection
    'Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

   
    Private Sub popDept()
        Dim i As Integer
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Me.cbDept.Items.Clear()
        Try
            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Dept_Code, Description FROM Department order by Description"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")

            For i = 0 To dtUser.Rows.Count - 1
                cbDept.DataSource = dtUser
                cbDept.DisplayMember = "Description"
                cbDept.ValueMember = "Dept_Code"
                Me.cbDept.SelectedIndex = -1

            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")
        End Try
        conn.Close()
    End Sub
    Private Sub populate()
        Try

           
            con.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = con.CreateCommand
            cmdUser.CommandText = "select  UserID,UserName,isnull(AccessLevel,0) as AccessLevel,isnull(AccessStatus,0) as AccessStatus from tblUsers"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblUsers")
            dtUser = dsUser.Tables("tblUsers")
            GridUser.SetDataBinding(dsUser, "tblUsers")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "tblUsers"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
            Dim aCol3 As New DataGridTextBoxColumn
            With aCol0
                .MappingName = "UserID"
                .HeaderText = "User ID"
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "UserName"
                .HeaderText = "User Name"
            End With
            With aCol2
                .MappingName = "AccessLevel"
                .HeaderText = "Access Level"
                .Width = 100
            End With
            With aCol3
                .MappingName = "AccessStatus"
                .HeaderText = "Access Status"
                .Width = 100
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
                .Add(aCol3)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If GridUser.TableStyles.Count <= 0 Then
                GridUser.TableStyles.Add(aGridTableStyle)
            Else
            End If
            con.Close()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub GridUser_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridUser.CurrentCellChanged
        Try
            Dim row As Integer = GridUser.CurrentRowIndex
            newentry()
            Me.lblUID.Text = GridUser.Item(row, 0)

            pop()

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub newentry()
       
        Me.txtAccessLevel.Text = ""
        Me.chkGrantAccess.Checked = False
        Me.lblUID.Text = ""
        Me.chkFAD.Checked = False
        Me.chkVER.Checked = False
        Me.chkCSD.Checked = False
        Me.chkACC.Checked = False
        Me.chkRisk.Checked = False
        Me.chkRefund.Checked = False
        ChkSuperUser.Checked = False
        chkDataUpdate.Checked = False
        chkAutoUpdate.Checked = False
        cbDept.SelectedIndex = -1
        chk2Level.Checked = False
        chkNSITF.Checked = False
        chkRecons.Checked = False

    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If Me.txtusername.Text = "" Then
                MsgBox("Please Enter Required information before Saving Record...", MsgBoxStyle.Information)
                Exit Sub
            End If
            'checkpwd()
            Dim ckCSD, ckVER, ckACC, ckFAD, ckSupa, chkRSk, chkRskAdm, ckRefund, chkUpdate, chkGrant, chkAccessLevel, chkReversal, chkPencomUpdate, chkSecondLevel, chkNSIFT, chkTelethon, chkRecons As Integer
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            'Dim dcreate As Date
            'dcreate = Date.Now

            'dcreate = dcreate.AddDays(30)
            If IsNumeric(Me.txtAccessLevel.Text) = False Then
                chkAccessLevel = 0
            Else
                chkAccessLevel = Me.txtAccessLevel.Text
            End If

            If Me.chk2Level.Checked = True Then
                chkSecondLevel = 1
            Else
                chkSecondLevel = 0
            End If

            If chkGrantAccess.Checked = True Then
                chkGrant = 1
            Else
                chkGrant = 0
            End If

            If Me.ChkSuperUser.Checked = True Then
                ckSupa = 1
            Else
                ckSupa = 0
            End If
            If Me.chkCSD.Checked = True Then
                ckCSD = 1
            Else
                ckCSD = 0
            End If
            If Me.chkVER.Checked = True Then
                ckVER = 1
            Else
                ckVER = 0
            End If
            If Me.chkACC.Checked = True Then
                ckACC = 1
            Else
                ckACC = 0
            End If
            If Me.chkFAD.Checked = True Then
                ckFAD = 1
            Else
                ckFAD = 0
            End If
            If Me.chkRisk.Checked = True Then
                chkRSk = 1
            Else
                chkRSk = 0
            End If
            If Me.chkRskAdmin.Checked = True Then
                chkRskAdm = 1
            Else
                chkRskAdm = 0
            End If

            If Me.chkRefund.Checked = True Then
                ckRefund = 1
            Else
                ckRefund = 0
            End If

            If Me.chkAutoUpdate.Checked = True Then
                chkUpdate = 1
            Else
                chkUpdate = 0
            End If

            If Me.chReversal.Checked = True Then
                chkReversal = 1
            Else
                chkReversal = 0
            End If

            If Me.chkDataUpdate.Checked = True Then
                chkPencomUpdate = 1
            Else
                chkPencomUpdate = 0
            End If

            If Me.chkNSITF.Checked = True Then
                chkNSIFT = 1
            Else
                chkNSIFT = 0
            End If

            If Me.chkTelethon.Checked = True Then
                chkTelethon = 1
            Else
                chkTelethon = 0
            End If


            If Me.chkRecons.Checked = True Then
                chkRecons = 1
            Else
                chkRecons = 0
            End If



           
            con.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            If Me.lblUID.Text <> "" Then



                myComm.CommandText = "update  tblUsers set UserName ='" & Me.txtusername.Text & "',CSD='" & ckCSD & "',Verfication='" & ckVER & "', ACC='" & ckACC & "',FAD='" & ckFAD & "',Super_user='" & ckSupa & "',DeptID = '" & cbDept.SelectedValue & "', Risk = '" & chkRSk & "',Refund = '" & ckRefund & "', Auto_Update = '" & chkUpdate & "', AccessStatus = '" & chkGrant & "', AccessLevel = '" & chkAccessLevel & "',Reversal = '" & chkReversal & "', DataUpdate = '" & chkPencomUpdate & "',SecondLevel = '" & chkSecondLevel & "',NSITF = '" & chkNSIFT & "', telethon = '" & chkTelethon & "',recons = '" & chkRecons & "' where UserID='" & Convert.ToDouble(Me.lblUID.Text) & "'"



            Else

            End If
            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()
            con.Close()


            newentry()
            populate()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
    Function getDept(ByVal deptCode As String) As String

        
        Dim dept As String = ""
        Dim conn As New SqlClient.SqlConnection
        'If deptCode.Equals(DBNull.Value) Then
        '    Return dept
        'Else
        conn.ConnectionString = cont_string_risk
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Try
            'cmdUser = conn.CreateCommand
            'cmdUser.CommandText = "SELECT Dept_Code FROM DeptUnits where Unit_Code = '" & deptCode & "' "
            'daUser.SelectCommand = cmdUser
            'daUser.Fill(dsUser, "DeptUnits")
            'dtUser = dsUser.Tables("DeptUnits")
            'dept = (dtUser.Rows(0).Item(0))

            cmdUser = conn.CreateCommand
            cmdUser.CommandText = "SELECT Description FROM Department where Dept_Code = '" & deptCode & "' "
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "Department")
            dtUser = dsUser.Tables("Department")

            dept = (dtUser.Rows(0).Item(0))

            conn.Close()

        Catch ex As Exception

            MsgBox("Error: " & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Error conection!!")

        End Try
        Return dept
        'End If
       
    End Function
    Private Sub txtCpwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        'If Me.txtCpwd.Text <> Me.txtpwd.Text Then
        '    MsgBox("Enter Same Password", MsgBoxStyle.Information)
        '    txtCpwd.Text = ""
        '    Exit Sub
        'Else
        'End If

    End Sub
    Private Sub txtpwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        checkpwd()
    End Sub
    Private Sub checkpwd()
        'Try
        '    Dim i As Integer, ch As Char
        '    Dim valid As Boolean = False
        '    If Me.txtpwd.Text.Length < 6 Then
        '        'If Value.IndexOf("@") < 0 And Value.IndexOf(".") < 0 Then
        '        MsgBox("Password cannot be less than Six characters...", MsgBoxStyle.Information)
        '        Me.txtpwd.Text = ""

        '        Exit Sub
        '    End If
        '    While Not valid
        '        For i = 0 To Me.txtpwd.Text.Length - 1
        '            ch = Me.txtpwd.Text.Chars(i)
        '            If Not System.Char.IsLetterOrDigit(ch) Then
        '                valid = True
        '                Exit For
        '            End If
        '        Next
        '        If valid Then
        '            '  MsgBox("You new password will be activated immediately!")
        '        Else
        '            MsgBox("Your password must contain at least one special symbol!", MsgBoxStyle.Information)
        '            Me.txtpwd.Text = ""
        '            Exit Sub
        '        End If
        '    End While
        'Catch Ex As Exception
        '    MsgBox("" & Ex.Message)
        'End Try

    End Sub

    Private Sub pop()
        Try


            con.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            ' conn = GetConnect()
            'Try
            cmdUser = con.CreateCommand
            '  cmdUser.CommandText = "select pkiClientID from tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

            cmdUser.CommandText = "select  * from tblUsers where UserID ='" & Me.lblUID.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "tblUsers")
            dtUser = dsUser.Tables("tblUsers")

            If dtUser.Rows.Count = 0 Then
                MsgBox("No Record Available...")
                Exit Sub
            End If

          
            txtusername.Text = dtUser.Rows(0).Item("UserName").ToString
          
            If dtUser.Rows(0).Item("AccessStatus").Equals(DBNull.Value) = True Then
                Me.chkGrantAccess.Checked = False
            ElseIf dtUser.Rows(0).Item("AccessStatus") = 0 Then
                Me.chkGrantAccess.Checked = False
            ElseIf dtUser.Rows(0).Item("AccessStatus") = 1 Then
                Me.chkGrantAccess.Checked = True
            End If


            If dtUser.Rows(0).Item("AccessLevel").Equals(DBNull.Value) = True Then
                Me.txtAccessLevel.Text = 0
            Else
                Me.txtAccessLevel.Text = dtUser.Rows(0).Item("AccessLevel")
            End If


            If dtUser.Rows(0).Item("CSD") = "1" Then
                Me.chkCSD.Checked = True
            Else
                Me.chkCSD.Checked = False
            End If

            If dtUser.Rows(0).Item("Verfication") = "1" Then
                Me.chkVER.Checked = True
            Else
                Me.chkVER.Checked = False
            End If

            If dtUser.Rows(0).Item("ACC") = "1" Then
                Me.chkACC.Checked = True
            Else
                Me.chkACC.Checked = False
            End If

            If dtUser.Rows(0).Item("FAD") = "1" Then
                Me.chkFAD.Checked = True
            Else
                Me.chkFAD.Checked = False
            End If

            If dtUser.Rows(0).Item("Refund") = "1" Then
                Me.chkRefund.Checked = True
            Else
                Me.chkRefund.Checked = False
            End If

            If dtUser.Rows(0).Item("Risk") = "1" Then
                Me.chkRisk.Checked = True
            Else
                Me.chkRisk.Checked = False
            End If

            If dtUser.Rows(0).Item("Super_user") = "1" Then
                Me.ChkSuperUser.Checked = True
            Else
                Me.ChkSuperUser.Checked = False
            End If

            If dtUser.Rows(0).Item("Auto_Update") = "1" Then
                Me.chkAutoUpdate.Checked = True
            Else
                Me.chkAutoUpdate.Checked = False
            End If


            If dtUser.Rows(0).Item("DataUpdate") = "1" Then
                Me.chkDataUpdate.Checked = True
            Else
                Me.chkDataUpdate.Checked = False
            End If

            If dtUser.Rows(0).Item("SecondLevel") = "1" Then
                Me.chk2Level.Checked = True
            Else
                Me.chk2Level.Checked = False
            End If

            If dtUser.Rows(0).Item("NSITF") = "1" Then
                Me.chkNSITF.Checked = True
            Else
                Me.chkNSITF.Checked = False
            End If



            'SecondLevel = '" & chkSecondLevel & "'

            Me.cbDept.Text = getDept(dtUser.Rows(0).Item("DeptID"))

            con.Close()


        Catch ex As Exception
            con.Close()
            MsgBox("Department Is Not Assign to Login", MsgBoxStyle.Information)
        End Try
    End Sub

    Private Sub GridUser_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles GridUser.Navigate

    End Sub

    Private Sub txtCpwd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtpwd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txtsurname_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            If Me.txtusername.Text = "" Then
                MsgBox("Please Enter Required information before Delete Record...", MsgBoxStyle.Information)
                Exit Sub
            End If
            checkpwd()

            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter


            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            If Me.lblUID.Text <> "" Then
                myComm.CommandText = "delete from IControl_Users where UserID='" & Convert.ToDouble(Me.lblUID.Text) & "'"
            Else
                Exit Sub
            End If
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            myComm.ExecuteNonQuery()
            myCon.Close()
            ' MsgBox("New User Added Successfully...")
            newentry()
            populate()
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub

    Private Sub chkRskAdmin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRskAdmin.CheckedChanged

    End Sub

    Private Sub chkRisk_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkRisk.CheckedChanged

    End Sub

    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(btnSave, "Save")
    End Sub



    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        newentry()
    End Sub

    Private Sub btnDelete_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.MouseHover
        Me.ToolTip1.SetToolTip(btnDelete, "Delete")
    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnClose_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.MouseHover
        Me.ToolTip1.SetToolTip(btnClose, "Close")
    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover

        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")

    End Sub

    Private Sub frmAccessControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' SetBackgroundTransparent(Me.GroupBox2)
        Dim mydbCon As New DbConnection
        mydbCon.ServerName = "p-enpower"
        mydbCon.DatabaseName = "Moneybook_Fund"
        mydbCon.Password = "vaug"
        mydbCon.UserName = "ibs"
        con = mydbCon.con
        Me.lblUID.Visible = False
        populate()
        popDept()
    End Sub

    Public Sub SetBackgroundTransparent(ByRef theCtl As Control)

        'This routine makes a control appear to be transparent
        'Transparency in VB2008 is implemented in a bit of an odd way. 
        'When the backcolor is set to Transparent, the control 
        'erases everything behind it except the form
        'so if you have a number of layered controls, 
        'you appear to see a "hole" in the display
        'This routine works by taking a snapshot of the area behind 
        'the control and copying this as a bitmap to the
        'backimage of the control.
        'The control isn't truly transparent, but it appears to be.

        'Incoming variable:  the control to be made transparent

        Dim intSourceX As Integer
        Dim intSourceY As Integer
        Dim intBorderWidth As Integer
        Dim intTitleHeight As Integer
        Dim bmp As Bitmap
        Dim MyGraphics As Graphics

        'get the X and Y corodinates of the control, 
        'allowing for the border and titlebar dimensions
        intBorderWidth = (Me.Width - Me.ClientRectangle.Width) / 2
        intTitleHeight = ((Me.Height - (2 * intBorderWidth)) - _
                           Me.ClientRectangle.Height)

        intSourceX = Me.Left + intBorderWidth + theCtl.Left

        intSourceY = Me.Top + intTitleHeight + intBorderWidth + theCtl.Top

        'Hide the control otherwise we end up getting a snapshot of the control
        theCtl.Visible = False

        'Give the UI some time to hide the control
        Application.DoEvents()

        'Take a snapshot of the screen in the region behind the control 
        bmp = New Bitmap(theCtl.Width, theCtl.Height)
        MyGraphics = Graphics.FromImage(bmp)
        MyGraphics.CopyFromScreen(intSourceX, intSourceY, 0, 0, bmp.Size)
        MyGraphics.Dispose()

        'use this clip as a the back image of the label
        theCtl.BackgroundImageLayout = ImageLayout.None
        theCtl.BackgroundImage = bmp
        'show the control with its new backimage
        theCtl.Visible = True
        'Give the UI some time to show the control
        Application.DoEvents()

    End Sub

    Private Sub chkGrantAccess_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkGrantAccess.CheckedChanged



    End Sub

    Private Sub chReversal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chReversal.CheckedChanged

    End Sub
End Class
