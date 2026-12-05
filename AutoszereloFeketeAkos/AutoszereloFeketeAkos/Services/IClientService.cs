using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Services
{
    public interface IClientService
    {
        Task<List<Client>> GetClientsAsync();

        Task<Client> GetClientAsync(Guid clientNum);

        Task<Client> AddClientAsync(Client newClient);

        Task UpdateClientAsync(Guid clientNum, Client client);

        Task DeleteClientAsync(Guid clientNum);
    }
}
