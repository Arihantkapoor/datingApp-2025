using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API.Entities;
using API.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace API.Services;

public class TokenService(IConfiguration config) : ITokenService
{
    public string CreateToken(AppUser user)
    {
        //This is my personal secret key
        var tokenKey = config["TokenKey"] ?? throw new Exception("Cannot find tokenKey");

        if (tokenKey.Length < 64) throw new Exception("TokenKey should be >= 64");

        //This is used to sign the token
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));

        //claims about user, payload of a JWT
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        };
        
        //Signing Credential for JWT (Algorithm and Signing Key)
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = creds
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        //Creating a token
        var token = tokenHandler.CreateToken(tokenDescriptor);

        //Returning a token
        return tokenHandler.WriteToken(token);
    }
}
