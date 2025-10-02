using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskMaster.API.DTOs.Users;
using TaskMaster.API.Models;
using TaskMaster.API.Utilities;

namespace TaskMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRequest createUserRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = new ApplicationUser
            {
                Email = createUserRequest.Email,
                UserName = createUserRequest.Email,
                FullName = createUserRequest.FullName
            };

            var result = await _userManager.CreateAsync(user, createUserRequest.Password);
            if (result.Errors.Any())
            {
                var problemDetails = new ValidationProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    Title = "One or more identity validation errors occurred.",
                    Errors = Errors.IdentityErrorsToModelStateDictionary(result.Errors)
                };

                return BadRequest(problemDetails);
            }

            return CreatedAtAction(nameof(GetById), new { id = user.Id });
        }
    }
}
