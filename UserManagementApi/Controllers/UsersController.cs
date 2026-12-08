using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private static readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "Aylin", Email = "aylin@example.com" }
    };
    private static int _nextId = 2;

    [HttpGet]
    public ActionResult<List<User>> GetAll()
    {
        return Ok(_users);
    }

    [HttpPost]
    public ActionResult<User> Create([FromBody] User user)
    {
        user.Id = _nextId++;
        _users.Add(user);
        return StatusCode(201, user);
    }

    [HttpPut("{id:int}")]
public IActionResult Update(int id, [FromBody] User updatedUser)
{
    var user = _users.Find(u => u.Id == id);
    if (user is null)
    {
        return NotFound();
    }

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    return NoContent();
}

[HttpDelete("{id:int}")]
public IActionResult Delete(int id)
{
    var user = _users.Find(u => u.Id == id);
    if (user is null)
    {
        return NotFound();
    }

    _users.Remove(user);
    return NoContent();
}
}