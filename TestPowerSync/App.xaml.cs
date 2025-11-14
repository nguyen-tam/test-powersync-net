using System.Configuration;
using System.Data;
using System.Windows;
using TestPowerSync.DataAccess;

namespace TestPowerSync
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IProjectDataAccess ProjectDataAccess { get; private set; }

        protected async override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Initialize PowerSync database
                ProjectDataAccess = new PowerSyncProjectDataAccess();
                var success = await ProjectDataAccess.InitializeAsync();

                if (!success)
                {
                    MessageBox.Show("Failed to initialize database!");
                    Application.Current.Shutdown();
                    return;
                }

                MessageBox.Show("PowerSync initialized successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n{ex.StackTrace}");
                Application.Current.Shutdown();
            }
        }
    }

}
