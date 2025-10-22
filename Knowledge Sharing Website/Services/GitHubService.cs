using System.Net.Http;
using System.Threading.Tasks;
using Knowledge_Sharing_Website.Models.DTO;
using Newtonsoft.Json;

namespace Knowledge_Sharing_Website.Services
{
    public class GitHubService
    {
        private readonly HttpClient _httpClient;

        public GitHubService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.TryParseAdd("MyApp");
        }

        public async Task<List<GitHubRepositoryDTO>> GetGitHubReposAsync(string githubUsername)
        {
            var apiUrl = $"https://api.github.com/users/{githubUsername}/repos";
            var reponse = await _httpClient.GetAsync(apiUrl);

            var json = await reponse.Content.ReadAsStringAsync();
            var repo = JsonConvert.DeserializeObject<List<GitHubRepositoryDTO>>(json);

            return repo ?? new List<GitHubRepositoryDTO>();
        }
    }
}
