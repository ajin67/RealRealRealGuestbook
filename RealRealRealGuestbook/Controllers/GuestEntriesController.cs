using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealRealRealGuestbook.Data;
using RealRealRealGuestbook.Models;

namespace RealRealRealGuestbook.Controllers;

public class GuestEntriesController : Controller
{
    // This is the "context" variable the methods are looking for
    private readonly RealRealRealGuestbookContext context;

    // This constructor connects the database when the controller starts
    public GuestEntriesController(RealRealRealGuestbookContext _context)
    {
        context = _context;
    }

    // GET: GuestEntries (The Wall)
    public async Task<IActionResult> Index()
    {
        var entries = await context.GuestEntry
            .Where(x => x.IsVisible) // ONLY show visible posts to the public
            .OrderByDescending(x => x.DatePosted)
            .ToListAsync();
        return View(entries);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleVisibility(int id)
    {
        var entry = await context.GuestEntry.FindAsync(id);
        if (entry != null)
        {
            // Flip the switch: if it's true, make it false. If false, make it true.
            entry.IsVisible = !entry.IsVisible;
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Admin));
    }

    // GET: GuestEntries/Create
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Message")] GuestEntry guestEntry)
    {
        if (ModelState.IsValid)
        {
            guestEntry.DatePosted = DateTime.Now;

            // Force the post to be visible by default
            guestEntry.IsVisible = true;

            context.Add(guestEntry);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(guestEntry);
    }

    // GET: GuestEntries/Admin
    public async Task<IActionResult> Admin()
    {
        // Fetch all entries so the Admin sees everything (even hidden ones)
        var entries = await context.GuestEntry.OrderByDescending(x => x.DatePosted).ToListAsync();
        return View(entries);
    }

    // GET: GuestEntries/AdminEdit/5
    public async Task<IActionResult> AdminEdit(int? id)
    {
        if (id == null) return NotFound();

        var guestEntry = await context.GuestEntry.FindAsync(id);
        if (guestEntry == null) return NotFound();

        return View(guestEntry);
    }

    // POST: GuestEntries/AdminEdit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdminEdit(int id, [Bind("Id,Name,Message,DatePosted")] GuestEntry guestEntry)
    {
        if (id != guestEntry.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(guestEntry);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.GuestEntry.Any(e => e.Id == guestEntry.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Admin));
        }
        return View(guestEntry);
    }

    // POST: GuestEntries/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var guestEntry = await context.GuestEntry.FindAsync(id);
        if (guestEntry != null)
        {
            context.GuestEntry.Remove(guestEntry);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Admin));
    }
}