using RealState.Data;
using RealState.Models;

namespace RealState.Services
{
    public class PropiedadService
    {
        private readonly PropiedadRepository _repo;

        public PropiedadService(PropiedadRepository repo)
        {
            _repo = repo;
        }

        public List<Propiedad> Listar() => _repo.Listar();
        public Propiedad? ObtenerPorId(int id) => _repo.ObtenerPorId(id);
    }
}
