using BE.Entities;
using BLL.Helpers;
using BLL.Interfaces;
using BLL.Services;
using GUI.Web.Components.Pages;

namespace GUI.Web.Services;

public sealed class WorkspaceTab
{
    public int Id { get; init; }
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required string Icon { get; init; }
    public required Type ComponentType { get; init; }
    public string? SourceFile { get; init; }
    public Dictionary<string, object> Parameters { get; } = new();
}

public class TabManagerService
{
    private readonly SessionAuthStateProvider _auth;
    private readonly List<WorkspaceTab> _tabs = new();
    private int _nextId = 1;
    private int? _activeId;

    public event Action? Changed;

    public IReadOnlyList<WorkspaceTab> Tabs => _tabs;
    public int? ActiveTabId => _activeId;

    public TabManagerService(SessionAuthStateProvider auth)
    {
        _auth = auth;
    }

    public void Open(MenuDefinition menu)
    {
        var existing = _tabs.FirstOrDefault(t => t.Key == menu.Id);

        if (existing == null)
        {
            existing = new WorkspaceTab
            {
                Id = _nextId++,
                Key = menu.Id,
                Title = menu.Title(),
                Icon = menu.Icon,
                ComponentType = ResolveComponent(menu),
                SourceFile = menu.SourceFile
            };
            _tabs.Add(existing);

            if (existing.ComponentType == typeof(PlaceholderPage))
            {
                existing.Parameters["Title"] = menu.Title();
                existing.Parameters["Icon"] = menu.Icon;
                existing.Parameters["SourceFile"] = menu.SourceFile ?? string.Empty;
            }

            LogFormAccess(menu.LogName);
        }

        _activeId = existing.Id;
        Changed?.Invoke();
    }

    public void Activate(int id)
    {
        if (_tabs.All(t => t.Id != id))
        {
            return;
        }

        _activeId = id;
        Changed?.Invoke();
    }

    public void Close(int id)
    {
        var index = _tabs.FindIndex(t => t.Id == id);

        if (index < 0)
        {
            return;
        }

        _tabs.RemoveAt(index);

        if (_activeId == id)
        {
            _activeId = _tabs.Count == 0
                ? null
                : _tabs[Math.Min(index, _tabs.Count - 1)].Id;
        }

        Changed?.Invoke();
    }

    public void CloseAll()
    {
        _tabs.Clear();
        _activeId = null;
        Changed?.Invoke();
    }

    private Type ResolveComponent(MenuDefinition menu)
    {
        var session = _auth.CurrentSession;
        var user = _auth.CurrentUser;
        return menu.ComponentFactory?.Invoke(session, user) ?? typeof(PlaceholderPage);
    }

    private void LogFormAccess(string? logName)
    {
        if (string.IsNullOrEmpty(logName) || _auth.CurrentUser == null)
        {
            return;
        }

        try
        {
            IActivityBLL activity = ServiceLocatorBLL.CreateActivityBLL();
            activity.LogFormAccess(_auth.CurrentUser.Id, logName);
        }
        catch
        {
        }
    }
}
