This is a Blazor Server app template with
- EF Core with Postgres in the [Database](Database/) project
- [Radzen](https://blazor.radzen.com/) components
- [Bootstrap 6](https://getbootstrap.com/)

# Using the template

Install the template from the solution root, then create a solution in a separate directory:

```powershell
dotnet new install .
dotnet new ao-blazor-server -o ..\MyBlazorApp
```

Each generated solution gets a new user secrets ID, shared by `Web\Web.csproj` and `Database\DbFactory.cs`. No manual GUID update is needed. Add your development secrets to the generated Web project; the values are stored outside the source tree and are not copied from the template.

# Package management

NuGet package versions are managed centrally in `Directory.Packages.props`. Add or update package versions there, and add versionless `PackageReference` entries to the projects that use them.

# Database setup

The app uses PostgreSQL. From the root of your generated solution:

1. Install the .NET 11 SDK and start a PostgreSQL server. Create an empty database owned by a user that can create and alter tables, or use a user with permission to create the database and its tables.
2. Install the EF Core CLI tool if it is not already installed. Use a tool version matching the EF Core major version in `Directory.Packages.props`:

   ```powershell
   dotnet tool install --global dotnet-ef --version 11.0.0
   ```

   If it is already installed with a different version, use `dotnet tool update --global dotnet-ef --version 11.0.0` instead. Check the installation with `dotnet ef --version`.

3. Set the `Local` connection string in the Web project's user secrets, replacing the example values with your PostgreSQL details. Do not commit credentials to `appsettings.json`:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:Local" "Host=localhost;Port=5432;Database=MyBlazorApp;Username=your_user;Password=your_password" --project Web
   ```

   User secrets are not encrypted, and a password entered on the command line may be saved in shell history. Use development-only credentials.

4. Apply the existing migrations, then start the app:

   ```powershell
   dotnet ef database update --project Database --startup-project Database
   dotnet run --project Web
   ```

   The update creates the database if it does not exist and the PostgreSQL user has permission, then applies the migrations. Otherwise, create the database first. Review migrations and back up existing databases before applying changes outside development. For deployment, use credentials and a configuration method appropriate to your environment rather than development user secrets.

The [DbFactory](Database/DbFactory.cs) class is used for migrations. Both it and Web startup select a connection name from the first argument, then the `ConnectionName` configuration value, defaulting to `Local`. The factory reads `Web\appsettings.json` and the shared user secrets; Web startup also uses the normal ASP.NET Core configuration sources, including user secrets in Development. Set the connection string in the shared secrets for local migrations and development.

There's a [DbConnectionInfo](Web/DbConnectionInfo.cs) class that has the active connection name set in startup. You can inject this in any component to show the active db connection name.

Note also that I use a DbContextFactory instead of plain DbContext since that works better for Blazor. If you use an ordinary DbContext, you'll get a lot of threading errors. Using a DbContextFactory instead lets you control the DbContext lifecycle explicitly within your own `using` blocks.

# Bramblelog

I have my own cloud logging app called [Bramblelog](https://bramblelog.dev). The client package is included but not configured. You can enable it by adding a `Bramblelog` section to your configuration, either in dev secrets or appsettings.json. Example:

```json
"Bramblelog": {
  "ApplicationName": "YourAppName",
  "WebhookSecret": "whatever",
  "APIKey": "<your key>"
}
```

Bramblelog works like any `ILogger<T>` provider.

# Known Issues
- Dark mode support doesn't work in the Account/ pages.
- Account/Passkeys page doesn't work. Seems to be issue with ASP.NET Identity EF Core migration -- the `AspNetUserPasskeys` table is not created.
