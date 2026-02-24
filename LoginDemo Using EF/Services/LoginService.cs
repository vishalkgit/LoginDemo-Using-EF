using LoginDemo_Using_EF.Models;
using LoginDemo_Using_EF.Repositories;

namespace LoginDemo_Using_EF.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository login;

        public LoginService(ILoginRepository login)
        {
            this.login = login;
        }
        public bool Login(Login lg)
        {
            return login.Login(lg);
        }
    }
}
