using API.Data;

namespace API.Models
{
    /// <summary>
    /// Represents the global data.
    /// </summary>
    public class Global
    {
        /// <summary>
        /// The database context available to the dynamically executed code.
        /// </summary>
        public AppDbContext Db                 { get; set; }

        /// <summary>
        /// The form values submitted by the user, available to the dynamic controller.
        /// </summary>
        public Dictionary<string, string> Form { get; set; }
    }
}
