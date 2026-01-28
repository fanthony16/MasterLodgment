Public Class frmReportMaster
    Dim core As New ReportGenerator
    Dim cont_stringS As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=vaug"
    Public reportID As Integer
    Dim rs As New DataSet
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If Me.txtDescription.Text = "" Or Me.txtReportID.Text = "" Then
            MsgBox("Incorrect Input Data")

        ElseIf IsNumeric(Me.txtReportID.Text) = False Then

            MsgBox("Incorrect Input Data")

        Else

            core.SaveRecord(cont_stringS, LTrim(RTrim(Me.txtDescription.Text)), CInt(Me.txtReportID.Text), reportID)
            Me.Close()

        End If



    End Sub

    Private Sub frmReportMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If reportID = 0 Then

        Else
            rs = core.getMaster(cont_stringS, reportID)
            Me.txtReportID.Text = rs.Tables(0).Rows(0).Item(0).ToString()
            Me.txtDescription.Text = rs.Tables(0).Rows(0).Item(1).ToString()
        End If
    End Sub
End Class