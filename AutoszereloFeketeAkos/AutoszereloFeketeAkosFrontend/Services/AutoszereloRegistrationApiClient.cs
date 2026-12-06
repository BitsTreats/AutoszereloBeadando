using AutoszereloFeketeAkosApi.Contracts;
using System.Net.Http.Json;

namespace AutoszereloFeketeAkosFrontend.Services
{
    public class AutoszereloRegistrationApiClient(HttpClient httpClient)
    {
        public Uri BaseAddress => httpClient.BaseAddress!;

        public async Task<IReadOnlyList<ClientDto>> GetAllClientsAsync()
        {
            var response = await httpClient.GetFromJsonAsync<GetClientsResponse>("Client");
            return response?.Clients ?? throw new InvalidDataException("The API found 0 clients.");
        }

        public async Task<IReadOnlyList<JobDto>> GetOngoingJobListAsync()
        {
            var response = await httpClient.GetFromJsonAsync<GetJobsResponse>("Job");
            return response?.Jobs ?? throw new InvalidDataException("The API found 0 ongoing jobs.");
        }

        public async Task<ClientDto> GetClientById(Guid clientId)
        {
            var response = await httpClient.GetFromJsonAsync<GetClientResponse>($"Client/{clientId}");
            return response?.Client ?? throw new InvalidDataException("The API couldn't find the client.");
        }

        public async Task<JobDto> GetJobById(Guid jobId)
        {
            var response = await httpClient.GetFromJsonAsync<GetJobResponse>($"Job/{jobId}");
            return response?.Job ?? throw new InvalidDataException("The API couldn't find the .");
        }

        public async Task<Guid> AddClientAsync(AddClientRequest request)
        {
            using var response = await httpClient.PostAsJsonAsync("Client", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AddClientResponse>();
            return (result ?? throw new InvalidDataException("The API returned no client response.")).ClientNum;
        }

        public async Task<Guid> AddJobAsync(AddJobRequest request)
        {
            using var response = await httpClient.PostAsJsonAsync("Job", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<AddJobResponse>();
            return (result ?? throw new InvalidDataException("The API returned no job response.")).Id;
        }

        public async Task DeleteClientAsync(Guid clientNum)
        {
            using var response = await httpClient.DeleteAsync($"Client/{clientNum}");
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteJobAsync(Guid jobId)
        {
            using var response = await httpClient.DeleteAsync($"Job/{jobId}");
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateClientAsync(Guid clientNum, UpdateClientRequest request)
        {
            using var response = await httpClient.PutAsJsonAsync($"Client/{clientNum}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateJobAsync(Guid jobId, UpdateJobRequest request)
        {
            using var response = await httpClient.PutAsJsonAsync($"Job/{jobId}", request);
            response.EnsureSuccessStatusCode();
        }
    }
}
