using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentEasy.Data;
using RentEasy.Models.ViewModels;

namespace RentEasy.Controllers;

[Authorize(Roles = IdentitySeed.AdminRole)]
public class RoleManagementController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RoleManagementController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.Email)
            .ToListAsync();

        var model = new List<UserRoleViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            model.Add(new UserRoleViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? "(no email)",
                IsAdmin = roles.Contains(IdentitySeed.AdminRole),
                IsLandlord = roles.Contains(IdentitySeed.LandlordRole),
                IsTenant = roles.Contains(IdentitySeed.TenantRole)
            });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GrantLandlord(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        // Keep the default Tenant role intact if the user doesn't already have it.
        if (!await _userManager.IsInRoleAsync(user, IdentitySeed.TenantRole) &&
            !await _userManager.IsInRoleAsync(user, IdentitySeed.AdminRole))
        {
            var tenantResult = await _userManager.AddToRoleAsync(user, IdentitySeed.TenantRole);
            if (!tenantResult.Succeeded)
            {
                TempData["StatusMessage"] = string.Join(" ", tenantResult.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }
        }

        if (!await _userManager.IsInRoleAsync(user, IdentitySeed.LandlordRole))
        {
            var result = await _userManager.AddToRoleAsync(user, IdentitySeed.LandlordRole);
            if (result.Succeeded)
                await _userManager.UpdateSecurityStampAsync(user);
            TempData["StatusMessage"] = result.Succeeded
                ? $"Granted Landlord role to {user.Email}."
                : string.Join(" ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeLandlord(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        if (await _userManager.IsInRoleAsync(user, IdentitySeed.LandlordRole))
        {
            var result = await _userManager.RemoveFromRoleAsync(user, IdentitySeed.LandlordRole);
            if (result.Succeeded)
                await _userManager.UpdateSecurityStampAsync(user);
            TempData["StatusMessage"] = result.Succeeded
                ? $"Revoked Landlord role from {user.Email}. Default Tenant role remains intact."
                : string.Join(" ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(Index));
    }
}
