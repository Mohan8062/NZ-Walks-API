using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IimageRepository _imageRepository;

        public ImagesController(IimageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        // POST:/api/Images/Upload
        //upload image
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm] RequestImages requestImages) //fromform will help us to get file as a input rather than a json
        {
            ValidUpload(requestImages);

            if (ModelState.IsValid)
            {
                //convert the dto into domain model
                var ImageDomainModel = new Images
                {
                    File = requestImages.File,
                    FileName = requestImages.FileName,
                    FileDescription = requestImages.FileDescription,
                    FileExtention = Path.GetExtension(requestImages.File.FileName),  
                    FileSizeInBytes = requestImages.File.Length,
                };

                ImageDomainModel = await _imageRepository.UploadImage(ImageDomainModel);

                return Ok(ImageDomainModel);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        private void ValidUpload(RequestImages requestImages)
        {
            //checking whether the file is png,jpg or jpeg
            var AllowedExtension = new string[] { ".png", ".jpg", ".jpeg" };

            if (!AllowedExtension.Contains(Path.GetExtension(requestImages.File.FileName)))
            {
                //requestimage is a dto name but the file and filename is not dto property
                //file and filename is from IFormFile interface that come from Microsoft.AspNetCore.Http 
                //hence this file and filename get name of the file from the file upload directly not the one that user give...
                //path.extension will extract the fileextension from the file name ex: "mohan.png" -> ".png"
                ModelState.AddModelError("File", "Unsupported File Extension");  
            }
           
            //File size checking
            if(requestImages.File.Length > 10485760)
            {
                ModelState.AddModelError("File", "File Size is more than 10MB");
            }
        }
    }
}
