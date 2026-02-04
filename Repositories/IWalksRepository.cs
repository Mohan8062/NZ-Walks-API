using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
    public interface IWalksRepository
    {
        Task<Walks> createAsync(Walks walks);

        Task<List<Walks>> GetAllAsync(string? filterOn = null , string? filterQuery = null ,
            string ? sortby = null , bool isAscending = true , int PageNo = 1 , int PageSize = 1000);

        Task<Walks?> GetByIdAsync(Guid id);

        Task<Walks?> UpdateAsync(Guid id , Walks walks);

        Task<Walks?> DeleteAsync(Guid id);


    }
}
