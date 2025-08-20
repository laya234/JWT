using jwt_asg.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace jwt_asg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {

        private readonly JwtAsgContext _jwtAsgContext;
        private readonly SymmetricSecurityKey _key;

        public TokenController(IConfiguration configuration, JwtAsgContext jwtAsgContext)
        {
            _jwtAsgContext = jwtAsgContext;
            _key = new
            SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["TokenKey"]!));
        }

        [HttpPost]
        public async Task<IActionResult> Post(User userData)
        {
            if (userData != null && !string.IsNullOrEmpty(userData.email) &&
            !string.IsNullOrEmpty(userData.password))
            {
                var user = await GetUser(userData.email, userData.password, userData.role);
                if (user != null)
                {
                    string token = string.Empty;
                    var claims = new List<Claim>
                        {
                        new Claim(JwtRegisteredClaimNames.NameId,user.uname!),
                        new Claim(ClaimTypes.Role, user.role!)
                        };
                    var cred = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
                    var tokenDescription = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(claims),
                        Expires = DateTime.Now.AddDays(2),
                        SigningCredentials = cred
                    };
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var myToken = tokenHandler.CreateToken(tokenDescription);
                    token = tokenHandler.WriteToken(myToken);

                    return Ok(new { token });

                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            else
            {
                return BadRequest("Invalid request data");
            }
        }
        private async Task<User> GetUser(string email, string password, string role)
        {
            return await _jwtAsgContext.Users.FirstOrDefaultAsync(u => u.email == email &&
            u.password == password) ?? new Models.User();
        }
    }
}
