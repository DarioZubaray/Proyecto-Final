using System.Security.Claims;

using BE.Entities;
using BLL.Helpers;

using Microsoft.AspNetCore.Components.Authorization;

namespace GUI.Web.Services;

public class SessionAuthStateProvider : AuthenticationStateProvider
{
    private SessionManagerBLL? _session;

    public event Action? StateChanged;

    public SessionManagerBLL? CurrentSession => _session;
    public UserBE? CurrentUser => _session?.User;

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(BuildPrincipal()));
    }

    public void SignIn(UserBE user)
    {
        _session = SessionManagerBLL.CreateSession(user);

        if (!string.IsNullOrEmpty(user.Language))
        {
            BE.Properties.Resources.Culture = new System.Globalization.CultureInfo(user.Language);
        }

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void SignOut()
    {
        if (_session != null)
        {
            SessionManagerBLL.RemoveSession(_session.User.Id);
            _session = null;
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }

    public void Refresh()
    {
        StateChanged?.Invoke();
    }

    private ClaimsPrincipal BuildPrincipal()
    {
        if (_session?.User == null)
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, _session.User.UserName ?? string.Empty),
            new Claim(ClaimTypes.NameIdentifier, _session.User.Id.ToString())
        }, "SessionAuth");

        return new ClaimsPrincipal(identity);
    }
}
