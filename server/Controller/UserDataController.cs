using Models;
using Services;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserDataController : ControllerBase
{
    private readonly UserDataService _userDataService;

    public UserDataController(UserDataService booksService) =>
        _userDataService = booksService;

    [HttpGet]
    public async Task<List<UserData>> Get() =>
        await _userDataService.GetAsync();

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<UserData>> Get(string id)
    {
        var book = await _userDataService.GetAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        return book;
    }

    [HttpPost]
    public async Task<IActionResult> Post(UserData newBook)
    {
        await _userDataService.CreateAsync(newBook);

        return CreatedAtAction(nameof(Get), new { id = newBook.Id }, newBook);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, UserData updatedBook)
    {
        var book = await _userDataService.GetAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        updatedBook.Id = book.Id;

        await _userDataService.UpdateAsync(id, updatedBook);

        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        var book = await _userDataService.GetAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        await _userDataService.RemoveAsync(id);

        return NoContent();
    }
}