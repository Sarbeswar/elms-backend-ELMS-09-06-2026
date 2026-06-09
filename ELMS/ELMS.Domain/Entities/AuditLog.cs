using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Domain.Entities
{
    public class AuditLog
    {
        public Guid Id { get; set; }

        public string TableName { get; set; }
            = string.Empty;

        public Guid RecordId { get; set; }

        public string Action { get; set; }
            = string.Empty;

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }

        public Guid? PerformedBy { get; set; }

        public DateTime PerformedOn { get; set; }
    }
}
