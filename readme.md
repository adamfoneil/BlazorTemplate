This is a Blazor Server app template with
- EF Core with Postgres in the [Database](Database/) project
- [Radzen](https://blazor.radzen.com/) components
- [Bootstrap 6](https://getbootstrap.com/)

# About the database

The [DbFactory](Database/DbFactory.cs) class is needed for migrations. It has a `GetConnectionString` method used both by the `DbFactory` class and Web app startup. In particular, it looks at the startup `string[] args` to determine the connection name to use. If not specified, it uses a connection string called `Local`.
