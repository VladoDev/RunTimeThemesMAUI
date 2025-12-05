using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using RunTimeThemes.Models;

namespace RunTimeThemes.ViewModels;

public sealed class MainPageViewModel : BaseViewModel
{
    public ObservableCollection<ListItem> ListItems {get;}
    private bool _isDarkMode;
    public bool IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            if (!SetProperty(ref _isDarkMode, value))
                return;
            
            ApplyTheme(value);
        }
    }
    public MainPageViewModel()
    {
        ListItems = new ObservableCollection<ListItem>(Enumerable.Range(1, 1000).Select(i => new ListItem
        {
            Icon = "dotnet_bot.png",
            Title = $"Item {i}"
        }));

        _isDarkMode = GetIsCurrentlyDark();

        OnPropertyChanged(nameof(IsDarkMode));

        Application.Current!.RequestedThemeChanged += OnRequestedThemeChanged;
    }

    private void ApplyTheme(bool dark)
    {
        Application.Current!.UserAppTheme = dark ? AppTheme.Dark : AppTheme.Light;
    }

    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        if (Application.Current!.UserAppTheme != AppTheme.Unspecified)
            return;
        
        var newIsDark = (e.RequestedTheme == AppTheme.Dark);

        if (_isDarkMode != newIsDark)
        {
            _isDarkMode = newIsDark;
            OnPropertyChanged(nameof(IsDarkMode));
        }
    }

    private static bool GetIsCurrentlyDark()
    {
        var app = Application.Current!;

        if(app.UserAppTheme == AppTheme.Unspecified)
            return app.RequestedTheme == AppTheme.Dark;

        return app.UserAppTheme == AppTheme.Dark;
    }
}
