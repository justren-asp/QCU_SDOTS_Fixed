' DatabaseModule.vb
' every screen calls GetConnection() to get the database.
' the real work (file or in-memory) is done in SqliteDatabase.vb

Imports System.Data.SQLite

Module DatabaseModule

    ' gives back an OPEN connection, so don't call Open() on it again
    Public Function GetConnection() As SQLiteConnection
        Return SqliteDatabase.OpenConnection()
    End Function

End Module
