Imports MySql.Data.MySqlClient

Public Class ReservationForm
    Private Sub ReservationForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAvailableRooms()
        dtpCheckIn.Value = DateTime.Now.Date
        dtpCheckOut.Value = DateTime.Now.Date.AddDays(1)
    End Sub

    Private Sub LoadAvailableRooms()
        cmbRoom.Items.Clear()
        If Not DbConnection.OpenConnection() Then
            lblStatus.Text = "Cannot connect to database."
            Return
        End If
        Try
            Dim query As String = "SELECT room_number FROM rooms WHERE status = 'available' ORDER BY room_number"
            Using cmd As New MySqlCommand(query, DbConnection.conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        cmbRoom.Items.Add(reader("room_number").ToString())
                    End While
                End Using
            End Using
            If cmbRoom.Items.Count > 0 Then
                cmbRoom.SelectedIndex = 0
            End If
            lblStatus.Text = ""
        Catch ex As Exception
            lblStatus.Text = "Error loading rooms: " & ex.Message
        Finally
            DbConnection.CloseConnection()
        End Try
    End Sub

    Private Sub btnReserve_Click(sender As Object, e As EventArgs) Handles btnReserve.Click
        lblStatus.Text = ""
        If cmbRoom.SelectedIndex = -1 Or txtGuestName.Text.Trim() = "" Then
            lblStatus.Text = "Please select a room and enter guest name."
            Return
        End If
        If dtpCheckOut.Value <= dtpCheckIn.Value Then
            lblStatus.Text = "Check-out date must be after check-in date."
            Return
        End If

        If Not DbConnection.OpenConnection() Then
            lblStatus.Text = "Cannot connect to database."
            Return
        End If

        Try
            ' Get room id
            Dim roomId As Integer = -1
            Dim getRoomIdQuery As String = "SELECT id FROM rooms WHERE room_number = @room_number"
            Using cmd As New MySqlCommand(getRoomIdQuery, DbConnection.conn)
                cmd.Parameters.AddWithValue("@room_number", cmbRoom.SelectedItem.ToString())
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    roomId = Convert.ToInt32(result)
                Else
                    lblStatus.Text = "Room not found."
                    Return
                End If
            End Using

            ' Insert reservation
            Dim insertQuery As String = "INSERT INTO reservations (user_id, room_id, guest_name, check_in, check_out, status) VALUES (@user_id, @room_id, @guest_name, @check_in, @check_out, 'reserved')"
            Using cmd As New MySqlCommand(insertQuery, DbConnection.conn)
                ' For now, set user_id to 1 (you can update this to use the actual logged-in user)
                cmd.Parameters.AddWithValue("@user_id", 1)
                cmd.Parameters.AddWithValue("@room_id", roomId)
                cmd.Parameters.AddWithValue("@guest_name", txtGuestName.Text.Trim())
                cmd.Parameters.AddWithValue("@check_in", dtpCheckIn.Value.Date)
                cmd.Parameters.AddWithValue("@check_out", dtpCheckOut.Value.Date)
                cmd.ExecuteNonQuery()
            End Using

            ' Update room status
            Dim updateRoomQuery As String = "UPDATE rooms SET status = 'reserved' WHERE id = @room_id"
            Using cmd As New MySqlCommand(updateRoomQuery, DbConnection.conn)
                cmd.Parameters.AddWithValue("@room_id", roomId)
                cmd.ExecuteNonQuery()
            End Using

            lblStatus.Text = "Reservation successful!"
            LoadAvailableRooms()
        Catch ex As Exception
            lblStatus.Text = "Reservation error: " & ex.Message
        Finally
            DbConnection.CloseConnection()
        End Try
    End Sub
End Class
