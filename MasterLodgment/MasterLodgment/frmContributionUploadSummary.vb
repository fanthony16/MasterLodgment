Imports System.IO
Imports System.Text
Public Class frmContributionUploadSummary
    Dim startDate As Date
    Dim mydt As DataTable
    Private Sub frmContributionUploadSummary_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        rdForUpdate.Checked = True
        rdAll.Visible = False



    End Sub

    Private Sub LoadPicture(ByVal PIN As String)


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
            Dim cmdSelect = New SqlClient.SqlCommand("select PICTURE_DATA from Employee where member_reg_num ='" & PIN & "'", conn)

            Dim barrImg As Byte() = cmdSelect.ExecuteScalar()
            Dim strfn As String = Convert.ToString(DateTime.Now.ToFileTime())
            Dim fs As IO.FileStream = New IO.FileStream(strfn, FileMode.CreateNew, FileAccess.Write)
            fs.Write(barrImg, 0, barrImg.Length)
            fs.Flush()
            fs.Close()
            imgPicture.Image = Image.FromFile(strfn)



        Catch ex As Exception

        End Try

    End Sub


    Private Function loadParticipants(ByVal pin As String) As DataTable

        Dim sql As String = ""
        Dim ttotal As Double = 0
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim status As Integer = 0
        Dim myCommand As New SqlClient.SqlCommand
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug;Connect Timeout=1000"

        Try

            conn.Open()
            myCommand.Connection = conn

            myCommand = New SqlClient.SqlCommand("SELECT [txtFirstname] as [First Name],[txtOtherNames] as [OtherNames],[txtSurname] as Surname,[txtTitle] as Title,[dteDOB] as [Date Of Birth],[txtSex] as Sex,[txtIDNo] as [PIN],[txtHomePhoneCode] as [HomePhoneCode],[txtHomePhone] as HomePhone,[txtOfficePhoneCode] as OfficePhoneCode,[txtOfficePhone] as OfficePhone,[txtCellPhone] as CellPhone,[txtFaxCode] as FaxCode,[txtFax] as Fax,[txtEMailAddress] as EMailAddress,[txtJobTitle] as JobTitle,[txtPostalAddr1] as PostalAddr1,[txtPostalAddr2] as PostalAddr2,[txtPostalAddr3] as PostalAddr3,[txtPostalCity] as PostalCity,[txtPostalCode] as PostalCode,[txtResidAddr1] as ResidAddr1,[txtResidAddr2] as ResidAddr2,[txtResidAddr3] as ResidAddr3,[txtResidCity] as ResidencialCity,[txtResidCode] as ResidencialCode,[txtDepOfficePhone] as DepOfficePhone,[txtOfficeAddress1] as OfficeAddress1,[txtOfficeAddress2] as OfficeAddress2,[txtOfficeTown] as OfficeTown,[txtOfficeState] as OfficeState,[txtOfficeLGA] as OfficeLGA,[dteDepDOB] as DepDOB,[txtDepEmail] as DepEmail,[txtNameOfOrganisation] as NameOfOrganisation,[txtOfficeEmail] as OfficeEmail FROM [Enpower].[dbo].[tblPeople] where txtidno = '" & pin & "'", conn)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteeffectivedate", SqlDbType.DateTime))
            myCommand.Parameters("@dteeffectivedate").Value = CDate(txtProcessDate.Value)

            If Me.rdAll.Checked = True Then

                status = 1
            Else
                status = 0

            End If

            'myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            'myCommand.Parameters("@Status").Value = status

            myCommand.CommandType = CommandType.Text
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")



        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally
            conn.Close()

        End Try
        Return dtUser

    End Function

    Private Function loadLodgments() As DataTable

        Dim sql As String = ""
        Dim ttotal As Double = 0
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable

        Dim i As Integer = 0
        Dim j As Integer = 0
        Dim status As Integer = 0
        Dim myCommand As New SqlClient.SqlCommand
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug;Connect Timeout=5000"

        Try

            conn.Open()
            myCommand.Connection = conn

            myCommand = New SqlClient.SqlCommand("ml_sp_getUploadForClientUpdate", conn)

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteeffectivedate", SqlDbType.DateTime))
            myCommand.Parameters("@dteeffectivedate").Value = CDate(txtProcessDate.Value)


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@dteeffectivedate2", SqlDbType.DateTime))
            myCommand.Parameters("@dteeffectivedate2").Value = CDate(txtProcessDateEnd.Value)


            If Me.rdAll.Checked = True Then
                status = 1
            Else
                status = 0
            End If

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Status", SqlDbType.Int))
            myCommand.Parameters("@Status").Value = status

            myCommand.CommandType = CommandType.StoredProcedure
            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "ContributionControl")
            dtUser = dsUser.Tables("ContributionControl")



        Catch ex As Exception
            MsgBox("" & ex.Message)
        Finally
            conn.Close()

        End Try
        Return dtUser

    End Function

    Private Sub FormatGridCells(ByVal sender As Object, ByVal e As DataGridFormatCellEventArgs)


        Try

            If (e.Data.Rows(e.Row).Item(2).Equals(e.Data.Rows(e.Row).Item(3)) = False) Then
                e.ForeBrush = Brushes.Red
            End If


        Catch ex As Exception


        End Try


    End Sub

    Private Sub btnFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFind.Click

        startDate = DateTime.Now
        BackgroundWorker1.RunWorkerAsync()
        Timer1.Start()



    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim sTime As String
        Dim ts As TimeSpan = DateTime.Now.Subtract(startDate)
        sTime = "  ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("00")
        Labeltimer.Text = sTime

        If ProgressBar.Value = ProgressBar.Maximum Then
            ProgressBar.Value = 0
        End If
        ProgressBar.PerformStep()

    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        e.Result = loadLodgments()

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        Dim myData As New DataTable
        myData = e.Result
        mydt = myData

        gridContribution.DataSource = myData
        gridContribution.AlternatingBackColor = Color.LightGray
        ' DataGrid1.Anchor.Top()

        Me.gridContribution.DataSource = myData
        gridContribution.AlternatingBackColor = Color.LightGray
        AddCellFormattingColumnStyles(myData, Me.gridContribution, New FormatCellEventHandler(AddressOf FormatGridCells))


        ProgressBar.Value = 100
        Timer1.Stop()

    End Sub

    Private Sub AddCellFormattingColumnStyles(ByVal dtt As DataTable, ByVal grid As DataGrid, ByVal handler As FormatCellEventHandler)

        Dim ts As DataGridTableStyle
        ts = New DataGridTableStyle()
        Dim dt As DataTable
        dt = CType(grid.DataSource, DataTable)
        ts.MappingName = dt.TableName
        Dim j As Integer
        j = 0

        Do While (j < dt.Columns.Count)
            Dim cs As DataGridFormattableTextBoxColumn
            cs = New DataGridFormattableTextBoxColumn(j, dt)
            cs.MappingName = dt.Columns(j).ColumnName
            cs.HeaderText = dt.Columns(j).ColumnName
            cs.Alignment = HorizontalAlignment.Left
            cs.Width = 300

            If j = 0 Then

                cs.Width = 100

            ElseIf j = 2 Or j = 3 Then

                ' cs.Format = "MM-dd-yyyy"
                cs.Width = 250

            ElseIf j = 4 Then

                ' cs.Format = "MM-dd-yyyy"
                cs.Width = 200

            ElseIf j = 5 Or j = 6 Or j = 7 Then

                cs.Width = 150
                cs.Format = ("###,0##.00")

            End If
            AddHandler cs.SetCellFormat, handler

            ts.GridColumnStyles.Add(cs)
            j = (j + 1)

        Loop
        grid.TableStyles.Clear()
        grid.TableStyles.Add(ts)

    End Sub

    

    Private Sub gridContribution_CurrentCellChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gridContribution.CurrentCellChanged

        Dim row As Integer = gridContribution.CurrentRowIndex
        If gridContribution.Item(row, 0) Is DBNull.Value Then
            Exit Sub
        Else
        End If
        LoadPicture(gridContribution.Item(row, 0).ToString)

        Dim h As New ListViewItem.ListViewSubItem
        ' txttotal.Text = ""
        Try
            '  Dim row As Integer = gridContribution.CurrentRowIndex


            If gridContribution.Item(row, 0) Is DBNull.Value Then
                Exit Sub
            Else
            End If
            '  mydt = loadLodgments(0, gridContribution.Item(row, 0))
            mydt = loadParticipants(gridContribution.Item(row, 0))
            Me.ListView1.Items.Clear()
            Me.ListView1.Columns.Clear()
            ListView1.View = View.Details
            Dim i As Integer = 0
            Me.ListView1.Columns.Add("Properties", 100, HorizontalAlignment.Center)
            Me.ListView1.Columns.Add("Values", 200, HorizontalAlignment.Left)
            Do While i < mydt.Columns.Count - 1

                ListView1.Items.Add(mydt.Columns(i).ColumnName).SubItems.Add(mydt.Rows(0).Item(i).ToString)
                i = i + 1

            Loop

            'load_grid(DataGrid1.Item(row, 0).ToString)


        Catch ex As Exception
            '  MsgBox("" & ex.Message)
        End Try








    End Sub

    Private Sub gridContribution_Navigate(ByVal sender As System.Object, ByVal ne As System.Windows.Forms.NavigateEventArgs) Handles gridContribution.Navigate

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        saveRecord()
    End Sub

    Private Sub saveRecord()


        If mydt.Rows.Count = 0 Then
            MsgBox("No Record to Save", MsgBoxStyle.Information)
            Exit Sub
        Else
        End If


        Dim lstfileName As New ArrayList
        Dim i As Integer = 0
        lstfileName.Clear()
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.csv)|*.csv|All files (*.*)|*.*|XML files (*.xml)|*.xml"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()
            Using myWriter As IO.StreamWriter = New IO.StreamWriter(myStream)
                Dim col As Integer = mydt.Columns.Count
                
                Dim myString As New StringBuilder
                ' mydt.WriteXml(myWriter)

                Dim j As Integer = 0
                Do While j < mydt.Rows.Count

                    myWriter.Write(mydt.Rows(j).Item("PencomPIN").ToString())
                    myWriter.Write("|")
                    myWriter.Write(mydt.Rows(j).Item("FullName").ToString())
                    myWriter.Write("|")
                    myWriter.Write(mydt.Rows(j).Item("Enrolled_Employer").ToString())
                    myWriter.Write("|")
                    myWriter.Write(mydt.Rows(j).Item("Paying_Employer").ToString())
                    myWriter.Write("|")
                    myWriter.Write(mydt.Rows(j).Item("AccountingDate").ToString())
                    myWriter.Write("|")
                    myWriter.Write(mydt.Rows(j).Item("TotalAmountRemitted").ToString())


                    myWriter.Write(myWriter.NewLine)
                    i = 0
                    j = j + 1
                Loop
                myWriter.Close()
                MsgBox("Record Exported Successfully")
               
            End Using

            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If

    End Sub

    Private Sub ToolTip1_Popup(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PopupEventArgs) Handles ToolTip1.Popup

    End Sub

    Private Sub btnFind_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFind.MouseHover

        Me.ToolTip1.SetToolTip(Me.btnFind, "Search")

    End Sub

    Private Sub btnSave_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.MouseHover
        Me.ToolTip1.SetToolTip(Me.btnFind, "Export To File")
    End Sub
End Class