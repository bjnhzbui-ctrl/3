using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Student
    {

        public string StudentId { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }       
        public string Gender { get; set; }
        public string Faculty { get; set; }
        public double AverageScore { get; set; }
    }
}