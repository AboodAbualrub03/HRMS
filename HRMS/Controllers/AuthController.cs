using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using HRMS.DbContexts;
using HRMS.Dtos.Auth;
using HRMS.Exceptions;
using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HRMS.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly HRMSContext _context;
      

        public AuthController(HRMSContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Login(LoginDto loginDto)
        {

            var user = _context.Users.FirstOrDefault(x=>x.Username.ToUpper() == loginDto.Username.ToUpper());
            if(user == null )
            {
                throw new UnauthorizedException("Invalid Username Or Password");

            }

            
            if(!BCrypt.Net.BCrypt.Verify(loginDto.Password,user.HashedPassword))
            {
                throw new UnauthorizedException("Invalid Username Or Password");
            }


            //Generate Token 

            var token = GenerateJwtToken(user);


            return Ok(token) ;

        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Username));

            //Role => Admin , hr , Manager , Employee 
            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role,"Admin"));
            }
            else
            {
                var employee = _context.Employees.Include(e => e.Lookups).FirstOrDefault(x => x.UserId == user.Id);
                var roleName = employee?.Lookups?.Name ?? "Employee";
                claims.Add(new Claim(ClaimTypes.Role, roleName));

            }

            //Signing Token => Secret Key
            //"WHAFWEI#!@S!!112312WQEQW@RWQEQW432 => []  [65,54,23,....]

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("WHAFWEI#!@S!!112312WQEQW@RWQEQW432"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var tokenSettings = new JwtSecurityToken(
                claims:claims,
                signingCredentials:creds,
                expires:DateTime.Now.AddDays(1)
                );


            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.WriteToken(tokenSettings);
            return token;



        }


    }
}
