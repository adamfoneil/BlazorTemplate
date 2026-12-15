using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace AuthExtensions;

public class CurrentUserAccessor<TUser>(ILogger<CurrentUserAccessor<TUser>> logger)
	where TUser : IdentityUser, IClaimData, new()
{
    private readonly ILogger<CurrentUserAccessor<TUser>> _logger = logger;

    public TUser? Get(ClaimsPrincipal user)
	{
		if (user.Identity is not null && user.Identity.IsAuthenticated)
		{
			if (_logger.IsEnabled(LogLevel.Information))
			{
                _logger.LogInformation("Setting current user properties for {UserName}", user.Identity.Name);
            }
			
			TUser currentUser = new()
			{
				UserName = user.Identity.Name,
				Email = user.Claims.GetClaimValue(ClaimTypes.Email),
				NormalizedEmail = user.Claims.GetClaimValue(ClaimTypes.Email),
				NormalizedUserName = user.Identity.Name
			};

			currentUser.SetUserProperties(user.Claims);
			return currentUser;
		}

		if (_logger.IsEnabled(LogLevel.Information))
        {
            _logger.LogInformation("No authenticated user found in the current context.");
        }

        return null;
	}
}