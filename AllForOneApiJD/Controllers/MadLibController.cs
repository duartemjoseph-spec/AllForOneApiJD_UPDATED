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
        private readonly MadLibService _MadLibService;
        public MadLibController(MadLibService madLibService)
        {
            _MadLibService = madLibService;
        }
        [HttpGet]
        [Route("Story/{name}/{weirdObject}")]
        public string MadLibStory(string name, string weirdObject, string place, string action)
        {
           return _MadLibService.MadLibChoices(name, weirdObject, place, action);
        }
    }
}