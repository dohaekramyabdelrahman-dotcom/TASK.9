using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class Resource
    {
        public int ResourceId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public int CourseId { get; set; }
        public enum ResourceType { Presentation, Document, Video, Other }
        public ResourceType Resource_Type { get; set; }
        [Unicode(false)]
        public string Url { get; set; }
    }
}
