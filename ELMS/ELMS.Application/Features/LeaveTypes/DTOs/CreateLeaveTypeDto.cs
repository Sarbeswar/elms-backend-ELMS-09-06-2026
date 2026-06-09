using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveTypes.DTOs
{
    public class CreateLeaveTypeDto
    {
        /// <summary>
        /// DTO used to create a new leave type in the system.
        /// </summary>

        public string? Name { get; set; }

        public string? Code { get; set; }

        public int MaxDaysPerYear { get; set; }

        public bool CarryForwardAllowed { get; set; }

        public string? Description { get; set; }
    }
}
