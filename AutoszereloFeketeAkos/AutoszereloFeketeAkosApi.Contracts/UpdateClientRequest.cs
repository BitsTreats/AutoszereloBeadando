using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class UpdateClientRequest
    {
        public string Name { get; init; }
        public string Address { get; init; }

        [EmailAddress]
        public string Email { get; init; }
    }
}
