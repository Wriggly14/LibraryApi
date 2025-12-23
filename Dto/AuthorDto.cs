using System.Text.Json.Serialization;

namespace LibraryApi.Dto;

public record AuthorDto(
    int Id,
    [property: JsonPropertyName("first_name")] string FirstName,
    [property: JsonPropertyName("last_name")] string LastName
);
