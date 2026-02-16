---
description: Add a new EF Core migration and update the database
---

1. Ask the user for the migration name (e.g., "AddSearchFields")
// turbo
2. Run `dotnet ef migrations add <MigrationName>` from `c:\Users\edavies\Documents\Doc Request Form\DesktopApp`
3. If the migration creation fails, report errors
// turbo
4. Run `dotnet ef database update` from `c:\Users\edavies\Documents\Doc Request Form\DesktopApp`
5. If the update fails, report errors. Otherwise confirm the migration was applied successfully.
