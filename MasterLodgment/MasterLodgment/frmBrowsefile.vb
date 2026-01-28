Imports System.IO
Public Class frmBrowsefile
    Private Sub frmBrowsefile_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ShowAllDrives()
        DrivesList.SelectedIndex = 1
        '        Me.Text = Directory.GetCurrentDirectory
    End Sub
    Sub ShowAllDrives()
        Dim drives() As String
        drives = Directory.GetLogicalDrives()
        Dim aDrive As String
        DrivesList.Items.Clear()
        For Each aDrive In drives
            DrivesList.Items.Add(aDrive)
        Next
    End Sub
    Sub ShowFoldersInDrive(ByVal drive As String)
        Dim folders() As String
        Try
            folders = Directory.GetDirectories(drive)
        Catch exception As Exception
            MsgBox(exception.Message)
            Exit Sub
        End Try
        Dim fldr As String
        FoldersList.Items.Clear()
        Dim DI As DirectoryInfo
        For Each fldr In folders
            DI = New DirectoryInfo(fldr)
            FoldersList.Items.Add(DI.Name)
        Next
        Directory.SetCurrentDirectory(drive)
        Me.Text = Directory.GetCurrentDirectory
    End Sub
    Sub ShowFilesInFolder()
        Dim file As String
        Dim FI As FileInfo
        Dim i As String
        FilesList.Items.Clear()
        For Each file In Directory.GetFiles(Directory.GetCurrentDirectory, "*.csv")
            FI = New FileInfo(file)
            i = ".csv"
            FilesList.Items.Add(FI.Name)
        Next
    End Sub
    Private Sub DrivesList_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DrivesList.SelectedIndexChanged
        ShowFoldersInDrive(DrivesList.Text)
    End Sub
    Private Sub FoldersList_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FoldersList.SelectedIndexChanged
        Dim DI As DirectoryInfo
        Select Case FoldersList.Text
            Case ""
                MsgBox("Please select a folder to expand")
                Exit Sub
            Case ".."
                Directory.SetCurrentDirectory("..")
            Case Else
                Directory.SetCurrentDirectory(Directory.GetCurrentDirectory & "\" & _
                FoldersList.Text)
                Me.Text = Directory.GetCurrentDirectory
        End Select
        Dim folders() As String
        Dim selectedFolder As String = FoldersList.Text
        folders = Directory.GetDirectories(Directory.GetCurrentDirectory)
        FoldersList.Items.Clear()
        If Directory.GetCurrentDirectory <> _
        Directory.GetDirectoryRoot(selectedFolder) Then _
        FoldersList.Items.Add("..")
        Dim fldr As String
        For Each fldr In folders
            DI = New DirectoryInfo(fldr)
            FoldersList.Items.Add(DI.Name)
        Next
        ShowFilesInFolder()
    End Sub
    Private Sub FilesList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FilesList.SelectedIndexChanged
        Dim i As String = FilesList.SelectedItem
        Me.lblfilePath.Text = Path.GetFullPath(i)
        frmUploadOthers.lblFileRName.Text = Path.GetFileNameWithoutExtension(i)
        frmUploadOthers.lblFilePath.Text = Me.lblfilePath.Text
        frmUploadOthers.txtfilename.Text = i
        fileName = i
        Me.Close()
    End Sub
End Class

