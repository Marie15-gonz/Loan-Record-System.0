Imports MySql.Data.MySqlClient

Public Class DbConn
    ' Connection string for MySQL
    Private Shared ReadOnly server As String = "localhost"
    Private Shared ReadOnly user As String = "root"
    Private Shared ReadOnly password As String = ""
    Private Shared ReadOnly database As String = "loan_system_db"

    ' Function to return MySqlConnection
    Public Shared Function GetConnection() As MySqlConnection
        Dim connString As String = $"server={server};userid={user};password={password};database={database};Convert Zero Datetime=True"
        Return New MySqlConnection(connString)
    End Function
End Class