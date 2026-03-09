using Interview_Test.Model;
using Interview_Test.Models;
using Interview_Test.Repositories;
using Interview_Test.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Interview_Test.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet("GetUsers")]
    public async Task<ActionResult<UserModel>> GetUsers()
    {
        var user = await _userRepository.GetUsers();

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpGet("GetUserById/{id}")]
    public async Task<ActionResult<UserModel>> GetUserById(Guid id)
    {
        var user = await _userRepository.GetUserById(id);

        if (user == null)
            return NotFound();

        return Ok(user);
    }
    
    [HttpPost("CreateUser")]
    public async Task<ActionResult> GetUserById()
    {
        var result = await _userRepository.CreateUser();
        //Todo: Implement this method
        return Ok(result);
    }

    [HttpPost("CreateUserByModel")]
    public async Task<ActionResult> CreateUserByModel(CreateUserRequest user)
    {
        var result = await _userRepository.CreateUserByModel(user);
        return Ok(result);
    }

    [HttpPost("DeleteUserById")]
    public async Task<ActionResult> DeleteUserById(string id)
    {
        var result = await _userRepository.DeleteUserById(id);
        return Ok(result);
    }
}