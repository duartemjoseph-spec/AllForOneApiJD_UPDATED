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
    public class MadLibController : ControllerBase
    {
        private readonly MadLibService _service;
        public MadLibController(MadLibService service)
        {
            _service = service;
        }
        [HttpGet("Create/{name}/{weirdObject}/{action}/{place}")]
        public string Create(string name, string weirdObject, string action, string place)
        {
            return _service.MadlibChoices(name, weirdObject, action, place);
        }
    }
}