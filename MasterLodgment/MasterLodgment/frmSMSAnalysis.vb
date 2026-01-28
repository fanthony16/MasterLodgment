Imports System.IO
Public Class frmSMSAnalysis

    Private Sub btnUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpload.Click

        Dim sConnectionString, strFilePath As String
        Try
            strFilePath = "C:\sms\2008\Jul08"
            sConnectionString = ("Provider=Microsoft.Jet.OLEDB.4.0;" & _
                               "Data Source=" & strFilePath & ";" & _
                               "Extended Properties=""text;HDR=YES;FMT=Delimited""")
            Dim objConn As New System.Data.OleDb.OleDbConnection(sConnectionString)
            objConn.Open()
            'Dim da As New System.Data.OleDb.OleDbDataAdapter("Select * from IDRIS_20090130194300.txt", objConn)
            Dim t As String = Me.lblFileRName.Text
            Dim u As String = Me.txtfilename.Text
            Dim s As String = "select * from " + u
            Dim da As New System.Data.OleDb.OleDbDataAdapter(s, objConn)
            Dim ds As New DataSet(t)
            da.Fill(ds, u)
            Dim dt As DataTable
            Dim v, w, x, z As String, y As String
            Dim q, r, n, m As Integer
            Dim dr() As DataRow
            dt = ds.Tables(u)
            q = dt.Columns.Count
            r = dt.Rows.Count
            n = 0
            m = 0
            dr = dt.Select()
            Do While n < dt.Rows.Count
                Do While m < dt.Columns.Count
                    v = dr(n).Item(m)
                    w = dr(n).Item(1 - m)
                    x = dr(n).Item(2 - m)
                    y = dr(n).Item(3 - m)
                    y = y.Remove(100, y.Length - 100)
                    z = dr(n).Item(4 - m)
                    Dim myCon As New SqlClient.SqlConnection
                    Dim myComm As New SqlClient.SqlCommand
                    Dim de As New SqlClient.SqlDataAdapter
                    myCon.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=SMSAnalysis;User ID=sa;Pwd=sa"
                    myCon.Open()
                    'myComm.CommandText = "insert into SMS_Upload (ID_SMS,Phone_no,PFA_name,SMS_Message,D_ate) values ( '" & v & "','" & w & "','" & x & "','" & y & "','" & z & "' ); "
                    myComm.CommandText = "insert into SMS_File_Upload (ID_SMS,Phone_no,PFA_name,SMS_Message,D_ate) values ( '" & v & "','" & w & "','" & x & "','" & y & "','" & z & "' ); "
                    myComm.CommandType = CommandType.Text
                    myComm.Connection = myCon
                    myComm.ExecuteNonQuery()
                    myCon.Close()
                    m = m + q
                Loop
                m = 0
                n = n + 1
            Loop
            MsgBox("Upload Completed..." & " With a total of " & " " & r & " " & "Records" & " " & "Loaded")
        Catch exception As Exception
            MsgBox(exception.Message)
            rollback()
            Exit Sub
        End Try
        ldata()
    End Sub
    Private Sub rollback()
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, myComn As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        myCon.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=SMSAnalysis;User ID=sa;Pwd=sa; connection timeout= 0"
        myCon.Open()
        myComn.CommandText = "Delete From SMS_File_Upload "
        myComn.CommandType = CommandType.Text
        myComn.Connection = myCon
        myComn.ExecuteNonQuery()
        myCon.Close()
    End Sub
    Private Sub ldata()
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, myComn As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        myCon.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=SMSAnalysis;User ID=sa;Pwd=sa; connection timeout= 0"

        myCon.Open()
        myComm.CommandText = "insert into SMS_Upload select * From SMS_File_Upload"
        ' where D_ate not in (select distinct D_ate from Sent_SMS); "
        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        myComm.ExecuteNonQuery()

        rollback()
        ' myComn.CommandText = "Delete From SMS_File_Upload "
        'myComn.CommandType = CommandType.Text
        'myComn.Connection = myCon
        'myComn.ExecuteNonQuery()
        'myCon.Close()
    End Sub
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, myComn As New SqlClient.SqlCommand
        Dim de As New SqlClient.SqlDataAdapter
        myCon.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=SMSAnalysis;User ID=sa;Pwd=sa; connection timeout= 0"

        myCon.Open()
        myComm.CommandText = "insert into Sent_SMS select  * From SMS_Upload where D_ate not in (select distinct D_ate from Sent_SMS); "
        myComm.CommandType = CommandType.Text
        myComm.Connection = myCon
        myComm.ExecuteNonQuery()

        myComn.CommandText = "Delete From SMS_Upload "
        myComn.CommandType = CommandType.Text
        myComn.Connection = myCon
        myComn.ExecuteNonQuery()
        myCon.Close()
        MsgBox("Update Completed Successfully...")
    End Sub
    Private Sub btnAnalyse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnalyse.Click
        Dim myCon As New SqlClient.SqlConnection
        Dim myComm, myComn, myComu, myComx As New SqlClient.SqlCommand
        Dim dw As DataTable, dc As DataTable, du As DataTable
        Dim dx, dy, dz As New SqlClient.SqlDataAdapter
        Dim ds, dt, db As New DataSet
        myCon.ConnectionString = "data Source=b-ENPOWER;Initial Catalog=SMSAnalysis;User ID=sa;Pwd=sa"
        myCon.Open()
        myComm = myCon.CreateCommand
        myComn = myCon.CreateCommand
        myComu = myCon.CreateCommand
        myComm.CommandText = "select * from Sent_SMS where SMS_Message like '%reciev%' and month(D_ate)= " & Month(Me.txtdate.Text) & " AND year(D_ate)= " & Year(Me.txtdate.Text) & "; "
        myComn.CommandText = "select * from Sent_SMS where SMS_Message like '%Welcome%' and month(D_ate)= " & Month(Me.txtdate.Text) & " AND year(D_ate)= " & Year(Me.txtdate.Text) & "; "
        myComu.CommandText = "select * from Sent_SMS where SMS_Message not like '%Welcome%' and SMS_Message not like '%reciev%' and month(D_ate)= " & Month(Me.txtdate.Text) & " AND year(D_ate)= " & Year(Me.txtdate.Text) & "; "
        dx.SelectCommand = myComm
        dy.SelectCommand = myComn
        dz.SelectCommand = myComu
        dx.Fill(ds, "Sent_SMS")
        dy.Fill(dt, "Sent_SMS")
        dz.Fill(db, "Sent_SMS")
        dw = ds.Tables("Sent_SMS")
        dc = dt.Tables("Sent_SMS")
        du = db.Tables("Sent_SMS")
        Dim a As Integer = dw.Rows.Count
        Dim b As Integer = dc.Rows.Count
        Dim c As Integer = du.Rows.Count
        Dim d As Integer = Month(Me.txtdate.Text)
        Dim mon As String = ""
        Select Case d
            Case Is = "1"
                mon = "January"
            Case Is = "2"
                mon = "February"
            Case Is = "3"
                mon = "March"
            Case Is = "4"
                mon = "April"
            Case Is = "5"
                mon = "May"
            Case Is = "6"
                mon = "June"
            Case Is = "7"
                mon = "July"
            Case Is = "8"
                mon = "August"
            Case Is = "9"
                mon = "September"
            Case Is = "10"
                mon = "October"
            Case Is = "11"
                mon = "November"
            Case Is = "12"
                mon = "December"
        End Select
        myComx.CommandText = "insert into SMS_Result values('" & Month(Me.txtdate.Text) & "', '" & mon & "','" & Year(Me.txtdate.Text) & "','" & b & "','" & a & "','" & c & "') "
        myComx.CommandType = CommandType.Text
        myComx.Connection = myCon
        myComx.ExecuteNonQuery()
        myCon.Close()
        MsgBox("Analysis Completed...")
    End Sub

    Private Sub frmSMSAnalysis_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Top = 200
        Me.Left = 350
    End Sub
    Private Sub btnbrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbrowse.Click
        Dim i As New frmBrowsefile
        i.Show()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class
