using CEMS.Data;
using Microsoft.EntityFrameworkCore;

namespace CEMS.Services;

/// <summary>
/// Acquires the write lock that serializes every writer touching one Event's capacity decision.
/// The caller must already have an open transaction; the lock is held until it commits or rolls back.
///
/// A no-op UPDATE is provider neutral: SQL Server takes an exclusive lock on the Event row, and
/// SQLite takes the database write lock. Either way, competing Register / Capacity Edit / Delete
/// transactions wait here and then recheck authoritative state.
/// </summary>
public static class EventRowLock
{
    public static async Task<bool> AcquireAsync(ApplicationDbContext context, int eventId)
    {
        var affected = await context.Database.ExecuteSqlInterpolatedAsync(
            $@"UPDATE ""Events"" SET ""Capacity"" = ""Capacity"" WHERE ""Id"" = {eventId}");

        return affected > 0;
    }

    public static async Task<bool> AcquireOwnedAsync(ApplicationDbContext context, int eventId, string organizerId)
    {
        var affected = await context.Database.ExecuteSqlInterpolatedAsync(
            $@"UPDATE ""Events"" SET ""Capacity"" = ""Capacity"" WHERE ""Id"" = {eventId} AND ""OrganizerId"" = {organizerId}");

        return affected > 0;
    }
}
