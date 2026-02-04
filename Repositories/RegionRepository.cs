using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
    public class RegionRepository : IRegionRepository
    {
        private readonly NZWalksDBContext _dbContext; //DI for dbcontext to handle db logic
        public RegionRepository(NZWalksDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Regions> CreateAsync(Regions regions)
        {
            await _dbContext.Regions.AddAsync(regions);
            await _dbContext.SaveChangesAsync();
            return regions;
        }

        public async Task<Regions?> DeleteAsync(Guid id)
        {
            var domainregionmodel = await _dbContext.Regions.FindAsync(id);

            if (domainregionmodel == null)
            {
                return null;
            }

            _dbContext.Regions.Remove(domainregionmodel);
            await _dbContext.SaveChangesAsync();

            return domainregionmodel;

        }

        //This method will do the same operation
        //var result = await _context.Regions.ToListAsync();
        //instead of this we are creating this method that secure our code...
        public async Task<List<Regions>> GetallAsync(string? filteron = null, string? filterquery = null ,
            string? sortby = null , bool IsAscending = true , int PageNo = 1 , int PageSize = 1000) 
        {
            var domainregion = _dbContext.Regions.AsQueryable();

            //Filtering

            if(string.IsNullOrWhiteSpace(filteron) == false && string.IsNullOrWhiteSpace(filterquery) == false)
            {
                if(filteron.Equals("Name" , StringComparison.OrdinalIgnoreCase))
                {
                    domainregion = domainregion.Where(x => x.Name.Contains(filterquery));
                }
                   
            }

            //Sorting 
            if(string.IsNullOrWhiteSpace(sortby) == false)
            {
                if(sortby.Equals("Name" , StringComparison.OrdinalIgnoreCase))
                {
                    domainregion = IsAscending ? domainregion.OrderBy(x => x.Name) : domainregion.OrderByDescending(x => x.Name);
                }else if(sortby.Equals("Code" , StringComparison.OrdinalIgnoreCase) == false)
                {
                    domainregion = IsAscending ? domainregion.OrderBy(x => x.Code) : domainregion.OrderByDescending(x => x.Code);

                }
            }

            //Pagination
            var skipresult = (PageNo - 1) * PageSize;

            return await domainregion.Skip(skipresult).Take(PageSize).ToListAsync();
        }

        public async Task<Regions?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Regions.FindAsync(id);
        }

        public async Task<Regions?> UpdateAsync(Guid id, Regions regions)
        {
            //find the id in db
            var domainregionmodel = await _dbContext.Regions.FindAsync(id);

            if (domainregionmodel == null)
            {
                return null;
            }

            //if exist change the domainmodel with the new value
            domainregionmodel.Code = regions.Code;
            domainregionmodel.Name = regions.Name;
            domainregionmodel.RegionImageUrl = regions.RegionImageUrl;

            await _dbContext.SaveChangesAsync();

            return domainregionmodel;
        }
    }
}
