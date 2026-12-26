using System.IO;
using System.Windows;
using D365ERAnalyzer.ViewModels;
using D365ERAnalyzer.Views;

namespace D365ERAnalyzer;

public partial class App : Application
{
    /// <summary>
    /// Paths on the command line open at start, each in the pane of its type, so that another tool or a shortcut can
    /// hand over the configurations it has just exported.
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var viewModel = new MainViewModel();
        MainWindow = new MainWindow { DataContext = viewModel };
        MainWindow.Show();

        var files = e.Args.Where(File.Exists).ToArray();
        if (files.Length > 0) viewModel.LoadFiles(files, "the command line");
    }
}
