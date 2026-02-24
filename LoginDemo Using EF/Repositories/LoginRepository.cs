using LoginDemo_Using_EF.Data;
using LoginDemo_Using_EF.Models;

namespace LoginDemo_Using_EF.Repositories
{
    public class LoginRepository: ILoginRepository
    {
        private readonly ApplicationDBContext db;

        public LoginRepository(ApplicationDBContext db)
        {
            this.db = db;
        }

        public bool Login(Login lg)
        {
            var r=db.Login.Add(lg);
            db.SaveChanges();
            if(r != null)
            {
                return true;
            }
            else
                { return false; }

        }
    }
}
