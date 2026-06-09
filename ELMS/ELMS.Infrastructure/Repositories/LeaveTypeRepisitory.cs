using ELMS.Application.Interfaces.Interfaces;
using ELMS.Domain.Entities;
using ELMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Infrastructure.Repositories
{
    public class LeaveTypeRepisitory: ILeaveTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveTypeRepisitory(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveType> AddAsync(
            LeaveType leaveType)
        {
            _context.LeaveTypes.Add(leaveType);

            await _context.SaveChangesAsync();

            return leaveType;
        }

        public async Task<List<LeaveType>> GetAllAsync()
        {
            return await _context.LeaveTypes.ToListAsync();
        }

        public async Task<LeaveType?> GetByIdAsync(Guid id)
        {
            return await _context.LeaveTypes
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
