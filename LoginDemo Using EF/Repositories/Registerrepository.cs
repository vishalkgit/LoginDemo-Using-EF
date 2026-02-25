using LoginDemo_Using_EF.Data;
using LoginDemo_Using_EF.Models;

namespace LoginDemo_Using_EF.Repositories
{
    public class Registerrepository : IRegisterrepository
    {
        private readonly ApplicationDBContext _db;
        public Registerrepository(ApplicationDBContext db)
        {
            _db = db;
        }
        public bool Register(Register register)
        {
            var res = _db.Register.Add(register);
            _db.SaveChanges();
            if(res != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
