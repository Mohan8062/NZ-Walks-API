using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
    public interface IRegionRepository
    {
        //This  interface will have only the DB logic methods declaration and
        //it will be implemented in regionrepository class...
        Task<List<Regions>> GetallAsync(string? filteron = null , string? filterquery = null , 
            string? sortby = null  , bool IsAscending = true , int PageNo = 1 , int PageSize = 1000);

        Task<Regions?> GetByIdAsync(Guid id);

        Task<Regions> CreateAsync(Regions regions);

        Task<Regions?> UpdateAsync(Guid id, Regions regions);

        Task<Regions?> DeleteAsync(Guid id);
    }
}
