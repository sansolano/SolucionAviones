using Aviones.API.Models;

namespace Aviones.API.Repositories
{
    public interface IAvionRepository
    {
        Task<List<Avion>> GetAll();
        Task<Avion?> GetById(int id);
        Task<Avion> Create(Avion avion);
        Task Update(Avion avion);
        Task<List<Avion>> GetActivos();
        Task<List<Avion>> GetInactivos();
        Task Inactivar(int id);
        Task Activar(int id);
    }
}
