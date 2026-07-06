using System.ComponentModel.DataAnnotations;

namespace SchedulingAPI.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Professor { get; set; }

        [Required]
        public string Room { get; set; }

        [Required]
        public string Day { get; set; }

        [Required]
        public string Time { get; set; }
    }
}