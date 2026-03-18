using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
Console.WriteLine(numbers.Count(n => n % 2 == 0));