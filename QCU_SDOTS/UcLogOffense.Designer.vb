<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcLogOffense
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.panelHeader = New System.Windows.Forms.Panel()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.panelStudentCard = New System.Windows.Forms.Panel()
        Me.txtSection = New System.Windows.Forms.TextBox()
        Me.lblSection = New System.Windows.Forms.Label()
        Me.txtDepartment = New System.Windows.Forms.TextBox()
        Me.lblDepartment = New System.Windows.Forms.Label()
        Me.txtMiddleName = New System.Windows.Forms.TextBox()
        Me.lblMiddleName = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.btnFindStudent = New System.Windows.Forms.Button()
        Me.txtStudentID = New System.Windows.Forms.TextBox()
        Me.lblStudentIDReq = New System.Windows.Forms.Label()
        Me.lblStudentID = New System.Windows.Forms.Label()
        Me.lblStudentSectionTitle = New System.Windows.Forms.Label()
        Me.panelOffenseCard = New System.Windows.Forms.Panel()
        Me.btnSaveInfraction = New System.Windows.Forms.Button()
        Me.btnClearForm = New System.Windows.Forms.Button()
        Me.panelProofBox = New System.Windows.Forms.Panel()
        Me.lstAttachments = New System.Windows.Forms.ListBox()
        Me.btnRemoveAttachment = New System.Windows.Forms.Button()
        Me.btnAttachFiles = New System.Windows.Forms.Button()
        Me.lblProofRules = New System.Windows.Forms.Label()
        Me.lblProofTitle = New System.Windows.Forms.Label()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.lblRemarksReq = New System.Windows.Forms.Label()
        Me.lblRemarks = New System.Windows.Forms.Label()
        Me.txtCustomSanction = New System.Windows.Forms.TextBox()
        Me.cboSanction = New System.Windows.Forms.ComboBox()
        Me.lblSanctionReq = New System.Windows.Forms.Label()
        Me.lblSanction = New System.Windows.Forms.Label()
        Me.cboWarningLevel = New System.Windows.Forms.ComboBox()
        Me.lblWarningLevelReq = New System.Windows.Forms.Label()
        Me.lblWarningLevel = New System.Windows.Forms.Label()
        Me.dtpIncidentTime = New System.Windows.Forms.DateTimePicker()
        Me.lblIncidentTimeReq = New System.Windows.Forms.Label()
        Me.lblIncidentTime = New System.Windows.Forms.Label()
        Me.dtpIncidentDate = New System.Windows.Forms.DateTimePicker()
        Me.lblIncidentDateReq = New System.Windows.Forms.Label()
        Me.lblIncidentDate = New System.Windows.Forms.Label()
        Me.txtCustomOffense = New System.Windows.Forms.TextBox()
        Me.cboSpecificOffense = New System.Windows.Forms.ComboBox()
        Me.lblSpecificOffenseReq = New System.Windows.Forms.Label()
        Me.lblSpecificOffense = New System.Windows.Forms.Label()
        Me.cboCategory = New System.Windows.Forms.ComboBox()
        Me.lblCategoryReq = New System.Windows.Forms.Label()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.lblOffenseSectionTitle = New System.Windows.Forms.Label()
        Me.panelHeader.SuspendLayout()
        Me.panelStudentCard.SuspendLayout()
        Me.panelOffenseCard.SuspendLayout()
        Me.panelProofBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelHeader
        '
        Me.panelHeader.BackColor = System.Drawing.Color.White
        Me.panelHeader.Controls.Add(Me.lblSubtitle)
        Me.panelHeader.Controls.Add(Me.lblTitle)
        Me.panelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelHeader.Location = New System.Drawing.Point(0, 0)
        Me.panelHeader.Name = "panelHeader"
        Me.panelHeader.Size = New System.Drawing.Size(1180, 74)
        Me.panelHeader.TabIndex = 0
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(24, 44)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(450, 17)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Verify student ID, select offense & warning rules, and attach proof if available." &
    ""
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(24, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(332, 30)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Record New Student Infraction"
        Me.lblTitle.UseMnemonic = False
        '
        'panelStudentCard
        '
        Me.panelStudentCard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.panelStudentCard.BackColor = System.Drawing.Color.White
        Me.panelStudentCard.Controls.Add(Me.txtSection)
        Me.panelStudentCard.Controls.Add(Me.lblSection)
        Me.panelStudentCard.Controls.Add(Me.txtDepartment)
        Me.panelStudentCard.Controls.Add(Me.lblDepartment)
        Me.panelStudentCard.Controls.Add(Me.txtMiddleName)
        Me.panelStudentCard.Controls.Add(Me.lblMiddleName)
        Me.panelStudentCard.Controls.Add(Me.txtFirstName)
        Me.panelStudentCard.Controls.Add(Me.lblFirstName)
        Me.panelStudentCard.Controls.Add(Me.txtLastName)
        Me.panelStudentCard.Controls.Add(Me.lblLastName)
        Me.panelStudentCard.Controls.Add(Me.btnFindStudent)
        Me.panelStudentCard.Controls.Add(Me.txtStudentID)
        Me.panelStudentCard.Controls.Add(Me.lblStudentIDReq)
        Me.panelStudentCard.Controls.Add(Me.lblStudentID)
        Me.panelStudentCard.Controls.Add(Me.lblStudentSectionTitle)
        Me.panelStudentCard.Location = New System.Drawing.Point(24, 86)
        Me.panelStudentCard.Name = "panelStudentCard"
        Me.panelStudentCard.Size = New System.Drawing.Size(1132, 160)
        Me.panelStudentCard.TabIndex = 1
        '
        'txtSection
        '
        Me.txtSection.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.txtSection.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtSection.Location = New System.Drawing.Point(830, 114)
        Me.txtSection.Name = "txtSection"
        Me.txtSection.ReadOnly = True
        Me.txtSection.Size = New System.Drawing.Size(282, 25)
        Me.txtSection.TabIndex = 14
        '
        'lblSection
        '
        Me.lblSection.AutoSize = True
        Me.lblSection.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblSection.Location = New System.Drawing.Point(830, 92)
        Me.lblSection.Name = "lblSection"
        Me.lblSection.Size = New System.Drawing.Size(53, 17)
        Me.lblSection.TabIndex = 13
        Me.lblSection.Text = "Section"
        '
        'txtDepartment
        '
        Me.txtDepartment.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.txtDepartment.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtDepartment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtDepartment.Location = New System.Drawing.Point(246, 114)
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.ReadOnly = True
        Me.txtDepartment.Size = New System.Drawing.Size(570, 25)
        Me.txtDepartment.TabIndex = 12
        '
        'lblDepartment
        '
        Me.lblDepartment.AutoSize = True
        Me.lblDepartment.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblDepartment.Location = New System.Drawing.Point(246, 92)
        Me.lblDepartment.Name = "lblDepartment"
        Me.lblDepartment.Size = New System.Drawing.Size(149, 17)
        Me.lblDepartment.TabIndex = 11
        Me.lblDepartment.Text = "Department / Program"
        '
        'txtMiddleName
        '
        Me.txtMiddleName.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.txtMiddleName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtMiddleName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtMiddleName.Location = New System.Drawing.Point(830, 57)
        Me.txtMiddleName.Name = "txtMiddleName"
        Me.txtMiddleName.ReadOnly = True
        Me.txtMiddleName.Size = New System.Drawing.Size(282, 25)
        Me.txtMiddleName.TabIndex = 10
        '
        'lblMiddleName
        '
        Me.lblMiddleName.AutoSize = True
        Me.lblMiddleName.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblMiddleName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblMiddleName.Location = New System.Drawing.Point(830, 36)
        Me.lblMiddleName.Name = "lblMiddleName"
        Me.lblMiddleName.Size = New System.Drawing.Size(91, 17)
        Me.lblMiddleName.TabIndex = 9
        Me.lblMiddleName.Text = "Middle Name"
        '
        'txtFirstName
        '
        Me.txtFirstName.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.txtFirstName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtFirstName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtFirstName.Location = New System.Drawing.Point(534, 57)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.ReadOnly = True
        Me.txtFirstName.Size = New System.Drawing.Size(282, 25)
        Me.txtFirstName.TabIndex = 8
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblFirstName.Location = New System.Drawing.Point(534, 36)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(75, 17)
        Me.lblFirstName.TabIndex = 7
        Me.lblFirstName.Text = "First Name"
        '
        'txtLastName
        '
        Me.txtLastName.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.txtLastName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtLastName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.txtLastName.Location = New System.Drawing.Point(246, 57)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.ReadOnly = True
        Me.txtLastName.Size = New System.Drawing.Size(274, 25)
        Me.txtLastName.TabIndex = 6
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblLastName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblLastName.Location = New System.Drawing.Point(246, 36)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(73, 17)
        Me.lblLastName.TabIndex = 5
        Me.lblLastName.Text = "Last Name"
        '
        'btnFindStudent
        '
        Me.btnFindStudent.BackColor = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnFindStudent.FlatAppearance.BorderSize = 0
        Me.btnFindStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFindStudent.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnFindStudent.ForeColor = System.Drawing.Color.White
        Me.btnFindStudent.Location = New System.Drawing.Point(154, 55)
        Me.btnFindStudent.Name = "btnFindStudent"
        Me.btnFindStudent.Size = New System.Drawing.Size(78, 29)
        Me.btnFindStudent.TabIndex = 4
        Me.btnFindStudent.Text = "Find"
        Me.btnFindStudent.UseVisualStyleBackColor = False
        '
        'txtStudentID
        '
        Me.txtStudentID.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtStudentID.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtStudentID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.txtStudentID.Location = New System.Drawing.Point(18, 57)
        Me.txtStudentID.MaxLength = 7
        Me.txtStudentID.Name = "txtStudentID"
        Me.txtStudentID.Size = New System.Drawing.Size(128, 25)
        Me.txtStudentID.TabIndex = 3
        '
        'lblStudentIDReq
        '
        Me.lblStudentIDReq.AutoSize = True
        Me.lblStudentIDReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentIDReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblStudentIDReq.Location = New System.Drawing.Point(94, 36)
        Me.lblStudentIDReq.Name = "lblStudentIDReq"
        Me.lblStudentIDReq.Size = New System.Drawing.Size(14, 17)
        Me.lblStudentIDReq.TabIndex = 2
        Me.lblStudentIDReq.Text = "*"
        '
        'lblStudentID
        '
        Me.lblStudentID.AutoSize = True
        Me.lblStudentID.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblStudentID.Location = New System.Drawing.Point(18, 36)
        Me.lblStudentID.Name = "lblStudentID"
        Me.lblStudentID.Size = New System.Drawing.Size(74, 17)
        Me.lblStudentID.TabIndex = 1
        Me.lblStudentID.Text = "Student ID"
        '
        'lblStudentSectionTitle
        '
        Me.lblStudentSectionTitle.AutoSize = True
        Me.lblStudentSectionTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentSectionTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblStudentSectionTitle.Location = New System.Drawing.Point(18, 10)
        Me.lblStudentSectionTitle.Name = "lblStudentSectionTitle"
        Me.lblStudentSectionTitle.Size = New System.Drawing.Size(143, 19)
        Me.lblStudentSectionTitle.TabIndex = 0
        Me.lblStudentSectionTitle.Text = "Student Information"
        '
        'panelOffenseCard
        '
        Me.panelOffenseCard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.panelOffenseCard.BackColor = System.Drawing.Color.White
        Me.panelOffenseCard.Controls.Add(Me.btnSaveInfraction)
        Me.panelOffenseCard.Controls.Add(Me.btnClearForm)
        Me.panelOffenseCard.Controls.Add(Me.panelProofBox)
        Me.panelOffenseCard.Controls.Add(Me.txtRemarks)
        Me.panelOffenseCard.Controls.Add(Me.lblRemarksReq)
        Me.panelOffenseCard.Controls.Add(Me.lblRemarks)
        Me.panelOffenseCard.Controls.Add(Me.txtCustomSanction)
        Me.panelOffenseCard.Controls.Add(Me.cboSanction)
        Me.panelOffenseCard.Controls.Add(Me.lblSanctionReq)
        Me.panelOffenseCard.Controls.Add(Me.lblSanction)
        Me.panelOffenseCard.Controls.Add(Me.cboWarningLevel)
        Me.panelOffenseCard.Controls.Add(Me.lblWarningLevelReq)
        Me.panelOffenseCard.Controls.Add(Me.lblWarningLevel)
        Me.panelOffenseCard.Controls.Add(Me.dtpIncidentTime)
        Me.panelOffenseCard.Controls.Add(Me.lblIncidentTimeReq)
        Me.panelOffenseCard.Controls.Add(Me.lblIncidentTime)
        Me.panelOffenseCard.Controls.Add(Me.dtpIncidentDate)
        Me.panelOffenseCard.Controls.Add(Me.lblIncidentDateReq)
        Me.panelOffenseCard.Controls.Add(Me.lblIncidentDate)
        Me.panelOffenseCard.Controls.Add(Me.txtCustomOffense)
        Me.panelOffenseCard.Controls.Add(Me.cboSpecificOffense)
        Me.panelOffenseCard.Controls.Add(Me.lblSpecificOffenseReq)
        Me.panelOffenseCard.Controls.Add(Me.lblSpecificOffense)
        Me.panelOffenseCard.Controls.Add(Me.cboCategory)
        Me.panelOffenseCard.Controls.Add(Me.lblCategoryReq)
        Me.panelOffenseCard.Controls.Add(Me.lblCategory)
        Me.panelOffenseCard.Controls.Add(Me.lblOffenseSectionTitle)
        Me.panelOffenseCard.Location = New System.Drawing.Point(24, 258)
        Me.panelOffenseCard.Name = "panelOffenseCard"
        Me.panelOffenseCard.Size = New System.Drawing.Size(1132, 494)
        Me.panelOffenseCard.TabIndex = 2
        '
        'btnSaveInfraction
        '
        Me.btnSaveInfraction.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSaveInfraction.BackColor = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnSaveInfraction.FlatAppearance.BorderSize = 0
        Me.btnSaveInfraction.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveInfraction.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSaveInfraction.ForeColor = System.Drawing.Color.White
        Me.btnSaveInfraction.Location = New System.Drawing.Point(964, 439)
        Me.btnSaveInfraction.Name = "btnSaveInfraction"
        Me.btnSaveInfraction.Size = New System.Drawing.Size(148, 38)
        Me.btnSaveInfraction.TabIndex = 26
        Me.btnSaveInfraction.Text = "Save Infraction"
        Me.btnSaveInfraction.UseVisualStyleBackColor = False
        '
        'btnClearForm
        '
        Me.btnClearForm.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClearForm.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnClearForm.FlatAppearance.BorderSize = 0
        Me.btnClearForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearForm.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnClearForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.btnClearForm.Location = New System.Drawing.Point(824, 439)
        Me.btnClearForm.Name = "btnClearForm"
        Me.btnClearForm.Size = New System.Drawing.Size(132, 38)
        Me.btnClearForm.TabIndex = 25
        Me.btnClearForm.Text = "Clear Form"
        Me.btnClearForm.UseVisualStyleBackColor = False
        '
        'panelProofBox
        '
        Me.panelProofBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.panelProofBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.panelProofBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.panelProofBox.Controls.Add(Me.lstAttachments)
        Me.panelProofBox.Controls.Add(Me.btnRemoveAttachment)
        Me.panelProofBox.Controls.Add(Me.btnAttachFiles)
        Me.panelProofBox.Controls.Add(Me.lblProofRules)
        Me.panelProofBox.Controls.Add(Me.lblProofTitle)
        Me.panelProofBox.Location = New System.Drawing.Point(780, 181)
        Me.panelProofBox.Name = "panelProofBox"
        Me.panelProofBox.Size = New System.Drawing.Size(332, 246)
        Me.panelProofBox.TabIndex = 24
        '
        'lstAttachments
        '
        Me.lstAttachments.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstAttachments.BackColor = System.Drawing.Color.White
        Me.lstAttachments.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lstAttachments.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lstAttachments.FormattingEnabled = True
        Me.lstAttachments.ItemHeight = 17
        Me.lstAttachments.Location = New System.Drawing.Point(12, 108)
        Me.lstAttachments.Name = "lstAttachments"
        Me.lstAttachments.Size = New System.Drawing.Size(306, 123)
        Me.lstAttachments.TabIndex = 4
        '
        'btnRemoveAttachment
        '
        Me.btnRemoveAttachment.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnRemoveAttachment.FlatAppearance.BorderSize = 0
        Me.btnRemoveAttachment.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRemoveAttachment.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnRemoveAttachment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.btnRemoveAttachment.Location = New System.Drawing.Point(144, 70)
        Me.btnRemoveAttachment.Name = "btnRemoveAttachment"
        Me.btnRemoveAttachment.Size = New System.Drawing.Size(102, 30)
        Me.btnRemoveAttachment.TabIndex = 3
        Me.btnRemoveAttachment.Text = "Remove"
        Me.btnRemoveAttachment.UseVisualStyleBackColor = False
        '
        'btnAttachFiles
        '
        Me.btnAttachFiles.BackColor = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnAttachFiles.FlatAppearance.BorderSize = 0
        Me.btnAttachFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAttachFiles.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnAttachFiles.ForeColor = System.Drawing.Color.White
        Me.btnAttachFiles.Location = New System.Drawing.Point(12, 70)
        Me.btnAttachFiles.Name = "btnAttachFiles"
        Me.btnAttachFiles.Size = New System.Drawing.Size(124, 30)
        Me.btnAttachFiles.TabIndex = 2
        Me.btnAttachFiles.Text = "Attach Files"
        Me.btnAttachFiles.UseVisualStyleBackColor = False
        '
        'lblProofRules
        '
        Me.lblProofRules.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblProofRules.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(139, Byte), Integer))
        Me.lblProofRules.Location = New System.Drawing.Point(12, 28)
        Me.lblProofRules.Name = "lblProofRules"
        Me.lblProofRules.Size = New System.Drawing.Size(306, 36)
        Me.lblProofRules.TabIndex = 1
        Me.lblProofRules.Text = "Attach if available: Images (.jpg,.png,.gif,.bmp) or Docs (.pdf,.doc,.docx), max " &
    "5 MB."
        '
        'lblProofTitle
        '
        Me.lblProofTitle.AutoSize = True
        Me.lblProofTitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblProofTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblProofTitle.Location = New System.Drawing.Point(12, 8)
        Me.lblProofTitle.Name = "lblProofTitle"
        Me.lblProofTitle.Size = New System.Drawing.Size(205, 17)
        Me.lblProofTitle.TabIndex = 0
        Me.lblProofTitle.Text = "Evidence / Proof (Optional, 1-3)"
        '
        'txtRemarks
        '
        Me.txtRemarks.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtRemarks.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtRemarks.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRemarks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.txtRemarks.Location = New System.Drawing.Point(18, 181)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(750, 246)
        Me.txtRemarks.TabIndex = 23
        '
        'lblRemarksReq
        '
        Me.lblRemarksReq.AutoSize = True
        Me.lblRemarksReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblRemarksReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblRemarksReq.Location = New System.Drawing.Point(204, 160)
        Me.lblRemarksReq.Name = "lblRemarksReq"
        Me.lblRemarksReq.Size = New System.Drawing.Size(14, 17)
        Me.lblRemarksReq.TabIndex = 22
        Me.lblRemarksReq.Text = "*"
        '
        'lblRemarks
        '
        Me.lblRemarks.AutoSize = True
        Me.lblRemarks.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblRemarks.Location = New System.Drawing.Point(18, 160)
        Me.lblRemarks.Name = "lblRemarks"
        Me.lblRemarks.Size = New System.Drawing.Size(185, 17)
        Me.lblRemarks.TabIndex = 21
        Me.lblRemarks.Text = "Incident Narrative / Remarks"
        '
        'txtCustomSanction
        '
        Me.txtCustomSanction.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtCustomSanction.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCustomSanction.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.txtCustomSanction.Location = New System.Drawing.Point(584, 121)
        Me.txtCustomSanction.Name = "txtCustomSanction"
        Me.txtCustomSanction.Size = New System.Drawing.Size(184, 24)
        Me.txtCustomSanction.TabIndex = 20
        Me.txtCustomSanction.Visible = False
        '
        'cboSanction
        '
        Me.cboSanction.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cboSanction.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboSanction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSanction.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboSanction.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboSanction.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cboSanction.FormattingEnabled = True
        Me.cboSanction.ItemHeight = 28
        Me.cboSanction.Location = New System.Drawing.Point(202, 119)
        Me.cboSanction.Name = "cboSanction"
        Me.cboSanction.Size = New System.Drawing.Size(372, 34)
        Me.cboSanction.TabIndex = 19
        '
        'lblSanctionReq
        '
        Me.lblSanctionReq.AutoSize = True
        Me.lblSanctionReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSanctionReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblSanctionReq.Location = New System.Drawing.Point(402, 98)
        Me.lblSanctionReq.Name = "lblSanctionReq"
        Me.lblSanctionReq.Size = New System.Drawing.Size(14, 17)
        Me.lblSanctionReq.TabIndex = 18
        Me.lblSanctionReq.Text = "*"
        '
        'lblSanction
        '
        Me.lblSanction.AutoSize = True
        Me.lblSanction.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSanction.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblSanction.Location = New System.Drawing.Point(202, 98)
        Me.lblSanction.Name = "lblSanction"
        Me.lblSanction.Size = New System.Drawing.Size(210, 17)
        Me.lblSanction.TabIndex = 17
        Me.lblSanction.Text = "Recommended Sanction / Action"
        '
        'cboWarningLevel
        '
        Me.cboWarningLevel.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cboWarningLevel.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboWarningLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboWarningLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboWarningLevel.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboWarningLevel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cboWarningLevel.FormattingEnabled = True
        Me.cboWarningLevel.ItemHeight = 28
        Me.cboWarningLevel.Location = New System.Drawing.Point(18, 119)
        Me.cboWarningLevel.Name = "cboWarningLevel"
        Me.cboWarningLevel.Size = New System.Drawing.Size(172, 34)
        Me.cboWarningLevel.TabIndex = 16
        '
        'lblWarningLevelReq
        '
        Me.lblWarningLevelReq.AutoSize = True
        Me.lblWarningLevelReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblWarningLevelReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblWarningLevelReq.Location = New System.Drawing.Point(116, 98)
        Me.lblWarningLevelReq.Name = "lblWarningLevelReq"
        Me.lblWarningLevelReq.Size = New System.Drawing.Size(14, 17)
        Me.lblWarningLevelReq.TabIndex = 15
        Me.lblWarningLevelReq.Text = "*"
        '
        'lblWarningLevel
        '
        Me.lblWarningLevel.AutoSize = True
        Me.lblWarningLevel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblWarningLevel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblWarningLevel.Location = New System.Drawing.Point(18, 98)
        Me.lblWarningLevel.Name = "lblWarningLevel"
        Me.lblWarningLevel.Size = New System.Drawing.Size(96, 17)
        Me.lblWarningLevel.TabIndex = 14
        Me.lblWarningLevel.Text = "Warning Level"
        '
        'dtpIncidentTime
        '
        Me.dtpIncidentTime.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.dtpIncidentTime.CalendarForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.dtpIncidentTime.CalendarMonthBackground = System.Drawing.Color.White
        Me.dtpIncidentTime.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.dtpIncidentTime.CalendarTitleForeColor = System.Drawing.Color.White
        Me.dtpIncidentTime.CustomFormat = "hh:mm tt"
        Me.dtpIncidentTime.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpIncidentTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.dtpIncidentTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpIncidentTime.Location = New System.Drawing.Point(954, 57)
        Me.dtpIncidentTime.Name = "dtpIncidentTime"
        Me.dtpIncidentTime.ShowUpDown = True
        Me.dtpIncidentTime.Size = New System.Drawing.Size(158, 24)
        Me.dtpIncidentTime.TabIndex = 13
        '
        'lblIncidentTimeReq
        '
        Me.lblIncidentTimeReq.AutoSize = True
        Me.lblIncidentTimeReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblIncidentTimeReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblIncidentTimeReq.Location = New System.Drawing.Point(1060, 36)
        Me.lblIncidentTimeReq.Name = "lblIncidentTimeReq"
        Me.lblIncidentTimeReq.Size = New System.Drawing.Size(14, 17)
        Me.lblIncidentTimeReq.TabIndex = 12
        Me.lblIncidentTimeReq.Text = "*"
        '
        'lblIncidentTime
        '
        Me.lblIncidentTime.AutoSize = True
        Me.lblIncidentTime.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblIncidentTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblIncidentTime.Location = New System.Drawing.Point(954, 36)
        Me.lblIncidentTime.Name = "lblIncidentTime"
        Me.lblIncidentTime.Size = New System.Drawing.Size(110, 17)
        Me.lblIncidentTime.TabIndex = 11
        Me.lblIncidentTime.Text = "Time of Incident"
        '
        'dtpIncidentDate
        '
        Me.dtpIncidentDate.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.dtpIncidentDate.CalendarForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.dtpIncidentDate.CalendarMonthBackground = System.Drawing.Color.White
        Me.dtpIncidentDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(63, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.dtpIncidentDate.CalendarTitleForeColor = System.Drawing.Color.White
        Me.dtpIncidentDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(CType(CType(148, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dtpIncidentDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpIncidentDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.dtpIncidentDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpIncidentDate.Location = New System.Drawing.Point(780, 57)
        Me.dtpIncidentDate.Name = "dtpIncidentDate"
        Me.dtpIncidentDate.Size = New System.Drawing.Size(162, 24)
        Me.dtpIncidentDate.TabIndex = 10
        '
        'lblIncidentDateReq
        '
        Me.lblIncidentDateReq.AutoSize = True
        Me.lblIncidentDateReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblIncidentDateReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblIncidentDateReq.Location = New System.Drawing.Point(890, 36)
        Me.lblIncidentDateReq.Name = "lblIncidentDateReq"
        Me.lblIncidentDateReq.Size = New System.Drawing.Size(14, 17)
        Me.lblIncidentDateReq.TabIndex = 9
        Me.lblIncidentDateReq.Text = "*"
        '
        'lblIncidentDate
        '
        Me.lblIncidentDate.AutoSize = True
        Me.lblIncidentDate.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblIncidentDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblIncidentDate.Location = New System.Drawing.Point(780, 36)
        Me.lblIncidentDate.Name = "lblIncidentDate"
        Me.lblIncidentDate.Size = New System.Drawing.Size(108, 17)
        Me.lblIncidentDate.TabIndex = 8
        Me.lblIncidentDate.Text = "Date of Incident"
        '
        'txtCustomOffense
        '
        Me.txtCustomOffense.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.txtCustomOffense.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCustomOffense.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.txtCustomOffense.Location = New System.Drawing.Point(584, 59)
        Me.txtCustomOffense.Name = "txtCustomOffense"
        Me.txtCustomOffense.Size = New System.Drawing.Size(184, 24)
        Me.txtCustomOffense.TabIndex = 7
        Me.txtCustomOffense.Visible = False
        '
        'cboSpecificOffense
        '
        Me.cboSpecificOffense.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cboSpecificOffense.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboSpecificOffense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSpecificOffense.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboSpecificOffense.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboSpecificOffense.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cboSpecificOffense.FormattingEnabled = True
        Me.cboSpecificOffense.ItemHeight = 28
        Me.cboSpecificOffense.Location = New System.Drawing.Point(202, 57)
        Me.cboSpecificOffense.Name = "cboSpecificOffense"
        Me.cboSpecificOffense.Size = New System.Drawing.Size(372, 34)
        Me.cboSpecificOffense.TabIndex = 6
        '
        'lblSpecificOffenseReq
        '
        Me.lblSpecificOffenseReq.AutoSize = True
        Me.lblSpecificOffenseReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSpecificOffenseReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblSpecificOffenseReq.Location = New System.Drawing.Point(310, 36)
        Me.lblSpecificOffenseReq.Name = "lblSpecificOffenseReq"
        Me.lblSpecificOffenseReq.Size = New System.Drawing.Size(14, 17)
        Me.lblSpecificOffenseReq.TabIndex = 5
        Me.lblSpecificOffenseReq.Text = "*"
        '
        'lblSpecificOffense
        '
        Me.lblSpecificOffense.AutoSize = True
        Me.lblSpecificOffense.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSpecificOffense.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblSpecificOffense.Location = New System.Drawing.Point(202, 36)
        Me.lblSpecificOffense.Name = "lblSpecificOffense"
        Me.lblSpecificOffense.Size = New System.Drawing.Size(107, 17)
        Me.lblSpecificOffense.TabIndex = 4
        Me.lblSpecificOffense.Text = "Specific Offense"
        '
        'cboCategory
        '
        Me.cboCategory.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cboCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboCategory.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.cboCategory.FormattingEnabled = True
        Me.cboCategory.ItemHeight = 28
        Me.cboCategory.Location = New System.Drawing.Point(18, 57)
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.Size = New System.Drawing.Size(172, 34)
        Me.cboCategory.TabIndex = 3
        '
        'lblCategoryReq
        '
        Me.lblCategoryReq.AutoSize = True
        Me.lblCategoryReq.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCategoryReq.ForeColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblCategoryReq.Location = New System.Drawing.Point(139, 36)
        Me.lblCategoryReq.Name = "lblCategoryReq"
        Me.lblCategoryReq.Size = New System.Drawing.Size(14, 17)
        Me.lblCategoryReq.TabIndex = 2
        Me.lblCategoryReq.Text = "*"
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblCategory.Location = New System.Drawing.Point(18, 36)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(116, 17)
        Me.lblCategory.TabIndex = 1
        Me.lblCategory.Text = "Offense Category"
        '
        'lblOffenseSectionTitle
        '
        Me.lblOffenseSectionTitle.AutoSize = True
        Me.lblOffenseSectionTitle.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblOffenseSectionTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblOffenseSectionTitle.Location = New System.Drawing.Point(18, 10)
        Me.lblOffenseSectionTitle.Name = "lblOffenseSectionTitle"
        Me.lblOffenseSectionTitle.Size = New System.Drawing.Size(109, 19)
        Me.lblOffenseSectionTitle.TabIndex = 0
        Me.lblOffenseSectionTitle.Text = "Offense Details"
        '
        'UcLogOffense
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.Controls.Add(Me.panelOffenseCard)
        Me.Controls.Add(Me.panelStudentCard)
        Me.Controls.Add(Me.panelHeader)
        Me.Name = "UcLogOffense"
        Me.Size = New System.Drawing.Size(1180, 768)
        Me.panelHeader.ResumeLayout(False)
        Me.panelHeader.PerformLayout()
        Me.panelStudentCard.ResumeLayout(False)
        Me.panelStudentCard.PerformLayout()
        Me.panelOffenseCard.ResumeLayout(False)
        Me.panelOffenseCard.PerformLayout()
        Me.panelProofBox.ResumeLayout(False)
        Me.panelProofBox.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelHeader As Panel
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents panelStudentCard As Panel
    Friend WithEvents txtSection As TextBox
    Friend WithEvents lblSection As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents lblDepartment As Label
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents lblMiddleName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents btnFindStudent As Button
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents lblStudentIDReq As Label
    Friend WithEvents lblStudentID As Label
    Friend WithEvents lblStudentSectionTitle As Label
    Friend WithEvents panelOffenseCard As Panel
    Friend WithEvents btnSaveInfraction As Button
    Friend WithEvents btnClearForm As Button
    Friend WithEvents panelProofBox As Panel
    Friend WithEvents lstAttachments As ListBox
    Friend WithEvents btnRemoveAttachment As Button
    Friend WithEvents btnAttachFiles As Button
    Friend WithEvents lblProofRules As Label
    Friend WithEvents lblProofTitle As Label
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents lblRemarksReq As Label
    Friend WithEvents lblRemarks As Label
    Friend WithEvents txtCustomSanction As TextBox
    Friend WithEvents cboSanction As ComboBox
    Friend WithEvents lblSanctionReq As Label
    Friend WithEvents lblSanction As Label
    Friend WithEvents cboWarningLevel As ComboBox
    Friend WithEvents lblWarningLevelReq As Label
    Friend WithEvents lblWarningLevel As Label
    Friend WithEvents dtpIncidentTime As DateTimePicker
    Friend WithEvents lblIncidentTimeReq As Label
    Friend WithEvents lblIncidentTime As Label
    Friend WithEvents dtpIncidentDate As DateTimePicker
    Friend WithEvents lblIncidentDateReq As Label
    Friend WithEvents lblIncidentDate As Label
    Friend WithEvents txtCustomOffense As TextBox
    Friend WithEvents cboSpecificOffense As ComboBox
    Friend WithEvents lblSpecificOffenseReq As Label
    Friend WithEvents lblSpecificOffense As Label
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents lblCategoryReq As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents lblOffenseSectionTitle As Label
End Class