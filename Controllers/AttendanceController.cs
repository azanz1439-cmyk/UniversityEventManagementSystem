using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityEventManagement.Models;
using UniversityEventManagement.Models.ViewModels;
using UniversityEventManagement.Repository;

namespace UniversityEventManagement.Controllers
{
    /// <summary>
    /// Attendance management module (Admin only). Admin marks/updates attendance
    /// for students registered to an event and views attendance records.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AttendanceController : Controller
    {
        private readonly IEventRepository _events;
        private readonly IRegistrationRepository _registrations;
        private readonly IAttendanceRepository _attendance;

        public AttendanceController(IEventRepository events,
            IRegistrationRepository registrations, IAttendanceRepository attendance)
        {
            _events = events;
            _registrations = registrations;
            _attendance = attendance;
        }

        // GET: /Attendance  -> choose an event
        public async Task<IActionResult> Index()
        {
            var events = await _events.GetAllAsync();
            return View(events);
        }

        // GET: /Attendance/Mark/5
        public async Task<IActionResult> Mark(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();

            var registrations = await _registrations.GetByEventAsync(id);
            var attendance = (await _attendance.GetByEventAsync(id)).ToList();

            var vm = new MarkAttendanceViewModel
            {
                EventId = ev.EventId,
                EventTitle = ev.Title,
                EventDate = ev.EventDate,
                Students = registrations.Select(r =>
                {
                    var record = attendance.FirstOrDefault(a => a.StudentId == r.StudentId);
                    return new AttendanceRowViewModel
                    {
                        StudentId = r.StudentId,
                        StudentName = r.Student?.Name ?? "",
                        StudentEmail = r.Student?.Email ?? "",
                        AttendanceId = record?.AttendanceId,
                        IsPresent = record?.IsPresent ?? false
                    };
                }).ToList()
            };

            return View(vm);
        }

        // POST: /Attendance/Save  (AJAX – mark/update a single student)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(int eventId, int studentId, bool isPresent)
        {
            var existing = await _attendance.GetAsync(studentId, eventId);
            if (existing == null)
            {
                await _attendance.AddAsync(new Attendance
                {
                    EventId = eventId,
                    StudentId = studentId,
                    IsPresent = isPresent,
                    AttendanceDate = DateTime.Now
                });
            }
            else
            {
                existing.IsPresent = isPresent;
                existing.AttendanceDate = DateTime.Now;
                _attendance.Update(existing);
            }

            await _attendance.SaveAsync();
            return Json(new { success = true, message = "Attendance saved." });
        }

        // GET: /Attendance/Records/5
        public async Task<IActionResult> Records(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();

            ViewBag.EventTitle = ev.Title;
            var records = await _attendance.GetByEventAsync(id);
            return View(records);
        }
    }
}
