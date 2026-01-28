Public Class Lodgments


    Public Function getLodgmentByClient(ByVal clientID As Integer, ByVal conts As String) As DataTable
        'Dim sql As String = ""
        'Dim ttotal As Double = 0
        Dim conn As New SqlClient.SqlConnection
        conn.ConnectionString = cont_string
        conn.Open()
        Dim cmdUser As New SqlClient.SqlCommand
        Dim daUser As New SqlClient.SqlDataAdapter
        Dim dsUser As New DataSet
        Dim dtUser As New DataTable
        Dim i As Integer = 0
        cmdUser = conn.CreateCommand


    End Function


End Class
