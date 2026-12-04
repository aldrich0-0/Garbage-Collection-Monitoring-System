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

How it works
1. From launch to dashboard
Program.cs ──> WelcomeForm ──> LoginForm ──> role check ──┬─> UserDashboardForm      (Resident)
                  │                │                      ├─> OfficialDashboardForm  (Municipal Official)
                  └─> RegisterForm ┘                      └─> DriverDashboardForm    (Collection Driver)
Program.cs tests the MySQL connection and shows a warning if the database is unreachable, then opens the welcome screen.
LoginForm hashes the typed password (SHA-256) and looks up the username and hash in the User table.
On success the user's details are stored in a Session object (name, role, barangay), and the welcome screen opens the dashboard that matches the role.
Log out closes the dashboard and returns to the welcome screen.

All three dashboards inherit from DashboardBaseForm, which provides the sidebar, top bar, Schedule view, History view and the 15-second auto-refresh. Each role form only adds what is different.

2. What each role can do
	Schedule	History	Add / Edit	Delete	Update status
Resident (own barangay only)	view	view	-	-	-
Municipal Official	view	view	yes	yes	-
Collection Driver	view	view	-	-	own batches
3. Life of a collection batch
 Scheduled ──> Ongoing ──> Completed
     │            │
     └────────────┴──────> Missed
An official creates a batch, which starts as Scheduled.
The assigned driver picks the batch in Assigned Batches and submits a new status. The Schedule row is updated immediately and a note such as Ongoing on 2026-11-18 07:42 is written to its History column.
Scheduled and Ongoing batches appear under Upcoming collections. Completed and Missed batches move to Collection history.
Only Scheduled and Ongoing batches can be edited. Completed and Missed batches are kept as records, and officials can only delete them.
4. What happens in the database
Action	Tables touched	Notes
Create batch	Place, Garbage, Garbage_Collectors, Schedule	Reuses an existing place or category row if one matches, otherwise inserts it. Batch ID is the next BCH-####.
Edit batch	same four tables	The Schedule row is locked while saving, so a driver's status change at the same moment is not overwritten.
Delete batch	Schedule, Garbage_Collectors	Shared Place and Garbage rows are kept because other batches may use them.
Update status	Schedule	Sets Status and History.
Register / Login	User	Passwords are stored as SHA-256 hashes.

Create, edit and delete each run in one transaction, so a failure part-way rolls everything back and never leaves half-saved data.

5. Refreshing and searching
Every dashboard reloads its grids every 15 seconds, and immediately after any create, edit, delete or status update.
The search box filters the loaded rows on screen by batch ID, date, category, driver, location or status. Your selected row stays selected across refreshes.
6. Security notes
All SQL uses parameters, never string concatenation, to prevent SQL injection.
Passwords are hashed, never stored as plain text.
Edit and delete actions are shown and accepted only for the Municipal Official role.
The default root account with no password is for local XAMPP testing only. Use a dedicated MySQL user with a password for anything beyond that.
Project structure
DatabaseConnection.cs      MySQL helper (parameterized queries, password hashing)
Models.cs                  Session, data models, ScheduleRepository (Create/Read/Update/Delete)
Theme.cs, CustomControls.cs  Colors, fonts, rounded panels and buttons
ScheduleGrid.cs, ScheduleView.cs  Shared styled schedule grid and view
WelcomeForm / LoginForm / RegisterForm
DashboardBaseForm          Shared sidebar, top bar, Schedule and History
UserDashboardForm / OfficialDashboardForm / DriverDashboardForm
database.sql               Schema + sample data
Troubleshooting
Problem	Fix
"Could not connect to MySQL" on launch	Start MySQL in the XAMPP Control Panel, and check that the connection string in DatabaseConnection.cs matches your setup.
Login says "Incorrect username or password" for a test account	Re-import database.sql. The sample passwords are hashed by the SQL script itself.
Build errors about MySql.Data	Right-click the solution, choose Restore NuGet Packages, and make sure the project targets .NET 8.
Grids are empty	Make sure database.sql imported without errors. Residents only see batches in their own barangay.
Warnings about nullable types	They are harmless. The project sets <Nullable>disable</Nullable>.
Design

Deep green sidebar (#0A1914), mint accents (#A9DFCA), white cards on a light gray background (#F4F7F6), Segoe UI typography.

Roadmap
Status editing and audit log for officials
Printable collection reports
Notifications for residents when a batch is Ongoing or Missed
