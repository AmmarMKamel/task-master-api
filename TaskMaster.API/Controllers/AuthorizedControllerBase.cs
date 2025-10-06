using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskMaster.API.Controllers;

[Authorize]
public class AuthorizedControllerBase : ControllerBase
{
  protected string GetUserId()
  {
    return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User ID not found");
  }
}
