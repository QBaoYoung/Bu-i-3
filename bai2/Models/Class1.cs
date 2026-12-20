using System;
using System.Collections.Generic;
using System.Text;

namespace bai2.Models
{
    public class Class1
    {
        public int Id { get; set; }
        public required string FullName { get; set; }

        public List<Student> Students { get; set; } = new List<Student>();

        public override string ToString()
        {
            return FullName;
        }
    }
}
