using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Mappers;
using AutoszereloFeketeAkosApi.Repositories;
using AutoszereloFeketeAkosApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AutoszereloFeketeAkosApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WorkController : ControllerBase
    {
        private readonly ILogger<WorkController> _logger;
        private readonly IWorkSevice _workService;
        private readonly IClientService _clientService;

        public WorkController(ILogger<WorkController> logger, IWorkSevice workService, IClientService clientService)
        {
            _logger = logger;
            _clientService = clientService;
            _workService = workService;
        }

        [HttpGet]
        public async Task<ActionResult<GetMultpileWorkResponse>> GetOngoingWorkList()
        {
            _logger.LogInformation("GetOngoingWorkList request has been recieved.");
            var workList = await _workService.GetOngoingWorkListAsync();
            var response = new GetMultpileWorkResponse
            {
                ListOfWork = workList.ToDto()
            };

            _logger.LogInformation("GetOngoingWorkList succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpGet("{workId}")]
        public async Task<ActionResult<GetWorkResponse>> GetWorkById(int workId)
        {
            _logger.LogInformation("GetWorkById request has been recieved.");

            var work = await _workService.GetWorkByIdAsync(workId);
            var response = new GetWorkResponse
            {
                Work = work.ToDto()
            };

            _logger.LogInformation("GetWorkById succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<AddWorkResponse>> AddWork(AddWorkRequest request)
        {
            _logger.LogInformation("AddWork request has been recieved.");

            await _workService.RegisterNewWorkAsync(request.ToWorktEntity());

            var response = new AddWorkResponse
            {
                Id = request.ToWorktEntity().Id,
            };

            _logger.LogInformation("AddWork succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpPut("{workId}")]
        public async Task<ActionResult> UpdateWork(int workId, UpdateWorkRequest request)
        {
            await _workService.UpdateWorkAsync(workId, request.ToWorktEntity());
            return NoContent();
        }

        [HttpDelete("{workId}")]
        public async Task<ActionResult> DeleteWork(int workId)
        {
            await _workService.RemoveWorkAsync(workId);
            return NoContent();
        }
    }
}
