using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace DotNetMastery.Capstone;

public static class ForgeTokens
{
    public const string Issuer = "forge";

    public const string Audience = "forge";

    public static string Create(string signingKey, string owner, DateTimeOffset expires)
    {
        throw new NotImplementedException();
    }
}
