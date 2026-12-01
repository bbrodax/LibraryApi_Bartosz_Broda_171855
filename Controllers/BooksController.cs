using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using LibraryApi.Data; using LibraryApi.Models; using LibraryApi.DTOs;
namespace LibraryApi.Controllers;
[ApiController][Route("books")]
public class BooksController(LibraryDbContext db):ControllerBase {
 [HttpGet] public async Task<ActionResult<IEnumerable<BookDto>>> Get([FromQuery]int? authorId){var q=db.Books.Include(b=>b.Author).AsQueryable();if(authorId.HasValue)q=q.Where(b=>b.AuthorId==authorId.Value);return await q.Select(b=>new BookDto(b.Id,b.Title,b.Year,new AuthorDto(b.Author!.Id,b.Author.FirstName,b.Author.LastName))).ToListAsync();}
 [HttpGet("{id:int}")] [HttpGet("/book/{id:int}")] public async Task<ActionResult<BookDto>> Get(int id){var b=await db.Books.Include(b=>b.Author).FirstOrDefaultAsync(b=>b.Id==id);return b is null?NotFound():b.ToDto();}
 [HttpPost] public async Task<ActionResult<BookDto>> Post(BookInput input){if(string.IsNullOrWhiteSpace(input.Title)||input.Year<0||!await db.Authors.AnyAsync(a=>a.Id==input.AuthorId))return BadRequest();var b=new Book{Title=input.Title.Trim(),Year=input.Year,AuthorId=input.AuthorId};db.Books.Add(b);await db.SaveChangesAsync();await db.Entry(b).Reference(x=>x.Author).LoadAsync();return CreatedAtAction(nameof(Get),new{id=b.Id},b.ToDto());}
 [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id,BookInput input){var b=await db.Books.FindAsync(id);if(b is null)return NotFound();if(string.IsNullOrWhiteSpace(input.Title)||input.Year<0||!await db.Authors.AnyAsync(a=>a.Id==input.AuthorId))return BadRequest();b.Title=input.Title.Trim();b.Year=input.Year;b.AuthorId=input.AuthorId;await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:int}")] [HttpDelete("/book/{id:int}")] public async Task<IActionResult> Delete(int id){var b=await db.Books.FindAsync(id);if(b is null)return NotFound();db.Books.Remove(b);await db.SaveChangesAsync();return NoContent();}
}
