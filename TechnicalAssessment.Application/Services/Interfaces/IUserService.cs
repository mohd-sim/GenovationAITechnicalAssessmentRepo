using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.Domain.Entities;

namespace TechnicalAssessment.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> InsertAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
    }
}
