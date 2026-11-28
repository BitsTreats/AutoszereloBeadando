using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Models
{
    public class Client
    {
        public int ClientNum { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}
