Imports System.IO

Public Class MailAttachmentUpload
' this function will return all the files in the upload folder
Public Function getFiles(ByVal AttachmentFolderPath As String) As List(Of String)

          Dim lstAttachmentNames As New List(Of String)
            If Directory.Exists(AttachmentFolderPath) Then
                 Dim filesName As String(), i As Integer = 0
                 filesName = Directory.GetFiles(AttachmentFolderPath)
                    Do While i < filesName.Length
                              lstAttachmentNames.Add(filesName(i))
                              i = i + 1
                             MsgBox("" & lstAttachmentNames(i))
                    Loop
            Else
            End If

          Return lstAttachmentNames

End Function

Public Sub deteleFiles(ByVal FilePath As String)

          If File.Exists(FilePath) Then
                File.Delete(FilePath)
          Else
          End If

End Sub

End Class
