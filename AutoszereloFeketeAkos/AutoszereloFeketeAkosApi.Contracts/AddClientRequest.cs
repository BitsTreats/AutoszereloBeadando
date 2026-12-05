using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class AddClientRequest
    {
        [Required]
        public string Name { get; init; }

        [Required]
        public string Address { get; init; }

        [Required]
        [EmailAddress]
        public string Email { get; init; }
    }
}
