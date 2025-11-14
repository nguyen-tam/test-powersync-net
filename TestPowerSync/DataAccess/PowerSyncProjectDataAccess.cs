using PowerSync.Common.Client;
using PowerSync.Common.DB.Schema;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TestPowerSync.DataModel;
using TestPowerSync.Services;

namespace TestPowerSync.DataAccess
{
    public class PowerSyncProjectDataAccess : IProjectDataAccess
    {
        private static PowerSyncDatabase _database;
        private bool _isInitialized = false;

        public string DatabaseType => "PowerSync";
        public bool IsInitialized => _isInitialized;

        public async Task<bool> InitializeAsync()
        {
            try
            {
                LogService.Instance.Log("🔄 PowerSync: Starting initialization...");

                // Define schema - chỉ 1 table projects
                var schema = new Schema(new Dictionary<string, Table>
                {
                    ["projects"] = new Table(new Dictionary<string, ColumnType>
                    {
                        ["id"] = ColumnType.TEXT,
                        ["partition_key"] = ColumnType.TEXT,
                        ["title"] = ColumnType.TEXT,
                        ["description"] = ColumnType.TEXT,
                        ["order_index"] = ColumnType.INTEGER,
                        ["is_completed"] = ColumnType.INTEGER,
                        ["is_deleted"] = ColumnType.INTEGER,
                        ["created_date"] = ColumnType.TEXT
                    })
                });
                // Lấy đường dẫn thư mục app data
                var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var appFolder = System.IO.Path.Combine(appDataPath, "TestPowersync");

                // Tạo thư mục nếu chưa tồn tại
                if (!System.IO.Directory.Exists(appFolder))
                {
                    System.IO.Directory.CreateDirectory(appFolder);
                    LogService.Instance.Log($"📁 Created app folder: {appFolder}");
                }

                // Đường dẫn database file
                var dbPath = System.IO.Path.Combine(appFolder, "test-powersync.db");
                LogService.Instance.Log($"💾 Database path: {dbPath}");

                var options = new PowerSyncDatabaseOptions
                {
                    Database = new SQLOpenOptions { DbFilename = dbPath },
                    Schema = schema
                };

                _database = new PowerSyncDatabase(options);
                _isInitialized = true;

                LogService.Instance.Log("✅ PowerSync: Initialization successful");
                return true;
            }
            catch (Exception ex)
            {
                LogService.Instance.Log($"❌ PowerSync: Initialization failed - {ex.Message}");
                _isInitialized = false;
                return false;
            }
        }

        public async Task<List<Project>> GetAllAsync()
        {
            if (_database == null) return new List<Project>();

            try
            {
                var results = await _database.GetAll<Dictionary<string, object>>(
                    "SELECT * FROM projects WHERE is_deleted = 0 ORDER BY order_index"
                );
                return results.Select(ConvertToProject).ToList();
            }
            catch (Exception ex)
            {
                LogService.Instance.Log($"❌ Error fetching projects: {ex.Message}");
                return new List<Project>();
            }
        }

        public async Task<Project> GetByIdAsync(string id)
        {
            if (_database == null) return null;

            try
            {
                var results = await _database.GetAll<Dictionary<string, object>>(
                    "SELECT * FROM projects WHERE id = ? AND is_deleted = 0",
                    new object[] { id }
                );

                var row = results.FirstOrDefault();
                return row != null ? ConvertToProject(row) : null;
            }
            catch (Exception ex)
            {
                LogService.Instance.Log($"❌ Error fetching project: {ex.Message}");
                return null;
            }
        }

        public async Task SaveAsync(Project project)
        {
            if (_database == null) return;

            try
            {
                var existing = await _database.GetAll<Dictionary<string, object>>(
                    "SELECT id FROM projects WHERE id = ?",
                    new object[] { project.Id }
                );

                if (existing.Any())
                {
                    // Update
                    await _database.Execute(
                        "UPDATE projects SET title = ?, description = ?, order_index = ?, is_completed = ? WHERE id = ?",
                        new object[] {
                            project.Title,
                            project.Description,
                            project.Order,
                            project.IsCompleted ? 1 : 0,
                            project.Id
                        }
                    );
                    LogService.Instance.Log($"✅ Project updated: {project.Title}");
                }
                else
                {
                    // Insert
                    await _database.Execute(
                        "INSERT INTO projects (id, partition_key, title, description, order_index, is_completed, is_deleted, created_date) VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                        new object[] {
                            project.Id,
                            project.PartitionKey,
                            project.Title,
                            project.Description,
                            project.Order,
                            project.IsCompleted ? 1 : 0,
                            project.IsDeleted ? 1 : 0,
                            project.CreatedDate.ToString("O")
                        }
                    );
                    LogService.Instance.Log($"✅ Project created: {project.Title}");
                }
            }
            catch (Exception ex)
            {
                LogService.Instance.Log($"❌ Error saving project: {ex.Message}");
            }
        }

        public async Task DeleteAsync(string id)
        {
            if (_database == null) return;

            try
            {
                await _database.Execute(
                    "UPDATE projects SET is_deleted = 1 WHERE id = ?",
                    new object[] { id }
                );
                LogService.Instance.Log($"✅ Project deleted: {id}");
            }
            catch (Exception ex)
            {
                LogService.Instance.Log($"❌ Error deleting project: {ex.Message}");
            }
        }

        private static Project ConvertToProject(Dictionary<string, object> row)
        {
            return new Project
            {
                Id = row["id"]?.ToString() ?? "",
                PartitionKey = row["partition_key"]?.ToString() ?? "",
                Title = row["title"]?.ToString() ?? "",
                Description = row["description"]?.ToString() ?? "",
                Order = Convert.ToInt32(row["order_index"] ?? 0),
                IsCompleted = Convert.ToBoolean(row["is_completed"] ?? false),
                IsDeleted = Convert.ToBoolean(row["is_deleted"] ?? false),
                CreatedDate = DateTime.TryParse(row["created_date"]?.ToString(), out var dt) ? dt : DateTime.UtcNow
            };
        }
    }
}
