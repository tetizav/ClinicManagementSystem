# 🏥 Clinic Management System

A clinic management system developed in **C#**, **Windows Forms**, **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server LocalDB**.

The application consists of two parts:

- **Desktop application** for clinic administrators.
- **Web application** for patients to book appointments online.

---

# Features

- Patient management
- Authorized person management
- Medical employee management
- Medical procedure management
- Office management
- Work schedule management
- Appointment management
- Online appointment booking
- Automatic appointment validation
- Entity Framework Core Code First
- SQL Server database

---

# Technologies

- C#
- .NET 8
- Windows Forms
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server LocalDB
- LINQ

---

# Project Structure

```
ClinicManagementSystem
│
├── ClinicManagement.Core
├── ClinicManagement.Data
├── ClinicManagement.Desktop
└── ClinicManagement.Web
```

---

# Desktop Application

The desktop application is intended for clinic staff. It provides complete CRUD functionality for all system entities.

## Main Menu

![Desktop Home](screenshots/desktop-home.png)

The main navigation window provides access to all administration modules.

---

## Patients

![Patients](screenshots/patients.png)

Manage patient information and authorized persons, including personal data, contact details and permissions for medical documentation.

---

## Medical Employees

![Medical Employees](screenshots/employees.png)

Add, edit and remove medical employees.

---

## Medical Procedures

![Medical Procedures](screenshots/procedures.png)

Manage medical procedures and define their duration.

---

## Offices

![Offices](screenshots/offices.png)

Manage available clinic offices.

---

## Work Schedules

![Schedules](screenshots/schedules.png)

Create and edit employee work schedules.

---

## Appointments

![Appointments](screenshots/appointments.png)

Create appointments, display available time slots and prevent scheduling conflicts automatically.

---

# Web Application

The web application allows registered patients to book appointments online.

Only patients who have already been added to the database through the desktop application can make an appointment. The system verifies the patient's PESEL number and address before confirming the booking. If the patient is not found, the appointment is rejected.

## Home Page

![Home](screenshots/web-home.png)

The landing page introduces the booking process and allows patients to start scheduling an appointment.

---

## Select Medical Procedure

![Booking](screenshots/booking.png)

Patients select a medical procedure and view available medical employees qualified to perform it.

---

## Available Time Slots

![Available Slots](screenshots/available-slots.png)

The system automatically calculates and displays available appointment times based on employee work schedules and existing appointments.

---

## Appointment Confirmation

![Booking Form](screenshots/booking-form.png)

Patients confirm their appointment by entering their PESEL number and address.

---

## Booking Result

![Booking Result](screenshots/booking-result.png)

The application confirms that the appointment has been successfully booked and displays appointment details.

---

# Database

The project uses **SQL Server LocalDB** together with **Entity Framework Core (Code First)**.

Main entities:

- Patients
- Authorized Persons
- Medical Employees
- Medical Procedures
- Offices
- Work Schedules
- Appointments

The application automatically validates relationships between entities and prevents invalid appointments.

![Database](screenshots/database.png)

**Figure:** SQL Server LocalDB database with the main tables and sample records used by the application.
---

# Installation

## Requirements

- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB

## Steps

1. Clone the repository.

```bash
git clone https://github.com/yourusername/ClinicManagementSystem.git
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

4. Run Entity Framework migrations.

```powershell
Update-Database
```

5. Start either:

- ClinicManagement.Desktop
- ClinicManagement.Web

---

# Future Improvements

- User authentication
- User roles (Administrator / Receptionist / Doctor)
- Email appointment notifications
- Medical history
- PDF reports
- Dashboard with statistics

---

# Author

**Tetiana Zavada**

Economic Informatics Student

Developed as a university semester project using C#, .NET, Entity Framework Core and ASP.NET Core MVC.