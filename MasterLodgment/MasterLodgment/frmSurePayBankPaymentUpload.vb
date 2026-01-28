Imports System.IO
Imports System.Text
Public Class frmSurePayBankPaymentUpload
    Dim OFD As New System.Windows.Forms.OpenFileDialog
    Dim strFilePath As String
Private Sub btnbrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbrowse.Click

strFilePath = ""
        Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String
        Dim i As Integer = 0
        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            lstfileName.Add(OFD.FileNames(Counter))
        Next

        If lstfileName.Count = 0 Then
            Exit Sub
        Else
        End If


        txtfilename.Text = lstfileName.Item(0)



        fname = lstfileName.Item(0)
        Dim aryfile As Array = fname.Split("\")
        Array.Reverse(aryfile)
        fileName = aryfile(0)
        i = aryfile.Length - 1

        Do While i > 0
            If i = aryfile.Length - 1 Then
                strFilePath = strFilePath + aryfile(i)
            Else
                strFilePath = strFilePath + "\" + aryfile(i)
            End If
            i = i - 1
        Loop

        getPINs(strFilePath, fileName)


End Sub

Private Sub getPINs(ByVal path As String, ByVal myfile As String)
        Try

            cont_string = "data Source = enpower40db;Initial Catalog=SurePay;User ID=ibs;Pwd=vaug"
            Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
            Dim daUser As New SqlClient.SqlDataAdapter
            Dim dsUser As New DataSet
            'Dim dtUser As DataTable
            Dim dtUser As New DataTable

            conn.ConnectionString = cont_string
            conn.Open()

            Dim strfilename As String
            Dim num_rows As Long
            Dim num_cols As Long
            Dim x As Integer
            Dim y As Integer
            Dim strarray(1, 1) As String
            Dim pinarray As New ArrayList

            ' Load the file.
            strfilename = Path & "\" & myfile

            'Check if file exist
            If File.Exists(strfilename) Then
                Dim tmpstream As StreamReader = File.OpenText(strfilename)
                Dim strlines() As String
                Dim strline() As String
                'Load content of file to strLines array



                strlines = tmpstream.ReadToEnd().Split(Environment.NewLine)
                'Do While tmpstream.Peek() >= 0
                '    MsgBox("Testing :" & tmpstream.ReadLine())
                'Loop


                ' Redimension the array.
                num_rows = UBound(strlines)
                strline = strlines(0).Split(",")
                'strline = strlines(0).Split(vbTab)
                num_cols = UBound(strline)


                ReDim strarray(num_rows, num_cols)
                ' Copy the data into the array.

                For x = 0 To num_rows

                    strline = strlines(x).Split(",")
                    Dim txtPIN As String, intAppType As Integer, txtAmount As Double, ValueDate As Date
                    command = New SqlClient.SqlCommand
                    txtPIN = LTrim(RTrim(strline(0).ToString))
                    intAppType = CInt(LTrim(RTrim(strline(1)).ToString))
                    txtAmount = CDbl(LTrim(RTrim(strline(2)).ToString))
                    ValueDate = CDate(LTrim(RTrim(strline(3)).ToString))



command.CommandText = "insert into tblSurePayBankPayment (txtPIN,intAppType,numAmount,dteValueDate) values (@txtPIN,@intAppType,@txtAmount,@ValueDate)"


        command.CommandType = CommandType.Text
        command.Parameters.Add(New SqlClient.SqlParameter("@txtPIN", SqlDbType.VarChar))
        command.Parameters("@txtPIN").Value = txtPIN

        command.Parameters.Add(New SqlClient.SqlParameter("@intAppType", SqlDbType.Int))
        command.Parameters("@intAppType").Value = intAppType

        command.Parameters.Add(New SqlClient.SqlParameter("@txtAmount", SqlDbType.Decimal))
        command.Parameters("@txtAmount").Value = txtAmount

        command.Parameters.Add(New SqlClient.SqlParameter("@ValueDate", SqlDbType.Date))
        command.Parameters("@ValueDate").Value = ValueDate

        command.CommandType = CommandType.Text
        command.Connection = conn
        command.ExecuteNonQuery()

        Next

                command = conn.CreateCommand

                command.CommandText = "select  txtPIN as PIN,intAppType as ApplicationTypeID,numAmount from tblSurePayBankPayment where cast(dtecreated as date) = '" & DateTime.Parse(Now.Date).ToString("yyyy-MM-dd") & "' and txtStatus = 'N'"

command.CommandText = "select  txtPIN as PIN,intAppType as ApplicationTypeID,numAmount from tblSurePayBankPayment where year(dtecreated) = '" & (Now.Date.Year) & "' and month(dtecreated) = '" & (Now.Date.Month) & "' and day(dtecreated) = '" & (Now.Date.Day) & "' and txtStatus = 'N'"


                daUser.SelectCommand = command
                daUser.Fill(dsUser, "SurePayBankPayment")
                dtUser = dsUser.Tables("SurePayBankPayment")

                If dtUser.Rows.Count = 0 Then

                    MsgBox(" No Records Found ")
                    DataGrid1.SetDataBinding(dsUser, "SurePayBankPayment")
                    Me.txttotal.Text = ""
                    Exit Sub

                Else

                End If
                Dim i As Integer = 0, ttotal As Double
                For i = 0 To dtUser.Rows.Count - 1
                    ttotal = ttotal + (dtUser.Rows(i).Item("numAmount"))
                    Me.txttotal.Text = ttotal.ToString("N###,0##.00")
                Next
                DataGrid1.SetDataBinding(dsUser, "SurePayBankPayment")
                conn.Close()
                MsgBox((num_rows + 1).ToString & " Payments Uploaded Successfully", MsgBoxStyle.Information)





            End If
            ' getUpload()
        Catch ex As Exception

            MsgBox("Sorry! an Error uploading ID:  " & ex.Message)

        End Try

    End Sub

Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Try

            If MsgBox("Are You Ready To Update List Now !!!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                Dim myCon As New SqlClient.SqlConnection
                Dim myComm As New SqlClient.SqlCommand
                Dim de As New SqlClient.SqlDataAdapter

                myCon.ConnectionString = cont_string
                myCon.Open()

                Dim sqlTran As SqlClient.SqlTransaction = myCon.BeginTransaction
                myComm = myCon.CreateCommand
                myComm.Transaction = sqlTran

                myComm.CommandText = "update a set a.dteBankPayment = b.dteValueDate from tblMemberApplication a , tblSurePayBankPayment b where(a.txtPIN = b.txtPIN) and a.fkiAppTypeId = b.intAppType and isnull(a.IsDeactivated,0) = 0 and b.txtStatus != 'U'"
                myComm.CommandType = CommandType.Text
                'myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                myComm.CommandText = "update b set b.txtStatus = 'U' from tblMemberApplication a , tblSurePayBankPayment b where(a.txtPIN = b.txtPIN) and a.fkiAppTypeId = b.intAppType and isnull(a.IsDeactivated,0) = 0"
                myComm.CommandType = CommandType.Text
                'myComm.Connection = myCon
                myComm.ExecuteNonQuery()

                sqlTran.Commit()

            Else
                Exit Sub
            End If

        Catch Ex As Exception
            MsgBox("" & Ex.Message)
        End Try

        MsgBox("SurePay Updated Completed Successfully...")


End Sub
End Class