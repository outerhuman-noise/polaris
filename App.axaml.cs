using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Polaris.Services;
using Polaris.ViewModels;
using Polaris.Views;

namespace Polaris;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var index = LoadContent();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(index),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static ElementIndex LoadContent()
    {
        var loader = new ElementLoader();
        var index = new ElementIndex();
        index.AddRange(loader.LoadFolder(Path.Combine(AppContext.BaseDirectory, "Content")));

        // Checkpoint output (IDE debug output window)
        Debug.WriteLine($"Loaded {index.Count} elements");
        foreach (var t in index.Types) Debug.WriteLine($"  {t}: {index.OfType(t).Count}");
        foreach (var msg in loader.Errors.Concat(index.Warnings)) Debug.WriteLine($"  ! {msg}");

        return index;
    }
}