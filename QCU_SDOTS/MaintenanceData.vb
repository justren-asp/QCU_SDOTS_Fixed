' MaintenanceData.vb
' all the database code for the Maintenance screens.
' the screens only call these functions, so the SQL stays in one place.
'
' sections:  COURSES  |  STUDENTS  |  USERS

Imports System.Data.SQLite

Public Module MaintenanceData

    ' true when the error is only a duplicate (same code, same student id, same username)
    Public Function IsDuplicateError(ex As Exception) As Boolean
        Return ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    ' =====================================================================
    '  COURSES / DEPARTMENTS
    ' =====================================================================

    ' all courses, with the number of students in each
    Public Function GetDepartments() As DataTable
        Dim table As New DataTable()
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String = "SELECT d.department_id, d.code, d.name, d.is_active, " &
                                "CASE WHEN d.is_active = 1 THEN 'Active' ELSE 'Inactive' END AS status, " &
                                "(SELECT COUNT(*) FROM students s WHERE s.department_id = d.department_id) AS student_count " &
                                "FROM departments d ORDER BY d.code"
            Using adapter As New SQLiteDataAdapter(sql, conn)
                adapter.Fill(table)
            End Using
        End Using
        Return table
    End Function

    ' departmentId = 0 means add a new course, otherwise update that course
    Public Sub SaveDepartment(departmentId As Integer, code As String, name As String, isActive As Boolean)
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String
            If departmentId = 0 Then
                sql = "INSERT INTO departments (code, name, is_active) VALUES (@code, @name, @active)"
            Else
                sql = "UPDATE departments SET code = @code, name = @name, is_active = @active WHERE department_id = @id"
            End If

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@code", code)
                cmd.Parameters.AddWithValue("@name", name)
                cmd.Parameters.AddWithValue("@active", If(isActive, 1, 0))
                If departmentId <> 0 Then cmd.Parameters.AddWithValue("@id", departmentId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' =====================================================================
    '  STUDENTS
    ' =====================================================================

    ' all students, or only the ones matching the search text
    Public Function GetStudents(keyword As String) As DataTable
        Dim table As New DataTable()
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String = "SELECT s.student_id, s.last_name, s.first_name, " &
                                "COALESCE(s.middle_name, '') AS middle_name, " &
                                "s.department_id, d.code AS department, s.section, s.record_status " &
                                "FROM students s " &
                                "INNER JOIN departments d ON d.department_id = s.department_id"

            If keyword <> "" Then
                sql &= " WHERE s.student_id LIKE @kw OR s.last_name LIKE @kw OR s.first_name LIKE @kw " &
                       "OR d.code LIKE @kw OR s.section LIKE @kw"
            End If
            sql &= " ORDER BY s.last_name, s.first_name"

            Using adapter As New SQLiteDataAdapter(sql, conn)
                If keyword <> "" Then adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" & keyword & "%")
                adapter.Fill(table)
            End Using
        End Using
        Return table
    End Function

    ' isNew = True adds the student, False updates the student with that id
    Public Sub SaveStudent(isNew As Boolean, studentId As String, lastName As String, firstName As String,
                           middleName As String, departmentId As Integer, section As String, status As String)
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String
            If isNew Then
                sql = "INSERT INTO students (student_id, last_name, first_name, middle_name, department_id, section, record_status) " &
                      "VALUES (@sid, @last, @first, @middle, @dept, @section, @status)"
            Else
                sql = "UPDATE students SET last_name = @last, first_name = @first, middle_name = @middle, " &
                      "department_id = @dept, section = @section, record_status = @status WHERE student_id = @sid"
            End If

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@sid", studentId)
                cmd.Parameters.AddWithValue("@last", lastName)
                cmd.Parameters.AddWithValue("@first", firstName)
                cmd.Parameters.AddWithValue("@middle", middleName)
                cmd.Parameters.AddWithValue("@dept", departmentId)
                cmd.Parameters.AddWithValue("@section", section)
                cmd.Parameters.AddWithValue("@status", status)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' =====================================================================
    '  USER ACCOUNTS
    ' =====================================================================

    Public Function GetUsers() As DataTable
        Dim table As New DataTable()
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String = "SELECT user_id, username, full_name, role, is_active, " &
                                "CASE WHEN is_active = 1 THEN 'Active' ELSE 'Inactive' END AS status, " &
                                "created_at FROM users ORDER BY role, username"
            Using adapter As New SQLiteDataAdapter(sql, conn)
                adapter.Fill(table)
            End Using
        End Using
        Return table
    End Function

    ' userId = 0 adds a new user, otherwise updates that user.
    ' on update, an empty password means "keep the old password"
    Public Sub SaveUser(userId As Integer, username As String, fullName As String,
                        role As String, isActive As Boolean, password As String)
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String
            If userId = 0 Then
                sql = "INSERT INTO users (username, password_hash, full_name, role, is_active) " &
                      "VALUES (@user, @pass, @full, @role, @active)"
            ElseIf password <> "" Then
                sql = "UPDATE users SET username = @user, password_hash = @pass, full_name = @full, " &
                      "role = @role, is_active = @active WHERE user_id = @id"
            Else
                sql = "UPDATE users SET username = @user, full_name = @full, " &
                      "role = @role, is_active = @active WHERE user_id = @id"
            End If

            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@user", username)
                cmd.Parameters.AddWithValue("@full", fullName)
                cmd.Parameters.AddWithValue("@role", role)
                cmd.Parameters.AddWithValue("@active", If(isActive, 1, 0))
                If userId = 0 OrElse password <> "" Then cmd.Parameters.AddWithValue("@pass", password)
                If userId <> 0 Then cmd.Parameters.AddWithValue("@id", userId)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' how many OTHER active admins there are (we never want to lock everyone out)
    Public Function CountOtherActiveAdmins(userId As Integer) As Integer
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String = "SELECT COUNT(*) FROM users WHERE user_id <> @id AND is_active = 1 AND role = 'Admin'"
            Using cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", userId)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

End Module
