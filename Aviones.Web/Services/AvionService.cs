using System.Text;
using System.Text.Json;
using Aviones.Web.Models;

namespace Aviones.Web.Services
{
    public class AvionService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        public AvionService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("API");

            _options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<AvionViewModel>> GetAll()
        {
            var response = await _httpClient.GetAsync("Aviones");

            if (!response.IsSuccessStatusCode)
                return new List<AvionViewModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<AvionViewModel>>(json, _options)
                   ?? new List<AvionViewModel>();
        }

        public async Task<AvionViewModel?> GetById(int id)
        {
            var response = await _httpClient.GetAsync($"Aviones/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<AvionViewModel>(json, _options);
        }

        public async Task Create(AvionViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await _httpClient.PostAsync("Aviones", content);
        }

        public async Task Update(AvionViewModel model)
        {
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await _httpClient.PutAsync($"Aviones/{model.Id}", content);
        }

        public async Task<List<AvionViewModel>> GetActivos()
        {
            var response = await _httpClient.GetAsync("Aviones/activos");

            if (!response.IsSuccessStatusCode)
                return new List<AvionViewModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<AvionViewModel>>(json, _options)
                   ?? new List<AvionViewModel>();
        }

        public async Task<List<AvionViewModel>> GetInactivos()
        {
            var response = await _httpClient.GetAsync("Aviones/inactivos");

            if (!response.IsSuccessStatusCode)
                return new List<AvionViewModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<AvionViewModel>>(json, _options)
                   ?? new List<AvionViewModel>();
        }

        public async Task Inactivar(int id)
        {
            await _httpClient.PutAsync($"Aviones/inactivar/{id}", null);
        }

        public async Task Activar(int id)
        {
            await _httpClient.PutAsync($"Aviones/activar/{id}", null);
        }
    }
}

