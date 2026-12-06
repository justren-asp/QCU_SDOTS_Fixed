' LoginForm.vb
' the first screen. checks username + password, then opens the dashboard.

Imports System.IO
Imports System.Data.SQLite

Partial Public Class LoginForm

    Private ReadOnly RememberFilePath As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "QCU_SDOTS",
        "remember_user.txt"
    )

    ' runs when the login screen opens
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnLogin
        lblStatusMessage.Text = ""
        ConfigurePhotoOverlay()
        LoadRememberedUser()
    End Sub

    ' called by the dashboard on logout, so the login screen starts clean
    Public Sub PrepareForNewLogin()
        txtUsername.Clear()
        txtPassword.Clear()
        chkRememberMe.Checked = False
        lblStatusMessage.Text = ""
        LoadRememberedUser()
    End Sub

    ' puts the quote text on top of the campus photo
    Private Sub ConfigurePhotoOverlay()
        lblQuoteText.Parent = picCampusBg
        lblQuoteOffice.Parent = picCampusBg
        panelAccentBar.Parent = picCampusBg
        lblQuoteText.BackColor = Color.Transparent
        lblQuoteOffice.BackColor = Color.Transparent
        lblQuoteText.ForeColor = Color.White
        lblQuoteOffice.ForeColor = Color.FromArgb(241, 245, 249)
        panelAccentBar.BackColor = Color.FromArgb(245, 183, 0)
    End Sub

    ' fills in the username if 'Remember me' was ticked last time
    Private Sub LoadRememberedUser()
        Try
            If File.Exists(RememberFilePath) Then
                Dim savedUser As String = File.ReadAllText(RememberFilePath).Trim()
                If savedUser <> "" Then
                    txtUsername.Text = savedUser
                    chkRememberMe.Checked = True
                    txtPassword.Focus()
                    Return
                End If
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("LoadRememberedUser error: " & ex.Message)
        End Try

        chkRememberMe.Checked = False
        txtUsername.Focus()
    End Sub

    ' saves the username for next time (or deletes it if not ticked)
    Private Sub SaveOrClearRememberedUser(username As String)
        Try
            Dim folderPath As String = Path.GetDirectoryName(RememberFilePath)
            If chkRememberMe.Checked Then
                If Not Directory.Exists(folderPath) Then
                    Directory.CreateDirectory(folderPath)
                End If
                File.WriteAllText(RememberFilePath, username.Trim())
            Else
                If File.Exists(RememberFilePath) Then
                    File.Delete(RememberFilePath)
                End If
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("SaveOrClearRememberedUser error: " & ex.Message)
        End Try
    End Sub

    ' Enter key in the textboxes = press Login
    Private Sub InputBox_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown, txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnLogin.PerformClick()
        End If
    End Sub

    ' LOGIN: read the textboxes, check the users table, then start the session
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblStatusMessage.Text = ""

        Dim usernameInput As String = txtUsername.Text.Trim()
        Dim passwordInput As String = txtPassword.Text

        If usernameInput = "" Then
            lblStatusMessage.Text = "Please enter your Username / User ID."
            txtUsername.Focus()
            Return
        End If

        If passwordInput = "" Then
            lblStatusMessage.Text = "Please enter your password."
            txtPassword.Focus()
            Return
        End If

        ' values read from the users table
        Dim found As Boolean = False
        Dim isActive As Boolean = True
        Dim userId As Integer = 0
        Dim fullName As String = ""
        Dim roleName As String = ""
        Dim loggedUser As String = ""

        ' 1) look for the user in the database
        Try
            Using conn As SQLiteConnection = GetConnection()
                Dim sql As String = "SELECT user_id, username, full_name, role, is_active " &
                                     "FROM users " &
                                     "WHERE username = @user AND password_hash = @pass LIMIT 1"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@user", usernameInput)
                    cmd.Parameters.AddWithValue("@pass", passwordInput)

                    Using reader As SQLiteDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            found = True
                            isActive = If(IsDBNull(reader("is_active")), True, Convert.ToInt32(reader("is_active")) = 1)
                            userId = Convert.ToInt32(reader("user_id"))
                            fullName = Convert.ToString(reader("full_name"))
                            roleName = Convert.ToString(reader("role"))
                            loggedUser = Convert.ToString(reader("username"))
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            lblStatusMessage.Text = "Database error: " & ex.Message
            Return
        End Try

        ' 2) check the result
        If Not found Then
            lblStatusMessage.Text = "Invalid username or password."
            txtPassword.SelectAll()
            txtPassword.Focus()
            Return
        End If

        If Not isActive Then
            lblStatusMessage.Text = "This account is inactive. Contact the administrator."
            Return
        End If

        ' 3) login ok: remember the user and open the dashboard
        SaveOrClearRememberedUser(loggedUser)
        Session.StartSession(userId, loggedUser, fullName, roleName)

        If SqliteDatabase.IsMemoryMode Then
            MessageBox.Show("The database file could not be opened, so the system is using temporary in-memory data." & vbCrLf &
                            "Anything you add will be lost when the program closes." & vbCrLf & vbCrLf &
                            "Reason: " & SqliteDatabase.MemoryModeReason,
                            "Offline Mode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        Dim dashboard As New MainDashboardForm()
        dashboard.lblLoggedUser.Text = $"{fullName} ({roleName})"
        dashboard.Show()
        Me.Hide()
    End Sub

End Class