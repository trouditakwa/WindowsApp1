Public Class Form1
    Dim a As Integer
    Dim b As Integer
    Dim s As Integer
    Dim ch As String
    Dim test As Boolean = False

    Private Sub btn_plus_Click(sender As Object, e As EventArgs) Handles btn_plus.Click
        a = Val(txta.Text)
        b = Val(Txtb.Text)
        s = a + b
        ch = txta.Text & "+" & Txtb.Text & "=" & s
        test = True
    End Sub

    Private Sub btn_moins_Click(sender As Object, e As EventArgs) Handles btn_moins.Click
        a = Val(txta.Text)
        b = Val(Txtb.Text)
        s = a - b
        ch = txta.Text & "-" & Txtb.Text & "=" & s
        test = True
    End Sub

    Private Sub btn_equal_Click(sender As Object, e As EventArgs) Handles Bbtn_equal.Click
        If txta.Text = "" Or Txtb.Text = "" Then
            MessageBox.Show("ajouter les valeurs a et b")
            test = False
        End If
        If test Then
            lblres.Text = ch

        End If
    End Sub
End Class
