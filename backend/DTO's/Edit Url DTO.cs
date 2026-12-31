using System.ComponentModel.DataAnnotations;

class EditUrlRequest
{
    [Required]
    public string shortCode { get; set; }
    [Required]
    public string newUrl { get; set; }
}