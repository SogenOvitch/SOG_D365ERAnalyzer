using System.Windows;
using D365ERAnalyzer.Services;
using WpfKit.Windows;

namespace D365ERAnalyzer.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        this.RememberPlacement(AppSettings.Open(), s => s.Window, (s, p) => s.Window = p);
    }
}
