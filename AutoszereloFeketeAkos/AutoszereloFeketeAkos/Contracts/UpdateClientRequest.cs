using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class UpdateClientRequest
    {
        public string Name { get; set; }
        public string Address { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}
