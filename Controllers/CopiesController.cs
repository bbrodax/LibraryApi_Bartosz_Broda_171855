using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using LibraryApi.Data; using LibraryApi.Models; using LibraryApi.DTOs;
namespace LibraryApi.Controllers;
[ApiController][Route("copies")]
public class CopiesController(LibraryDbContext db):ControllerBase {
 [HttpGet] public async Task<ActionResult<IEnumerable<CopyDto>>> Get()=>await db.Copies.Include(c=>c.Book).ThenInclude(b=>b!.Author).Select(c=>new CopyDto(c.Id,c.BookId,c.Book==null?null:new BookDto(c.Book.Id,c.Book.Title,c.Book.Year,new AuthorDto(c.Book.Author!.Id,c.Book.Author.FirstName,c.Book.Author.LastName)))).ToListAsync();
 [HttpGet("{id:int}")] public async Task<ActionResult<CopyDto>> Get(int id){var c=await db.Copies.Include(c=>c.Book).ThenInclude(b=>b!.Author).FirstOrDefaultAsync(c=>c.Id==id);return c is null?NotFound():c.ToDto();}
 [HttpPost] public async Task<ActionResult<CopyDto>> Post(CopyInput input){if(!await db.Books.AnyAsync(b=>b.Id==input.BookId))return BadRequest();var c=new Copy{BookId=input.BookId};db.Copies.Add(c);await db.SaveChangesAsync();await db.Entry(c).Reference(x=>x.Book).LoadAsync();await db.Entry(c.Book!).Reference(x=>x.Author).LoadAsync();return CreatedAtAction(nameof(Get),new{id=c.Id},c.ToDto());}
 [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id,CopyInput input){var c=await db.Copies.FindAsync(id);if(c is null)return NotFound();if(!await db.Books.AnyAsync(b=>b.Id==input.BookId))return BadRequest();c.BookId=input.BookId;await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){var c=await db.Copies.FindAsync(id);if(c is null)return NotFound();db.Copies.Remove(c);await db.SaveChangesAsync();return NoContent();}
}
