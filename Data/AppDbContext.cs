using Microsoft.EntityFrameworkCore;
using WMS.Models;

namespace WMS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Inventory> Inventory => Set<Inventory>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();
    public DbSet<PickingTask> PickingTasks => Set<PickingTask>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ProductRequest> ProductRequests => Set<ProductRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // EF Core auto-detects a primary key named "Id" or "<ClassName>Id" by
        // convention. A few of our PK names (matching the ERD/PRD naming, e.g.
        // "POId" instead of "PurchaseOrderId") don't match that convention, so
        // they need to be declared explicitly here.
        modelBuilder.Entity<InventoryTransaction>().HasKey(t => t.TransactionId);
        modelBuilder.Entity<PurchaseOrder>().HasKey(po => po.POId);
        modelBuilder.Entity<PurchaseOrderItem>().HasKey(i => i.POItemId);
        modelBuilder.Entity<SalesOrder>().HasKey(o => o.OrderId);
        modelBuilder.Entity<SalesOrderItem>().HasKey(i => i.OrderItemId);
        modelBuilder.Entity<PickingTask>().HasKey(t => t.PickTaskId);
        modelBuilder.Entity<ProductRequest>().HasKey(r => r.RequestId);

        modelBuilder.Entity<Product>().HasIndex(p => p.SKU).IsUnique();
        modelBuilder.Entity<Product>().Property(p => p.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Inventory>().HasIndex(i => new { i.ProductId, i.LocationId }).IsUnique();

        modelBuilder.Entity<PurchaseOrder>()
            .HasMany(po => po.Items)
            .WithOne(i => i.PurchaseOrder)
            .HasForeignKey(i => i.POId);

        modelBuilder.Entity<SalesOrder>()
            .HasMany(so => so.Items)
            .WithOne(i => i.SalesOrder)
            .HasForeignKey(i => i.OrderId);

        // These two navigation properties don't match EF's naming convention
        // for their FK column (e.g. "AssignedTo" instead of "AssignedToUserId"),
        // which would otherwise make EF create a second, unused shadow FK
        // column alongside our real one. Point them at the existing column.
        modelBuilder.Entity<PickingTask>()
            .HasOne(t => t.AssignedToUser)
            .WithMany()
            .HasForeignKey(t => t.AssignedTo);

        modelBuilder.Entity<InventoryTransaction>()
            .HasOne(t => t.PerformedByUser)
            .WithMany()
            .HasForeignKey(t => t.PerformedBy);

        // Suppliers <-> Products, many-to-many (which supplier can provide
        // which products). EF Core creates the join table automatically.
        modelBuilder.Entity<Supplier>()
            .HasMany(s => s.Products)
            .WithMany(p => p.Suppliers)
            .UsingEntity(j => j.ToTable("SupplierProducts"));

        // ProductRequest has two separate relationships to User (who asked,
        // who reviewed) — EF needs each one pointed at its own FK column
        // explicitly since it can't infer which is which on its own.
        modelBuilder.Entity<ProductRequest>()
            .HasOne(r => r.RequestedByUser)
            .WithMany()
            .HasForeignKey(r => r.RequestedBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductRequest>()
            .HasOne(r => r.ReviewedByUser)
            .WithMany()
            .HasForeignKey(r => r.ReviewedBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductRequest>()
            .HasOne(r => r.Product)
            .WithMany()
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prevent EF from trying to cascade-delete in ways that create multiple
        // cascade paths (SQL Server will reject those) — keep deletes restricted
        // by default here; soft-delete (IsActive) is the intended pattern anyway.
        foreach (var fk in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys())
                     .Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade
                                  && fk.PrincipalEntityType != fk.DeclaringEntityType))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // Seed the 3 fixed roles so the app is usable right after migration.
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Admin" },
            new Role { RoleId = 2, RoleName = "Supervisor" },
            new Role { RoleId = 3, RoleName = "Warehouse Staff" }
        );

        base.OnModelCreating(modelBuilder);
    }
}
