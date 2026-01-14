using System.ComponentModel.DataAnnotations;

namespace CareerPage.Core.DTOs
{
    public class VerificationRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}