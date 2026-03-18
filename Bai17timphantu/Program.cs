using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<int> numbers = new List<int> { 1, 2, 3, 2, 2, 4, 5, 4 };
var mostFrequent = numbers.GroupBy(n => n).OrderByDescending(g => g.Count()).First();
Console.WriteLine(mostFrequent.Key);