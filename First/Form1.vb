Imports MySql.Data.MySqlClient

Public Class Form1

    ' Connection string
    Dim connString As String = "server=localhost;user id=root;password=;database=employee payroll db"
    Dim db As New Class1()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Optional: Any startup logic
    End Sub

    ' 🔁 Go to registration form
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim signupForm As New Form4()
        signupForm.Show()
        Me.Hide()
    End Sub

    ' 🔐 Login button (plain password check)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()

        Console.WriteLine("Entered username: '" & username & "'")


        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter both username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim connString As String = "server=localhost;user id=root;password=;database=employee payroll db"

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                MessageBox.Show("Connected to database.")

                ' Case-insensitive username check
                Dim checkUserQuery As String = "SELECT password FROM user WHERE LOWER(username) = LOWER(@username) LIMIT 1"
                Using checkCmd As New MySqlCommand(checkUserQuery, conn)
                    checkCmd.Parameters.AddWithValue("@username", username)

                    Using reader As MySqlDataReader = checkCmd.ExecuteReader()
                        If reader.Read() Then
                            Dim storedPassword As String = reader("password").ToString()

                            If storedPassword = password Then
                                MessageBox.Show("Password matched. Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                Dim frm2 As New Form2()
                                frm2.Show()
                                Me.Hide()
                            Else
                                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show(" Username not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(" Connection failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        ' Detect Ctrl + N
        If keyData = (Keys.Control Or Keys.N) Then
            Dim frm2 As New Form2()
            frm2.Show()
            Me.Hide()
            Return True ' Shortcut handled
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim username As String = TextBox1.Text
        Dim password As String = TextBox2.Text

        ' Check credentials
        If username = "BRIGHTLINE" And password = "qtieko" Then
            MessageBox.Show("Welcome Admin!", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Open Form3
            Dim form3 As New Form3()
            form3.Show()
            Me.Hide() ' Optional: hide current form
        Else
            MessageBox.Show("Invalid credentials. Please try again.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Class
