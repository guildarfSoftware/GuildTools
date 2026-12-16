using System.Globalization;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuildTools.Core.Services;

namespace GuildTools.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ILocalizationService _localization;

    public MainViewModel(ILocalizationService localization)
    {
        _localization = localization;
        _localization.CurrentCultureChanged += (_, _) => OnPropertyChanged(nameof(WelcomeText));
    }

    public string WelcomeText => _localization.GetString("Welcome");

    public IReadOnlyList<CultureInfo> SupportedCultures => _localization.SupportedCultures;

    public CultureInfo CurrentCulture
    {
        get => _localization.CurrentCulture;
        set => _localization.CurrentCulture = value;
    }

    private string _greeting = string.Empty;
    public string Greeting
    {
        get => _greeting;
        set => SetProperty(ref _greeting, value);
    }
}