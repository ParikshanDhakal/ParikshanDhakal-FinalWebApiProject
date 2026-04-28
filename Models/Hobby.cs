using System.ComponentModel.DataAnnotations;

namespace FinalWebApi.Models
{
    public class Hobby
    {
        [Key]
        public int Id { get; set; }

        public string HobbyName { get; set; }

        public string HobbyType { get; set; }

        public int HoursPerWeek { get; set; }

        public string SkillLevel { get; set; }

        public string Description { get; set; }
    }
}