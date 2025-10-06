Imports MySql.Data.MySqlClient

Public Class Form3
    ' ✅ Your confirmed connection string
    Private connectionString As String = "server=localhost;user id=root;password=;database=employee payroll db"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT * FROM `employees`" ' ✅ Use backticks if table name has spaces or reserved words
                Dim cmd As New MySqlCommand(query, conn)
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()

                adapter.Fill(table)

                ' ✅ Ensure DataGridView1 exists and is properly named
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
