-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 12, 2026 at 03:09 PM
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
-- Database: `cybersec_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `tbl_otp_codes`
--

CREATE TABLE `tbl_otp_codes` (
  `otp_id` int(11) NOT NULL,
  `email` varchar(100) NOT NULL,
  `code` varchar(6) NOT NULL,
  `type` enum('Registration','PasswordReset') NOT NULL,
  `expiry_time` datetime NOT NULL,
  `is_used` tinyint(1) DEFAULT 0,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `tbl_security_logs`
--

CREATE TABLE `tbl_security_logs` (
  `log_id` int(11) NOT NULL,
  `user_id` int(11) DEFAULT NULL,
  `action_type` varchar(50) NOT NULL,
  `description` text DEFAULT NULL,
  `ip_address` varchar(45) DEFAULT '127.0.0.1',
  `log_date` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_security_logs`
--

INSERT INTO `tbl_security_logs` (`log_id`, `user_id`, `action_type`, `description`, `ip_address`, `log_date`) VALUES
(1, 2, 'SECURITY_ALERT', 'User account joshycarovlogs@gmail.com was permanently deleted.', '127.0.0.1', '2026-05-11 08:49:48'),
(2, 3, 'SECURITY_ALERT', 'User account joshycarovlogs@gmail.com was permanently deleted.', '127.0.0.1', '2026-05-11 09:13:24'),
(3, 4, 'SECURITY_ALERT', 'User account joshycarovlogs@gmail.com was permanently deleted.', '127.0.0.1', '2026-05-12 12:49:44'),
(4, 5, 'SECURITY_ALERT', 'User account joshycarovlogs@gmail.com was permanently deleted.', '127.0.0.1', '2026-05-12 12:51:10'),
(5, 1, 'SECURITY_ALERT', 'User account admin_cyber was permanently deleted.', '127.0.0.1', '2026-05-12 13:03:50'),
(6, 6, 'SECURITY_ALERT', 'User account joshycarovlogs@gmail.com was permanently deleted.', '127.0.0.1', '2026-05-12 13:03:50');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_users`
--

CREATE TABLE `tbl_users` (
  `user_id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `email` varchar(100) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `phone` int(20) NOT NULL,
  `role` varchar(20) DEFAULT 'User',
  `is_verified` tinyint(1) DEFAULT 0,
  `failed_attempts` int(11) DEFAULT 0,
  `account_status` enum('Active','Locked','Suspended') DEFAULT 'Active',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbl_users`
--

INSERT INTO `tbl_users` (`user_id`, `username`, `email`, `password_hash`, `first_name`, `last_name`, `phone`, `role`, `is_verified`, `failed_attempts`, `account_status`, `created_at`) VALUES
(1, 'joshycarovlogs@gmail.com', 'joshycarovlogs@gmail.com', '98f16c42b27d6355decd9917c6fa0972e6c3b4179e0f9c7aac12d89b964afe26', '', '', 0, 'User', 0, 0, '', '2026-05-12 13:07:48');

--
-- Triggers `tbl_users`
--
DELIMITER $$
CREATE TRIGGER `trg_audit_delete_user` BEFORE DELETE ON `tbl_users` FOR EACH ROW BEGIN
    INSERT INTO tbl_security_logs (user_id, action_type, description)
    VALUES (OLD.user_id, 'SECURITY_ALERT', CONCAT('User account ', OLD.username, ' was permanently deleted.'));
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_audit_verify_user` AFTER UPDATE ON `tbl_users` FOR EACH ROW BEGIN
    IF OLD.is_verified = 0 AND NEW.is_verified = 1 THEN
        INSERT INTO tbl_security_logs (user_id, action_type, description)
        VALUES (NEW.user_id, 'ACCOUNT_VERIFIED', 'User successfully verified their email/OTP.');
    END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `tbl_vault`
--

CREATE TABLE `tbl_vault` (
  `vault_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `entry_title` varchar(100) NOT NULL,
  `encrypted_content` longtext NOT NULL,
  `date_added` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `tbl_otp_codes`
--
ALTER TABLE `tbl_otp_codes`
  ADD PRIMARY KEY (`otp_id`);

--
-- Indexes for table `tbl_security_logs`
--
ALTER TABLE `tbl_security_logs`
  ADD PRIMARY KEY (`log_id`);

--
-- Indexes for table `tbl_users`
--
ALTER TABLE `tbl_users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `tbl_vault`
--
ALTER TABLE `tbl_vault`
  ADD PRIMARY KEY (`vault_id`),
  ADD KEY `user_id` (`user_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `tbl_otp_codes`
--
ALTER TABLE `tbl_otp_codes`
  MODIFY `otp_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `tbl_security_logs`
--
ALTER TABLE `tbl_security_logs`
  MODIFY `log_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `tbl_users`
--
ALTER TABLE `tbl_users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `tbl_vault`
--
ALTER TABLE `tbl_vault`
  MODIFY `vault_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `tbl_vault`
--
ALTER TABLE `tbl_vault`
  ADD CONSTRAINT `tbl_vault_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `tbl_users` (`user_id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
