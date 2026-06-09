using ELMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ELMS.Application.Interfaces.Interfaces
{
    /// <summary>
    /// ILeaveTypeRepository used to define a leave Type.
    /// </summary>
    public interface ILeaveTypeRepository
    {
        Task<LeaveType> AddAsync(LeaveType leaveType);

        Task<List<LeaveType>> GetAllAsync();

        Task<LeaveType?> GetByIdAsync(Guid id);
    }
}
