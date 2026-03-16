using HSServer.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace HSServer.Controllers
{
    public class UserMonthReportColumn
    {
        public int Column_ID { get; set; }
        public string NAME { get; set; }
        public int GroupColumn { get; set; }
        public int CanEdit { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class UpdateBudgetRequest
    {
        public int UserId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal NewBudget { get; set; }
    }
    public class CreateColumnRequest
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
    }
    public class CreateReportRequest
    {
        public int UserId { get; set; }      
 
        public int CopyPrivateColumns { get; set; }
    }

    [ApiController]
    [Route("api/monthreport")]
    public class MonthReportController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IMonthReportService _monthReportService;

        public MonthReportController(ILogger<UserController> logger, IMonthReportService monthReportService)
        {
            _logger = logger;
            _monthReportService = monthReportService;
        }

        [HttpGet("getUserMonthReports")]
        public async Task<IActionResult> GetReports([FromQuery] int userId)
        {
            if (userId < 1) return BadRequest();

            var reports = await _monthReportService.GetReports(userId);

            if (reports == null) return NoContent();
            return Ok(new { Reports = reports });
        }
        [HttpGet("getUserMonthReportColumns")]
        public async Task<IActionResult> GetUserMonthReportColumns(int userId, int year, int month)
        {
            var result = await _monthReportService.GetUserMonthReportColumns(userId, year, month);

            if(result == null) return NoContent();

            return Ok(new { UserMonthReportColumns = result });
        }
        [HttpGet("getUserMonthReportBudget")]
        public async Task<IActionResult> GetUserMonthReportBudget(int userId, int year, int month)
        {
            var result = await _monthReportService.GetUserMonthReportBudget(userId, year, month);

            return Ok(result);
        }
        [HttpPost("updateUserMonthReportBudget")]
        public async Task<IActionResult> UpdateUserMonthReportBudget([FromBody] UpdateBudgetRequest body)
        {
            var result = await _monthReportService.UpdateUserMonthReportBudget(body.UserId,body.Year,body.Month,body.NewBudget);

            return Ok(result);
        }
        [HttpPost("createColumn")]
        public async Task<IActionResult> CreateColumn([FromBody] CreateColumnRequest body)
        {
            await _monthReportService.CreateColumn(body.UserId, body.Name, body.Year, body.Month);

            return Ok();
        }
        [HttpPost("createReport")]
        public async Task<IActionResult> CreateReport([FromBody] CreateReportRequest body)
        {
            await _monthReportService.CreateMonthReport(body.UserId, body.CopyPrivateColumns);

            return Ok();
        }
    }
}
