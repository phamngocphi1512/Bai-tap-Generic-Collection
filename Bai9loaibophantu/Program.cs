using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
var uniqueNumbers = numbers.Distinct().ToList();
uniqueNumbers.ForEach(n => Console.WriteLine(n));