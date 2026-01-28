Public Class LodgmentProcessedSearch

    Private Sub Panel2_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub LodgmentProcessedSearch_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub load_grid(ByVal id As String)
        Dim sql As String = ""
        Dim ttotal As Double = 0
        'Dim emp As String = Me.txtLogdementID.Text
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer
        cmdUser = conn.CreateCommand
        Try


            Dim myCommand As SqlClient.SqlCommand = New SqlClient.SqlCommand("ml_sp_getUploadDetails", conn)
            myCommand.CommandType = CommandType.StoredProcedure

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@startDate", SqlDbType.DateTime))
            myCommand.Parameters("@startDate").Value = Now.Date


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@endDate", SqlDbType.DateTime))
            myCommand.Parameters("@endDate").Value = Now.Date

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@lodgementID", SqlDbType.VarChar, 250))
            myCommand.Parameters("@lodgementID").Value = id


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@All", SqlDbType.Int))
            myCommand.Parameters("@All").Value = 1


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@Dialy", SqlDbType.Int))
            myCommand.Parameters("@Dialy").Value = 0


            myCommand.Parameters.Add(New SqlClient.SqlParameter("@ByDate", SqlDbType.Int))
            myCommand.Parameters("@ByDate").Value = 0

            myCommand.Parameters.Add(New SqlClient.SqlParameter("@rtype", SqlDbType.Int))
            myCommand.Parameters("@rtype").Value = 1

            daUser.SelectCommand = myCommand
            daUser.Fill(dsUser, "LogdeProcessedDetaill")
            dtUser = dsUser.Tables("LogdeProcessedDetaill")

            Dim counter As Integer = 0

            gridProcessedHistory.Columns.Clear()
            gridProcessedHistory.Rows.Clear()
            gridProcessedHistory.ColumnCount = 3
            gridProcessedHistory.AllowUserToAddRows = False
            gridProcessedHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect

            gridProcessedHistory.Columns(0).HeaderText = "Processed Date"
            gridProcessedHistory.Columns(0).DefaultCellStyle.Format = "yyyy-MM-dd"
            gridProcessedHistory.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
            gridProcessedHistory.Columns(0).Width = 150

            gridProcessedHistory.Columns(1).HeaderText = "Description"
            gridProcessedHistory.Columns(1).Width = 200
            gridProcessedHistory.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft

            gridProcessedHistory.Columns(2).HeaderText = "Logdment Amount"
            gridProcessedHistory.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight
            gridProcessedHistory.Columns(2).DefaultCellStyle.Format = "###,0##.00"
            gridProcessedHistory.Columns(2).Width = 200

            Do While counter < dtUser.Rows.Count

                Dim row As Object() = New Object() {dtUser.Rows(counter).Item("Upload Date"), dtUser.Rows(counter).Item("Description"), dtUser.Rows(counter).Item("Uploaded Amount")}

                gridProcessedHistory.Rows.Add(row)

                If CDbl(dtUser.Rows(counter).Item("Uploaded Amount")) < 0 Then
                    gridProcessedHistory.Rows(counter).DefaultCellStyle.ForeColor = Color.Red
                End If
                counter = counter + 1

            Loop

            For i = 0 To dtUser.Rows.Count - 1
                ttotal = ttotal + CDbl(dtUser.Rows(i).Item("Uploaded Amount"))
                Me.txttotal.Text = ttotal.ToString("N###,0##.00")
            Next
            'DataGrid1.SetDataBinding(dsUser, "LogdeProcessedDetaill")
            'DataGrid1.AlternatingBackColor = Color.LightGray
            conn.Close()

        Catch ex As Exception
            MsgBox("" & ex.Message)
        End Try

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class