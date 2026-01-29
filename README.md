C971 Term Tracker App
A .NET MAUI mobile application for managing academic terms, courses, and assessments.
Built using MVVM, dependency injection, SOLID principles, and local SQLite persistence.

📱 Overview
The Term Tracker App allows students to organize their academic progress by managing:

Terms (up to 6 courses each)

Courses (with instructor info, notes, and status)

Assessments (Objective & Performance, max 2 per course)

Notifications for course start/end dates and assessment due dates

Notes sharing via the device’s native share sheet

This project fulfills all requirements for WGU C971 – Mobile Application Development.

🏗️ Architecture
The app is built using:

✔ .NET MAUI
Cross‑platform UI for Android, iOS, Windows, and macOS.

✔ MVVM (Model–View–ViewModel)
Using CommunityToolkit.Mvvm for observable properties and commands.

✔ Dependency Injection
All repositories, services, and ViewModels are registered in MauiProgram.cs.

✔ SOLID Principles
A dedicated IAppNotificationService abstracts all notification logic, keeping ViewModels clean and testable.

✔ SQLite Local Database
Data persistence handled through repository classes and a shared AppDatabase.

🗂️ Features
📅 Term Management
Add, edit, delete terms

View term details

Limit of 6 courses per term

📘 Course Management
Add, edit, delete courses

Instructor contact information

Course notes with share functionality

Status picker (In Progress, Completed, Dropped, Plan to Take)

Start and end dates

Notification toggles

📝 Assessment Management
Add, edit, delete assessments

Two types: Objective & Performance

Max 2 assessments per course

Start and due dates

Notification toggles

🔔 Notifications
Implemented using a SOLID‑compliant notification service:

Course start date alerts

Course end date alerts

Assessment due date alerts

“Today” notifications fire after 5 seconds

Future notifications are scheduled

Notifications cancel automatically when items are deleted

📤 Notes Sharing
Share course notes using the device’s native share sheet

🧪 C6 Seed Data
A dedicated DatabaseInitializer service seeds evaluation data on first launch:

Term: Spring 2026

Course: Mobile Application Development

Instructor: Anika Patel

Phone: 555‑123‑4567

Email: anika.patel@strimeuniversity.edu

Assessments:

Objective Assessment

Performance Assessment

This ensures evaluators have immediate data to work with.

📁 Project Structure
Code
├── Models/
│   ├── Term.cs
│   ├── Course.cs
│   └── Assessment.cs
│
├── ViewModels/
│   ├── TermListViewModel.cs
│   ├── TermDetailViewModel.cs
│   ├── AddTermViewModel.cs
│   ├── CourseDetailViewModel.cs
│   ├── CourseEditViewModel.cs
│   ├── AssessmentDetailViewModel.cs
│   └── AssessmentEditViewModel.cs
│
├── Views/
│   ├── TermListPage.xaml
│   ├── TermDetailPage.xaml
│   ├── AddTermPage.xaml
│   ├── CourseDetailPage.xaml
│   ├── CourseEditPage.xaml
│   ├── AssessmentDetailPage.xaml
│   └── AssessmentEditPage.xaml
│
├── Services/
│   ├── IAppNotificationService.cs
│   ├── AppNotificationService.cs
│   └── DatabaseInitializer.cs
│
├── Repositories/
│   ├── ITermRepository.cs
│   ├── ICourseRepository.cs
│   ├── IAssessmentRepository.cs
│   ├── TermRepository.cs
│   ├── CourseRepository.cs
│   └── AssessmentRepository.cs
│
└── App.xaml / AppShell.xaml / MauiProgram.cs
🚀 Getting Started
Prerequisites
.NET 8 SDK

Visual Studio 2022 with MAUI workload

Android Emulator or physical device

Run the App
Clone the repository

Open the solution in Visual Studio

Restore NuGet packages

Deploy to Android emulator or device

The app will automatically seed evaluation data on first launch.

🧩 Technologies Used
.NET MAUI

SQLite

CommunityToolkit.Mvvm

Plugin.LocalNotification

Dependency Injection

MVVM Architecture

🧑‍💻 Author
Scott Williams  
C971 – Mobile Application Development
WGU College of IT
