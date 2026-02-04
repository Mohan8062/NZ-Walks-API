using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
    public class WalksRepository : IWalksRepository
    {
        private readonly NZWalksDBContext _dbContext;
        public WalksRepository(NZWalksDBContext dbcontext)
        {
            _dbContext = dbcontext;
        }

        public async Task<Walks> createAsync(Walks walks)
        {
            await _dbContext.Walks.AddAsync(walks);
            await _dbContext.SaveChangesAsync();

            return walks;
        }

        public async Task<Walks?> DeleteAsync(Guid id)
        {
            var walkdomain = await _dbContext.Walks.FindAsync(id);

            if (walkdomain == null)
            {
                return null;
            }

            _dbContext.Walks.Remove(walkdomain);
            await _dbContext.SaveChangesAsync();

            return walkdomain;

        }           

        public async Task<List<Walks>> GetAllAsync(string? filterOn = null, string? filterQuery = null ,
            string? sortby = null , bool isAscending = true , int PageNo = 1, int PageSize = 1000)
        {
            var walks = _dbContext.Walks.Include("Difficulty").Include("Regions").AsQueryable();

            //Filtering...
            if(string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name" , StringComparison.OrdinalIgnoreCase))
                {
                    walks = walks.Where(x => x.Name.Contains(filterQuery));
                }
            }

            //Sorting...
            if(string.IsNullOrWhiteSpace(sortby) == false)
            {
                if(sortby.Equals("Name" , StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
                else if(sortby.Equals("LengthInKm" , StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.LengthInKm) : walks.OrderByDescending(x => x.LengthInKm);
                }
            }

            //Pagination...
            var skipresult = (PageNo - 1) * PageSize;

            return await walks.Skip(skipresult).Take(PageSize).ToListAsync();

            //return await _dbContext.Walks.Include("Difficulty").Include("Regions").ToListAsync();
        }

        public async Task<Walks?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Walks.Include("Difficulty").Include("Regions").FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Walks?> UpdateAsync(Guid id, Walks walks)
        {
            var walkdomain = await _dbContext.Walks.FindAsync(id);

            if(walkdomain == null)
            {
                return null;
            }

            walkdomain.Name = walks.Name;
            walkdomain.Description = walks.Description;
            walkdomain.LengthInKm = walks.LengthInKm;
            walkdomain.WalkImageUrl = walks.WalkImageUrl;
            walkdomain.DifficultyId = walks.DifficultyId;
            walkdomain.RegionsId = walks.RegionsId;

            await _dbContext.SaveChangesAsync();

            return walkdomain;
        }
    }
}
