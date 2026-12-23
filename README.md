# SCAIS

## Project layout

Open `SCAIS/SCAIS.slnx` in Visual Studio. The application starts in `SCAIS/Program.cs`.

- `SCAIS/Forms` groups screens by role, authentication and reports. Each form stays with its designer and resources.
- `SCAIS/Classes` contains domain objects, enums, models, dashboards, services, security, factories, observers and report builders.
- `SCAIS/Data` contains repositories, report history and the active typed DataSet.
- `SCAIS/Navigation`, `SCAIS/Presenters` and `SCAIS/UI` contain navigation, presentation logic and shared controls.
- `Database` contains schema, seed and migration scripts. Review the standalone scripts in `Database/Queries` before use.
- `Archive` preserves superseded files and upgrade logs outside the build.

Local database files remain beside the project when present. Building without those files still requires a configured SQL Server database to run the app.

## Curriculum placement migration

The curriculum year and term are planning guidance, not eligibility rules.
The seed's two-year durations and placements are approved development examples,
not the official BIT curriculum.

### Administrator setup

After building SCAIS, stop the program and run the following from the repository
root in Windows PowerShell:

```powershell
.\Database\ConfigureCurriculumPlacements.ps1
```

The helper reads the built executable's actual connection string, identifies the
attached file, asks for confirmation, verifies a SQL Server backup in Documents,
then runs the team's existing migration. It stops if the schema is already
installed, partial or from the retired migration. It never reseeds the database.
If extra test curriculum records require a mapping, review them before adding
explicit placements; the team migration rolls back rather than guessing.

Do not execute `SCAIS_AdminCurriculumMigration.sql` (the retired sequential-term
migration). A source MDF can overwrite a runtime MDF after a Clean/Rebuild; keep
the verified backup and check the connection before rerunning the helper.

### Manual migration

On Windows, back up the existing database first. In SQL Server Management
Studio, connect to `(localdb)\MSSQLLocalDB` and select the database used by
the application. Open `Database/Migrate_Curriculum_Placements.sql`, verify the
selected database in the query toolbar, and execute it once. Do not run the
schema or seed scripts against an existing database.

Close SCAIS before migrating. Use the query below to confirm that the selected
database is attached to the `.mdf` file the application will use. If Visual
Studio copies a different database file to the output directory, migrate the
intended copy and ensure it is not replaced on the next build.

```sql
SELECT DB_NAME() AS DatabaseName, name, physical_name
FROM sys.database_files;
```

The migration maps matching seeded curriculum IDs, specialization names and
course IDs/codes. If other entries exist, it stops and rolls back. Add explicit
rows for the unmapped IDs to `#Durations` and `#Placements` at the indicated
location in the script, then run it again. Each year must be within its
curriculum's positive duration, and each term must be 1 or 2. A partially
migrated database is rejected; investigate it before retrying.

After migration, verify the rows:

```sql
SELECT CurriculumID, SpecializationID, DurationYears FROM dbo.Curriculum;
SELECT CurriculumID, CourseID, RecommendedYear, RecommendedTerm
FROM dbo.CurriculumCourse ORDER BY CurriculumID, RecommendedYear, RecommendedTerm, CourseID;
```

For a new empty database, run `Database/SCAIS_Schema.sql` followed by
`Database/SCAIS_Seed.sql` instead of the migration.

The checked-in typed DataSets have not been regenerated. Their curriculum
TableAdapters do not expose the new columns and their existing insert commands
cannot insert curriculum rows into the new non-null schema. Update the DataSet
and TableAdapters in the Visual Studio designer before using those write paths;
do not treat the old adapters as supporting the new fields. Existing progress,
dashboard and eligibility queries continue to use their existing columns and
do not apply the placement guidance as an eligibility requirement.


### Administrator curriculum flow

Catalog specialization links determine eligible choices, while curriculum
membership determines recommended placements. Adding a link does not
automatically schedule a course. Removing a placement does not delete the course
or its track link. Course category and credits are read from the catalog. Changes
to a semester are staged until Save curriculum. Add year persists its empty
semesters immediately; cancel discards only the current semester's unsaved edits.
The Add course selector displays available offerings for the selected academic year
and the semester being edited. This calendar filter does not determine the
recommended study year. Saving an offering makes it available; existing unavailable
records remain unavailable until an administrator explicitly saves or removes them.
The existing IsAvailable field remains a student eligibility rule.

The `CreateCurriculum` and `UpdateCurriculum` service methods accept
`List<CurriculumCourse>` and an `offeringYears` dictionary mapping each new or
moved course ID to its selected academic year. Creation starts with one study
year; updating also accepts `durationYears`. Existing unchanged placements do
not need an entry in the dictionary.
