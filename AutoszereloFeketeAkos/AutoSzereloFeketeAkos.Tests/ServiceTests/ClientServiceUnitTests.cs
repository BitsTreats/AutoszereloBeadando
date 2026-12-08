using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Models;
using AutoszereloFeketeAkosApi.Repositories;
using AutoszereloFeketeAkosApi.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        public async Task ClientNum_GetClientAsync_RecievedClient()
        {
            // Arrange
            var existingClientNum = Guid.CreateVersion7();
            var existingClient = new Client
            {
                ClientNum = existingClientNum,
                Name = "Lét Ezek",
                Address = "Lakok u. 1.",
                Email = "van@example.com"
            };

            _mockedClientRepository.GetClientAsync(existingClientNum).Returns(existingClient);

            // Act
            await _clientService.GetClientAsync(existingClientNum);

            // Assert
            await _mockedClientRepository.Received().GetClientAsync(existingClientNum);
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
        public async Task ClientDoesntExist_GetClientAsync_ThrowsNull()
        {
            // Arrange
            var clientnum = Guid.CreateVersion7();

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.GetClientAsync(clientnum)
                );

            // Assert
            Assert.Null(caughtException);
        }

        [Fact]
        public async Task ClientsInDb_GetClientsAsync_ReturnsClientList()
        {
            // Arrange
            var existingClientsList = new List<Client>();
            existingClientsList.Add(new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "FirstClient",
                Address = "First u. 3.",
                Email = "first@example.com"
            });
            existingClientsList.Add(new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "SecondClient",
                Address = "Second u. 3.",
                Email = "second@example.com"
            });
            existingClientsList.Add(new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "ThirdClient",
                Address = "Third u. 3.",
                Email = "third@example.com"
            });

            _mockedClientRepository.GetClientsAsync().Returns(existingClientsList);

            // Act
            await _clientService.GetClientsAsync();

            // Assert
            await _mockedClientRepository.Received().GetClientsAsync();
        }

        [Fact]
        public async Task NoClientsInDb_GetClientsAsync_ReturnsEmptyList()
        {
            // Arrange
            var emptyRepository = Substitute.For<IClientRepository>();
            emptyRepository.GetClientsAsync().Returns(new List<Client>());
            var emptyRepoClientService = new ClientService(emptyRepository);

            // Act
            List<Client> clients = await emptyRepoClientService.GetClientsAsync();

            // Assert
            Assert.Empty(clients);
        }

        [Fact]
        public async Task ClientWithValidData_AddClientAsync_ClientGetsAdded()
        {
            // Arrange
            var clientToAdd = new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "Test",
                Address = "test u. 3.",
                Email = "test@example.com"
            };

            // Act
            await _clientService.AddClientAsync(clientToAdd);

            // Assert
            _mockedClientRepository.Received().RegisterClient(clientToAdd);
            await _mockedClientRepository.Received().SaveChangesAsync();
        }

        [Fact]
        public async Task NoClientToAdd_AddClientAsync_ThrowsArgumentNullExpcetion()
        {
            // Arrange

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.AddClientAsync(null));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newClient", exception.ParamName);
            Assert.StartsWith("Client cannot be null.", exception.Message);
        }

        [Fact]
        public async Task ClientWithNullData_AddClientAsync_ThrowsArgumentNullExpcetion()
        {
            // Arrange
            var clientToAdd = new Client();

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.AddClientAsync(clientToAdd));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newClient", exception.ParamName);
            Assert.StartsWith("No client attribute can be null.", exception.Message);
        }

        [Fact]
        public async Task ClientWithEmptyData_AddClientAsync_ThrowsArgumentNullExpcetion()
        {
            // Arrange
            var clientToAdd = new Client
            {
                ClientNum = Guid.Empty,
                Name = string.Empty,
                Address = string.Empty,
                Email = string.Empty
            };

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.AddClientAsync(clientToAdd));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("newClient", exception.ParamName);
            Assert.StartsWith("No client attribute can be empty.", exception.Message);
        }

        [Fact]
        public async Task ValidClientNumAndNewClienData_UpdateClientAsync_ClientGetsUpdated()
        {
            // Arrange
            var clientToUpdateNum = Guid.CreateVersion7();
            Client client = new Client
            {
                ClientNum = clientToUpdateNum,
                Name = "Teszt Alany",
                Address = "Pelda u. 32.",
                Email = "tesztalany@example.com"
            };

            _mockedClientRepository.GetClientAsync(clientToUpdateNum).Returns(client);

            // Act
            Client updatedClient = new Client
            {
                ClientNum = clientToUpdateNum,
                Name = "Teszt Elek",
                Address = "Elek u. 12.",
                Email = "tesztelek@example.com"
            };

            await _clientService.UpdateClientAsync(clientToUpdateNum, updatedClient);

            // Assert
            await _mockedClientRepository.Received().GetClientAsync(clientToUpdateNum);
            await _mockedClientRepository.Received().SaveChangesAsync();
        }

        [Fact]
        public async Task InValidClientNumAndNewClienData_UpdateClientAsync_ThrowsNullReferenceException()
        {
            // Arrange
            var clientToUpdateNum = Guid.CreateVersion7();
            Client client = new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "Teszt Alany",
                Address = "Pelda u. 32.",
                Email = "tesztalany@example.com"
            };

            Client updatedClient = new Client
            {
                ClientNum = clientToUpdateNum,
                Name = "Teszt Elek",
                Address = "Elek u. 12.",
                Email = "tesztelek@example.com"
            };

            _mockedClientRepository.GetClientAsync(client.ClientNum).Returns(client);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.UpdateClientAsync(clientToUpdateNum, updatedClient));

            // Assert
            var exception = Assert.IsType<NullReferenceException>(caughtException);
            await _mockedClientRepository.Received().GetClientAsync(clientToUpdateNum);
            await _mockedClientRepository.DidNotReceive().SaveChangesAsync();
            Assert.StartsWith("No update target was found.", exception.Message);
        }

        [Fact]
        public async Task NoClientNum_UpdateClientAsync_ThrowsArgumentException()
        {
            // Arrange
            var clientToUpdateNum = Guid.Empty;
            Client client = new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "Teszt Alany",
                Address = "Pelda u. 32.",
                Email = "tesztalany@example.com"
            };

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.UpdateClientAsync(clientToUpdateNum, client));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("clientNum", exception.ParamName);
            Assert.StartsWith("Client number cannot be empty.", exception.Message);
        }

        [Fact]
        public async Task NoClientData_UpdateClientAsync_ThrowsArgumentNullException()
        {
            // Arrange
            Client client = new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "Teszt Alany",
                Address = "Pelda u. 32.",
                Email = "tesztalany@example.com"
            };

            var newClient = await _clientService.AddClientAsync(client);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.UpdateClientAsync(newClient.ClientNum, null));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("client", exception.ParamName);
            Assert.StartsWith("Updated client was empty.", exception.Message);
        }

        [Fact]
        public async Task ValidClientNum_DeleteClientAsync_ClientGetsDeleted()
        {
            // Arrange
            var client = new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "Teszt Alany",
                Address = "teszt u. 200.",
                Email = "teszt@example.com"
            };

            _mockedClientRepository.GetClientAsync(client.ClientNum).Returns(client);

            // Act
            await _clientService.DeleteClientAsync(client.ClientNum);

            // Assert
            _mockedClientRepository.Received().RemoveClient(client);
            await _mockedClientRepository.Received().SaveChangesAsync();
        }

        [Fact]
        public async Task InValidClientNum_DeleteClientAsync_ThrowsNullReferenceException()
        {
            // Arrange
            var clientToDeleteId = Guid.CreateVersion7();
            var client = new Client
            {
                ClientNum = Guid.CreateVersion7(),
                Name = "Teszt Alany",
                Address = "teszt u. 200.",
                Email = "teszt@example.com"
            };

            _mockedClientRepository.GetClientAsync(client.ClientNum).Returns(client);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.DeleteClientAsync(clientToDeleteId));

            // Assert
            var exception = Assert.IsType<NullReferenceException>(caughtException);
            _mockedClientRepository.DidNotReceive().RemoveClient(client);
            await _mockedClientRepository.DidNotReceive().SaveChangesAsync();
            Assert.StartsWith("No client was found.", exception.Message);
        }

        [Fact]
        public async Task NoClientNum_DeleteClientAsync_ThrowArgumentException()
        {
            // Arrange
            var clientToDelNum = Guid.Empty;

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _clientService.DeleteClientAsync(clientToDelNum));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("clientNum", exception.ParamName);
            Assert.StartsWith("Client number cannot be empty.", exception.Message);
        }
    }
}
