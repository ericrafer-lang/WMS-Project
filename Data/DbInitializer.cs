using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WMS.Models;

namespace WMS.Data;

// Applies pending migrations and makes sure there is always at least one
// working Admin login, plus a small amount of baseline data (a category, a
// branch/location, a supplier, a customer) so the "Create" forms elsewhere
// in the app aren't stuck with empty dropdowns on a brand new database.
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        db.Database.Migrate();

        if (!db.Users.Any())
        {
            var adminRole = db.Roles.First(r => r.RoleName == "Admin");
            var admin = new User
            {
                Username = "admin",
                FullName = "System Administrator",
                Email = "admin@wms.local",
                RoleId = adminRole.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            // Default password: Admin@123 — change this after first login.
            admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, "Admin@123");
            db.Users.Add(admin);
            db.SaveChanges();
        }

        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new Category { CategoryName = "Electronics" },
                new Category { CategoryName = "Fasteners" },
                new Category { CategoryName = "Packaging" },
                new Category { CategoryName = "Raw Materials" }
            );
            db.SaveChanges();
        }

        if (!db.Warehouses.Any())
        {
            var branch = new Warehouse
            {
                WarehouseName = "Main Warehouse",
                Address = "100 Warehouse Dr, Los Angeles, CA",
                Phone = "+1-555-1000",
                IsActive = true
            };
            db.Warehouses.Add(branch);
            db.SaveChanges();

            // A default bin so Inventory/Receiving forms have somewhere to
            // put stock right away. Add more specific bins any time from
            // the Branches page.
            db.Locations.Add(new Location
            {
                WarehouseId = branch.WarehouseId,
                Aisle = "A",
                Rack = "01",
                Bin = "01",
                Capacity = 1000
            });
            db.SaveChanges();
        }

        if (!db.Suppliers.Any())
        {
            db.Suppliers.Add(new Supplier
            {
                SupplierName = "Sample Supplier Co.",
                ContactPerson = "Jane Dela Cruz",
                Phone = "+1-555-0101",
                Email = "contact@samplesupplier.com",
                Address = "1 Industrial Ave, Manila",
                IsActive = true
            });
            db.SaveChanges();
        }

        if (!db.Customers.Any())
        {
            db.Customers.Add(new Customer
            {
                CustomerName = "Sample Customer Inc.",
                ContactPerson = "John Santos",
                Phone = "+1-555-0202",
                Address = "2 Commerce St, Quezon City"
            });
            db.SaveChanges();
        }
    }
}
