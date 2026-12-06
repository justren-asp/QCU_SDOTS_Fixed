' MainDashboardForm.vb
' main window: left menu, the overview cards + recent records, CSV export, logout.
' the other screens (Log Offense, Sanctions, Search, Clearance, Maintenance) open inside panelContentHost.

Imports System.Drawing
Imports System.IO
Imports System.Text
Imports System.Data.SQLite

Public Class MainDashboardForm

    Private currentUserControl As UserControl = Nothing
    Private isLoggingOut As Boolean = False

    ' runs when the dashboard opens
    Private Sub MainDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblFormTitle.UseMnemonic = False
        ConfigureGridAppearance()
        ApplyUserAccess()
        SetActiveNavButton(btnNavDashboard)
        RefreshDashboardOverview()
    End Sub

    ' shows / hides things depending on who logged in
    Private Sub ApplyUserAccess()
        ' only the admin sees the Maintenance button
        btnNavMaintenance.Visible = Session.IsAdmin

        If SqliteDatabase.IsMemoryMode Then ShowOfflineBanner()
    End Sub

    ' red tag in the top bar, shown when we are using the temporary in-memory data
    Private Sub ShowOfflineBanner()
        Dim banner As New Label()
        banner.Text = "OFFLINE - temporary data (not saved)"
        banner.AutoSize = True
        banner.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        banner.ForeColor = Color.FromArgb(185, 28, 28)
        banner.BackColor = Color.FromArgb(254, 226, 226)
        banner.Padding = New Padding(6, 3, 6, 3)
        banner.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        Dim bannerWidth As Integer = banner.GetPreferredSize(New System.Drawing.Size(0, 0)).Width
        banner.Location = New Point(panelTopBar.ClientSize.Width - bannerWidth - 24, 40)

        ' hover to see why the database file failed
        Dim tip As New ToolTip()
        tip.SetToolTip(banner, "Reason: " & SqliteDatabase.MemoryModeReason)

        panelTopBar.Controls.Add(banner)
        banner.BringToFront()
    End Sub

    ' colors and fonts of the recent records grid
    Private Sub ConfigureGridAppearance()
        dgvRecentLogs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        dgvRecentLogs.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85)
        dgvRecentLogs.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        dgvRecentLogs.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252)
        dgvRecentLogs.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85)

        dgvRecentLogs.DefaultCellStyle.BackColor = Color.White
        dgvRecentLogs.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42)
        dgvRecentLogs.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular)
        dgvRecentLogs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255)
        dgvRecentLogs.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42)
    End Sub

    ' makes the clicked menu button blue, the others navy
    Private Sub SetActiveNavButton(activeBtn As Button)
        Dim navButtons As Button() = {
            btnNavDashboard,
            btnNavLogOffense,
            btnNavSanctions,
            btnNavSearch,
            btnNavClearance,
            btnNavMaintenance
        }

        For Each btn As Button In navButtons
            If btn Is activeBtn Then
                btn.BackColor = Color.FromArgb(29, 63, 158)
                btn.ForeColor = Color.White
            Else
                btn.BackColor = Color.FromArgb(24, 43, 92)
                btn.ForeColor = Color.FromArgb(226, 232, 240)
            End If
        Next
    End Sub

    ' hides the header of a hosted screen and moves its controls up (no empty gap)
    Private Sub PullHostedControlsUp(uc As UserControl)
        Dim headerCtrl As Control = uc.Controls.Find("panelHeader", True).FirstOrDefault()
        If headerCtrl IsNot Nothing Then
            headerCtrl.Visible = False
        End If

        Const targetTopMargin As Integer = 14
        Dim minCurrentTop As Integer = Integer.MaxValue

        For Each ctrl As Control In uc.Controls
            If ctrl IsNot headerCtrl AndAlso ctrl.Visible Then
                If ctrl.Top < minCurrentTop Then
                    minCurrentTop = ctrl.Top
                End If
            End If
        Next

        If minCurrentTop = Integer.MaxValue OrElse minCurrentTop <= targetTopMargin Then Return

        Dim deltaY As Integer = minCurrentTop - targetTopMargin
        For Each ctrl As Control In uc.Controls
            If ctrl IsNot headerCtrl Then
                ctrl.Top -= deltaY
                If (ctrl.Anchor And AnchorStyles.Bottom) = AnchorStyles.Bottom Then
                    ctrl.Height += deltaY
                End If
            End If
        Next
    End Sub

    ' swaps the current screen inside panelContentHost
    Private Sub ShowUserControl(uc As UserControl, titleText As String, subtitleText As String)
        lblFormTitle.Text = titleText
        lblFormSubtitle.Text = subtitleText
        panelDashboardOverview.Visible = False

        If currentUserControl IsNot Nothing Then
            panelContentHost.Controls.Remove(currentUserControl)
            currentUserControl.Dispose()
            currentUserControl = Nothing
        End If

        uc.Dock = DockStyle.Fill
        currentUserControl = uc
        panelContentHost.Controls.Add(currentUserControl)
        PullHostedControlsUp(currentUserControl)
        currentUserControl.BringToFront()
    End Sub

    ' shows the overview cards and recent records again
    Public Sub RefreshDashboardOverview()
        lblFormTitle.Text = "Disciplinary Dashboard"
        lblFormSubtitle.Text = "Monitor active student offenses, sanction progress, and clearance readiness."

        If currentUserControl IsNot Nothing Then
            panelContentHost.Controls.Remove(currentUserControl)
            currentUserControl.Dispose()
            currentUserControl = Nothing
        End If

        panelDashboardOverview.Visible = True
        panelDashboardOverview.BringToFront()

        Try
            LoadOverviewCounts()
            LoadRecentRecords()
        Catch ex As Exception
            MessageBox.Show("Failed to refresh dashboard data: " & ex.Message, "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' the 4 numbers on top (total logs, pending, cleared, overdue)
    Private Sub LoadOverviewCounts()
        Using conn As SQLiteConnection = GetConnection()
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM offense_logs WHERE record_status = 'Active'", conn)
                lblCountTotalLogs.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
            End Using

            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name IN ('Pending', 'Escalated')", conn)
                lblCountPendingSanctions.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
            End Using

            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name = 'Cleared'", conn)
                lblCountCleared.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
            End Using

            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name = 'Overdue'", conn)
                lblCountOverdueCases.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
            End Using
        End Using
    End Sub

    ' fills the recent records grid (latest 25)
    Private Sub LoadRecentRecords()
        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String = "SELECT o.log_id, s.student_id, " &
                                "TRIM(s.last_name || ', ' || s.first_name || ' ' || COALESCE(s.middle_name, '')) AS student_name, " &
                                "COALESCE(s.section, '') AS section, " &
                                OffenseLabelSql & " AS offense_type, " &
                                "COALESCE(ss.status_name, 'Pending') AS status " &
                                "FROM offense_logs o " &
                                "INNER JOIN students s ON o.student_id = s.student_id " &
                                OffenseJoinsSql & SanctionJoinsSql &
                                " WHERE o.record_status = 'Active' " &
                                "ORDER BY o.log_id DESC LIMIT 25"

            Using adapter As New SQLiteDataAdapter(sql, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                dgvRecentLogs.AutoGenerateColumns = False
                colRecentLogID.DataPropertyName = "log_id"
                colRecentStudentID.DataPropertyName = "student_id"
                colRecentStudentName.DataPropertyName = "student_name"
                colRecentSection.DataPropertyName = "section"
                colRecentOffense.DataPropertyName = "offense_type"
                colRecentStatus.DataPropertyName = "status"

                dgvRecentLogs.DataSource = dt
                StyleStatusCells()
            End Using
        End Using
    End Sub

    ' colors the status text in the grid
    Private Sub StyleStatusCells()
        For Each row As DataGridViewRow In dgvRecentLogs.Rows
            Dim statusText As String = Convert.ToString(row.Cells("colRecentStatus").Value)
            Select Case statusText
                Case "Cleared", "Completed"
                    row.Cells("colRecentStatus").Style.ForeColor = Color.FromArgb(21, 128, 61)
                Case "Pending", "In-progress"
                    row.Cells("colRecentStatus").Style.ForeColor = Color.FromArgb(29, 63, 158)
                Case "Escalated"
                    row.Cells("colRecentStatus").Style.ForeColor = Color.FromArgb(180, 83, 9)
                Case "Overdue"
                    row.Cells("colRecentStatus").Style.ForeColor = Color.FromArgb(185, 28, 28)
            End Select
        Next
    End Sub

    ' gets all active records for the CSV export
    Private Function GetExportRecordsTable() As DataTable
        Dim dt As New DataTable()

        Using conn As SQLiteConnection = GetConnection()
            Dim sql As String = "SELECT s.student_id AS ""Student ID"", " &
                                "TRIM(s.last_name || ', ' || s.first_name || ' ' || COALESCE(s.middle_name, '')) AS ""Student Name"", " &
                                "COALESCE(d.code, '') AS ""Department"", " &
                                "COALESCE(s.section, '') AS ""Section"", " &
                                OffenseLabelSql & " AS ""Offense"", " &
                                "w.description AS ""Warning Level"", " &
                                "strftime('%m/%d/%Y', o.incident_datetime) AS ""Incident Date"", " &
                                "COALESCE(ss.status_name, 'Pending') AS ""Sanction Status"" " &
                                "FROM offense_logs o " &
                                "INNER JOIN students s ON o.student_id = s.student_id " &
                                "INNER JOIN departments d ON s.department_id = d.department_id " &
                                "INNER JOIN warnings w ON o.warning_id = w.warning_id " &
                                OffenseJoinsSql & SanctionJoinsSql &
                                " WHERE o.record_status = 'Active' " &
                                "ORDER BY o.log_id DESC"

            Using adapter As New SQLiteDataAdapter(sql, conn)
                adapter.Fill(dt)
            End Using
        End Using

        Return dt
    End Function

    ' EXPORT: asks where to save, then writes the CSV file
    Private Sub ExportRecordsToCsv()
        Try
            Dim dt As DataTable = GetExportRecordsTable()
            Using sfd As New SaveFileDialog()
                sfd.Filter = "CSV Files (*.csv)|*.csv"
                sfd.FileName = $"QCU_Disciplinary_Records_{DateTime.Now:yyyyMMdd}.csv"

                If sfd.ShowDialog() = DialogResult.OK Then
                    Dim sb As New StringBuilder()
                    Dim headers = dt.Columns.Cast(Of DataColumn)().Select(Function(col) EscapeCsvField(col.ColumnName))
                    sb.AppendLine(String.Join(",", headers))

                    For Each row As DataRow In dt.Rows
                        Dim fields = dt.Columns.Cast(Of DataColumn)().Select(Function(col) EscapeCsvField(Convert.ToString(row(col))))
                        sb.AppendLine(String.Join(",", fields))
                    Next

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8)
                    MessageBox.Show("Records exported successfully with Section column.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to export records: " & ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' puts quotes around a value so commas don't break the CSV
    Private Function EscapeCsvField(value As String) As String
        If value Is Nothing Then value = ""
        Dim escaped As String = value.Replace("""", """""")
        Return $"""{escaped}"""
    End Function

    ' MENU: dashboard overview
    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        SetActiveNavButton(btnNavDashboard)
        RefreshDashboardOverview()
    End Sub

    ' MENU: log offense
    Private Sub btnNavLogOffense_Click(sender As Object, e As EventArgs) Handles btnNavLogOffense.Click
        SetActiveNavButton(btnNavLogOffense)
        ShowUserControl(New UcLogOffense(), "Log Student Offense", "Record student infractions, warning levels, and sanctions.")
    End Sub

    ' MENU: sanction tracker
    Private Sub btnNavSanctions_Click(sender As Object, e As EventArgs) Handles btnNavSanctions.Click
        SetActiveNavButton(btnNavSanctions)
        ShowUserControl(New UcSanctionTracker(), "Active Sanction Monitoring & Reconciliation", "Track active sanctions, update student progress, and manage reconciliation status.")
    End Sub

    ' MENU: search records
    Private Sub btnNavSearch_Click(sender As Object, e As EventArgs) Handles btnNavSearch.Click
        SetActiveNavButton(btnNavSearch)
        ShowUserControl(New UcSearchRecords(), "Search Disciplinary Records", "Search logged student infractions by ID, name, department, offense, or sanction status.")
    End Sub

    ' MENU: clearance generator
    Private Sub btnNavClearance_Click(sender As Object, e As EventArgs) Handles btnNavClearance.Click
        SetActiveNavButton(btnNavClearance)
        ShowUserControl(New UcClearanceGenerator(), "Disciplinary Clearance Generator", "Verify disciplinary clearance eligibility and print the official Clearance Certificate document.")
    End Sub

    ' MENU: maintenance (admin only)
    Private Sub btnNavMaintenance_Click(sender As Object, e As EventArgs) Handles btnNavMaintenance.Click
        If Not Session.IsAdmin Then
            MessageBox.Show("Only the administrator can open Maintenance.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        SetActiveNavButton(btnNavMaintenance)
        ShowUserControl(New UcMaintenance(), "Maintenance", "Add students, update courses, and manage user accounts.")
    End Sub

    ' export button
    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        ExportRecordsToCsv()
    End Sub

    ' LOGOUT: ask first, clear the session, go back to the login screen
    ' (the login form was only hidden, so we show the same one again)
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Are you sure you want to log out?", "Log Out",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        isLoggingOut = True
        Session.EndSession()
        Dim login As LoginForm = Application.OpenForms.OfType(Of LoginForm)().FirstOrDefault()
        If login Is Nothing Then login = New LoginForm()
        login.PrepareForNewLogin()
        login.Show()
        login.Activate()
        Me.Close()
    End Sub

    ' closing the window with X must close the whole app (the login form is only hidden)
    Private Sub MainDashboardForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not isLoggingOut Then Application.Exit()
    End Sub

End Class