using System.Text.Json.Serialization;

namespace LibraryApi.Dto;

public record BookDto(
    int Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("year")] int Year,
    [property: JsonPropertyName("author")] AuthorDto Author
);
