using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Work.Models;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<EquipmentModel> EquipmentModels { get; set; }

    public virtual DbSet<EquipmentStatus> EquipmentStatuses { get; set; }

    public virtual DbSet<EquipmentStatusHistory> EquipmentStatusHistories { get; set; }

    public virtual DbSet<FailureCause> FailureCauses { get; set; }

    public virtual DbSet<MaintenanceNorm> MaintenanceNorms { get; set; }

    public virtual DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }

    public virtual DbSet<MaintenanceType> MaintenanceTypes { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<RepairTeam> RepairTeams { get; set; }

    public virtual DbSet<ReportLink> ReportLinks { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<TeamSpecialization> TeamSpecializations { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<WorkOrder> WorkOrders { get; set; }

    public virtual DbSet<WorkOrderAssignment> WorkOrderAssignments { get; set; }

    public virtual DbSet<WorkOrderAttachment> WorkOrderAttachments { get; set; }

    public virtual DbSet<WorkOrderMaterial> WorkOrderMaterials { get; set; }

    public virtual DbSet<WorkOrderStatus> WorkOrderStatuses { get; set; }

    public virtual DbSet<WorkOrderStatusHistory> WorkOrderStatusHistories { get; set; }

    public virtual DbSet<Workshop> Workshops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=Work;Username=postgres;Password=postgres;SSL Mode=Disable;Timeout=15;Command Timeout=7200;Pooling=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresExtension("btree_gist")
            .HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_log_pkey");

            entity.ToTable("audit_log");

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "ix_audit_entity");

            entity.HasIndex(e => e.CreatedAt, "ix_audit_time");

            entity.HasIndex(e => e.UserId, "ix_audit_user");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .HasColumnName("action");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("clock_timestamp()")
                .HasColumnName("created_at");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(50)
                .HasColumnName("entity_type");
            entity.Property(e => e.NewValue)
                .HasColumnType("jsonb")
                .HasColumnName("new_value");
            entity.Property(e => e.OldValue)
                .HasColumnType("jsonb")
                .HasColumnName("old_value");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("audit_log_user_id_fkey");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_pkey");

            entity.ToTable("equipment");

            entity.HasIndex(e => e.InventoryNumber, "equipment_inventory_number_key").IsUnique();

            entity.HasIndex(e => e.ModelId, "ix_equipment_model");

            entity.HasIndex(e => e.StatusId, "ix_equipment_status");

            entity.HasIndex(e => e.WorkshopId, "ix_equipment_workshop");

            entity.HasIndex(e => new { e.ModelId, e.SerialNumber }, "ux_equipment_serial")
                .IsUnique()
                .HasFilter("(serial_number IS NOT NULL)");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CommissionedDate).HasColumnName("commissioned_date");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.DecommissionedDate).HasColumnName("decommissioned_date");
            entity.Property(e => e.InventoryNumber)
                .HasMaxLength(30)
                .HasColumnName("inventory_number");
            entity.Property(e => e.IsCritical).HasColumnName("is_critical");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.PassportUrl)
                .HasMaxLength(500)
                .HasColumnName("passport_url");
            entity.Property(e => e.PutIntoOperationDate).HasColumnName("put_into_operation_date");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100)
                .HasColumnName("serial_number");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.WarrantyMonths).HasColumnName("warranty_months");
            entity.Property(e => e.WorkshopId).HasColumnName("workshop_id");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EquipmentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_created_by_fkey");

            entity.HasOne(d => d.Model).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_model_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_status_id_fkey");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.EquipmentUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_updated_by_fkey");

            entity.HasOne(d => d.Workshop).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_workshop_id_fkey");
        });

        modelBuilder.Entity<EquipmentModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_models_pkey");

            entity.ToTable("equipment_models");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(150)
                .HasColumnName("manufacturer");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<EquipmentStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_statuses_pkey");

            entity.ToTable("equipment_statuses");

            entity.HasIndex(e => e.Code, "equipment_statuses_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<EquipmentStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_status_history_pkey");

            entity.ToTable("equipment_status_history");

            entity.HasIndex(e => new { e.EquipmentId, e.ChangedAt }, "ix_esh_equipment");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("clock_timestamp()")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.EquipmentId).HasColumnName("equipment_id");
            entity.Property(e => e.NewStatusId).HasColumnName("new_status_id");
            entity.Property(e => e.OldStatusId).HasColumnName("old_status_id");
            entity.Property(e => e.WorkOrderId).HasColumnName("work_order_id");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.EquipmentStatusHistories)
                .HasForeignKey(d => d.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_status_history_changed_by_fkey");

            entity.HasOne(d => d.Equipment).WithMany(p => p.EquipmentStatusHistories)
                .HasForeignKey(d => d.EquipmentId)
                .HasConstraintName("equipment_status_history_equipment_id_fkey");

            entity.HasOne(d => d.NewStatus).WithMany(p => p.EquipmentStatusHistoryNewStatuses)
                .HasForeignKey(d => d.NewStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_status_history_new_status_id_fkey");

            entity.HasOne(d => d.OldStatus).WithMany(p => p.EquipmentStatusHistoryOldStatuses)
                .HasForeignKey(d => d.OldStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("equipment_status_history_old_status_id_fkey");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.EquipmentStatusHistories)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_esh_work_order");
        });

        modelBuilder.Entity<FailureCause>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("failure_causes_pkey");

            entity.ToTable("failure_causes");

            entity.HasIndex(e => e.Name, "failure_causes_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<MaintenanceNorm>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_norms_pkey");

            entity.ToTable("maintenance_norms");

            entity.HasIndex(e => new { e.ModelId, e.MaintenanceTypeId }, "norms_unique").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.DurationHMax)
                .HasPrecision(7, 2)
                .HasColumnName("duration_h_max");
            entity.Property(e => e.DurationHMin)
                .HasPrecision(7, 2)
                .HasColumnName("duration_h_min");
            entity.Property(e => e.MaintenanceTypeId).HasColumnName("maintenance_type_id");
            entity.Property(e => e.ModelId).HasColumnName("model_id");

            entity.HasOne(d => d.MaintenanceType).WithMany(p => p.MaintenanceNorms)
                .HasForeignKey(d => d.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("maintenance_norms_maintenance_type_id_fkey");

            entity.HasOne(d => d.Model).WithMany(p => p.MaintenanceNorms)
                .HasForeignKey(d => d.ModelId)
                .HasConstraintName("maintenance_norms_model_id_fkey");
        });

        modelBuilder.Entity<MaintenanceSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_schedule_pkey");

            entity.ToTable("maintenance_schedule");

            entity.HasIndex(e => e.PlannedDate, "ix_schedule_date");

            entity.HasIndex(e => e.Status, "ix_schedule_status");

            entity.HasIndex(e => e.TeamId, "ix_schedule_team");

            entity.HasIndex(e => new { e.EquipmentId, e.MaintenanceTypeId, e.PlannedDate }, "schedule_unique").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CancelReason)
                .HasMaxLength(500)
                .HasColumnName("cancel_reason");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EquipmentId).HasColumnName("equipment_id");
            entity.Property(e => e.IsAutoGenerated).HasColumnName("is_auto_generated");
            entity.Property(e => e.MaintenanceTypeId).HasColumnName("maintenance_type_id");
            entity.Property(e => e.PlannedDate).HasColumnName("planned_date");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'planned'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TeamId).HasColumnName("team_id");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("maintenance_schedule_created_by_fkey");

            entity.HasOne(d => d.Equipment).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("maintenance_schedule_equipment_id_fkey");

            entity.HasOne(d => d.MaintenanceType).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("maintenance_schedule_maintenance_type_id_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("maintenance_schedule_team_id_fkey");
        });

        modelBuilder.Entity<MaintenanceType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_types_pkey");

            entity.ToTable("maintenance_types");

            entity.HasIndex(e => e.Code, "maintenance_types_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IntervalDays).HasColumnName("interval_days");
            entity.Property(e => e.IntervalRuntimeHours).HasColumnName("interval_runtime_hours");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.PlannedDurationH)
                .HasPrecision(7, 2)
                .HasColumnName("planned_duration_h");
            entity.Property(e => e.RequiresShutdown)
                .HasDefaultValue(true)
                .HasColumnName("requires_shutdown");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("materials_pkey");

            entity.ToTable("materials");

            entity.HasIndex(e => e.SupplierId, "ix_materials_supplier");

            entity.HasIndex(e => e.WarehouseId, "ix_materials_warehouse");

            entity.HasIndex(e => e.Code, "materials_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.MinStockQty)
                .HasPrecision(14, 3)
                .HasColumnName("min_stock_qty");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ShelfCell)
                .HasMaxLength(50)
                .HasColumnName("shelf_cell");
            entity.Property(e => e.StockQty)
                .HasPrecision(14, 3)
                .HasColumnName("stock_qty");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(14, 2)
                .HasColumnName("unit_price");
            entity.Property(e => e.WarehouseId).HasColumnName("warehouse_id");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Materials)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("materials_supplier_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.Materials)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("materials_unit_id_fkey");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.Materials)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("materials_warehouse_id_fkey");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("notifications_pkey");

            entity.ToTable("notifications");

            entity.HasIndex(e => new { e.UserId, e.IsRead }, "ix_notifications_user");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsRead).HasColumnName("is_read");
            entity.Property(e => e.Message)
                .HasMaxLength(500)
                .HasColumnName("message");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasColumnName("type");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WorkOrderId).HasColumnName("work_order_id");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("notifications_user_id_fkey");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("notifications_work_order_id_fkey");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("refresh_tokens_pkey");

            entity.ToTable("refresh_tokens");

            entity.HasIndex(e => e.UserId, "ix_refresh_tokens_user");

            entity.HasIndex(e => e.TokenHash, "refresh_tokens_token_hash_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.IsRevoked).HasColumnName("is_revoked");
            entity.Property(e => e.TokenHash)
                .HasMaxLength(128)
                .HasColumnName("token_hash");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("refresh_tokens_user_id_fkey");
        });

        modelBuilder.Entity<RepairTeam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("repair_teams_pkey");

            entity.ToTable("repair_teams");

            entity.HasIndex(e => e.Code, "repair_teams_code_key").IsUnique();

            entity.HasIndex(e => e.Name, "repair_teams_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SpecializationId).HasColumnName("specialization_id");
            entity.Property(e => e.WorkshopId).HasColumnName("workshop_id");

            entity.HasOne(d => d.Specialization).WithMany(p => p.RepairTeams)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("repair_teams_specialization_id_fkey");

            entity.HasOne(d => d.Workshop).WithMany(p => p.RepairTeams)
                .HasForeignKey(d => d.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("repair_teams_workshop_id_fkey");
        });

        modelBuilder.Entity<ReportLink>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("report_links_pkey");

            entity.ToTable("report_links");

            entity.HasIndex(e => e.UserId, "ix_report_links_user");

            entity.HasIndex(e => e.Token, "report_links_token_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.Params)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("params");
            entity.Property(e => e.ReportType)
                .HasMaxLength(50)
                .HasColumnName("report_type");
            entity.Property(e => e.Token)
                .HasMaxLength(128)
                .HasColumnName("token");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.ReportLinks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("report_links_user_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Code, "roles_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("suppliers_pkey");

            entity.ToTable("suppliers");

            entity.HasIndex(e => e.Name, "suppliers_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Contacts)
                .HasMaxLength(500)
                .HasColumnName("contacts");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
        });

        modelBuilder.Entity<TeamSpecialization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("team_specializations_pkey");

            entity.ToTable("team_specializations");

            entity.HasIndex(e => e.Name, "team_specializations_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("units_pkey");

            entity.ToTable("units");

            entity.HasIndex(e => e.ShortName, "units_short_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ShortName)
                .HasMaxLength(20)
                .HasColumnName("short_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.RoleId, "ix_users_role");

            entity.HasIndex(e => e.TeamId, "ix_users_team");

            entity.HasIndex(e => e.WorkshopId, "ix_users_workshop");

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsTeamLead).HasColumnName("is_team_lead");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("last_name");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .HasColumnName("middle_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RegisteredAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("registered_at");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.WorkshopId).HasColumnName("workshop_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_role_id_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.Users)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_team_id_fkey");

            entity.HasOne(d => d.Workshop).WithMany(p => p.Users)
                .HasForeignKey(d => d.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_workshop_id_fkey");
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("warehouses_pkey");

            entity.ToTable("warehouses");

            entity.HasIndex(e => e.Name, "warehouses_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.WorkshopId).HasColumnName("workshop_id");

            entity.HasOne(d => d.Workshop).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("warehouses_workshop_id_fkey");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_orders_pkey");

            entity.ToTable("work_orders");

            entity.HasIndex(e => e.CreatedAt, "ix_wo_created");

            entity.HasIndex(e => new { e.EquipmentId, e.ActualStart }, "ix_wo_equipment");

            entity.HasIndex(e => e.MasterId, "ix_wo_master");

            entity.HasIndex(e => e.PlannedEnd, "ix_wo_planned_end");

            entity.HasIndex(e => e.StatusId, "ix_wo_status");

            entity.HasIndex(e => e.Number, "work_orders_number_key").IsUnique();

            entity.HasIndex(e => e.ScheduleId, "work_orders_schedule_id_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ActualEnd).HasColumnName("actual_end");
            entity.Property(e => e.ActualStart).HasColumnName("actual_start");
            entity.Property(e => e.CancelReason)
                .HasMaxLength(500)
                .HasColumnName("cancel_reason");
            entity.Property(e => e.ClosedAt).HasColumnName("closed_at");
            entity.Property(e => e.ClosedBy).HasColumnName("closed_by");
            entity.Property(e => e.CompletionReport).HasColumnName("completion_report");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DowntimeHours)
                .HasPrecision(10, 2)
                .HasColumnName("downtime_hours");
            entity.Property(e => e.EquipmentId).HasColumnName("equipment_id");
            entity.Property(e => e.FailureCauseId).HasColumnName("failure_cause_id");
            entity.Property(e => e.FailureReason).HasColumnName("failure_reason");
            entity.Property(e => e.MaintenanceTypeId).HasColumnName("maintenance_type_id");
            entity.Property(e => e.MasterId).HasColumnName("master_id");
            entity.Property(e => e.Number)
                .HasMaxLength(20)
                .HasColumnName("number");
            entity.Property(e => e.PlannedEnd).HasColumnName("planned_end");
            entity.Property(e => e.PlannedStart).HasColumnName("planned_start");
            entity.Property(e => e.Priority)
                .HasMaxLength(20)
                .HasDefaultValueSql("'medium'::character varying")
                .HasColumnName("priority");
            entity.Property(e => e.ScheduleId).HasColumnName("schedule_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasColumnName("type");

            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.WorkOrderClosedByNavigations)
                .HasForeignKey(d => d.ClosedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_closed_by_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.WorkOrderCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_created_by_fkey");

            entity.HasOne(d => d.Equipment).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_equipment_id_fkey");

            entity.HasOne(d => d.FailureCause).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.FailureCauseId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_failure_cause_id_fkey");

            entity.HasOne(d => d.MaintenanceType).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.MaintenanceTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_maintenance_type_id_fkey");

            entity.HasOne(d => d.Master).WithMany(p => p.WorkOrderMasters)
                .HasForeignKey(d => d.MasterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_master_id_fkey");

            entity.HasOne(d => d.Schedule).WithOne(p => p.WorkOrder)
                .HasForeignKey<WorkOrder>(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_schedule_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_orders_status_id_fkey");
        });

        modelBuilder.Entity<WorkOrderAssignment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_order_assignments_pkey");

            entity.ToTable("work_order_assignments");

            entity.HasIndex(e => e.TeamId, "ix_assignment_team");

            entity.HasIndex(e => e.WorkOrderId, "ux_assignment_active_wo")
                .IsUnique()
                .HasFilter("is_active");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("assigned_at");
            entity.Property(e => e.AssignedBy).HasColumnName("assigned_by");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PeriodEnd).HasColumnName("period_end");
            entity.Property(e => e.PeriodStart).HasColumnName("period_start");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.WorkOrderId).HasColumnName("work_order_id");

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.WorkOrderAssignments)
                .HasForeignKey(d => d.AssignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_assignments_assigned_by_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.WorkOrderAssignments)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_assignments_team_id_fkey");

            entity.HasOne(d => d.WorkOrder).WithOne(p => p.WorkOrderAssignment)
                .HasForeignKey<WorkOrderAssignment>(d => d.WorkOrderId)
                .HasConstraintName("work_order_assignments_work_order_id_fkey");
        });

        modelBuilder.Entity<WorkOrderAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_order_attachments_pkey");

            entity.ToTable("work_order_attachments");

            entity.HasIndex(e => e.WorkOrderId, "ix_attachments_wo");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.FileUrl)
                .HasMaxLength(500)
                .HasColumnName("file_url");
            entity.Property(e => e.Kind)
                .HasMaxLength(20)
                .HasColumnName("kind");
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("uploaded_at");
            entity.Property(e => e.UploadedBy).HasColumnName("uploaded_by");
            entity.Property(e => e.WorkOrderId).HasColumnName("work_order_id");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.WorkOrderAttachments)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_attachments_uploaded_by_fkey");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderAttachments)
                .HasForeignKey(d => d.WorkOrderId)
                .HasConstraintName("work_order_attachments_work_order_id_fkey");
        });

        modelBuilder.Entity<WorkOrderMaterial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_order_materials_pkey");

            entity.ToTable("work_order_materials");

            entity.HasIndex(e => new { e.MaterialId, e.WrittenOffAt }, "ix_wom_material");

            entity.HasIndex(e => e.WorkOrderId, "ix_wom_wo");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Comment)
                .HasMaxLength(500)
                .HasColumnName("comment");
            entity.Property(e => e.MaterialId).HasColumnName("material_id");
            entity.Property(e => e.Quantity)
                .HasPrecision(14, 3)
                .HasColumnName("quantity");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(14, 2)
                .HasColumnName("unit_price");
            entity.Property(e => e.WorkOrderId).HasColumnName("work_order_id");
            entity.Property(e => e.WrittenOffAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("written_off_at");
            entity.Property(e => e.WrittenOffBy).HasColumnName("written_off_by");

            entity.HasOne(d => d.Material).WithMany(p => p.WorkOrderMaterials)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_materials_material_id_fkey");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderMaterials)
                .HasForeignKey(d => d.WorkOrderId)
                .HasConstraintName("work_order_materials_work_order_id_fkey");

            entity.HasOne(d => d.WrittenOffByNavigation).WithMany(p => p.WorkOrderMaterials)
                .HasForeignKey(d => d.WrittenOffBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_materials_written_off_by_fkey");
        });

        modelBuilder.Entity<WorkOrderStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_order_statuses_pkey");

            entity.ToTable("work_order_statuses");

            entity.HasIndex(e => e.Code, "work_order_statuses_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasMany(d => d.FromStatuses).WithMany(p => p.ToStatuses)
                .UsingEntity<Dictionary<string, object>>(
                    "WorkOrderStatusTransition",
                    r => r.HasOne<WorkOrderStatus>().WithMany()
                        .HasForeignKey("FromStatusId")
                        .HasConstraintName("work_order_status_transitions_from_status_id_fkey"),
                    l => l.HasOne<WorkOrderStatus>().WithMany()
                        .HasForeignKey("ToStatusId")
                        .HasConstraintName("work_order_status_transitions_to_status_id_fkey"),
                    j =>
                    {
                        j.HasKey("FromStatusId", "ToStatusId").HasName("work_order_status_transitions_pkey");
                        j.ToTable("work_order_status_transitions");
                        j.IndexerProperty<short>("FromStatusId").HasColumnName("from_status_id");
                        j.IndexerProperty<short>("ToStatusId").HasColumnName("to_status_id");
                    });

            entity.HasMany(d => d.ToStatuses).WithMany(p => p.FromStatuses)
                .UsingEntity<Dictionary<string, object>>(
                    "WorkOrderStatusTransition",
                    r => r.HasOne<WorkOrderStatus>().WithMany()
                        .HasForeignKey("ToStatusId")
                        .HasConstraintName("work_order_status_transitions_to_status_id_fkey"),
                    l => l.HasOne<WorkOrderStatus>().WithMany()
                        .HasForeignKey("FromStatusId")
                        .HasConstraintName("work_order_status_transitions_from_status_id_fkey"),
                    j =>
                    {
                        j.HasKey("FromStatusId", "ToStatusId").HasName("work_order_status_transitions_pkey");
                        j.ToTable("work_order_status_transitions");
                        j.IndexerProperty<short>("FromStatusId").HasColumnName("from_status_id");
                        j.IndexerProperty<short>("ToStatusId").HasColumnName("to_status_id");
                    });
        });

        modelBuilder.Entity<WorkOrderStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_order_status_history_pkey");

            entity.ToTable("work_order_status_history");

            entity.HasIndex(e => new { e.WorkOrderId, e.ChangedAt }, "ix_wosh_wo");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("clock_timestamp()")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.Comment)
                .HasMaxLength(500)
                .HasColumnName("comment");
            entity.Property(e => e.NewStatusId).HasColumnName("new_status_id");
            entity.Property(e => e.OldStatusId).HasColumnName("old_status_id");
            entity.Property(e => e.WorkOrderId).HasColumnName("work_order_id");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.WorkOrderStatusHistories)
                .HasForeignKey(d => d.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_status_history_changed_by_fkey");

            entity.HasOne(d => d.NewStatus).WithMany(p => p.WorkOrderStatusHistoryNewStatuses)
                .HasForeignKey(d => d.NewStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_status_history_new_status_id_fkey");

            entity.HasOne(d => d.OldStatus).WithMany(p => p.WorkOrderStatusHistoryOldStatuses)
                .HasForeignKey(d => d.OldStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_status_history_old_status_id_fkey");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderStatusHistories)
                .HasForeignKey(d => d.WorkOrderId)
                .HasConstraintName("work_order_status_history_work_order_id_fkey");
        });

        modelBuilder.Entity<Workshop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workshops_pkey");

            entity.ToTable("workshops");

            entity.HasIndex(e => e.Code, "workshops_code_key").IsUnique();

            entity.HasIndex(e => e.Name, "workshops_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.HeadName)
                .HasMaxLength(150)
                .HasColumnName("head_name");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
