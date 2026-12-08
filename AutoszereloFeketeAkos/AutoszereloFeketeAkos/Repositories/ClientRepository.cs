using AutoszereloFeketeAkosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoszereloFeketeAkosApi.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _appDbContext;

        public ClientRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<Client> GetClientAsync(Guid clientNum)
        {
            return await _appDbContext.Clients
                    .FirstOrDefaultAsync(client => client.ClientNum == clientNum);
        }

        public async Task<List<Client>> GetClientsAsync()
        {
            return await _appDbContext.Clients.AsNoTracking().ToListAsync();
        }

        public void RegisterClient(Client newClient)
        {
            _appDbContext.Clients.Add(newClient);
        }

        public void RemoveClient(Client clientToRemove)
        {
            _appDbContext.Clients.Remove(clientToRemove);
        }

        public async Task SaveChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }
    }
}
