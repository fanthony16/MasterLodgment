Imports System.Configuration
Imports System.Data.SqlClient
Public Class DbConnection
    Dim server As String, user As String, pword As String, Dbase As String


    Property ServerName() As String
        Get
            ServerName = server
        End Get

        Set(ByVal Value As String)

            server = Value

        End Set
    End Property


    Property UserName() As String
        Get
            UserName = user
        End Get

        Set(ByVal Value As String)

            user = Value

        End Set
    End Property

    Property Password() As String
        Get
            Password = pword
        End Get

        Set(ByVal Value As String)

            pword = Value

        End Set
    End Property
    Property DatabaseName() As String

        Get
            DatabaseName = Dbase
        End Get

        Set(ByVal Value As String)

            Dbase = Value

        End Set
    End Property
    Public Function con() As SqlClient.SqlConnection

        Dim conn As New SqlClient.SqlConnection
        Dim con_string As String
        con_string = "data Source=" & server & ";Initial Catalog=" & Dbase & ";Connection Timeout=2000;User ID=" & user & ";Pwd=" & pword & ""
        conn.ConnectionString = con_string
        Return conn

    End Function

End Class
