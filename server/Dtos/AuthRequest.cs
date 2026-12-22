using System.ComponentModel.DataAnnotations;

namespace TatooDom.Api.Dtos
{
    public record AuthRequest(
        [Required, EmailAddress] string Email,
        [Required] string Password
    );
}
