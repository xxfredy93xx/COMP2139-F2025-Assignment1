using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment1.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Shows purchased events
        public async Task<IActionResult> Index()
        {
            var userId = User.Identity?.Name ?? "Anonymous";
            var purchased = await _context.PurchasedEvents
                .Include(p => p.Event)
                .ThenInclude(e => e.Category)
                .Where(p => p.UserId == userId)
                .ToListAsync();

            return View(purchased); // Views/Events/Index.cshtml
        }

        // CREATE
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event ev)
        {
            if (ModelState.IsValid)
            {
                ev.StartTimeDate = DateTime.SpecifyKind(ev.StartTimeDate, DateTimeKind.Utc);
                _context.Events.Add(ev);
                await _context.SaveChangesAsync();
                return RedirectToAction("Privacy", "Home");
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", ev.CategoryId);
            return View(ev);
        }

        // EDIT
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", ev.CategoryId);
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Event ev)
        {
            if (ModelState.IsValid)
            {
                var existingEvent = await _context.Events.FindAsync(ev.EventId);
                if (existingEvent == null) return NotFound();

                existingEvent.Title = ev.Title;
                existingEvent.StartTimeDate = DateTime.SpecifyKind(ev.StartTimeDate, DateTimeKind.Utc);
                existingEvent.TicketPrice = ev.TicketPrice;
                existingEvent.TicketsAvailable = ev.TicketsAvailable;
                existingEvent.CategoryId = ev.CategoryId;
                existingEvent.Description = ev.Description;

                await _context.SaveChangesAsync();
                return RedirectToAction("Privacy", "Home");
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", ev.CategoryId);
            return View(ev);
        }

        // DELETE
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.Include(e => e.Category).FirstOrDefaultAsync(e => e.EventId == id);
            if (ev == null) return NotFound();
            return View(ev); // Optional confirmation view
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Privacy", "Home");
        }

        // PURCHASE
        [HttpGet]
        public async Task<IActionResult> Purchase(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Purchase(int eventId, int quantity, string guestName, string guestEmail)
        {
            var ev = await _context.Events.Include(e => e.PurchasedEvents).FirstOrDefaultAsync(e => e.EventId == eventId);
            if (ev == null || quantity <= 0 || quantity > ev.TicketsAvailable)
            {
                TempData["Error"] = ev == null ? "Event not found." :
                    quantity <= 0 ? "Quantity must be at least 1." :
                    $"Cannot purchase {quantity} tickets. Only {ev.TicketsAvailable} available.";
                return RedirectToAction("Privacy", "Home");
            }

            ev.TicketsAvailable -= quantity;
            _context.Events.Update(ev);

            var purchased = new PurchasedEvent
            {
                EventId = ev.EventId,
                UserId = User.Identity?.Name ?? "Anonymous",
                GuestName = guestName,
                GuestEmail = guestEmail,
                Quantity = quantity,
                PurchaseDate = DateTime.UtcNow
            };
            _context.PurchasedEvents.Add(purchased);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Purchased {quantity} tickets for {ev.Title}.";
            return RedirectToAction("Index"); // Purchased events
        }
    }
}
