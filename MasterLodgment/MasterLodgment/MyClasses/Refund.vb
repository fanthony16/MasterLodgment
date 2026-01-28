Public Class RefundCls

    Dim intLodgmentID As Integer
    Dim intClientID As Integer
    Dim numBalance As Decimal
    Dim numRefundAmount As Decimal


    Property LodgmentID() As Integer
        Get
            Return intLodgmentID
        End Get
        Set(ByVal value As Integer)
            intLodgmentID = value
        End Set
    End Property

    Property ClientID() As Integer

        Get
            Return intClientID
        End Get
        Set(ByVal value As Integer)
            intClientID = value
        End Set

    End Property
    Property Balance() As Decimal

        Get
            Return numBalance
        End Get
        Set(ByVal value As Decimal)
            numBalance = value
        End Set

    End Property

    Property RefundAmount() As Decimal

        Get
            Return numRefundAmount
        End Get
        Set(ByVal value As Decimal)
            numRefundAmount = value
        End Set

    End Property


    'Public Function PopulateStates() As List(Of States)


    '    Dim state As New List(Of States)



    '    Return state

    'End Function



    'Public Function getStates() As List(Of String)

    '    Dim lstStates As New List(Of String)
    '    Dim mstate = PopulateStates()

    '    Dim query = From m In mstate _
    '                Select m

    '    For Each a As States In Query
    '        lstStates.Add(a.StateName)
    '    Next
    '    Return lstStates

    'End Function




End Class
