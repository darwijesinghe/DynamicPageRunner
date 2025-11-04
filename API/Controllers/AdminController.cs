using API.Data;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        // Services
        private readonly AppDbContext    _db;
        private readonly RazorRenderer   _renderer;
        private readonly DynamicCompiler _compiler;

        public AdminController(AppDbContext db, RazorRenderer renderer, DynamicCompiler compiler)
        {
            _db       = db;
            _renderer = renderer;
            _compiler = compiler;
        }

        /// <summary>
        /// Retrieves and returns a dynamic page by its slug.
        /// </summary>
        /// <param name="slug">The unique identifier (slug) of the dynamic page.</param>
        [HttpGet("get-page")]
        public async Task<IActionResult> GetPage(string slug)
        {
            try
            {
                var page = await _db.DynamicPages.FirstOrDefaultAsync(p => p.Slug == slug);
                if (page == null) return NotFound();
                return Ok(page);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Previews the result.
        /// </summary>
        /// <param name="page">The type of <see cref="DynamicPage"/> containing the page data.</param>
        [HttpPost("preview")]
        public async Task<IActionResult> PreviewPage([FromBody] DynamicPage page)
        {
            try
            {
                var model = await _compiler.ExecuteAsync(page.ControllerCode, "Get", _db);
                var html = await _renderer.RenderAsync(page.HtmlCode, model);

                return Content(html, "text/html");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Saves the dynamic page and backend code to the db.
        /// </summary>
        /// <param name="page">The type of <see cref="DynamicPage"/> containing the page data.</param>
        [HttpPost("save-page")]
        public async Task<IActionResult> SavePage([FromBody] DynamicPage page)
        {
            try
            {
                var existing = await _db.DynamicPages.FirstOrDefaultAsync(p => p.Slug == page.Slug);
                if (existing != null)
                {
                    existing.HtmlCode = page.HtmlCode;
                    existing.ControllerCode = page.ControllerCode;
                }
                else
                {
                    _db.DynamicPages.Add(page);
                }

                await _db.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
