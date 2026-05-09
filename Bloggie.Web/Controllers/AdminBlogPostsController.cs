using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.ViewModels;
using Bloggie.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bloggie.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminBlogPostsController : Controller
    {
        private readonly ITagRepository tagRepository;
        private readonly IBlogPostRepository blogPostRepository;

        public AdminBlogPostsController(ITagRepository tagRepository, IBlogPostRepository blogPostRepository)
        {
            this.tagRepository = tagRepository;
            this.blogPostRepository = blogPostRepository;
        }
        
        [HttpGet]
        [ActionName("Add")]
        public async Task<IActionResult> Add()
        {
            //Get tags from the repository
            var tags = await tagRepository.GetAllAsync();

            var model = new AddBlogPostRequest
            {
                Tags = tags.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() })
            };
            return View(model);
        }
        public async Task<IActionResult> Add(AddBlogPostRequest addBlogPostRequest)
        {
            //Map view to domail model
            var blogPost = new BlogPost
            {
                Heading = addBlogPostRequest.Heading,
                PageTitle = addBlogPostRequest.PageTitle,
                Content = addBlogPostRequest.Content,
                ShortDescription = addBlogPostRequest.ShortDescription,
                FeaturedImageUrl = addBlogPostRequest.FeaturedImageUrl,
                UrlHandle = addBlogPostRequest.UrlHandle,
                PublishDate = addBlogPostRequest.PublishDate,
                Author = addBlogPostRequest.Author,
                Visible = addBlogPostRequest.Visible,
            };
            var selectedTags = new List<Tag>();
            //Map Tags select tags
            foreach (var selectedTagId in addBlogPostRequest.SelectedTags)
            {
                var selectIdAsGuid = Guid.Parse(selectedTagId);
                var existingTag = await tagRepository.GetAsync(selectIdAsGuid);

                if (existingTag != null)
                {
                    selectedTags.Add(existingTag);
                }
            }
            //Mapping tags back to domain model
            blogPost.Tags = selectedTags;

            await blogPostRepository.AddAsync(blogPost);
            return RedirectToAction("Add");
        }

        [HttpGet]
        [ActionName("List")]
        public async Task<IActionResult> List()
        {
            //Call the repository to get all blog posts
            var blogPosts = await blogPostRepository.GetAllAsync();

            return View(blogPosts);
        }

        [HttpGet]
        [ActionName("Edit")]
        public async Task<IActionResult> Edit(Guid id) {
            //Retreive the resouslt from the repository
            var blogPost = await blogPostRepository.GetAsync(id);
            var tagsDomainModel = await tagRepository.GetAllAsync();

            if (blogPost != null) {
                //Map the domain into the view model
                var editBlogPostRequestModel = new EditBlogPostRequest
                {
                    Id =                id,
                    Heading =           blogPost.Heading,
                    PageTitle =         blogPost.PageTitle,
                    Content =           blogPost.Content,
                    ShortDescription =  blogPost.ShortDescription,
                    FeaturedImageUrl =  blogPost.FeaturedImageUrl,
                    UrlHandle =         blogPost.UrlHandle,
                    PublishDate =       blogPost.PublishDate,
                    Author =            blogPost.Author,
                    Visible =           blogPost.Visible,
                    Tags = tagsDomainModel.Select(x => new SelectListItem { 
                        Text = x.Name,
                        Value = x.Id.ToString()
                    }),
                    SelectedTags =      blogPost.Tags.Select(x => x.Id.ToString()).ToArray()
                };
                // Display Success Notificaiton
                 return View(editBlogPostRequestModel);
            }
            // Display Failure Notificaiton
            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditBlogPostRequest editBlogPostRequest) {
            //Map view model back to domain model
            var blogPostDomainModel = new BlogPost
            {
                Id = editBlogPostRequest.Id,
                Heading = editBlogPostRequest.Heading,
                PageTitle = editBlogPostRequest.PageTitle,
                Content = editBlogPostRequest.Content,
                ShortDescription = editBlogPostRequest.ShortDescription,
                FeaturedImageUrl = editBlogPostRequest.FeaturedImageUrl,
                UrlHandle = editBlogPostRequest.UrlHandle,
                PublishDate = editBlogPostRequest.PublishDate,
                Author = editBlogPostRequest.Author,
                Visible = editBlogPostRequest.Visible
            };
            //Map tags into domain model
            var selectTags = new List<Tag>();
            foreach (var selectedTag in editBlogPostRequest.SelectedTags) {
                if (Guid.TryParse(selectedTag, out var tag)) {
                   var foundTag = await tagRepository.GetAsync(tag);
                    if (foundTag != null) { 
                        selectTags.Add(foundTag);
                    }
                }
            }
            blogPostDomainModel.Tags = selectTags;

            //Submit information to repository to update
            var updatedBlogPost = await blogPostRepository.UpdateAsync(blogPostDomainModel);

            if (updatedBlogPost != null)
            {
                //Display successful notification
                return RedirectToAction("List");
            }

            //Display failure notification
            //Redirect to GET
            return RedirectToAction("Edit", new { id = editBlogPostRequest.Id });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(EditBlogPostRequest editBlogPostRequest) {

            //Talk to repository to delete this blog Post and tags
            var deletedBlogPost = await blogPostRepository.DeleteAsync(editBlogPostRequest.Id);

            if (deletedBlogPost != null) {
                //Show success notification
                return RedirectToAction("List");
            }
            //Show Failure notification
            return View("Edit", new { id = editBlogPostRequest.Id });

        }
    }
}
