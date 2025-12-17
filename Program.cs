using System;
using System.IO;

class Program
{
    static void Main()
    {

    }

    static void CreateFolder()
    {
        Console.Write("Enter folder name: ");
        string folderName = Console.ReadLine();

        if (!Directory.Exists(folderName))
        {
            Directory.CreateDirectory(folderName);
            Console.WriteLine("Folder created successfully.");
        }
        else
        {
            Console.WriteLine("Folder already exists.");
        }
    }

    static void DeleteFolder()
    {
        Console.Write("Enter folder name to delete: ");
        string folderName = Console.ReadLine();

        if (Directory.Exists(folderName))
        {
            Directory.Delete(folderName, true);
            Console.WriteLine("Folder deleted successfully.");
        }
        else
        {
            Console.WriteLine("Folder not found.");
        }
    }

    static void CreateFile()
    {
        Console.Write("Enter file name (e.g. test.txt): ");
        string fileName = Console.ReadLine();

        if (!File.Exists(fileName))
        {
            File.Create(fileName).Close();
            Console.WriteLine("File created successfully.");
        }
        else
        {
            Console.WriteLine("File already exists.");
        }
    }

    static void DeleteFile()
    {
        Console.Write("Enter file name to delete: ");
        string fileName = Console.ReadLine();

        if (File.Exists(fileName))
        {
            File.Delete(fileName);
            Console.WriteLine("File deleted successfully.");
        }
        else
        {
            Console.WriteLine("File not found.");
        }
    }

    static void ShowFileInfo()
    {
        Console.Write("Enter file name: ");
        string fileName = Console.ReadLine();

        if (File.Exists(fileName))
        {
            FileInfo info = new FileInfo(fileName);
            Console.WriteLine("File name: " + info.Name);
            Console.WriteLine("File size: " + info.Length + " bytes");
            Console.WriteLine("Created at: " + info.CreationTime);
            Console.WriteLine("Last modified: " + info.LastWriteTime);
        }
        else
        {
            Console.WriteLine("File not found.");
        }
    }

    static void WriteToFile()
    {
        Console.Write("Enter file name: ");
        string fileName = Console.ReadLine();

        Console.Write("Enter text to write: ");
        string text = Console.ReadLine();

        File.AppendAllText(fileName, text + Environment.NewLine);
        Console.WriteLine("Text written to file successfully.");
    }
}
