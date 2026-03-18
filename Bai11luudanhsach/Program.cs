using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "Nguyễn Văn A" },
    new Student { Id = 2, Name = "Trần Thị B" }
};

foreach (var s in students)
{
    Console.WriteLine($"{s.Id} - {s.Name}");
}

class Student
{
    public int Id;
    public string Name;
}