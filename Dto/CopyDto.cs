using System.Text.Json.Serialization;

namespace LibraryApi.Dto;

public record CopyDto(
    int Id,
    [property: JsonPropertyName("book")] BookDto Book
);
