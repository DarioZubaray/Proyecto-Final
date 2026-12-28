using BE.Entities;
using BE.Properties;
using BLL.Helpers;
using BLL.Interfaces;

namespace GUI.Web.Services;

public class LanguageService
{
    private readonly SessionAuthStateProvider _auth;
    private readonly IUserBLL _userBLL;

    public LanguageService(SessionAuthStateProvider auth, IUserBLL userBLL)
    {
        _auth = auth;
        _userBLL = userBLL;
    }

    public string Current =>
        string.IsNullOrWhiteSpace(AppPreferencesBLL.LastLanguage)
            ? CultureHelperBLL.DefaultLanguage
            : AppPreferencesBLL.LastLanguage;

    public string DisplayCode => Current.ToLowerInvariant() switch
    {
        "en" => "EN",
        "pt-br" => "PT",
        _ => "ES"
    };

    public Task CycleAsync()
    {
        List<LanguageItemBLL> languages = CultureHelperBLL.GetSupportedLanguages();
        int index = languages.FindIndex(
            l => string.Equals(l.Code, Current, StringComparison.OrdinalIgnoreCase));
        string next = languages[(index + 1) % languages.Count].Code;

        CultureHelperBLL.SetCulture(next);
        Resources.Culture = new System.Globalization.CultureInfo(next);
        AppPreferencesBLL.SavePreferences(next, AppPreferencesBLL.LastTheme);

        UserBE? user = _auth.CurrentUser;

        if (user != null)
        {
            try
            {
                if (_userBLL.UpdateLanguage(user.Id, next))
                {
                    _auth.CurrentSession?.UpdateLanguage(next);
                }
            }
            catch
            {
            }

            _auth.Refresh();
        }

        return Task.CompletedTask;
    }
}
