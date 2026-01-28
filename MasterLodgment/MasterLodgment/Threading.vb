Imports System
Imports System.Threading

Public Class Threading
    Dim elab_inProgress As Boolean
    Private Shared Sub Threading_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        Form_Inst = Me

    End Sub

    Public Shared Sub ChangeLabelColor()

        'While (elab_inProgress = True)

        '    Form_Inst.Label_Elab.Text = "WORKING ..."
        '    Form_Inst.Label_Elab.ForeColor = Drawing.Color.Gold
        '    Threading.Thread.Sleep(750)
        '    Form_Inst.Label_Elab.ForeColor = Drawing.Color.Red
        '    Threading.Thread.Sleep(750)

        'End While

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim LABEL_ELAB_THREAD = New System.Threading.Thread(AddressOf ChangeLabelColor)
        LABEL_ELAB_THREAD.Name = "Elaboration Thread"
        '   LABEL_ELAB_THREAD.Priority = Threading.ThreadPriority.Normal
        LABEL_ELAB_THREAD.Start()
    End Sub
End Class