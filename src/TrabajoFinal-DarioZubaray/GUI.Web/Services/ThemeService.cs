using BLL.Helpers;

using Microsoft.JSInterop;

namespace GUI.Web.Services;

public class ThemeService
{
    private readonly IJSRuntime _js;

    public string Current { get; private set; }
    public event Action? Changed;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
        Current = AppPreferencesBLL.LastTheme;
    }

    public async Task InitializeAsync()
    {
        await _js.InvokeVoidAsync("appTheme.apply", Current);
    }

    public async Task SetAsync(string theme)
    {
        Current = theme;
        AppPreferencesBLL.SavePreferences(AppPreferencesBLL.LastLanguage, theme);
        await _js.InvokeVoidAsync("appTheme.apply", theme);
        Changed?.Invoke();
    }

    public Task ToggleAsync()
    {
        return SetAsync(Current == "Dark" ? "Light" : "Dark");
    }
}
