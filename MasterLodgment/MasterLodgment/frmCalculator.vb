Public Class frmCalculator

    Dim fv1, pmt1, openbal, n2, N, r2, rtt1, rateret2, ans, T2, C1, tc, contr As Double
    Dim years = 12
    Dim yrsRetirement As Double
    Dim contrmonth As Integer
    Dim return1, ratereturn, rtt As Double
    Dim tenor1, tpensure As Double
    Dim bigC, smallC As Double
    Dim fv, pmt As Double
   
    Private Sub btnCalculate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculate.Click

        If txtReturn.Text = "" Or txtYrsRetirement.Text = "" Or txtPensionTenure.Text = "" Or txtPensionCont.Text = "" Then
            ErrorProvider1.SetError(Me.btnCalculate, "Enter Necessary Parameters...")
            Exit Sub

           

        ElseIf return1 > 20 Or return1 < 5 Then

            ToolTip1.IsBalloon = True
            ToolTip1.Show("The Return rate Should be between 5 and 20", txtReturn)
            ToolTip1.UseAnimation = True
            txtReturn.Focus()
            txtReturn.Text = ""
            ErrorProvider1.SetError(Me.btnCalculate, "")
            Exit Sub
        Else


            ErrorProvider1.SetError(Me.btnCalculate, "")

        End If


      

        contrmonth = yrsRetirement * 12
        rtt = return1 / 100
        ratereturn = rtt / 12
        tpensure = tenor1 * 12
        bigC = smallC * ((1 / ratereturn) - (1 / (ratereturn * (1 + ratereturn) ^ years)))
        fv = bigC * ((1 / rtt) - (1 / (rtt * (1 + rtt) ^ tenor1)))
        pmt = fv / (((1 + ratereturn) ^ contrmonth - 1) / ratereturn)

        lblRequiredRSA.Text = fv.ToString("N###,0##.00")
        lblMonthlyCont.Text = pmt.ToString("N###,0##.00")

    End Sub

    Private Sub txtPensionCont_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPensionCont.GotFocus
        ErrorProvider1.SetError(Me.btnCalculate, "")
    End Sub

    Private Sub txtPensionCont_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPensionCont.LostFocus

        'If TextBox1.Text = "" Then
        '    ErrorProvider1.SetError(TextBox1, "Cannot leave textbox blank")
        'Else
        '    ErrorProvider1.SetError(TextBox1, "")
        'End If


        If txtPensionCont.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtPensionCont.Text))) = False Then
                ErrorProvider1.SetError(txtPensionCont, "Please Enter an Integer...")
                'MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtPensionCont.Text = ""
                txtPensionCont.Focus()
                Exit Sub
            Else
                ErrorProvider1.SetError(txtPensionCont, "")
                smallC = LTrim(RTrim((CDbl(txtPensionCont.Text))))
                txtPensionCont.Text = smallC.ToString("=N=###,0##.00")
            End If

        End If



    End Sub

    Private Sub txtYrsRetirement_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrsRetirement.GotFocus
        ErrorProvider1.SetError(Me.btnCalculate, "")
    End Sub

   

    Private Sub txtYrsRetirement_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrsRetirement.LostFocus

        

        If txtYrsRetirement.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtYrsRetirement.Text))) = False Then
                ErrorProvider1.SetError(txtYrsRetirement, "Please Enter an Integer...")
                ' MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtYrsRetirement.Text = ""
                txtYrsRetirement.Focus()
                Exit Sub
            Else
                ErrorProvider1.SetError(txtYrsRetirement, "")
                yrsRetirement = LTrim(RTrim((CDbl(txtYrsRetirement.Text))))
                txtYrsRetirement.Text = yrsRetirement.ToString & " " & "Yrs"
            End If

        End If


       


    End Sub

    Private Sub txtReturn_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReturn.GotFocus
        ErrorProvider1.SetError(Me.btnCalculate, "")
    End Sub

   

    Private Sub txtReturn_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReturn.LostFocus

       

        If txtReturn.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtReturn.Text))) = False Then
                ErrorProvider1.SetError(txtReturn, "Please Enter an Integer...")
                'MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtReturn.Text = ""
                txtReturn.Focus()
                Exit Sub
            Else
                ErrorProvider1.SetError(txtReturn, "")
                return1 = LTrim(RTrim((CDbl(txtReturn.Text))))

                txtReturn.Text = return1.ToString & " " & "%"
            End If

        End If

        


    End Sub

    Private Sub txtPensionTenure_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPensionTenure.GotFocus
        ErrorProvider1.SetError(Me.btnCalculate, "")
    End Sub

   
    Private Sub txtPensionTenure_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPensionTenure.LostFocus





        If txtPensionTenure.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtPensionTenure.Text))) = False Then
                ErrorProvider1.SetError(txtPensionTenure, "Please Enter an Integer...")
                ' MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtPensionTenure.Text = ""
                txtPensionTenure.Focus()
                Exit Sub
            Else
                ErrorProvider1.SetError(txtPensionTenure, "")
                tenor1 = LTrim(RTrim((CDbl(txtPensionTenure.Text))))
                txtPensionTenure.Text = tenor1.ToString & " " & "Yrs"
            End If

        End If



    End Sub

   
    Function Validates(ByVal input As String) As Boolean
        Dim a As String, i As Integer = 0
        a = CStr(input)
        Do While i <= a.Length - 1
            If System.Char.IsNumber(a.Chars(i)) = True Then
            Else
                Return False
            End If
            i = i + 1
        Loop
        Return True
    End Function

    Private Sub btnCalculate2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCalculate2.Click

        If Me.txtPensionTenure1.Text = "" Or Me.txtReturn1.Text = "" Or Me.txtYrsRetirement1.Text = "" Or Me.txtOpenBal.Text = "" Or Me.txtMonthCont.Text = "" Then

            ErrorProvider1.SetError(btnCalculate2, "Enter Necessary Parameters...")
            Exit Sub

        ElseIf r2 > 20 Or r2 < 5 Then
            ToolTip1.IsBalloon = True
            ToolTip1.Show("The Return rate Should be between 5 and 20", txtReturn1)
            ToolTip1.UseAnimation = True
            txtReturn1.Focus()
            txtReturn1.Text = ""
            ErrorProvider1.SetError(btnCalculate2, "")
            Exit Sub
        Else
            ErrorProvider1.SetError(btnCalculate2, "")

        End If


        Const smallt = 1



        N = n2 * 12
        rtt1 = r2 / 100
        rateret2 = rtt1 / 12
        ans = (1 / rateret2) - (1 / (rateret2 * (1 + rateret2) ^ smallt))
        fv1 = (openbal * (1 + rateret2) ^ N) + (pmt1 * (((1 + rateret2) ^ N - 1) / rateret2))
        C1 = fv1 / ((1 / rtt1) - (1 / (rtt1 * (1 + rtt1) ^ T2)))
        tc = C1 / ans
        contr = tc / 12

        lblClosingRSA.Text = fv1.ToString("N###,0##.00")
        lblMonthlyPmt.Text = contr.ToString("N###,0##.00")



    End Sub

    Private Sub txtOpenBal_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOpenBal.GotFocus
        ErrorProvider1.SetError(btnCalculate2, "")
    End Sub

    Private Sub txtOpenBal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOpenBal.LostFocus




        If txtOpenBal.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtOpenBal.Text))) = False Then
                ErrorProvider2.SetError(txtOpenBal, "Please Enter an Integer...")
                ' MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtOpenBal.Text = ""
                txtOpenBal.Focus()
                Exit Sub
            Else
                ErrorProvider2.SetError(txtOpenBal, "")
                openbal = LTrim(RTrim((CDbl(txtOpenBal.Text))))
                txtOpenBal.Text = openbal.ToString("=N=###,0##.00")
            End If
           
        End If


    End Sub

    Private Sub txtMonthCont_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMonthCont.GotFocus
        ErrorProvider1.SetError(btnCalculate2, "")
    End Sub

   

    Private Sub txtMonthCont_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMonthCont.LostFocus


        

        If txtMonthCont.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtMonthCont.Text))) = False Then
                ErrorProvider2.SetError(txtMonthCont, "Please Enter an Integer...")
                'MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtMonthCont.Text = ""
                txtMonthCont.Focus()
                Exit Sub
            Else
                ErrorProvider2.SetError(txtMonthCont, "")
                pmt1 = LTrim(RTrim((CDbl(txtMonthCont.Text))))
                txtMonthCont.Text = pmt1.ToString("=N=###,0##.00")
            End If

        End If


    End Sub

    Private Sub txtYrsRetirement1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrsRetirement1.GotFocus
        ErrorProvider1.SetError(btnCalculate2, "")
    End Sub

    

    Private Sub txtYrsRetirement1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYrsRetirement1.LostFocus

        



        If txtYrsRetirement1.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtYrsRetirement1.Text))) = False Then
                ErrorProvider2.SetError(txtYrsRetirement1, "Please Enter an Integer...")
                'MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtYrsRetirement1.Text = ""
                txtYrsRetirement1.Focus()
                Exit Sub
            Else
                ErrorProvider2.SetError(txtYrsRetirement1, "")
                n2 = LTrim(RTrim((CDbl(txtYrsRetirement1.Text))))
                txtYrsRetirement1.Text = n2.ToString & " " & "Yrs"
            End If

        End If





    End Sub

    Private Sub txtReturn1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReturn1.GotFocus
        ErrorProvider1.SetError(btnCalculate2, "")
    End Sub

   

    Private Sub txtReturn1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtReturn1.LostFocus
       


        If txtReturn1.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtReturn1.Text))) = False Then
                ErrorProvider2.SetError(txtReturn1, "Please Enter an Integer...")
                'MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtReturn1.Text = ""
                txtReturn1.Focus()
                Exit Sub
            Else
                ErrorProvider2.SetError(txtReturn1, "")
                r2 = LTrim(RTrim((CDbl(txtReturn1.Text))))
                'If r2 > 20 Or return1 < 5 Then

                '    Exit Sub
                'End If
                txtReturn1.Text = r2.ToString & " " & "%"
            End If

        End If

    End Sub

    Private Sub txtPensionTenure1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPensionTenure1.GotFocus
        ErrorProvider1.SetError(btnCalculate2, "")
    End Sub

    Private Sub txtPensionTenure1_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPensionTenure1.LostFocus

        'If TextBox1.Text = "" Then
        '    ErrorProvider1.SetError(TextBox1, "Cannot leave textbox blank")
        'Else
        '    ErrorProvider1.SetError(TextBox1, "")
        'End If

        If txtPensionTenure1.Text = "" Then
            Exit Sub
        Else
            If Validates(LTrim(RTrim(txtPensionTenure1.Text))) = False Then
                ErrorProvider2.SetError(txtPensionTenure1, "Please Enter an Integer...")
                ' MsgBox("Please Enter an Integer...", , "Pension Calculator")
                txtPensionTenure1.Text = ""
                txtPensionTenure1.Focus()
                Exit Sub
            Else
                ErrorProvider2.SetError(txtPensionTenure1, "")
                T2 = LTrim(RTrim((CDbl(txtPensionTenure1.Text))))
                txtPensionTenure1.Text = T2.ToString & " " & "Yrs"
            End If
        End If

    End Sub

   
    Private Sub txtReturn_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReturn.TextChanged

    End Sub

    Private Sub txtReturn1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReturn1.TextChanged

    End Sub

    Private Sub txtPensionCont_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPensionCont.TextChanged

    End Sub

    Private Sub txtYrsRetirement_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYrsRetirement.TextChanged

    End Sub

    Private Sub txtPensionTenure_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPensionTenure.TextChanged

    End Sub

    Private Sub txtOpenBal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOpenBal.TextChanged

    End Sub

    Private Sub txtMonthCont_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMonthCont.TextChanged

    End Sub

    Private Sub txtYrsRetirement1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtYrsRetirement1.TextChanged

    End Sub

    Private Sub txtPensionTenure1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPensionTenure1.TextChanged

    End Sub
End Class