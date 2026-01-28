Public Class frmNewProgramConcept
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim myConnectionString As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=masterclient"


        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(myConnectionString)
        myConnection.Open()
        Try

            Dim catDA As SqlClient.SqlDataAdapter = New SqlClient.SqlDataAdapter()
            Dim dtUser As New DataTable
            catDA.SelectCommand = New SqlClient.SqlCommand("getPartInfo", myConnection)
            catDA.SelectCommand.CommandType = CommandType.StoredProcedure
            catDA.SelectCommand.Parameters.AddWithValue("@PinNo", txtPin.Text)
            catDA.SelectCommand.Parameters.AddWithValue("@FirstName", "")
            catDA.SelectCommand.Parameters.AddWithValue("@OtherName", "")
            catDA.SelectCommand.Parameters.AddWithValue("@Surname", "")
            catDA.SelectCommand.Parameters("@FirstName").Direction = ParameterDirection.Output
            catDA.SelectCommand.Parameters("@OtherName").Direction = ParameterDirection.Output
            catDA.SelectCommand.Parameters("@Surname").Direction = ParameterDirection.Output
            Dim catDS As DataSet = New DataSet()
            catDA.Fill(catDS, "tblpeople")

            txtSurname.Text = catDS.Tables(0).Rows(0).Item(0).ToString()
            txtOthername.Text = catDS.Tables(0).Rows(0).Item(1).ToString()
            txtfirstname.Text = catDS.Tables(0).Rows(0).Item(2).ToString()



            'SqlParameter sqlParam = com.Parameters.Add("@ReturnValue", SqlDbType.Int); 
            '// set the direction flag so that it will be filled with the return value 
            'myParm.Direction = ParameterDirection.ReturnValue;

            '            int returnValue = (int)com.Parameters["@ReturnValue"].Value









        Finally
            myConnection.Close()
        End Try


    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim mycmd As New SqlClient.SqlCommand
        Dim cont As New SqlClient.SqlConnection
        Dim contStr As String = "data Source=p-enpower;Initial Catalog=RiskCo;User ID=ibs;Pwd=masterclient"

        'Dim sNWind As String = ""
        'Dim conn As New SqlClient.SqlConnection
        'conn.ConnectionString = "data Source=p-enpower;Initial Catalog=Enpower_midas;User ID=ibs;Pwd=masterclient"
        'conn.Open()
        'Dim cmdUser As New SqlClient.SqlCommand
        'Dim daUser As New SqlClient.SqlDataAdapter
        'Dim dsUser As New DataSet
        'Dim dtUser As New DataTable

        'cmdUser = CONN.CreateCommand
        'sNWind = "select a.pkiMemberID from tblMemberFundInformation a 	inner join tblPeople b on a.fkiPersonID = b.pkiPersonID	where  b.txtIDno = '" & v & "'"
        'cmdUser.CommandText = sNWind
        cont.ConnectionString = contStr
        cont.Open()
        mycmd = cont.CreateCommand
        Dim a As String = ""
        Dim b As String = ""
        Dim c As String = ""
        'mycmd.CommandText = "getPartInfo"
        'mycmd.CommandType = CommandType.StoredProcedure
        'Dim Param1 As New SqlClient.SqlParameter("@PinNo", Me.txtPin.Text)


        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        MyDataAdapter = New SqlClient.SqlDataAdapter("getPartInfo", cont)

        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@PinNo", _
                SqlDbType.NVarChar, 100))
        MyDataAdapter.SelectCommand.Parameters("@PinNo").Value = Trim(txtPin.Text)

        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@FirstName", _
                SqlDbType.NVarChar, 100))
        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@OtherName", _
                        SqlDbType.NVarChar, 100))
        MyDataAdapter.SelectCommand.Parameters.Add(New SqlClient.SqlParameter("@Surname", _
                SqlDbType.NVarChar, 100))



        MyDataAdapter.SelectCommand.Parameters("@FirstName").Direction = ParameterDirection.Output
        MyDataAdapter.SelectCommand.Parameters("@OtherName").Direction = ParameterDirection.Output
        MyDataAdapter.SelectCommand.Parameters("@Surname").Direction = ParameterDirection.Output


        Dim aaa As String = MyDataAdapter.SelectCommand.Parameters("@FirstName").Value
        MsgBox("" & aaa)

        'Dim Param2 As New SqlClient.SqlParameter("@FirstName", a)
        'Dim Param3 As New SqlClient.SqlParameter("@OtherName", b)
        'Dim Param4 As New SqlClient.SqlParameter("@Surname", c)
        'Param1.Direction = ParameterDirection.Input
        'Param2.Direction = ParameterDirection.Output
        'Param3.Direction = ParameterDirection.Output
        'Param4.Direction = ParameterDirection.Output
        'mycmd.Parameters.Add(Param1)
        'mycmd.Parameters.Add(Param2)
        'mycmd.Parameters.Add(Param3)
        'mycmd.Parameters.Add(Param4)


        'MsgBox("" & a & "  " & b & "  " & "  " & c)
        'mycmd.ExecuteNonQuery()

        cont.Close()

        cont = Nothing

    End Sub

    Private Sub frmNewProgramConcept_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class