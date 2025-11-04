namespace API.Models
{
    /// <summary>
    /// Domain model to hold the dynamic page data.
    /// </summary>
    public class DynamicPage
    {
        /// <summary>
        /// PK
        /// </summary>
        public int Id                { get; set; }

        /// <summary>
        /// The URL-friendly identifier (slug) used to access the page.
        /// </summary>
        public string Slug           { get; set; }

        /// <summary>
        /// The raw HTML or Razor markup code for rendering the page.
        /// </summary>
        public string HtmlCode       { get; set; }

        /// <summary>
        /// The C# controller logic used to process backend behavior for the page.
        /// </summary>
        public string ControllerCode { get; set; }

        /// <summary>
        /// The date and time when the dynamic page was created.
        /// </summary>
        public DateTime CreatedAt    { get; set; } = DateTime.UtcNow;
    }
}
