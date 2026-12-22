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
