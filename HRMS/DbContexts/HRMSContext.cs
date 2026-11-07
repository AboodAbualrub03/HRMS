using HRMS.Models;
using Microsoft.EntityFrameworkCore;

namespace HRMS.DbContexts
{
    public class HRMSContext:DbContext
    {
        public HRMSContext(DbContextOptions<HRMSContext> options):base(options)
        {

            //options contains 
            //SqlProvider : Sql Server , Oracle 
            //Connection String : 

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Seeding Lookups (Positions, Department Types, and Vacation Types)
            modelBuilder.Entity<Lookup>().HasData(
                // Employee Positions (Major Code = 0)
                new Lookup { Id = 1, MajorCode = 0, MinorCode = 0, Name = "Employee Positions" },
                new Lookup { Id = 2, MajorCode = 0, MinorCode = 1, Name = "Manager" },
                new Lookup { Id = 3, MajorCode = 0, MinorCode = 2, Name = "Developer" },
                new Lookup { Id = 4, MajorCode = 0, MinorCode = 3, Name = "HR" },

                // Department Types (Major Code = 1) 
                new Lookup { Id = 5, MajorCode = 1, MinorCode = 0, Name = "Department Types" },
                new Lookup { Id = 6, MajorCode = 1, MinorCode = 1, Name = "Finance" },
                new Lookup { Id = 7, MajorCode = 1, MinorCode = 2, Name = "Administrative" },
                new Lookup { Id = 8, MajorCode = 1, MinorCode = 3, Name = "Technical" },

                // Vacation Types (Major Code = 2) - لإعطاء أنواع حقيقية للإجازات
                new Lookup { Id = 9, MajorCode = 2, MinorCode = 0, Name = "Vacation Types" },
                new Lookup { Id = 10, MajorCode = 2, MinorCode = 1, Name = "Annual Leave" },
                new Lookup { Id = 11, MajorCode = 2, MinorCode = 2, Name = "Sick Leave" },
                new Lookup { Id = 12, MajorCode = 2, MinorCode = 3, Name = "Unpaid Leave" }
            );

            // 2. Seeding Users (5 Rows)
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "Admin", HashedPassword = "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", IsAdmin = true },
                new User { Id = 2, Username = "khaled.omar", HashedPassword = "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", IsAdmin = false },
                new User { Id = 3, Username = "sara.ahmad", HashedPassword = "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", IsAdmin = false },
                new User { Id = 4, Username = "rami.naser", HashedPassword = "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", IsAdmin = false },
                new User { Id = 5, Username = "lina.khalil", HashedPassword = "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", IsAdmin = false }
            );

            // 3. Seeding Departments (5 Rows)
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT Department", Description = "Software Development & Infrastructure", FloorNumber = 3 },
                new Department { Id = 2, Name = "HR Department", Description = "Human Resources & Recruitment", FloorNumber = 2 },
                new Department { Id = 3, Name = "Finance Department", Description = "Accounts & Payroll", FloorNumber = 1 },
                new Department { Id = 4, Name = "Marketing Department", Description = "Digital Marketing & Sales", FloorNumber = 4 },
                new Department { Id = 5, Name = "Operations Department", Description = "Logistics & Facility Management", FloorNumber = 0 }
            );

            // 4. Seeding Employees (5 Rows)
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FirstName = "Khaled",
                    LastName = "Omar",
                    Email = "khaled.omar@company.com",
                    BirthDate = new DateTime(1988, 3, 15),
                    PhoneNumber = "0791234567",
                    IsActive = true,
                    StartDate = new DateTime(2021, 1, 10),
                    Salary = 1800.00m,
                    DepartmentId = 1,
                    ManagerId = null,
                    PositionId = 2,
                    UserId = 2
                },
                new Employee
                {
                    Id = 2,
                    FirstName = "Sara",
                    LastName = "Ahmad",
                    Email = "sara.ahmad@company.com",
                    BirthDate = new DateTime(1995, 7, 22),
                    PhoneNumber = "0788765432",
                    IsActive = true,
                    StartDate = new DateTime(2023, 5, 1),
                    Salary = 1200.00m,
                    DepartmentId = 1,
                    ManagerId = 1,
                    PositionId = 3,
                    UserId = 3
                },
                new Employee
                {
                    Id = 3,
                    FirstName = "Rami",
                    LastName = "Naser",
                    Email = "rami.naser@company.com",
                    BirthDate = new DateTime(1992, 11, 5),
                    PhoneNumber = "0779988776",
                    IsActive = true,
                    StartDate = new DateTime(2022, 9, 15),
                    Salary = 1100.00m,
                    DepartmentId = 2,
                    ManagerId = 1,
                    PositionId = 4,
                    UserId = 4
                },
                new Employee
                {
                    Id = 4,
                    FirstName = "Lina",
                    LastName = "Khalil",
                    Email = "lina.khalil@company.com",
                    BirthDate = new DateTime(1996, 2, 18),
                    PhoneNumber = "0795554433",
                    IsActive = true,
                    StartDate = new DateTime(2023, 8, 10),
                    Salary = 1000.00m,
                    DepartmentId = 3,
                    ManagerId = 1,
                    PositionId = 3,
                    UserId = 5
                },
                new Employee
                {
                    Id = 5,
                    FirstName = "Ahmad",
                    LastName = "Zohair",
                    Email = "ahmad.zohair@company.com",
                    BirthDate = new DateTime(1990, 6, 30),
                    PhoneNumber = "0781112233",
                    IsActive = true,
                    StartDate = new DateTime(2020, 4, 1),
                    Salary = 1400.00m,
                    DepartmentId = 4,
                    ManagerId = 1,
                    PositionId = 2,
                    UserId = null
                }
            );

            // 5. Seeding Vacations (5 Rows)
            modelBuilder.Entity<Vacation>().HasData(
                new Vacation
                {
                    Id = 1,
                    EmployeeId = 2, // Sara Ahmad
                    CreationDate = new DateTime(2026, 1, 10),
                    StartDate = new DateTime(2026, 2, 1),
                    EndDate = new DateTime(2026, 2, 5),
                    TypeId = 10,   // Annual Leave (من جدول Lookups)
                    Notes = "Family trip"
                },
                new Vacation
                {
                    Id = 2,
                    EmployeeId = 3, // Rami Naser
                    CreationDate = new DateTime(2026, 2, 12),
                    StartDate = new DateTime(2026, 2, 15),
                    EndDate = new DateTime(2026, 2, 16),
                    TypeId = 11,   // Sick Leave
                    Notes = "Flu and medical rest"
                },
                new Vacation
                {
                    Id = 3,
                    EmployeeId = 1, // Khaled Omar
                    CreationDate = new DateTime(2026, 3, 1),
                    StartDate = new DateTime(2026, 3, 10),
                    EndDate = new DateTime(2026, 3, 20),
                    TypeId = 10,   // Annual Leave
                    Notes = "Summer vacation"
                },
                new Vacation
                {
                    Id = 4,
                    EmployeeId = 4, // Lina Khalil
                    CreationDate = new DateTime(2026, 4, 5),
                    StartDate = new DateTime(2026, 4, 10),
                    EndDate = new DateTime(2026, 4, 12),
                    TypeId = 12,   // Unpaid Leave
                    Notes = "Personal reasons"
                },
                new Vacation
                {
                    Id = 5,
                    EmployeeId = 5, // Ahmad Zohair
                    CreationDate = new DateTime(2026, 5, 2),
                    StartDate = new DateTime(2026, 5, 5),
                    EndDate = new DateTime(2026, 5, 6),
                    TypeId = 11,   // Sick Leave
                    Notes = "Dental surgery recovery"
                }
            );

            // Index Configurations
            modelBuilder.Entity<Employee>()
                .HasIndex(x => x.UserId)
                .IsUnique();

            modelBuilder.Entity<User>()
               .HasIndex(x => x.Username)
               .IsUnique();
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Lookup>Lookups { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<Vacation> Vacations { get; set; }
    }
}
