Imports System.IO
Imports System.Text
Public Class frmNSIFTNewApplication
    Dim visiblePanel As Integer = 0
    Public aryDocumentID, aryDocumentGID As New ArrayList
    

    Private Sub frmNSIFTApplication_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        loadDocuments()
        loadDocumentFundOwnership()
        loadDocumentIdentification()
        Me.lblCPart.ForeColor = Color.Blue
        visiblePanel = 0
        showPanel()

    End Sub
    Private Sub LoadPicture()

        Try


            ' Dim cmdSelect As New SqlClient.SqlCommand
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "pencom_standalone"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            Dim cmdSelect = New SqlClient.SqlCommand("select PICTURE_DATA from Employee where member_reg_num ='" & Me.txtPIN.Text & "'", conn)

            Dim barrImg As Byte() = cmdSelect.ExecuteScalar()
            'Dim strfn As String = Convert.ToString(DateTime.Now.ToFileTime())
            'Dim fs As FileStream = New FileStream(strfn, FileMode.CreateNew, FileAccess.Write)
            'fs.Write(barrImg, 0, barrImg.Length)
            'fs.Flush()
            'fs.Close()
            'imgPicture.Image = Image.FromFile(strfn)
            imgPicture.Image = Image.FromStream(New MemoryStream(barrImg))

            'Dim imageData As Byte() = DirectCast(gridEmployee.Rows(e.RowIndex).Cells(7).Value, Byte())
            'imgBox.Image = Image.FromStream(New MemoryStream(imageData))



            'Dim FI As FileInfo
            'FI = New FileInfo(My.Application.Info.DirectoryPath & "\" & strfn)
            'MsgBox("" & FI.Extension)

            'aryPictures.Add(My.Application.Info.DirectoryPath & "\" & strfn)

            'If File.Exists(My.Application.Info.DirectoryPath & "\" & strfn) Then
            '    File.Delete(My.Application.Info.DirectoryPath & "\" & strfn)
            'Else
            'End If

            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub showPanel()

        'visiblePanel = visiblePanel + 1
        Select Case visiblePanel

            Case Is = "0"

                Me.pnlPData.Visible = True
                Me.lblCPart.ForeColor = Color.Blue
                Me.lblPDetails.ForeColor = Color.Black
                Me.lblDocument.ForeColor = Color.Black
                Me.lblConfirmApp.ForeColor = Color.Black
                Me.pnlApplication.Visible = False
                Me.pnlDocument.Visible = False
                Me.pnlConfirm.Visible = False

            Case Is = "1"

                Me.txtAPIN.Text = Me.txtPIN.Text

                If txtAAppCode.Text <> "" Then
                Else
                    Me.txtAAppCode.Text = getNextAppCode("A")
                End If

                Me.txtASurname.Text = Me.txtSurname.Text
                Me.txtAOtherName.Text = Me.txtOtherName.Text
                Me.txtAFirstName.Text = Me.txtFirstName.Text
                Me.AimgPicture.Image = Me.imgPicture.Image

                Me.pnlApplication.Visible = True
                Me.lblPDetails.ForeColor = Color.Blue
                Me.lblCPart.ForeColor = Color.Black
                Me.lblDocument.ForeColor = Color.Black
                Me.lblConfirmApp.ForeColor = Color.Black
                Me.pnlPData.Visible = False
                Me.pnlDocument.Visible = False
                Me.pnlConfirm.Visible = False

            Case Is = "2"


                'If txtABalance.Text = "" Or txtABalance.Text = "0" Then
                '    MsgBox("Please Enter the NSITF Balance", MsgBoxStyle.Information)
                '    visiblePanel = visiblePanel - 1
                '    Exit Sub
                'End If

                If txtANSITFNo.Text = "" Then
                    MsgBox("Please Enter the NSITF Number", MsgBoxStyle.Information)
                    visiblePanel = visiblePanel - 1
                    Exit Sub
                End If



                ' Me.txtAPIN.Text = Me.txtPIN.Text
                Me.txtDAppCode.Text = txtAAppCode.Text
                Me.txtDNSITFNo.Text = Me.txtANSITFNo.Text
                Me.DimgPicture.Image = Me.imgPicture.Image

                '  loadDocuments()

                Me.pnlApplication.Visible = False
                Me.pnlPData.Visible = False
                Me.pnlDocument.Visible = True

                Me.lblDocument.ForeColor = Color.Blue
                Me.lblPDetails.ForeColor = Color.Black
                Me.lblCPart.ForeColor = Color.Black
                Me.lblConfirmApp.ForeColor = Color.Black

                Me.pnlConfirm.Visible = False

            Case Is = "3"


                If aryDocumentGID.Contains(1) = True And aryDocumentGID.Contains(2) = True Then
                Else
                    'MsgBox("Please Enter the Numbers of Required Documents", MsgBoxStyle.Information)
                    'visiblePanel = visiblePanel - 1
                    'Exit Sub
                End If

                'If txtDocumentNo.Text = "" Or txtDocumentNo.Text = "0" Then
                '    MsgBox("Please Enter the Numbers of Required Documents", MsgBoxStyle.Information)
                '    visiblePanel = visiblePanel - 1
                '    Exit Sub
                'Else
                'End If



                Me.txtCAppCode.Text = txtAAppCode.Text
                Me.txtCFullName.Text = Me.txtSurname.Text + " " + Me.txtFirstName.Text + " " + Me.txtOtherName.Text
                Me.txtCNSIFTNo.Text = Me.txtANSITFNo.Text
                Me.txtCEmployer.Text = Me.txtEmployer.Text
                Me.txtCBalance.Text = Me.txtABalance.Text
                Me.txtCDate.Text = Me.txtADate.Text

                Me.lstCDocument.Items.Clear()
                lstCDocument.Items.AddRange(lstDDocument.Items)
                Me.CimgPicture.Image = Me.imgPicture.Image




                Me.pnlApplication.Visible = False
                Me.pnlPData.Visible = False
                Me.pnlDocument.Visible = False
                Me.pnlConfirm.Visible = True

                Me.lblConfirmApp.ForeColor = Color.Blue
                Me.lblDocument.ForeColor = Color.Black
                Me.lblPDetails.ForeColor = Color.Black
                Me.lblCPart.ForeColor = Color.Black




        End Select

    End Sub
    Private Sub loadDocuments()

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0
            '    LoadPicture()
            ' cbDocument.Items.Clear()
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command = New SqlClient.SqlCommand("select * from tblDocument", conn)
            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblDocument")
            dtUser = dsUser.Tables("tblDocument")

            For i = 0 To dtUser.Rows.Count - 1
                cbDocument.DataSource = dtUser
                cbDocument.DisplayMember = "Description"
                cbDocument.ValueMember = "pkiDocumentID"
                '  cbDocument.SelectedIndex = -1
            Next
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Private Sub loadDocumentFundOwnership()

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0
            '    LoadPicture()
            ' cbDocument.Items.Clear()
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command = New SqlClient.SqlCommand("select * from tblDocument where DocumentGroupID = '2'", conn)
            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblDocument")
            dtUser = dsUser.Tables("tblDocument")

            For i = 0 To dtUser.Rows.Count - 1
                cbDocumentOwnership.DataSource = dtUser
                cbDocumentOwnership.DisplayMember = "Description"
                cbDocumentOwnership.ValueMember = "pkiDocumentID"
                '  cbDocument.SelectedIndex = -1
            Next
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub
    Private Sub loadDocumentIdentification()

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0
            '    LoadPicture()
            ' cbDocument.Items.Clear()
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command = New SqlClient.SqlCommand("select * from tblDocument where DocumentGroupID = '1'", conn)
            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblDocument")
            dtUser = dsUser.Tables("tblDocument")

            For i = 0 To dtUser.Rows.Count - 1

                cbDocumentIdentification.DataSource = dtUser
                cbDocumentIdentification.DisplayMember = "Description"
                cbDocumentIdentification.ValueMember = "pkiDocumentID"
                '  cbDocument.SelectedIndex = -1
            Next
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Sub

    Private Function getDocumentGroupType(ByVal documentdesc As String) As Integer

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0
            '    LoadPicture()
            ' cbDocument.Items.Clear()
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command = New SqlClient.SqlCommand("select DocumentGroupID from tblDocument where Description = '" & documentdesc & "'", conn)
            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "tblDocument")
            dtUser = dsUser.Tables("tblDocument")
            conn.Close()

            If dtUser.Rows.Count = 0 Then
                Return 0
            Else
                Return dtUser.Rows(0).Item(0)
            End If

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



    End Function

    Public Function getNextAppCode(ByVal codeType As Char) As String
        Dim applicationCode As String = ""

        Try
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0
            ' LoadPicture()
            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            command = New SqlClient.SqlCommand("ml_sp_getAppCode", conn)
            command.CommandType = CommandType.StoredProcedure

            command.Parameters.Add(New SqlClient.SqlParameter("@CodeType", SqlDbType.Char, 5))
            command.Parameters("@CodeType").Value = codeType

            daUser.SelectCommand = command
            daUser.Fill(dsUser, "Application")
            dtUser = dsUser.Tables("Application")
            Do While i < dtUser.Rows.Count

                If codeType = "A" Then
                    applicationCode = applicationCode & "NSIFT-" & dtUser.Rows(0).Item(0).ToString
                ElseIf codeType = "B" Then
                    applicationCode = applicationCode & "BATCH-" & dtUser.Rows(0).Item(0).ToString
                End If


                i = i + 1
            Loop

            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try



        Return applicationCode


    End Function





    
    Public Sub findRecord()

        Try

            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            Dim i As Integer = 0

            LoadPicture()

            db.DatabaseName = "Enpower_midas"
            db.ServerName = "p-enpower"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()
            Dim cmdSelect = New SqlClient.SqlCommand("select isnull(txtClientName,'') txtClientName,isnull(txtSurname,'') txtSurname,isnull(txtFirstName,'') txtFirstName,isnull(txtOtherNames,'') txtOtherNames,dteDOB, isnull(txtSex,'') txtSex,fkiclientid from memberinformationview where txtidno ='" & Me.txtPIN.Text & "'", conn)
            daUser.SelectCommand = cmdSelect
            daUser.Fill(dsUser, "memberinformationview")
            dtUser = dsUser.Tables("memberinformationview")
            Do While i < dtUser.Rows.Count

                txtEmployer.Text = dtUser.Rows(i).Item("txtClientName").ToString
                txtSurname.Text = dtUser.Rows(i).Item("txtSurname").ToString
                txtFirstName.Text = dtUser.Rows(i).Item("txtFirstName").ToString
                txtOtherName.Text = dtUser.Rows(i).Item("txtOtherNames").ToString
                txtDOB.Text = dtUser.Rows(i).Item("dteDOB").ToString
                txtSex.Text = dtUser.Rows(i).Item("txtSex").ToString
                Me.lblClientID.Text = dtUser.Rows(i).Item("fkiclientid").ToString
                i = i + 1

            Loop
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


    End Sub
    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        findRecord()

    End Sub
    Private Sub newentry()
        txtDocumentNo.Text = 0
        Me.txtPIN.Text = ""
        Me.txtEmployer.Text = ""
        Me.txtSurname.Text = ""
        Me.txtFirstName.Text = ""
        Me.txtOtherName.Text = ""
        Me.txtDOB.Text = Date.Now.Date

        Me.txtAAppCode.Text = ""
        Me.txtABalance.Text = ""
        Me.txtANSITFNo.Text = ""
        Me.txtADate.Text = Date.Now.Date
        Me.txtAPIN.Text = ""
        Me.txtASurname.Text = ""
        Me.txtAFirstName.Text = ""
        Me.txtAOtherName.Text = ""
        Me.txtABalance.Text = ""

        Me.txtDAppCode.Text = ""
        Me.txtDNSITFNo.Text = ""
        Me.cbDocument.SelectedIndex = -1
        Me.lstDDocument.Items.Clear()

        Me.txtCAppCode.Text = ""
        Me.txtCBalance.Text = ""
        Me.txtCDate.Text = ""
        Me.txtCEmployer.Text = ""
        Me.txtCFullName.Text = ""
        Me.txtCBalance.Text = ""
        Me.lstCDocument.Items.Clear()
        Me.lblConfirmApp.ForeColor = Color.Blue
        Me.lblSubmit.ForeColor = Color.Black












    End Sub
    Private Sub submitApplication()
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0
        Dim docType As Integer = 0
        If Me.rdCertificate.Checked = True Then
            docType = 1
        ElseIf Me.rdAlternative.Checked = True Then
            docType = 0
        End If

        db.DatabaseName = "Enpower_midas"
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
            myCommand.Parameters("@fkiClienID").Value = CInt(Me.lblClientID.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Char))
            myCommand.Parameters("@Status").Value = "P"

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteApplication", SqlDbType.DateTime))
            myCommand.Parameters("@dteApplication").Value = CDate(Me.txtADate.Text)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dtePosted", SqlDbType.DateTime))
            myCommand.Parameters("@dtePosted").Value = Date.Now


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@UName", SqlDbType.VarChar))
            myCommand.Parameters("@UName").Value = UName


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtDocNo", SqlDbType.Int))
            myCommand.Parameters("@txtDocNo").Value = CInt(Me.txtDocumentNo.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@txtBalance", SqlDbType.Decimal))
            myCommand.Parameters("@txtBalance").Value = CDbl(Me.txtABalance.Text)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@blnDocument", SqlDbType.Decimal))
            myCommand.Parameters("@blnDocument").Value = docType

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

    Private Sub insertAppDocument()

        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0

        db.DatabaseName = "Enpower_midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

      

        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("select * from tblAppDocument where fkiApplicationCode = '" & Me.txtAAppCode.Text & "'", conn)
        myCommand.CommandType = CommandType.Text
        ' myCommand.ExecuteNonQuery()
        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "tblAppDocument")
        dtUser = dsUser.Tables("tblAppDocument")

        If dtUser.Rows.Count > 0 Then
            myCommand = New SqlClient.SqlCommand("delete from tblAppDocument where fkiApplicationCode = '" & Me.txtAAppCode.Text & "'", conn)
            myCommand.CommandType = CommandType.Text
            myCommand.ExecuteNonQuery()
        Else
        End If


        Do While i < Me.aryDocumentID.Count

'            myCommand = New SqlClient.SqlCommand("insert into tblAppDocument (fkiApplicationCode,fkiDocumentID,dteRecived,PostedBy) values ('" & Me.txtAAppCode.Text & "', '" & aryDocumentID.Item(i) & "','" & Date.Now & "', 'o-taiwo') ", conn)
          command = New SqlClient.SqlCommand
          command.Connection = conn
          command.CommandText = "insert into tblAppDocument (fkiApplicationCode,fkiDocumentID,dteRecived,PostedBy) values (@fkiApplicationCode, @fkiDocumentID,@dteRecived, @PostedBy) "

        command.Parameters.Add(New SqlClient.SqlParameter("@fkiApplicationCode", SqlDbType.VarChar))
        command.Parameters("@fkiApplicationCode").Value = txtAAppCode.Text

        command.Parameters.Add(New SqlClient.SqlParameter("@fkiDocumentID", SqlDbType.Int))
        command.Parameters("@fkiDocumentID").Value = aryDocumentID.Item(i)

        command.Parameters.Add(New SqlClient.SqlParameter("@dteRecived", SqlDbType.DateTime))
        command.Parameters("@dteRecived").Value = Date.Now

        command.Parameters.Add(New SqlClient.SqlParameter("@PostedBy", SqlDbType.VarChar))
        command.Parameters("@PostedBy").Value = UName

        command.CommandType = CommandType.Text
        command.ExecuteNonQuery()

            'myCommand.Connection = conn
            'myCommand.CommandType = CommandType.Text
            'myCommand.ExecuteNonQuery()

            i = i + 1
        Loop
        conn.Close()
        ' MsgBox("Successful Insert")

    End Sub

    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click



        If visiblePanel = 4 And Me.txtCAppCode.Text <> "" Then
            Me.lblSubmit.ForeColor = Color.Blue
            Me.lblConfirmApp.ForeColor = Color.Black

            If MsgBox("Do you want to Save Record Now ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                If Me.txtANSITFNo.Text = "" Or Me.txtASurname.Text = "" Or Me.txtFirstName.Text = "" Or Me.txtAAppCode.Text = "" Then
                    MsgBox("Unidentifed Applicant, Please verify before Submitting Application", MsgBoxStyle.Information)
                    Exit Sub
                Else

                End If

                submitApplication()
            Else
                Me.pnlApplication.Visible = False
                Me.pnlPData.Visible = False
                Me.pnlDocument.Visible = False
                Me.pnlConfirm.Visible = True
                Me.lblConfirmApp.ForeColor = Color.Blue
                Me.lblSubmit.ForeColor = Color.Black
                Exit Sub

            End If



        Else

            visiblePanel = visiblePanel + 1
            showPanel()

        End If


    End Sub

   


    Private Sub cbDocument_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbDocument.SelectedIndexChanged

        'If CStr(Me.cbDocument.SelectedText) = "" Then

        'Else
        '    Me.lstDDocument.Items.Add(Me.cbDocument.SelectedText)
        'End If

    End Sub

    Private Sub btnAddDoc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddDoc.Click
        If lstDDocument.Items.Contains(Me.cbDocumentIdentification.Text) Then
            Exit Sub
        Else
            aryDocumentID.Add(cbDocumentIdentification.SelectedValue)
            aryDocumentGID.Add(Me.getDocumentGroupType(cbDocumentIdentification.Text))
            Me.lstDDocument.Items.Add(Me.cbDocumentIdentification.Text)
        End If



    End Sub


    Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click


        If visiblePanel = 0 Then

            Me.pnlApplication.Visible = False
            Me.pnlPData.Visible = True
            Me.pnlDocument.Visible = False
            Me.pnlConfirm.Visible = False
            Exit Sub
        Else
            visiblePanel = visiblePanel - 1
            showPanel()
        End If


    End Sub

   

    Private Sub addNewDocument(ByVal docType As String, ByVal groupID As Integer)


        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0
        db.DatabaseName = "Enpower_midas"
        db.ServerName = "p-enpower"
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()



        Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("insert into tblDocument(Description,DocumentGroupID) values('" & docType & "','" & groupID & "')", conn)
        myCommand.CommandType = CommandType.Text
        myCommand.ExecuteNonQuery()
        conn.Close()

        loadDocuments()
        MsgBox("Document Added Successful")




    End Sub

Private Sub ss()

        Dim pImage As New System.Windows.Forms.PictureBox

        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        Dim i As Integer = 0

        pImage.Image = Image.FromFile("C:\deleted\Tade.png")
        db.DatabaseName = "SurePay"
        db.ServerName = "enpower40db"
        db.UserName = "ibs"
        db.Password = "vaug"

        conn = db.con
        conn.Open()

            'pImage.BackgroundImage 
            'Dim sql As String = "INSERT INTO Information VALUES(@name,@photo)"

            Dim sql As String = "update tblUsers set imgSignature = @photo where UserID = 2099"

            Dim cmd As New SqlClient.SqlCommand(sql, conn)
            'cmd.Parameters.AddWithValue("@name", "")
            Dim ms As New MemoryStream()
            pImage.Image.Save(ms, pImage.Image.RawFormat)
            Dim data As Byte() = ms.GetBuffer()
            Dim p As New SqlClient.SqlParameter("@photo", SqlDbType.VarBinary)
            p.Value = data
            cmd.Parameters.Add(p)
            cmd.ExecuteNonQuery()
conn.Close()

End Sub

Private Sub rr()


 Try

            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            Dim db As New DbConnection
            db.DatabaseName = "SurePay"
            db.ServerName = "enpower40db"
            db.UserName = "ibs"
            db.Password = "vaug"
            conn = db.con
            conn.Open()

Dim sql As String = "select imgSignature from tblUsers where UserID = 9177"

            Dim cmdSelect = New SqlClient.SqlCommand(sql, conn)

            Dim barrImg As Byte() = cmdSelect.ExecuteScalar()
            Dim strfn As String = Convert.ToString(DateTime.Now.ToFileTime())
            Dim fs As FileStream = New FileStream(strfn, FileMode.CreateNew, FileAccess.Write)
            fs.Write(barrImg, 0, barrImg.Length)
            fs.Flush()
            fs.Close()


            'imgPicture.Image = Image.FromFile(strfn)
            'imgPicture.Image = Image.FromStream(New MemoryStream(barrImg))

            'Dim imageData As Byte() = DirectCast(gridEmployee.Rows(e.RowIndex).Cells(7).Value, Byte())
            'imgBox.Image = Image.FromStream(New MemoryStream(imageData))



            Dim FI As FileInfo
            FI = New FileInfo(My.Application.Info.DirectoryPath & "\" & strfn)
            MsgBox("" & FI.Extension)

            'aryPictures.Add(My.Application.Info.DirectoryPath & "\" & strfn)

            'If File.Exists(My.Application.Info.DirectoryPath & "\" & strfn) Then
            '    File.Delete(My.Application.Info.DirectoryPath & "\" & strfn)
            'Else
            'End If

            conn.Close()
        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try


End Sub





    Private Sub btnRemoveDoc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveDoc.Click


        cbDocument.Text = (Me.lstDDocument.SelectedItem)

        aryDocumentID.Remove(Me.cbDocument.SelectedValue)

        Me.aryDocumentGID.Remove(Me.getDocumentGroupType(lstDDocument.SelectedItem))
        Me.lstDDocument.Items.RemoveAt(Me.lstDDocument.SelectedIndex)


        '  MsgBox("" & aryDocumentID.Count)



    End Sub

    Private Sub txtDocumentNo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentNo.LostFocus

        If IsNumeric(Me.txtDocumentNo.Text) = False Then
            txtDocumentNo.Text = "0"
            txtDocumentNo.Focus()
        Else
        End If

    End Sub

    Private Sub txtDocumentNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDocumentNo.TextChanged

    End Sub

    Private Sub txtABalance_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtABalance.LostFocus

        If IsNumeric(Me.txtABalance.Text) = False Then
            txtABalance.Text = "0"
            txtABalance.Focus()
        Else
        End If

    End Sub

    Private Sub txtABalance_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtABalance.TextChanged

    End Sub

   

    Private Sub chkMoreDoc_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkMoreDoc.Click

        Dim newDoc As String = ""
        If Me.chkMoreDoc.Checked = True Then
            newDoc = InputBox("Enter Additional Document", "")
        Else
            chkMoreDoc.Checked = False
        End If


        If MsgBox("Do you want to Add Document Now ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes And newDoc <> "" Then
            addNewDocument(newDoc, 3)
            chkMoreDoc.Checked = False
        Else
            chkMoreDoc.Checked = False
            Exit Sub
        End If

    End Sub

    

    Private Sub btnAddOwnership_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddOwnership.Click

        If lstDDocument.Items.Contains(Me.cbDocumentOwnership.Text) Then
            Exit Sub
        Else
            aryDocumentID.Add(cbDocumentOwnership.SelectedValue)
            aryDocumentGID.Add(Me.getDocumentGroupType(cbDocumentOwnership.Text))
            Me.lstDDocument.Items.Add(Me.cbDocumentOwnership.Text)
        End If

    End Sub

    Private Sub chkIdentification_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkIdentification.CheckedChanged

    End Sub

    Private Sub chkIdentification_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIdentification.Click


        Dim newDoc As String = ""
        If Me.chkIdentification.Checked = True Then
            newDoc = InputBox("Enter Additional Identificational Document", "")
        Else
            chkIdentification.Checked = False
        End If


        If MsgBox("Do you want to Add Document Now ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes And newDoc <> "" Then
            addNewDocument(newDoc, 1)
            Me.loadDocumentIdentification()
            chkIdentification.Checked = False
        Else
            chkIdentification.Checked = False
            Exit Sub
        End If

    End Sub

    Private Sub chkOwnership_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOwnership.CheckedChanged

    End Sub

    Private Sub chkOwnership_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkOwnership.Click

        Dim newDoc As String = ""
        If Me.chkOwnership.Checked = True Then
            newDoc = InputBox("Enter Additional Fund Ownership Document", "")
        Else
            chkOwnership.Checked = False
        End If


        If MsgBox("Do you want to Add Document Now ?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes And newDoc <> "" Then
            addNewDocument(newDoc, 2)
            Me.loadDocumentFundOwnership()
            chkOwnership.Checked = False
        Else
            chkOwnership.Checked = False
            Exit Sub
        End If


    End Sub

    Private Sub chkMoreDoc_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMoreDoc.CheckedChanged

    End Sub

    Private Sub txtAPIN_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtAPIN.TextChanged

    End Sub

    Private Sub rdCertificate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdCertificate.CheckedChanged

        If Me.rdCertificate.Checked = True Then
            Me.rdAlternative.Checked = False
        Else
            Me.rdAlternative.Checked = True
        End If


    End Sub

    Private Sub rdAlternative_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdAlternative.CheckedChanged

        If Me.rdAlternative.Checked = True Then
            Me.rdCertificate.Checked = False
        Else
            Me.rdCertificate.Checked = True
        End If

    End Sub

Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
                    'ss()
                    rr()

End Sub
End Class