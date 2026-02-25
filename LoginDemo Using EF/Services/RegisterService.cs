using LoginDemo_Using_EF.Models;
using LoginDemo_Using_EF.Repositories;

namespace LoginDemo_Using_EF.Services
{
    public class RegisterService:IRegisterService
    {

        private readonly IRegisterrepository _registerrepository;
        public RegisterService(IRegisterrepository registerrepository)
        {
            _registerrepository = registerrepository;
        }

        public bool Register(Register register)
        {
           return _registerrepository.Register(register);
        }
    }
}
