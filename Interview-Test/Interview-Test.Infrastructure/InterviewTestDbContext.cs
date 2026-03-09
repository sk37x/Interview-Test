using Interview_Test.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Interview_Test.Infrastructure;

public class InterviewTestDbContext : DbContext
{
    public InterviewTestDbContext(DbContextOptions<InterviewTestDbContext> options) : base(options)
    {
    }
    
    public DbSet<UserModel> UserTb { get; set; }
    public DbSet<UserProfileModel> UserProfileTb { get; set; }
    public DbSet<RoleModel> RoleTb { get; set; }
    public DbSet<UserRoleMappingModel> UserRoleMappingTb { get; set; }
    public DbSet<PermissionModel> PermissionTb { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<UserRoleMappingModel>(entity =>
        {
            entity.HasOne(urm => urm.User)
                  .WithMany(u => u.UserRoleMappings)
                  .HasForeignKey("UserId")
                  .HasPrincipalKey(u => u.Id)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== Seed Data =====
        /*
        var user1guid = Guid.Parse("02CE43A4-A378-4B30-B52E-227EFA6B696E");
        var user2guid = Guid.Parse("F90810B6-E017-431A-9DAE-A4BA7F9BC865");

        modelBuilder.Entity<UserModel>().HasData(

            new UserModel
            {
                Id = user1guid,
                UserId = "user01",
                Username = "John.D.Smith"
            },

            new UserModel
            {
                Id = user2guid,
                UserId = "user02",
                Username = "Bob.M.Jackson"
            }
        );

        modelBuilder.Entity<UserProfileModel>().HasData(

            new
            {
                ProfileId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                FirstName = "John",
                LastName = "Smith",
                Age = (int?)null,
                Id = user1guid
            },

            new
            {
                ProfileId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                FirstName = "Bob",
                LastName = "Jackson",
                Age = (int?)28,
                Id = user2guid
            }
        );

        modelBuilder.Entity<RoleModel>().HasData(

            new RoleModel { RoleId = 1, RoleName = "pick operation" },
            new RoleModel { RoleId = 2, RoleName = "pack operation" },
            new RoleModel { RoleId = 3, RoleName = "document operation" }
        );

        modelBuilder.Entity<UserRoleMappingModel>().HasData(

            new { UserRoleMappingId = Guid.NewGuid(), UserId = user1guid, RoleId = 1 },
            new { UserRoleMappingId = Guid.NewGuid(), UserId = user1guid, RoleId = 2 },
            new { UserRoleMappingId = Guid.NewGuid(), UserId = user1guid, RoleId = 3 },

            new { UserRoleMappingId = Guid.NewGuid(), UserId = user2guid, RoleId = 3 }
        );

        modelBuilder.Entity<PermissionModel>().HasData(

            // role 1 : pick operation
            new PermissionModel
            {
                PermissionId = 1,
                Permission = "1-01-picking-info",
                RoleId = 1
            },
            new PermissionModel
            {
                PermissionId = 2,
                Permission = "1-02-picking-start",
                RoleId = 1
            },
            new PermissionModel
            {
                PermissionId = 3,
                Permission = "1-03-picking-confirm",
                RoleId = 1
            },
            new PermissionModel
            {
                PermissionId = 4,
                Permission = "1-04-picking-report",
                RoleId = 1
            },

            // role 2 : pack operation
            new PermissionModel
            {
                PermissionId = 5,
                Permission = "2-01-packing-info",
                RoleId = 2
            },
            new PermissionModel
            {
                PermissionId = 6,
                Permission = "2-02-packing-start",
                RoleId = 2
            },
            new PermissionModel
            {
                PermissionId = 7,
                Permission = "2-03-packing-confirm",
                RoleId = 2
            },
            new PermissionModel
            {
                PermissionId = 8,
                Permission = "2-04-packing-report",
                RoleId = 2
            },

            // role 3 : document operation
            new PermissionModel
            {
                PermissionId = 9,
                Permission = "3-01-printing-label",
                RoleId = 3
            },
            new PermissionModel
            {
                PermissionId = 10,
                Permission = "2-04-packing-report",
                RoleId = 3
            },
            new PermissionModel
            {
                PermissionId = 11,
                Permission = "1-04-picking-report",
                RoleId = 3
            }
        );
        */
    }
}

public class InterviewTestDbContextDesignFactory : IDesignTimeDbContextFactory<InterviewTestDbContext>
{
    public InterviewTestDbContext CreateDbContext(string[] args)
    {
        string connectionString = "Server=localhost,1433;Database=InterviewTestDb;User Id=sa;Password=@Passw0rd;TrustServerCertificate=True;";
        var optionsBuilder = new DbContextOptionsBuilder<InterviewTestDbContext>()
            .UseSqlServer(connectionString, opts => opts.CommandTimeout(600));

        return new InterviewTestDbContext(optionsBuilder.Options);
    }
}