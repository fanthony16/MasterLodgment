Public Class frmEnrollmentCorrectionDataSync
    Dim dts As New DataTable
    Dim aryRowID As New ArrayList
    Dim aryRowLodgmentID As New ArrayList
    Public cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
    Public cont_string_midas As String = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=vaug"
    Public cont_string_enpower4V As String = "data Source=enpower40DB;Initial Catalog=EnPowerV4;User ID=ibs;Pwd=vaug"
    Private Sub frmEnrollmentCorrectionDataSync_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        loadData()

    End Sub

    Private Sub loadData()


        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim conn As New SqlClient.SqlConnection
        Try
            conn.ConnectionString = cont_string
            conn.Open()
            command.Connection = conn
            command.CommandText = "select (select top 1 MEMBER_TITLE +'. '+ MEMBER_LAST_NAME +' '+ MEMBER_FIRSTNAME +' '+ MEMBER_OTHER_NAMES from pencom_standalone.dbo.employee where FormReferenceNo = ltrim(rtrim((a.txtFormID)))) FullName, *,(select txtEnpower40 from pencom_standalone.dbo.tblPSA_Enpower40Mapping where ltrim(rtrim((txtPSAFields))) = ltrim(rtrim((a.txtFieldName)))) FourVField from pencom_standalone.dbo.tblPSACorrectedField a where isnull(txtformid,'')<>'' and intSyncStatus = 0"

            command.CommandType = CommandType.Text
            daUser.SelectCommand = command
            daUser.Fill(dsUser, "CSVRows")
            dtUser = dsUser.Tables("CSVRows")
            dts = dtUser

            generateData(dtUser)

            conn.Close()
        Catch ex As Exception

            MsgBox("" & ex.Message)

        Finally

            conn = Nothing
            dtUser = Nothing
            daUser = Nothing

        End Try


    End Sub
    Private Sub UnTagAll()

        Dim i As Integer = 0
        Do While i < dts.Rows.Count

            gridChangedData.Rows(i).Cells(6).Value = False

            i = i + 1
        Loop
    End Sub
    Private Sub TagAll()

        Dim i As Integer = 0
        Do While i < dts.Rows.Count

            gridChangedData.Rows(i).Cells(6).Value = True

            i = i + 1

        Loop

    End Sub

    Private Sub generateData(ByVal dt As DataTable)

        Dim counter As Integer = 0

        gridChangedData.Columns.Clear()
        gridChangedData.Rows.Clear()
        gridChangedData.ColumnCount = 6
        gridChangedData.AllowUserToAddRows = False
        gridChangedData.SelectionMode = DataGridViewSelectionMode.FullRowSelect


        gridChangedData.Columns(0).HeaderText = "Full Name"
        gridChangedData.Columns(0).Width = 350
        gridChangedData.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridChangedData.Columns(1).HeaderText = "FormID"
        gridChangedData.Columns(1).Width = 200

        gridChangedData.Columns(2).HeaderText = "Field Name"
        gridChangedData.Columns(2).Width = 200

        gridChangedData.Columns(3).HeaderText = "Old Value"
        gridChangedData.Columns(3).Width = 150
        gridChangedData.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridChangedData.Columns(4).HeaderText = "New Value"
        gridChangedData.Columns(4).Width = 150
        gridChangedData.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        gridChangedData.Columns(5).HeaderText = "Mapped Field"
        gridChangedData.Columns(5).Width = 200
        gridChangedData.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

        Do While counter < dt.Rows.Count

            Dim row As Object() = New Object() {dt.Rows(counter).Item("FullName"), dt.Rows(counter).Item("txtFormID"), dt.Rows(counter).Item("txtFieldName"), dt.Rows(counter).Item("txtOldFieldValue"), dt.Rows(counter).Item("txtFieldValue"), dt.Rows(counter).Item("FourVField")}

            gridChangedData.Rows.Add(row)
            If dt.Rows(counter).Item("FourVField") Is DBNull.Value = True Then

                gridChangedData.Rows(counter).DefaultCellStyle.ForeColor = Color.Red

            Else

            End If

            counter = counter + 1

        Loop


        Dim lnk2 As New DataGridViewCheckBoxColumn
        lnk2.FalseValue = 0
        lnk2.HeaderText = "Select"
        lnk2.Selected = False
        lnk2.Visible = True

        gridChangedData.Columns.Add(lnk2)
        gridChangedData.ClearSelection()

    End Sub




    Private Sub btnUnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnTagAll.Click
        UnTagAll()
    End Sub

    Private Sub btnTagAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTagAll.Click
        TagAll()
    End Sub

    Private Sub btnSync_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSync.Click

        getselectedItem()

    End Sub

    Private Sub getSelectedItem()
        Dim i As Integer = 0

        Dim aryLodgmentID As New ArrayList

        aryRowID.Clear()
        aryRowLodgmentID.Clear()
        aryLodgmentID.Clear()

        '  Try


        Do While i < dts.Rows.Count

            If CBool(Me.gridChangedData.Rows(i).Cells(6).Value) = True Then

                If dts.Rows(i).Item("FourVField") Is DBNull.Value = True Then

                ElseIf dts.Rows(i).Item("FourVField") Is DBNull.Value = False Then
                    syncData(dts.Rows(i).Item("txtFormID"), dts.Rows(i).Item("FourVField"), dts.Rows(i).Item("txtFieldValue"))
                End If

            Else
            End If

            i = i + 1

        Loop

        MsgBox(aryLodgmentID.Count & " Lodgment(s) Selected :")


        'Catch ex As Exception

        'End Try



    End Sub
    Private Sub syncData(ByVal formRef As String, ByVal field As String, ByVal newValue As String)

        Dim command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim myCon As New SqlClient.SqlConnection
        Dim sql As String = ""
        sql = "update employee set " & field & " = " & "'" & newValue & "'" & " where FormReferenceNumber =" & "'" & formRef & "'" & "and isnull(RSAPIN,'')=''"
        Try

            myCon.ConnectionString = cont_string_enpower4V
            myCon.Open()

            Dim sqlTran As SqlClient.SqlTransaction = myCon.BeginTransaction
            command = myCon.CreateCommand
            command.Transaction = sqlTran

            command.CommandText = sql
            command.CommandType = CommandType.Text
            command.ExecuteNonQuery()


            command.CommandText = "update [p-enpower].pencom_standalone.dbo.tblPSACorrectedField set intSyncStatus = '1' and dteSync = '" & Date.Now & "' where txtFormID = '" & formRef & "'"
            command.ExecuteNonQuery()

            sqlTran.Commit()
            myCon.Close()


        Catch ex As Exception

        End Try

    End Sub

End Class