using NZWalks.API.Models.Domains;
using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Repositories
{
    public interface IUserRepository
    {

        Task<Users?> Emailvalidation(string email);

        Task<Users> Register(Users users);

       

    }
}
