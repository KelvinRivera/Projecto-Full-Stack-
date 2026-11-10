using CEMS.Data;
using CEMS.Models;
using CEMS.Models.ViewModels;
using CEMS.Security;
using CEMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CEMS.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class AdminController : Controller
{
    private const int DefaultPageSize = 10;
    private static readonly int[] AllowedPageSizes = { 10, 25, 50 };

    private readonly ApplicationDbContext _context;
    private readonly TimeProvider _timeProvider;

    public AdminController(ApplicationDbContext context, TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    [HttpGet]
    public IActionResult Index() => View();

    // FR-ADM-003: all owners and all statuses, bounded 10/25/50 pages.
    [HttpGet]
    public async Task<IActionResult> Events(int? page, int? pageSize)
    {
        // Same input contract as the public catalog, but NOT its public eligibility predicate.
        if (Request.Query.ContainsKey(nameof(pageSize)) &&
            (!pageSize.HasValue || !AllowedPageSizes.Contains(pageSize.Value)))
        {
            return InvalidRequest("Invalid Page Size", "Choose a page size of 10, 25, or 50.");
        }

        var selectedPageSize = pageSize.GetValueOrDefault(DefaultPageSize);
        var query = _context.Events.AsNoTracking(); // All owners, all statuses.
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)selectedPageSize);

        var currentPage = Math.Max(1, page.GetValueOrDefault(1));
        if (totalPages == 0) currentPage = 1;
        else if (currentPage > totalPages) currentPage = totalPages;

        var offset = ((long)currentPage - 1) * selectedPageSize;
        if (offset > int.MaxValue)
        {
            return InvalidRequest("Page Range Unavailable", "Choose an earlier page in Administrator Event Oversight.");
        }

        var events = await query
            .Include(item => item.Category)
            .Include(item => item.Organizer)
            .OrderBy(item => item.StartDateTime)
            .ThenBy(item => item.Id)
            .Skip((int)offset)
            .Take(selectedPageSize)
            .ToListAsync();

        return View(new AdminEventsViewModel
        {
            Events = events,
            TotalCount = totalCount,
            CurrentPage = currentPage,
            PageSize = selectedPageSize,
            TotalPages = totalPages,
            PageSizeOptions = AllowedPageSizes
        });
    }

    // FR-ADM-004 / FR-EVT-010: cross-owner cancellation of an eligible Published Event.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelEvent(int id, int? page, int? pageSize)
    {
        // Navigation state is untrusted and never influences cancellation authorization.
        var returnPage = Math.Max(1, page.GetValueOrDefault(1));
        var returnPageSize = pageSize.HasValue && AllowedPageSizes.Contains(pageSize.Value)
            ? pageSize.Value
            : DefaultPageSize;
        var returnRoute = new { page = returnPage, pageSize = returnPageSize };

        // Lesson 9: decide on the locked Event row shared with Edit/Register/Publish.
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var eventItem = await EventWriteLock.LoadAsync(_context, id);

        if (eventItem is null)
        {
            await transaction.RollbackAsync();
            return NotFound();
        }

        if (eventItem.Status != EventStatus.Published)
        {
            await transaction.RollbackAsync();
            TempData["ErrorMessage"] = "Only a Published Event can be cancelled.";
            return RedirectToAction(nameof(Events), returnRoute);
        }

        if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
        {
            await transaction.RollbackAsync();
            TempData["ErrorMessage"] = "A Published Event can be cancelled only before it starts.";
            return RedirectToAction(nameof(Events), returnRoute);
        }

        // Only the status changes; OrganizerId and the Event row are preserved.
        eventItem.Status = EventStatus.Cancelled;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["StatusMessage"] = $"{eventItem.Title} was cancelled by an Administrator.";
        return RedirectToAction(nameof(Events), returnRoute);
    }

    private ViewResult InvalidRequest(string title, string message)
    {
        Response.StatusCode = StatusCodes.Status400BadRequest;
        return View("BadRequest", new ErrorPageViewModel
        {
            Title = title,
            Message = message,
            ReturnUrl = Url.Action(nameof(Events), "Admin"),
            ReturnLabel = "Return to Administrator Event Oversight"
        });
    }
}
