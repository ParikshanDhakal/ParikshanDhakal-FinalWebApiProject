using System.ComponentModel.DataAnnotations;

namespace FinalWebApi.Models
{
    public class StudentInfo
    {
        [Key]
        public int Id { get; set; }

        public string FullName { get; set; }

        public string CollegeProgram { get; set; }

        public string YearInProgram { get; set; }

        public string FavoriteMajorCourse { get; set; }

        public string FavoriteElectiveCourse { get; set; }
    }
}