
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        //private IMyLogger _myLogger;

        //public DemoController(IMyLogger myLogger)
        //{
        //    _myLogger = myLogger;
        //}

        [HttpGet]
        public ActionResult Index()
        {
            //_myLogger.Log("Index method started");
            return Ok();
        }
    }
}

