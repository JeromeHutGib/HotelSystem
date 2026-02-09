Public Class MainMenuForm
    Public Property Username As String
    Public Property UserRole As String

    Private Sub MainMenuForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = $"Welcome, {Username} ({UserRole})"
        btnAdmin.Visible = (UserRole = "admin")
    End Sub

    Private Sub btnRoomList_Click(sender As Object, e As EventArgs) Handles btnRoomList.Click
        Dim roomListForm As New RoomListForm()
        roomListForm.ShowDialog()
    End Sub

    Private Sub btnReservation_Click(sender As Object, e As EventArgs) Handles btnReservation.Click
        Dim reservationForm As New ReservationForm()
        reservationForm.ShowDialog()
    End Sub

    Private Sub btnAdmin_Click(sender As Object, e As EventArgs) Handles btnAdmin.Click
        ' TODO: Open admin panel form
        MessageBox.Show("Admin Panel not yet implemented.")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
    End Sub
End Class
