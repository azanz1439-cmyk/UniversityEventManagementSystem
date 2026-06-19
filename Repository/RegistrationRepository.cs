using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Repository
{
    public interface IRegistrationRepository : IGenericRepository<Registration>
    {
        Task<bool> IsRegisteredAsync(int studentId, int eventId);
        Task<IEnumerable<Registration>> GetByStudentAsync(int studentId);
        Task<IEnumerable<Registration>> GetByEventAsync(int eventId);
        Task<Registration?> GetAsync(int studentId, int eventId);
    }

    public class RegistrationRepository : GenericRepository<Registration>, IRegistrationRepository
    {
        public RegistrationRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> IsRegisteredAsync(int studentId, int eventId)
            => await _context.Registrations.AnyAsync(r => r.StudentId == studentId && r.EventId == eventId);

        public async Task<IEnumerable<Registration>> GetByStudentAsync(int studentId)
            => await _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.StudentId == studentId)
                .OrderByDescending(r => r.RegistrationDate)
                .ToListAsync();

        public async Task<IEnumerable<Registration>> GetByEventAsync(int eventId)
            => await _context.Registrations
                .Include(r => r.Student)
                .Where(r => r.EventId == eventId)
                .ToListAsync();

        public async Task<Registration?> GetAsync(int studentId, int eventId)
            => await _context.Registrations
                .FirstOrDefaultAsync(r => r.StudentId == studentId && r.EventId == eventId);
    }
}
