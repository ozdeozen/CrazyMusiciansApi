using System.ComponentModel.DataAnnotations;

namespace CrazyMusiciansApi.Models
{
    public class Musician
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, StringLength(50)]
        public string Instrument { get; set; }

        [StringLength(50)]
        public string Genre { get; set; }

        [Range(0, 70)]
        public int YearsActive { get; set; }
    }
}
