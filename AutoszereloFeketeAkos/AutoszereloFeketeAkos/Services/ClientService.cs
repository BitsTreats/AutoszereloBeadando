using AutoszereloFeketeAkosApi.Models;
using AutoszereloFeketeAkosApi.Repositories;

namespace AutoszereloFeketeAkosApi.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            if (clientRepository is null)
            {
                throw new ArgumentNullException(nameof(clientRepository));
            }

            _clientRepository = clientRepository;
        }

        public async Task<Client> AddClientAsync(Client newClient)
        {
            if (newClient is null)
            {
                throw new ArgumentNullException(nameof(newClient));
            }

            _clientRepository.RegisterClient(newClient);
            await _clientRepository.SaveChangesAsync();

            return newClient;
        }

        public async Task DeleteClientAsync(Guid clientNum)
        {
            if (clientNum == Guid.Empty)
            {
                throw new ArgumentException("Client number cannot be empty.", nameof(clientNum));
            }

            var clientToDel = await _clientRepository.GetClientAsync(clientNum);
            _clientRepository.RemoveClient(clientToDel);
            await _clientRepository.SaveChangesAsync();
        }

        public async Task<Client> GetClientAsync(Guid clientNum)
        {
            if (clientNum == Guid.Empty)
            {
                throw new ArgumentException("Client number cannot be empty.", nameof(clientNum));
            }

            return await _clientRepository.GetClientAsync(clientNum);
        }

        public async Task<List<Client>> GetClientsAsync()
        {
            return await _clientRepository.GetClientsAsync();
        }

        public async Task UpdateClientAsync(Guid clientNum, Client client)
        {
            if (clientNum == Guid.Empty)
            {
                throw new ArgumentException("Client number cannot be empty.", nameof(clientNum));
            }

            if (client is null)
            {
                throw new ArgumentNullException(nameof(client), "New client was empty.");
            }

            var clientToUpdate = await GetClientAsync(clientNum);
            clientToUpdate.Name = client.Name;
            clientToUpdate.Address = client.Address;
            clientToUpdate.Email = client.Email;

            await _clientRepository.SaveChangesAsync();
        }
    }
}
