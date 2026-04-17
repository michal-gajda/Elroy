namespace Elroy.Infrastructure;

using System.Reflection;
using Elroy.Domain.Entities;
using Elroy.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });

        services.AddSingleton<INameRepository, NameRepository>();
    }
}

internal sealed class NameRepository : INameRepository
{
    private readonly Dictionary<NameId, NameEntity> names = new();

    public NameRepository()
    {
        var id = new NameId(Guid.Empty);
        var entity = new NameEntity(id, "John");
        names[id] = entity;
    }

    public async Task<NameEntity?> LoadAsync(NameId id, CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(names.GetValueOrDefault(id));
    }

    public async Task SaveAsync(NameEntity name, CancellationToken cancellationToken = default)
    {
        names[name.Id] = name;
    }
}
