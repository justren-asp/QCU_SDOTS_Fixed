' SqliteDatabase.vb
' - opens the sqlite file (and creates it the first time)
' - if the file can't be opened, switches to a temporary in-memory copy
'   so the app still works (data is lost when the app closes)
' - keeps the SQL pieces that many screens share

Imports System.Data.SQLite
Imports System.IO

Public Module SqliteDatabase

    ' ===== SETTINGS =====
    Private Const ApplicationId As Integer = &H51435553
    Private Const SchemaVersion As Integer = 1
    Private Const SchemaResourceName As String = "QCU_SDOTS.db.001_foundation.sql"

    ' ===== OFFLINE MODE (in-memory data) =====
    ' IsMemoryMode turns True when the database file fails to open
    Public IsMemoryMode As Boolean = False
    Public MemoryModeReason As String = ""
    ' every in-memory connection points at this same shared database
    Private Const MemoryConnectionString As String = "FullUri=file:qcu_sdots_memory?mode=memory&cache=shared;Foreign Keys=True"
    ' this connection is never closed. the in-memory data only lives while at least one connection is open
    Private memoryKeeper As SQLiteConnection = Nothing

    ' ===== SQL PIECES SHARED BY MANY SCREENS =====
    Public Const OffenseJoinsSql As String =
        " INNER JOIN offense_category oc ON o.category_id = oc.category_id" &
        " INNER JOIN offense_specific sp ON o.specific_offense_id = sp.specific_offense_id"
    Public Const OffenseLabelSql As String =
        "(oc.code || ' - ' || CASE WHEN sp.description = 'Others' THEN COALESCE(NULLIF(o.custom_offense, ''), 'Others') ELSE sp.description END)"
    Public Const SanctionJoinsSql As String =
        " LEFT JOIN sanctions sn ON sn.log_id = o.log_id" &
        " LEFT JOIN sanction_statuses ss ON ss.status_id = sn.status_id"

    ' ===== OPENING THE DATABASE =====

    ' main entry point (GetConnection calls this)
    Public Function OpenConnection() As SQLiteConnection
        ' already offline, keep using the temporary data
        If IsMemoryMode Then Return OpenMemoryConnection()

        Try
            Dim folder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QCU_SDOTS")
            Return OpenConnectionIn(folder)
        Catch ex As Exception
            ' the file can't be used, so go offline
            IsMemoryMode = True
            MemoryModeReason = ex.Message
            Return OpenMemoryConnection()
        End Try
    End Function

    ' opens (or creates) the database file inside the given folder
    Friend Function OpenConnectionIn(folder As String) As SQLiteConnection
        Directory.CreateDirectory(folder)
        Dim databasePath = Path.Combine(folder, "qcu_sdots.sqlite3")
        If Not File.Exists(databasePath) Then InitializeNewDatabase(databasePath)

        Dim connection = Connect(databasePath, failIfMissing:=True)
        Try
            If ReadInteger(connection, "PRAGMA application_id") <> ApplicationId OrElse
               ReadInteger(connection, "PRAGMA user_version") <> SchemaVersion Then
                Throw New InvalidDataException("Unrecognized QCU SDOTS database or unsupported schema version.")
            End If
            EnsureDefaultUsers(connection)
            Return connection
        Catch
            connection.Dispose()
            Throw
        End Try
    End Function

    ' the schema starts with no users, so nobody could log in.
    ' if the table is empty we add one admin and one officer (change these passwords later)
    Private Sub EnsureDefaultUsers(connection As SQLiteConnection)
        If ReadInteger(connection, "SELECT COUNT(*) FROM users") > 0 Then Return
        Using command As New SQLiteCommand(
            "INSERT INTO users (username, password_hash, full_name, role, is_active) VALUES " &
            "('admin', 'admin123', 'QCU Discipline Administrator', 'Admin', 1), " &
            "('officer', 'officer123', 'Discipline Officer', 'Discipline Officer', 1)", connection)
            command.ExecuteNonQuery()
        End Using
    End Sub

    ' ===== IN-MEMORY DATABASE (offline mode) =====

    ' builds the temporary database once, then gives every caller its own connection to it
    Private Function OpenMemoryConnection() As SQLiteConnection
        If memoryKeeper Is Nothing Then
            Dim keeper As New SQLiteConnection(MemoryConnectionString)
            keeper.Open()
            RunSchemaScript(keeper)
            EnsureDefaultUsers(keeper)
            memoryKeeper = keeper
        End If

        Dim connection As New SQLiteConnection(MemoryConnectionString)
        connection.Open()

        ' lets one connection read while another one writes (shared memory databases lock tables otherwise)
        Using command As New SQLiteCommand("PRAGMA read_uncommitted = 1", connection)
            command.ExecuteNonQuery()
        End Using
        Return connection
    End Function

    ' ===== LOW LEVEL HELPERS =====

    Private Function Connect(databasePath As String, failIfMissing As Boolean) As SQLiteConnection
        Dim settings As New SQLiteConnectionStringBuilder With {
            .DataSource = databasePath, .ForeignKeys = True, .Pooling = False, .FailIfMissing = failIfMissing
        }
        Dim connection As New SQLiteConnection(settings.ConnectionString)
        Try
            connection.Open()
            If ReadInteger(connection, "PRAGMA foreign_keys") <> 1 Then
                Throw New InvalidOperationException("SQLite foreign key enforcement is required.")
            End If
            Return connection
        Catch
            connection.Dispose()
            Throw
        End Try
    End Function

    Private Function ReadInteger(connection As SQLiteConnection, sql As String) As Integer
        Using command As New SQLiteCommand(sql, connection)
            Return Convert.ToInt32(command.ExecuteScalar())
        End Using
    End Function

    ' creates a brand new database file with all the tables and starter data
    Private Sub InitializeNewDatabase(databasePath As String)
        ' build it in a temp file first, then move it, so we never keep a half-made database
        Dim stagedPath = databasePath & "." & Guid.NewGuid().ToString("N") & ".tmp"
        Try
            Using connection = Connect(stagedPath, failIfMissing:=False)
                RunSchemaScript(connection)
            End Using
            Try
                File.Move(stagedPath, databasePath)
            Catch ex As IOException When File.Exists(databasePath)
                ' another copy of the app made the file first, that's fine
            End Try
        Finally
            File.Delete(stagedPath)
        End Try
    End Sub

    ' runs the embedded 001_foundation.sql (tables + starter data) in one transaction
    Private Sub RunSchemaScript(connection As SQLiteConnection)
        Using transaction = connection.BeginTransaction()
            Using stream = GetType(SqliteDatabase).Assembly.GetManifestResourceStream(SchemaResourceName)
                Using reader As New StreamReader(stream)
                    Using command As New SQLiteCommand(reader.ReadToEnd(), connection, transaction)
                        command.ExecuteNonQuery()
                    End Using
                End Using
            End Using
            transaction.Commit()
        End Using
    End Sub
End Module
