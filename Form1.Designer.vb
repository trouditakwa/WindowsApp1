<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.res = New System.Windows.Forms.Label()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btn_plus = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txta = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblres = New System.Windows.Forms.TextBox()
        Me.Txtb = New System.Windows.Forms.TextBox()
        Me.Bbtn_equal = New System.Windows.Forms.Button()
        Me.btn_moins = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'res
        '
        Me.res.AutoSize = True
        Me.res.Location = New System.Drawing.Point(136, 347)
        Me.res.Name = "res"
        Me.res.Size = New System.Drawing.Size(0, 16)
        Me.res.TabIndex = 1
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(166, 123)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(0, 16)
        Me.LinkLabel1.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(376, 217)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 16)
        Me.Label3.TabIndex = 7
        '
        'btn_plus
        '
        Me.btn_plus.Location = New System.Drawing.Point(450, 120)
        Me.btn_plus.Name = "btn_plus"
        Me.btn_plus.Size = New System.Drawing.Size(75, 23)
        Me.btn_plus.TabIndex = 12
        Me.btn_plus.Text = "+"
        Me.btn_plus.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(166, 118)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(15, 16)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "a"
        '
        'txta
        '
        Me.txta.Location = New System.Drawing.Point(267, 115)
        Me.txta.Name = "txta"
        Me.txta.Size = New System.Drawing.Size(100, 22)
        Me.txta.TabIndex = 14
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(166, 177)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(15, 16)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "b"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(166, 229)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(26, 16)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "res"
        '
        'lblres
        '
        Me.lblres.Location = New System.Drawing.Point(267, 226)
        Me.lblres.Name = "lblres"
        Me.lblres.Size = New System.Drawing.Size(100, 22)
        Me.lblres.TabIndex = 17
        '
        'Txtb
        '
        Me.Txtb.Location = New System.Drawing.Point(267, 171)
        Me.Txtb.Name = "Txtb"
        Me.Txtb.Size = New System.Drawing.Size(100, 22)
        Me.Txtb.TabIndex = 18
        '
        'Bbtn_equal
        '
        Me.Bbtn_equal.Location = New System.Drawing.Point(450, 226)
        Me.Bbtn_equal.Name = "Bbtn_equal"
        Me.Bbtn_equal.Size = New System.Drawing.Size(75, 23)
        Me.Bbtn_equal.TabIndex = 19
        Me.Bbtn_equal.Text = "="
        Me.Bbtn_equal.UseVisualStyleBackColor = True
        '
        'btn_moins
        '
        Me.btn_moins.Location = New System.Drawing.Point(450, 170)
        Me.btn_moins.Name = "btn_moins"
        Me.btn_moins.Size = New System.Drawing.Size(75, 23)
        Me.btn_moins.TabIndex = 20
        Me.btn_moins.Text = "-"
        Me.btn_moins.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btn_moins)
        Me.Controls.Add(Me.Bbtn_equal)
        Me.Controls.Add(Me.Txtb)
        Me.Controls.Add(Me.lblres)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txta)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_plus)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Controls.Add(Me.res)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents res As Label
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents Label3 As Label
    Friend WithEvents btn_plus As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txta As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblres As TextBox
    Friend WithEvents Txtb As TextBox
    Friend WithEvents Bbtn_equal As Button
    Friend WithEvents btn_moins As Button
End Class
