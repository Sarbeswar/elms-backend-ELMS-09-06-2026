using ELMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Domain.Entities
{
    
    public class Notification:BaseEntity

    {
        public Guid UserId { get; set; }

        public string Title { get; set; }
            = string.Empty;

        public string Message { get; set; }
            = string.Empty;

        public bool IsRead { get; set; }

        public DateTime? ReadOn { get; set; }

        public User User { get; set; }
    }
}
