Public Class Form1
    Dim amount, total, sno As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        total = 0
        amount = 0
        Sno = 1
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MsgBox("amount payable:" + total.ToString)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        amount = Val(TextBox2.Text) * Val(TextBox3.Text)
        total = total + amount
        Label4.Text = total
        DataGridView1.Rows.Add(sno, TextBox1.Text, TextBox2.Text, TextBox3.Text, amount)
        sno = sno + 1
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
    End Sub
End Class
