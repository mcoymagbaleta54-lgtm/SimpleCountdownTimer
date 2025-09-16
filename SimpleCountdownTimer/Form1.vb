Imports System.Security.Cryptography.X509Certificates

Public Class Form1

    Dim countdownTime As Integer

    Private Sub Timer1_Tick_1(sender As Object, e As EventArgs) Handles Timer1.Tick
        If countdownTime > 0 Then
            countdownTime -= 1
            lblTimer.Text = countdownTime.ToString() & " seconds remaining"
        Else
            lblTimer.Text = "Time's up!"
            Timer1.Stop()
        End If
    End Sub

    Private Sub btnStart_Click_1(sender As Object, e As EventArgs) Handles btnStart.Click
        countdownTime = Convert.ToInt32(txtSeconds.Text)
        lblTimer.Text = countdownTime.ToString() & "seconds remaining"
        Timer1.Start()
    End Sub
End Class