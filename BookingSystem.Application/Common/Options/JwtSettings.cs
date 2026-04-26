using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Common.Options;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Issuer { get; set; } = null!;

    public string Audience { get; set; } = null!;

    public string SecretKey { get; set; } = null!;

    public int ExpirationMinutes { get; set; }
}
