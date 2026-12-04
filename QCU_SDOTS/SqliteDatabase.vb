Imports System.Data.SQLite
Imports System.IO

Public Module SqliteDatabase
    Private Const ApplicationId As Integer = &H51435553
    Private Const SchemaVersion As Integer = 1

    ' Shared SQL fragments so every screen builds the offense label / status the same way.
    Public Const OffenseJoinsSql As String =
        " INNER JOIN offense_category oc ON o.category_id = oc.category_id" &
        " INNER JOIN offense_specific sp ON o.specific_offense_id = sp.specific_offense_id"
    Public Const OffenseLabelSql As String =
        "(oc.code || ' - ' || CASE WHEN sp.description = 'Others' THEN COALESCE(NULLIF(o.custom_offense, ''), 'Others') ELSE sp.description END)"
    Public Const SanctionJoinsSql As String =
        " LEFT JOIN sanctions sn ON sn.log_id = o.log_id" &
        " LEFT JOIN sanction_statuses ss ON ss.status_id = sn.status_id"

    Public Function OpenConnection() As SQLiteConnection
        Dim folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QCU_SDOTS")
        Return OpenConnectionIn(folder)
    End Function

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
            EnsureDefaultAdmin(connection)
            Return connection
        Catch
            connection.Dispose()
            Throw
        End Try
    End Function

    ' The schema ships with an empty users table, so nobody could log in. Seed the original
    ' admin account (same credentials as the old MySQL dump) only while the table is empty.
    Private Sub EnsureDefaultAdmin(connection As SQLiteConnection)
        If ReadInteger(connection, "SELECT COUNT(*) FROM users") > 0 Then Return
        Using command As New SQLiteCommand(
            "INSERT INTO users (username, password_hash, full_name, role, is_active) " &
            "VALUES ('admin', 'admin123', 'QCU Discipline Administrator', 'Admin', 1)", connection)
            command.ExecuteNonQuery()
        End Using
    End Sub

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

    Private Sub InitializeNewDatabase(databasePath As String)
        ' Publish only a fully committed database. File.Move never replaces a competing first launch.
        Dim stagedPath = databasePath & "." & Guid.NewGuid().ToString("N") & ".tmp"
        Try
            Using connection = Connect(stagedPath, failIfMissing:=False)
                Using transaction = connection.BeginTransaction()
                    Using stream = GetType(SqliteDatabase).Assembly.GetManifestResourceStream("QCU_SDOTS.db.001_foundation.sql")
                        Using reader As New StreamReader(stream)
                            Using command As New SQLiteCommand(reader.ReadToEnd(), connection, transaction)
                                command.ExecuteNonQuery()
                            End Using
                        End Using
                    End Using
                    transaction.Commit()
                End Using
            End Using
            Try
                File.Move(stagedPath, databasePath)
            Catch ex As IOException When File.Exists(databasePath)
                ' Another initializer published first. The caller validates its database.
            End Try
        Finally
            File.Delete(stagedPath)
        End Try
    End Sub
End Module
