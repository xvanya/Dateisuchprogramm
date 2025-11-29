using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Which word u r looking for: ");
        string word = Console.ReadLine();
        Console.Write("Enter the path to directory: ");
        string directory = Console.ReadLine();
        if (!Directory.Exists(directory))
        {
            Console.WriteLine("Directroy is not exist");
            return;
        }
        string[] files = Directory.GetFiles(directory, "*.*", SearchOption.AllDirectories);
        int totalFiles = files.Length;
        int processed = 0;
        Console.WriteLine($"\n Result: {totalFiles} \n");
        foreach (var file in files)
        {
            int count = await CountWordInFileAsync(file, word);
            processed++;
            Console.WriteLine($"File: {Path.GetFileName(file)}");
            Console.WriteLine($"Path: {file}");
            Console.WriteLine($"Count: {count}");
            Console.WriteLine();
            Console.WriteLine($"Here: {processed}/{totalFiles}\n");
        }
        Console.WriteLine("DONE");
    }
    static async Task<int> CountWordInFileAsync(string filePath, string word)
    {
        try
        {
            string text = await File.ReadAllTextAsync(filePath);
            return text.Split(word, StringSplitOptions.None).Length - 1;
        }
        catch
        {
            return 0;
        }
    }
}
