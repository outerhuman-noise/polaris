using System;
using CommunityToolkit.Mvvm.Input;
using Polaris.Models;

namespace Polaris.ViewModels;

/// <summary>
/// BuilderPageViewModel.cs <-- character builder (placeholder)
/// </summary>

public partial class BuilderPageViewModel : ViewModelBase
{
    private readonly Action _goBack;

    public Character Character { get; }

    public string Title => string.IsNullOrEmpty(Character.Name) ? "New Character" : Character.Name;

    public BuilderPageViewModel(Character character, Action goBack)
    {
        Character = character;
        _goBack = goBack;
    }

    [RelayCommand] private void GoBack() => _goBack();
}
