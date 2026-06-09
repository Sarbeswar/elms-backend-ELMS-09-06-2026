using ELMS.Domain.Common;
using ELMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Domain.Entities
{
    public class LeaveRequest: BaseEntity
    {
        public string RequestNumber { get; set; }
        = string.Empty;

        public Guid UserId { get; set; }

        public Guid LeaveTypeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal TotalDays { get; set; }

        public string Reason { get; set; }
            = string.Empty;

        public LeaveRequestStatus Status { get; set; }

        public string? ManagerComments { get; set; }

        public Guid? ApprovedBy { get; set; }

        public DateTime? ApprovedOn { get; set; }

        public User User { get; set; }

        public LeaveType LeaveType { get; set; }

        public ICollection<Attachment> Attachments { get; set; }
            = new List<Attachment>();
    }
}
