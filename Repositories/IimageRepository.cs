using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
    public interface IimageRepository
    {
        Task<Images> UploadImage(Images images);
    }
}
