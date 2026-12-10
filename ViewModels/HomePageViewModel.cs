using System;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Polaris.Models;

namespace Polaris.ViewModels;

/// <summary>
/// HomePageViewModel.cs <-- HomeTiles, CreateCharacter, OpenCharacter
/// 
/// 
/// </summary>

public partial class HomePageViewModel : ViewModelBase
{
    private readonly Action<Character> _openBuilder;

    public ObservableCollection<CardBase> Cards { get; } = [ new NewCharacterCard()];

    public HomePageViewModel(Action<Character> openBuilder)
    {
        _openBuilder = openBuilder;

        Cards.Add(new CharacterCard(new Character { Name = "Vivek", Race = "Human", Level = 1, Class = "Warlock"}));
        Cards.Add(new CharacterCard(new Character { Name = "Dylan", Race = "Drow", Level = 1, Class = "Ranger"}));
    }

    [RelayCommand] private void CreateCharacter() => _openBuilder(new Character());
    [RelayCommand] private void OpenCharacter(CharacterCard card) => _openBuilder(card.Character);
}