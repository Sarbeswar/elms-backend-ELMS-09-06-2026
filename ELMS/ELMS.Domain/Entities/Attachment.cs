using ELMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Domain.Entities
{
    public class Attachment:BaseEntity
    {
        public Guid LeaveRequestId { get; set; }

        public string FileName { get; set; }
            = string.Empty;

        public string OriginalFileName { get; set; }
            = string.Empty;

        public long FileSize { get; set; }

        public string ContentType { get; set; }
            = string.Empty;

        public string FilePath { get; set; }
            = string.Empty;

        public LeaveRequest LeaveRequest { get; set; }
    }
}
