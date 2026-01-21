using Microsoft.AspNetCore.Mvc;
using Attendance.Api.Models;

namespace Attendance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private static readonly List<AttendanceRecord> _attendanceList = new();
        private static int _id = 1;

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_attendanceList);
        }

        [HttpPost]
        public IActionResult Post(AttendanceRecord attendance)
        {
            attendance.Id = _id++;
            attendance.Date = DateTime.Now;
            _attendanceList.Add(attendance);

            return Ok(attendance);
        }
    }
}
