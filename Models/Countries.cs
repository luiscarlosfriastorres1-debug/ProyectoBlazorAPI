using System.ComponentModel.DataAnnotations;

namespace ProyectoAmonicAPI.Models
{
    public class Countries
    {
        [Key]
        public int CountryID { get; set; }
        public string? Name { get; set; }
    }
}
