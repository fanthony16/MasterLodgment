Imports System
Imports System.IO
Imports System.Collections
Imports System.Text
Public Class frmCSDControl
    Dim subplanID As String
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim destinationDir As String = "\\flsv\ContributionSchedules$"
    'Dim destinationDir As String = "c:\deleted\test"
    Dim destinationFile As String, destinationFiles As String
    Public parentype As Char
    Private Sub frmCSDControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try


            'Intbalance = CDbl(gridContribution.Rows(e.RowIndex).Cells(26).Value)
            'IntOustanding = CDbl(gridContribution.Rows(e.RowIndex).Cells(27).Value)
            'IntProcessed = CDbl(gridContribution.Rows(e.RowIndex).Cells(28).Value)

            'If parentype = "S" Then
            '    Me.btnBrowse.Visible = True
            '    btnBrowse.Enabled = True
            'ElseIf parentype = "C" Then
            '    Me.btnBrowse.Visible = False
            'End If

            Me.Left = 300
            Me.Top = 200
            Me.txtledgmentID.Text = ledgmentID
            Me.txtlodgmentAmt.Text = lodgmentAmt
            Me.txtdesc.Text = desc

            If schedule = "1" Then
                Me.chkHard.Checked = True
            ElseIf schedule = "0" Then
                Me.chkSoft.Checked = True
            Else
            End If

            Dim csd As New General, dt As New DataTable
            ' csd.initialDBConnection()
            csd.getIBSConnection()
            dt = csd.getContribution(CInt(Me.txtledgmentID.Text))
            ' csd.getIBSConnection()


            If dt.Rows(0).Item("Employer_Code") Is DBNull.Value Then
                btnBrowse.Enabled = False
                Exit Sub
            Else
                dt = csd.getClientByID(dt.Rows(0).Item("Employer_Code"))
                subplanID = dt.Rows(0).Item(1).ToString
            End If



        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Private Function getMonthName(ByVal m As Integer) As String
        Dim conDate As String = ""
        Select Case m
            Case Is = "1"
                conDate = "Jan"

            Case Is = "2"
                conDate = "Feb"

            Case Is = "3"
                conDate = "Mar"

            Case Is = "4"
                conDate = "Apr"

            Case Is = "5"
                conDate = "May"

            Case Is = "6"
                conDate = "Jun"

            Case Is = "7"
                conDate = "Jul"

            Case Is = "8"
                conDate = "Aug"

            Case Is = "9"
                conDate = "Sep"

            Case Is = "10"
                conDate = "Oct"

            Case Is = "11"
                conDate = "Nov"

            Case Is = "12"
                conDate = "Dec"

        End Select

        Return conDate
    End Function
Private Sub newRoute(ByVal CSD_Schedule As Integer, ByVal Schedule_Location As String, ByVal CSD_Part_No As Integer, ByVal CSD_Remarks As String, ByVal CSD_Recieved_Date As Date, ByVal ContributionPeriod As String, ByVal Contribution_Month_Year As String, ByVal SchedulePath As String, ByVal txtledgmentID As Integer, ByVal lblSubplan As Integer)
Dim conString As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
        Dim con As New SqlClient.SqlConnection
        Dim myComm As New SqlClient.SqlCommand
        con.ConnectionString = conString
        con.Open()
        myComm = con.CreateCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

If lblSubplan <> 0 Then
        myComm.CommandText = "update ContributionControl set CSD_Schedule = @CSD_Schedule , Schedule_Location = @Schedule_Location, CSD_Part_No = @CSD_Part_No, CSD_Remarks = @CSD_Remarks,CSD_Recieved_Date = @CSD_Recieved_Date, ContributionPeriod = @ContributionPeriod,Contribution_Month_Year = @Contribution_Month_Year, SchedulePath = @SchedulePath, employer_code = @employer_code where ID_JournalDetail= @ID_JournalDetail "

Else

                  myComm.CommandText = "update ContributionControl set CSD_Schedule = @CSD_Schedule , Schedule_Location = @Schedule_Location, CSD_Part_No = @CSD_Part_No, CSD_Remarks = @CSD_Remarks,CSD_Recieved_Date = @CSD_Recieved_Date, ContributionPeriod = @ContributionPeriod,Contribution_Month_Year = @Contribution_Month_Year, SchedulePath = @SchedulePath where ID_JournalDetail= @ID_JournalDetail "

End If




        myComm.CommandType = CommandType.Text

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Schedule", SqlDbType.Int))
        myComm.Parameters("@CSD_Schedule").Value = CSD_Schedule

        myComm.Parameters.Add(New SqlClient.SqlParameter("@Schedule_Location", SqlDbType.VarChar))
        myComm.Parameters("@Schedule_Location").Value = Schedule_Location

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Part_No", SqlDbType.Int))
        myComm.Parameters("@CSD_Part_No").Value = CSD_Part_No

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Remarks", SqlDbType.VarChar))
        myComm.Parameters("@CSD_Remarks").Value = CSD_Remarks

        myComm.Parameters.Add(New SqlClient.SqlParameter("@CSD_Recieved_Date", SqlDbType.DateTime))
        myComm.Parameters("@CSD_Recieved_Date").Value = CSD_Recieved_Date

myComm.Parameters.Add(New SqlClient.SqlParameter("@ContributionPeriod", SqlDbType.VarChar))
        myComm.Parameters("@ContributionPeriod").Value = ContributionPeriod

myComm.Parameters.Add(New SqlClient.SqlParameter("@Contribution_Month_Year", SqlDbType.VarChar))
        myComm.Parameters("@Contribution_Month_Year").Value = ContributionPeriod

myComm.Parameters.Add(New SqlClient.SqlParameter("@SchedulePath", SqlDbType.VarChar))
        myComm.Parameters("@SchedulePath").Value = SchedulePath

myComm.Parameters.Add(New SqlClient.SqlParameter("@ID_JournalDetail", SqlDbType.Int))
        myComm.Parameters("@ID_JournalDetail").Value = txtledgmentID

If lblSubplan <> 0 Then

myComm.Parameters.Add(New SqlClient.SqlParameter("@employer_code", SqlDbType.Int))
        myComm.Parameters("@employer_code").Value = lblSubplan


          Else

End If


            myComm.CommandType = CommandType.Text
            myComm.Connection = con
            myComm.ExecuteNonQuery()

            'MsgBox("Good")


End Sub
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click



        If Me.lstContDate.Items.Count = 0 Then
            MsgBox("Please Specify the Contribution Month", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If

        ' scheduleLoader()

        Try
            Dim chk As Integer
            Dim i As Integer = 0
            Dim myCon As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim de, daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim contMonth As String = ""

            Do While i < Me.lstContDate.Items.Count

                If contMonth = "" Then
                    contMonth = (lstContDate.Items(i))
                Else
                    contMonth = contMonth & ";" & (lstContDate.Items(i))
                End If

                i = i + 1
            Loop


            '  If Me.txtRemarks.Text = "" Or Me.txtContriMonth.Text = "" Or Me.txtLocation.Text = "" Then
            If Me.txtRemarks.Text = "" Or Me.txtLocation.Text = "" Then
                MsgBox("All fields are required to Update Record...", , "Master Lodgment")
                Exit Sub
            End If
            If Me.chkHard.Checked = True Then
                chk = 1
            ElseIf Me.chkSoft.Checked = True Then
                chk = 0
            ElseIf Me.chkScanned.Checked = True Then
                chk = 2
            Else
            End If
            myCon.ConnectionString = cont_string
            myCon.Open()
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon

            '''''''''''''''''''''
            '''destinationFile'''
            '''''''''''''''''''''

            If Me.lblSubplan.Text <> "" Then

newRoute(chk, txtLocation.Text, CInt(txtPartNo.Text), txtRemarks.Text, Now.Date, contMonth, contMonth, destinationFiles, CInt(txtledgmentID.Text), CInt(Me.lblSubplan.Text))


               ' myComm.CommandText = "update ContributionControl set CSD_Schedule ='" & chk & "' , Schedule_Location ='" & Me.txtLocation.Text & "', CSD_Part_No = '" & Me.txtPartNo.Text & "', CSD_Remarks = '" & RTrim(LTrim(Me.txtRemarks.Text)) & "',CSD_Recieved_Date = '" & Now.Date & "', ContributionPeriod = '" & contMonth & "',Contribution_Month_Year = '" & contMonth & "', SchedulePath = '" & destinationFiles & "',employer_code = '" & CInt(Me.lblSubplan.Text) & "' where ID_JournalDetail='" & Convert.ToDouble(txtledgmentID.Text) & "' "



            Else

newRoute(chk, txtLocation.Text, CInt(txtPartNo.Text), txtRemarks.Text, Now.Date, contMonth, contMonth, destinationFiles, CInt(txtledgmentID.Text), 0)

               ' myComm.CommandText = "update ContributionControl set CSD_Schedule ='" & chk & "' , Schedule_Location ='" & Me.txtLocation.Text & "', CSD_Part_No = '" & Me.txtPartNo.Text & "', CSD_Remarks = '" & RTrim(LTrim(Me.txtRemarks.Text)) & "',CSD_Recieved_Date = '" & Now.Date & "', ContributionPeriod = '" & contMonth & "',Contribution_Month_Year = '" & contMonth & "', SchedulePath = '" & destinationFiles & "' where ID_JournalDetail='" & Convert.ToDouble(txtledgmentID.Text) & "' "



            End If


            'myComm.CommandType = CommandType.Text
            'myComm.Connection = myCon
            'myComm.ExecuteNonQuery()





'MsgBox("Successful")
'Exit Sub








            myComm.CommandText = "select * from tblLodgmentForChase where id_journaldetail = '" & Me.txtledgmentID.Text & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = myCon
            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblLodgmentForChase")
            dtUser = dsUser.Tables("tblLodgmentForChase")

            If dtUser.Rows.Count > 0 Then

                myComm.CommandText = " update tblLodgmentForChase set schedule_status = '1',recieved_Date = '" & Date.Now.Date & "' where id_journaldetail ='" & txtledgmentID.Text & "' "
                myComm.CommandType = CommandType.Text
                myComm.Connection = myCon
                myComm.ExecuteNonQuery()

            Else

            End If

            update_details("Schedule", txtledgmentID.Text)

            myCon.Close()
            MsgBox("Master Lodgment Updated...", , "Master Lodgment")


        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try
    End Sub
    Public Sub update_details(ByVal actionType As String, ByVal id As Integer)

        Dim myComm As New SqlClient.SqlCommand
        Dim d_ate As Date = DateTime.Now
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        cmdUser = conn.CreateCommand
        'cmdUser.CommandText = "select (cast(datename(mm,CSD_Recieved_Date)as varchar(3))) as PostDate,CSD_Remarks from ContributionControl where ID_JournalDetail = '" & txtledgmentID.Text & "'"

        cmdUser.CommandText = "select isnull(activityHistory,'') as History from contributioncontrol where ID_JournalDetail = '" & id & "'"

        'activityHistory

        daUser.SelectCommand = cmdUser
        daUser.Fill(dsUser, "ContributionControl")
        dtUser = dsUser.Tables("ContributionControl")
        Dim dt As String = (dtUser.Rows(0).Item("History").ToString)
        Dim comment As String = dtUser.Rows(0).Item("History").ToString
        If dt = "" Then
            comment = actionType & " Updated on " & " " & d_ate & " " & "By" & " " & UName

            ' myComm.CommandText = "Update ContributionControl set CSD_Recieved_Date ='" & d_ate & "',CSD_Remarks ='" & comment & "',Updated_By ='" & UName & "' where ID_JournalDetail = '" & txtledgmentID.Text & "'"

            myComm.CommandText = "Update contributioncontrol set activityHistory ='" & comment & "' where ID_JournalDetail = '" & id & "'"

            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()

        Else

            comment = comment & "===" & actionType & " Modified on " & " " & d_ate & " " & "By " & " " & UName
            myComm.CommandText = "Update contributioncontrol set activityHistory ='" & comment & "' where ID_JournalDetail = '" & id & "'"
            myComm.CommandType = CommandType.Text
            myComm.Connection = conn
            myComm.ExecuteNonQuery()

        End If

        conn.Close()

        '  MsgBox("Master Lodgment Updated...")
        Me.txtRemarks.Text = ""
        Me.Close()

    End Sub


    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter
    End Sub
    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.lstContDate.Items.Clear()
        Me.txtDate.Value = Now.Date
        Me.contDateStart.Value = Now.Date
        Me.contDateEnd.Value = Now.Date

        Me.txtPartNo.Text = 0
        Me.txtRemarks.Text = ""
        Me.txtLocation.Text = ""

    End Sub

    Private Sub chkSchedule_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkHard.CheckedChanged

    End Sub

    Private Sub chkHard_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkHard.Click
        Me.chkHard.Checked = True
        Me.chkSoft.Checked = False
        Me.chkScanned.Checked = False
    End Sub

    Private Sub chkSoft_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSoft.CheckedChanged

    End Sub

    Private Sub chkSoft_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkSoft.Click
        Me.chkHard.Checked = False
        Me.chkSoft.Checked = True
        Me.chkScanned.Checked = False

    End Sub

    Private Sub btnUpdate_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.MouseHover
        Me.ToolTip1.SetToolTip(btnUpdate, "Update")
    End Sub

    Private Sub btnCancel_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.MouseHover
        Me.ToolTip1.SetToolTip(btnCancel, "Cancel")
    End Sub

    Private Sub Button2_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button2.MouseHover
        Me.ToolTip1.SetToolTip(Button2, "Close")
    End Sub

    Private Sub chkScanned_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkScanned.CheckedChanged

    End Sub

    Private Sub chkScanned_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkScanned.Click

        Me.chkHard.Checked = False
        Me.chkSoft.Checked = False
        Me.chkScanned.Checked = True

    End Sub


    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click

        If Year(Me.contDateStart.Value) > Year(Me.contDateEnd.Value) Then
            Exit Sub
        ElseIf Year(Me.contDateStart.Value) = Year(Me.contDateEnd.Value) And Month(Me.contDateStart.Value) > Month(Me.contDateEnd.Value) Then
            Exit Sub
        End If

        If Month(Me.contDateStart.Value) = Month(Me.contDateEnd.Value) And Year(Me.contDateStart.Value) = Year(Me.contDateEnd.Value) Then


            Dim conDate As String = ""
            Dim month As Integer = CDate(Me.contDateStart.Text).Date.Month



            Select Case month
                Case Is = "1"
                    conDate = "Jan" & Year(contDateStart.Value).ToString

                Case Is = "2"
                    conDate = "Feb" & Year(contDateStart.Value).ToString

                Case Is = "3"
                    conDate = "Mar" & Year(contDateStart.Value).ToString

                Case Is = "4"
                    conDate = "Apr" & Year(contDateStart.Value).ToString

                Case Is = "5"
                    conDate = "May" & Year(contDateStart.Value).ToString

                Case Is = "6"
                    conDate = "Jun" & Year(contDateStart.Value).ToString

                Case Is = "7"
                    conDate = "Jul" & Year(contDateStart.Value).ToString

                Case Is = "8"
                    conDate = "Aug" & Year(contDateStart.Value).ToString

                Case Is = "9"
                    conDate = "Sep" & Year(contDateStart.Value).ToString

                Case Is = "10"
                    conDate = "Oct" & Year(contDateStart.Value).ToString

                Case Is = "11"
                    conDate = "Nov" & Year(contDateStart.Value).ToString

                Case Is = "12"
                    conDate = "Dec" & Year(contDateStart.Value).ToString

            End Select


            ' Me.lstContDate.Items.Add(conDate)
            addContDate(conDate)
        ElseIf Month(Me.contDateStart.Value) > Month(Me.contDateEnd.Value) Or Year(Me.contDateStart.Value) <= Year(Me.contDateEnd.Value) Then

            addContDate(getMonthName(Month(contDateStart.Value)) & Year(contDateStart.Value).ToString & "-" & getMonthName(Month(contDateEnd.Value)) & Year(contDateEnd.Value).ToString)


        End If



    End Sub

    Private Sub addContDate(ByVal item As String)

        If Me.lstContDate.Items.Contains(item) Then
        Else
            Me.lstContDate.Items.Add(item)
        End If

    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        Me.lstContDate.Items.Remove(lstContDate.SelectedItem)

    End Sub

    Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowse.Click

        destinationFiles = ""
        Dim dt As DataTable, schedulePath As String, j As New General
        j.initialDBConnection()
        dt = j.getContribution(CInt(Me.txtledgmentID.Text))
        schedulePath = dt.Rows(0).Item("SchedulePath").ToString

        If schedulePath <> "" Then
            Me.DeleteFile(schedulePath)
        Else
        End If

        scheduleLoader()
    End Sub
    Private Sub scheduleLoader()
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String, dir As String = ""
        Dim fund As Integer
        Dim i As Integer = 0, j As Integer = 0
        lstfileName.Clear()

        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)

            fname = OFD.FileNames(Counter).ToString()
            Dim FI As FileInfo
            FI = New FileInfo(fname)

            Dim aryfile As Array = fname.Split("\")
            Array.Reverse(aryfile)
            fileName = aryfile(0)

            Array.Reverse(aryfile)
            i = aryfile.Length - 1

            Do While j < aryfile.Length - 1

                dir = dir & aryfile(j) & "\"
                j = j + 1

            Loop


            Dim contMonth As String = ""
            i = 0

            If Me.lstContDate.Items.Count = 0 Then
                MsgBox("Please Enter The Contribution Month Period", MsgBoxStyle.Information)
                Exit Sub
            Else
            End If


            Do While i < Me.lstContDate.Items.Count

                If contMonth = "" Then

                    contMonth = (lstContDate.Items(i))
                Else

                    'contMonth = contMonth & ";" & (lstContDate.Items(i))
                    contMonth = contMonth & "_" & (lstContDate.Items(i))
                End If
                i = i + 1
            Loop

            dir = dir & txtledgmentID.Text & "_" & subplanID.ToString & FI.Extension.ToString
            '''''''''''''''''''
            ''renaming source''
            '''''''''''''''''''
            '  renameFile(fname, dir)

            ''''modification 2014-05-05''''''''
            Dim tmpFile As String = destinationDir & "\" & subplanID.ToString & FI.Extension.ToString
            ' MsgBox("" & destinationDir & subplanID.ToString & FI.Extension.ToString)
            copyFile(fname, destinationDir, tmpFile)
            '''''''''''''''''''''''''''''''''''
            If UBound(OFD.FileNames) = 0 Then

                destinationFile = destinationDir & "\" & txtledgmentID.Text & "_" & subplanID.ToString & "_" & lodgmentValDate.ToString("yyyy-MM-dd").Replace("-", "") & "_" & contMonth.Replace("-", "") & FI.Extension.ToString
                destinationFiles = destinationFile
                '"yyyy-MM-dd"
            Else

                destinationFile = destinationDir & "\" & subplanID.ToString & "_" & lodgmentValDate.ToString("yyyy-MM-dd").Replace("-", "") & "_" & contMonth.Replace("-", "") & "_" & (Counter + 1).ToString & FI.Extension.ToString

                If (Counter) < UBound(OFD.FileNames) Then
                    destinationFiles = destinationFile & " | " & destinationFiles

                ElseIf (Counter) = UBound(OFD.FileNames) Then

                    destinationFiles = destinationFiles & " " & destinationFile

                Else

                End If

                End If


            ''''''''''''''''''''''''''''''''''''''''''''''''''''''
            ''''  copyFile(tmpFile, destinationDir, destinationFile)
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''

            renameFile(tmpFile, destinationFile)

            'DeleteFile(dir)


        Next


    End Sub
    Private Sub copyFile(ByVal path As String, ByVal destinationDir As String, ByVal destinationFile As String)
       
        Try

            If File.Exists(path) And Directory.Exists(destinationDir) And Not File.Exists(destinationFile) Then

                File.Copy(path, destinationFile)
                '  MsgBox("File Copied Successfully..." & destinationFiles)

            Else
            End If

        Catch ex As Exception

            MsgBox("" & ex.Message)

        End Try
    End Sub

    Private Sub renameFile(ByVal oldName, ByVal newName)


        If File.Exists(oldName) And Not File.Exists(newName) Then
            File.Move(oldName, newName)
            '  MsgBox("Renaming Successful...")
          
        Else
        End If

    End Sub

    Private Sub DeleteFile(ByVal FilePath As String)

        Try

            If File.Exists(FilePath) Then

                File.Delete(FilePath)


            Else

            End If


        Catch ex As Exception

        End Try
        
    End Sub

    Private Sub txtEmpSearch_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmpSearch.LostFocus

        If Me.txtEmpSearch.Text = "" Then
            MsgBox("Info. is required...")
            Exit Sub
        End If
        Me.txtEmpSearch.Text = UCase(txtEmpSearch.Text)
        Dim dtUser As New DataTable, i As Integer
        dtUser = frmVerification.get_employers(Me.txtEmpSearch.Text)
        For i = 0 To dtUser.Rows.Count - 1
            Me.cbEmployer.Items.Add(dtUser.Rows(i).Item(0))
        Next

    End Sub


    Private Sub txtEmpSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpSearch.TextChanged

    End Sub

    Private Sub cbEmployer_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbEmployer.SelectedIndexChanged

        Me.lblSubplan.Text = frmVerification.getClientID(LTrim(RTrim(Me.cbEmployer.Text)).Replace("'", "''")).ToString
          Dim csd As New General, dt As New DataTable
            csd.getIBSConnection()
            dt = csd.getContribution(CInt(Me.txtledgmentID.Text))
          If dt.Rows(0).Item("Employer_Code") Is DBNull.Value And Me.lblSubplan.Text <> "" Then
                dt = csd.getClientByID(CInt(Me.lblSubplan.Text))
                subplanID = dt.Rows(0).Item(1).ToString
                btnBrowse.Enabled = True
                Exit Sub
            Else
                'dt = csd.getClientByID(CInt(Me.lblSubplan.Text))
                'subplanID = dt.Rows(0).Item(1).ToString
            End If
    End Sub
End Class