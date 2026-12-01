using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using LibraryApi.Data; using LibraryApi.Models; using LibraryApi.DTOs;
namespace LibraryApi.Controllers;
[ApiController][Route("authors")]
public class AuthorsController(LibraryDbContext db):ControllerBase {
 [HttpGet] public async Task<ActionResult<IEnumerable<AuthorDto>>> Get()=>await db.Authors.Select(a=>new AuthorDto(a.Id,a.FirstName,a.LastName)).ToListAsync();
 [HttpGet("{id:int}")] [HttpGet("/author/{id:int}")] public async Task<ActionResult<AuthorDto>> Get(int id){var a=await db.Authors.FindAsync(id);return a is null?NotFound():a.ToDto();}
 [HttpPost] public async Task<ActionResult<AuthorDto>> Post(AuthorInput input){if(string.IsNullOrWhiteSpace(input.FirstName)||string.IsNullOrWhiteSpace(input.LastName))return BadRequest();var a=new Author{FirstName=input.FirstName.Trim(),LastName=input.LastName.Trim()};db.Authors.Add(a);await db.SaveChangesAsync();return CreatedAtAction(nameof(Get),new{id=a.Id},a.ToDto());}
 [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id,AuthorInput input){var a=await db.Authors.FindAsync(id);if(a is null)return NotFound();if(string.IsNullOrWhiteSpace(input.FirstName)||string.IsNullOrWhiteSpace(input.LastName))return BadRequest();a.FirstName=input.FirstName.Trim();a.LastName=input.LastName.Trim();await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:int}")] [HttpDelete("/author/{id:int}")] public async Task<IActionResult> Delete(int id){var a=await db.Authors.FindAsync(id);if(a is null)return NotFound();if(await db.Books.AnyAsync(b=>b.AuthorId==id))return Conflict();db.Authors.Remove(a);await db.SaveChangesAsync();return NoContent();}
}
