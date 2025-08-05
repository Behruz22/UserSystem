using Microsoft.AspNetCore.Mvc;
using UserSystem.DTOs;
using UserSystem.Entities;
using UserSystem.Services;

namespace UserSystem.Controllers;
[ApiController]
[Route("api/[controller]/[action]")]
public class UsersController(IUserService _service) : ControllerBase
{
    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<User>>> GetAllUsers() =>
         Ok(await _service.GetAllUsers());
    
    [HttpGet]
    public async ValueTask<ActionResult<User>> GetUserById(int id) =>
         Ok(await _service.GetUserById(id));

    [HttpPost]
    public async ValueTask<ActionResult<User>> AddUser(UserDto userDto) =>
         Ok(await _service.AddUser(userDto));
    
    [HttpPut]
    public async ValueTask<ActionResult<User>> UpdateUser(int id, UserDto userDto) =>
         Ok(await _service.UpdateUser(id, userDto));
    
    [HttpDelete]
    public async ValueTask<ActionResult<User>> DeleteUser(int id) =>
         Ok(await _service.DeleteUser(id));
}