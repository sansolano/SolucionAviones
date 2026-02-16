using System.Text.Json;
using Aviones.API.Models;

namespace Aviones.API.Repositories
{
    public class AvionRepository : IAvionRepository
    {
        private readonly string _filePath;

        public AvionRepository(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.ContentRootPath, "Data", "aviones.json");

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        private async Task<List<Avion>> ReadFile()
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<Avion>>(json)
                   ?? new List<Avion>();
        }

        private async Task WriteFile(List<Avion> aviones)
        {
            var json = JsonSerializer.Serialize(aviones,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<Avion>> GetAll()
        {
            return await ReadFile();
        }

        public async Task<Avion?> GetById(int id)
        {
            var aviones = await ReadFile();
            return aviones.FirstOrDefault(a => a.Id == id);
        }

        public async Task<Avion> Create(Avion avion)
        {
            var aviones = await ReadFile();

            avion.Id = aviones.Count == 0
                ? 1
                : aviones.Max(a => a.Id) + 1;

            aviones.Add(avion);

            await WriteFile(aviones);

            return avion;
        }

        public async Task Update(Avion avion)
        {
            var aviones = await ReadFile();

            var existing = aviones.FirstOrDefault(a => a.Id == avion.Id);

            if (existing == null)
                return;

            existing.Nombre = avion.Nombre;
            existing.Modelo = avion.Modelo;
            existing.Estado = avion.Estado;

            await WriteFile(aviones);
        }

        public async Task<List<Avion>> GetActivos()
        {
            var aviones = await ReadFile();
            return aviones.Where(a => a.Estado == 1).ToList();
        }

        public async Task<List<Avion>> GetInactivos()
        {
            var aviones = await ReadFile();
            return aviones.Where(a => a.Estado == 2).ToList();
        }

        public async Task Inactivar(int id)
        {
            var aviones = await ReadFile();

            var avion = aviones.FirstOrDefault(a => a.Id == id);

            if (avion == null)
                return;

            avion.Estado = 2;

            await WriteFile(aviones);
        }

        public async Task Activar(int id)
        {
            var aviones = await ReadFile();

            var avion = aviones.FirstOrDefault(a => a.Id == id);

            if (avion == null)
                return;

            avion.Estado = 1;

            await WriteFile(aviones);
        }
    }
}
