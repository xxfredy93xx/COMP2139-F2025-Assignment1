using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.Identity?.Name ?? "Anonymous";

            var purchasedEvents = await _context.PurchasedEvents
                .Include(p => p.Event)
                .ThenInclude(e => e.Category)
                .Where(p => p.UserId == userId)
                .ToListAsync();

            return View(purchasedEvents);
        }

        public async Task<IActionResult> Privacy(string? searchTitle, int? categoryId, string? sortBy)
        {
            var eventsQuery = _context.Events.Include(e => e.Category).AsQueryable();

            if (!string.IsNullOrEmpty(searchTitle))
                eventsQuery = eventsQuery.Where(e => e.Title.ToLower().Contains(searchTitle.ToLower()));

            if (categoryId.HasValue && categoryId > 0)
                eventsQuery = eventsQuery.Where(e => e.CategoryId == categoryId.Value);

            eventsQuery = sortBy switch
            {
                "title" => eventsQuery.OrderBy(e => e.Title),
                "price" => eventsQuery.OrderBy(e => e.TicketPrice),
                "date" => eventsQuery.OrderBy(e => e.StartTimeDate),
                _ => eventsQuery
            };

            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(await eventsQuery.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> CreateEvent()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(Event ev)
        {
            if (ModelState.IsValid)
            {
                ev.StartTimeDate = System.DateTime.SpecifyKind(ev.StartTimeDate, System.DateTimeKind.Utc);
                _context.Events.Add(ev);
                await _context.SaveChangesAsync();
                return RedirectToAction("Privacy");
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", ev.CategoryId);
            return View(ev);
        }

        // --- ADDED EDIT AND DELETE SUPPORT ---

        [HttpGet]
        public async Task<IActionResult> EditEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", ev.CategoryId);
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(Event ev)
        {
            if (ModelState.IsValid)
            {
                ev.StartTimeDate = System.DateTime.SpecifyKind(ev.StartTimeDate, System.DateTimeKind.Utc);
                _context.Events.Update(ev);
                await _context.SaveChangesAsync();
                return RedirectToAction("Privacy");
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "Name", ev.CategoryId);
            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Privacy");
        }
    }
}
