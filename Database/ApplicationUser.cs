using AuthExtensions;
using Database.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;

namespace Database;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser, IClaimData
{
    public string? TimeZoneId { get; set; }

    [NotMapped]
    public DateTime LocalTime => string.IsNullOrWhiteSpace(TimeZoneId) ? DateTime.UtcNow : TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId));

    public void SetUserProperties(IEnumerable<Claim> claims)
    {
        TimeZoneId = claims.GetClaimValue("TimeZoneId").NullIfEmpty();
        PhoneNumber = claims.GetClaimValue(ClaimTypes.MobilePhone);
    }
}

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.TimeZoneId).HasMaxLength(50);
    }
}
