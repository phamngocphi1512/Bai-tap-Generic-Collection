using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("Tên: Phạm Ngọc Phi - MSV: 2415053122229\n");

Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    { "hello", "xin chào" },
    { "world", "thế giới" },
    { "computer", "máy tính" }
};

string word = Console.ReadLine();
if (dict.TryGetValue(word, out string meaning))
{
    Console.WriteLine(meaning);
}