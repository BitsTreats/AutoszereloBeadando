using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Mappers
{
    public static class ClientMapper
    {
        public static Client ToClientEntity(this AddClientRequest request) =>
            new()
            {

                Name = request.Name,
                Address = request.Address,
                Email = request.Email
            };

        public static Client ToClientEntity(this UpdateClientRequest request) =>
            new()
            {

                Name = request.Name,
                Address = request.Address,
                Email = request.Email
            };

        public static ClientDto ToDto(this Client entity) =>
            new()
            {
                ClientNum = entity.ClientNum,
                Name = entity.Name,
                Address = entity.Address,
                Email = entity.Email
            };

        public static List<ClientDto> ToDto(this List<Client> entity) =>
            entity
                .Select(client => client.ToDto())
                .ToList();
    }
}
