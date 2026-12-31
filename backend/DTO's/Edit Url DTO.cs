using System.ComponentModel.DataAnnotations;

class editUrlDto
{
    [Required]
    public string shortCode { get; set; }
    [Required]
    public string newUrl { get; set; }
}