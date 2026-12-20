using System;
using System.Collections.Generic;
using System.Text;

namespace bai2.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public double Grade { get; set; }


        public int Class1Id { get; set; }   

        public Class1? Class1 { get; set; }
        public string TenLop => Class1?.FullName ?? "";

    }
}
