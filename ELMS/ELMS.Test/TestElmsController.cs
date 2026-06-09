using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELMS.Test
{
    public  class TestElmsController
    {
        [Authorize]
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("JWT Token Working Successfully");
        }
    }
}
