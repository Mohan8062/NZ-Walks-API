using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using Org.BouncyCastle.Crypto.Generators;
using BCrypt.Net;
using NZWalks.API.Models.Domains;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;


namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthenticationController(IUserRepository userRepository , IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }
        

        //register
        [HttpPost("register")]

        public async Task<IActionResult> Register([FromBody]RequestUserDto requestUserDto)
        {
            //Checking whether the email id is already exist or not...
            var userexistTest = await _userRepository.Emailvalidation(requestUserDto.Email);
            
            if(userexistTest != null)
            {
                return BadRequest("User Already Exist");
            }
            
            //creating password hash
            var passswordhash = BCrypt.Net.BCrypt.HashPassword(requestUserDto.Password);

            //mapping dto with domain model

            var userdomain = new Users
            {
                UserName = requestUserDto.UserName,
                Age = requestUserDto.Age,
                Country = requestUserDto.Country,
                PhoneNumber = requestUserDto.PhoneNumber,
                Email = requestUserDto.Email,
                PasswordHash = passswordhash,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Role = requestUserDto.Role
            };

            userdomain = await _userRepository.Register(userdomain);

            return Ok("Registration Successfull");
        }


        //login
        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody]LoginDto loginDto)
        {
            //check whether mail is existing or not
            var existinguser = await _userRepository.Emailvalidation(loginDto.Email);
            if (existinguser == null)
            {
                return Unauthorized("Invalid email or password");
            }

            var passwordvalid = BCrypt.Net.BCrypt.Verify(loginDto.Password, existinguser.PasswordHash);

            if (passwordvalid == false)
            {
                return Unauthorized("Invalid email or password");
            }
            else
            {
                //if user exist in db then we have to create a jwt token
                var token = GenerateJWT(existinguser);

                return Ok(new
                {
                    Message = "Registered & Logged In",
                    Token = token,
                    Role = existinguser.Role
                });
            }
        }


        //Jwt Token Creation
        private string GenerateJWT(Users users)
        {
            //creating a security key to encrypt/sign the JWT token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            //Creating signing credentials
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //creating claims
            //claims used to stores user info in token for authorization
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier , users.Id.ToString()),
                new Claim(ClaimTypes.Email, users.Email),
                new Claim(ClaimTypes.Role, users.Role)
            };

            //Token creation
            var token = new JwtSecurityToken(  //A class that represents a JWT object
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
   
        }
    }

    
}
