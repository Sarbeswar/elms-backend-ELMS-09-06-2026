using ELMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Application.Interfaces.Security
{
    public interface IJwtTokenService
    {
        string GetJwtToken(User user);
    }
}
