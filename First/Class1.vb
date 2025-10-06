
Imports MySql.Data.MySqlClient

Public Class Class1
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection("server=localhost;userid=root;password=;database=employee payrol db")
    End Function
End Class
