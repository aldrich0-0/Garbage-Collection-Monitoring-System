-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 03, 2026 at 04:26 PM
-- Server version: 10.11.16-MariaDB
-- PHP Version: 8.3.36

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `garbage_collection_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `garbage`
--

CREATE TABLE `garbage` (
  `Garbage_id` int(11) NOT NULL,
  `Location_id` int(11) NOT NULL,
  `Garbage_category` enum('Biodegradable','Recyclable','Non-Biodegradable','Hazardous') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `garbage`
--

INSERT INTO `garbage` (`Garbage_id`, `Location_id`, `Garbage_category`) VALUES
(14, 13, 'Biodegradable');

-- --------------------------------------------------------

--
-- Table structure for table `garbage_collectors`
--

CREATE TABLE `garbage_collectors` (
  `Batch_id` varchar(50) NOT NULL,
  `Garbage_id` int(11) NOT NULL,
  `Location_id` int(11) NOT NULL,
  `First_name` varchar(60) NOT NULL,
  `Middle_name` varchar(60) DEFAULT NULL,
  `Last_name` varchar(60) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `garbage_collectors`
--

INSERT INTO `garbage_collectors` (`Batch_id`, `Garbage_id`, `Location_id`, `First_name`, `Middle_name`, `Last_name`) VALUES
('BCH-0001', 14, 13, 'Carl', 'andre', 'Alban');

-- --------------------------------------------------------

--
-- Table structure for table `place`
--

CREATE TABLE `place` (
  `Location_id` int(11) NOT NULL,
  `Street` varchar(120) NOT NULL,
  `Barangay` varchar(80) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `place`
--

INSERT INTO `place` (`Location_id`, `Street`, `Barangay`) VALUES
(13, 'Bayan', 'Payatas');

-- --------------------------------------------------------

--
-- Table structure for table `schedule`
--

CREATE TABLE `schedule` (
  `Schedule_id` int(11) NOT NULL,
  `Batch_id` varchar(50) NOT NULL,
  `Location_id` int(11) NOT NULL,
  `Garbage_id` int(11) NOT NULL,
  `Date` date NOT NULL,
  `Time` time NOT NULL,
  `Status` enum('Scheduled','Ongoing','Completed','Missed') NOT NULL DEFAULT 'Scheduled',
  `History` varchar(255) DEFAULT NULL,
  `Garbage_category` enum('Biodegradable','Recyclable','Non-Biodegradable','Hazardous') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `schedule`
--

INSERT INTO `schedule` (`Schedule_id`, `Batch_id`, `Location_id`, `Garbage_id`, `Date`, `Time`, `Status`, `History`, `Garbage_category`) VALUES
(12, 'BCH-0001', 13, 14, '2026-12-04', '07:00:00', 'Completed', 'Completed on 2026-12-03 23:24', 'Biodegradable');

-- --------------------------------------------------------

--
-- Table structure for table `user`
--

CREATE TABLE `user` (
  `User_id` int(11) NOT NULL,
  `Schedule_id` int(11) DEFAULT NULL,
  `User_Role` enum('Resident','Municipal Official','Collection Driver') NOT NULL,
  `First_name` varchar(60) NOT NULL,
  `Middle_name` varchar(60) DEFAULT NULL,
  `Last_name` varchar(60) NOT NULL,
  `House_Number` varchar(20) NOT NULL,
  `Street` varchar(120) NOT NULL,
  `Barangay` varchar(80) NOT NULL,
  `Municipality` varchar(80) NOT NULL,
  `Region` varchar(80) NOT NULL,
  `Contact_number` varchar(30) NOT NULL,
  `Email_Address` varchar(120) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `user`
--

INSERT INTO `user` (`User_id`, `Schedule_id`, `User_Role`, `First_name`, `Middle_name`, `Last_name`, `House_Number`, `Street`, `Barangay`, `Municipality`, `Region`, `Contact_number`, `Email_Address`, `Username`, `Password`) VALUES
(8, NULL, 'Municipal Official', 'Aldrich', 'Arellano', 'Toca', 'blk 4 lot 16', 'Molave', 'Payatas', 'Quezon City', 'NCR', '09691429834', 'tocaaldrich@gmail.com', 'aldrich', 'ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f'),
(9, NULL, 'Collection Driver', 'Carl', 'andre', 'Alban', 'blk 4 lot 18', 'Molave', 'Payatas', 'Quezon City', 'NCR', '09125632182', 'carl@gmail.com', 'Carl', 'ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f'),
(10, NULL, 'Resident', 'Jerald', 'S', 'Quilos', 'blk 4 lot 17', 'Molave', 'Payatas', 'Quezon City', 'NCR', '09827364512', 'jerald@gmail.com', 'jerald', 'ef797c8118f02dfb649607dd5d3f8c7623048c9c063d532cc95c5ed7a898a64f');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `user_id` int(11) NOT NULL,
  `first_name` varchar(50) NOT NULL,
  `middle_name` varchar(50) DEFAULT NULL,
  `last_name` varchar(50) NOT NULL,
  `house_number` varchar(20) NOT NULL,
  `street` varchar(100) NOT NULL,
  `barangay` varchar(100) NOT NULL,
  `municipality` varchar(100) NOT NULL,
  `region` varchar(100) NOT NULL,
  `contact_number` varchar(20) NOT NULL,
  `email_address` varchar(120) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `role` enum('Officials','Garbage Collector','User') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `garbage`
--
ALTER TABLE `garbage`
  ADD PRIMARY KEY (`Garbage_id`),
  ADD KEY `fk_garbage_place` (`Location_id`);

--
-- Indexes for table `garbage_collectors`
--
ALTER TABLE `garbage_collectors`
  ADD PRIMARY KEY (`Batch_id`),
  ADD KEY `fk_gc_garbage` (`Garbage_id`),
  ADD KEY `fk_gc_place` (`Location_id`);

--
-- Indexes for table `place`
--
ALTER TABLE `place`
  ADD PRIMARY KEY (`Location_id`);

--
-- Indexes for table `schedule`
--
ALTER TABLE `schedule`
  ADD PRIMARY KEY (`Schedule_id`),
  ADD KEY `fk_sched_batch` (`Batch_id`),
  ADD KEY `fk_sched_place` (`Location_id`),
  ADD KEY `fk_sched_garbage` (`Garbage_id`);

--
-- Indexes for table `user`
--
ALTER TABLE `user`
  ADD PRIMARY KEY (`User_id`),
  ADD UNIQUE KEY `uq_user_username` (`Username`),
  ADD KEY `fk_user_schedule` (`Schedule_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `uq_users_username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `garbage`
--
ALTER TABLE `garbage`
  MODIFY `Garbage_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `place`
--
ALTER TABLE `place`
  MODIFY `Location_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `schedule`
--
ALTER TABLE `schedule`
  MODIFY `Schedule_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `user`
--
ALTER TABLE `user`
  MODIFY `User_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `garbage`
--
ALTER TABLE `garbage`
  ADD CONSTRAINT `fk_garbage_place` FOREIGN KEY (`Location_id`) REFERENCES `place` (`Location_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `garbage_collectors`
--
ALTER TABLE `garbage_collectors`
  ADD CONSTRAINT `fk_gc_garbage` FOREIGN KEY (`Garbage_id`) REFERENCES `garbage` (`Garbage_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_gc_place` FOREIGN KEY (`Location_id`) REFERENCES `place` (`Location_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `schedule`
--
ALTER TABLE `schedule`
  ADD CONSTRAINT `fk_sched_batch` FOREIGN KEY (`Batch_id`) REFERENCES `garbage_collectors` (`Batch_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_sched_garbage` FOREIGN KEY (`Garbage_id`) REFERENCES `garbage` (`Garbage_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_sched_place` FOREIGN KEY (`Location_id`) REFERENCES `place` (`Location_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `user`
--
ALTER TABLE `user`
  ADD CONSTRAINT `fk_user_schedule` FOREIGN KEY (`Schedule_id`) REFERENCES `schedule` (`Schedule_id`) ON DELETE SET NULL ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
