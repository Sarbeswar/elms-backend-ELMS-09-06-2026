using ELMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Domain.Entities
{
   
        public class User : BaseEntity
        {
            public string EmployeeCode { get; set; } = string.Empty;

            public string FirstName { get; set; } = string.Empty;

            public string LastName { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            public string PasswordHash { get; set; } = string.Empty;

            public string? PhoneNumber { get; set; }

            public DateTime DateOfJoining { get; set; }

            public bool IsActive { get; set; }

            public Guid RoleId { get; set; }

            public Guid? ManagerId { get; set; }

            public Role Role { get; set; }

            public User? Manager { get; set; }

            public ICollection<User> TeamMembers { get; set; }
                = new List<User>();

            public ICollection<LeaveRequest> LeaveRequests { get; set; }
                = new List<LeaveRequest>();

            public ICollection<LeaveBalance> LeaveBalances { get; set; }
                = new List<LeaveBalance>();
        }
}
