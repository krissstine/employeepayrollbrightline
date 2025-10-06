Imports MySql.Data.MySqlClient

Public Class Form4

    ' Connection string
    Dim connString As String = "server=localhost;user id=root;password=;database=employee payroll db"

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        ' Optional: You can leave this empty
    End Sub

    ' Register button (save plain password)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please fill in both Username and Password fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()

                ' Check if username already exists
                Dim checkQuery As String = "SELECT COUNT(*) FROM user WHERE username=@username"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@username", username)
                    Dim userExists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If userExists > 0 Then
                        MessageBox.Show("Username already exists. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End Using

                ' Save plain password (not recommended for production)
                Dim insertQuery As String = "INSERT INTO user (username, password) VALUES (@username, @password)"
                Using insertCmd As New MySqlCommand(insertQuery, conn)
                    insertCmd.Parameters.AddWithValue("@username", username)
                    insertCmd.Parameters.AddWithValue("@password", password)
                    Dim result As Integer = insertCmd.ExecuteNonQuery()

                    If result > 0 Then
                        MessageBox.Show("Your credentials have been saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        TextBox1.Clear()
                        TextBox2.Clear()

                        ' Show login form
                        Dim loginForm As New Form1()
                        loginForm.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Failed to save user. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
