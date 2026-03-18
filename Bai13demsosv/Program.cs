using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "An" },
    new Student { Id = 2, Name = "Bình" },
    new Student { Id = 3, Name = "Cường" }
};

Console.WriteLine(students.Count);

class Student
{
    public int Id;
    public string Name;
}