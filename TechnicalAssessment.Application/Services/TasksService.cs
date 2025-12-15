using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.Application.Services.Interfaces;
using TechnicalAssessment.Domain.Entities;
using TechnicalAssessment.Infrastructure.Data;
using TechnicalAssessment.Infrastructure.Repositories.Interfaces;

namespace TechnicalAssessment.Application.Services
{
    public class TasksService : ITasksService
    {
        private readonly IGenericRepository<Tasks> _genericRepository;
        private readonly AppDbContext _context;

        public TasksService(IGenericRepository<Tasks> genericRepository, AppDbContext context)
        {
            _genericRepository = genericRepository;
            _context = context;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _genericRepository.GetByIdAsync(id);
            if (task != null)
            {
                _genericRepository.Delete(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Tasks>> GetAllAsync()
        {
            return await _genericRepository.GetAllAsync();
        }

        public async Task<Tasks?> GetByIdAsync(int id)
        {
            return await _genericRepository.GetByIdAsync(id);
        }

        public async Task<Tasks> InsertAsync(Tasks tasks)
        {
            await _genericRepository.AddAsync(tasks);
            await _context.SaveChangesAsync();

            return tasks;
        }

        public async Task UpdateAsync(Tasks tasks)
        {
            _genericRepository.Update(tasks);
            await _context.SaveChangesAsync();
        }
    }
}
