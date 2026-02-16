using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;
using EventManagement.Api.Services;

namespace EventManagement.Api.Controllers
{
    [ApiController]
    [Route("api/events/{eventId:guid}/registrations")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;
        private readonly IEventService _eventService;
        private readonly IUserService _userService;

        public RegistrationsController()
        {
            _registrationService = new RegistrationService();
            _eventService = new EventService();
            _userService = new UserService();
        }

        [HttpPost]
        public ActionResult<Registration> CreateRegistration(Guid eventId, [FromBody] Registration input)
        {
            var ev = _eventService.GetEventById(eventId);
            if (ev == null)
                return NotFound();

            var user = _userService.GetUserById(input.UserId);
            if (user == null)
                return NotFound();

            var newReg = _registrationService.CreateRegistration(eventId, input);
            return CreatedAtAction(nameof(GetRegistrationById), new { id = newReg.Id }, newReg);
        }

        [HttpGet("/api/registrations/{id:guid}")]
        public ActionResult<Registration> GetRegistrationById(Guid id)
        {
            var reg = _registrationService.GetRegistrationById(id);
            if (reg == null)
                return NotFound();
            return Ok(reg);
        }
    }
}
