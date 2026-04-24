using Microsoft.AspNetCore.Mvc;

namespace demo.Controllers
{
    [ApiController]
    [Route ("api/[controller]")]
    public class CollegeController : ControllerBase
    {

        private readonly ILogger<CollegeController> _logger;

        public CollegeController(ILogger<CollegeController> logger)
        {
            _logger = logger;
        }
        [HttpGet("info")]
        public string GetCollegeInfo()
        {
            _logger.LogInformation("GetCollegeIfo method called");
            return "Welcome to the College Information System!";
        }

        [HttpGet("log")]
        public string GetLoggerMessages()
        {
            _logger.LogTrace("Log message from trace level");
            _logger.LogDebug("Log message from debug level");
            _logger.LogInformation("Log message from information level");
            _logger.LogError("Log message from error level");
            _logger.LogCritical("Log message from critical level");
            return "Log messages have been generated. Check the logs for details.";


        }
    }


}
