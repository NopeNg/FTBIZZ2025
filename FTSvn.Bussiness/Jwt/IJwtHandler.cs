using FTSvn.Bussiness.Fms;
using Main.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Share.Constants;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace FTSvn.Bussiness.Jwt
{
    public interface IJwtHandler
    {
        Task<bool> IsVerify(string? client, string? code_verifier);
        (string Token, DateTime Expiry) GetToken(IEnumerable<Claim>? claims, int expiryMinute = 0);
        Task<(string Token, DateTime Expiry)> GetToken(string client, string codeVerifier, IEnumerable<Claim>? claims, int expiryMinute = 0);
        ClaimsPrincipal? ValidateToken(string token);
    }
    public class JwtHandler : IJwtHandler
    {
        private readonly IConfiguration _config;
        public JwtHandler(IConfiguration config)
        {
            _config = config;
        }

        public Task<bool> IsVerify(string? client, string? code_verifier)
        {
            string? key_verify = string.Empty;
            string? client_verify = _config.GetSection("FtsvnTenant:Client")?.Get<string>();
            if (client == null || client == string.Empty || client != client_verify)
                return Task.FromResult(false);
            if (code_verifier == null || code_verifier == string.Empty)
                return Task.FromResult(false);
            string? key = _config.GetSection("FtsvnTenant:Secret")?.Get<string>();
            if (key == null) key = "dalaklsaakssksk";
            key_verify = Functions.Hash265ASCII(key);
            if (key_verify == code_verifier)
            {
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
        public (string Token, DateTime Expiry) GetToken(IEnumerable<Claim>? claims, int expiryMinute = 0)
        {
            string JwtSecret = _config["FtsvnTenant:JwtSecurityKey"] ?? string.Empty;
            if (string.IsNullOrEmpty(JwtSecret) || JwtSecret.Length < 32)
                throw new Exception(SysErrors.JWSecurityKeyInvalid);

            expiryMinute = (expiryMinute > 0) ? expiryMinute : Convert.ToInt32(_config["JwtExpiryInMinute"]);
            var Token = Functions.CreateJwtToken(new JwtTokenOption()
            {
                issuer = _config["JwtIssuer"],
                audience = _config["JwtAudience"],
                expiryMinute = expiryMinute,
                JwtSecret = JwtSecret,
                claims = claims
            });
            var expiry = Token.ValidTo;
            string token = new JwtSecurityTokenHandler().WriteToken(Token);
            return (token, expiry);
        }
        public async Task<(string Token, DateTime Expiry)> GetToken(string client, string codeVerifier, IEnumerable<Claim>? claims, int expiryMinute = 0)
        {
            bool result = await IsVerify(client, codeVerifier);
            if (!result) throw new Exception("MSG_SECURITY_VERIFY_INVALD!");
            return GetToken(claims, expiryMinute);
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            // Lấy các giá trị từ appsettings.json (giống hệt cách m làm trong Program.cs)
            string jwtIssuer = _config["JwtIssuer"] ?? string.Empty;
            string jwtAudience = _config["JwtAudience"] ?? string.Empty;
            string jwtSecKey = _config["FtsvnTenant:JwtSecurityKey"] ?? string.Empty;
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecKey)),
            };

            try
            {
                // Đây là hàm cốt lõi của .NET để validate JWT
                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                return principal;
            }
            catch (Exception)
            {
                // Có thể log lỗi ex ở đây để biết tại sao token fail
                return null;
            }
        }
    }
}
