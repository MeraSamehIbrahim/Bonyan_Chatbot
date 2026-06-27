using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BonyanChatbot.Models;

public partial class BonyanDbContext : DbContext
{
    public BonyanDbContext(DbContextOptions<BonyanDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<Drawing> Drawings { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeProject> EmployeeProjects { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialInventory> MaterialInventories { get; set; }

    public virtual DbSet<MaterialSupplier> MaterialSuppliers { get; set; }

    public virtual DbSet<MaterialTask> MaterialTasks { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<SiteVisit> SiteVisits { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.DocId).HasName("PK__Document__3EF188AD440EE59F");

            entity.ToTable("Document");

            entity.HasIndex(e => e.TaskId, "IX_Document_TaskId");

            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.DocTitle).HasMaxLength(200);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.Documents)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doc_Employee");

            entity.HasOne(d => d.Task).WithMany(p => p.Documents)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK_Doc_Task");
        });

        modelBuilder.Entity<Drawing>(entity =>
        {
            entity.HasKey(e => e.DrwgId).HasName("PK__Drawing__F482A843409D4F29");

            entity.ToTable("Drawing");

            entity.HasIndex(e => e.TaskId, "IX_Drawing_TaskId");

            entity.Property(e => e.ApprovalStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.DrwgTitle).HasMaxLength(200);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .HasMaxLength(20)
                .HasDefaultValue("1.0");

            entity.HasOne(d => d.Employee).WithMany(p => p.Drawings)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Drwg_Employee");

            entity.HasOne(d => d.Task).WithMany(p => p.Drawings)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK_Drwg_Task");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F11D32AFD10");

            entity.ToTable("Employee");

            entity.HasIndex(e => e.Email, "UQ__Employee__A9D10534B0380EA5").IsUnique();

            entity.HasIndex(e => e.Ssn, "UQ__Employee__CA1E8E3CF8A040EE").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.HireDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PhoneNum).HasMaxLength(20);
            entity.Property(e => e.Salary).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Specialization).HasMaxLength(100);
            entity.Property(e => e.Ssn)
                .HasMaxLength(20)
                .HasColumnName("SSN");
        });

        modelBuilder.Entity<EmployeeProject>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.ProjectId });

            entity.ToTable("EmployeeProject");

            entity.Property(e => e.AssignmentDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.RoleInProject).HasMaxLength(100);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeProjects)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_EP_Employee");

            entity.HasOne(d => d.Project).WithMany(p => p.EmployeeProjects)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK_EP_Project");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PK__Inventor__F5FDE6D3E036A49F");

            entity.ToTable("Inventory");

            entity.Property(e => e.InventoryId).HasColumnName("InventoryID");
            entity.Property(e => e.Capacity).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.InventoryName).HasMaxLength(150);
            entity.Property(e => e.LastUpdatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(300);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__Invoice__0DE60494775F756B");

            entity.ToTable("Invoice");

            entity.HasIndex(e => e.TaskId, "IX_Invoice_TaskId");

            entity.Property(e => e.InvoiceId).HasColumnName("Invoice_ID");
            entity.Property(e => e.Discount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DueDate).HasColumnName("Due_Date");
            entity.Property(e => e.InvoiceDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Invoice_Date");
            entity.Property(e => e.InvoiceStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Unpaid")
                .HasColumnName("Invoice_Status");
            entity.Property(e => e.Tax)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("Total_Amount");

            entity.HasOne(d => d.Task).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK_Invoice_Task");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MaterialId).HasName("PK__Material__C50613178FAD1914");

            entity.ToTable("Material");

            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.StandardCost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Available");
            entity.Property(e => e.Unit).HasMaxLength(20);
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 3)");
        });

        modelBuilder.Entity<MaterialInventory>(entity =>
        {
            entity.HasKey(e => e.MaterialInventoryId).HasName("PK__Material__8E6DC5CAE50A20E0");

            entity.ToTable("Material_Inventory");

            entity.HasIndex(e => new { e.InventoryId, e.MaterialId }, "UQ_MI").IsUnique();

            entity.Property(e => e.MaterialInventoryId).HasColumnName("Material_InventoryID");
            entity.Property(e => e.InventoryId).HasColumnName("InventoryID");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.MaximumStockLevel).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.MinimumStockLevel)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Inventory).WithMany(p => p.MaterialInventories)
                .HasForeignKey(d => d.InventoryId)
                .HasConstraintName("FK_MI_Inventory");

            entity.HasOne(d => d.Material).WithMany(p => p.MaterialInventories)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("FK_MI_Material");
        });

        modelBuilder.Entity<MaterialSupplier>(entity =>
        {
            entity.HasKey(e => new { e.MaterialId, e.SupplierId }).HasName("PK_MaterialSupplier");

            entity.ToTable("Material_Supplier");

            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.SupplyPrice).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Material).WithMany(p => p.MaterialSuppliers)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("FK_MS_Material");

            entity.HasOne(d => d.Supplier).WithMany(p => p.MaterialSuppliers)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK_MS_Supplier");
        });

        modelBuilder.Entity<MaterialTask>(entity =>
        {
            entity.HasKey(e => e.MaterialTaskId).HasName("PK__Material__FAC5B32C2F7C039A");

            entity.ToTable("Material_Task");

            entity.HasIndex(e => e.MaterialId, "IX_MaterialTask_MatID");

            entity.HasIndex(e => e.TaskId, "IX_MaterialTask_TaskID");

            entity.Property(e => e.MaterialTaskId).HasColumnName("MaterialTaskID");
            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.QuantityRequired).HasColumnType("decimal(15, 3)");
            entity.Property(e => e.QuantityUsed)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)");
            entity.Property(e => e.RequestDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Requested");
            entity.Property(e => e.TaskId).HasColumnName("TaskID");

            entity.HasOne(d => d.Material).WithMany(p => p.MaterialTasks)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MT_Material");

            entity.HasOne(d => d.Task).WithMany(p => p.MaterialTasks)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK_MT_Task");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A58B9D5690C");

            entity.ToTable("Payment");

            entity.HasIndex(e => e.InvoiceId, "IX_Payment_InvoiceID");

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.PaymentAmount).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PaymentMethod).HasMaxLength(20);
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending")
                .HasColumnName("Payment_Status");
            entity.Property(e => e.TransactionReference).HasMaxLength(100);

            entity.HasOne(d => d.Invoice).WithMany(p => p.Payments)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("FK_Payment_Invoice");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK__Project__761ABEF020ED7C7E");

            entity.ToTable("Project");

            entity.Property(e => e.Budget).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ClientName)
                .HasMaxLength(150)
                .HasColumnName("Client_Name");
            entity.Property(e => e.Location).HasMaxLength(500);
            entity.Property(e => e.ProjectName).HasMaxLength(150);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Planning");
        });

        modelBuilder.Entity<SiteVisit>(entity =>
        {
            entity.HasKey(e => e.VisitId).HasName("PK__SiteVisi__4D3AA1DE673E4995");

            entity.ToTable("SiteVisit");

            entity.HasIndex(e => e.ProjId, "IX_SiteVisit_ProjId");

            entity.Property(e => e.SafetyStatus).HasMaxLength(20);
            entity.Property(e => e.VisitDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.VisitPhotos).HasMaxLength(500);

            entity.HasOne(d => d.Employee).WithMany(p => p.SiteVisits)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SV_Employee");

            entity.HasOne(d => d.Proj).WithMany(p => p.SiteVisits)
                .HasForeignKey(d => d.ProjId)
                .HasConstraintName("FK_SV_Project");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__4BE66694C170C4D6");

            entity.ToTable("Supplier");

            entity.HasIndex(e => e.Email, "UQ__Supplier__A9D10534CFEAC273").IsUnique();

            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.SupplierName).HasMaxLength(150);
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PK__Task__7C6949B14B318012");

            entity.ToTable("Task");

            entity.HasIndex(e => e.CreatedByUserId, "IX_Task_CreatedBy");

            entity.HasIndex(e => e.ProjectId, "IX_Task_ProjectId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedByUserId).HasColumnName("CreatedBy_UserID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TaskName)
                .HasMaxLength(150)
                .HasColumnName("Task_Name");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Task_User");

            entity.HasOne(d => d.Project).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK_Task_Project");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C3585ED14");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E4CE998690").IsUnique();

            entity.HasIndex(e => e.EmployeeId, "UQ__User__7AD04F10DF31145F").IsUnique();

            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Employee).WithOne(p => p.User)
                .HasForeignKey<User>(d => d.EmployeeId)
                .HasConstraintName("FK_User_Employee");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
