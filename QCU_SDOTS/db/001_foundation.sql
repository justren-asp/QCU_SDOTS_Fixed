-- Schema version 1, translated from qcu_sdots_db.sql.
-- The users table starts empty pending an account-provisioning plan.

CREATE TABLE clearance_purposes (
    purpose_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    purpose_name TEXT COLLATE NOCASE NOT NULL CHECK (length(purpose_name) <= 100),
    is_active INTEGER NOT NULL DEFAULT 1
);


CREATE TABLE departments (
    department_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    code TEXT COLLATE NOCASE NOT NULL CHECK (length(code) <= 20),
    name TEXT COLLATE NOCASE NOT NULL CHECK (length(name) <= 120),
    is_active INTEGER NOT NULL DEFAULT 1
);

CREATE UNIQUE INDEX uk_dept_code ON departments (code);

CREATE TABLE offense_attachments (
    attachment_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    log_id INTEGER NOT NULL,
    file_name TEXT COLLATE NOCASE NOT NULL CHECK (length(file_name) <= 255),
    file_path TEXT COLLATE NOCASE NOT NULL CHECK (length(file_path) <= 500),
    file_size_bytes INTEGER NOT NULL DEFAULT 0,
    uploaded_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_att_log FOREIGN KEY (log_id) REFERENCES offense_logs (log_id) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE INDEX fk_att_log ON offense_attachments (log_id);

CREATE TABLE offense_category (
    category_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    code TEXT COLLATE NOCASE NOT NULL CHECK (length(code) <= 20),
    description TEXT COLLATE NOCASE NOT NULL CHECK (length(description) <= 100),
    is_active INTEGER NOT NULL DEFAULT 1
);

CREATE UNIQUE INDEX uk_cat_code ON offense_category (code);

CREATE TABLE offense_logs (
    log_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    student_id TEXT COLLATE NOCASE NOT NULL CHECK (length(student_id) <= 20),
    category_id INTEGER NOT NULL,
    specific_offense_id INTEGER NOT NULL,
    warning_id TEXT COLLATE NOCASE NOT NULL CHECK (length(warning_id) <= 10),
    custom_offense TEXT COLLATE NOCASE DEFAULT NULL CHECK (length(custom_offense) <= 255),
    incident_datetime TEXT NOT NULL,
    remarks TEXT COLLATE NOCASE NOT NULL,
    record_status TEXT COLLATE NOCASE NOT NULL DEFAULT 'Active' CHECK (length(record_status) <= 20),
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_logs_cat FOREIGN KEY (category_id) REFERENCES offense_category (category_id) ON UPDATE CASCADE,
    CONSTRAINT fk_logs_spec FOREIGN KEY (specific_offense_id) REFERENCES offense_specific (specific_offense_id) ON UPDATE CASCADE,
    CONSTRAINT fk_logs_student FOREIGN KEY (student_id) REFERENCES students (student_id) ON UPDATE CASCADE,
    CONSTRAINT fk_logs_warn FOREIGN KEY (warning_id) REFERENCES warnings (warning_id) ON UPDATE CASCADE
);

CREATE INDEX fk_logs_student ON offense_logs (student_id);
CREATE INDEX fk_logs_cat ON offense_logs (category_id);
CREATE INDEX fk_logs_spec ON offense_logs (specific_offense_id);
CREATE INDEX fk_logs_warn ON offense_logs (warning_id);

CREATE TABLE offense_specific (
    specific_offense_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    category_id INTEGER NOT NULL,
    description TEXT COLLATE NOCASE NOT NULL CHECK (length(description) <= 255),
    is_active INTEGER NOT NULL DEFAULT 1,
    CONSTRAINT fk_spec_cat FOREIGN KEY (category_id) REFERENCES offense_category (category_id) ON UPDATE CASCADE
);

CREATE INDEX fk_spec_cat ON offense_specific (category_id);

CREATE TABLE sanctions (
    sanction_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    log_id INTEGER NOT NULL,
    warning_specific_id INTEGER DEFAULT NULL,
    custom_sanction TEXT COLLATE NOCASE DEFAULT NULL CHECK (length(custom_sanction) <= 150),
    completed_hours INTEGER NOT NULL DEFAULT 0,
    required_hours INTEGER NOT NULL DEFAULT 0,
    deadline_date TEXT NOT NULL DEFAULT '2026-12-15',
    officer_remarks TEXT COLLATE NOCASE DEFAULT NULL,
    status_id INTEGER NOT NULL DEFAULT 1,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_sanc_log FOREIGN KEY (log_id) REFERENCES offense_logs (log_id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_sanc_status FOREIGN KEY (status_id) REFERENCES sanction_statuses (status_id) ON UPDATE CASCADE,
    CONSTRAINT fk_sanc_wspec FOREIGN KEY (warning_specific_id) REFERENCES warning_specific (warning_specific_id) ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE INDEX fk_sanc_log ON sanctions (log_id);
CREATE INDEX fk_sanc_wspec ON sanctions (warning_specific_id);
CREATE INDEX fk_sanc_status ON sanctions (status_id);

CREATE TABLE sanction_statuses (
    status_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    status_name TEXT COLLATE NOCASE NOT NULL CHECK (length(status_name) <= 30),
    badge_label TEXT COLLATE NOCASE NOT NULL CHECK (length(badge_label) <= 30)
);

CREATE UNIQUE INDEX uk_status_name ON sanction_statuses (status_name);

CREATE TABLE signatories (
    signatory_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    full_name TEXT COLLATE NOCASE NOT NULL CHECK (length(full_name) <= 100),
    position_title TEXT COLLATE NOCASE NOT NULL CHECK (length(position_title) <= 100),
    is_active INTEGER NOT NULL DEFAULT 1
);


CREATE TABLE students (
    student_id TEXT COLLATE NOCASE NOT NULL PRIMARY KEY CHECK (length(student_id) <= 20),
    last_name TEXT COLLATE NOCASE NOT NULL CHECK (length(last_name) <= 80),
    first_name TEXT COLLATE NOCASE NOT NULL CHECK (length(first_name) <= 80),
    middle_name TEXT COLLATE NOCASE DEFAULT '' CHECK (length(middle_name) <= 80),
    department_id INTEGER NOT NULL,
    section TEXT COLLATE NOCASE NOT NULL CHECK (length(section) <= 30),
    record_status TEXT COLLATE NOCASE NOT NULL DEFAULT 'Active' CHECK (length(record_status) <= 20),
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_student_dept FOREIGN KEY (department_id) REFERENCES departments (department_id) ON UPDATE CASCADE
);

CREATE INDEX fk_student_dept ON students (department_id);

CREATE TABLE users (
    user_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    username TEXT COLLATE NOCASE NOT NULL CHECK (length(username) <= 50),
    password_hash TEXT COLLATE NOCASE NOT NULL CHECK (length(password_hash) <= 255),
    full_name TEXT COLLATE NOCASE NOT NULL CHECK (length(full_name) <= 120),
    role TEXT COLLATE NOCASE NOT NULL DEFAULT 'Discipline Officer' CHECK (length(role) <= 50),
    is_active INTEGER NOT NULL DEFAULT 1,
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE UNIQUE INDEX uk_username ON users (username);

CREATE TABLE warnings (
    warning_id TEXT COLLATE NOCASE NOT NULL PRIMARY KEY CHECK (length(warning_id) <= 10),
    description TEXT COLLATE NOCASE NOT NULL CHECK (length(description) <= 100),
    is_active INTEGER NOT NULL DEFAULT 1
);


CREATE TABLE warning_specific (
    warning_specific_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    warning_id TEXT COLLATE NOCASE NOT NULL CHECK (length(warning_id) <= 10),
    description TEXT COLLATE NOCASE NOT NULL CHECK (length(description) <= 255),
    has_community_service INTEGER NOT NULL DEFAULT 0,
    default_hours INTEGER NOT NULL DEFAULT 0,
    is_active INTEGER NOT NULL DEFAULT 1,
    CONSTRAINT fk_wspec_warn FOREIGN KEY (warning_id) REFERENCES warnings (warning_id) ON UPDATE CASCADE
);

CREATE INDEX fk_wspec_warn ON warning_specific (warning_id);

CREATE TRIGGER sanctions_touch_updated_at
AFTER UPDATE OF log_id, warning_specific_id, custom_sanction, completed_hours, required_hours,
                deadline_date, officer_remarks, status_id ON sanctions
WHEN NEW.updated_at IS OLD.updated_at AND (
    NEW.log_id IS NOT OLD.log_id OR NEW.warning_specific_id IS NOT OLD.warning_specific_id OR
    NEW.custom_sanction IS NOT OLD.custom_sanction OR NEW.completed_hours IS NOT OLD.completed_hours OR
    NEW.required_hours IS NOT OLD.required_hours OR NEW.deadline_date IS NOT OLD.deadline_date OR
    NEW.officer_remarks IS NOT OLD.officer_remarks OR NEW.status_id IS NOT OLD.status_id)
BEGIN
    UPDATE sanctions SET updated_at = CURRENT_TIMESTAMP WHERE sanction_id = NEW.sanction_id;
END;

INSERT INTO departments (department_id, code, name, is_active) VALUES
(1, 'BSIT', 'College of Computer Studies (BSIT)', 1),
(2, 'BSIS', 'College of Computer Studies (BSIS)', 1),
(3, 'BSCS', 'College of Computer Studies (BSCS)', 1),
(4, 'BSCpE', 'College of Engineering (BSCpE)', 1),
(5, 'BSIE', 'College of Engineering (BSIE)', 1),
(6, 'BSECE', 'College of Engineering (BSECE)', 1),
(7, 'BSA', 'College of Accountancy (BSA)', 1),
(8, 'BSEntrep', 'College of Business (BSEntrep)', 1),
(9, 'BECEd', 'College of Education (BECEd)', 1);

INSERT INTO offense_category (category_id, code, description, is_active) VALUES
(1, 'Minor', 'Minor Offense', 1),
(2, 'Major', 'Major Offense', 1);

INSERT INTO offense_specific (specific_offense_id, category_id, description, is_active) VALUES
(1, 1, 'Dress Code / Improper Uniform Compliance', 1),
(2, 1, 'Improper Wearing or Non-Display of School ID', 1),
(3, 1, 'Disobeying School Regulation (Loitering / Corridor Disturbance)', 1),
(4, 1, 'Littering or Improper Waste Disposal', 1),
(5, 1, 'Unreturned Borrowed Equipment / Classroom Misuse', 1),
(6, 1, 'Others', 1),
(7, 2, 'Academic Dishonesty (Cheating / Plagiarism / Falsification)', 1),
(8, 2, 'Vandalism or Destruction of University Property', 1),
(9, 2, 'Bullying, Harassment, or Threatening Behavior', 1),
(10, 2, 'Theft, Extortion, or Unauthorized Possession', 1),
(11, 2, 'Smoking, Alcohol, or Prohibited Substances on Campus', 1),
(12, 2, 'Third Accumulated Minor Offense (Automatic Escalation)', 1),
(13, 2, 'Others', 1);

INSERT INTO warnings (warning_id, description, is_active) VALUES
('A', '1st Warning', 1),
('B', '2nd Warning', 1),
('C', '3rd Warning', 1),
('O', 'Others', 0);

INSERT INTO warning_specific (warning_specific_id, warning_id, description, has_community_service, default_hours, is_active) VALUES
(1, 'A', 'Written Warning / Reprimand', 0, 0, 1),
(2, 'A', 'Parent / Guardian Conference', 0, 0, 1),
(3, 'A', 'Community Service', 1, 20, 1),
(4, 'B', 'Parent / Guardian Conference', 0, 0, 1),
(5, 'B', 'Community Service', 1, 20, 1),
(6, 'B', 'Suspension (1 week)', 0, 0, 1),
(7, 'B', 'Suspension (1 week) w/ Community Service', 1, 20, 1),
(8, 'C', 'Disciplinary Board Referral', 0, 0, 1),
(9, 'C', 'Suspension (1 week)', 0, 0, 1),
(10, 'C', 'Suspension (1 week) w/ Community Service', 1, 20, 1),
(11, 'C', 'Suspension (2 weeks)', 0, 0, 1),
(12, 'C', 'Suspension (2 weeks) w/ Community Service', 1, 20, 1),
(13, 'A', 'Others', 0, 0, 1),
(14, 'B', 'Others', 0, 0, 1),
(15, 'C', 'Others', 0, 0, 1);

INSERT INTO sanction_statuses (status_id, status_name, badge_label) VALUES
(1, 'Pending', 'In-progress'),
(2, 'Escalated', 'Escalated'),
(3, 'Cleared', 'Completed'),
(4, 'Overdue', 'Overdue');

INSERT INTO clearance_purposes (purpose_id, purpose_name, is_active) VALUES
(1, 'Graduation Requirement', 1),
(2, 'Enrollment / Shifting', 1),
(3, 'Scholarship / Financial Aid', 1),
(4, 'Transfer / Honorable Dismissal', 1),
(5, 'Good Moral / Employment', 1);

INSERT INTO signatories (signatory_id, full_name, position_title, is_active) VALUES
(1, 'Justine Renz Velasco', 'Temporary Reviewing Officer', 1),
(2, 'Jairus Gad Meneses', 'Temporary Reviewing Officer', 1),
(3, 'Ravi Garcia', 'Temporary Reviewing Officer', 1),
(4, 'Justin Castillo', 'Temporary Reviewing Officer', 1),
(5, 'Joveck Obenieta', 'Temporary Reviewing Officer', 1),
(6, 'Aaron Cuadra', 'Temporary Reviewing Officer', 1);

INSERT INTO students (student_id, last_name, first_name, middle_name, department_id, section, record_status, created_at) VALUES
('21-0001', 'Dela Cruz', 'Juan', 'A.', 1, 'SBIT-3A', 'Active', '2026-12-03 02:29:53'),
('21-0002', 'Santos', 'Maria', 'C.', 2, 'SBIS-2B', 'Active', '2026-12-03 02:29:53'),
('21-0210', 'Bautista', 'Anne', 'P.', 4, 'SBCS-1B', 'Active', '2026-12-03 02:29:53'),
('24-1001', 'Santos', 'Maria', 'Cruz', 1, 'BSIT-3A', 'Active', '2026-12-03 02:29:53'),
('24-1002', 'Reyes', 'Juan', 'dela Cruz', 3, 'BSCS-2B', 'Active', '2026-12-03 02:29:53'),
('24-1003', 'Mendoza', 'Angela', 'Lim', 5, 'BSA-1A', 'Active', '2026-12-03 02:29:53'),
('24-1004', 'Bautista', 'Carlo', 'Ramos', 6, 'BSCEd-3C', 'Active', '2026-12-03 02:29:53');

INSERT INTO offense_logs (log_id, student_id, category_id, specific_offense_id, warning_id, custom_offense, incident_datetime, remarks, record_status, created_at) VALUES
(1, '24-1001', 1, 1, 'A', NULL, '2026-11-10 09:15:00', 'Reported without ID/uniform at gate.', 'Active', '2026-12-03 02:29:53'),
(2, '24-1002', 1, 2, 'B', NULL, '2026-11-14 08:05:00', 'Late for morning class multiple times.', 'Active', '2026-12-03 02:29:53'),
(3, '24-1003', 2, 7, 'C', NULL, '2026-11-18 13:30:00', 'Referred to disciplinary board for review.', 'Active', '2026-12-03 02:29:53'),
(4, '24-1004', 1, 4, 'B', NULL, '2026-11-02 14:45:00', 'Past due for sanction completion.', 'Active', '2026-12-03 02:29:53');

INSERT INTO sanctions (sanction_id, log_id, warning_specific_id, custom_sanction, completed_hours, required_hours, deadline_date, officer_remarks, status_id, updated_at) VALUES
(1, 1, 1, NULL, 0, 0, '2026-12-15', 'Initial warning issued.', 1, '2026-12-03 02:29:53'),
(2, 2, 5, NULL, 12, 20, '2026-12-15', 'Completed 12 hrs in campus grounds.', 1, '2026-12-03 02:29:53'),
(3, 3, 8, NULL, 0, 0, '2026-12-10', 'Awaiting board schedule.', 2, '2026-12-03 02:29:53'),
(4, 4, 5, NULL, 5, 20, '2026-11-20', 'Deadline passed; follow up with student.', 4, '2026-12-03 02:29:53');

PRAGMA application_id = 0x51435553;
PRAGMA user_version = 1;
