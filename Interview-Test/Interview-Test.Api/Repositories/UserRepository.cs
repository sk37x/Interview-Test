using Azure.Core;
using Interview_Test.Infrastructure;
using Interview_Test.Model;
using Interview_Test.Models;
using Interview_Test.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Interview_Test.Repositories;

public class UserRepository : IUserRepository
{
    private readonly InterviewTestDbContext _context;

    public UserRepository(InterviewTestDbContext context)
    {
        _context = context;
    }

    public async Task<List<dynamic?>> GetUsers()
    {
        List<dynamic?> users = new List<object?>();

        try
        {
            users = await _context.UserTb
                .Select(u => new
                {
                    id = u.Id,
                    userId = u.UserId,
                    username = u.Username,

                    firstname = u.UserProfile.FirstName,
                    lastname = u.UserProfile.LastName,
                    name = string.Concat(u.UserProfile.FirstName, ' ', u.UserProfile.LastName),
                    age = u.UserProfile.Age,

                    roles = u.UserRoleMappings.Count,
                    permissions = u.UserRoleMappings
                        .SelectMany(r => r.Role.Permissions)
                        .Select(p => p.Permission).Distinct().Count()
                }).Cast<object?>().ToListAsync();
        } catch(Exception ex)
        {
            return await Task.FromResult(new List<dynamic?>
            {
               new { 
                   message = ex.Message,
                   innermessage = ex.InnerException?.Message
               }
            });
        }
        return users;

    }
    public async Task<dynamic?> GetUserById(Guid id)
    {
        dynamic? user = new object();
        try
        {
           user = await _context.UserTb
           .Where(u => u.Id == id)
           .Select(u => new
           {
               id = u.Id,
               userId = u.UserId,
               username = u.Username,

               firstname = u.UserProfile.FirstName,
               lastname = u.UserProfile.LastName,
               age = u.UserProfile.Age,

               roles = u.UserRoleMappings
                   .Select(r => new
                   {
                       roleId = r.Role.RoleId,
                       roleName = r.Role.RoleName
                   }),

               permissions = u.UserRoleMappings
                   .SelectMany(r => r.Role.Permissions)
                   .Select(p => p.Permission.ToString())
                   .Distinct()
           })
           .FirstOrDefaultAsync();
        } catch(Exception ex)
        {

        }
        return user;
    }

    public async Task<dynamic?> CreateUser()
    {
        try
        {
            // add role
            if (!_context.RoleTb.Any())
            {
                _context.RoleTb.AddRange(SeedData.Roles);
                await _context.SaveChangesAsync();
            }

            // add user
            if (!_context.UserTb.Any())
            {
                _context.UserTb.AddRange(SeedData.Users);
                await _context.SaveChangesAsync();
            }
            return await Task.FromResult(new
            {
                message = "create success"
            });
        } catch(Exception ex)
        {
            return await Task.FromResult(new
            {
                message = ex.Message,
            });
        }
        //throw new Exception();
    }

    public async Task<dynamic?> CreateUserByModel(CreateUserRequest request)
    {
        //using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {

            var user = new UserModel
            {
                UserId = request.UserId,
                Username = request.Username,

                UserProfile = new UserProfileModel
                {
                    FirstName = request.UserProfile.FirstName,
                    LastName = request.UserProfile.LastName,
                    Age = request.UserProfile.Age
                },

                UserRoleMappings = request.UserRoleMappings
                 .Select(r => new UserRoleMappingModel
                 {
                     RoleId = r.RoleId
                 })
                 .ToList()
            };

            _context.UserTb.Add(user);

            await _context.SaveChangesAsync();

            //await transaction.CommitAsync();

            return new
            {
                message = "User created",
                id = user.Id
            };
      
        } catch(Exception ex)
        {
                //await transaction.RollbackAsync();

                return new
                {
                    message = ex.Message
            };
        } finally
        {
            
        }
    }

    public async Task<dynamic?> DeleteUserById(string id)
    {
        try
        {
            var user = new UserModel { Id = Guid.Parse(id) };

            _context.UserTb.Attach(user);
            _context.UserTb.Remove(user);

            await _context.SaveChangesAsync();

            return Task.FromResult(new { message = "deleted" });
        }
        catch (Exception ex)
        {
            return new
            {
                message = ex.Message
            };
        }
    }
}