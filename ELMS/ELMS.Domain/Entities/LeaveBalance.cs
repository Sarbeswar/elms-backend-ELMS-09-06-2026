using ELMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Domain.Entities
{
    public class LeaveBalance:BaseEntity
    {
        public Guid UserId { get; set; }

        public Guid LeaveTypeId { get; set; }

        public int Year { get; set; }

        public decimal AllocatedDays { get; set; }

        public decimal UsedDays { get; set; }

        public decimal RemainingDays { get; set; }

        public User User { get; set; }

        public LeaveType leaveType { get; set; }
    }
}
