using BirdApiIhttpClientFactory.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace BirdApiIhttpClientFactory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BirdController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public BirdController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetBirdsAsync()
        {
            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
            var response = await client.GetAsync("/api/v1/birds");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }

            string json = await response.Content.ReadAsStringAsync();
            return Ok(json);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBirdByIdAsync(int id)
        {
            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
            var response = await client.GetAsync($"/api/v1/birds/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }

            string json = await response.Content.ReadAsStringAsync();
            return Ok(json);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBirdAsync(BirdCreateRequest request)
        {
            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
            string jsonCreateRequest = JsonSerializer.Serialize(request);
            StringContent createContent = new StringContent(jsonCreateRequest, Encoding.UTF8, Application.Json);
            var response = await client.PostAsync("/api/v1/birds", createContent);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }

            string json = await response.Content.ReadAsStringAsync();
            return Ok(json);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchBirdAsync(int id, BirdCreateRequest request)
        {
            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
            string jsonUpdateRequest = JsonSerializer.Serialize(request);
            StringContent updateContent = new StringContent(jsonUpdateRequest, Encoding.UTF8, Application.Json);
            var response = await client.PatchAsync($"/api/v1/birds/{id}", updateContent);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }

            string json = await response.Content.ReadAsStringAsync();
            return Ok(json);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBirdAsync(int id)
        {
            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
            var response = await client.DeleteAsync($"/api/v1/birds/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode);
            }

            string json = await response.Content.ReadAsStringAsync();
            return Ok(json);
        }
    }
}
