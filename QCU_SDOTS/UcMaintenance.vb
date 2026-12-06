' UcMaintenance.vb
' the Maintenance page (admin only).
' it is just a container with 3 tabs:
'    Students  |  Courses / Departments  |  User Accounts
' each tab is its own file (UcMaintStudents, UcMaintDepartments, UcMaintUsers)

Public Class UcMaintenance

    Private WithEvents tabsMain As TabControl
    Private studentsTab As UcMaintStudents
    Private pageStudents As TabPage

    Private Sub UcMaintenance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = PageColor

        ' the menu button is hidden for officers, but we check here too
        If Not Session.IsAdmin Then
            ShowNoAccess()
            Return
        End If

        BuildTabs()
    End Sub

    ' message for non-admin users
    Private Sub ShowNoAccess()
        Dim lbl As New Label()
        lbl.Text = "Only the administrator can open Maintenance."
        lbl.AutoSize = True
        lbl.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        lbl.ForeColor = RedColor
        lbl.Location = New Point(24, 24)
        Me.Controls.Add(lbl)
    End Sub

    Private Sub BuildTabs()
        tabsMain = New TabControl()
        tabsMain.Dock = DockStyle.Fill
        tabsMain.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        tabsMain.Padding = New Point(18, 6)

        studentsTab = New UcMaintStudents()
        pageStudents = AddTab("Students", studentsTab)
        AddTab("Courses / Departments", New UcMaintDepartments())
        AddTab("User Accounts", New UcMaintUsers())

        Me.Controls.Add(tabsMain)
    End Sub

    ' puts a screen inside a new tab page
    Private Function AddTab(title As String, content As UserControl) As TabPage
        Dim page As New TabPage(title)
        page.BackColor = PageColor
        content.Dock = DockStyle.Fill
        page.Controls.Add(content)
        tabsMain.TabPages.Add(page)
        Return page
    End Function

    ' when the admin goes back to Students, refresh the course list
    ' (a course may have just been added in the other tab)
    Private Sub tabsMain_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabsMain.SelectedIndexChanged
        If tabsMain.SelectedTab Is pageStudents Then studentsTab.ReloadCourses()
    End Sub

End Class
