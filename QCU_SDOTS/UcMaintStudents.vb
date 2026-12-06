' UcMaintStudents.vb
' Maintenance > Students tab.
' the admin can add a new student or edit a student's info here.
'
' sections:  FIELDS | BUILD SCREEN | LOAD DATA | FILL / CLEAR FORM | SAVE | ID TEXTBOX

Imports System.Text.RegularExpressions

Public Class UcMaintStudents
    Inherits UserControl

    ' ===== FIELDS =====

    ' left side
    Private WithEvents txtSearch As TextBox
    Private WithEvents btnSearch As Button
    Private WithEvents dgvStudents As DataGridView
    Private lblCount As Label

    ' right side (the form)
    Private lblFormTitle As Label
    Private WithEvents txtStudentId As TextBox
    Private txtLastName As TextBox
    Private txtFirstName As TextBox
    Private txtMiddleName As TextBox
    Private cboCourse As ComboBox
    Private txtSection As TextBox
    Private cboStatus As ComboBox
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private lblMessage As Label

    Private isNewStudent As Boolean = True   ' True = adding, False = editing
    Private isLoading As Boolean = False     ' stops grid events while we reload it

    ' one item in the course dropdown
    Private Class CourseItem
        Public ReadOnly Id As Integer
        Public ReadOnly Text As String
        Public ReadOnly IsActive As Boolean

        Public Sub New(idValue As Integer, textValue As String, activeValue As Boolean)
            Id = idValue
            Text = textValue
            IsActive = activeValue
        End Sub

        Public Overrides Function ToString() As String
            Return Text
        End Function
    End Class

    ' ===== BUILD SCREEN =====

    Public Sub New()
        BuildScreen()
    End Sub

    Private Sub BuildScreen()
        Me.BackColor = PageColor
        Me.Padding = New Padding(14)

        ' left side: search bar on top, grid below
        Dim leftPanel As New Panel()
        leftPanel.Dock = DockStyle.Fill
        leftPanel.Padding = New Padding(0, 0, 12, 0)

        dgvStudents = MakeGrid()

        Dim searchBar As New Panel()
        searchBar.Dock = DockStyle.Top
        searchBar.Height = 46
        txtSearch = MakeTextBox(0, 10, 280)
        btnSearch = MakeButton("Search", 290, 7, 90, True)
        lblCount = MakeLabel("", 394, 14)
        searchBar.Controls.Add(txtSearch)
        searchBar.Controls.Add(btnSearch)
        searchBar.Controls.Add(lblCount)

        leftPanel.Controls.Add(dgvStudents)
        leftPanel.Controls.Add(searchBar)

        ' right side: the form card
        Dim formCard As New Panel()
        formCard.Dock = DockStyle.Right
        formCard.Width = 360
        formCard.BackColor = Color.White

        lblFormTitle = MakeTitle("Add New Student", 18, 16)

        txtStudentId = MakeTextBox(18, 78, 322)
        txtLastName = MakeTextBox(18, 136, 322)
        txtFirstName = MakeTextBox(18, 194, 322)
        txtMiddleName = MakeTextBox(18, 252, 322)

        cboCourse = MakeCombo(18, 310, 322)
        cboCourse.DropDownWidth = 440

        txtSection = MakeTextBox(18, 368, 150)
        cboStatus = MakeCombo(190, 368, 150)
        cboStatus.Items.Add("Active")
        cboStatus.Items.Add("Inactive")
        cboStatus.SelectedIndex = 0

        btnNew = MakeButton("New", 18, 422, 100, False)
        btnSave = MakeButton("Save Student", 128, 422, 212, True)
        lblMessage = MakeMessageLabel(18, 468, 322)

        formCard.Controls.Add(lblFormTitle)
        formCard.Controls.Add(MakeLabel("Student ID (00-0000)", 18, 58))
        formCard.Controls.Add(txtStudentId)
        formCard.Controls.Add(MakeLabel("Last Name", 18, 116))
        formCard.Controls.Add(txtLastName)
        formCard.Controls.Add(MakeLabel("First Name", 18, 174))
        formCard.Controls.Add(txtFirstName)
        formCard.Controls.Add(MakeLabel("Middle Name (optional)", 18, 232))
        formCard.Controls.Add(txtMiddleName)
        formCard.Controls.Add(MakeLabel("Course / Department", 18, 290))
        formCard.Controls.Add(cboCourse)
        formCard.Controls.Add(MakeLabel("Section (ex. BSIT-3A)", 18, 348))
        formCard.Controls.Add(txtSection)
        formCard.Controls.Add(MakeLabel("Status", 190, 348))
        formCard.Controls.Add(cboStatus)
        formCard.Controls.Add(btnNew)
        formCard.Controls.Add(btnSave)
        formCard.Controls.Add(lblMessage)

        Me.Controls.Add(leftPanel)
        Me.Controls.Add(formCard)
    End Sub

    ' ===== LOAD DATA =====

    Private Sub UcMaintStudents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReloadCourses()
        LoadStudents("")
    End Sub

    ' fills the course dropdown (also called when the admin comes back to this tab)
    Public Sub ReloadCourses()
        Dim keepId As Integer = -1
        If cboCourse.SelectedItem IsNot Nothing Then
            keepId = DirectCast(cboCourse.SelectedItem, CourseItem).Id
        End If

        Dim table As DataTable
        Try
            table = MaintenanceData.GetDepartments()
        Catch ex As Exception
            ShowMessage(lblMessage, "Could not load courses: " & ex.Message, True)
            Return
        End Try

        cboCourse.Items.Clear()
        For Each row As DataRow In table.Rows
            Dim isActive As Boolean = Convert.ToInt32(row("is_active")) = 1
            Dim label As String = Convert.ToString(row("code")) & " - " & Convert.ToString(row("name"))
            If Not isActive Then label &= " (inactive)"
            cboCourse.Items.Add(New CourseItem(Convert.ToInt32(row("department_id")), label, isActive))
        Next

        SelectCourse(keepId)
    End Sub

    ' loads the grid. selectId = student to highlight afterwards ("" = start a new student)
    Private Sub LoadStudents(selectId As String)
        Dim table As DataTable
        Try
            table = MaintenanceData.GetStudents(txtSearch.Text.Trim())
        Catch ex As Exception
            ShowMessage(lblMessage, "Could not load students: " & ex.Message, True)
            Return
        End Try

        isLoading = True
        dgvStudents.DataSource = table
        SetColumn(dgvStudents, "student_id", "Student ID")
        SetColumn(dgvStudents, "last_name", "Last Name")
        SetColumn(dgvStudents, "first_name", "First Name")
        SetColumn(dgvStudents, "middle_name", "Middle Name")
        SetColumn(dgvStudents, "department", "Course")
        SetColumn(dgvStudents, "section", "Section")
        SetColumn(dgvStudents, "record_status", "Status")
        HideColumn(dgvStudents, "department_id")
        isLoading = False

        lblCount.Text = table.Rows.Count.ToString() & " student(s)"

        If selectId <> "" Then
            SelectStudentRow(selectId)
        Else
            StartNewStudent()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadStudents("")
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadStudents("")
        End If
    End Sub

    ' ===== FILL / CLEAR FORM =====

    ' clicking a row in the grid puts that student in the form (edit mode)
    Private Sub dgvStudents_SelectionChanged(sender As Object, e As EventArgs) Handles dgvStudents.SelectionChanged
        If isLoading OrElse dgvStudents.SelectedRows.Count = 0 Then Return
        FillFormFromRow(dgvStudents.SelectedRows(0))
    End Sub

    Private Sub FillFormFromRow(row As DataGridViewRow)
        isNewStudent = False
        lblFormTitle.Text = "Edit Student"
        lblMessage.Text = ""

        txtStudentId.Text = Convert.ToString(row.Cells("student_id").Value)
        txtStudentId.ReadOnly = True      ' the id can't be changed after it is saved
        txtLastName.Text = Convert.ToString(row.Cells("last_name").Value)
        txtFirstName.Text = Convert.ToString(row.Cells("first_name").Value)
        txtMiddleName.Text = Convert.ToString(row.Cells("middle_name").Value)
        txtSection.Text = Convert.ToString(row.Cells("section").Value)
        cboStatus.Text = Convert.ToString(row.Cells("record_status").Value)
        SelectCourse(Convert.ToInt32(row.Cells("department_id").Value))
    End Sub

    ' empty form for a new student
    Private Sub StartNewStudent()
        isNewStudent = True
        lblFormTitle.Text = "Add New Student"
        lblMessage.Text = ""

        txtStudentId.ReadOnly = False
        txtStudentId.Clear()
        txtLastName.Clear()
        txtFirstName.Clear()
        txtMiddleName.Clear()
        txtSection.Clear()
        cboCourse.SelectedIndex = -1
        cboStatus.SelectedIndex = 0
        dgvStudents.ClearSelection()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        StartNewStudent()
        txtStudentId.Focus()
    End Sub

    ' picks the course with this id in the dropdown (-1 if not found)
    Private Sub SelectCourse(departmentId As Integer)
        For i As Integer = 0 To cboCourse.Items.Count - 1
            If DirectCast(cboCourse.Items(i), CourseItem).Id = departmentId Then
                cboCourse.SelectedIndex = i
                Return
            End If
        Next
        cboCourse.SelectedIndex = -1
    End Sub

    ' finds the student in the grid and highlights it
    Private Sub SelectStudentRow(studentId As String)
        For Each row As DataGridViewRow In dgvStudents.Rows
            If String.Equals(Convert.ToString(row.Cells("student_id").Value), studentId, StringComparison.OrdinalIgnoreCase) Then
                row.Selected = True
                dgvStudents.CurrentCell = row.Cells("student_id")
                FillFormFromRow(row)
                Return
            End If
        Next
        StartNewStudent()
    End Sub

    ' ===== SAVE =====

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim studentId As String = txtStudentId.Text.Trim()
        Dim lastName As String = txtLastName.Text.Trim()
        Dim firstName As String = txtFirstName.Text.Trim()
        Dim middleName As String = txtMiddleName.Text.Trim()
        Dim section As String = txtSection.Text.Trim().ToUpperInvariant()

        ' check the form first
        If Not Regex.IsMatch(studentId, "^\d{2}-\d{4}$") Then
            ShowMessage(lblMessage, "Student ID must look like 24-1001 (numbers only).", True)
            txtStudentId.Focus()
            Return
        End If
        If lastName = "" OrElse firstName = "" Then
            ShowMessage(lblMessage, "Last name and first name are required.", True)
            Return
        End If
        If cboCourse.SelectedItem Is Nothing Then
            ShowMessage(lblMessage, "Please choose a course / department.", True)
            Return
        End If
        If section = "" Then
            ShowMessage(lblMessage, "Section is required.", True)
            txtSection.Focus()
            Return
        End If

        Dim course As CourseItem = DirectCast(cboCourse.SelectedItem, CourseItem)
        If isNewStudent AndAlso Not course.IsActive Then
            ShowMessage(lblMessage, "That course is inactive. Pick an active course for new students.", True)
            Return
        End If

        ' save it
        Try
            MaintenanceData.SaveStudent(isNewStudent, studentId, lastName, firstName, middleName, course.Id, section, cboStatus.Text)
            LoadStudents(studentId)
            ShowMessage(lblMessage, "Student saved.", False)
        Catch ex As Exception
            If MaintenanceData.IsDuplicateError(ex) Then
                ShowMessage(lblMessage, "That Student ID already exists.", True)
            Else
                ShowMessage(lblMessage, "Could not save: " & ex.Message, True)
            End If
        End Try
    End Sub

    ' ===== ID TEXTBOX (same 00-0000 style as the Log Offense screen) =====

    Private Sub txtStudentId_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStudentId.KeyPress
        If Char.IsControl(e.KeyChar) Then Return
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "-"c Then e.Handled = True
    End Sub

    ' puts the dash in by itself after the first 2 digits
    Private Sub txtStudentId_TextChanged(sender As Object, e As EventArgs) Handles txtStudentId.TextChanged
        If txtStudentId.ReadOnly Then Return

        Dim digits As New String(txtStudentId.Text.Where(Function(ch) Char.IsDigit(ch)).ToArray())
        If digits.Length > 6 Then digits = digits.Substring(0, 6)

        Dim formatted As String = digits
        If digits.Length > 2 Then formatted = digits.Substring(0, 2) & "-" & digits.Substring(2)

        If txtStudentId.Text <> formatted Then
            txtStudentId.Text = formatted
            txtStudentId.SelectionStart = formatted.Length
        End If
    End Sub

End Class
