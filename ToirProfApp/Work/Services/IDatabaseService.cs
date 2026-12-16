using Work.Models;

namespace Work.Services;

public interface IDatabaseService
{
    Task<IReadOnlyList<Equipment>> LoadEquipmentAsync();
    Task<IReadOnlyList<Workshop>> LoadWorkshopsAsync();
    Task<IReadOnlyList<EquipmentStatus>> LoadEquipmentStatusesAsync();
    Task<IReadOnlyList<EquipmentModel>> LoadEquipmentModelsAsync();
    Task<IReadOnlyList<WorkOrder>> LoadWorkOrdersAsync();
    Task<IReadOnlyList<MaintenanceSchedule>> LoadSchedulesAsync();
    Task<IReadOnlyList<RepairTeam>> LoadTeamsAsync();
    Task<IReadOnlyList<TeamSpecialization>> LoadTeamSpecializationsAsync();
    Task<IReadOnlyList<Material>> LoadMaterialsAsync();
    Task<IReadOnlyList<Warehouse>> LoadWarehousesAsync();
    Task<IReadOnlyList<MaintenanceType>> LoadMaintenanceTypesAsync();
    Task<IReadOnlyList<FailureCause>> LoadFailureCausesAsync();
    Task<IReadOnlyList<WorkOrderStatus>> LoadWorkOrderStatusesAsync();
    Task SaveEquipmentAsync(Equipment equipment);
    Task SaveScheduleAsync(MaintenanceSchedule schedule);
    Task<long> GetWorkshopMasterIdAsync(long equipmentId, long? preferredMasterId);
    Task SaveWorkOrderAsync(WorkOrder workOrder);
    Task SaveMaterialRequestAsync(string materialCode, decimal quantity, string comment, long requestedBy);
}
