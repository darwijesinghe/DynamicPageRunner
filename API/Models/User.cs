namespace API.Models
{
    /// <summary>
    /// User domain model that holds the user data.
    /// </summary>
    public class User
    {
        /// <summary>
        /// PK.
        /// </summary>
        public int Id      { get; set; }

        /// <summary>
        /// The name of the user.
        /// </summary>
        public string Name { get; set; }
    }
}
