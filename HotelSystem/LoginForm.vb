Imports MySql.Data.MySqlClient

Public Class LoginForm
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblStatus.Text = "" ' Clear previous status
        If txtUsername.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            lblStatus.Text = "Please enter both username and password."
            Return
        End If

        If Not DbConnection.OpenConnection() Then
            lblStatus.Text = "Cannot connect to database."
            Return
        End If

        Try
            Dim query As String = "SELECT * FROM users WHERE username=@username AND password=@password"
            Using cmd As New MySqlCommand(query, DbConnection.conn)
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim userRole As String = reader("role").ToString()
                        lblStatus.Text = "Login successful! Role: " & userRole
                        Dim mainMenu As New MainMenuForm()
                        mainMenu.Username = txtUsername.Text.Trim()
                        mainMenu.UserRole = userRole
                        Me.Hide()
                        mainMenu.ShowDialog()
                        Me.Show()
                    Else
                        lblStatus.Text = "Invalid username or password."
                    End If
                End Using
            End Using
        Catch ex As Exception
            lblStatus.Text = "Login error: " & ex.Message
        Finally
            DbConnection.CloseConnection()
        End Try
    End Sub
End Class
