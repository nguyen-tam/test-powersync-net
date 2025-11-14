using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestPowerSync.DataModel;

namespace TestPowerSync.DataAccess
{
    public interface IProjectDataAccess
    {
        Task<bool> InitializeAsync();
        Task<List<Project>> GetAllAsync();
        Task<Project> GetByIdAsync(string id);
        Task SaveAsync(Project project);
        Task DeleteAsync(string id);
        string DatabaseType { get; }
        bool IsInitialized { get; }
    }
}
