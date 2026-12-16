using Microsoft.EntityFrameworkCore;
using Work.Models;

namespace Work.Services;

public sealed class DatabaseService : IDatabaseService
{
    public async Task<IReadOnlyList<Equipment>> LoadEquipmentAsync()
    {
        await using var context = new DBContext();
        return await context.Equipment
            .AsNoTracking()
            .Include(x => x.Model)
            .Include(x => x.Status)
            .Include(x => x.Workshop)
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.InventoryNumber)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Workshop>> LoadWorkshopsAsync()
    {
        await using var context = new DBContext();
        return await context.Workshops.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<IReadOnlyList<EquipmentStatus>> LoadEquipmentStatusesAsync()
    {
        await using var context = new DBContext();
        return await context.EquipmentStatuses.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<IReadOnlyList<EquipmentModel>> LoadEquipmentModelsAsync()
    {
        await using var context = new DBContext();
        return await context.EquipmentModels.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<IReadOnlyList<WorkOrder>> LoadWorkOrdersAsync()
    {
        await using var context = new DBContext();
        return await context.WorkOrders
            .AsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.Status)
            .Include(x => x.MaintenanceType)
            .Include(x => x.WorkOrderAssignment)
            .ThenInclude(x => x.Team)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<MaintenanceSchedule>> LoadSchedulesAsync()
    {
        await using var context = new DBContext();
        return await context.MaintenanceSchedules
            .AsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.MaintenanceType)
            .Include(x => x.Team)
            .OrderBy(x => x.PlannedDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<RepairTeam>> LoadTeamsAsync()
    {
        await using var context = new DBContext();
        return await context.RepairTeams
            .AsNoTracking()
            .Include(x => x.Specialization)
            .Include(x => x.Workshop)
            .Include(x => x.Users)
            .Include(x => x.WorkOrderAssignments)
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<TeamSpecialization>> LoadTeamSpecializationsAsync()
    {
        await using var context = new DBContext();
        return await context.TeamSpecializations.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<IReadOnlyList<Material>> LoadMaterialsAsync()
    {
        await using var context = new DBContext();
        return await context.Materials
            .AsNoTracking()
            .Include(x => x.Unit)
            .Include(x => x.Warehouse)
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Warehouse>> LoadWarehousesAsync()
    {
        await using var context = new DBContext();
        return await context.Warehouses.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<IReadOnlyList<MaintenanceType>> LoadMaintenanceTypesAsync()
    {
        await using var context = new DBContext();
        return await context.MaintenanceTypes.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync();
    }

    public async Task<IReadOnlyList<FailureCause>> LoadFailureCausesAsync()
    {
        await using var context = new DBContext();
        return await context.FailureCauses.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<IReadOnlyList<WorkOrderStatus>> LoadWorkOrderStatusesAsync()
    {
        await using var context = new DBContext();
        return await context.WorkOrderStatuses.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task SaveEquipmentAsync(Equipment equipment)
    {
        await using var context = new DBContext();
        context.Equipment.Add(equipment);
        await context.SaveChangesAsync();
    }

    public async Task SaveScheduleAsync(MaintenanceSchedule schedule)
    {
        await using var context = new DBContext();
        context.MaintenanceSchedules.Add(schedule);
        await context.SaveChangesAsync();
    }

    public async Task<long> GetWorkshopMasterIdAsync(long equipmentId, long? preferredMasterId)
    {
        await using var context = new DBContext();
        var workshopId = await context.Equipment
            .Where(x => x.Id == equipmentId && !x.IsDeleted)
            .Select(x => (long?)x.WorkshopId)
            .SingleOrDefaultAsync();

        if (workshopId is null)
            throw new InvalidOperationException("У выбранного оборудования не указан цех.");

        var masters = await context.Users
            .AsNoTracking()
            .Where(x => x.IsActive && x.WorkshopId == workshopId && x.Role.Code == "master")
            .Select(x => x.Id)
            .ToListAsync();

        if (preferredMasterId is long currentUserId && masters.Contains(currentUserId))
            return currentUserId;

        return masters.Count switch
        {
            1 => masters[0],
            0 => throw new InvalidOperationException("В цехе выбранного оборудования не найден активный пользователь с ролью «Мастер цеха». Назначьте мастера этому цеху и повторите попытку."),
            _ => throw new InvalidOperationException("В цехе выбранного оборудования несколько мастеров. Войдите под учётной записью мастера этого цеха или уточните назначение мастеров.")
        };
    }

    public async Task SaveWorkOrderAsync(WorkOrder workOrder)
    {
        await using var context = new DBContext();
        context.WorkOrders.Add(workOrder);
        await context.SaveChangesAsync();
    }

    public async Task SaveMaterialRequestAsync(string materialCode, decimal quantity, string comment, long requestedBy)
    {
        await using var context = new DBContext();
        var material = await context.Materials.FirstOrDefaultAsync(x => x.Code == materialCode);
        if (material is null)
            throw new InvalidOperationException("Материал не найден.");

        var audit = new AuditLog
        {
            UserId = requestedBy,
            Action = "create",
            EntityType = "material",
            EntityId = material.Id,
            NewValue = System.Text.Json.JsonSerializer.Serialize(new { quantity, comment }),
            CreatedAt = DateTime.UtcNow
        };
        context.AuditLogs.Add(audit);
        await context.SaveChangesAsync();
    }
}
