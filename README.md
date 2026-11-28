# BYUNotes

A Note taking app for BYU-I students to take their academic notes

## Authentication and Existing Data Migration

BYUNotes uses ASP.NET Core Identity for authentication.
Notes and labels are associated with individual user accounts.

### Updating an Existing Database

1. Open a terminal from the root of the repository.
2. Navigate to the BYUNotes.Web project:

   ```bash
   cd BYUNotes.Web
   ```

3. Apply the latest Entity Framework migrations:

   ```bash
   dotnet ef database update
   ```

The `AddUserOwnership` migration creates a default legacy user
and assigns all existing notes and labels to that account.

Legacy account information:

- Email: `legacy@byunotes.local`
- User ID: `00000000-0000-0000-0000-000000000001`
- Password: Not configured

The legacy account exists to preserve existing data during
the migration. It is not intended for direct login.

### Accessing Existing Notes and Labels (Optional)

If you would like to retain access to your existing local
notes and labels, follow the steps below.

#### 1. Register a New Account

From the BYUNotes.Web folder, run the application:

```bash
dotnet run
```

Open the application in your browser and register a new
user account.

Stop the application using `Ctrl+C` before modifying
the database.

#### 2. Prepare the SQLite Database

From the root of the repository, navigate to the project
folder if you are not already there:

```bash
cd BYUNotes.Web
```

Verify that the database file exists:

```bash
dir *.db
```

Back up the database before making any changes.

If SQLite is not installed, download the SQLite
command-line tools from:

https://www.sqlite.org/download.html

Add the directory containing `sqlite3.exe` to your PATH.

#### 3. Update the SQL Script

Open the existing `transfer-legacy-data.sql` file located
in the BYUNotes.Web folder.

Replace all occurrences of `your-email@example.com` with
the email address you used to register your account.

Save the file.

#### 4. Open the SQLite Database

From the BYUNotes.Web folder, run:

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

### Current Authentication Limitations

- Email confirmation is not required to register or log in.
- An email delivery service has not been configured.
- Forgot Password and email-based password recovery are
  not currently functional.

### Additional Notes

Transferring legacy data is optional and intended for
local development databases only.

If you do not need your existing data, simply register
a new account and start with an empty dashboard.

The legacy account does not have a password and cannot
be used for direct password-based login.

## TODO Extra

There are several different note-taking styles, and each works better for different situations, whether you're studying, attending lectures, organizing projects, or preparing for exams.
Here are 8 popular styles, with examples of what they look like.

1. Cornell Notes
   Como Fazer Anotações Eficientes em Reuniões: Guia Rápido

Divides your page into three sections: main notes, questions or keywords, and a summary.
Best for: College lectures, studying, and exam preparation.
Advantage: Makes reviewing and testing yourself easier. 2. Outline Method
Six Top Note Taking Strategies for College Students - Exam Study Expert

Organizes information using headings, subheadings, and indented bullet points.
Best for: Structured lectures, textbook chapters, and meeting notes.
Advantage: Easy to read, organize, and search. 3. Mind Mapping
Tips Membuat Nota Ringkas & Efektif: Teknik Belajar Paling Power!

Starts with a central topic and branches into related ideas.
Best for: Brainstorming, planning projects, and understanding relationships between concepts.
Advantage: Helps visual learners connect ideas. 4. Charting Method
Charting Method - Ms. Liew's Class

Uses tables with columns and rows to compare information.
Best for: Comparing theories, historical events, definitions, and research studies.
Advantage: Makes differences and similarities easy to identify. 5. Boxing Method
Six Top Note Taking Strategies for College Students - Exam Study Expert

Groups related information into separate visual boxes.
Best for: Digital notes, tablets, and reviewing multiple topics.
Advantage: Keeps information visually organized. 6. Sentence Method
11 Note-Taking Strategies That Help Students Learn

Records each new idea as a separate sentence or numbered statement.
Best for: Fast-paced lectures and meetings.
Advantage: Quick to write without worrying about formatting. 7. Flow Notes
Step 2: Preparing #Sketchnotes for Format, Flow, and Materials

Uses arrows, diagrams, short explanations, and connections to show how ideas develop.
Best for: Processes, programming concepts, and cause-and-effect relationships.
Advantage: Focuses on understanding rather than copying everything. 8. Zettelkasten Method
How to Actually Read a Hard Book: Adler's Four Levels Updated for 2026 — Scholia
