using RazorLight;

namespace API.Services
{
    /// <summary>
    /// Provides functionality to render Razor templates dynamically using RazorLight.
    /// </summary>
    public class RazorRenderer
    {
        // RazorLight engine instance
        private readonly RazorLightEngine _engine;

        public RazorRenderer()
        {
            _engine = new RazorLightEngineBuilder().UseMemoryCachingProvider().Build();
        }

        /// <summary>
        /// Renders the specified Razor template using the provided model.
        /// </summary>
        /// <param name="template">The Razor template string to render.</param>
        /// <param name="model">The model object to bind to the template.</param>
        /// <returns>
        /// The result contains the rendered string.
        /// </returns>
        public async Task<string> RenderAsync(string template, object model)
        {
            return await _engine.CompileRenderStringAsync(Guid.NewGuid().ToString(), template, model);
        }
    }
}
