Public Class Default_

Public Class quartelyMonths
Dim txtqrtType As String
Dim txtFileLocation As String
Dim txtqrtName As String
Dim dteqrtStart As String
Dim dteqrtEnd As String
Dim txtPIN As String
Dim dteContributionMonth As Date
Dim dteContributionMonthEnd As Date
Dim dteYear As Integer
Dim txtFundID As String

Property FundID() As String

        Get
            FundID = txtFundID

        End Get

        Set(ByVal Value As String)

            txtFundID = Value

        End Set

End Property

Property dYear() As Integer
        Get
            dYear = dteYear
        End Get

        Set(ByVal Value As Integer)

            dteYear = Value

        End Set
End Property

Property ContributionMonthEnd() As Date
        Get
            ContributionMonthEnd = dteContributionMonthEnd
        End Get

        Set(ByVal Value As Date)

            dteContributionMonthEnd = Value

        End Set
    End Property

Property ContributionMonth() As Date
        Get
            ContributionMonth = dteContributionMonth
        End Get

        Set(ByVal Value As Date)

            dteContributionMonth = Value

        End Set
    End Property


 Property PIN() As String
        Get
            PIN = txtPIN
        End Get

        Set(ByVal Value As String)

            txtPIN = Value

        End Set
    End Property


 Property qrtType() As String
        Get
            qrtType = txtqrtType
        End Get

        Set(ByVal Value As String)

            txtqrtType = Value

        End Set
    End Property

 Property FileLocation() As String
        Get
            FileLocation = txtFileLocation
        End Get

        Set(ByVal Value As String)

            txtFileLocation = Value

        End Set
    End Property

    Property qrtName() As String
        Get
            qrtName = txtqrtName
        End Get

        Set(ByVal Value As String)

            txtqrtName = Value

        End Set
    End Property


    Property qrtStart() As String
        Get
            qrtStart = dteqrtStart
        End Get

        Set(ByVal Value As String)

            dteqrtStart = Value

        End Set
    End Property

     Property qrtEnd() As String
        Get
            qrtEnd = dteqrtEnd
        End Get

        Set(ByVal Value As String)

            dteqrtEnd = Value

        End Set
    End Property
    
    Public Function populateQtrs() As List(Of quartelyMonths)

          Dim lstQrts As New List(Of quartelyMonths)
Dim qrt As New quartelyMonths
qrt.qrtName = "First"
qrt.dteqrtStart = "01-01"
qrt.dteqrtEnd = "03-31"
lstQrts.Add(qrt)

qrt = New quartelyMonths
qrt.qrtName = "Second"
qrt.dteqrtStart = "04-01"
qrt.dteqrtEnd = "06-30"
lstQrts.Add(qrt)

qrt = New quartelyMonths
qrt.qrtName = "Third"
qrt.dteqrtStart = "07-01"
qrt.dteqrtEnd = "09-30"
lstQrts.Add(qrt)

qrt = New quartelyMonths
qrt.qrtName = "Fourth"
qrt.dteqrtStart = "10-01"
qrt.dteqrtEnd = "12-31"
lstQrts.Add(qrt)

        Return lstQrts

    End Function



'select
'isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'2018-01-01')),0) as [B/F],

'(select sum(GrossAmount) from contributions where EmployeeID = '1964656' and cast(DateCreated as date) between '2018-01-01' and '2018-02-28'),

'isnull((select total from [dbo].[udfGetBalanceBySource](a.EmployeeID,a.FundID ,'2018-03-31')),0) as [Closing]

'from Employee  a
'where rsapin = 'PEN200845447715'


End Class

End Class
