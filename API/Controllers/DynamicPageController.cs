using API.Data;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("dynamic/page/{slug}")]
    [ApiController]
    public class DynamicPageController : ControllerBase
    {
        // Services
        private readonly AppDbContext    _db;
        private readonly RazorRenderer   _renderer;
        private readonly DynamicCompiler _compiler;

        public DynamicPageController(AppDbContext db, RazorRenderer renderer, DynamicCompiler compiler)
        {
            _db       = db;
            _renderer = renderer;
            _compiler = compiler;
        }

        /// <summary>
        /// Retrieves and returns a dynamic page by its slug.
        /// </summary>
        /// <param name="slug">The unique identifier (slug) of the dynamic page.</param>
        [HttpGet]
        public async Task<IActionResult> Get(string slug)
        {
            try
            {
                // gets the page data
                var page = await _db.DynamicPages.FirstOrDefaultAsync(p => p.Slug == slug);
                if (page == null) return NotFound();

                // execute the Get method
                var model = await _compiler.ExecuteAsync(page.ControllerCode, "Get", _db);

                // renders the page as string
                var html = await _renderer.RenderAsync(page.HtmlCode, model);

                // returns the content
                return Content(html, "text/html");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Handles the form submission for a dynamic page identified by its slug.
        /// </summary>
        /// <param name="slug">The unique identifier (slug) of the dynamic page.</param>
        /// <param name="form">A dictionary containing form field names and their submitted values.</param>
        [HttpPost]
        public async Task<IActionResult> Post(string slug, [FromForm] Dictionary<string, string> form)
        {
            try
            {
                // gets the page data
                var page = await _db.DynamicPages.FirstOrDefaultAsync(p => p.Slug == slug);
                if (page == null) return NotFound();

                // execute the Post method
                var model = await _compiler.ExecuteAsync(page.ControllerCode, "Post", _db, form);

                // renders the page as string
                var html = await _renderer.RenderAsync(page.HtmlCode, model);

                // returns the content
                return Content(html, "text/html");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
