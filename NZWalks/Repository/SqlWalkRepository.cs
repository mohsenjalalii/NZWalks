using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.Data;
using NZWalks.Models.Domain;

namespace NZWalks.Repository;

public class SqlWalkRepository(NZWalksDbContext dbContext) : IWalkRepository
{
    private readonly NZWalksDbContext _db = dbContext;

    public async Task<IEnumerable<Walk>> GetAllAsync(
        string? filterOn,
        string? filterQuery,
        string? sortBy,
        bool isAscending,
        int pageNumber,
        int pageSize
    )
    {
        var walks = _db.Walk.Include("Difficulty").Include("Region").AsQueryable();

        if (
            string.IsNullOrWhiteSpace(filterOn) == false
            && string.IsNullOrWhiteSpace(filterQuery) == false
        )
        {
            if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
            {
                walks = walks.Where(w => w.Name.Contains(filterQuery));
            }
        }

        if (string.IsNullOrWhiteSpace(sortBy) == false)
        {
            if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
            {
                walks = isAscending
                    ? walks.OrderBy(w => w.Name)
                    : walks.OrderByDescending(w => w.Name);
            }
            else if (sortBy.Equals("lengthInKm", StringComparison.OrdinalIgnoreCase))
            {
                walks = isAscending
                    ? walks.OrderBy(w => w.LengthInKm)
                    : walks.OrderByDescending(w => w.LengthInKm);
            }
        }

        int skipResult = (pageNumber - 1) * pageSize;

        return await walks.Skip(skipResult).Take(pageSize).ToListAsync();
    }

    public async Task<Walk?> GetById(Guid id)
    {
        return await _db
            .Walk.Include("Difficulty")
            .Include("Region")
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Walk> CreateAsync(Walk walk)
    {
        await _db.Walk.AddAsync(walk);
        await _db.SaveChangesAsync();

        return walk;
    }

    public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
    {
        Walk existWalk = await _db.Walk.FirstOrDefaultAsync(w => w.Id == id);

        if (existWalk == null)
            return null;

        existWalk.Name = walk.Name;
        existWalk.Description = walk.Description;
        existWalk.LengthInKm = walk.LengthInKm;
        existWalk.WalkImageUrl = walk.WalkImageUrl;
        existWalk.DifficultyId = walk.DifficultyId;
        existWalk.RegionId = walk.RegionId;
        await _db.SaveChangesAsync();

        return existWalk;
    }

    public async Task<Walk> Delete(Guid id)
    {
        Walk existWalk = await _db.Walk.FirstOrDefaultAsync(w => w.Id == id);

        if (existWalk == null)
            return null;

        _db.Walk.Remove(existWalk);
        await _db.SaveChangesAsync();
        return existWalk;
    }
}
