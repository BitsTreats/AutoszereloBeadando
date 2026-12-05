using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Mappers;
using AutoszereloFeketeAkosApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoszereloFeketeAkosApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly ILogger<ClientController> _logger;

        private readonly IClientService _clientService;

        private readonly IJobSevice _workSevice;

        public ClientController(ILogger<ClientController> logger, IClientService clientService, IJobSevice workService)
        {
            _logger = logger;
            _clientService = clientService;
            _workSevice = workService;
        }

        [HttpGet]
        public async Task<ActionResult<GetClientsResponse>> GetClients()
        {
            _logger.LogInformation("Get clients recieved.");
            var clients = await _clientService.GetClientsAsync();
            var response = new GetClientsResponse
            {
                Clients = clients.ToDto()
            };

            _logger.LogInformation("Get clients request succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpGet("{clientId}")]
        public async Task<ActionResult<GetClientResponse>> GetClient(Guid clientId)
        {
            _logger.LogInformation("Get client by id {@Id} has been recieved.", clientId);
            var client = await _clientService.GetClientAsync(clientId);

            if (client is not null)
            {
                return Ok(
                        new GetClientResponse
                        {
                            Client = client.ToDto()
                        }
                    );
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<AddClientResponse>> AddClient(AddClientRequest request)
        {
            _logger.LogInformation("Add Client request recieved: {@Request}", request);

            var update = await _clientService.AddClientAsync(request.ToClientEntity());

            var response = new AddClientResponse
            {
                ClientNum = update.ClientNum,
            };

            _logger.LogInformation("Add Client request succeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpPut("{clientId}")]
        public async Task<ActionResult> UpdateClient(Guid clientId, UpdateClientRequest request)
        {
            await _clientService.UpdateClientAsync(clientId, request.ToClientEntity());
            return NoContent();
        }

        [HttpDelete("{clientId}")]
        public async Task<ActionResult> DeleteClient(Guid clientId)
        {
            await _clientService.DeleteClientAsync(clientId);
            return NoContent();
        }
    }
}
