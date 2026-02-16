using EventManagement.Api.Models;

namespace EventManagement.Api.Services
{
    public class RegistrationService : IRegistrationService
    {
        private static List<Registration> Registrations = new List<Registration>();

        public Registration CreateRegistration(Guid eventId, Registration request)
        {
            var newReg = new Registration
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                UserId = request.UserId,
                RegisteredAt = DateTime.Now
            };

            Registrations.Add(newReg);
            return newReg;
        }

        public Registration? GetRegistrationById(Guid id)
        {
            return Registrations.FirstOrDefault(r => r.Id == id);
        }
    }
}
