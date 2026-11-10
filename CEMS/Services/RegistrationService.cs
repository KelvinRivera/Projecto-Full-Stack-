using CEMS.Data;
using CEMS.Models;
using Microsoft.Data.Sqlite;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CEMS.Services;

public enum RegistrationAttemptStatus
{
    Success,
    EventNotFound,
    Unavailable,
    Duplicate,
    Full
}

public class RegistrationService
{
    private readonly ApplicationDbContext _context;
    private readonly TimeProvider _timeProvider;

    public RegistrationService(ApplicationDbContext context, TimeProvider timeProvider)
    {
        _context = context;
        _timeProvider = timeProvider;
    }

    public async Task<RegistrationAttemptStatus> TryRegisterAsync(string userId, int eventId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        // Lock first, then recheck everything against the committed state.
        var eventItem = await EventWriteLock.LoadAsync(_context, eventId);

        if (eventItem is null)
        {
            await transaction.RollbackAsync();
            return RegistrationAttemptStatus.EventNotFound;
        }

        var now = _timeProvider.GetLocalNow().DateTime;

        if (eventItem.Status != EventStatus.Published || eventItem.StartDateTime <= now)
        {
            await transaction.RollbackAsync();
            return RegistrationAttemptStatus.Unavailable;
        }

        var alreadyRegistered = await _context.Registrations
            .AnyAsync(registration => registration.UserId == userId && registration.EventId == eventId);

        if (alreadyRegistered)
        {
            await transaction.RollbackAsync();
            return RegistrationAttemptStatus.Duplicate;
        }

        var currentRegistrationCount = await _context.Registrations
            .CountAsync(registration => registration.EventId == eventId);

        if (currentRegistrationCount >= eventItem.Capacity)
        {
            await transaction.RollbackAsync();
            return RegistrationAttemptStatus.Full;
        }

        _context.Registrations.Add(new Registration
        {
            UserId = userId,
            EventId = eventId,
            CreatedAt = now
        });

        try
        {
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return RegistrationAttemptStatus.Success;
        }
        catch (DbUpdateException exception) when (IsUniqueRegistrationViolation(exception))
        {
            await transaction.RollbackAsync();
            _context.ChangeTracker.Clear();
            return RegistrationAttemptStatus.Duplicate;
        }
    }

    private static bool IsUniqueRegistrationViolation(DbUpdateException exception)
    {
        return exception.InnerException switch
        {
            // SQL Server duplicate-key codes.
            SqlException sql => sql.Number == 2601 || sql.Number == 2627,
            // SQLite: SQLITE_CONSTRAINT (19) with SQLITE_CONSTRAINT_UNIQUE (2067).
            SqliteException sqlite => sqlite.SqliteErrorCode == 19 && sqlite.SqliteExtendedErrorCode == 2067,
            _ => false
        };
    }
}
