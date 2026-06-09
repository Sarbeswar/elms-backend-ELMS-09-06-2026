using ELMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Application.Interfaces.Repositories
{
    public  interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        //Task<User?> GetByEmailAsync(string email);

        //Task<List<User>> GetAllAsync();

        //Task<User> AddAsync(User user);

        //Task UpdateAsync(User user);

        //Task DeleteAsync(User user);

        //Task<bool> ExistsByEmailAsync(string email);
    }
}
