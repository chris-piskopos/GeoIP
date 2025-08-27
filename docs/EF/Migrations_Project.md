###### Intro  
All commands must be executed from the root folder (Git Repository).


###### [MSSQL]

###### Add new migration
dotnet ef migrations add Initial -c AppDbContext -o Migrations --project ./src/Platform.Api --startup-project ./src/Platform.Api

###### Remove most recent migration
dotnet ef migrations remove -c AppDbContext -o Migrations --project ./src/Platform.Api --startup-project ./src/Platform.Api

###### Unapply last migration (Remove from database)
dotnet ef database update {PreviousMigrationName} -c AppDbContext -o Migrations --project ./src/Platform.Api --startup-project ./src/Platform.Api

###### Apply migrations (Update the database)
dotnet ef database update -c AppDbContext -o Migrations --project ./src/Platform.Api --startup-project ./src/Platform.Api
