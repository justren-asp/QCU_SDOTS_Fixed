' Session.vb
' remembers who is logged in right now.
' the login form fills it in, the dashboard and Maintenance read it.

Public Module Session

    ' the two kinds of accounts
    Public Const RoleAdmin As String = "Admin"
    Public Const RoleOfficer As String = "Discipline Officer"

    Public CurrentUserId As Integer = 0
    Public CurrentUsername As String = ""
    Public CurrentFullName As String = ""
    Public CurrentRole As String = ""

    ' true only for admin accounts (every other role is treated as officer)
    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(CurrentRole, RoleAdmin, StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    ' call this right after a good login
    Public Sub StartSession(userId As Integer, username As String, fullName As String, role As String)
        CurrentUserId = userId
        CurrentUsername = username
        CurrentFullName = fullName
        CurrentRole = role
    End Sub

    ' call this on logout
    Public Sub EndSession()
        CurrentUserId = 0
        CurrentUsername = ""
        CurrentFullName = ""
        CurrentRole = ""
    End Sub

End Module
