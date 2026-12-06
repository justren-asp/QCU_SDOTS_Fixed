' UcMaintDepartments.vb
' Maintenance > Courses / Departments tab.
' the admin adds a new course (ex. when the university opens one) or renames / deactivates one.
'
' sections:  FIELDS | BUILD SCREEN | LOAD DATA | FILL / CLEAR FORM | SAVE

Public Class UcMaintDepartments
    Inherits UserControl

    ' ===== FIELDS =====

    Private WithEvents dgvDepartments As DataGridView
    Private lblFormTitle As Label
    Private txtCode As TextBox
    Private txtName As TextBox
    Private chkActive As CheckBox
    Private WithEvents btnNew As Button
    Private WithEvents btnSave As Button
    Private lblMessage As Label

    Private currentDepartmentId As Integer = 0   ' 0 = adding a new course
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
        dgvDepartments = MakeGrid()
        leftPanel.Controls.Add(dgvDepartments)

        ' right side: form card
        Dim formCard As New Panel()
        formCard.Dock = DockStyle.Right
        formCard.Width = 360
        formCard.BackColor = Color.White

        lblFormTitle = MakeTitle("Add New Course", 18, 16)
        txtCode = MakeTextBox(18, 78, 322)
        txtName = MakeTextBox(18, 136, 322)
        chkActive = MakeCheckBox("Active (students can be added to it)", 18, 176)
        chkActive.Checked = True
        btnNew = MakeButton("New", 18, 222, 100, False)
        btnSave = MakeButton("Save Course", 128, 222, 212, True)
        lblMessage = MakeMessageLabel(18, 268, 322)

        formCard.Controls.Add(lblFormTitle)
        formCard.Controls.Add(MakeLabel("Course Code (ex. BSIT)", 18, 58))
        formCard.Controls.Add(txtCode)
        formCard.Controls.Add(MakeLabel("Course / Department Name", 18, 116))
        formCard.Controls.Add(txtName)
        formCard.Controls.Add(chkActive)
        formCard.Controls.Add(btnNew)
        formCard.Controls.Add(btnSave)
        formCard.Controls.Add(lblMessage)

        Me.Controls.Add(leftPanel)
        Me.Controls.Add(formCard)
    End Sub

    ' ===== LOAD DATA =====

    Private Sub UcMaintDepartments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDepartments(0)
    End Sub

    ' loads the grid. selectId = course to highlight afterwards (0 = start a new one)
    Private Sub LoadDepartments(selectId As Integer)
        Dim table As DataTable
        Try
            table = MaintenanceData.GetDepartments()
        Catch ex As Exception
            ShowMessage(lblMessage, "Could not load courses: " & ex.Message, True)
            Return
        End Try

        isLoading = True
        dgvDepartments.DataSource = table
        SetColumn(dgvDepartments, "code", "Code")
        SetColumn(dgvDepartments, "name", "Course / Department Name")
        SetColumn(dgvDepartments, "student_count", "Students")
        SetColumn(dgvDepartments, "status", "Status")
        HideColumn(dgvDepartments, "department_id")
        HideColumn(dgvDepartments, "is_active")
        isLoading = False

        If selectId <> 0 Then
            SelectDepartmentRow(selectId)
        Else
            StartNewDepartment()
        End If
    End Sub

    ' ===== FILL / CLEAR FORM =====

    Private Sub dgvDepartments_SelectionChanged(sender As Object, e As EventArgs) Handles dgvDepartments.SelectionChanged
        If isLoading OrElse dgvDepartments.SelectedRows.Count = 0 Then Return
        FillFormFromRow(dgvDepartments.SelectedRows(0))
    End Sub

    Private Sub FillFormFromRow(row As DataGridViewRow)
        currentDepartmentId = Convert.ToInt32(row.Cells("department_id").Value)
        lblFormTitle.Text = "Edit Course"
        lblMessage.Text = ""
        txtCode.Text = Convert.ToString(row.Cells("code").Value)
        txtName.Text = Convert.ToString(row.Cells("name").Value)
        chkActive.Checked = Convert.ToInt32(row.Cells("is_active").Value) = 1
    End Sub

    Private Sub StartNewDepartment()
        currentDepartmentId = 0
        lblFormTitle.Text = "Add New Course"
        lblMessage.Text = ""
        txtCode.Clear()
        txtName.Clear()
        chkActive.Checked = True
        dgvDepartments.ClearSelection()
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        StartNewDepartment()
        txtCode.Focus()
    End Sub

    Private Sub SelectDepartmentRow(departmentId As Integer)
        For Each row As DataGridViewRow In dgvDepartments.Rows
            If Convert.ToInt32(row.Cells("department_id").Value) = departmentId Then
                row.Selected = True
                dgvDepartments.CurrentCell = row.Cells("code")
                FillFormFromRow(row)
                Return
            End If
        Next
        StartNewDepartment()
    End Sub

    ' ===== SAVE =====

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim code As String = txtCode.Text.Trim().ToUpperInvariant()
        Dim name As String = txtName.Text.Trim()

        If code = "" OrElse name = "" Then
            ShowMessage(lblMessage, "Course code and name are required.", True)
            Return
        End If
        If code.Length > 20 Then
            ShowMessage(lblMessage, "Course code is too long (max 20 characters).", True)
            Return
        End If

        Try
            MaintenanceData.SaveDepartment(currentDepartmentId, code, name, chkActive.Checked)

            ' after adding a new course we don't know its id, so find it by its code
            Dim savedId As Integer = currentDepartmentId
            If savedId = 0 Then savedId = FindDepartmentIdByCode(code)
            LoadDepartments(savedId)
            ShowMessage(lblMessage, "Course saved.", False)
        Catch ex As Exception
            If MaintenanceData.IsDuplicateError(ex) Then
                ShowMessage(lblMessage, "That course code already exists.", True)
            Else
                ShowMessage(lblMessage, "Could not save: " & ex.Message, True)
            End If
        End Try
    End Sub

    Private Function FindDepartmentIdByCode(code As String) As Integer
        For Each row As DataRow In MaintenanceData.GetDepartments().Rows
            If String.Equals(Convert.ToString(row("code")), code, StringComparison.OrdinalIgnoreCase) Then
                Return Convert.ToInt32(row("department_id"))
            End If
        Next
        Return 0
    End Function

End Class
