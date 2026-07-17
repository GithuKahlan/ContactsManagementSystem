# 📇 Contacts Management System

A simple **Windows Forms Contacts Management System** built with **C#**, **.NET Framework**, and **SQL Server** using a **3-Tier Architecture**. The application allows users to manage contacts through an easy-to-use interface while keeping the presentation, business logic, and data access layers separated.

---

## ✨ Features

- View all contacts
- Add a new contact
- Edit existing contacts
- Delete contacts
- Store contact images
- Assign a country to each contact
- SQL Server database integration
- Simple and user-friendly Windows Forms interface

---

## 🏗️ Project Architecture

The project follows the **3-Tier Architecture**:

### 1. Presentation Layer (Windows Forms)
Responsible for the user interface and user interactions.

**Forms**
- `frmListContacts`
- `frmAddEdit_Contact`

### 2. Business Layer
Contains the business logic and acts as a bridge between the UI and the database.

**Classes**
- `clsContact`
- `clsCountry`

### 3. Data Access Layer
Handles all communication with the SQL Server database using **ADO.NET**.

**Classes**
- `clsContactDataAccess`
- `clsCountryDataAccess`
- `clsDataAccessSettings`

---

## 🛠️ Technologies Used

- C#
- .NET Framework
- Windows Forms
- SQL Server
- ADO.NET
- Visual Studio

---

## 📂 Project Structure

```
Contacts Management System
│
├── Presentation Layer
│   ├── frmListContacts
│   └── frmAddEdit_Contact
│
├── Business Layer
│   ├── clsContact
│   └── clsCountry
│
└── Data Access Layer
    ├── clsContactDataAccess
    ├── clsCountryDataAccess
    └── clsDataAccessSettings
```

---

## 📋 Contact Information

Each contact contains:

- Contact ID
- First Name
- Last Name
- Email
- Phone Number
- Address
- Date of Birth
- Country
- Profile Image

---

## ▶️ How to Run

1. Clone this repository.

```bash
git clone https://github.com/your-username/Contacts-Management-System.git
```

2. Open the solution in **Visual Studio**.

3. Create or restore the **SQL Server** database.

4. Update the connection string inside:

```csharp
clsDataAccessSettings.cs
```

5. Build and run the project.

---

## 🎯 Learning Objectives

This project was developed to practice:

- 3-Tier Architecture
- Object-Oriented Programming (OOP)
- CRUD Operations
- Windows Forms Development
- SQL Server Integration
- ADO.NET
- Data Binding with DataGridView

---

**Kahlan Sultan Mohammed Al-Awzari**

Software Engineering Student | C# Developer | SQL Server | Windows Forms

---
⭐ If you found this project useful, consider giving it a star.
