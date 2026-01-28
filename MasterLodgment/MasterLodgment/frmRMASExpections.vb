Imports System
Imports System.IO
Imports System.Collections
Imports System.Text
Public Class frmRMASExpections
Dim OFD As New System.Windows.Forms.OpenFileDialog
Dim fls As New List(Of fileProperties)

Private Sub frmRMASExpections_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


End Sub

Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowse.Click

Dim Counter As Integer
        Dim lstfileName As New ArrayList
        Dim fname As String, data As String
        'Dim fund As Integer
        Dim i As Integer = 0

Try


        lstfileName.Clear()
        OFD.CheckFileExists = True
        OFD.Title = "Select file(s) to attach"
        OFD.Multiselect = True
        OFD.ShowDialog()

        For Counter = 0 To UBound(OFD.FileNames)
            'lstfileName.Add(OFD.FileNames(Counter))
            Dim fp As New fileProperties


            fname = OFD.FileNames(Counter).ToString
            Dim aryfile As Array = fname.Split("\")
            Array.Reverse(aryfile)
            fileName = aryfile(0)
            i = aryfile.Length - 1

            fp = GetFileText(OFD.FileNames(Counter).ToString, fileName)

                    If IsNothing(fp) = False Then
                    fls.Add(fp)
                    Else
                    End If

            'My.Computer.FileSystem.DeleteFile(fname)
            'My.Computer.FileSystem.WriteAllText(fname, data.ToString, False)

        Next
       ' DataGrid1.DataSource = fls

        gridXMLException.Columns.Clear()
        gridXMLException.Rows.Clear()
        gridXMLException.ColumnCount = 4
        gridXMLException.AllowUserToAddRows = False
        gridXMLException.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        gridXMLException.Columns(0).HeaderText = "FileName"
        gridXMLException.Columns(0).Width = 150

        gridXMLException.Columns(1).HeaderText = "Description"
        gridXMLException.Columns(1).Width = 350

        gridXMLException.Columns(2).HeaderText = "Has Default Employer Code?"
        gridXMLException.Columns(2).Width = 300
        gridXMLException.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter
        gridXMLException.Columns(3).HeaderText = "Has Default Instrument Code?"
        gridXMLException.Columns(3).Width = 300
        gridXMLException.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter

        Counter = 0
           Do While Counter < fls.Count

                      Dim row As Object() = New Object() {fls(Counter).FileName, fls(Counter).Description, fls(Counter).HasDefaultEmployee, fls(Counter).HasDefaultInstrument}
                   ' If fls(Counter).FileName.ToString = "" Then

                    '          Else
                              gridXMLException.Rows.Add(row)
                    'End If

                      Counter = Counter + 1
          Loop
gridXMLException.ClearSelection()
       MsgBox(fls.Count & " File(s) Found with Exception..", , "Master Lodgement")

Catch ex As Exception
MsgBox("" & ex.Message)
End Try


End Sub

Function GetFileText(ByVal name As String, ByVal fileName As String) As fileProperties
        Dim a As New StringBuilder
        Dim strFirst As String = ""
        Dim strSecond As String = ""
        Dim EntireFile As String
        Dim oRead As System.IO.StreamReader
        Dim fl As New fileProperties

        If System.IO.File.Exists(name) Then
            oRead = File.OpenText(name)
            EntireFile = oRead.ReadToEnd()
           ' MsgBox("" & EntireFile.ToString)
           ' If fund = 1 Then
          If EntireFile.Contains("OTH20000000") = True Or EntireFile.Contains("PEC000000000000") = True Then

                    If EntireFile.Contains("OTH20000000") = True Then

                              fl.HasDefaultInstrument = True
                              fl.Description = getFileDescription(fileName.Replace(".xml", ""))

                    End If

                    If EntireFile.Contains("PEC000000000000") Then

                              fl.HasDefaultEmployee = True
                              fl.Description = getFileDescription(fileName.Replace(".xml", ""))

                    End If
          fl.FileName = fileName
          Return fl
          Else
          Return Nothing
          End If


            oRead.Dispose()
            oRead.Close()


        End If



    End Function

Private Function getFileDescription(ByVal returnCode As String) As String
        Dim sql As String = ""
        Dim conn As New SqlClient.SqlConnection
        Dim cont_string As String = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;User ID=ibs;Pwd=vaug"
Try


        conn.ConnectionString = cont_string


        Dim DS As DataSet
        Dim MyDataAdapter As SqlClient.SqlDataAdapter
        Dim dtUser As New DataTable
        MyDataAdapter = New SqlClient.SqlDataAdapter("select return_desc from rmas..returns where return_code ='" & returnCode & "'", conn)
        MyDataAdapter.SelectCommand.CommandType = CommandType.Text

        DS = New DataSet()
        MyDataAdapter.Fill(DS, "LogdementDetail")
        dtUser = DS.Tables("LogdementDetail")

        MyDataAdapter.Dispose() 'Dispose of the DataAdapter.
        conn.Close() 'Close the connection.
        Return CStr(dtUser.Rows(0).Item(0).ToString)





Catch ex As Exception

End Try

End Function

End Class


Public Class fileProperties
Dim nfile As String
Dim desc As String
Dim employer As Boolean = False
Dim instrument As Boolean = False

Property FileName() As String
        Get
            Return nfile
        End Get
        Set(ByVal value As String)
            nfile = value
        End Set
End Property

Property Description() As String
        Get
            Return desc
        End Get
        Set(ByVal value As String)
            desc = value
        End Set
End Property

Property HasDefaultEmployee() As Boolean
        Get
            Return employer
        End Get
        Set(ByVal value As Boolean)
            employer = value
        End Set
End Property

Property HasDefaultInstrument() As Boolean
        Get
            Return instrument
        End Get
        Set(ByVal value As Boolean)
            instrument = value
        End Set
End Property

End Class