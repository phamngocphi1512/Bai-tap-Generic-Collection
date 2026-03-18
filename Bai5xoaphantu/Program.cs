using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<string> students = new List<string> { "An", "Bình", "Cường", "Dũng" };
string nameToRemove = Console.ReadLine();
students.Remove(nameToRemove);
students.ForEach(s => Console.WriteLine(s));