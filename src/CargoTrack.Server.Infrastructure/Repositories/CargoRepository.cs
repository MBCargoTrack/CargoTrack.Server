using CargoTrack.Server.Domain.Cargos;
using CargoTrack.Server.Infrastructure.Context;
using GenericRepository;

namespace CargoTrack.Server.Infrastructure.Repositories
{
    internal sealed class CargoRepository : Repository<Cargo, ApplicationDbContext>,ICargoRepository
    {
        public CargoRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
