Imports MySql.Data.MySqlClient

Public Class DbConnection
    ' Connection string for your MySQL database
    Private Shared connStr As String = "server=192.168.100.150;user id=root;password=;database=hotel_db"
    Public Shared conn As New MySqlConnection(connStr)

    ' Open the connection
    Public Shared Function OpenConnection() As Boolean
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            Return True
        Catch ex As Exception
            MessageBox.Show("Database connection failed: " & ex.Message)
            Return False
        End Try
    End Function

    ' Close the connection
    Public Shared Sub CloseConnection()
        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error closing connection: " & ex.Message)
        End Try
    End Sub
End Class
