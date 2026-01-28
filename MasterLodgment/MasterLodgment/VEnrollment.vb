Public Class VEnrollment
    Private pdata, paphone, pemail As String, Amt As Double, title As String, re As String, tBDate As Date, PCDate As Date, PEDate As Date, prelatn As String
    Property PAdata() As String
        Get
            PAdata = pdata
        End Get
        Set(ByVal Value As String)
            If Value.Length = 0 Then
                'If Value < 0 Or Value >= 125 Then
                '  MsgBox("Information is Required...")
                valstatus = 1
            Else
                pdata = Value
            End If
        End Set
    End Property

    Property BDate() As Date
        Get
            BDate = tBDate
        End Get
        Set(ByVal value As Date)
            If Not IsDate(value) Then
                ' MsgBox("Invalid date")
                Exit Property
            End If

            ' If value > Now() Or DateDiff(DateInterval.Year, value, Now()) < 15 Then
            Dim nowYear As Integer, dobYear As Integer
            nowYear = Date.Now.Date.Year
            dobYear = value.Year

            If dobYear > nowYear Or (nowYear - dobYear) < 15 Then
                'MsgBox("Age must be positive and greater than 15")
                valstatusDOB = 1
            Else
                tBDate = value
            End If

        End Set
    End Property
    Property CCDate() As Date
        Get
            CCDate = PCDate
        End Get
        Set(ByVal value As Date)
            If Not IsDate(value) Then
                ' MsgBox("Invalid date")
                Exit Property
            End If

            If value > Now().Date Then
                'MsgBox("Date Must not be in future")
                valstatus = 1
            Else
                valstatus = 0
                PCDate = value
            End If
        End Set
    End Property
    Property EDate() As Date
        Get
            EDate = PEDate
        End Get
        Set(ByVal value As Date)
            If Not IsDate(value) Then
                MsgBox("Invalid date")
                valstatus = 1
                Exit Property
            End If

            If value > Now().Date Then
                MsgBox("Date Must not be in future")
                valstatus = 1
            Else
                PEDate = value
            End If
        End Set
    End Property
    Property PRelation() As String
        Get
            PRelation = prelatn
        End Get
        Set(ByVal Value As String)
            If Value.Substring(0, 2) = "FA" And Value = "FATHER" Then
                'If Value < 0 Or Value >= 125 Then DotCom = Email.Substring(5, 4)
            Else
                MsgBox("Please Select from The List...")
            End If

            If Value.Substring(0, 2) = "MO" And Value = "MOTHER" Then
                'If Value < 0 Or Value >= 125 Then DotCom = Email.Substring(5, 4)
            Else
                MsgBox("Please Select from The List...")
            End If

            If Value.Substring(0, 2) = "SI" And Value = "SISTER" Then
                'If Value < 0 Or Value >= 125 Then DotCom = Email.Substring(5, 4)
            Else
                MsgBox("Please Select from The List...")
            End If

            If Value.Substring(0, 2) = "BR" And Value = "BROTHER" Then
                'If Value < 0 Or Value >= 125 Then DotCom = Email.Substring(5, 4)
            Else
                MsgBox("Please Select from The List...")
            End If

            If Value.Substring(0, 2) = "SO" And Value = "SON" Then
                'If Value < 0 Or Value >= 125 Then DotCom = Email.Substring(5, 4)
            Else
                MsgBox("Please Select from The List...")
            End If


            If Value.Substring(0, 2) = "SP" And Value = "SPOUSE" Then
                'If Value < 0 Or Value >= 125 Then DotCom = Email.Substring(5, 4)
            Else
                MsgBox("Please Select from The List...")
            End If

            If Value.Substring(0, 2) = "DA" And Value = "DAUGHTER" Then

            Else
                MsgBox("Please Select from The List...")
            End If


            prelatn = Value
            
        End Set
    End Property
    Property PPhone() As String
        Get
            PPhone = paphone
        End Get
        Set(ByVal Value As String)
            If Value.Length = 0 Then
                ' MsgBox("Information is Required...")
                '  Exit Property
                valstatus = 1
            ElseIf Value.Length < 11 Or Value.Length > 11 Then
                valstatus = 1
                'MsgBox("You've exceeded the required numbers of digits...")
            Else
                valstatus = 0
                paphone = Value
            End If
        End Set
    End Property
    Property P_Email() As String
        Get
            P_Email = pemail
        End Get
        Set(ByVal Value As String)
           
            If Value.IndexOf("@") < 0 And Value.IndexOf(".") < 0 Then

                MsgBox("E-mail address not valid...")
            Else
                pemail = Value
            End If
        End Set

    End Property
    Property P_Contribution() As String
        Get
            P_Contribution = Amt
        End Get
        Set(ByVal Value As String)

            If VarType(Value) = VariantType.Double Or VarType(Value) = VariantType.String Then
                MsgBox("Enter Numbers Only...")
            Else
                Amt = Value
            End If
        End Set
    End Property
    Property P_title() As String

        Get
            P_title = title
        End Get
        Set(ByVal Value As String)

            ' If VarType(Value) = VariantType.Double Or VarType(Value) = VariantType.String Then
            If Value.Length > 10 Then
                MsgBox("Maximum Allowable No Exceeded...")
                Exit Property
            Else
                If Value <> "MR" Then
                    re = "bad"
                ElseIf Value <> "MRS" Then
                    re = "bad"
                ElseIf Value <> "MS" Then
                    re = "bad"
                ElseIf Value <> "MISS" Then
                    re = "bad"
                ElseIf Value <> "DR" Then
                    re = "bad"
                ElseIf Value <> "ALHAJI" Then
                    re = "bad"
                ElseIf Value <> "CHIEF" Then
                Else
                    re = "good"
                End If

                If re = "bad" Then
                    MsgBox("Not Allowed")
                Else

                End If



                'Select Case Value
                '   Case Is <> "Mr"
                're = "NotCorrect"
                '    Case Is <> "Mrs"
                're = "NotCorrect"
                '    Case Is <> "MS"
                're = "NotCorrect"
                '    Case Is <> "MISS"
                're = "NotCorrect"
                '    Case Is <> "DR"
                're = "NotCorrect"
                '    Case Is <> "ALHAJI"
                're = "NotCorrect"
                '    Case Is <> "ALHAJI"
                're = "CHIEF"


                'End Select
                title = Value
            End If
        End Set
    End Property

End Class
