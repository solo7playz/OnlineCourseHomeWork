using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework.Entities
{
    public class Rewiews
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("Course")]
        public int CourseID { get; set; }
        public Courses Course { get; set; }

        [ForeignKey("Student")]
        public int StudentID { get; set; }
        public Students Student { get; set; }

        [Range(0, 10)]
        public int Rating { get; set; }

        public string Comment { get; set; }
    }
}
