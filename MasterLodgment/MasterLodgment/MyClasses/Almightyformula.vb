Imports System.Math
Public Class Almightyformula
    Private a, b, c As Integer, Amt As Double, title As String, re As String, tBDate As Date, PCDate As Date, PEDate As Date, prelatn As String
    Property Set_a() As Integer
        Get
            Set_a = a
        End Get
        Set(ByVal Value As Integer)
            a = Value
        End Set
    End Property
    Property Set_b() As Integer
        Get
            Set_b = b
        End Get
        Set(ByVal Value As Integer)
            b = Value
        End Set
    End Property
    Property Set_c() As Integer
        Get
            Set_c = c
        End Get
        Set(ByVal Value As Integer)
            c = Value
        End Set
    End Property
    Public Sub calculateRoot(ByVal sign As Boolean)
        Dim x1 As Double, x2 As Double
        If sign = True Then
            x1 = (b + Sqrt((b * b) - (4 * a * c))) / 2 * a
            MsgBox("Calculated x1 is..." & " " & x1)
        Else
            x2 = (b - Sqrt((b * b) - (4 * a * c))) / 2 * a
            MsgBox("Calculated x2 is..." & " " & x2)
        End If
    End Sub

End Class
