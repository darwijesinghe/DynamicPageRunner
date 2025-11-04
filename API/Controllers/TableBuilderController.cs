using API.Data;
using API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    public class TableBuilderController : ControllerBase
    {
        // Services
        private readonly AppDbContext _db;

        public TableBuilderController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Loads an existing table data from the database.
        /// </summary>
        /// <param name="tableName">The table name that needs to load.</param>
        [HttpGet("get-table/{tableName}")]
        public async Task<IActionResult> GetTableSchema(string tableName)
        {
            try
            {
                // gets the meta data
                var result = await this.TableDefinition(tableName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        /// <summary>
        /// Creates a new table in the database.
        /// </summary>
        /// <param name="def">The table data that needs to create the table.</param>
        [HttpPost("create-table")]
        public async Task<IActionResult> CreateTable([FromBody] TableDefinition def)
        {
            // holds temp data
            var columnsSql = new List<string>();
            
            // config the PK, datatypes, required, and nullable
            foreach (var col in def.Columns)
            {
                var line = $"{col.Name} {col.Type}";

                if (col.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                {
                    // auto-increment primary key
                    line = $"{col.Name} INT IDENTITY(1,1) PRIMARY KEY";
                }
                else
                {
                    if (col.IsRequired) line += " NOT NULL";
                    else line += " NULL";

                    if (col.IsPrimaryKey) line += " PRIMARY KEY";
                }

                columnsSql.Add(line);
            }

            // handles the FKs
            foreach (var col in def.Columns.Where(c => !string.IsNullOrEmpty(c.ForeignKeyTable)))
                columnsSql.Add($"FOREIGN KEY ({col.Name}) REFERENCES {col.ForeignKeyTable}({col.ForeignKeyColumn})");

            // prepares the script
            var sql = $"CREATE TABLE {def.TableName} (\n  {string.Join(",\n  ", columnsSql)}\n);";

            try
            {
                await _db.Database.ExecuteSqlRawAsync(sql);
                return Ok(new { Message = "Table created.", Sql = sql });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message, Sql = sql });
            }
        }

        /// <summary>
        /// Alters an existing table in the database.
        /// </summary>
        /// <param name="newDef">New meta data of the table.</param>
        [HttpPost("alter-table")]
        public async Task<IActionResult> AlterTable([FromBody] TableDefinition newDef)
        {
            // new table name
            var tableName = newDef.TableName;

            // loads existing columns
            var existing  = await this.TableDefinition(tableName);

            // holds the table altering data
            var sqls      = new List<string>();

            // adds new columns
            foreach (var col in newDef.Columns)
                if (!existing.Columns.Any(e => e.Name == col.Name))
                {
                    var line = $"{col.Name} {col.Type}";
                    if (col.IsRequired) line += " NOT NULL"; else line += " NULL";
                    sqls.Add($"ALTER TABLE {tableName} ADD {line};");
                }

            // change the datatypes
            foreach (var newCol in newDef.Columns)
            {
                // finds the new type changed column
                var oldCol = existing.Columns.FirstOrDefault(e => e.Name == newCol.Name);
                if (oldCol is null) continue;

                // is type changed or nullability changed?
                var typeChanged        = !string.Equals(oldCol.Type, newCol.Type, StringComparison.OrdinalIgnoreCase);
                var nullabilityChanged = oldCol.IsRequired != newCol.IsRequired;

                // build the alter statement
                if (typeChanged || nullabilityChanged)
                {
                    var newType  = newCol.Type;
                    var nullText = newCol.IsRequired ? "NOT NULL" : "NULL";

                    sqls.Add($"ALTER TABLE {tableName} ALTER COLUMN {newCol.Name} {newType} {nullText};");
                }
            }

            // drops removed columns
            foreach (var col in existing.Columns)
                if (!newDef.Columns.Any(n => n.Name == col.Name) && col.Name.ToLower() != "id")
                    sqls.Add($"ALTER TABLE {tableName} DROP COLUMN {col.Name};");

            try
            {
                foreach (var sql in sqls)
                    await _db.Database.ExecuteSqlRawAsync(sql);

                return Ok(new { Message = "Table updated.", Sql = sqls });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message, Sql = sqls });
            }
        }

        /// <summary>
        /// Access the table schema details.
        /// </summary>
        /// <param name="tableName">The table name that needs to get the schema details.</param>
        /// <returns>
        /// A type of <see cref="TableDefinition"/> object.
        /// </returns>
        private async Task<TableDefinition> TableDefinition(string tableName)
        {
            // holds the temp data
            var result      = new List<ColumnDefinition>();

            // opens the connection and creates a command to the db
            var conn = _db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync();

            using var cmd       = conn.CreateCommand();

            // command text
            cmd.CommandText     = this.MetaDataQuery;

            // params
            var param           = cmd.CreateParameter();
            param.ParameterName = "@tableName";
            param.Value         = tableName;
            cmd.Parameters.Add(param);

            // reads the result
            using var reader = await cmd.ExecuteReaderAsync();
            while (reader.Read())
            {
                // access the meta info
                var columnName = reader.GetString(0);
                var dataType   = reader.GetString(1);
                int? maxLength = reader.IsDBNull(2) ? null : reader.GetInt32(2);
                var isNullable = reader.GetString(3) == "YES";

                var refTable   = reader.IsDBNull(5) ? null : reader.GetString(5);
                var refColumn  = reader.IsDBNull(6) ? null : reader.GetString(6);

                if (maxLength != null && dataType == "nvarchar")
                    dataType = $"nvarchar({maxLength})";

                result.Add(new ColumnDefinition
                {
                    Name             = columnName,
                    Type             = dataType,
                    IsRequired       = !isNullable,
                    IsPrimaryKey     = columnName.Equals("Id", StringComparison.OrdinalIgnoreCase),
                    ForeignKeyTable  = refTable,
                    ForeignKeyColumn = refColumn
                });
            }

            return new TableDefinition
            {
                TableName = tableName,
                Columns   = result
            };
        }

        /// <summary>
        /// Select query to get the table meta data.
        /// </summary>
        private string MetaDataQuery => $@"
        SELECT 
            c.COLUMN_NAME,
            c.DATA_TYPE,
            c.CHARACTER_MAXIMUM_LENGTH,
            c.IS_NULLABLE,
            fk.CONSTRAINT_NAME,
            fk.REFERENCED_TABLE_NAME,
            fk.REFERENCED_COLUMN_NAME
        FROM INFORMATION_SCHEMA.COLUMNS c
        LEFT JOIN (
            SELECT 
                kcu.COLUMN_NAME,
                kcu.TABLE_NAME,
                ccu.TABLE_NAME AS REFERENCED_TABLE_NAME,
                ccu.COLUMN_NAME AS REFERENCED_COLUMN_NAME,
                kcu.CONSTRAINT_NAME
            FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu
            JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc
                ON kcu.CONSTRAINT_NAME = rc.CONSTRAINT_NAME
            JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE ccu
                ON ccu.CONSTRAINT_NAME = rc.UNIQUE_CONSTRAINT_NAME
        ) fk
        ON c.TABLE_NAME = fk.TABLE_NAME AND c.COLUMN_NAME = fk.COLUMN_NAME
        WHERE c.TABLE_NAME = @tableName
        ";
    }
}
