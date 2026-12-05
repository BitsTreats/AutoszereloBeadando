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
    public class JobController : ControllerBase
    {
        private readonly ILogger<JobController> _logger;
        private readonly IJobSevice _jobService;
        private readonly IClientService _clientService;

        public JobController(ILogger<JobController> logger, IJobSevice jobService, IClientService clientService)
        {
            _logger = logger;
            _clientService = clientService;
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<ActionResult<GetJobsResponse>> GetJobsList()
        {
            _logger.LogInformation("GetOngoingJobList request has been recieved.");
            var jobList = await _jobService.GetJobsAsync();
            var response = new GetJobsResponse
            {
                Jobs = jobList.ToDto()
            };

            _logger.LogInformation("GetOngoingJobList succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpGet("{jobId}")]
        public async Task<ActionResult<GetJobResponse>> GetJobById(Guid jobId)
        {
            _logger.LogInformation("GetJobById request has been recieved.");

            var job = await _jobService.GetJobByIdAsync(jobId);
            var response = new GetJobResponse
            {
                Job = job.ToDto()
            };

            _logger.LogInformation("GetJobById succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<AddJobResponse>> AddJob(AddJobRequest request)
        {
            _logger.LogInformation("AddJob request has been recieved.");

            await _jobService.RegisterNewJobAsync(request.ToJobtEntity());

            var response = new AddJobResponse
            {
                Id = request.ToJobtEntity().Id,
            };

            _logger.LogInformation("AddJob succeeded with response {@Response}", response);

            return Ok(response);
        }

        [HttpPut("{jobId}")]
        public async Task<ActionResult> UpdateJob(Guid jobId, UpdateJobRequest request)
        {
            await _jobService.UpdateJobAsync(jobId, request.ToJobtEntity());
            return NoContent();
        }

        [HttpDelete("{jobId}")]
        public async Task<ActionResult> DeleteJob(Guid jobId)
        {
            await _jobService.RemoveJobAsync(jobId);
            return NoContent();
        }
    }
}
