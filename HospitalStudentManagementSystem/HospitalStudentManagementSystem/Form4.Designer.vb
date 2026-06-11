<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        txtStudentname = New TextBox()
        txtGpa = New TextBox()
        txtFamilyincome = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        lblPayment = New Label()
        txtLoan = New TextBox()
        btnEligibility = New Button()
        btnRepay = New Button()
        btnExit = New Button()
        btnBack = New Button()
        btnClear = New Button()
        Label5 = New Label()
        lblMonthlyPayment = New Label()
        SuspendLayout()
        ' 
        ' txtStudentname
        ' 
        txtStudentname.Location = New Point(163, 87)
        txtStudentname.Name = "txtStudentname"
        txtStudentname.Size = New Size(189, 23)
        txtStudentname.TabIndex = 0
        ' 
        ' txtGpa
        ' 
        txtGpa.Location = New Point(160, 148)
        txtGpa.Name = "txtGpa"
        txtGpa.Size = New Size(186, 23)
        txtGpa.TabIndex = 1
        ' 
        ' txtFamilyincome
        ' 
        txtFamilyincome.Location = New Point(160, 202)
        txtFamilyincome.Name = "txtFamilyincome"
        txtFamilyincome.Size = New Size(186, 23)
        txtFamilyincome.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(49, 95)
        Label1.Name = "Label1"
        Label1.Size = New Size(89, 15)
        Label1.TabIndex = 3
        Label1.Text = "Student Name :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(47, 148)
        Label2.Name = "Label2"
        Label2.Size = New Size(35, 15)
        Label2.TabIndex = 4
        Label2.Text = "GPA :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(47, 202)
        Label3.Name = "Label3"
        Label3.Size = New Size(91, 15)
        Label3.TabIndex = 5
        Label3.Text = "Family Income :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(471, 95)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 15)
        Label4.TabIndex = 6
        Label4.Text = "Loan Amount :"
        ' 
        ' lblPayment
        ' 
        lblPayment.AutoSize = True
        lblPayment.Location = New Point(460, 210)
        lblPayment.Name = "lblPayment"
        lblPayment.Size = New Size(97, 15)
        lblPayment.TabIndex = 7
        lblPayment.Text = "Total Repaymen :"
        ' 
        ' txtLoan
        ' 
        txtLoan.Location = New Point(577, 87)
        txtLoan.Name = "txtLoan"
        txtLoan.Size = New Size(186, 23)
        txtLoan.TabIndex = 8
        ' 
        ' btnEligibility
        ' 
        btnEligibility.BackColor = Color.Fuchsia
        btnEligibility.Location = New Point(93, 282)
        btnEligibility.Name = "btnEligibility"
        btnEligibility.Size = New Size(126, 23)
        btnEligibility.TabIndex = 9
        btnEligibility.Text = "Check Eligibility"
        btnEligibility.UseVisualStyleBackColor = False
        ' 
        ' btnRepay
        ' 
        btnRepay.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnRepay.Location = New Point(76, 369)
        btnRepay.Name = "btnRepay"
        btnRepay.Size = New Size(143, 23)
        btnRepay.TabIndex = 10
        btnRepay.Text = "Calculate Repayment"
        btnRepay.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        btnExit.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        btnExit.Location = New Point(599, 344)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 23)
        btnExit.TabIndex = 11
        btnExit.Text = "exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btnBack.Location = New Point(383, 385)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(75, 23)
        btnBack.TabIndex = 12
        btnBack.Text = "Previous"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        btnClear.Location = New Point(361, 282)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 13
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(269, 19)
        Label5.Name = "Label5"
        Label5.Size = New Size(145, 25)
        Label5.TabIndex = 14
        Label5.Text = "SCHOOL LOAN"
        ' 
        ' lblMonthlyPayment
        ' 
        lblMonthlyPayment.AutoSize = True
        lblMonthlyPayment.Location = New Point(436, 156)
        lblMonthlyPayment.Name = "lblMonthlyPayment"
        lblMonthlyPayment.Size = New Size(121, 15)
        lblMonthlyPayment.TabIndex = 15
        lblMonthlyPayment.Text = "Monthly Repayment :"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        ClientSize = New Size(800, 450)
        Controls.Add(lblMonthlyPayment)
        Controls.Add(Label5)
        Controls.Add(btnClear)
        Controls.Add(btnBack)
        Controls.Add(btnExit)
        Controls.Add(btnRepay)
        Controls.Add(btnEligibility)
        Controls.Add(txtLoan)
        Controls.Add(lblPayment)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtFamilyincome)
        Controls.Add(txtGpa)
        Controls.Add(txtStudentname)
        Name = "Form4"
        Text = "School Loan System"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtStudentname As TextBox
    Friend WithEvents txtGpa As TextBox
    Friend WithEvents txtFamilyincome As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblPayment As Label
    Friend WithEvents txtLoan As TextBox
    Friend WithEvents btnEligibility As Button
    Friend WithEvents btnRepay As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents lblMonthlyPayment As Label
End Class
