using System.ComponentModel.DataAnnotations;

namespace CountryGwp.Domain.Models;

public class GwpAverageRequest
{
    [Required(AllowEmptyStrings = false)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [MinLength(1, ErrorMessage = "At least one line of business must be supplied.")]
    public string[] Lob { get; set; } = Array.Empty<string>();
}
