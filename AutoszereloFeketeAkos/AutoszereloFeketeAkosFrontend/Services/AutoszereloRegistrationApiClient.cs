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
            return response?.Jobs ?? throw new InvalidDataException("The API found 0 ongoing work.");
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
            return (result ?? throw new InvalidDataException("The API returned no work response.")).Id;
        }

        public async Task DeleteClientAsync(Guid clientNum)
        {
            using var response = await httpClient.DeleteAsync($"Clients/{clientNum}");
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteJobAsync(Guid workId)
        {
            using var response = await httpClient.DeleteAsync($"Job/{workId}");
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateClientAsync(Guid clientNum, UpdateClientRequest request)
        {
            using var response = await httpClient.PutAsJsonAsync($"Clients/{clientNum}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateJobAsync(Guid workId, UpdateJobRequest request)
        {
            using var response = await httpClient.PutAsJsonAsync($"Job/{workId}", request);
            response.EnsureSuccessStatusCode();
        }
    }
}
