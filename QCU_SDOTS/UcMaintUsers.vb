' UcMaintUsers.vb
' Maintenance > User Accounts tab.
' the admin makes accounts for discipline officers (or other admins),
' resets passwords, and turns accounts on / off.
'
' sections:  FIELDS | BUILD SCREEN | LOAD DATA | FILL / CLEAR FORM | SAVE

Public Class UcMaintUsers
    Inherits UserControl

    ' ===== FIELDS =====

    Private WithEvents dgvUsers As DataGridView
    Private lblFormTitle As Label
    Private txtUsername As TextBox
    Private txtFullName As TextBox
    Private cboRole As ComboBox
    Private txtPassword As TextBox
    Private txtConfirm As TextBox
    Private lblPasswordHint As Label
    Private chkActive As CheckBox
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private lblMessage As Label

    Private currentUserId As Integer = 0      ' 0 = adding a new user
    Private originalRole As String = ""       ' role / status before the admin changed anything
    Private originalActive As Boolean = False
    Private isLoading As Boolean = False

    ' ===== BUILD SCREEN =====

    Public Sub New()
        BuildScreen()
    End Sub

    Private Sub BuildScreen()
        Me.BackColor = PageColor
        Me.Padding = New Padding(14)

        ' left side: grid
        Dim leftPanel As New Panel()
        leftPanel.Dock = DockStyle.Fill
        leftPanel.Padding = New Padding(0, 0, 12, 0)
        dgvUsers = MakeGrid()
        leftPanel.Controls.Add(dgvUsers)

        ' right side: form card
        Dim formCard As New Panel()
        formCard.Dock = DockStyle.Right
        formCard.Width = 360
        formCard.BackColor = Color.White

        lblFormTitle = MakeTitle("Add New User", 18, 16)
        txtUsername = MakeTextBox(18, 78, 322)
        txtFullName = MakeTextBox(18, 136, 322)

        cboRole = MakeCombo(18, 194, 322)
        cboRole.Items.Add(Session.RoleOfficer)
        cboRole.Items.Add(Session.RoleAdmin)
        cboRole.SelectedIndex = 0

        txtPassword = MakeTextBox(18, 252, 322)
        txtPassword.UseSystemPasswordChar = True
        txtConfirm = MakeTextBox(18, 310, 322)
        txtConfirm.UseSystemPasswordChar = True

        lblPasswordHint = New Label()
        lblPasswordHint.AutoSize = False
        lblPasswordHint.Location = New Point(18, 340)
        lblPasswordHint.Size = New Size(322, 18)
        lblPasswordHint.Font = New Font("Segoe UI", 8.5!)
        lblPasswordHint.ForeColor = GrayTextColor
        lblPasswordHint.Text = "At least 6 characters."

        chkActive = MakeCheckBox("Active (can log in)", 18, 366)
        chkActive.Checked = True

        btnNew = MakeButton("New", 18, 410, 100, False)
        btnSave = MakeButton("Save User", 128, 410, 212, True)
        lblMessage = MakeMessageLabel(18, 456, 322)

        formCard.Controls.Add(lblFormTitle)
        formCard.Controls.Add(MakeLabel("Username", 18, 58))
        formCard.Controls.Add(txtUsername)
        formCard.Controls.Add(MakeLabel("Full Name", 18, 116))
        formCard.Controls.Add(txtFullName)
        formCard.Controls.Add(MakeLabel("Role", 18, 174))
        formCard.Controls.Add(cboRole)
        formCard.Controls.Add(MakeLabel("Password", 18, 232))
        formCard.Controls.Add(txtPassword)
        formCard.Controls.Add(MakeLabel("Confirm Password", 18, 290))
        formCard.Controls.Add(txtConfirm)
        formCard.Controls.Add(lblPasswordHint)
        formCard.Controls.Add(chkActive)
        formCard.Controls.Add(btnNew)
        formCard.Controls.Add(btnSave)
        formCard.Controls.Add(lblMessage)

        Me.Controls.Add(leftPanel)
        Me.Controls.Add(formCard)
    End Sub

    ' ===== LOAD DATA =====

    Private Sub UcMaintUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsers(0)
    End Sub

    ' loads the grid. selectId = user to highlight afterwards (0 = start a new one)
    Private Sub LoadUsers(selectId As Integer)
        Dim table As DataTable
        Try
            table = MaintenanceData.GetUsers()
        Catch ex As Exception
            ShowMessage(lblMessage, "Could not load users: " & ex.Message, True)
            Return
        End Try

        isLoading = True
        dgvUsers.DataSource = table
        SetColumn(dgvUsers, "username", "Username")
        SetColumn(dgvUsers, "full_name", "Full Name")
        SetColumn(dgvUsers, "role", "Role")
        SetColumn(dgvUsers, "status", "Status")
        SetColumn(dgvUsers, "created_at", "Created")
        HideColumn(dgvUsers, "user_id")
        HideColumn(dgvUsers, "is_active")
        isLoading = False

        If selectId <> 0 Then
            SelectUserRow(selectId)
        Else
            StartNewUser()
        End If
    End Sub

    ' ===== FILL / CLEAR FORM =====

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        If isLoading OrElse dgvUsers.SelectedRows.Count = 0 Then Return
        FillFormFromRow(dgvUsers.SelectedRows(0))
    End Sub

    Private Sub FillFormFromRow(row As DataGridViewRow)
        currentUserId = Convert.ToInt32(row.Cells("user_id").Value)
        originalRole = Convert.ToString(row.Cells("role").Value)
        originalActive = Convert.ToInt32(row.Cells("is_active").Value) = 1

        lblFormTitle.Text = "Edit User"
        lblMessage.Text = ""
        lblPasswordHint.Text = "Leave both password boxes empty to keep the current password."

        txtUsername.Text = Convert.ToString(row.Cells("username").Value)
        txtFullName.Text = Convert.ToString(row.Cells("full_name").Value)
        cboRole.Text = originalRole
        chkActive.Checked = originalActive
        txtPassword.Clear()
        txtConfirm.Clear()
    End Sub

    Private Sub StartNewUser()
        currentUserId = 0
        originalRole = ""
        originalActive = False

        lblFormTitle.Text = "Add New User"
        lblMessage.Text = ""
        lblPasswordHint.Text = "At least 6 characters."

        txtUsername.Clear()
        txtFullName.Clear()
        cboRole.SelectedIndex = 0
        txtPassword.Clear()
        txtConfirm.Clear()
        chkActive.Checked = True
        dgvUsers.ClearSelection()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        StartNewUser()
        txtUsername.Focus()
    End Sub

    Private Sub SelectUserRow(userId As Integer)
        For Each row As DataGridViewRow In dgvUsers.Rows
            If Convert.ToInt32(row.Cells("user_id").Value) = userId Then
                row.Selected = True
                dgvUsers.CurrentCell = row.Cells("username")
                FillFormFromRow(row)
                Return
            End If
        Next
        StartNewUser()
    End Sub

    ' ===== SAVE =====

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim fullName As String = txtFullName.Text.Trim()
        Dim role As String = cboRole.Text
        Dim password As String = txtPassword.Text

        ' check the form first
        If username.Length < 3 OrElse username.Contains(" ") Then
            ShowMessage(lblMessage, "Username needs at least 3 characters and no spaces.", True)
            Return
        End If
        If fullName = "" Then
            ShowMessage(lblMessage, "Full name is required.", True)
            Return
        End If

        ' password is required for a new user, and optional when editing
        If currentUserId = 0 OrElse password <> "" OrElse txtConfirm.Text <> "" Then
            If password.Length < 6 Then
                ShowMessage(lblMessage, "Password must be at least 6 characters.", True)
                Return
            End If
            If password <> txtConfirm.Text Then
                ShowMessage(lblMessage, "The two passwords do not match.", True)
                Return
            End If
        End If

        ' safety rules so the admin can't lock everyone out
        Dim stillActiveAdmin As Boolean = String.Equals(role, Session.RoleAdmin, StringComparison.OrdinalIgnoreCase) AndAlso chkActive.Checked
        If currentUserId <> 0 Then
            If currentUserId = Session.CurrentUserId AndAlso Not stillActiveAdmin Then
                ShowMessage(lblMessage, "You can't remove your own admin access or turn off your own account.", True)
                Return
            End If

            Dim wasActiveAdmin As Boolean = String.Equals(originalRole, Session.RoleAdmin, StringComparison.OrdinalIgnoreCase) AndAlso originalActive
            If wasActiveAdmin AndAlso Not stillActiveAdmin Then
                Try
                    If MaintenanceData.CountOtherActiveAdmins(currentUserId) = 0 Then
                        ShowMessage(lblMessage, "There must be at least one active admin.", True)
                        Return
                    End If
                Catch ex As Exception
                    ShowMessage(lblMessage, "Could not save: " & ex.Message, True)
                    Return
                End Try
            End If
        End If

        ' save it
        Try
            MaintenanceData.SaveUser(currentUserId, username, fullName, role, chkActive.Checked, password)
            Dim savedId As Integer = currentUserId
            If savedId = 0 Then savedId = FindUserIdByUsername(username)
            LoadUsers(savedId)
            ShowMessage(lblMessage, "User saved.", False)
        Catch ex As Exception
            If MaintenanceData.IsDuplicateError(ex) Then
                ShowMessage(lblMessage, "That username is already taken.", True)
            Else
                ShowMessage(lblMessage, "Could not save: " & ex.Message, True)
            End If
        End Try
    End Sub

    Private Function FindUserIdByUsername(username As String) As Integer
        For Each row As DataRow In MaintenanceData.GetUsers().Rows
            If String.Equals(Convert.ToString(row("username")), username, StringComparison.OrdinalIgnoreCase) Then
                Return Convert.ToInt32(row("user_id"))
            End If
        Next
        Return 0
    End Function

End Class
