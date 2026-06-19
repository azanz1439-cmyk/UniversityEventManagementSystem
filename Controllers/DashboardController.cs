using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityEventManagement.Models.ViewModels;
using UniversityEventManagement.Repository;

namespace UniversityEventManagement.Controllers
{
    /// <summary>
    /// Admin dashboard: summary cards and Chart.js statistics.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IEventRepository _events;
        private readonly IUserRepository _users;
        private readonly IRegistrationRepository _registrations;
        private readonly IAttendanceRepository _attendance;

        public DashboardController(IEventRepository events, IUserRepository users,
            IRegistrationRepository registrations, IAttendanceRepository attendance)
        {
            _events = events;
            _users = users;
            _registrations = registrations;
            _attendance = attendance;
        }

        public async Task<IActionResult> Index()
        {
            var allEvents = (await _events.GetAllAsync()).ToList();
            var allRegistrations = (await _registrations.GetAllAsync()).ToList();

            var vm = new DashboardViewModel
            {
                TotalEvents = allEvents.Count,
                TotalStudents = await _users.GetStudentCountAsync(),
                TotalRegistrations = allRegistrations.Count,
                AttendancePercentage = await _attendance.GetOverallAttendancePercentageAsync()
            };

            // Monthly events for the current year.
            var year = DateTime.Today.Year;
            for (int m = 1; m <= 12; m++)
            {
                vm.MonthLabels.Add(CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(m));
                vm.MonthlyEventCounts.Add(allEvents.Count(e => e.EventDate.Year == year && e.EventDate.Month == m));
            }

            // Registrations per event (top 6).
            var top = allEvents
                .Select(e => new { e.Title, Count = allRegistrations.Count(r => r.EventId == e.EventId) })
                .OrderByDescending(x => x.Count)
                .Take(6)
                .ToList();

            foreach (var t in top)
            {
                vm.EventTitles.Add(t.Title);
                vm.RegistrationCounts.Add(t.Count);
            }

            return View(vm);
        }
    }
}
