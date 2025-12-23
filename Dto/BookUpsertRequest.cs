using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.Dto;

public class BookUpsertRequest
{
    [Required]
    [MinLength(1)]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    [JsonPropertyName("year")]
    public int Year { get; set; }

    [Range(1, int.MaxValue)]
    [JsonPropertyName("authorId")]
    public int AuthorId { get; set; }
}
