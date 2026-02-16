using EventManagement.Api.Models;

namespace EventManagement.Api.Services
{
    public class UserService : IUserService
    {
        private static List<User> Users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "555-1234",
                CreatedDate = DateTime.Now
            },
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                PhoneNumber = "555-5678",
                CreatedDate = DateTime.Now
            }
        };

        public User CreateUser(User input)
        {
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                FirstName = input.FirstName,
                LastName = input.LastName,
                Email = input.Email,
                PhoneNumber = input.PhoneNumber,
                CreatedDate = DateTime.Now
            };

            Users.Add(newUser);
            return newUser;
        }

        public User? GetUserById(Guid id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            return user;
        }

        public List<User> GetUsers()
        {
            return Users;
        }
    }
}
