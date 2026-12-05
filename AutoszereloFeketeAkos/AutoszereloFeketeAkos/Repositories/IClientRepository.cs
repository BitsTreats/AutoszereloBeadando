using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Repositories
{
    public interface IClientRepository
    {
        Task<List<Client>> GetClientsAsync();

        Task<Client> GetClientAsync(Guid clientNum);

        void RegisterClient(Client newClient);

        void RemoveClient(Client clientToRemove);

        Task SaveChangesAsync();
    }
}
