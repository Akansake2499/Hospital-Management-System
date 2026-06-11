<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtPatient = New TextBox()
        txtDays = New TextBox()
        btnCalculate = New Button()
        btnPrevious = New Button()
        chkLaboratory = New CheckBox()
        chkXRay = New CheckBox()
        chkSurgery = New CheckBox()
        Label6 = New Label()
        btnClear = New Button()
        lblTotalBill = New TextBox()
        CmbWard = New ComboBox()
        Label7 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(335, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(31, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 15)
        Label2.TabIndex = 1
        Label2.Text = "Patient Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(31, 138)
        Label3.Name = "Label3"
        Label3.Size = New Size(65, 15)
        Label3.TabIndex = 2
        Label3.Text = "Ward Type:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(30, 196)
        Label4.Name = "Label4"
        Label4.Size = New Size(88, 15)
        Label4.TabIndex = 3
        Label4.Text = "Days Admitted:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(31, 270)
        Label5.Name = "Label5"
        Label5.Size = New Size(52, 15)
        Label5.TabIndex = 4
        Label5.Text = "Services:"
        ' 
        ' txtPatient
        ' 
        txtPatient.Location = New Point(161, 63)
        txtPatient.Name = "txtPatient"
        txtPatient.Size = New Size(197, 23)
        txtPatient.TabIndex = 5
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(161, 193)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(144, 23)
        txtDays.TabIndex = 7
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(322, 312)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(111, 23)
        btnCalculate.TabIndex = 8
        btnCalculate.Text = "Calculate Bill"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnPrevious
        ' 
        btnPrevious.Location = New Point(581, 380)
        btnPrevious.Name = "btnPrevious"
        btnPrevious.Size = New Size(134, 23)
        btnPrevious.TabIndex = 9
        btnPrevious.Text = "Back to Dashboard"
        btnPrevious.UseVisualStyleBackColor = True
        ' 
        ' chkLaboratory
        ' 
        chkLaboratory.AutoSize = True
        chkLaboratory.Location = New Point(31, 302)
        chkLaboratory.Name = "chkLaboratory"
        chkLaboratory.Size = New Size(86, 19)
        chkLaboratory.TabIndex = 10
        chkLaboratory.Text = "Laboratory "
        chkLaboratory.UseVisualStyleBackColor = True
        ' 
        ' chkXRay
        ' 
        chkXRay.AutoSize = True
        chkXRay.Location = New Point(31, 339)
        chkXRay.Name = "chkXRay"
        chkXRay.Size = New Size(57, 19)
        chkXRay.TabIndex = 11
        chkXRay.Text = "X-Ray"
        chkXRay.UseVisualStyleBackColor = True
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(118, 339)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(66, 19)
        chkSurgery.TabIndex = 12
        chkSurgery.Text = "Surgery"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(31, 411)
        Label6.Name = "Label6"
        Label6.Size = New Size(57, 15)
        Label6.TabIndex = 13
        Label6.Text = "Total Bill :"
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(376, 378)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 14
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' lblTotalBill
        ' 
        lblTotalBill.Location = New Point(118, 408)
        lblTotalBill.Name = "lblTotalBill"
        lblTotalBill.Size = New Size(100, 23)
        lblTotalBill.TabIndex = 15
        ' 
        ' CmbWard
        ' 
        CmbWard.FormattingEnabled = True
        CmbWard.Items.AddRange(New Object() {"General ward", "Isolation Ward", "Surgical Ward", "Matenity Ward", "Emergency Ward", "Paediatric Ward"})
        CmbWard.Location = New Point(161, 130)
        CmbWard.Name = "CmbWard"
        CmbWard.Size = New Size(197, 23)
        CmbWard.TabIndex = 16
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(238, 13)
        Label7.Name = "Label7"
        Label7.Size = New Size(171, 25)
        Label7.TabIndex = 17
        Label7.Text = "HOSPITAL BILING"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(800, 450)
        Controls.Add(Label7)
        Controls.Add(CmbWard)
        Controls.Add(lblTotalBill)
        Controls.Add(btnClear)
        Controls.Add(Label6)
        Controls.Add(chkSurgery)
        Controls.Add(chkXRay)
        Controls.Add(chkLaboratory)
        Controls.Add(btnPrevious)
        Controls.Add(btnCalculate)
        Controls.Add(txtDays)
        Controls.Add(txtPatient)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form3"
        Text = "HOSPITAL BILING SYSTEM"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPatient As TextBox
    Friend WithEvents txtWard As TextBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnPrevious As Button
    Friend WithEvents chkLaboratory As CheckBox
    Friend WithEvents chkXRay As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents lblTotalBill As TextBox
    Friend WithEvents CmbWard As ComboBox
    Friend WithEvents Label7 As Label
End Class
