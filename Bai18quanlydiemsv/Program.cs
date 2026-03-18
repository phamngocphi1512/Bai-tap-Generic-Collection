using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<StudentInfo> students = new List<StudentInfo>
{
    new StudentInfo { Name = "An", Score = 8.5 },
    new StudentInfo { Name = "Bình", Score = 9.2 },
    new StudentInfo { Name = "Cường", Score = 7.8 }
};

var topStudent = students.OrderByDescending(s => s.Score).First();
Console.WriteLine($"{topStudent.Name} - {topStudent.Score}");

class StudentInfo
{
    public string Name;
    public double Score;
}