using LibraryApi.Domain;

namespace LibraryApi.Dto;

public static class MappingExtensions
{
    public static AuthorDto ToDto(this Author a) => new(a.Id, a.FirstName, a.LastName);

    public static BookDto ToDto(this Book b)
    {
        if (b.Author is null)
            throw new InvalidOperationException("Book.Author must be included to map to DTO");

        return new BookDto(b.Id, b.Title, b.Year, b.Author.ToDto());
    }

    public static CopyDto ToDto(this Copy c)
    {
        if (c.Book is null)
            throw new InvalidOperationException("Copy.Book must be included to map to DTO");

        return new CopyDto(c.Id, c.Book.ToDto());
    }
}
