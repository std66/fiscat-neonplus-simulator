using System.Configuration;
using System.Data;
using System.Windows;

namespace FisCatNeonSimulator;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private const string StayOnTopArgument = "--stay-on-top";

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var window = new MainWindow
        {
            Topmost = e.Args.Contains(StayOnTopArgument, StringComparer.OrdinalIgnoreCase)
        };
        MainWindow = window;
        window.Show();
    }
}

