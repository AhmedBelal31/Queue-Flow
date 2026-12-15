using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.Appointments.Entities;
using QueueFlow.Features.Appointments.Enums;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Auth.Enums;
using QueueFlow.Features.Customers.Entities;
using QueueFlow.Features.Employees.Entities;
using QueueFlow.Features.Providers.Entities;
using QueueFlow.Features.Services.Entities;
using QueueFlow.Features.WorkingHours.Entities;

namespace QueueFlow.Common.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<QueueFlowDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        if (await context.Users.AnyAsync(u => u.Email == "alnoor@queueflow.com"))
        {
            return;
        }

        const string defaultPassword = "Password123!";

        // 1. Providers + Users
        var provider1User = CreateUser("alnoor@queueflow.com", UserRole.Provider, defaultPassword, passwordHasher);
        var provider1 = new Provider
        {
            User = provider1User,
            Name = "Al-Noor Dental Clinic",
            Description = "Comprehensive dental care, checkups, whitening, and orthodontics.",
            PhoneNumber = "01012345678",
            Address = "15 Tahrir St, Dokki, Giza",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var provider2User = CreateUser("stylecraft@queueflow.com", UserRole.Provider, defaultPassword, passwordHasher);
        var provider2 = new Provider
        {
            User = provider2User,
            Name = "Style Craft Barbershop",
            Description = "Modern men's grooming, haircuts, and beard styling.",
            PhoneNumber = "01198765432",
            Address = "42 Abbas El-Akkad St, Nasr City, Cairo",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Providers.AddRange(provider1, provider2);

        // 2. Working Hours (Saturday to Friday)
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            var isFriday = day == DayOfWeek.Friday;
            context.WorkingHours.Add(new WorkingHour
            {
                Provider = provider1,
                DayOfWeek = day,
                OpenTime = isFriday ? TimeOnly.MinValue : new TimeOnly(9, 0),
                CloseTime = isFriday ? TimeOnly.MinValue : new TimeOnly(21, 0),
                IsClosed = isFriday
            });

            var isWeekend = day is DayOfWeek.Friday or DayOfWeek.Saturday;
            context.WorkingHours.Add(new WorkingHour
            {
                Provider = provider2,
                DayOfWeek = day,
                OpenTime = isWeekend ? TimeOnly.MinValue : new TimeOnly(11, 0),
                CloseTime = isWeekend ? TimeOnly.MinValue : new TimeOnly(23, 0),
                IsClosed = isWeekend
            });
        }

        // 3. Employees + Users
        var emp1User = CreateUser("dr.sara@queueflow.com", UserRole.Employee, defaultPassword, passwordHasher);
        var emp1 = new Employee
        {
            Provider = provider1,
            User = emp1User,
            FullName = "Dr. Sara Hassan",
            JobTitle = "Senior Dentist",
            IsActive = true
        };

        var emp2User = CreateUser("dr.omar@queueflow.com", UserRole.Employee, defaultPassword, passwordHasher);
        var emp2 = new Employee
        {
            Provider = provider1,
            User = emp2User,
            FullName = "Dr. Omar Khaled",
            JobTitle = "Orthodontist",
            IsActive = true
        };

        var emp3User = CreateUser("karim@queueflow.com", UserRole.Employee, defaultPassword, passwordHasher);
        var emp3 = new Employee
        {
            Provider = provider2,
            User = emp3User,
            FullName = "Karim Mahmoud",
            JobTitle = "Master Barber",
            IsActive = true
        };

        context.Employees.AddRange(emp1, emp2, emp3);

        // 4. Services
        var svc1 = new Service
        {
            Provider = provider1,
            Name = "General Dental Checkup",
            Description = "Full oral examination and consultation.",
            Price = 300m,
            DurationInMinutes = 30,
            IsActive = true
        };

        var svc2 = new Service
        {
            Provider = provider1,
            Name = "Teeth Cleaning & Polishing",
            Description = "Professional scaling and polishing session.",
            Price = 600m,
            DurationInMinutes = 45,
            IsActive = true
        };

        var svc3 = new Service
        {
            Provider = provider2,
            Name = "Classic Haircut",
            Description = "Wash, cut, and styling.",
            Price = 150m,
            DurationInMinutes = 30,
            IsActive = true
        };

        var svc4 = new Service
        {
            Provider = provider2,
            Name = "Beard Trim & Hot Towel",
            Description = "Precision beard shaping with hot towel finish.",
            Price = 100m,
            DurationInMinutes = 20,
            IsActive = true
        };

        context.Services.AddRange(svc1, svc2, svc3, svc4);

        // 5. Customers + Users
        var cust1User = CreateUser("ahmed@queueflow.com", UserRole.Customer, defaultPassword, passwordHasher);
        var cust1 = new Customer
        {
            User = cust1User,
            FullName = "Ahmed Mohamed",
            PhoneNumber = "01055511122",
            Email = cust1User.Email,
            CreatedAt = DateTime.UtcNow
        };

        var cust2User = CreateUser("mona@queueflow.com", UserRole.Customer, defaultPassword, passwordHasher);
        var cust2 = new Customer
        {
            User = cust2User,
            FullName = "Mona Ali",
            PhoneNumber = "01266633344",
            Email = cust2User.Email,
            CreatedAt = DateTime.UtcNow
        };

        context.Customers.AddRange(cust1, cust2);

        // 6. Appointments
        var tomorrow = DateTime.UtcNow.Date.AddDays(1);
        context.Appointments.AddRange(
            new Appointment
            {
                Customer = cust1,
                Service = svc1,
                ServedByEmployee = emp1,
                AppointmentDate = tomorrow.AddHours(10),
                EndDate = tomorrow.AddHours(10).AddMinutes(svc1.DurationInMinutes),
                TicketNumber = 1,
                PriceAtBooking = svc1.Price,
                Status = AppointmentStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            },
            new Appointment
            {
                Customer = cust2,
                Service = svc2,
                ServedByEmployee = emp2,
                AppointmentDate = tomorrow.AddHours(11),
                EndDate = tomorrow.AddHours(11).AddMinutes(svc2.DurationInMinutes),
                TicketNumber = 2,
                PriceAtBooking = svc2.Price,
                Status = AppointmentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            },
            new Appointment
            {
                Customer = cust1,
                Service = svc3,
                ServedByEmployee = emp3,
                AppointmentDate = tomorrow.AddHours(14),
                EndDate = tomorrow.AddHours(14).AddMinutes(svc3.DurationInMinutes),
                TicketNumber = 1,
                PriceAtBooking = svc3.Price,
                Status = AppointmentStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            });

        await context.SaveChangesAsync();
    }

    private static User CreateUser(
        string email,
        UserRole role,
        string password,
        IPasswordHasher<User> passwordHasher)
    {
        var user = new User
        {
            Email = email,
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);
        return user;
    }
}
