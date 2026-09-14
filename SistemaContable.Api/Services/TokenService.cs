using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SistemaContable.Api.Services;

public class TokenService
{
    private const string SecretKey = "SuperSecretKeyThatIsAtLeast32BytesLong!!!";

    public string GenerateToken(string userId, string role, List<string> rfcs)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Role, role)
        };

        foreach (var rfc in rfcs)
        {
            claims.Add(new Claim("TenantRfc", rfc));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "SistemaContable",
            audience: "SistemaContableUsers",
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class SwitchTenantRequest
{
    public required string RfcTarget { get; set; }
}
