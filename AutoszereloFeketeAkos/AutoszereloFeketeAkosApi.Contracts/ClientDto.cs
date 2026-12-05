using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class ClientDto
    {
        public Guid ClientNum { get; init; } 

        public string Name { get; init; }

        public string Address { get; init; }

        [EmailAddress]
        public string Email { get; init; }
    }
}
