using HotelierProject.Business.Abstract;
using HotelierProject.DTO.Concrete.AppUserDtos;
using HotelierProject.Entity.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelierProject.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        ITokenService tokenService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(CreateNewUserDto dto)
        {
            var user = new AppUser
            {
                Name = dto.Name,
                Surname = dto.Surname,
                UserName = dto.Username,
                Email = dto.Email,
                City = dto.City,
                WorkDepartment = dto.WorkDepartment
            };
            var result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return ValidationProblem(ModelState);
            }
            return Ok(new { message = "Kullanıcı kaydı başarıyla tamamlandı." });
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            var user = await userManager.FindByNameAsync(dto.Username) 
                       ?? await userManager.FindByEmailAsync(dto.Username);
            if (user is null)
            {
                return BadRequest(new { message = "Kullanıcı adı veya şifre hatalı." });
            }
            var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Kullanıcı adı veya şifre hatalı." });
            }
            var tokenResponse = await tokenService.CreateTokenAsync(user);
            return Ok(tokenResponse);
        }
    }
}
