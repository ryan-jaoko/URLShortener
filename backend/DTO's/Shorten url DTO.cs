using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace url_shortener.DTO;

public class ShortenUrlRequest
{
    [Required]
    public required string url { get; set; }
}

