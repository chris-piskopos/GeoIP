
### Intro  
All commands must be executed from the root of your project.

### Add new migration
1) dotnet ef migrations add MigrationName -c YourDBContext -o YourDirectory -s ../Path/To/StartupProj  
(MigrationName ← name of the migration)  
###### Example:  
dotnet ef migrations add Initial -c DataContext -o Migrations/Default

### Remove most recent migration
dotnet ef migrations remove -s ../Path/To/StartupProj

### Update the database to the latest migration
dotnet ef database update -s ../Path/To/StartupProj
^ this must only ever be used to update your own local database
###### Example:  
dotnet ef database update -c DataContext

### Generate idempotent script
dotnet ef migrations script -v -i \
-o ./scripts/idempotent.sql \
-s ../Path/To/StartupProj
###### Examples:
dotnet ef migrations script -v -i -o Scripts/0001_Initial.sql
dotnet ef migrations script -i -o Scripts/20220206_Initial.sql

### Switches
-v ← verbose console output
-o ← path to where generated script file is placed
-i ← makes the script idempotent
-s ← Path to startup project (e.g. ASP.NET web app .csproj)

### Reset Migrations (steps):
1. Remove the _MigrationHistory table from the Database.
2. Remove the individual migration files in your project's Migrations folder.
3. Add initial migration (ex.: dotnet ef migrations add Initial -c DataContext -o Migrations/Default).
4. Put a return at the top of the code inside of the Up method in the Initial Migration like this: return;
OR Comment out the code inside of the Up method in the Initial Migration.
5. Update the database (ex.: dotnet ef database update -c DataContext). It does nothing but creates Migration Entry.
6. Remove the return; in the Initial method
OR Remove comments in the Initial method.

You've now essentially reset the schema to the latest version.

### Tools
###### Install: dotnet tool install --global dotnet-ef
###### Update: dotnet tool update --global dotnet-ef

Entity Framework Core tools (.NET Core CLI): https://docs.microsoft.com/en-us/ef/core/cli/dotnet
