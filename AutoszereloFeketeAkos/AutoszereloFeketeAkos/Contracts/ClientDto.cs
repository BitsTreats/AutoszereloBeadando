using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class ClientDto
    {
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}
