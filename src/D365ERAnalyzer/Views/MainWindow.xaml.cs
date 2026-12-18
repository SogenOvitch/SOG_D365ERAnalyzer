using System.Windows;
using D365ERAnalyzer.Services;
using D365ERAnalyzer.ViewModels;
using WpfKit.Windows;

namespace D365ERAnalyzer.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
        this.RememberPlacement(AppSettings.Open(), s => s.Window, (s, p) => s.Window = p);
    }
}
