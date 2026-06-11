Public Class Form3
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim wardRate As Double
        Dim treatment As Double
        Dim days As Integer
        Dim subtotal As Double
        Dim vat As Double
        Dim finalbill As Double
        Dim wardcharge As Double

        days = Val(txtDays.Text)

        If CmbWard.Text = "General Ward" Then
            wardRate = 200
        ElseIf CmbWard.Text = "Surgical Ward" Then
            wardRate = 350
        ElseIf CmbWard.Text = "Matenity Ward" Then
            wardRate = 100
        ElseIf CmbWard.Text = "Emergency Ward" Then
            wardRate = 20
        ElseIf CmbWard.Text = "Paediatric Ward" Then
            wardRate = 50
        ElseIf CmbWard.Text = "Isolation Ward" Then
            wardRate = 450
        Else
            wardRate = 0
        End If

        wardcharge = wardRate * days

        If chkLaboratory.Checked Then
            treatment += treatment + 150
        End If

        If chkXRay.Checked Then
            treatment = treatment + 100
        End If

        If chkSurgery.Checked Then
            treatment = treatment + 1000
        End If

        subtotal = wardcharge + treatment
        vat = subtotal * 0.12
        finalbill = subtotal + vat

        lblTotalBill.Text = "Final Bill : " & finalbill

        If finalbill > 5000 Then
            MessageBox.Show("Premium Billing Category")
        End If

    End Sub

    Private Sub chkLaboratory_CheckedChanged(sender As Object, e As EventArgs) Handles chkLaboratory.CheckedChanged

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtPatient.Clear()
        CmbWard.SelectedIndex = -1
        txtDays.Clear()
        chkLaboratory.Checked = False
        chkXRay.Checked = False
        chkSurgery.Checked = False
        lblTotalBill.Text = ""
        txtPatient.Focus()

    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        Me.Hide()
        Form2.Show()
    End Sub
End Class