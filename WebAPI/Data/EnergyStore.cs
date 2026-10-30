using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

public sealed class EnergyStore(NreDbContext db)
{
    public async Task<IReadOnlyList<EnergyType>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.EnergyTypes.AsNoTracking().OrderBy(energy => energy.Name).ToListAsync(cancellationToken);

    public Task<EnergyType?> FindAsync(string id, CancellationToken cancellationToken = default) =>
        db.EnergyTypes.FirstOrDefaultAsync(energy => energy.Id == id.ToLowerInvariant(), cancellationToken);
}
