namespace Elroy.Domain.Interfaces;

using Elroy.Domain.Entities;

public interface INameRepository
{
    Task<NameEntity?> LoadAsync(NameId id, CancellationToken cancellationToken = default);
    Task SaveAsync(NameEntity name, CancellationToken cancellationToken = default);
}
