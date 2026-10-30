using System.Text.Json;
using WebAPI.Models;

namespace WebAPI.Data;

// Stockage local provisoire, indépendant de la future couche EF Core.
public sealed class InstallationStore(IConfiguration configuration)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _path = configuration["InstallationStorage:Path"]
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NREPortal", "installations.json");

    public async Task<IReadOnlyList<Installation>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Installation> AddAsync(Installation installation, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var installations = await ReadAsync(cancellationToken);
            installations.Add(installation);

            var directory = Path.GetDirectoryName(Path.GetFullPath(_path))!;
            Directory.CreateDirectory(directory);
            var temporaryPath = Path.Combine(directory, $"installations-{Guid.NewGuid():N}.tmp");
            try
            {
                await using (var stream = File.Create(temporaryPath))
                {
                    await JsonSerializer.SerializeAsync(stream, installations, cancellationToken: cancellationToken);
                }

                File.Move(temporaryPath, _path, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
            }

            return installation;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Installation>> ReadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_path)) return [];

        await using var stream = File.OpenRead(_path);
        return await JsonSerializer.DeserializeAsync<List<Installation>>(stream, cancellationToken: cancellationToken)
            ?? [];
    }
}
