using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<string> fruits = new List<string> { "Apple", "Banana", "Orange" };
string searchFruit = Console.ReadLine();
Console.WriteLine(fruits.Contains(searchFruit));