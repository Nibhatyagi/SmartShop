using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartShop.API.Services;

namespace SmartShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _userServices;
        public UsersController(IUserServices userServices) 
        {
            _userServices= userServices;
        }
        [HttpGet("id")]
        public async Task<IActionResult> getbyId(int userId)
        {
            return Ok(await _userServices.getByIdAsync(userId));
        }

        [HttpGet]
        public async Task<IActionResult> getAll()
        {
            return Ok(await _userServices.getAllUsers());
        }
    }
}
