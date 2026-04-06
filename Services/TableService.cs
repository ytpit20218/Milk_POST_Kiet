using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MilkTeaPOS.Models;
using MilkTeaPOS.ViewModels;

namespace MilkTeaPOS.Services;

public class TableService
{
    /// <summary>
    /// Load all tables (read-only).
    /// Each call creates its own DbContext to avoid concurrency issues.
    /// </summary>
    public async Task<List<TableViewModel>> GetAllAsync()
    {
        using var context = new PostgresContext();

        var tables = await context.Tables
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync();

        return tables.Select(t => new TableViewModel
        {
            Id = t.Id,
            Name = t.Name,
            Status = t.Status?.ToString(),
            Capacity = t.Capacity ?? 0,
            Location = t.Location,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        }).ToList();
    }

    /// <summary>
    /// Search tables by keyword, status, and location (read-only).
    /// </summary>
    public async Task<List<TableViewModel>> SearchAsync(string? keyword, string? status, string? location)
    {
        using var context = new PostgresContext();

        var query = context.Tables
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lower = keyword.ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(lower));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TableStatus>(status, out var statusEnum))
        {
            query = query.Where(t => t.Status == statusEnum);
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var lower = location.ToLower();
            query = query.Where(t => t.Location != null && t.Location.ToLower().Contains(lower));
        }

        var tables = await query
            .OrderBy(t => t.Name)
            .ToListAsync();

        return tables.Select(t => new TableViewModel
        {
            Id = t.Id,
            Name = t.Name,
            Status = t.Status?.ToString(),
            Capacity = t.Capacity ?? 0,
            Location = t.Location,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        }).ToList();
    }

    /// <summary>
    /// Add a new table.
    /// </summary>
    public async Task AddAsync(Table table)
    {
        using var context = new PostgresContext();

        table.Id = Guid.NewGuid();
        table.CreatedAt = DateTime.UtcNow;
        table.UpdatedAt = DateTime.UtcNow;

        context.Tables.Add(table);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Update an existing table by Id.
    /// </summary>
    public async Task<bool> UpdateAsync(Guid id, Action<Table> applyChanges)
    {
        using var context = new PostgresContext();

        var table = await context.Tables.FirstOrDefaultAsync(t => t.Id == id);
        if (table == null) return false;

        applyChanges(table);
        table.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Check if a table has order references before deleting.
    /// Returns: (hasOrders, found)
    /// </summary>
    public async Task<(bool hasOrders, bool found)> CheckBeforeDeleteAsync(Guid id)
    {
        using var context = new PostgresContext();

        var exists = await context.Tables
            .AsNoTracking()
            .AnyAsync(t => t.Id == id);

        if (!exists) return (false, false);

        var hasOrders = await context.Orders
            .AsNoTracking()
            .AnyAsync(o => o.TableId == id);

        return (hasOrders, true);
    }

    /// <summary>
    /// Hard-delete a table (only when no order references).
    /// </summary>
    public async Task<bool> HardDeleteAsync(Guid id)
    {
        using var context = new PostgresContext();

        var table = await context.Tables.FirstOrDefaultAsync(t => t.Id == id);
        if (table == null) return false;

        context.Tables.Remove(table);
        await context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Check if a table name already exists (for duplicate validation).
    /// </summary>
    public async Task<bool> IsNameExistsAsync(string name, Guid? excludeId = null)
    {
        using var context = new PostgresContext();

        var lower = name.ToLower();
        var query = context.Tables
            .AsNoTracking()
            .Where(t => t.Name.ToLower() == lower);

        if (excludeId.HasValue)
        {
            query = query.Where(t => t.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
