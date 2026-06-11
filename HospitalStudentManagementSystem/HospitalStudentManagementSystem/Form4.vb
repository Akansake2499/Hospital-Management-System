Public Class Form4
    Private Sub btnRepay_Click(sender As Object, e As EventArgs) Handles btnRepay.Click
        btnRepay.Enabled = False
        Dim p As Double
        Dim r As Double
        Dim n As Double
        Dim m As Double
        Dim total As Double

        p = Val(txtLoan.Text)
        r = 0.08 / 12
        n = 60

        m = (p * r * (1 + r) ^ n) / ((1 + r) ^ n - 1)
        total = m * n
        lblMonthlyPayment.Text = "Monthly Repayment:" & m
        lblPayment.Text = "Total Repayment:" & total

    End Sub

    Private Sub btnEligibility_Click(sender As Object, e As EventArgs) Handles btnEligibility.Click
        Dim lblGpa As Double
        Dim lblFamilyincome As Double

        lblGpa = Val(txtGpa.Text)
        lblFamilyincome = Val(txtFamilyincome.Text)

        If lblGpa >= 2.5 And lblFamilyincome < 4000 Then
            MessageBox.Show("Student Eligible")
            btnRepay.Enabled = True
        Else
            MessageBox.Show("Loan Application Rejected")
            btnRepay.Enabled = False


        End If


    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Hide()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtStudentname.Clear()
        txtGpa.Clear()
        txtFamilyincome.Clear()
        txtLoan.Clear()
    End Sub
End Class