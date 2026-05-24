namespace Practical19.Services.Interfaces
{
    public interface IAccountService
    {
        /// <summary>Registers a new user and assigns the "User" role.</summary>
        Task<IdentityResult> RegisterAsync(RegisterViewModel model);

        /// <summary>Signs the user in with email + password.</summary>
        Task<Microsoft.AspNetCore.Identity.SignInResult> LoginAsync(LoginViewModel model);

        /// <summary>Signs the current user out.</summary>
        Task LogoutAsync();

        /// <summary>Promotes an existing user to the Admin role.</summary>
        Task<bool> AssignAdminRoleAsync(string email);
    }
}
