using Microsoft.EntityFrameworkCore;
using UniversityEventManagement.Data;
using UniversityEventManagement.Models;
using UniversityEventManagement.Models.ViewModels;

namespace UniversityEventManagement.Repository
{
    public interface IFeedbackRepository : IGenericRepository<Feedback>
    {
        Task<bool> HasFeedbackAsync(int studentId, int eventId);
        Task<IEnumerable<Feedback>> GetByEventAsync(int eventId);
        Task<IEnumerable<FeedbackReportRowViewModel>> GetReportAsync();
    }

    public class FeedbackRepository : GenericRepository<Feedback>, IFeedbackRepository
    {
        public FeedbackRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> HasFeedbackAsync(int studentId, int eventId)
            => await _context.Feedbacks.AnyAsync(f => f.StudentId == studentId && f.EventId == eventId);

        public async Task<IEnumerable<Feedback>> GetByEventAsync(int eventId)
            => await _context.Feedbacks
                .Include(f => f.Student)
                .Where(f => f.EventId == eventId)
                .ToListAsync();

        public async Task<IEnumerable<FeedbackReportRowViewModel>> GetReportAsync()
        {
            return await _context.Feedbacks
                .Include(f => f.Event)
                .GroupBy(f => new { f.EventId, f.Event!.Title })
                .Select(g => new FeedbackReportRowViewModel
                {
                    EventId = g.Key.EventId,
                    EventTitle = g.Key.Title,
                    FeedbackCount = g.Count(),
                    AverageRating = Math.Round(g.Average(x => x.Rating), 2)
                })
                .OrderByDescending(r => r.AverageRating)
                .ToListAsync();
        }
    }
}
