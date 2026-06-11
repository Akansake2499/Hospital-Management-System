<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        btnhospital = New Button()
        btnLogout = New Button()
        btnLoan = New Button()
        btnBack = New Button()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' btnhospital
        ' 
        btnhospital.BackColor = Color.Yellow
        btnhospital.Location = New Point(95, 122)
        btnhospital.Name = "btnhospital"
        btnhospital.Size = New Size(143, 23)
        btnhospital.TabIndex = 0
        btnhospital.Text = "Hospital Biling"
        btnhospital.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.MediumSpringGreen
        btnLogout.Location = New Point(147, 261)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(75, 23)
        btnLogout.TabIndex = 1
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnLoan
        ' 
        btnLoan.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        btnLoan.Location = New Point(422, 122)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(142, 23)
        btnLoan.TabIndex = 2
        btnLoan.Text = "Student Loan"
        btnLoan.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnBack.Location = New Point(448, 261)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(86, 23)
        btnBack.TabIndex = 3
        btnBack.Text = "Go back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(280, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(109, 21)
        Label1.TabIndex = 4
        Label1.Text = "DASHBOARD"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Cyan
        ClientSize = New Size(669, 450)
        Controls.Add(Label1)
        Controls.Add(btnBack)
        Controls.Add(btnLoan)
        Controls.Add(btnLogout)
        Controls.Add(btnhospital)
        Name = "Form2"
        Text = "DASHBOAD"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnhospital As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents Label1 As Label
End Class
