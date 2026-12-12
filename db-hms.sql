-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 06, 2024 at 06:38 PM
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
-- Database: `db-hms`
--

-- --------------------------------------------------------

--
-- Table structure for table `appointments`
--

CREATE TABLE `appointments` (
  `AppointmentID` int(11) NOT NULL,
  `PatientID` int(11) NOT NULL,
  `DoctorID` int(11) NOT NULL,
  `AppointmentDate` date NOT NULL,
  `AppointmentTime` time NOT NULL,
  `Status` varchar(50) DEFAULT 'Scheduled'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `appointments`
--

INSERT INTO `appointments` (`AppointmentID`, `PatientID`, `DoctorID`, `AppointmentDate`, `AppointmentTime`, `Status`) VALUES
(1, 2, 2, '2024-10-12', '21:03:55', 'Updated');

-- --------------------------------------------------------

--
-- Table structure for table `bills`
--

CREATE TABLE `bills` (
  `BillID` int(11) NOT NULL,
  `PatientID` int(11) NOT NULL,
  `Amount` decimal(10,2) NOT NULL,
  `PaymentStatus` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bills`
--

INSERT INTO `bills` (`BillID`, `PatientID`, `Amount`, `PaymentStatus`) VALUES
(1, 3, 3000.00, 'Paid ');

-- --------------------------------------------------------

--
-- Table structure for table `block`
--

CREATE TABLE `block` (
  `BlockCode` int(11) NOT NULL,
  `BlockFloor` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `doctorinfo`
--

CREATE TABLE `doctorinfo` (
  `DID` int(11) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Phone` varchar(255) NOT NULL,
  `Address` varchar(255) NOT NULL,
  `Qualification` varchar(255) NOT NULL,
  `Position` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `doctorinfo`
--

INSERT INTO `doctorinfo` (`DID`, `Name`, `Phone`, `Address`, `Qualification`, `Position`) VALUES
(0, 'maru', '', '22chncs', 'MBA', 'chegent');

-- --------------------------------------------------------

--
-- Table structure for table `doctorinfos`
--

CREATE TABLE `doctorinfos` (
  `DoctorID` int(11) NOT NULL,
  `Name` varchar(100) DEFAULT NULL,
  `Phone` varchar(20) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL,
  `Qualification` varchar(100) DEFAULT NULL,
  `Position` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `doctorinfos`
--

INSERT INTO `doctorinfos` (`DoctorID`, `Name`, `Phone`, `Address`, `Qualification`, `Position`) VALUES
(1, 'jhgujknk', '0175017535', 'hjbjk', 'hahah', 'gvuy'),
(2, 'Dr. John Doe', '1234567890', '123 Health St, Cityville', 'MBBS, MD', 'Cardiologist');

-- --------------------------------------------------------

--
-- Table structure for table `logins`
--

CREATE TABLE `logins` (
  `LoginID` int(11) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(255) NOT NULL,
  `FirstName` varchar(100) NOT NULL,
  `LastName` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `logins`
--

INSERT INTO `logins` (`LoginID`, `Username`, `Password`, `FirstName`, `LastName`) VALUES
(1, 'admin', 'admin1', 'ahamed', 'hather'),
(2, 'admin1', 'admin1', 'ahamed', 'hha'),
(3, 'admin2', 'admin2', 'mohamed', 'afrath'),
(4, 'admin', 'admin', 'ahamed', 'th');

-- --------------------------------------------------------

--
-- Table structure for table `patientcheckouts`
--

CREATE TABLE `patientcheckouts` (
  `CheckoutID` int(11) NOT NULL,
  `PID` int(11) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Phone` varchar(20) NOT NULL,
  `Address` varchar(255) NOT NULL,
  `DiseaseName` varchar(255) NOT NULL,
  `RoomNo` int(11) NOT NULL,
  `RoomFloor` int(11) NOT NULL,
  `CheckoutBy` varchar(255) NOT NULL,
  `BillCleared` varchar(5) NOT NULL,
  `Checkout` varchar(5) NOT NULL,
  `DateCheckout` date NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `patientcheckouts`
--

INSERT INTO `patientcheckouts` (`CheckoutID`, `PID`, `Name`, `Phone`, `Address`, `DiseaseName`, `RoomNo`, `RoomFloor`, `CheckoutBy`, `BillCleared`, `Checkout`, `DateCheckout`) VALUES
(1, 2, 'jjjjj', '84512152252', 'kbbkjn', 'fcgfcgvbn', 2, 1, 'jhgujknk', 'Yes', 'Yes', '2024-10-12'),
(2, 3, 'Jane Smith', '0987654321', '456 Wellness Ave, Cityville', 'Pneumonia', 3, 2, 'Dr. John Doe', 'Yes', 'Yes', '2024-10-12');

-- --------------------------------------------------------

--
-- Table structure for table `patientinfos`
--

CREATE TABLE `patientinfos` (
  `PatientID` int(11) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Phone` varchar(20) NOT NULL,
  `Address` varchar(255) NOT NULL,
  `DiseaseName` varchar(255) NOT NULL,
  `RoomNo` int(11) NOT NULL,
  `RoomFloor` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `patientinfos`
--

INSERT INTO `patientinfos` (`PatientID`, `Name`, `Phone`, `Address`, `DiseaseName`, `RoomNo`, `RoomFloor`) VALUES
(2, 'jjjjj', '84512152252', 'kbbkjn', 'fcgfcgvbn', 2, 1),
(3, 'Jane Smith', '0987654321', '456 Wellness Ave, Cityville', 'Pneumonia', 3, 2);

-- --------------------------------------------------------

--
-- Table structure for table `room`
--

CREATE TABLE `room` (
  `RoomNo` int(11) NOT NULL,
  `PID` int(11) NOT NULL,
  `RoomType` varchar(255) NOT NULL,
  `BlockFloor` int(11) NOT NULL,
  `BlockCode` int(11) NOT NULL,
  `Unavailable` tinyint(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `appointments`
--
ALTER TABLE `appointments`
  ADD PRIMARY KEY (`AppointmentID`);

--
-- Indexes for table `bills`
--
ALTER TABLE `bills`
  ADD PRIMARY KEY (`BillID`);

--
-- Indexes for table `block`
--
ALTER TABLE `block`
  ADD PRIMARY KEY (`BlockCode`,`BlockFloor`);

--
-- Indexes for table `doctorinfo`
--
ALTER TABLE `doctorinfo`
  ADD PRIMARY KEY (`DID`);

--
-- Indexes for table `doctorinfos`
--
ALTER TABLE `doctorinfos`
  ADD PRIMARY KEY (`DoctorID`);

--
-- Indexes for table `logins`
--
ALTER TABLE `logins`
  ADD PRIMARY KEY (`LoginID`);

--
-- Indexes for table `patientcheckouts`
--
ALTER TABLE `patientcheckouts`
  ADD PRIMARY KEY (`CheckoutID`);

--
-- Indexes for table `patientinfos`
--
ALTER TABLE `patientinfos`
  ADD PRIMARY KEY (`PatientID`);

--
-- Indexes for table `room`
--
ALTER TABLE `room`
  ADD PRIMARY KEY (`RoomNo`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `appointments`
--
ALTER TABLE `appointments`
  MODIFY `AppointmentID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `bills`
--
ALTER TABLE `bills`
  MODIFY `BillID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `doctorinfos`
--
ALTER TABLE `doctorinfos`
  MODIFY `DoctorID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `logins`
--
ALTER TABLE `logins`
  MODIFY `LoginID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `patientcheckouts`
--
ALTER TABLE `patientcheckouts`
  MODIFY `CheckoutID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `patientinfos`
--
ALTER TABLE `patientinfos`
  MODIFY `PatientID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
