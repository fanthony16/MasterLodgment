Public Class frmReportGenerate
    Public masterID As Integer
    Dim core As New ReportGenerator
    Dim startDate As DateTime
    Public aryID As New ArrayList
    Public contstring As String
    Public contData As String
    'Dim contstring As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug; Connection Timeout=360;Max Pool Size=600"
    Private Sub frmReportGenerate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        core.clearPreviousData(contstring, masterID)
        getDetails(masterID)

    End Sub

    Private Sub getDetails(ByVal Id As Integer)

        Dim RMDetails As New DataSet
        RMDetails = core.getDetails(contstring, Id)
        gridDetails.SetDataBinding(RMDetails, "TableResult")
        Dim tableStyle As New DataGridTableStyle()
        ' tableStyle.MappingName = accChart.TableName("AccChart")
        tableStyle.MappingName = "TableResult"


        Dim aCol0 As New DataGridTextBoxColumn
        Dim aCol1 As New DataGridTextBoxColumn
        Dim aCol2 As New DataGridTextBoxColumn

        With aCol0
            .MappingName = "itemCode"
            .HeaderText = "Item Code"
            .Width = 50
        End With

        With aCol1
            .MappingName = "itemDescription"
            .HeaderText = "Item Description"
            .Width = 200
        End With

        With aCol2
            .MappingName = "item Amount"
            .HeaderText = "Item Amount"
            .Width = 200
        End With

        If gridDetails.TableStyles.Count <= 0 Then

            tableStyle.AlternatingBackColor = Color.LightGray
            gridDetails.TableStyles.Add(tableStyle)

        Else
        End If

    End Sub
    Private Sub getMasterList(ByVal reportPeriod As Integer, ByVal updateColumn As Char)

        Try

            Dim procName As String = ""
            Dim con As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable, i As Integer = 0
            con.ConnectionString = contstring
            con.Open()
            myComm = con.CreateCommand

            myComm.CommandText = "select * from RiskCo.dbo.tblReportMaster order by 2 asc"

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblReportMaster")
            dtUser = dsUser.Tables("tblReportMaster")


            con.Close()

            Do While i < dtUser.Rows.Count

                Generate(dtUser.Rows(i).Item("ID_ReportMaster"), reportPeriod, updateColumn)
                aryID.Add(dtUser.Rows(i).Item("ID_ReportMaster"))
                i = i + 1

            Loop
            aryID.TrimToSize()


        Catch ex As Exception

        End Try

    End Sub


    Private Sub Generate(ByVal masterID As Integer, ByVal reportPeriod As Integer, ByVal updateColumn As Char)


        Try


            Dim procName As String = ""
            Dim con As New SqlClient.SqlConnection
            Dim myComm As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            Dim dtUser As New DataTable
            con.ConnectionString = contstring
            con.Open()
            myComm = con.CreateCommand

            myComm.CommandText = "select intPeriod,*  from RiskCo.dbo.tblReportDetails where ID_ReportMaster = '" & masterID & "' and intPeriod = 1"

            daUser.SelectCommand = myComm
            daUser.Fill(dsUser, "tblReportDetails")
            dtUser = dsUser.Tables("tblReportDetails")


            con.Close()

            If dtUser.Rows.Count > 0 Then
                '''''correct code
                'bf = core.generatePeriodBefore(contstring, masterID, CInt(Me.txtPeriod.Text) - 1)
                bf = core.generatePeriodBefore(contstring, masterID, reportPeriod - 1, updateColumn)

                '  MsgBox("" & bf)

                core.clearPreviousData(contData, masterID)

            Else

            End If
        Catch ex As Exception

        End Try





        'core.generateReport(contstring, masterID, CInt(Me.txtPeriod.Text))
        core.generateReport(contstring, masterID, reportPeriod, updateColumn)




        getDetails(masterID)


        'Dim i As New frmReportsGenerator
        'i.showreport(masterID, "")



    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        core.populateItems("I am testing")

    End Sub

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerate.Click
        Dim reportDate As Integer = CInt(Me.txtPeriod.Text)


        ' Dim updateColumn As Char

        ' Try


        If (CInt(Me.txtPeriod.Text.Substring(4, 2)) - 1) = 0 Then

            reportDate = CInt((Me.txtPeriod.Text.Substring(0, 4) - 1) & "12")
            getMasterList(reportDate, "P")

        Else

            getMasterList(reportDate - 1, "P")
            getMasterList(reportDate, "C")

        End If
        Me.Close()

        '  Catch ex As Exception
        'MsgBox("" & ex.Message)
        ' End Try


    End Sub
End Class