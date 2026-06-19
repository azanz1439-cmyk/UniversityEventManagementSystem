using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Repository
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> GetStudentsAsync();
        Task<int> GetStudentCountAsync();
    }

    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
            => await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<bool> EmailExistsAsync(string email)
            => await _context.Users.AnyAsync(u => u.Email == email);

        public async Task<IEnumerable<User>> GetStudentsAsync()
            => await _context.Users.Where(u => u.Role == "Student").OrderBy(u => u.Name).ToListAsync();

        public async Task<int> GetStudentCountAsync()
            => await _context.Users.CountAsync(u => u.Role == "Student");
    }
}
