using System.Security.Authentication;
using System.Security.Claims;
using Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Extensions;

public static class ClaimsPrincipleExtensions
{
    private static string GetEmail(this ClaimsPrincipal user)
    {
        var email = user.FindFirstValue(ClaimTypes.Email) ??
                    throw new AuthenticationException("Email claim not found!");

        return email;
    }

    extension(UserManager<AppUser> userManager)
    {
        public async Task<AppUser> GetUserByEmail(ClaimsPrincipal user)
        {
            var userToReturn = await userManager.Users.FirstOrDefaultAsync(x => x.Email == user.GetEmail());

            return userToReturn ?? throw new AuthenticationException("User not found!");
        }

        public async Task<AppUser> GetUserByEmailWithAddress(ClaimsPrincipal user)
        {
            var userToReturn = await userManager.Users.Include(x => x.Address)
                .FirstOrDefaultAsync(x => x.Email == user.GetEmail());

            return userToReturn ?? throw new AuthenticationException("User not found!");
        }
    }
}