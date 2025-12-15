using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.Application.Interfaces;
using TechnicalAssessment.Domain.Entities;
using TechnicalAssessment.Infrastructure.Data;
using TechnicalAssessment.Infrastructure.Repositories;
using TechnicalAssessment.Infrastructure.Repositories.Interfaces;

namespace TechnicalAssessment.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _genericRepository;
        private readonly AppDbContext _context;

        public UserService(IGenericRepository<User> genericRepository, AppDbContext context)
        {
            _genericRepository = genericRepository;
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _genericRepository.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _genericRepository.GetByIdAsync(id);
        }

        public async Task<User> InsertAsync(User user)
        {
            await _genericRepository.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task UpdateAsync(User user)
        {
            _genericRepository.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _genericRepository.GetByIdAsync(id);
            if (user != null)
            {
                _genericRepository.Delete(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
