using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace ProyectoAmonicAPI.Models
{
    public class Offices
    {
        [Key]
        public int OfficeID { get; set; }

        public int CountryID { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Contact { get; set; } = string.Empty;

    }
}
