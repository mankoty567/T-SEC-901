using Models;
using Services;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("userData")]
public class UserDataController : ControllerBase
{
    private readonly UserDataService _userDataService;

    public UserDataController(UserDataService userService) =>
        _userDataService = userService;

    [HttpGet]
    public async Task<List<UserData>> Get() =>
        await _userDataService.GetAsync();

    [HttpGet("{MacAdress:length(48)}")]
    public async Task<ActionResult<UserData>> Get(string MacAdress)
    {
        var userData = await _userDataService.GetAsync(MacAdress);

        if (userData is null)
        {
            return NotFound();
        }

        return userData;
    }

    [HttpPost]
    public async Task<IActionResult> Post(UserData newUserData)
    {
        await _userDataService.CreateAsync(newUserData);

        return CreatedAtAction(nameof(Get), new { id = newUserData.Id }, newUserData);
    }

    [HttpPut("{MacAdress:length(48)}")]
    public async Task<IActionResult> Update(string id, UserData updatedUserData)
    {
        var userData = await _userDataService.GetAsync(id);

        if (userData is null)
        {
            return NotFound();
        }

        updatedUserData.Id = userData.Id;

        await _userDataService.UpdateAsync(id, updatedUserData);

        return NoContent();
    }

    [HttpDelete("{MacAdress:length(48)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userData = await _userDataService.GetAsync(id);

        if (userData is null)
        {
            return NotFound();
        }

        await _userDataService.RemoveAsync(id);

        return NoContent();
    }
}