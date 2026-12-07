using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Models;
using AutoszereloFeketeAkosApi.Repositories;
using AutoszereloFeketeAkosApi.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoSzereloFeketeAkos.Tests.ServiceTests
{
    public class ClientServiceUnitTests
    {
        private readonly IClientRepository _mockedClientRepository;

        private readonly ClientService _clientService;

        public ClientServiceUnitTests()
        {
            _mockedClientRepository = Substitute.For<IClientRepository>();
            _clientService = new ClientService(_mockedClientRepository);
        }

        [Fact]
        public async Task NoClientNum_GetClientAsync_ThrowsArgumentException()
        {
            // Arrange
            var clientnum = Guid.Empty;

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.GetClientAsync(clientnum)
                );

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("clientNum", exception.ParamName);
            Assert.StartsWith("Client number cannot be empty.", exception.Message);
            Assert.Empty(_mockedClientRepository.ReceivedCalls());
        }

        [Fact]
        public async Task NoClientNum_UpdateClientAsync_ThrowsArgumentException()
        {
            // Arrange
            var clientNum = Guid.Empty;
            Client client = new Client
            {
                Name = "Teszt Alany",
                Address = "Pelda u. 32.",
                Email = "tesztalany@example.com"
            };

            await _clientService.AddClientAsync(client);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.UpdateClientAsync(clientNum, client));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("clientNum", exception.ParamName);
            Assert.StartsWith("Client number cannot be empty.", exception.Message);
        }
    }
}
