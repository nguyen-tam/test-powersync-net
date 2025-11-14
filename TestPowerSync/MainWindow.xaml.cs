using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TestPowerSync.DataModel;
using TestPowerSync.Services;

namespace TestPowerSync
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void OnCreateProject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var project = new Project
                {
                    Title = "My First Project - " + System.DateTime.Now.ToString("HH:mm:ss"),
                    Description = "Test project from PowerSync",
                    PartitionKey = "user_1"
                };

                await App.ProjectDataAccess.SaveAsync(project);
                MessageBox.Show($"✅ Project created: {project.Title}");
                await RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error: {ex.Message}");
            }
        }

        private async void OnUpdateProject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var projects = await App.ProjectDataAccess.GetAllAsync();
                if (projects.Count == 0)
                {
                    MessageBox.Show("No projects to update");
                    return;
                }

                var project = projects[0];
                project.Title = "Updated - " + System.DateTime.Now.ToString("HH:mm:ss");
                project.IsCompleted = !project.IsCompleted;

                await App.ProjectDataAccess.SaveAsync(project);
                MessageBox.Show($"✅ Project updated: {project.Title}");
                await RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error: {ex.Message}");
            }
        }

        private async void OnDeleteProject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var projects = await App.ProjectDataAccess.GetAllAsync();
                if (projects.Count == 0)
                {
                    MessageBox.Show("No projects to delete");
                    return;
                }

                var project = projects[0];
                await App.ProjectDataAccess.DeleteAsync(project.Id);
                MessageBox.Show($"✅ Project deleted: {project.Title}");
                await RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error: {ex.Message}");
            }
        }

        private async void OnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshList();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Bind logs to ListBox
            LogTextBox.ItemsSource = LogService.Instance.Logs;

            // Update log count whenever logs change
            LogService.Instance.Logs.CollectionChanged += (s, args) =>
            {
                LogCountTextBlock.Text = $"({LogService.Instance.Logs.Count} entries)";
                // Auto-scroll to bottom if there are items
                if (LogTextBox.Items.Count > 0)
                {
                    LogTextBox.ScrollIntoView(LogTextBox.Items[LogTextBox.Items.Count - 1]);
                }
            };

            await RefreshList();
        }

        private void OnClearLogs_Click(object sender, RoutedEventArgs e)
        {
            LogService.Instance.Clear();
        }

        private async Task RefreshList()
        {
            try
            {
                var projects = await App.ProjectDataAccess.GetAllAsync();
                ProjectListBox.Items.Clear();
                foreach (var p in projects)
                {
                    ProjectListBox.Items.Add($"[{(p.IsCompleted ? "✓" : " ")}] {p.Title}");
                }
                StatusTextBlock.Text = $"Total projects: {projects.Count}";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Error: {ex.Message}";
            }
        }
    }
}
