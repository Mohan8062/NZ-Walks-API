using NZWalks.API.Data;
using NZWalks.API.Models.Domains;
using System.Runtime.InteropServices;

namespace NZWalks.API.Repositories
{
    public class imageRepository : IimageRepository
    {

        private readonly NZWalksDBContext _dbContext;
        private readonly IWebHostEnvironment _webHostEnvironment; //Gives server folder paths
        private readonly IHttpContextAccessor _httpContextAccessor;

        public imageRepository(NZWalksDBContext dBContext ,
            IWebHostEnvironment webHostEnvironment , 
            IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dBContext;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

   
        public async Task<Images> UploadImage(Images images)
        {
            //we are following this three steps here to save our image and create its url so that it can be accesed in anywhere
            //step one is creating a local path to store a image
            //step two save the uploaded image by creating a local path and save it
            //step three create a urlfile path and save the file path in the database

            //creating local path..
            var localFilePath = Path.Combine(_webHostEnvironment.ContentRootPath,
                "Images",
                $"{images.FileName}{images.FileExtention}");
            //the output will be like -> C:\Users\mohanraj\NZWalks.API\Images\removebg.png 
            //first it will get the project root path and the second one is image folder where u r going to save our file and finally we are creating a filename with extension
            //path.combine will build this path by combing the above three parts

            //saving the image
            using var stream = new FileStream(localFilePath, FileMode.Create);
            await images.File.CopyToAsync(stream); //Copies uploaded file data into the FileStream

            //creating the image url
            //demo url -> https://localhost:1234/images/image.png

            var urlfilepath = $"{_httpContextAccessor.HttpContext.Request.Scheme}://" +
                $"{_httpContextAccessor.HttpContext.Request.Host}{_httpContextAccessor.HttpContext.Request.PathBase}/" +
                $"Images/{images.FileName}{images.FileExtention}";

            //mapping the urlpath to the domain model
            images.FilePath = urlfilepath;

            await _dbContext.Images.AddAsync(images);
            await _dbContext.SaveChangesAsync();

            return images; 
        }
    }
}
