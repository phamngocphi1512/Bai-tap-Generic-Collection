using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "An" },
    new Student { Id = 2, Name = "Bình" }
};

int idToRemove = int.Parse(Console.ReadLine());
students.RemoveAll(s => s.Id == idToRemove);

foreach (var s in students)
{
    Console.WriteLine($"{s.Id} - {s.Name}");
}

class Student
{
    public int Id;
    public string Name;
}