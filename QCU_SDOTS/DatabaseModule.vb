Imports System.Data.SQLite

Module DatabaseModule
    ' Returns an OPEN SQLite connection (database is created/validated on first use).
    ' Callers must not call Open() again.
    Public Function GetConnection() As SQLiteConnection
        Return SqliteDatabase.OpenConnection()
    End Function
End Module
