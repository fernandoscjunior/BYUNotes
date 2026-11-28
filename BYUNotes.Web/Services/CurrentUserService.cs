using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BYUNotes.Web.Services;

public class CurrentUserService(
    AuthenticationStateProvider authenticationStateProvider)
{
    public async Task<string> GetUserIdAsync()
    {
        var authenticationState = await authenticationStateProvider
            .GetAuthenticationStateAsync();

        var user = authenticationState.User;

        if (user.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException(
                "The user is not authenticated.");

        return user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException(
                "The user ID could not be resolved.");
    }
}