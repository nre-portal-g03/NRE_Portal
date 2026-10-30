using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

public sealed class InstallationStore(NreDbContext db)
{
    public async Task<IReadOnlyList<Installation>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Installations.AsNoTracking()
            .Include(installation => installation.EnergyType)
            .OrderBy(installation => installation.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Installation> AddAsync(Installation installation, CancellationToken cancellationToken = default)
    {
        db.Installations.Add(installation);
        await db.SaveChangesAsync(cancellationToken);
        return installation;
    }
}
