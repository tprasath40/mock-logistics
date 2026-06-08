using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

public class AuthorizeRoleAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string _requiredRole;

    public AuthorizeRoleAttribute(string requiredRole)
    {
        _requiredRole = requiredRole;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        foreach (var claim in context.HttpContext.User.Claims)
{
    Console.WriteLine($"{claim.Type}: {claim.Value}");
}

        var roleClaim = user?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
                Console.WriteLine(roleClaim);

        if (string.IsNullOrEmpty(roleClaim) || roleClaim != _requiredRole)
        {
            context.Result = new ForbidResult(); // 403 Forbidden
        }

        await Task.CompletedTask;
    }
}
