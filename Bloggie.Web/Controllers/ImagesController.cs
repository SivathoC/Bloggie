using Bloggie.Web.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Bloggie.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imangeRepository;

        public ImagesController(IImageRepository imangeRepository)
        {
            this.imangeRepository = imangeRepository;
        }
        [HttpPost]
        public async Task<IActionResult> UploadAsync(IFormFile file) { 
            //Call a repository
            var imageURL = await imangeRepository.UploadAsync(file);

            if (imageURL == null) {
                return Problem("Something went wrong!", null, (int)HttpStatusCode.InternalServerError);
            }
            return new JsonResult(new { link = imageURL });
        }
    }
}
