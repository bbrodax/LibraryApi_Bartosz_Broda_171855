using System.Text.Json.Serialization; using LibraryApi.Models;
namespace LibraryApi.DTOs;
public record AuthorDto(int Id, [property:JsonPropertyName("first_name")] string FirstName, [property:JsonPropertyName("last_name")] string LastName);
public record AuthorInput([property:JsonPropertyName("first_name")] string? FirstName, [property:JsonPropertyName("last_name")] string? LastName);
public record BookInput(string? Title, int Year, int AuthorId);
public record BookDto(int Id, string Title, int Year, AuthorDto Author);
public record CopyInput(int BookId);
public record CopyDto(int Id, int BookId, BookDto? Book);
public static class Mapping {
 public static AuthorDto ToDto(this Author a)=>new(a.Id,a.FirstName,a.LastName);
 public static BookDto ToDto(this Book b)=>new(b.Id,b.Title,b.Year,b.Author!.ToDto());
 public static CopyDto ToDto(this Copy c)=>new(c.Id,c.BookId,c.Book?.ToDto());
}
