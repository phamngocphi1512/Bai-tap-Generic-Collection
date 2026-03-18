using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
numbers.Reverse();
numbers.ForEach(n => Console.WriteLine(n));