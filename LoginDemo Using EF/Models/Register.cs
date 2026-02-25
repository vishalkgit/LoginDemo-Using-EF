using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoginDemo_Using_EF.Models
{
    [Table("Register")]
    public class Register
    {
        [Key]
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        = string.Empty;

        

    }
}
