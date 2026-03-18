using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

string input = Console.ReadLine();
Dictionary<char, int> charCount = new Dictionary<char, int>();

foreach (char c in input)
{
    if (charCount.ContainsKey(c))
        charCount[c]++;
    else
        charCount[c] = 1;
}

foreach (var item in charCount)
{
    Console.WriteLine($"{item.Key} : {item.Value}");
}