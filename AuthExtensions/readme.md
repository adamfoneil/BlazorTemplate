This is a set of objects to make it easy to get the current `IdentityUser` in your Blazor apps without additional database queries.

## Overview

Custom user properties are baked into the user's `ClaimsPrincipal` at login time by a claims factory. `CurrentUserAccessor<TUser>` reads those claims from a supplied principal and hydrates a strongly-typed `TUser` instance — no extra database round-trip needed on each page.

## Setup

### 1. Implement `IClaimData` on your `IdentityUser` type

[`IClaimData`](./IClaimData.cs) requires a single method that maps claims back to your custom properties.

See example [ApplicationUser](../Database/ApplicationUser.cs)

`GetClaimValue(string claimType)` is an extension method on `IEnumerable<Claim>` provided by [`Extensions`](./Extensions.cs).

### 2. Create a claims factory

Create a class that extends `UserClaimsPrincipalFactory<TUser>` and overrides `GenerateClaimsAsync` to add your custom claims at login time. These are the same claim names that `SetUserProperties` reads back.

See example [ApplicationUserClaimsFactory](../Database/ApplicationUserClaimsFactory.cs)

### 3. Register services at startup

Call `AddCurrentUserInfo` with both your `IdentityUser` type and your claims factory type:

```csharp
builder.Services.AddCurrentUserInfo<ApplicationUser, ApplicationUserClaimsFactory>();
```

This registers:
- `IUserClaimsPrincipalFactory<TUser>` → your `TClaimsFactory`, so custom claims are added at login
- `CurrentUserAccessor<TUser>` as a scoped service

In your EF Core setup, add your new custom claims factory:

```csharp
builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddClaimsPrincipalFactory<ApplicationUserClaimsFactory>() // custom claims factory here
    .AddSignInManager()
    .AddDefaultTokenProviders();
```


### 4. Resolve the user in your layout and cascade it

Register cascading authentication state with `builder.Services.AddCascadingAuthenticationState()`. Inject `CurrentUserAccessor` into your layout (e.g. `MainLayout.razor`) and use the cascading authentication state to update the user when it changes:

```razor
@using Microsoft.AspNetCore.Components.Authorization
@inject CurrentUserAccessor<ApplicationUser> CurrentUser

<CascadingValue Value="user">
	@Body
</CascadingValue>

@code {
	[CascadingParameter] private Task<AuthenticationState> AuthenticationState { get; set; } = default!;
	ApplicationUser? user;

	protected override async Task OnParametersSetAsync()
	{
		var stateTask = AuthenticationState;
		user = null;
		var state = await stateTask;
		if (stateTask == AuthenticationState)
		{
			user = CurrentUser.Get(state.User);
		}
	}
}
```

See example [MainLayout.razor](../Web/Components/Layout/MainLayout.razor).

`Get(ClaimsPrincipal)` returns `TUser?` — `null` when the user is not authenticated. Previously obtained user objects are snapshots and do not update automatically.

### 5. Consume the user in child components via `[CascadingParameter]`

Any page or component nested under the layout can receive the user without injecting anything:

```csharp
@code {
	[CascadingParameter] public ApplicationUser? User { get; set; }
}
```

This avoids mapping the claims in every component and keeps user access uniform across the app.

See example [Home.razor](../Web/Components/Pages/Home.razor).

**Important** Changes to user's profile don't propagate until the user logs in again after making profile changes.

## `GetClaimValue` extension

`Extensions.GetClaimValue(this IEnumerable<Claim> claims, string claimType)` is a convenience helper used both in the claims factory and in `SetUserProperties`:

```csharp
string? value = user.Claims.GetClaimValue(nameof(ApplicationUser.UserId));
```

## Recommendation

Once you have the current user in your component, use it with an EF Core `DbContext` via a `SaveChangesAsync` override. This lets you perform permission checks and auditing as part of normal save operations.
