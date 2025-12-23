using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.Dto;

public class CopyUpsertRequest
{
    [Range(1, int.MaxValue)]
    [JsonPropertyName("bookId")]
    public int BookId { get; set; }
}
