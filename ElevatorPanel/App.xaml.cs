using System.Configuration;
using System.Data;
using System.Windows;
using ElevatorPanel.ViewModels;

namespace ElevatorPanel
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //using ElevatorPanel.ViewModels;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            MainWindow mainWindow = new MainWindow();
            mainWindow.DataContext = new ViewModels.ElevatorViewModel();
            mainWindow.Show();
        }

    }
}
