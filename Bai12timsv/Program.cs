using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "An" },
    new Student { Id = 2, Name = "Bình" }
};

string searchName = Console.ReadLine();
var foundStudents = students.Where(s => s.Name.ToLower() == searchName?.ToLower()).ToList();

foreach (var s in foundStudents)
{
    Console.WriteLine($"{s.Id} - {s.Name}");
}

class Student
{
    public int Id;
    public string Name;
}