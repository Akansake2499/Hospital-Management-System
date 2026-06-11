Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "admin" And txtPassword.Text = "level300" Then
            Form2.Show()
            Me.Hide()
        Else
            MessageBox.Show("invalid login credentials")
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles chkPassword.CheckedChanged, chkPassword.CheckStateChanged, chkPassword.Click, chkPassword.EnabledChanged, chkPassword.ClientSizeChanged
        If chkPassword.Checked Then
            txtPassword.UseSystemPasswordChar = True ' hide password as *
        Else
            txtPassword.UseSystemPasswordChar = False ' show  password 
        End If

    End Sub
End Class
