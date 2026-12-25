using System.ComponentModel.DataAnnotations;

namespace IParbudpora.Api.Contracts.Requests;

public sealed class LoginRequest
{
    [Required]
    [RegularExpression(@"^\d{18}$", ErrorMessage = "NIP harus terdiri dari 18 digit angka.")]
    public string Nip { get; init; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}
