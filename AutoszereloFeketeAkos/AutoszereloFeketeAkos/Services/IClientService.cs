using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Services
{
    public interface IClientService
    {
        Task<List<Client>> GetClientsAsync();

        Task<Client> GetClientAsync(int clientNum);

        Task<Client> AddClientAsync(Client newClient);

        Task UpdateClientAsync(int clientNum, Client client);

        Task DeleteClientAsync(int clientNum);
    }
}
