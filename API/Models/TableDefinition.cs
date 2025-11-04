namespace API.Models
{
    /// <summary>
    /// Represents the table data.
    /// </summary>
    public class TableDefinition
    {
        /// <summary>
        /// The name of the table.
        /// </summary>
        public string TableName               { get; set; }

        /// <summary>
        /// The table column names and other data.
        /// </summary>
        public List<ColumnDefinition> Columns { get; set; }

        public TableDefinition()
        {
            Columns = new List<ColumnDefinition>();
        }
    }
}
