namespace API.Models
{
    /// <summary>
    /// Represents the table column's data.
    /// </summary>
    public class ColumnDefinition
    {
        /// <summary>
        /// The column name.
        /// </summary>
        public string Name              { get; set; }

        /// <summary>
        /// SQL type like int, nvarchar(100).
        /// </summary>
        public string Type              { get; set; }

        /// <summary>
        /// Indicates the column is either a primary key.
        /// </summary>
        public bool IsPrimaryKey        { get; set; }

        /// <summary>
        /// Indicates the column is either a required.
        /// </summary>
        public bool IsRequired          { get; set; }

        /// <summary>
        /// The FK table name.
        /// </summary>
        public string? ForeignKeyTable  { get; set; }

        /// <summary>
        /// The FK referencing column.
        /// </summary>
        public string? ForeignKeyColumn { get; set; }
    }
}
