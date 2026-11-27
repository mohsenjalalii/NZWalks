using NZWalks.Models.Domain;
using NZWalks.Models.DTO;

namespace NZWalks.Repository;

public interface IWalkRepository
{
    Task<IEnumerable<Walk>> GetAllAsync(
        string? filterOn,
        string? filterQuery,
        string? sortBy,
        bool isAscending,
        int pageNumber,
        int pageSize
    );
    Task<Walk?> GetById(Guid id);
    Task<Walk?> CreateAsync(Walk walk);
    Task<Walk?> UpdateAsync(Guid id, Walk walk);
    Task<Walk?> Delete(Guid id);
}
