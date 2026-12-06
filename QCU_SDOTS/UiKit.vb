' UiKit.vb
' small helpers that build the controls used by the Maintenance screens,
' so every tab looks the same (same colors, same fonts).

Public Module UiKit

    ' ----- colors (same ones the dashboard uses) -----
    Public ReadOnly NavyColor As Color = Color.FromArgb(24, 43, 92)
    Public ReadOnly BlueColor As Color = Color.FromArgb(29, 63, 158)
    Public ReadOnly TextColor As Color = Color.FromArgb(15, 23, 42)
    Public ReadOnly GrayTextColor As Color = Color.FromArgb(100, 116, 139)
    Public ReadOnly PageColor As Color = Color.FromArgb(241, 245, 249)
    Public ReadOnly FieldColor As Color = Color.FromArgb(248, 250, 252)
    Public ReadOnly RedColor As Color = Color.FromArgb(185, 28, 28)
    Public ReadOnly GreenColor As Color = Color.FromArgb(21, 128, 61)

    ' ----- labels -----

    Public Function MakeLabel(text As String, x As Integer, y As Integer) As Label
        Dim lbl As New Label()
        lbl.Text = text
        lbl.AutoSize = True
        lbl.Location = New Point(x, y)
        lbl.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        lbl.ForeColor = Color.FromArgb(51, 65, 85)
        Return lbl
    End Function

    ' bigger title used at the top of a form card
    Public Function MakeTitle(text As String, x As Integer, y As Integer) As Label
        Dim lbl As New Label()
        lbl.Text = text
        lbl.AutoSize = True
        lbl.Location = New Point(x, y)
        lbl.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        lbl.ForeColor = NavyColor
        Return lbl
    End Function

    ' label used to show "saved" / error messages
    Public Function MakeMessageLabel(x As Integer, y As Integer, width As Integer) As Label
        Dim lbl As New Label()
        lbl.AutoSize = False
        lbl.Location = New Point(x, y)
        lbl.Size = New Size(width, 38)
        lbl.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
        lbl.Text = ""
        Return lbl
    End Function

    ' shows a message in the label: green when ok, red when it is an error
    Public Sub ShowMessage(lbl As Label, text As String, isError As Boolean)
        lbl.ForeColor = If(isError, RedColor, GreenColor)
        lbl.Text = text
    End Sub

    ' ----- inputs -----

    Public Function MakeTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Dim box As New TextBox()
        box.Location = New Point(x, y)
        box.Size = New Size(width, 26)
        box.Font = New Font("Segoe UI", 10.0!)
        box.BackColor = FieldColor
        box.ForeColor = TextColor
        box.BorderStyle = BorderStyle.FixedSingle
        Return box
    End Function

    Public Function MakeCombo(x As Integer, y As Integer, width As Integer) As ComboBox
        Dim combo As New ComboBox()
        combo.Location = New Point(x, y)
        combo.Size = New Size(width, 26)
        combo.Font = New Font("Segoe UI", 10.0!)
        combo.DropDownStyle = ComboBoxStyle.DropDownList
        combo.BackColor = FieldColor
        combo.ForeColor = TextColor
        Return combo
    End Function

    Public Function MakeCheckBox(text As String, x As Integer, y As Integer) As CheckBox
        Dim box As New CheckBox()
        box.Text = text
        box.AutoSize = True
        box.Location = New Point(x, y)
        box.Font = New Font("Segoe UI", 9.5!)
        box.ForeColor = TextColor
        Return box
    End Function

    ' isPrimary = True gives the blue button, False gives the light gray one
    Public Function MakeButton(text As String, x As Integer, y As Integer, width As Integer, isPrimary As Boolean) As Button
        Dim btn As New Button()
        btn.Text = text
        btn.Location = New Point(x, y)
        btn.Size = New Size(width, 34)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        If isPrimary Then
            btn.BackColor = BlueColor
            btn.ForeColor = Color.White
        Else
            btn.BackColor = Color.FromArgb(226, 232, 240)
            btn.ForeColor = Color.FromArgb(30, 41, 59)
        End If
        btn.UseVisualStyleBackColor = False
        Return btn
    End Function

    ' ----- grid -----

    Public Function MakeGrid() As DataGridView
        Dim grid As New DataGridView()
        grid.Dock = DockStyle.Fill
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeRows = False
        grid.MultiSelect = False
        grid.RowHeadersVisible = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.BackgroundColor = Color.White
        grid.BorderStyle = BorderStyle.None
        grid.GridColor = Color.FromArgb(226, 232, 240)
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.ColumnHeadersHeight = 36
        grid.RowTemplate.Height = 30

        grid.ColumnHeadersDefaultCellStyle.BackColor = FieldColor
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85)
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = FieldColor
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85)

        grid.DefaultCellStyle.BackColor = Color.White
        grid.DefaultCellStyle.ForeColor = TextColor
        grid.DefaultCellStyle.Font = New Font("Segoe UI", 9.5!)
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255)
        grid.DefaultCellStyle.SelectionForeColor = TextColor
        Return grid
    End Function

    ' sets the header text of a column and hides the ones we don't want to see
    Public Sub SetColumn(grid As DataGridView, columnName As String, headerText As String)
        If grid.Columns.Contains(columnName) Then grid.Columns(columnName).HeaderText = headerText
    End Sub

    Public Sub HideColumn(grid As DataGridView, columnName As String)
        If grid.Columns.Contains(columnName) Then grid.Columns(columnName).Visible = False
    End Sub

End Module
