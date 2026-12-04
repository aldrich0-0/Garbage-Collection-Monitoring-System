Garbage Collection Monitoring System

A Windows Forms desktop app that helps a barangay coordinate waste collection. Residents check upcoming pickups, municipal officials create and manage schedules, and collection drivers report progress in real time. Built with C# (.NET 8) and MySQL.

Features

Resident

View upcoming collections for their own barangay
Browse history of completed and missed collections
Search by batch ID, date, category, driver or location, and filter by status

Municipal Official

Everything a resident can see, across all barangays
Create a collection batch (auto-incremented Batch ID, area, category, driver, date, start time)
Update Scheduled or Ongoing batches
Delete batches, with a confirmation dialog before anything is removed

Collection Driver

Schedule, Assigned Batches and History tabs
Update a batch status (Scheduled, Ongoing, Completed, Missed); the change is saved to MySQL immediately

General

Role-based sign-in that routes each user to their own dashboard
Account registration with an auto-generated User ID (e.g. USR-2026-00041)
Grids refresh automatically every 15 seconds
Passwords stored as SHA-256 hashes; all queries are parameterized
Tech stack
Layer	Technology
UI	Windows Forms, custom-drawn controls (rounded cards, pill badges)
Language	C# / .NET 8
Database	MySQL (XAMPP + phpMyAdmin) via MySql.Data
Database

Five tables: Place, Garbage, Garbage_Collectors, Schedule, User. Creating or editing a batch touches several of them, so those operations run inside a transaction.

Getting started
Install XAMPP and start MySQL (and Apache for phpMyAdmin).
In phpMyAdmin, open the Import tab and import database.sql. This creates garbage_collection_db with sample data.
Open the project in Visual Studio (.NET 8 workload) and restore NuGet packages (MySql.Data).
If your MySQL setup differs from the XAMPP default, edit the connection string in DatabaseConnection.cs:
Server=localhost;Database=garbage_collection_db;Uid=root;Pwd=;
Press F5 to run.
Test accounts
Role	Username	Password
Resident	juan.resident	Resident123!
Municipal Official	maria.official	Official123!
Collection Driver	marco.driver	Driver123!

These are sample credentials for local testing only. Change or remove them before any real deployment.

Project structure
DatabaseConnection.cs      MySQL helper (parameterized queries, password hashing)
Models.cs                  Session, data models, ScheduleRepository (Create/Read/Update/Delete)
Theme.cs, CustomControls.cs  Colors, fonts, rounded panels and buttons
ScheduleGrid.cs, ScheduleView.cs  Shared styled schedule grid and view
WelcomeForm / LoginForm / RegisterForm
DashboardBaseForm          Shared sidebar, top bar, Schedule and History
UserDashboardForm / OfficialDashboardForm / DriverDashboardForm
database.sql               Schema + sample data
Design

Deep green sidebar (#0A1914), mint accents (#A9DFCA), white cards on a light gray background (#F4F7F6), Segoe UI typography.

Roadmap
Status editing and audit log for officials
Printable collection reports
Notifications for residents when a batch is Ongoing or Missed
