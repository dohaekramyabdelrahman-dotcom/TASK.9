using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class Student
    {
        public int StudentId { get; set; }
        [MaxLength(100)]

        public string Name { get; set; }
        public DateTime? BirthDay { get; set; }
        [MaxLength(10)]
        [Unicode(false)]
        [Column(TypeName = "char(10)")]
        public string? phoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public ICollection<StudentCourse> CourseEnrollments { get; set; }
        public ICollection<Homework> Homework { get; set; }
    }
}
