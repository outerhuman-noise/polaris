using System;
using CommunityToolkit.Mvvm.Input;
using Polaris.Models;
using Polaris.Services;

namespace Polaris.ViewModels;

/// <summary>
/// BuilderPageViewModel.cs <-- character builder (placeholder)
/// </summary>

public partial class BuilderPageViewModel : ViewModelBase
{
    private readonly Action _goBack;
    private readonly ElementIndex _index;

    public Character Character { get; }

    public string Title => string.IsNullOrEmpty(Character.Name) ? "New Character" : Character.Name;

    public BuilderPageViewModel(Character character, ElementIndex index, Action goBack)
    {
        Character = character;
        _index = index;
        _goBack = goBack;
    }

    [RelayCommand] private void GoBack() => _goBack();
}
