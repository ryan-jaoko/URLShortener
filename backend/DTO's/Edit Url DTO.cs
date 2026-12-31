using System.ComponentModel.DataAnnotations;

class EditUrlRequest
{
    [Required]
    public string newUrl { get; set; } = string.Empty;
}