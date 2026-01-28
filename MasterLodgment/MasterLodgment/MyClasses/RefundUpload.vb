Public Class RefundUpload

Dim lID As Integer
Dim rAmount As Double
Dim rReason As String
Dim aPeriod As Date
Dim ePeriod As Date
Dim rpin As String
Dim rDept As String
Dim rOfficer As String
Dim icOfficer As String
Dim rcomment As String

Property comment() As String
        Get
            Return rcomment
        End Get
        Set(ByVal value As String)
            rcomment = value
        End Set
    End Property
Property internalControlOfficer() As String
        Get
            Return icOfficer
        End Get
        Set(ByVal value As String)
            icOfficer = value
        End Set
    End Property
Property requestingOfficer() As String
        Get
            Return rOfficer
        End Get
        Set(ByVal value As String)
            rOfficer = value
        End Set
    End Property
Property requestingDepartment() As String
        Get
            Return rDept
        End Get
        Set(ByVal value As String)
            rDept = value
        End Set
    End Property
Property PIN() As String
        Get
            Return rpin
        End Get
        Set(ByVal value As String)
            rpin = value
        End Set
    End Property
Property accountingPeriodEnd() As Date
        Get
            Return aPeriod
        End Get
        Set(ByVal value As Date)
            aPeriod = value
        End Set
    End Property

Property accountingPeriod() As Date
        Get
            Return aPeriod
        End Get
        Set(ByVal value As Date)
            aPeriod = value
        End Set
    End Property

Property refundReason() As String
        Get
            Return rReason
        End Get
        Set(ByVal value As String)
            rReason = value
        End Set
    End Property

    Property lodgmentID() As Integer
        Get
            Return lID
        End Get
        Set(ByVal value As Integer)
            lID = value
        End Set
    End Property

    Property refundAmount() As Double
        Get
            Return rAmount
        End Get
        Set(ByVal value As Double)
            rAmount = value
        End Set
    End Property

End Class
Public Class CSVRows

Dim pkiCSVRowID As String
Dim intLodgmentID As Integer
Dim txtEmployerCode As String
Dim txtEmployerName As String
Dim txtEmployeeName As String
Dim txRSAPin As String
Dim numTotalContribution As Double
Dim txtclientID As Integer
Dim txtbalance As Double

Property Balance() As Double

        Get
            Return txtbalance
        End Get
        Set(ByVal value As Double)
            txtbalance = value
        End Set

End Property

Property ClientID() As Integer
        Get
            Return txtclientID
        End Get
        Set(ByVal value As Integer)
            txtclientID = value
        End Set

End Property

Property CSVRowID() As Double
        Get
            Return pkiCSVRowID
        End Get
        Set(ByVal value As Double)
            pkiCSVRowID = value
        End Set
End Property

Property LodgmentID() As Integer

        Get
            Return intLodgmentID
        End Get
        Set(ByVal value As Integer)
            intLodgmentID = value
        End Set

End Property

Property EmployerCode() As String

        Get
            Return txtEmployerCode
        End Get
        Set(ByVal value As String)
            txtEmployerCode = value
        End Set

End Property

Property EmployerName() As String

        Get
            Return txtEmployerName
        End Get
        Set(ByVal value As String)
            txtEmployerName = value
        End Set

End Property

Property EmployeeName() As String

        Get
            Return txtEmployeeName
        End Get
        Set(ByVal value As String)
            txtEmployeeName = value
        End Set

End Property

Property RSAPin() As String

        Get
            Return txRSAPin
        End Get
        Set(ByVal value As String)
            txRSAPin = value
        End Set

End Property

Property TotalContribution() As Double

        Get
            Return numTotalContribution
        End Get
        Set(ByVal value As Double)
            numTotalContribution = value
        End Set

End Property



End Class



