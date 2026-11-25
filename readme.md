This is a Blazor Server app template with
- EF Core with Postgres in the [Database](Database/) project
- [Radzen](https://blazor.radzen.com/) components
- [Bootstrap 6](https://getbootstrap.com/)

When using for the first time, remove the `UserSecretsId` element from the `Web.csproj` file so it can regenerate. After you regenerate the secrets file in the Web project, update the [guid](https://github.com/adamfoneil/BlazorTemplate/blob/f9cf13404c6fcba932fcc688b6135c358ba5a624/Database/DbFactory.cs#L11) referenced here. This way, you can use secrets in your DbContext factory without committing in source.

# Package management

NuGet package versions are managed centrally in `Directory.Packages.props`. Add or update package versions there, and add versionless `PackageReference` entries to the projects that use them.

# About the database

The [DbFactory](Database/DbFactory.cs) class is needed for migrations. It has a `GetConnectionInfo` method used both by the `DbFactory` class and Web app startup. In particular, it looks at the startup `string[] args` followed by a `ConnectionName` config value. If neither is set, it uses a connection string called `Local`.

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
