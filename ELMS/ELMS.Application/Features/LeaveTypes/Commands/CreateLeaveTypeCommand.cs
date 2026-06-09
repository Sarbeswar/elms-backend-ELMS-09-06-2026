using ELMS.Application.Features.LeaveTypes.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Application.Features.LeaveTypes.Commands
{
    /// <summary>
    /// CreateLeaveTypeCommand used to define a leave Type.
    /// </summary>
    public class CreateLeaveTypeCommand
    {
        public CreateLeaveTypeDto? LeaveType { get; set; }
    }
}
