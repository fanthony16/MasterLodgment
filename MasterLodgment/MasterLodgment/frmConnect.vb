Public Class frmConnect
    Private Sub btnConnect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConnect.Click

        If Me.rdRSA.Checked = True Then
            dbtype = 1
          '  cont_string = "data Source=.;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=sa;Pwd=fanthony16"
            cont_string = "data Source=p-enpower;Initial Catalog=Moneybook_FUND;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"

            ConnectedDbase = "  Connected to : " & Me.rdRSA.Text
            frmParents.connectedDB = ConnectedDbase
        ElseIf Me.rdRetiree.Checked = True Then
            dbtype = 0
            cont_string = "data Source=p-enpower;Initial Catalog=MoneyBook_RSAR;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
            ConnectedDbase = "  Connected to : " & Me.rdRetiree.Text
            frmParents.connectedDB = ConnectedDbase
        ElseIf Me.rdWAPC.Checked = True Then
            dbtype = 2
            cont_string = "data Source=p-enpower;Initial Catalog=MoneyBook_WAP;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
            ConnectedDbase = "  Connected to : " & Me.rdWAPC.Text
            frmParents.connectedDB = ConnectedDbase
        ElseIf Me.rdGuiness.Checked = True Then
            dbtype = 3

            cont_string = "data Source=p-enpower;Initial Catalog=MoneyBook_GGF;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
            ConnectedDbase = "  Connected to : " & Me.rdGuiness.Text
            frmParents.connectedDB = ConnectedDbase

        ElseIf Me.rdTransitional.Checked = True Then

            dbtype = 4
            cont_string = "data Source=p-enpower;Initial Catalog=MoneyBook_PTF;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
            ConnectedDbase = "  Connected to : " & Me.rdTransitional.Text
            frmParents.connectedDB = ConnectedDbase

        ElseIf Me.rdUBN.Checked = True Then
            dbtype = 5
            cont_string = "data Source=p-enpower;Initial Catalog=MoneyBook_UBN;Connection Timeout=1000;Max Pool Size=600;User ID=ibs;Pwd=vaug"
            ConnectedDbase = "  Connected to : " & Me.rdUBN.Text
            frmParents.connectedDB = ConnectedDbase

        End If

        Me.Close()
        

    End Sub

   
    Private Sub frmConnect_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class