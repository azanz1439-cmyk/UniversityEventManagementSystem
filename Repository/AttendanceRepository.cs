using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Repository
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<IEnumerable<Attendance>> GetByEventAsync(int eventId);
        Task<Attendance?> GetAsync(int studentId, int eventId);
        Task<double> GetOverallAttendancePercentageAsync();
    }

    public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Attendance>> GetByEventAsync(int eventId)
            => await _context.Attendances
                .Include(a => a.Student)
                .Where(a => a.EventId == eventId)
                .ToListAsync();

        public async Task<Attendance?> GetAsync(int studentId, int eventId)
            => await _context.Attendances
                .FirstOrDefaultAsync(a => a.StudentId == studentId && a.EventId == eventId);

        public async Task<double> GetOverallAttendancePercentageAsync()
        {
            var total = await _context.Attendances.CountAsync();
            if (total == 0) return 0;
            var present = await _context.Attendances.CountAsync(a => a.IsPresent);
            return Math.Round((double)present / total * 100, 1);
        }
    }
}
