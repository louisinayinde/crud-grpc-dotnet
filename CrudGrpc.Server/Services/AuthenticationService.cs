using CrudGrpc.Server.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CrudGrpc.Server.Services;
{
    public class AuthenticationService : AuthProtoService.AuthProtoServiceBase
    {
        public override async Task<CreateIdentityResponse> GenerateToken(Empty request, ServerCallContext context)
        {
            var expiration = DateTime.UtcNow.AddHours(1);
            Claim[] claims = [new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString())];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Secret_Key_1234567890"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "https://localhost:5183",
                audience: "https://localhost:5183",
                claims: claims,
                expires: expiration,
                signingCredentials: creds);

            string _token = new JwtSecurityTokenHandler().WriteToken(token);
            await Task.Delay(100);
            return new CreateIdentityResponse { Token = _token };
        }
    }
}