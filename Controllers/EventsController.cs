using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityEventManagement.Helpers;
using UniversityEventManagement.Models;
using UniversityEventManagement.Repository;

namespace UniversityEventManagement.Controllers
{
    /// <summary>
    /// Event management module. Browsing/search is available to any logged-in
    /// user; create/edit/delete is restricted to Admins.
    /// </summary>
    [Authorize]
    public class EventsController : Controller
    {
        private readonly IEventRepository _events;
        private readonly IRegistrationRepository _registrations;

        public EventsController(IEventRepository events, IRegistrationRepository registrations)
        {
            _events = events;
            _registrations = registrations;
        }

        // GET: /Events
        public async Task<IActionResult> Index(string? term, string? category, string? status)
        {
            ViewBag.Categories = await _events.GetCategoriesAsync();
            ViewBag.Term = term;
            ViewBag.Category = category;
            ViewBag.Status = status;

            var list = await _events.SearchAsync(term, category, status);
            return View(list);
        }

        // GET: /Events/Search  -> AJAX partial (live search)
        [HttpGet]
        public async Task<IActionResult> Search(string? term, string? category, string? status)
        {
            var list = await _events.SearchAsync(term, category, status);
            return PartialView("_EventTable", list);
        }

        // GET: /Events/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _events.GetWithDetailsAsync(id);
            if (ev == null) return NotFound();

            ViewBag.IsRegistered = await _registrations.IsRegisteredAsync(User.GetUserId(), id);
            ViewBag.RegistrationCount = ev.Registrations.Count;
            return View(ev);
        }

        // GET: /Events/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View(new Event());

        // POST: /Events/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event model)
        {
            ValidateTimes(model);
            if (!ModelState.IsValid) return View(model);

            model.CreatedBy = User.GetUserId();
            await _events.AddAsync(model);
            await _events.SaveAsync();

            TempData["Success"] = "Event created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /Events/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event model)
        {
            if (id != model.EventId) return BadRequest();
            ValidateTimes(model);
            if (!ModelState.IsValid) return View(model);

            var existing = await _events.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.Category = model.Category;
            existing.Venue = model.Venue;
            existing.EventDate = model.EventDate;
            existing.StartTime = model.StartTime;
            existing.EndTime = model.EndTime;
            existing.Capacity = model.Capacity;
            existing.Status = model.Status;

            _events.Update(existing);
            await _events.SaveAsync();

            TempData["Success"] = "Event updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();

            _events.Remove(ev);
            await _events.SaveAsync();

            TempData["Success"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private void ValidateTimes(Event model)
        {
            if (model.EndTime <= model.StartTime)
                ModelState.AddModelError(nameof(model.EndTime), "End time must be after start time.");
        }
    }
}
