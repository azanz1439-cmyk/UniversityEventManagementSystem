using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;

namespace UniversityEventManagement.Repository
{
    public interface IEventRepository : IGenericRepository<Event>
    {
        Task<IEnumerable<Event>> SearchAsync(string? term, string? category, string? status);
        Task<Event?> GetWithDetailsAsync(int id);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<int> GetRegistrationCountAsync(int eventId);
    }

    public class EventRepository : GenericRepository<Event>, IEventRepository
    {
        public EventRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Event>> SearchAsync(string? term, string? category, string? status)
        {
            IQueryable<Event> query = _context.Events
                .Include(e => e.Creator)
                .Include(e => e.Registrations);

            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.Trim();
                query = query.Where(e =>
                    e.Title.Contains(term) ||
                    e.Description.Contains(term) ||
                    e.Venue.Contains(term) ||
                    e.Category.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(e => e.Category == category);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(e => e.Status == status);

            return await query.OrderBy(e => e.EventDate).ToListAsync();
        }

        public async Task<Event?> GetWithDetailsAsync(int id)
        {
            return await _context.Events
                .Include(e => e.Creator)
                .Include(e => e.Registrations).ThenInclude(r => r.Student)
                .Include(e => e.Feedbacks).ThenInclude(f => f.Student)
                .FirstOrDefaultAsync(e => e.EventId == id);
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _context.Events
                .Select(e => e.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<int> GetRegistrationCountAsync(int eventId)
        {
            return await _context.Registrations.CountAsync(r => r.EventId == eventId);
        }
    }
}
