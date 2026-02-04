using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly NZWalksDBContext _DBContext;

        public UserRepository(NZWalksDBContext nZWalksDBContext)
        {
            _DBContext = nZWalksDBContext;
        }

        public async Task<Users> Register(Users users)
        {
            await _DBContext.Users.AddAsync(users);
            await _DBContext.SaveChangesAsync();
            return users;
        }

        public async Task<Users?> Emailvalidation(string email)
        {
            return await _DBContext.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

  
    }
}
