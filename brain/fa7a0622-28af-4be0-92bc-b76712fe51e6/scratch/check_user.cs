using Microsoft.EntityFrameworkCore;
using Shop.Management.DBContext.Models;
using System;
using System.Linq;

// This is a scratch script to check the user role
var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer("Data Source=DESKTOP-N1DKE1S\\SQLEXPRESS01;Database=Stationary Shop Management;User Id=sa;Password=Admin@123;TrustServerCertificate=True");

using var context = new AppDbContext(optionsBuilder.Options);
var user = context.Users.Include(u => u.Role).FirstOrDefault(u => u.Email == "developer@shopmanagement.com");

if (user != null) {
    Console.WriteLine($"User: {user.Email}, Role: {user.Role?.RoleName}");
} else {
    Console.WriteLine("User not found");
}
