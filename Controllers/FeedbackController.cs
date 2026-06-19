using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityEventManagement.Helpers;
using UniversityEventManagement.Models;
using UniversityEventManagement.Repository;

namespace UniversityEventManagement.Controllers
{
    /// <summary>
    /// Feedback module. Students submit feedback/ratings for events they
    /// registered for; Admins view aggregated feedback reports.
    /// </summary>
    [Authorize]
    public class FeedbackController : Controller
    {
        private readonly IFeedbackRepository _feedback;
        private readonly IRegistrationRepository _registrations;
        private readonly IEventRepository _events;

        public FeedbackController(IFeedbackRepository feedback,
            IRegistrationRepository registrations, IEventRepository events)
        {
            _feedback = feedback;
            _registrations = registrations;
            _events = events;
        }

        // GET: /Feedback/Create/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();

            var studentId = User.GetUserId();
            if (!await _registrations.IsRegisteredAsync(studentId, id))
            {
                TempData["Error"] = "You can only give feedback for events you registered for.";
                return RedirectToAction("Details", "Events", new { id });
            }

            if (await _feedback.HasFeedbackAsync(studentId, id))
            {
                TempData["Error"] = "You have already submitted feedback for this event.";
                return RedirectToAction("Details", "Events", new { id });
            }

            ViewBag.EventTitle = ev.Title;
            return View(new Feedback { EventId = id });
        }

        // POST: /Feedback/Create
        [HttpPost]
        [Authorize(Roles = "Student")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Feedback model)
        {
            var studentId = User.GetUserId();
            ModelState.Remove(nameof(Feedback.Student));
            ModelState.Remove(nameof(Feedback.Event));

            if (!ModelState.IsValid)
            {
                var ev = await _events.GetByIdAsync(model.EventId);
                ViewBag.EventTitle = ev?.Title;
                return View(model);
            }

            if (await _feedback.HasFeedbackAsync(studentId, model.EventId))
            {
                TempData["Error"] = "You have already submitted feedback for this event.";
                return RedirectToAction("Details", "Events", new { id = model.EventId });
            }

            model.StudentId = studentId;
            model.SubmittedDate = DateTime.Now;
            await _feedback.AddAsync(model);
            await _feedback.SaveAsync();

            TempData["Success"] = "Thank you for your feedback!";
            return RedirectToAction("Details", "Events", new { id = model.EventId });
        }

        // GET: /Feedback/Report  (Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Report()
        {
            var report = await _feedback.GetReportAsync();
            return View(report);
        }

        // GET: /Feedback/EventFeedback/5  (Admin – detailed list)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EventFeedback(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();

            ViewBag.EventTitle = ev.Title;
            var list = await _feedback.GetByEventAsync(id);
            return View(list);
        }
    }
}
