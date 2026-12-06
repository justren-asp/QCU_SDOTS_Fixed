' UcSanctionTracker.vb
' Sanction Tracker screen. the grid lists every sanction,
' click a row to update its status / service hours / remarks on the right side.

Imports System.Drawing
Imports System.Data.SQLite

Public Class UcSanctionTracker

    Private selectedSanctionId As Integer = 0
    Private selectedLogId As Integer = 0
    Private isUpdatingCheckboxes As Boolean = False

    ' runs when the screen opens
    Private Sub UcSanctionTracker_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitle.UseMnemonic = False
        ConfigureGridAppearance()
        SetServiceHoursVisible(False)
        RefreshSanctionTracker()
    End Sub

    ' colors and fonts of the grid
    Private Sub ConfigureGridAppearance()
        dgvSanctions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        dgvSanctions.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85)
        dgvSanctions.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        dgvSanctions.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252)
        dgvSanctions.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85)

        dgvSanctions.DefaultCellStyle.BackColor = Color.White
        dgvSanctions.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42)
        dgvSanctions.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular)
        dgvSanctions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255)
        dgvSanctions.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42)
    End Sub

    ' shows the service hours box only for community service sanctions
    Private Sub SetServiceHoursVisible(isVisible As Boolean)
        lblServiceHours.Visible = isVisible
        numServiceHours.Visible = isVisible
        If Not isVisible Then
            numServiceHours.Value = 0
        End If
    End Sub

    ' true if the sanction text says community service
    Private Function IsCommunityServiceSanction(sanctionText As String) As Boolean
        If String.IsNullOrWhiteSpace(sanctionText) Then Return False
        Return sanctionText.IndexOf("community service", System.StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    ' reloads the counts and the grid
    Public Sub RefreshSanctionTracker()
        LoadSummaryCounts()
        LoadSanctionLedger()
    End Sub

    ' the numbers on top (pending, in progress, etc.)
    Private Sub LoadSummaryCounts()
        Try
            Using conn As SQLiteConnection = GetConnection()
                ' In-progress (Pending)
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name = 'Pending'", conn)
                    lblCountInProgress.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
                End Using

                ' Escalated board
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name IN ('Escalated', 'Overdue')", conn)
                    lblCountEscalated.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
                End Using

                ' Completed / closed (Cleared)
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name = 'Cleared'", conn)
                    lblCountCompleted.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
                End Using

                ' Overdue deadline
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM sanctions sn INNER JOIN offense_logs o ON sn.log_id = o.log_id INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id WHERE o.record_status = 'Active' AND ss.status_name = 'Overdue'", conn)
                    lblCountOverdue.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load sanction summary counts: " & ex.Message, "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' fills the grid with all sanctions
    Private Sub LoadSanctionLedger()
        Try
            Using conn As SQLiteConnection = GetConnection()
                Dim sql As String = "SELECT sn.sanction_id, o.log_id, s.student_id, " &
                                     "TRIM(s.last_name || ', ' || s.first_name || ' ' || COALESCE(s.middle_name, '')) AS student_name, " &
                                     "COALESCE(sn.custom_sanction, ws.description, '') AS sanction_type, " &
                                     "COALESCE(sn.completed_hours, 0) || '/' || COALESCE(sn.required_hours, 0) || ' Hrs' AS progress_metrics, " &
                                     "sn.deadline_date AS deadline_date, " &
                                     "ss.badge_label AS status_badge, " &
                                     "ss.status_name AS raw_status, " &
                                     "COALESCE(sn.officer_remarks, o.remarks, '') AS officer_remarks " &
                                     "FROM sanctions sn " &
                                     "INNER JOIN offense_logs o ON sn.log_id = o.log_id " &
                                     "INNER JOIN students s ON o.student_id = s.student_id " &
                                     "INNER JOIN sanction_statuses ss ON sn.status_id = ss.status_id " &
                                     "LEFT JOIN warning_specific ws ON sn.warning_specific_id = ws.warning_specific_id " &
                                     "WHERE o.record_status = 'Active' " &
                                     "ORDER BY sn.sanction_id DESC"

                Using adapter As New SQLiteDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    dgvSanctions.AutoGenerateColumns = False
                    colSanctionID.DataPropertyName = "sanction_id"
                    colStudentID.DataPropertyName = "student_id"
                    colStudentName.DataPropertyName = "student_name"
                    colSanctionAssigned.DataPropertyName = "sanction_type"
                    colProgressMetrics.DataPropertyName = "progress_metrics"
                    colDeadline.DataPropertyName = "deadline_date"
                    colStatusBadge.DataPropertyName = "status_badge"

                    dgvSanctions.DataSource = dt
                    StyleSanctionRows()

                    If dgvSanctions.Rows.Count > 0 Then
                        PopulateUpdatePanelFromRow(dgvSanctions.Rows(0))
                    Else
                        selectedSanctionId = 0
                        selectedLogId = 0
                        txtSelectedStudentID.Clear()
                        txtOfficerRemarks.Clear()
                        SetServiceHoursVisible(False)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load sanction ledger: " & ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' colors the status text
    Private Sub StyleSanctionRows()
        For Each row As DataGridViewRow In dgvSanctions.Rows
            Dim badgeText As String = Convert.ToString(row.Cells("colStatusBadge").Value)
            Select Case badgeText
                Case "Completed", "Cleared"
                    row.Cells("colStatusBadge").Style.ForeColor = Color.FromArgb(21, 128, 61)
                Case "In-progress", "Pending"
                    row.Cells("colStatusBadge").Style.ForeColor = Color.FromArgb(29, 63, 158)
                Case "Escalated"
                    row.Cells("colStatusBadge").Style.ForeColor = Color.FromArgb(180, 83, 9)
                Case "Overdue"
                    row.Cells("colStatusBadge").Style.ForeColor = Color.FromArgb(185, 28, 28)
            End Select
        Next
    End Sub

    ' a row was clicked
    Private Sub dgvSanctions_SelectionChanged(sender As Object, e As EventArgs) Handles dgvSanctions.SelectionChanged
        If dgvSanctions.CurrentRow IsNot Nothing Then
            PopulateUpdatePanelFromRow(dgvSanctions.CurrentRow)
        End If
    End Sub

    ' puts the clicked row's info in the update panel
    Private Sub PopulateUpdatePanelFromRow(row As DataGridViewRow)
        If row Is Nothing OrElse row.DataBoundItem Is Nothing Then Return
        Dim drv As DataRowView = TryCast(row.DataBoundItem, DataRowView)
        If drv Is Nothing Then Return

        selectedSanctionId = Convert.ToInt32(drv("sanction_id"))
        selectedLogId = Convert.ToInt32(drv("log_id"))

        txtSelectedStudentID.Text = Convert.ToString(drv("student_id"))
        txtOfficerRemarks.Text = Convert.ToString(drv("officer_remarks"))

        Dim sanctionTypeText As String = Convert.ToString(drv("sanction_type"))
        SetServiceHoursVisible(IsCommunityServiceSanction(sanctionTypeText))

        Dim rawStatus As String = Convert.ToString(drv("raw_status"))

        isUpdatingCheckboxes = True
        chkInProgress.Checked = (rawStatus = "Pending")
        chkCompletedClosed.Checked = (rawStatus = "Cleared")
        chkEscalatedBoard.Checked = (rawStatus = "Escalated" OrElse rawStatus = "Overdue")
        isUpdatingCheckboxes = False
    End Sub

    ' only one status checkbox can be ticked at a time
    Private Sub StatusCheckbox_CheckedChanged(sender As Object, e As EventArgs) _
        Handles chkInProgress.CheckedChanged, chkCompletedClosed.CheckedChanged, chkEscalatedBoard.CheckedChanged

        If isUpdatingCheckboxes Then Return
        Dim clicked As CheckBox = TryCast(sender, CheckBox)
        If clicked Is Nothing OrElse Not clicked.Checked Then Return

        isUpdatingCheckboxes = True
        If clicked IsNot chkInProgress Then chkInProgress.Checked = False
        If clicked IsNot chkCompletedClosed Then chkCompletedClosed.Checked = False
        If clicked IsNot chkEscalatedBoard Then chkEscalatedBoard.Checked = False
        isUpdatingCheckboxes = False
    End Sub

    ' APPLY UPDATE: saves the new status / hours / remarks
    Private Sub btnApplyUpdate_Click(sender As Object, e As EventArgs) Handles btnApplyUpdate.Click
        If selectedSanctionId <= 0 Then
            MessageBox.Show("Please select a student sanction record from the ledger first.")
            Return
        End If

        Dim newStatus As String = "Pending"
        If chkCompletedClosed.Checked Then
            newStatus = "Cleared"
        ElseIf chkEscalatedBoard.Checked Then
            newStatus = "Escalated"
        ElseIf chkInProgress.Checked Then
            newStatus = "Pending"
        End If

        Dim addedHours As Integer = If(numServiceHours.Visible, CInt(numServiceHours.Value), 0)
        Dim remarksText As String = txtOfficerRemarks.Text.Trim()

        Try
            Using conn As SQLiteConnection = GetConnection()
                Dim sql As String = "UPDATE sanctions " &
                                     "SET completed_hours = COALESCE(completed_hours, 0) + @hrs, " &
                                     "    status_id = (SELECT status_id FROM sanction_statuses WHERE status_name = @status), " &
                                     "    officer_remarks = @remarks " &
                                     "WHERE sanction_id = @sid"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@hrs", addedHours)
                    cmd.Parameters.AddWithValue("@status", newStatus)
                    cmd.Parameters.AddWithValue("@remarks", remarksText)
                    cmd.Parameters.AddWithValue("@sid", selectedSanctionId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Sanction progress updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RefreshSanctionTracker()
        Catch ex As Exception
            MessageBox.Show("Failed to update sanction progress: " & ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class