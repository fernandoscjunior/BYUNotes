# BYUNotes

### Student Note-Taking and Academic Organization Application

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Blazor](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4)
![C%23](https://img.shields.io/badge/C%23-Programming-239120)
![SQLite](https://img.shields.io/badge/Database-SQLite-003B57)
![Bootstrap](https://img.shields.io/badge/Bootstrap-UI-7952B3)

**Brigham Young University-Idaho**

**CSE 325 - Group Software Development Project | 2026**

## Project Overview

BYUNotes is a web-based application designed to help students
create, organize, review, and export their academic notes.

The application supports different note-taking methods, allowing
students to organize information according to their individual
learning preferences. It was developed primarily for BYU-Idaho
students but can also benefit other university students and
individuals looking to improve their study habits.

## Development Team

- Merari Flores
- Stacy Ann M. Yarrington
- Thomas Jordan Garcia
- Fernando da Silva Costa Junior
- Dany Josue Jimenez Gonzalez

## Project Resources

- [GitHub Repository](https://github.com/fernandoscjunior/BYUNotes)
- [Trello Project Board](https://trello.com/b/jPlt5Uvb/cse325-blazor-group-project)
- Live Application: Final deployment URL pending verification.
- Project Demonstration: Final group video pending.

## Table of Contents

- [Key Features](#key-features)
- [Supported Note-Taking Methods](#supported-note-taking-methods)
- [Technology Stack](#technology-stack)
- [Application Architecture](#application-architecture)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [User Guide](#user-guide)
- [Authentication and Security](#authentication-and-security)
- [Testing and Quality Assurance](#testing-and-quality-assurance)
- [Team Contributions](#team-contributions)
- [Known Limitations and Future Enhancements](#known-limitations-and-future-enhancements)
- [Database Migration and Legacy Data](#database-migration-and-legacy-data)

## Key Features

- User registration, login, logout, and account management.
- Create, read, update, and delete notes (CRUD).
- Six different note-taking methods.
- Organization by academic subjects and colored labels.
- Search and filtering functionality.
- Note export functionality.
- Persistent SQLite database storage.
- User-specific note and label ownership.
- Responsive application layout and navigation.
- Help & Instructions page with practical examples and FAQs.

## Supported Note-Taking Methods

| Method          | Description                                          | Recommended Use                      |
| --------------- | ---------------------------------------------------- | ------------------------------------ |
| Text Notes      | Traditional free-form notes.                         | General notes and quick ideas.       |
| Cornell Notes   | Divides information into notes, cues, and summaries. | Lectures and exam preparation.       |
| Outline Notes   | Organizes information into hierarchical topics.      | Structured lectures and textbooks.   |
| Mind Mapping    | Visually connects related ideas and concepts.        | Brainstorming and visual learning.   |
| Charting Notes  | Organizes information into rows and columns.         | Comparing concepts and information.  |
| Sentence Notes  | Records individual ideas as separate statements.     | Fast-paced lectures and discussions. |
| Flashcard Notes | Create flashcards for individual facts.              | Quiz yourself on information.        |

Detailed instructions and examples are available through
the application's Help & Instructions page.

## Technology Stack

| Technology                   | Purpose                                             |
| ---------------------------- | --------------------------------------------------- |
| .NET 8                       | Application development platform.                   |
| C#                           | Primary programming language.                       |
| ASP.NET Core                 | Web application framework.                          |
| Blazor Interactive Server    | Interactive web application development.            |
| Razor Components             | Reusable user interface components.                 |
| HTML5, CSS3, and Bootstrap   | Application styling and responsive design.          |
| JavaScript                   | Browser-side functionality, including mind mapping. |
| Entity Framework Core 8.0.28 | Database access and migrations.                     |
| ASP.NET Core Identity 8.0.28 | Authentication and account management.              |
| SQLite                       | Persistent relational database.                     |
| NuGet and .NET CLI           | Dependency and application management.              |
| Git and GitHub               | Version control and collaboration.                  |
| Trello                       | Project planning and task management.               |
| Visual Studio Code           | Development environment.                            |
| Render                       | Cloud hosting platform.                             |

## Application Architecture

BYUNotes uses Blazor Interactive Server with reusable Razor
components, application services, ASP.NET Core Identity,
and Entity Framework Core.

```mermaid
flowchart TD
    A[User and Web Browser] --> B[Blazor Interactive Server]
    B --> C[Razor Components]
    C --> D[Application Services]
    C --> E[ASP.NET Core Identity]
    D --> F[Entity Framework Core]
    E --> F
    F --> G[(SQLite Database)]
```

### Application Services

| Service            | Responsibility                                |
| ------------------ | --------------------------------------------- |
| NoteService        | Note management and related operations.       |
| ExportNoteService  | Note export functionality.                    |
| CurrentUserService | Current user information and account context. |

The application uses `NotesDbContext` and a database context
factory to manage database operations.

Pending database migrations are automatically applied
when the application starts.

## Project Structure

```text
BYUNotes/
|
|-- BYUNotes.Web/
|   |-- Components/
|   |   |-- Account/
|   |   |-- Layout/
|   |   |-- Pages/
|   |   |   |-- Notes/
|   |   |   |-- Home.razor
|   |   |   |-- Help.razor
|   |   |   |-- Error.razor
|   |   |-- App.razor
|   |   |-- Routes.razor
|   |   |-- _Imports.razor
|   |-- Data/
|   |-- Migrations/
|   |-- Models/
|   |-- Properties/
|   |-- Services/
|   |-- wwwroot/
|   |-- Program.cs
|   |-- BYUNotes.Web.csproj
|   |-- appsettings.json
|   |-- appsettings.Development.json
|   |-- transfer-legacy-data.sql
|
|-- .gitignore
|-- package-lock.json
|-- README.md
```

The `Notes` folder contains the individual note-taking
components, the note editor panel, and the notes list panel.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Git](https://git-scm.com/)
- [Visual Studio Code](https://code.visualstudio.com/)
  or another compatible development environment.
- A modern web browser.

### 1. Clone the Repository

```bash
git clone https://github.com/fernandoscjunior/BYUNotes.git
cd BYUNotes
```

### 2. Restore Dependencies

```bash
dotnet restore BYUNotes.Web/BYUNotes.Web.csproj
```

### 3. Build the Application

```bash
dotnet build BYUNotes.Web/BYUNotes.Web.csproj
```

### 4. Run the Application

```bash
dotnet run --project BYUNotes.Web/BYUNotes.Web.csproj
```

Open the localhost URL displayed in the terminal.

The application automatically applies pending database
migrations during startup.

To stop the application, press `Ctrl+C` in the terminal.

## User Guide

1. Open BYUNotes and register a new account.
2. Log in using your account credentials.
3. Create a new note from the dashboard.
4. Select your preferred note-taking method.
5. Enter a title and note content.
6. Organize your notes using subjects and labels.
7. Use search and filtering to locate existing notes.
8. Edit, delete, or export notes as needed.

For detailed instructions, practical examples, and frequently
asked questions, select **Help & Instructions** from the
application's navigation menu.

## Authentication and Security

BYUNotes uses ASP.NET Core Identity for authentication
and user account management.

Notes and labels are associated with individual user accounts.

Security and error-handling features include:

- Identity cookie authentication.
- User-specific data ownership.
- Registration and login validation.
- Antiforgery middleware.
- HTTPS redirection.
- Production exception handling.
- Detailed server errors restricted to development mode.

Personal account information, sensitive configuration values,
and local database files should not be committed to GitHub.

## Testing and Quality Assurance

During development, team members performed functional testing,
integration testing, debugging, and regression testing.

Development testing included:

- User registration, login, and logout.
- Note creation and deletion.
- Text and Cornell note functionality.
- Database persistence.
- Empty dashboard functionality.
- Help page navigation and interactive elements.
- Desktop and mobile layout testing.

An issue affecting newly registered users with empty dashboards
was identified and corrected. Regression testing verified that
users could access an empty dashboard and create their first note.

### Final Application Review

The final integrated application should be verified for:

- Authentication and authorization.
- Complete CRUD functionality.
- All supported note-taking methods.
- Search, subjects, labels, and filtering.
- Note export functionality.
- Database persistence and error handling.
- Responsive design and consistent navigation.
- Accessibility and performance.
- Cloud deployment functionality.

The project aims to follow established web development
standards and WCAG Level AA accessibility guidelines.

Recommended verification tools include Google Lighthouse,
axe DevTools, HTML and CSS validators, and browser
developer tools.

Final accessibility and performance results are pending
verification of the integrated application.

## Team Contributions

| Team Member                    | Primary Contributions                                                                                                                                                                                        |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Merari Flores                  | Trello board creation, project organization, initial login and registration forms, input validation, dashboard bug correction, Help & Instructions page, navigation integration, testing, and documentation. |
| Stacy Ann M. Yarrington        | Authentication, authorization, ASP.NET Core Identity integration, database integration, account management, and note focus functionality.                                                                    |
| Thomas Jordan Garcia           | Note-taking methods, note editor functionality, formatting, visual presentation, and instructional features.                                                                                                 |
| Fernando da Silva Costa Junior | Original project concept, application design, layout, navigation, and dashboard component refactoring.                                                                                                       |
| Dany Josue Jimenez Gonzalez    | Note organization by subjects and labels, searching, and filtering.                                                                                                                                          |

The team used Trello to organize requirements, assign tasks,
and track progress. GitHub branches and pull requests were
used to manage and integrate individual contributions.

## Known Limitations and Future Enhancements

### Current Limitations

- Email confirmation is not required to register or log in.
- An email delivery service has not been configured.
- Forgot Password and email-based password recovery are
  not currently functional.

### Potential Future Enhancements

- Flashcards for studying and reviewing information.
- Additional note-taking methods, including Boxing,
  Flow Notes, and Zettelkasten.
- Textbook and academic resource organization.
- Reordering Cornell note cues.
- Student networking and collaboration.
- Email confirmation and password recovery.
- Automated source code formatting.
- Additional accessibility and usability improvements.

These features are potential future enhancements and are
not presented as completed functionality.

## Database Migration and Legacy Data

The application automatically applies pending Entity Framework
Core migrations during startup.

Existing local notes and labels created before authentication
was introduced can optionally be transferred to a registered
user account.

<details>
<summary><strong>View detailed database migration and legacy data instructions</strong></summary>

### Updating an Existing Database

Developers can manually apply migrations using the
Entity Framework Core CLI.

If the EF Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef --version 8.0.28
```

From the repository root, navigate to the application folder:

```bash
cd BYUNotes.Web
```

Apply the latest migrations:

```bash
dotnet ef database update
```

The `AddUserOwnership` migration creates a default legacy
user and assigns existing notes and labels to that account.

Legacy account information:

- Email: `legacy@byunotes.local`
- User ID: `00000000-0000-0000-0000-000000000001`
- Password: Not configured

The legacy account exists to preserve existing data during
the migration. It is not intended for direct login.

### Accessing Existing Notes and Labels (Optional)

#### 1. Register a New Account

From the `BYUNotes.Web` folder, run:

```bash
dotnet run
```

Open the application in your browser and register a new
user account.

Stop the application using `Ctrl+C` before modifying
the database.

#### 2. Prepare the SQLite Database

From the repository root, navigate to the project folder
if you are not already there:

```bash
cd BYUNotes.Web
```

Verify that the database file exists:

```bash
dir *.db
```

Back up the database before making any changes.

If SQLite is not installed, download the SQLite command-line
tools from:

https://www.sqlite.org/download.html

Add the directory containing `sqlite3.exe` to your PATH.

#### 3. Update the SQL Script

Open the existing `transfer-legacy-data.sql` file located
in the `BYUNotes.Web` folder.

Replace all occurrences of `your-email@example.com` with
the email address you used to register your account.

Save the file.

#### 4. Open the SQLite Database

From the `BYUNotes.Web` folder, run:

```bash
sqlite3 byunotes.db
```

You should now see the `sqlite>` prompt.

Verify that you have opened the correct database:

```sql
.tables
```

You should see tables including `AspNetUsers`, `Notes`,
and `Labels`.

Verify that your registered account exists:

```sql
SELECT Id, Email FROM AspNetUsers;
```

#### 5. Execute the SQL Script

From the `sqlite>` prompt, run:

```sql
.read transfer-legacy-data.sql
```

The `.read` command executes the entire SQL script without
requiring you to paste each statement into the terminal.

If the script reports an error, do not continue until
the error has been resolved.

#### 6. Verify Data Ownership

Verify note ownership:

```sql
SELECT u.Email, COUNT(n.Id) AS NoteCount
FROM AspNetUsers u
LEFT JOIN Notes n ON n.UserId = u.Id
GROUP BY u.Id, u.Email;
```

Verify label ownership:

```sql
SELECT u.Email, COUNT(l.Id) AS LabelCount
FROM AspNetUsers u
LEFT JOIN Labels l ON l.UserId = u.Id
GROUP BY u.Id, u.Email;
```

Your existing notes and labels should now belong to your
registered account.

#### 7. Restart the Application

Exit SQLite:

```sql
.quit
```

Restart the application:

```bash
dotnet run
```

Log in with your registered account. Your existing notes
and labels should now be available.

#### 8. Clean Up

Restore the original placeholder email address in
`transfer-legacy-data.sql` before committing any changes.

Do not commit your personal email address or local
SQLite database to the repository.

### Additional Notes

Transferring legacy data is optional and intended for
local development databases only.

If you do not need your existing data, simply register
a new account and start with an empty dashboard.

The legacy account does not have a password and cannot
be used for direct password-based login.

</details>

---

**BYUNotes - Helping students organize their knowledge and
develop effective study habits.**
