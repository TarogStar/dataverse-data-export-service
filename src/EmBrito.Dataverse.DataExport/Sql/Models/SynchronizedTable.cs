using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmBrito.Dataverse.DataExport.Sql.Models
{

    [Table("_SynchronizedTables")]
    public class SynchronizedTable
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string LogicalName { get; set; } = string.Empty;

        public bool Enabled { get; set; }

        [MaxLength(150)]
        public string? DataToken { get; set; }

        public string? TableSchema { get; set; }

        /// <summary>
        /// Optional savedquery (system view) ID. When set, only columns present in the
        /// view's FetchXML are synced to SQL, reducing storage and transfer overhead.
        /// </summary>
        public Guid? ViewId { get; set; }

        public List<SynchronizationLog> Logs { get; set; } = new List<SynchronizationLog>();
    }
}
