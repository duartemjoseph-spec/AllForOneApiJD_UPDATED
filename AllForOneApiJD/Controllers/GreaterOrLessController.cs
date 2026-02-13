using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AllForOneApiJD.Services;
using Microsoft.AspNetCore.Mvc;

namespace AllForOneApiJD.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GreaterOrLessController : ControllerBase
    {
        private readonly GreaterOrLessService _service;

        public GreaterOrLessController(GreaterOrLessService service)
        {
            _service = service;
        }

        [HttpGet("Compare/{num1}/{num2}")]
        public string Compare(int num1, int num2)
        {
            return _service.Compare(num1, num2);
        }
    }
}
