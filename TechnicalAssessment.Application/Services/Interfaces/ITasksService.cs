using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.Domain.Entities;

namespace TechnicalAssessment.Application.Services.Interfaces
{
    public interface ITasksService
    {
        Task<IEnumerable<Tasks>> GetAllAsync();
        Task<Tasks?> GetByIdAsync(int id);
        Task<Tasks> InsertAsync(Tasks tasks);
        Task UpdateAsync(Tasks tasks);
        Task DeleteAsync(int id);
    }
}
