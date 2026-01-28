Imports System.Xml
Public Class frmRMASXML
Dim fFile As String = "C:\deleted\PFAMFR300.xml"
Private Sub frmRMASXML_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



End Sub

Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

Dim reader As New XmlTextReader(fFile)
While reader.Read()
    Select Case reader.NodeType
        Case XmlNodeType.Element
            listBox1.Items.Add("<" + reader.Name & ">")
            Exit Select
        Case XmlNodeType.Text
            listBox1.Items.Add(reader.Value)
            Exit Select
        Case XmlNodeType.EndElement
            listBox1.Items.Add("")
            Exit Select
    End Select
End While

End Sub

Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        Dim xmlDoc As New XmlDocument()
        xmlDoc.Load(fFile)
        Dim nodes As XmlNodeList = xmlDoc.DocumentElement.SelectNodes("/return/header")
        Dim rCode As String = "", rDesc As String = "", rDate As Date, rOCode As String

        For Each node As XmlNode In nodes
            rCode = node.SelectSingleNode("return-code").InnerText
            rDesc = node.SelectSingleNode("return-desc").InnerText
            rDate = CDate(node.SelectSingleNode("as-at-date").InnerText)
            rOCode = node.SelectSingleNode("operator-code").InnerText
            MessageBox.Show(rCode & " " & rDesc & " " & rDate.ToString & " " & rOCode.ToString)
        Next


End Sub

Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        Dim xmlDoc As New XmlDocument()
        xmlDoc.Load(fFile)
        Dim nodes As XmlNodeList = xmlDoc.DocumentElement.SelectNodes("/return/body/scheme")
        Dim innernodes As XmlNodeList
        Dim schemeCode As String = "", iCode As String = "", iDesc As String, inum As Double

        For Each node As XmlNode In nodes
                    schemeCode = node.SelectSingleNode("code").InnerText

                    innernodes = node.SelectNodes("data")
                   ' MsgBox("" & innernodes.Count)
                    'iCode = innernodes.Item(0).InnerText
                    For Each nod As XmlNode In innernodes
                              iCode = nod.SelectSingleNode("item-code").InnerText
                              iDesc = nod.SelectSingleNode("item-desc").InnerText
                              inum = nod.SelectSingleNode("current-period-amount").InnerText
                    Next


                  '  If node.HasChildNodes = True Then
                  '  MsgBox("" & node.ChildNodes.Count)
                  'iCode = node.ChildNodes.Item(0).InnerText
                  '            For Each childnode As XmlNode In node.ChildNodes
                  '                      iCode = childnode.SelectSingleNode("item-code").InnerText
                  '            Next
                  '            Else
                  '  schemeCode = node.SelectSingleNode("code").InnerText

                  '  End If
           
        Next

End Sub
End Class
Public Class mfr300

          Dim code As Integer
          Dim iCode As Integer
          Dim iDesc As String
          Dim curAmount As Double

Property FundCode() As Integer
        Get
            Return code
        End Get
        Set(ByVal value As Integer)
            code = value
        End Set
End Property

Property ItemCode() As Integer
        Get
            Return iCode
        End Get
        Set(ByVal value As Integer)
            iCode = value
        End Set
End Property

Property ItemDesc() As String
        Get
            Return iDesc
        End Get
        Set(ByVal value As String)
            iDesc = value
        End Set
End Property

Property CurrentAmount() As Double
        Get
            Return curAmount
        End Get
        Set(ByVal value As Double)
            curAmount = value
        End Set
End Property

End Class