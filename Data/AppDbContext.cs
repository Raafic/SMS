using Microsoft.EntityFrameworkCore;
using SMS.Models;

namespace SMS.Data 
{ 
   public class AppDbContext : DbContext 
   { 
       public AppDbContext(DbContextOptions<AppDbContext> options) 
           : base(options) 
       { 
       } 
 
       // Tables 
       public DbSet<Students> Students { get; set; } 
   } 
}