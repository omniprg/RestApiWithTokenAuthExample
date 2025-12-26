using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestApplication1.EFModel;
using RestApplication1.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RestApplication1.Controllers
{
    [ApiController]
    public class PartnerController : Controller
    {

        private readonly TreeDbContext _context;
        private readonly IConfiguration _configuration;

        public PartnerController(TreeDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("api.user.partner.rememberMe")]
        public async Task<ActionResult<TokenInfo>> RememberMe([FromQuery] string code, CancellationToken ct)
        {
            var partner = await _context.Partners.AsNoTracking().FirstOrDefaultAsync(p => p.UniqueCode == code, ct);

            if (partner == null)
                throw new SecureException("Invalid or unknown partner code.");

            var token = GenerateJwt(partner);

            return Ok(new TokenInfo { Token = token });
        }

        private string GenerateJwt(Partner partner)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, partner.Id.ToString()),
        new Claim(ClaimTypes.Name, partner.Name),
        new Claim("PartnerCode", partner.UniqueCode)
    };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }
}
