//// AuthServices.cs - Assuming the IAuthServices interface is defined elsewhere
//using Domain.Entities;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.Tokens;
//using Portfolio.Application.Interfaces;
//using Portfolio.Application.DTOs; // This is a good namespace for DTOs
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using Portfolio.Application.DTOs.Auth; // Assuming LoginDto/AuthResponseDTO are here

//// 💡 The namespace is fixed for better structure:
//namespace Portfolio.Application.Services
//{
//    public class AuthServices : IAuthServices
//    {
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly IConfiguration _configuration;

//        public AuthServices(UserManager<ApplicationUser> userManager, IConfiguration configuration)
//        {
//            _userManager = userManager;
//            _configuration = configuration;
//        }

//        public async Task<AuthResponseDTO> LoginAsync(LoginDto model)
//        {
//            // 💡 Find by UserName is more robust, but FindByEmail is fine if the ApplicationUser's UserName is null/empty.
//            // Let's keep FindByEmailAsync as in the original code.
//            var user = await _userManager.FindByEmailAsync(model.Email);

//            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
//                return new AuthResponseDTO { IsAuthenticated = false, Message = "Email or Password is incorrect!" };

//            var token = await CreateJwtToken(user);

//            return new AuthResponseDTO
//            {
//                IsAuthenticated = true,
//                Token = new JwtSecurityTokenHandler().WriteToken(token),
//                ExpiredOn = token.ValidTo,
//                // Add UserId for convenience
//                UserId = user.Id
//            };
//        }

//        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
//        {
//            var claims = new List<Claim>
//      {
//        new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? user.Email!), // Use Email as fallback for Sub
//                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
//        new Claim(JwtRegisteredClaimNames.Email, user.Email!), // Email is guaranteed not null here
//                new Claim("uid", user.Id)
//      };

//            var roles = await _userManager.GetRolesAsync(user);
//            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            return new JwtSecurityToken(
//              issuer: _configuration["JWT:Issuer"],
//              audience: _configuration["JWT:Audience"],
//              claims: claims,
//      // Ensure duration is correctly parsed
//                      expires: DateTime.Now.AddDays(
//                          Convert.ToDouble(_configuration["JWT:DurationInDays"]
//                              ?? "7")), // Added fallback "7" days just in case
//                      signingCredentials: creds
//            );
//        }
//    }
//}