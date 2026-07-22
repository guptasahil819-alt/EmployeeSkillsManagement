using EmployeeSkillsManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSkillsManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Skill> Skills => Set<Skill>();

    public DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmployeeSkill>()
            .HasKey(x => new { x.EmployeeId, x.SkillId });

        modelBuilder.Entity<EmployeeSkill>()
            .HasOne(x => x.Employee)
            .WithMany(x => x.EmployeeSkills)
            .HasForeignKey(x => x.EmployeeId);

        modelBuilder.Entity<EmployeeSkill>()
            .HasOne(x => x.Skill)
            .WithMany(x => x.EmployeeSkills)
            .HasForeignKey(x => x.SkillId);

        modelBuilder.Entity<Skill>().HasData(

            new Skill { Id = 1, Name = "C#" },

            new Skill { Id = 2, Name = "ASP.NET" },

            new Skill { Id = 3, Name = "C++" },

            new Skill { Id = 4, Name = "Java" },

            new Skill { Id = 5, Name = "JavaScript" },

            new Skill { Id = 6, Name = "SQL" }

        );
    }
}