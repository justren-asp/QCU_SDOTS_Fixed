-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 03, 2026 at 03:47 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `qcu_sdots_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `clearance_purposes`
--

CREATE TABLE `clearance_purposes` (
  `purpose_id` int(11) NOT NULL,
  `purpose_name` varchar(100) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `clearance_purposes`
--

INSERT INTO `clearance_purposes` (`purpose_id`, `purpose_name`, `is_active`) VALUES
(1, 'Graduation Requirement', 1),
(2, 'Enrollment / Shifting', 1),
(3, 'Scholarship / Financial Aid', 1),
(4, 'Transfer / Honorable Dismissal', 1),
(5, 'Good Moral / Employment', 1);

-- --------------------------------------------------------

--
-- Table structure for table `departments`
--

CREATE TABLE `departments` (
  `department_id` int(11) NOT NULL,
  `code` varchar(20) NOT NULL,
  `name` varchar(120) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `departments`
--

INSERT INTO `departments` (`department_id`, `code`, `name`, `is_active`) VALUES
(1, 'BSIT', 'College of Computer Studies (BSIT)', 1),
(2, 'BSIS', 'College of Computer Studies (BSIS)', 1),
(3, 'BSCS', 'College of Computer Studies (BSCS)', 1),
(4, 'BSCpE', 'College of Engineering (BSCpE)', 1),
(5, 'BSIE', 'College of Engineering (BSIE)', 1),
(6, 'BSECE', 'College of Engineering (BSECE)', 1),
(7, 'BSA', 'College of Accountancy (BSA)', 1),
(8, 'BSEntrep', 'College of Business (BSEntrep)', 1),
(9, 'BECEd', 'College of Education (BECEd)', 1);

-- --------------------------------------------------------

--
-- Table structure for table `offense_attachments`
--

CREATE TABLE `offense_attachments` (
  `attachment_id` int(11) NOT NULL,
  `log_id` int(11) NOT NULL,
  `file_name` varchar(255) NOT NULL,
  `file_path` varchar(500) NOT NULL,
  `file_size_bytes` bigint(20) NOT NULL DEFAULT 0,
  `uploaded_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `offense_category`
--

CREATE TABLE `offense_category` (
  `category_id` int(11) NOT NULL,
  `code` varchar(20) NOT NULL,
  `description` varchar(100) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `offense_category`
--

INSERT INTO `offense_category` (`category_id`, `code`, `description`, `is_active`) VALUES
(1, 'Minor', 'Minor Offense', 1),
(2, 'Major', 'Major Offense', 1);

-- --------------------------------------------------------

--
-- Table structure for table `offense_logs`
--

CREATE TABLE `offense_logs` (
  `log_id` int(11) NOT NULL,
  `student_id` varchar(20) NOT NULL,
  `category_id` int(11) NOT NULL,
  `specific_offense_id` int(11) NOT NULL,
  `warning_id` varchar(10) NOT NULL,
  `custom_offense` varchar(255) DEFAULT NULL,
  `incident_datetime` datetime NOT NULL,
  `remarks` text NOT NULL,
  `record_status` varchar(20) NOT NULL DEFAULT 'Active',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `offense_logs`
--

INSERT INTO `offense_logs` (`log_id`, `student_id`, `category_id`, `specific_offense_id`, `warning_id`, `custom_offense`, `incident_datetime`, `remarks`, `record_status`, `created_at`) VALUES
(1, '24-1001', 1, 1, 'A', NULL, '2026-11-10 09:15:00', 'Reported without ID/uniform at gate.', 'Active', '2026-12-03 02:29:53'),
(2, '24-1002', 1, 2, 'B', NULL, '2026-11-14 08:05:00', 'Late for morning class multiple times.', 'Active', '2026-12-03 02:29:53'),
(3, '24-1003', 2, 7, 'C', NULL, '2026-11-18 13:30:00', 'Referred to disciplinary board for review.', 'Active', '2026-12-03 02:29:53'),
(4, '24-1004', 1, 4, 'B', NULL, '2026-11-02 14:45:00', 'Past due for sanction completion.', 'Active', '2026-12-03 02:29:53');

-- --------------------------------------------------------

--
-- Table structure for table `offense_specific`
--

CREATE TABLE `offense_specific` (
  `specific_offense_id` int(11) NOT NULL,
  `category_id` int(11) NOT NULL,
  `description` varchar(255) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `offense_specific`
--

INSERT INTO `offense_specific` (`specific_offense_id`, `category_id`, `description`, `is_active`) VALUES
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

-- --------------------------------------------------------

--
-- Table structure for table `sanctions`
--

CREATE TABLE `sanctions` (
  `sanction_id` int(11) NOT NULL,
  `log_id` int(11) NOT NULL,
  `warning_specific_id` int(11) DEFAULT NULL,
  `custom_sanction` varchar(150) DEFAULT NULL,
  `completed_hours` int(11) NOT NULL DEFAULT 0,
  `required_hours` int(11) NOT NULL DEFAULT 0,
  `deadline_date` date NOT NULL DEFAULT '2026-12-15',
  `officer_remarks` text DEFAULT NULL,
  `status_id` int(11) NOT NULL DEFAULT 1,
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sanctions`
--

INSERT INTO `sanctions` (`sanction_id`, `log_id`, `warning_specific_id`, `custom_sanction`, `completed_hours`, `required_hours`, `deadline_date`, `officer_remarks`, `status_id`, `updated_at`) VALUES
(1, 1, 1, NULL, 0, 0, '2026-12-15', 'Initial warning issued.', 1, '2026-12-03 02:29:53'),
(2, 2, 5, NULL, 12, 20, '2026-12-15', 'Completed 12 hrs in campus grounds.', 1, '2026-12-03 02:29:53'),
(3, 3, 8, NULL, 0, 0, '2026-12-10', 'Awaiting board schedule.', 2, '2026-12-03 02:29:53'),
(4, 4, 5, NULL, 5, 20, '2026-11-20', 'Deadline passed; follow up with student.', 4, '2026-12-03 02:29:53');

-- --------------------------------------------------------

--
-- Table structure for table `sanction_statuses`
--

CREATE TABLE `sanction_statuses` (
  `status_id` int(11) NOT NULL,
  `status_name` varchar(30) NOT NULL,
  `badge_label` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sanction_statuses`
--

INSERT INTO `sanction_statuses` (`status_id`, `status_name`, `badge_label`) VALUES
(1, 'Pending', 'In-progress'),
(2, 'Escalated', 'Escalated'),
(3, 'Cleared', 'Completed'),
(4, 'Overdue', 'Overdue');

-- --------------------------------------------------------

--
-- Table structure for table `signatories`
--

CREATE TABLE `signatories` (
  `signatory_id` int(11) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `position_title` varchar(100) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `signatories`
--

INSERT INTO `signatories` (`signatory_id`, `full_name`, `position_title`, `is_active`) VALUES
(1, 'Justine Renz Velasco', 'Temporary Reviewing Officer', 1),
(2, 'Jairus Gad Meneses', 'Temporary Reviewing Officer', 1),
(3, 'Ravi Garcia', 'Temporary Reviewing Officer', 1),
(4, 'Justin Castillo', 'Temporary Reviewing Officer', 1),
(5, 'Joveck Obenieta', 'Temporary Reviewing Officer', 1),
(6, 'Aaron Cuadra', 'Temporary Reviewing Officer', 1);

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `student_id` varchar(20) NOT NULL,
  `last_name` varchar(80) NOT NULL,
  `first_name` varchar(80) NOT NULL,
  `middle_name` varchar(80) DEFAULT '',
  `department_id` int(11) NOT NULL,
  `section` varchar(30) NOT NULL,
  `record_status` varchar(20) NOT NULL DEFAULT 'Active',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`student_id`, `last_name`, `first_name`, `middle_name`, `department_id`, `section`, `record_status`, `created_at`) VALUES
('21-0001', 'Dela Cruz', 'Juan', 'A.', 1, 'SBIT-3A', 'Active', '2026-12-03 02:29:53'),
('21-0002', 'Santos', 'Maria', 'C.', 2, 'SBIS-2B', 'Active', '2026-12-03 02:29:53'),
('21-0210', 'Bautista', 'Anne', 'P.', 4, 'SBCS-1B', 'Active', '2026-12-03 02:29:53'),
('24-1001', 'Santos', 'Maria', 'Cruz', 1, 'BSIT-3A', 'Active', '2026-12-03 02:29:53'),
('24-1002', 'Reyes', 'Juan', 'dela Cruz', 3, 'BSCS-2B', 'Active', '2026-12-03 02:29:53'),
('24-1003', 'Mendoza', 'Angela', 'Lim', 5, 'BSA-1A', 'Active', '2026-12-03 02:29:53'),
('24-1004', 'Bautista', 'Carlo', 'Ramos', 6, 'BSCEd-3C', 'Active', '2026-12-03 02:29:53');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `user_id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `full_name` varchar(120) NOT NULL,
  `role` varchar(50) NOT NULL DEFAULT 'Discipline Officer',
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`user_id`, `username`, `password_hash`, `full_name`, `role`, `is_active`, `created_at`) VALUES
(1, 'admin', 'admin123', 'QCU Discipline Administrator', 'Admin', 1, '2026-12-03 02:29:53');

-- --------------------------------------------------------

--
-- Table structure for table `warnings`
--

CREATE TABLE `warnings` (
  `warning_id` varchar(10) NOT NULL,
  `description` varchar(100) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `warnings`
--

INSERT INTO `warnings` (`warning_id`, `description`, `is_active`) VALUES
('A', '1st Warning', 1),
('B', '2nd Warning', 1),
('C', '3rd Warning', 1),
('O', 'Others', 0);

-- --------------------------------------------------------

--
-- Table structure for table `warning_specific`
--

CREATE TABLE `warning_specific` (
  `warning_specific_id` int(11) NOT NULL,
  `warning_id` varchar(10) NOT NULL,
  `description` varchar(255) NOT NULL,
  `has_community_service` tinyint(1) NOT NULL DEFAULT 0,
  `default_hours` int(11) NOT NULL DEFAULT 0,
  `is_active` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `warning_specific`
--

INSERT INTO `warning_specific` (`warning_specific_id`, `warning_id`, `description`, `has_community_service`, `default_hours`, `is_active`) VALUES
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

--
-- Indexes for dumped tables
--

--
-- Indexes for table `clearance_purposes`
--
ALTER TABLE `clearance_purposes`
  ADD PRIMARY KEY (`purpose_id`);

--
-- Indexes for table `departments`
--
ALTER TABLE `departments`
  ADD PRIMARY KEY (`department_id`),
  ADD UNIQUE KEY `uk_dept_code` (`code`);

--
-- Indexes for table `offense_attachments`
--
ALTER TABLE `offense_attachments`
  ADD PRIMARY KEY (`attachment_id`),
  ADD KEY `fk_att_log` (`log_id`);

--
-- Indexes for table `offense_category`
--
ALTER TABLE `offense_category`
  ADD PRIMARY KEY (`category_id`),
  ADD UNIQUE KEY `uk_cat_code` (`code`);

--
-- Indexes for table `offense_logs`
--
ALTER TABLE `offense_logs`
  ADD PRIMARY KEY (`log_id`),
  ADD KEY `fk_logs_student` (`student_id`),
  ADD KEY `fk_logs_cat` (`category_id`),
  ADD KEY `fk_logs_spec` (`specific_offense_id`),
  ADD KEY `fk_logs_warn` (`warning_id`);

--
-- Indexes for table `offense_specific`
--
ALTER TABLE `offense_specific`
  ADD PRIMARY KEY (`specific_offense_id`),
  ADD KEY `fk_spec_cat` (`category_id`);

--
-- Indexes for table `sanctions`
--
ALTER TABLE `sanctions`
  ADD PRIMARY KEY (`sanction_id`),
  ADD KEY `fk_sanc_log` (`log_id`),
  ADD KEY `fk_sanc_wspec` (`warning_specific_id`),
  ADD KEY `fk_sanc_status` (`status_id`);

--
-- Indexes for table `sanction_statuses`
--
ALTER TABLE `sanction_statuses`
  ADD PRIMARY KEY (`status_id`),
  ADD UNIQUE KEY `uk_status_name` (`status_name`);

--
-- Indexes for table `signatories`
--
ALTER TABLE `signatories`
  ADD PRIMARY KEY (`signatory_id`);

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`student_id`),
  ADD KEY `fk_student_dept` (`department_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `uk_username` (`username`);

--
-- Indexes for table `warnings`
--
ALTER TABLE `warnings`
  ADD PRIMARY KEY (`warning_id`);

--
-- Indexes for table `warning_specific`
--
ALTER TABLE `warning_specific`
  ADD PRIMARY KEY (`warning_specific_id`),
  ADD KEY `fk_wspec_warn` (`warning_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `clearance_purposes`
--
ALTER TABLE `clearance_purposes`
  MODIFY `purpose_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `departments`
--
ALTER TABLE `departments`
  MODIFY `department_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `offense_attachments`
--
ALTER TABLE `offense_attachments`
  MODIFY `attachment_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `offense_category`
--
ALTER TABLE `offense_category`
  MODIFY `category_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `offense_logs`
--
ALTER TABLE `offense_logs`
  MODIFY `log_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `offense_specific`
--
ALTER TABLE `offense_specific`
  MODIFY `specific_offense_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `sanctions`
--
ALTER TABLE `sanctions`
  MODIFY `sanction_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `sanction_statuses`
--
ALTER TABLE `sanction_statuses`
  MODIFY `status_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `signatories`
--
ALTER TABLE `signatories`
  MODIFY `signatory_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `warning_specific`
--
ALTER TABLE `warning_specific`
  MODIFY `warning_specific_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `offense_attachments`
--
ALTER TABLE `offense_attachments`
  ADD CONSTRAINT `fk_att_log` FOREIGN KEY (`log_id`) REFERENCES `offense_logs` (`log_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `offense_logs`
--
ALTER TABLE `offense_logs`
  ADD CONSTRAINT `fk_logs_cat` FOREIGN KEY (`category_id`) REFERENCES `offense_category` (`category_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_logs_spec` FOREIGN KEY (`specific_offense_id`) REFERENCES `offense_specific` (`specific_offense_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_logs_student` FOREIGN KEY (`student_id`) REFERENCES `students` (`student_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_logs_warn` FOREIGN KEY (`warning_id`) REFERENCES `warnings` (`warning_id`) ON UPDATE CASCADE;

--
-- Constraints for table `offense_specific`
--
ALTER TABLE `offense_specific`
  ADD CONSTRAINT `fk_spec_cat` FOREIGN KEY (`category_id`) REFERENCES `offense_category` (`category_id`) ON UPDATE CASCADE;

--
-- Constraints for table `sanctions`
--
ALTER TABLE `sanctions`
  ADD CONSTRAINT `fk_sanc_log` FOREIGN KEY (`log_id`) REFERENCES `offense_logs` (`log_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_sanc_status` FOREIGN KEY (`status_id`) REFERENCES `sanction_statuses` (`status_id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_sanc_wspec` FOREIGN KEY (`warning_specific_id`) REFERENCES `warning_specific` (`warning_specific_id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Constraints for table `students`
--
ALTER TABLE `students`
  ADD CONSTRAINT `fk_student_dept` FOREIGN KEY (`department_id`) REFERENCES `departments` (`department_id`) ON UPDATE CASCADE;

--
-- Constraints for table `warning_specific`
--
ALTER TABLE `warning_specific`
  ADD CONSTRAINT `fk_wspec_warn` FOREIGN KEY (`warning_id`) REFERENCES `warnings` (`warning_id`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
