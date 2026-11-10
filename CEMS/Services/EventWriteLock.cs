using CEMS.Data;
using CEMS.Models;
using Microsoft.EntityFrameworkCore;

namespace CEMS.Services;

/// <summary>
/// Single documented Event-lock acquisition protocol for every writer that decides on mutable
/// Event state (Register, Capacity Edit, Draft Delete, Publish, Organizer/Administrator Cancel,
/// and participant Registration Cancel).
///
/// The caller MUST already have an open transaction. The lock comes from <see cref="EventRowLock"/>
/// (a provider-neutral no-op UPDATE: an exclusive row lock on SQL Server, the database write lock on
/// SQLite) and is held until the caller commits or rolls back. The Event is loaded only AFTER the lock,
/// so every decision observes the latest committed state.
///
/// Note: the course text uses SELECT ... WITH (UPDLOCK, HOLDLOCK). That hint is SQL Server-only and
/// would fail on this project's SQLite Development database, so the inherited no-op UPDATE is kept.
/// </summary>
public static class EventWriteLock
{
    public static async Task<Event?> LoadAsync(ApplicationDbContext context, int eventId)
    {
        if (!await EventRowLock.AcquireAsync(context, eventId))
        {
            return null;
        }

        return await context.Events.SingleOrDefaultAsync(item => item.Id == eventId);
    }
}
