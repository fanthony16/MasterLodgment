Imports System
Imports System.Threading
Imports System.DirectoryServices.AccountManagement
Imports System.Text

Public Class Form5

    Private Sub btnAddNodes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddNodes.Click


        Dim vbool As Boolean
        Dim pc As PrincipalContext = New PrincipalContext(ContextType.Domain, "PENSURE-NIGERIA.COM")

        vbool = pc.ValidateCredentials(Me.txtUserName.Text, Me.txtPassword.Text)
        If vbool = True Then
            MsgBox("Connected")

            Dim pcc As PrincipalContext = New PrincipalContext(ContextType.Domain, "PENSURE-NIGERIA.COM", "DC=PENSURE-NIGERIA,DC=com")
            Dim dsName As String
            Dim uPrincipal As UserPrincipal
            uPrincipal = UserPrincipal.FindByIdentity(pcc, IdentityType.SamAccountName, txtUserName.Text)
            Dim groups As PrincipalSearchResult(Of Principal)

            groups = uPrincipal.GetGroups(pc)
            dsName = uPrincipal.MiddleName

            MsgBox("My Group is " & dsName)
            Dim b As GroupPrincipal
            For Each b In groups
                If b.DisplayName = "IT Group" Then
                    MsgBox("Found ")
                End If
            Next b

        Else
            MsgBox("Invalid Logon")
        End If

       


    End Sub


    Private Sub Form5_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '   Main()
        Me.ContextMenuStrip = Me.ContextMenuStrip1

    End Sub
    Public Sub ThreadProc()
        Dim i As Integer
        For i = 0 To 9
            'Console.WriteLine("ThreadProc: {0}", i)
            ' MsgBox("ThreadProc: {0}" & i)
            lblFilePath.Text = i
            ' Yield the rest of the time slice.
            Thread.Sleep(0)
        Next
    End Sub
    Public Sub Main()
        'Console.WriteLine("Main thread: Start a second thread.")

        MsgBox("Main thread: Start a second thread.")
        ' The constructor for the Thread class requires a ThreadStart 
        ' delegate.  The Visual Basic AddressOf operator creates this
        ' delegate for you.
        Dim t As New Thread(AddressOf ThreadProc)

        ' Start ThreadProc.  Note that on a uniprocessor, the new 
        ' thread does not get any processor time until the main thread 
        ' is preempted or yields.  Uncomment the Thread.Sleep that 
        ' follows t.Start() to see the difference.
        t.Start()
        Thread.Sleep(0)

        Dim i As Integer
        For i = 1 To 4
            '  Console.WriteLine("Main thread: Do some work.")
            ' MsgBox("Main thread: Do some work.")
            Thread.Sleep(0)
        Next

        'Console.WriteLine("Main thread: Call Join(), to wait until ThreadProc ends.")
        ' MsgBox("Main thread: Call Join(), to wait until ThreadProc ends.")
        t.Join()
        'Console.WriteLine("Main thread: ThreadProc.Join has returned.  Press Enter to end program.")
        ' MsgBox("Main thread: ThreadProc.Join has returned.  Press Enter to end program.")
        ' Console.ReadLine()
    End Sub



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim myStream As IO.Stream
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True

        If saveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
            myStream = saveFileDialog1.OpenFile()

            Using sw As IO.StreamWriter = New IO.StreamWriter(myStream)
                ' Add some text to the file.
                sw.Write("This is the ")
                sw.WriteLine("header for the file.")
                sw.WriteLine("-------------------")
                ' Arbitrary objects can also be written to the file.
                sw.Write("The date is: ")
                sw.WriteLine(DateTime.Now)
                sw.Close()
            End Using

            If (myStream IsNot Nothing) Then
                ' Code to write the stream goes here.
                myStream.Close()
            End If
        End If


        '  Me.Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug;Connect Timeout=1000"


        Dim myConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(cont_string)
        myConnection.Open()
        Dim myCommand As SqlClient.SqlCommand
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable


        myCommand = New SqlClient.SqlCommand("ml_sp_atestingReport", myConnection)
        myCommand.CommandTimeout = 1000
        myCommand.CommandType = CommandType.StoredProcedure

        'myCommand.Parameters.Add(New SqlClient.SqlParameter("@EffectiveDate", SqlDbType.DateTime))
        'myCommand.Parameters("@EffectiveDate").Value = CDate(txtProcessDate.Value)

        ' MsgBox("" & CDate(txtProcessDate.Value).Date)


        daUser.SelectCommand = myCommand
        daUser.Fill(dsUser, "BatchUpdate")
        dtUser = dsUser.Tables("BatchUpdate")

        Label2.Text = dtUser.Rows.Count

    End Sub

    Private Sub Form5_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseClick

        If e.Button = Windows.Forms.MouseButtons.Right Then

            Me.ContextMenuStrip1.Show(Me, e.Location)
        End If

    End Sub

    Private Sub ContextMenuStrip1_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContextMenuStrip1.ItemClicked

        MsgBox("" & ContextMenuStrip1.Items(0).ToString())

    End Sub

   

    
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click


        Dim sb As New StringBuilder
        Dim updateDate As Date = Date.Now
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "."
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        command.Connection = conn

        command.CommandText = "select a.*,AgentName  from tblComplaints a, tblCallHistory b where Call_ID = fkiCallID and fkiCallID = 1"


        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "MemberInformationView")
        dtUser = dsUser.Tables("MemberInformationView")

        conn.Close()

        If dtUser.Rows.Count > 0 Then
            Dim i As Integer = 0

            Do While i < dtUser.Rows.Count
                sb.Append("" & (i + 1) & " :  " & dtUser.Rows(i).Item("Description"))
                sb.AppendLine()
                'sb.Append("<br></br>")
                i = i + 1
            Loop

        End If

        MsgBox("" & sb.ToString)



    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click



        Dim sb As New StringBuilder
        Dim updateDate As Date = Date.Now
        Dim conn As New SqlClient.SqlConnection, command As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim db As New DbConnection
        db.DatabaseName = "RiskCo"
        db.ServerName = "."
        db.UserName = "ibs"
        db.Password = "vaug"
        conn = db.con
        conn.Open()

        command.Connection = conn

        command.CommandText = "select a.*,AgentName  from tblCallDataUpdateRequest a, tblCallHistory b where Call_ID = fkiCallID and fkiCallID = 1"


        command.CommandType = CommandType.Text
        daUser.SelectCommand = command
        daUser.Fill(dsUser, "MemberInformationView")
        dtUser = dsUser.Tables("MemberInformationView")

        conn.Close()

        If dtUser.Rows.Count > 0 Then
            Dim i As Integer = 0

            Do While i < dtUser.Rows.Count
                sb.Append("" & (i + 1) & " :  " & dtUser.Rows(i).Item("Address1") & " | " & dtUser.Rows(i).Item("Address2") & " | " & dtUser.Rows(i).Item("Address2") & " | " & dtUser.Rows(i).Item("LGA") & " | " & dtUser.Rows(i).Item("State") & " | ")
                sb.AppendLine()
                'sb.Append("<br></br>")
                i = i + 1
            Loop

        End If

        MsgBox("" & sb.ToString)



    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        ' Process.Start("", )
        OpenFileDialog.ShowDialog()
        Me.lblFilePath.Text = OpenFileDialog.FileName
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Process.Start("Excel", lblFilePath.Text)
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        'Dim name As String = "Femi"
        'Dim surname As String = "Taiwo"
        'Dim fullname As String = ""
        'MsgBox("" & String.Format("{0} {1}", name, surname))


Dim ss As String = "RSA Q3-2019 Mini-Stmt."

MsgBox("" & ss.Split("-")(0).ToString().Split(" ")(1))



    End Sub
End Class