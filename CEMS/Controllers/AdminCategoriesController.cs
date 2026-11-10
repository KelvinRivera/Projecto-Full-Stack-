using CEMS.Data;
using CEMS.Models;
using CEMS.Models.ViewModels;
using CEMS.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CEMS.Controllers;

// FR-ADM-005-007 / BR-CAT-001-002.
// Layers: [Required]/[StringLength] input contract -> Trim -> collation-aware pre-check (friendly feedback)
// -> unique index and Restrict FK (final persisted guarantees).
[Authorize(Roles = RoleNames.Administrator)]
public class AdminCategoriesController : Controller
{
    private const string DuplicateNameMessage = "A Category with this name already exists.";
    private const string InUseMessage = "This Category is in use and cannot be deleted.";
    private const string EventCategoryForeignKey = "FK_Events_Categories_CategoryId";

    private readonly ApplicationDbContext _context;

    public AdminCategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories.AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryInputModel model)
    {
        await ValidateUniqueNameAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category { Name = model.Name.Trim() };
        _context.Categories.Add(category);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueCategoryNameViolation(exception))
        {
            _context.Entry(category).State = EntityState.Detached;
            ModelState.AddModelError(nameof(CategoryInputModel.Name), DuplicateNameMessage);
            return View(model);
        }

        TempData["StatusMessage"] = $"{category.Name} was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        return View(new CategoryInputModel { Name = category.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryInputModel model)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        // Exclude the current record so an unchanged name is valid.
        await ValidateUniqueNameAsync(model, excludedCategoryId: category.Id);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        category.Name = model.Name.Trim();

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueCategoryNameViolation(exception))
        {
            _context.Entry(category).State = EntityState.Detached;
            ModelState.AddModelError(nameof(CategoryInputModel.Name), DuplicateNameMessage);
            return View(model);
        }

        TempData["StatusMessage"] = $"{category.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    // Confirmation GET is read-only.
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Categories.AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new CategoryDeleteViewModel
            {
                Id = category.Id,
                Name = category.Name,
                IsInUse = category.Events.Any()
            })
            .SingleOrDefaultAsync();

        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        // Recheck current relational state; the Restrict FK is the final backstop.
        var isInUse = await _context.Events.AnyAsync(eventItem => eventItem.CategoryId == category.Id);

        if (isInUse)
        {
            TempData["ErrorMessage"] = InUseMessage;
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsEventCategoryReferenceViolation(exception))
        {
            _context.Entry(category).State = EntityState.Detached;
            TempData["ErrorMessage"] = InUseMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["StatusMessage"] = $"{category.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUniqueNameAsync(CategoryInputModel model, int? excludedCategoryId = null)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return;
        }

        var candidateName = model.Name.Trim();
        var others = _context.Categories.AsNoTracking()
            .Where(category => !excludedCategoryId.HasValue || category.Id != excludedCategoryId.Value);

        // EF.Functions.Collate needs a constant collation, so each provider has its own literal.
        var duplicateExists = _context.Database.IsSqlServer()
            ? await others.AnyAsync(category =>
                EF.Functions.Collate(category.Name, ApplicationDbContext.CategoryNameCollation) == candidateName)
            : await others.AnyAsync(category =>
                EF.Functions.Collate(category.Name, ApplicationDbContext.SqliteCategoryNameCollation) == candidateName);

        if (duplicateExists)
        {
            ModelState.AddModelError(nameof(CategoryInputModel.Name), DuplicateNameMessage);
        }
    }

    // Narrow classification: only the named Category-name uniqueness conflict maps to field feedback.
    private static bool IsUniqueCategoryNameViolation(DbUpdateException exception)
    {
        return exception.InnerException switch
        {
            SqlException sql => (sql.Number == 2601 || sql.Number == 2627) &&
                sql.Message.Contains(ApplicationDbContext.CategoryNameIndex, StringComparison.OrdinalIgnoreCase),
            // SQLITE_CONSTRAINT_UNIQUE; SQLite reports the column rather than the index name.
            SqliteException sqlite => sqlite.SqliteErrorCode == 19 && sqlite.SqliteExtendedErrorCode == 2067 &&
                sqlite.Message.Contains("Categories.Name", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static bool IsEventCategoryReferenceViolation(DbUpdateException exception)
    {
        return exception.InnerException switch
        {
            SqlException sql => sql.Number == 547 &&
                sql.Message.Contains(EventCategoryForeignKey, StringComparison.OrdinalIgnoreCase),
            // SQLITE_CONSTRAINT_FOREIGNKEY; SQLite does not name the constraint.
            SqliteException sqlite => sqlite.SqliteErrorCode == 19 && sqlite.SqliteExtendedErrorCode == 787,
            _ => false
        };
    }
}
