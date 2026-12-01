using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zoo.Infrastructure.Models;

namespace Zoo.REST.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.Ordinal)
    {
        "Admin",
        "Zookeeper",
        "Visitor"
    };

    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("{email}/roles")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AssignRole(string email, [FromBody] AssignRoleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Role) || !AllowedRoles.Contains(request.Role))
        {
            return BadRequest(new { message = "Role must be Admin, Zookeeper, or Visitor." });
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return NotFound(new { message = "User not found." });
        }

        if (!await _userManager.IsInRoleAsync(user, request.Role))
        {
            var result = await _userManager.AddToRoleAsync(user, request.Role);
            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors.Select(error => error.Description) });
            }
        }

        return NoContent();
    }
}

public sealed record AssignRoleRequest(string Role);
