using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<int> numbers = new List<int> { 9, 2, 7, 4, 1, 8 };
numbers.Sort();
numbers.ForEach(Console.WriteLine);