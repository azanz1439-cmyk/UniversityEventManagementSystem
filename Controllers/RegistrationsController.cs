using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityEventManagement.Helpers;
using UniversityEventManagement.Models;
using UniversityEventManagement.Repository;

namespace UniversityEventManagement.Controllers
{
    /// <summary>
    /// Event registration module for Students: register, cancel and view
    /// "My Registrations". Includes capacity and duplicate-registration checks.
    /// </summary>
    [Authorize(Roles = "Student")]
    public class RegistrationsController : Controller
    {
        private readonly IRegistrationRepository _registrations;
        private readonly IEventRepository _events;

        public RegistrationsController(IRegistrationRepository registrations, IEventRepository events)
        {
            _registrations = registrations;
            _events = events;
        }

        // GET: /Registrations  -> My Registrations
        public async Task<IActionResult> Index()
        {
            var list = await _registrations.GetByStudentAsync(User.GetUserId());
            return View(list);
        }

        // POST: /Registrations/Register/5  (AJAX or form)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventId)
        {
            var studentId = User.GetUserId();
            var ev = await _events.GetByIdAsync(eventId);

            if (ev == null)
                return Json(new { success = false, message = "Event not found." });

            if (ev.Status == "Completed" || ev.Status == "Cancelled")
                return Json(new { success = false, message = "Registration is closed for this event." });

            // Duplicate registration prevention.
            if (await _registrations.IsRegisteredAsync(studentId, eventId))
                return Json(new { success = false, message = "You are already registered for this event." });

            // Capacity check.
            var count = await _events.GetRegistrationCountAsync(eventId);
            if (count >= ev.Capacity)
                return Json(new { success = false, message = "Sorry, this event is full." });

            await _registrations.AddAsync(new Registration
            {
                StudentId = studentId,
                EventId = eventId,
                RegistrationDate = DateTime.Now
            });
            await _registrations.SaveAsync();

            var newCount = count + 1;
            return Json(new
            {
                success = true,
                message = "Registered successfully!",
                seatsLeft = ev.Capacity - newCount,
                registered = newCount
            });
        }

        // POST: /Registrations/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int eventId)
        {
            var studentId = User.GetUserId();
            var reg = await _registrations.GetAsync(studentId, eventId);
            if (reg == null)
                return Json(new { success = false, message = "Registration not found." });

            _registrations.Remove(reg);
            await _registrations.SaveAsync();

            return Json(new { success = true, message = "Registration cancelled." });
        }
    }
}
