using Microsoft.AspNetCore.Mvc;
using EventRegistrationAPI.Models;
using EventRegistrationAPI.Services;

namespace EventRegistrationAPI.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventController : ControllerBase
    {
        private readonly EventService _service = new EventService();

        [HttpPost("create")]
        public IActionResult Create(Event ev)
        {
            return Ok(_service.CreateEvent(ev));
        }

        [HttpPost("register")]
        public IActionResult Register(int eventId, string userName)
        {
            return Ok(_service.RegisterUser(eventId, userName));
        }

        [HttpPost("cancel")]
        public IActionResult Cancel(int eventId, string userName)
        {
            return Ok(_service.CancelRegistration(eventId, userName));
        }

        [HttpGet]
        public IActionResult GetAll(bool upcomingOnly = false)
        {
            return Ok(_service.GetEvents(upcomingOnly));
        }
    }
}