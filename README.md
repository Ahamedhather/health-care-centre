# 🏥 Health Care Centre Management System

## 📌 Project Description

The **Health Care Centre Management System** is a desktop-based application developed to simplify and manage daily healthcare centre activities. The system helps administrators manage doctors, patients, patient checkouts, and login accounts efficiently.

This application provides an easy-to-use interface that helps reduce manual work, improve data management, and maintain healthcare records using a MySQL database.

## 🚀 Technologies Used

- **Programming Language:** C#
- **Framework:** .NET Windows Forms (WinForms)
- **Database:** MySQL
- **Database Server:** XAMPP
- **UI Components:** Guna UI2
- **Data Access:** MySQL Connector/NET
- **IDE:** Visual Studio 2022
- **Reporting:** DGVPrinter

## ✨ Main Features

### 1. 🔐 Login Management
- User login authentication.
- Add new user accounts.
- Update existing user details.
- Delete user accounts.
- View login account information.

### 2. 👨‍⚕️ Doctor Management
- Add new doctor information.
- Update doctor details.
- Delete doctor records.
- View all doctor information.
- Search doctors by name.

### 3. 🏥 Patient Management
- Register new patients.
- Update patient information.
- Delete patient records.
- View patient details.
- Search patients by name.
- Manage patient room numbers and floors.

### 4. 🚪 Patient Checkout Management
- Search patients using Patient ID.
- Display patient information.
- Record patient checkout details.
- Manage bill-cleared status.
- Record checkout date.
- View patient checkout records.
- Search checkout records by patient name.

### 5. 📊 Reports & Printing
- Display database records using DataGridView.
- Search and filter records.
- Print doctor information.
- Print patient reports.
- Print patient checkout reports.

### 6. 🖥️ Dashboard
- Centralized navigation.
- Easy access to management modules.
- Logout functionality.

## 🗄️ Database Information

**Database Name:** `db-hms`

Main database tables:

| Table Name | Description |
|---|---|
| `logins` | Stores user login information |
| `doctorinfos` | Stores doctor details |
| `patientinfos` | Stores patient information |
| `patientcheckouts` | Stores patient checkout records |

## ⚙️ Installation & Setup

### Prerequisites

1. Install [XAMPP](https://www.apachefriends.org/).
2. Install [Visual Studio](https://visualstudio.microsoft.com/).
3. Install MySQL Connector/NET.
4. Install Guna UI2 through NuGet Package Manager.
5. Install DGVPrinterHelper.

### Step 1: Clone the Repository

```bash
git clone https://github.com/Ahamedhather/health-care-centre.git
```

### Step 2: Start XAMPP

- Open XAMPP Control Panel.
- Start Apache.
- Start MySQL.

### Step 3: Create the Database

1. Open phpMyAdmin.
2. Create a database named `db-hms`.
3. Import or execute the project's SQL database script.

### Step 4: Configure MySQL Connection

Use the following connection string in your C# application:

```csharp
string connectionString =
    "Server=localhost;Database=db-hms;Uid=root;Pwd=;";
```

### Step 5: Run the Application

1. Open the project in Visual Studio.
2. Restore the required NuGet packages.
3. Build the solution.
4. Run the application.

## 🎥 Project Demonstration Video

Watch the complete project demonstration on YouTube:

[▶ Health Care Centre Management System – Project Demo](https://youtu.be/H2oi5dLC8wc?si=CsVBruTn76I4RN5h)

## 📸 Screenshots

You can add your application screenshots here:

- Login Form
- Dashboard
- Doctor Management
- Patient Registration
- Patient Checkout
- Login Management

## 👨‍💻 Developer

**Ahamed Hather**

GitHub: [@Ahamedhather](https://github.com/Ahamedhather)

## 📄 License

This project is developed for educational purposes.

---

⭐ If you find this project useful, don't forget to give this repository a star!
