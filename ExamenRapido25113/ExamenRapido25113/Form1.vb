Public Class Form1
    Dim min As Integer = 0
    Dim seg As Integer = 0
    Dim mil As Integer = 0

    Private Sub Start_Click(sender As Object, e As EventArgs) Handles Start.Click
        If Timer1.Enabled Then
            Timer1.Stop()
            Start.Text = "Continuar"
        Else
            Timer1.Start()
            Start.Text = "Detener"
        End If
    End Sub

    Private Sub Reset_Click(sender As Object, e As EventArgs) Handles Reset.Click
        Timer1.Stop()
        min = 0
        seg = 0
        mil = 0

        minutos.Text = "00"
        segundos.Text = "00"
        milisegundos.Text = "00"
        Start.Text = "Start"
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        mil += 1

        If mil >= 100 Then
            mil = 0
            seg += 1
        End If

        If seg >= 60 Then
            seg = 0
            min += 1
        End If

        milisegundos.Text = mil.ToString("D2")
        segundos.Text = seg.ToString("D2")
        minutos.Text = min.ToString("D2")
    End Sub
End Class