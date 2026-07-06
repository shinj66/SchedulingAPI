using Microsoft.AspNetCore.Mvc;
using SchedulingAPI.Business;
using SchedulingAPI.Models;

namespace SchedulingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly AppService _service;

        public ScheduleController(AppService service)
        {
            _service = service;
        }

        // GET: api/schedule
        [HttpGet]
        public ActionResult<IEnumerable<Schedule>> GetSchedules()
        {
            return Ok(_service.GetSchedules());
        }

        // GET: api/schedule/1
        [HttpGet("{id}")]
        public ActionResult<Schedule> GetSchedule(int id)
        {
            var schedule = _service.GetSchedule(id);

            if (schedule == null)
                return NotFound("Schedule not found.");

            return Ok(schedule);
        }

        // POST: api/schedule
        [HttpPost]
        public ActionResult<Schedule> AddSchedule(Schedule schedule)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdSchedule = _service.AddSchedule(schedule);

            return CreatedAtAction(
                nameof(GetSchedule),
                new { id = createdSchedule.Id },
                createdSchedule);
        }

        // PUT: api/schedule/1
        [HttpPut("{id}")]
        public IActionResult UpdateSchedule(int id, Schedule schedule)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool updated = _service.UpdateSchedule(id, schedule);

            if (!updated)
                return NotFound("Schedule not found.");

            return NoContent();
        }

        // DELETE: api/schedule/1
        [HttpDelete("{id}")]
        public IActionResult DeleteSchedule(int id)
        {
            bool deleted = _service.DeleteSchedule(id);

            if (!deleted)
                return NotFound("Schedule not found.");

            return NoContent();
        }
    }
}