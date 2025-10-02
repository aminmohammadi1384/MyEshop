using MyEshop.Models;

namespace MyEshop.Data.Repositories
{
    public interface IUserRepository
    {
        void AddUser(Users users);
        bool IsExistUserByEmail(string email);
        Users GetUserForLogin(string email, string password);

    }

    public class UserRepository : IUserRepository
    {
        private MyEshopContext _context;
        public UserRepository(MyEshopContext context)
        {
            _context = context;
        }

        public Users GetUserForLogin(string email, string password)
        {
            return _context.Users.SingleOrDefault(u => u.Email == email && u.Password == password);
        }

        void IUserRepository.AddUser(Users users)
        {
            _context.Users.Add(users);
            _context.SaveChanges();
        }

        bool IUserRepository.IsExistUserByEmail(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}
