Imports MySql.Data.MySqlClient

Public Class RoomListForm
    Private Sub RoomListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tmrUpdate.Interval = 3000 ' 3 seconds
        tmrUpdate.Enabled = True
        LoadRoomList()
    End Sub

    Private Sub tmrUpdate_Tick(sender As Object, e As EventArgs) Handles tmrUpdate.Tick
        LoadRoomList()
    End Sub

    Private Sub LoadRoomList()
        If Not DbConnection.OpenConnection() Then
            lblStatus.Text = "Cannot connect to database."
            Return
        End If

        Try
            Dim query As String = "SELECT room_number, type, status FROM rooms ORDER BY room_number"
            Dim adapter As New MySqlDataAdapter(query, DbConnection.conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgvRooms.DataSource = dt
            lblStatus.Text = "Room list updated: " & DateTime.Now.ToString("HH:mm:ss")
        Catch ex As Exception
            lblStatus.Text = "Error loading rooms: " & ex.Message
        Finally
            DbConnection.CloseConnection()
        End Try
    End Sub
End Class
