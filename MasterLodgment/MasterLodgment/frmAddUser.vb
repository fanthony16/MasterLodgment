Public Class frmAddUser
    Protected cont_string_rs As String = "DSN=ENPOWER;UID=masterclient;Pwd=masterclient;Connect Timeout=90"
    Protected cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"

    Private Sub frmLogon_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.lblUID.Visible = False
        populate()
        popDept()
    End Sub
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
          
         

            Dim sql As String = ""
            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            cmdUser = conn.CreateCommand
            sql = "select  UserID,Surname,Othernames from IControl_Users"
            cmdUser.CommandText = sql
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "IControl_Users")
            dtUser = dsUser.Tables("IControl_Users")
            GridUser.SetDataBinding(dsUser, "IControl_Users")
            Dim aGridTableStyle As New DataGridTableStyle
            aGridTableStyle.MappingName = "IControl_Users"

            Dim aCol0 As New DataGridTextBoxColumn
            Dim aCol1 As New DataGridTextBoxColumn
            Dim aCol2 As New DataGridTextBoxColumn
           
            With aCol0
                .MappingName = "UserID"
                .HeaderText = "User ID"
                .Alignment = HorizontalAlignment.Left
            End With
            With aCol1
                .MappingName = "Surname"
                .HeaderText = "Surname"
            End With
            With aCol2
                .MappingName = "Othernames"
                .HeaderText = "Othernames"
                .Width = 100
            End With
            With aGridTableStyle.GridColumnStyles
                .Add(aCol0)
                .Add(aCol1)
                .Add(aCol2)
            End With
            '
            ' Add the GridColumnStyles to the aGridTableStyle.
            '
            If GridUser.TableStyles.Count <= 0 Then
                GridUser.TableStyles.Add(aGridTableStyle)
            Else
            End If
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub GridUser_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridUser.CurrentCellChanged
        Try
            Dim row As Integer = GridUser.CurrentRowIndex
            Me.lblUID.Text = GridUser.Item(row, 0)
            pop()
           
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Sub newentry()
        Me.txtpwd.Text = ""
        Me.txtCpwd.Text = ""
        Me.txtsurname.Text = ""
        Me.txtusername.Text = ""
        Me.txtothernames.Text = ""
        Me.lblUID.Text = ""
        Me.chkFAD.Checked = False
        Me.chkVER.Checked = False
        Me.chkCSD.Checked = False
        Me.chkACC.Checked = False
        Me.chkRisk.Checked = False
        Me.chkRefund.Checked = False
        Me.ChkSuperUser.Checked = False
        chkDataUpdate.Checked = False
        Me.chkAutoUpdate.Checked = False
        Me.cbDept.SelectedIndex = -1
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If Me.txtusername.Text = "" Or Me.txtCpwd.Text = "" Or Me.txtpwd.Text = "" Then
                MsgBox("Please Enter Required information before Saving Record...", MsgBoxStyle.Information)
                Exit Sub
            End If
            checkpwd()
            Dim ckCSD, ckVER, ckACC, ckFAD, ckSupa, chkRSk, chkRskAdm, ckRefund, chkUpdate, chkPencomUpdate As Integer
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de As New SqlClient.SqlDataAdapter
            Dim dcreate As Date
            dcreate = Date.Now

            dcreate = dcreate.AddDays(30)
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

            If Me.chkDataUpdate.Checked = True Then
                chkPencomUpdate = 1
            Else
                chkPencomUpdate = 0
            End If

            'Auto_Update

            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            If Me.lblUID.Text <> "" Then
                myComm.CommandText = "update  IControl_Users set Surname='" & txtsurname.Text & "',Othernames='" & txtothernames.Text & "',UserName ='" & Me.txtusername.Text & "',Passwd='" & Me.txtpwd.Text & "',CSD='" & ckCSD & "',Verfication='" & ckVER & "', ACC='" & ckACC & "',FAD='" & ckFAD & "',Super_user='" & ckSupa & "',DeptID = '" & cbDept.SelectedValue & "', Risk = '" & chkRSk & "',Refund = '" & ckRefund & "', Auto_Update = '" & chkUpdate & "', DataUpdate = '" & chkPencomUpdate & "'   where UserID='" & Convert.ToDouble(Me.lblUID.Text) & "'"
            Else
                myComm.CommandText = "insert into IControl_Users (Surname,Othernames,UserName,Passwd,CSD,Verfication,ACC,FAD,PWD_Status,PWD_Date_Created,Super_user,DeptID,Risk,RiskUserClass,Refund,Auto_Update,DataUpdate) values ('" & Me.txtsurname.Text & "', '" & Me.txtothernames.Text & "','" & Me.txtusername.Text & "','" & Me.txtpwd.Text & "','" & ckCSD & "','" & ckVER & "','" & ckACC & "','" & ckFAD & "','A','" & dcreate & "','" & ckSupa & "','" & cbDept.SelectedValue & "','" & chkRSk & "','" & chkRskAdm & "','" & ckRefund & "','" & chkUpdate & "','" & chkPencomUpdate & "' ) "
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
    Function getDept(ByVal deptCode As String) As String
        Dim dept As String = ""
        Dim conn As New SqlClient.SqlConnection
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
    End Function
    Private Sub txtCpwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCpwd.LostFocus
        If Me.txtCpwd.Text <> Me.txtpwd.Text Then
            MsgBox("Enter Same Password", MsgBoxStyle.Information)
            txtCpwd.Text = ""
            Exit Sub
        Else
        End If

    End Sub
    Private Sub txtpwd_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtpwd.LostFocus
        checkpwd()
    End Sub
    Private Sub checkpwd()
        Try
            Dim i As Integer, ch As Char
            Dim valid As Boolean = False
            If Me.txtpwd.Text.Length < 6 Then
                'If Value.IndexOf("@") < 0 And Value.IndexOf(".") < 0 Then
                MsgBox("Password cannot be less than Six characters...", MsgBoxStyle.Information)
                Me.txtpwd.Text = ""

                Exit Sub
            End If
            While Not valid
                For i = 0 To Me.txtpwd.Text.Length - 1
                    ch = Me.txtpwd.Text.Chars(i)
                    If Not System.Char.IsLetterOrDigit(ch) Then
                        valid = True
                        Exit For
                    End If
                Next
                If valid Then
                    '  MsgBox("You new password will be activated immediately!")
                Else
                    MsgBox("Your password must contain at least one special symbol!", MsgBoxStyle.Information)
                    Me.txtpwd.Text = ""
                    Exit Sub
                End If
            End While
        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

    End Sub
   
    
    Private Sub pop()
        Try

            Dim conn As New SqlClient.SqlConnection
            conn.ConnectionString = cont_string
            conn.Open()
            Dim cmdUser As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            ' conn = GetConnect()
            'Try
            cmdUser = conn.CreateCommand
            '  cmdUser.CommandText = "select pkiClientID from tblclients where txtAltClientName = '" & LTrim(RTrim(Me.cbEmployer.Text)) & "'"

            cmdUser.CommandText = "select  * from IControl_Users where UserID ='" & Me.lblUID.Text & "'"
            daUser.SelectCommand = cmdUser
            daUser.Fill(dsUser, "IControl_Users")
            dtUser = dsUser.Tables("IControl_Users")

            If dtUser.Rows.Count = 0 Then
                MsgBox("No Record Available...")
                Exit Sub
            End If

            txtsurname.Text = dtUser.Rows(0).Item("Surname").ToString
            txtothernames.Text = dtUser.Rows(0).Item("Othernames").ToString
            txtusername.Text = dtUser.Rows(0).Item("UserName").ToString
            txtpwd.Text = dtUser.Rows(0).Item("Passwd").ToString
            txtCpwd.Text = dtUser.Rows(0).Item("Passwd").ToString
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

            Me.cbDept.Text = getDept(dtUser.Rows(0).Item("DeptID"))

            conn.Close()




            'Dim Conn As New ADODB.Connection
            'Dim rs As New ADODB.Recordset
            'Dim SQL As String = "select  * from IControl_Users where UserID ='" & Me.lblUID.Text & "'"
            'Conn.Open(cont_string_rs, "", "", -1)
            'rs.Open(SQL, cont_string_rs, ADODB.CursorTypeEnum.adOpenStatic, ADODB.LockTypeEnum.adLockBatchOptimistic, 1)
            'If rs.EOF Then
            '    MsgBox("No Record Available...")
            '    Exit Sub
            'End If
            'txtsurname.Text = rs.Fields("Surname").Value.ToString
            'Me.txtothernames.Text = rs.Fields("Othernames").Value.ToString
            'Me.txtusername.Text = rs.Fields("UserName").Value.ToString
            'Me.txtpwd.Text = rs.Fields("Passwd").Value.ToString
            'Me.txtCpwd.Text = rs.Fields("Passwd").Value.ToString
            'If rs.Fields("CSD").Value = "1" Then
            '    Me.chkCSD.Checked = True
            'Else
            '    Me.chkCSD.Checked = False
            'End If
            'If rs.Fields("Verfication").Value = "1" Then
            '    Me.chkVER.Checked = True
            'Else
            '    Me.chkVER.Checked = False
            'End If
            'If rs.Fields("ACC").Value = "1" Then
            '    Me.chkACC.Checked = True
            'Else
            '    Me.chkACC.Checked = False
            'End If
            'If rs.Fields("FAD").Value = "1" Then
            '    Me.chkFAD.Checked = True
            'Else
            '    Me.chkFAD.Checked = False
            'End If
            'rs.Close()
            'Conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try
    End Sub

    Private Sub GridUser_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles GridUser.Navigate

    End Sub

    Private Sub txtCpwd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCpwd.TextChanged

    End Sub

    Private Sub txtpwd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtpwd.TextChanged

    End Sub

    Private Sub txtsurname_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtsurname.TextChanged

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            If Me.txtusername.Text = "" Or Me.txtCpwd.Text = "" Or Me.txtpwd.Text = "" Then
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
End Class
