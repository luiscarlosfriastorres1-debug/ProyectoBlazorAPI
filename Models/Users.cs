using System.ComponentModel.DataAnnotations;

namespace ProyectoAmonicAPI.Models
{
    public class Users
    {

        [Key]
        public int UserID { get; set; }

        public int OfficeID { get; set; }

        public int RoleID { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateTime Birthdate { get; set; }

        public bool Active { get; set; }
    }
}
